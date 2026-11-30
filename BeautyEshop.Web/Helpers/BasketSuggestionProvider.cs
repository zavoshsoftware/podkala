using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Caching;
using ProductEntity = BeautyEshop.Models.Entities.Product.Product;

namespace BeautyEshop.Web.Helpers
{
    public class BasketSuggestionResult
    {
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public List<ProductEntity> Products { get; set; } = new List<ProductEntity>();
    }

    // پیشنهاد محصول در صفحه‌ی سبد خرید.
    // - فقط محصولاتی پیشنهاد داده می‌شن که دقیقاً با همون قاعده‌ی OrdersController.AddToBasket بدون
    //   انتخاب رنگ/مدل قابل افزودنن (دقیقاً یک زیرمحصولِ فعال، بدون رنگ، و موجود)، تا کارت دکمه‌ی
    //   «افزودن به سبد» داشته باشه.
    // - وقتی مبلغ باقی‌مانده تا ارسال رایگان کمه (تا ۱ میلیون تومان)، محصولاتی که با افزودنشون به
    //   آستانه‌ی ارسال رایگان می‌رسیم اولویت دارن؛ وگرنه پرفروش‌ها (فلگ IsUpsell اولویت دستیه).
    // - لیست کاندیداها ۱۰ دقیقه کش می‌شه (فقط شناسه/قیمت/فروش، نه entity، چون entity ها به
    //   DbContext همون درخواست وصلن)؛ موجودی نهایی موقع افزودن دوباره توسط AddToBasket چک می‌شه.
    public class BasketSuggestionProvider
    {
        private const string CacheKey = "basket-suggestion-candidates";
        private const decimal NearThreshold = 1000000;      // «نزدیک» به ارسال رایگان
        private const decimal WindowAboveRemaining = 500000; // بالاترین قیمت پیشنهادی نسبت به مبلغ باقی‌مانده
        private const decimal MaxGenericPrice = 1000000;
        private const int MaxItems = 6;
        private const int MinNearItems = 2;

        private class Candidate
        {
            public long ParentId { get; set; }
            public long ChildId { get; set; }
            public decimal Price { get; set; }
            public decimal Sales { get; set; }
            public bool IsUpsell { get; set; }
        }

        private readonly ServiceCollections _service;

        public BasketSuggestionProvider(ServiceCollections service)
        {
            _service = service;
        }

        public BasketSuggestionResult Get(ICollection<long> cartProductIds, decimal remainingToFreeShipment)
        {
            var candidates = GetCandidates()
                .Where(c => !cartProductIds.Contains(c.ChildId) && !cartProductIds.Contains(c.ParentId))
                .ToList();

            if (remainingToFreeShipment > 0 && remainingToFreeShipment <= NearThreshold)
            {
                var near = candidates
                    .Where(c => c.Price >= remainingToFreeShipment && c.Price <= remainingToFreeShipment + WindowAboveRemaining)
                    .OrderByDescending(c => c.IsUpsell)
                    .ThenByDescending(c => c.Sales)
                    .ThenBy(c => c.Price)
                    .Take(MaxItems)
                    .ToList();

                var nearProducts = LoadProducts(near);
                if (nearProducts.Count >= MinNearItems)
                {
                    return new BasketSuggestionResult
                    {
                        Title = "فقط " + remainingToFreeShipment.ToString("n0") + " تومان تا ارسال رایگان",
                        Subtitle = "با افزودن یکی از این محصولات به ارسال رایگان می‌رسید",
                        Products = nearProducts
                    };
                }
            }

            var generic = candidates
                .Where(c => c.Price <= MaxGenericPrice)
                .OrderByDescending(c => c.IsUpsell)
                .ThenByDescending(c => c.Sales)
                .ThenByDescending(c => c.ParentId)
                .Take(MaxItems)
                .ToList();

            return new BasketSuggestionResult
            {
                Title = "اینا لازمت میشه!",
                Products = LoadProducts(generic)
            };
        }

        private List<ProductEntity> LoadProducts(List<Candidate> candidates)
        {
            var result = new List<ProductEntity>();
            foreach (var candidate in candidates)
            {
                var product = _service._product.GetById(candidate.ParentId);
                if (product != null && product.IsActive && product.IsAvailable && product.Quantity > 0)
                    result.Add(product);
            }
            return result;
        }

        private List<Candidate> GetCandidates()
        {
            var cached = HttpRuntime.Cache[CacheKey] as List<Candidate>;
            if (cached != null)
                return cached;

            var parents = _service._product
                .GetActiveEntites(p => p.ParentId == null && p.IsAvailable && p.Quantity > 0 && p.Amount != null)
                .ToList();

            var childrenByParent = _service._product
                .GetActiveEntites(p => p.ParentId != null)
                .ToList()
                .GroupBy(c => c.ParentId.Value)
                .ToDictionary(g => g.Key, g => g.ToList());

            var since = DateTime.Now.AddDays(-90);
            var salesByProduct = _service._orderDetail
                .GetActiveEntites(od => od.Order.IsPaid && !od.Order.IsDeleted && !od.Order.IsManual && od.Order.CreationDate >= since)
                .ToList()
                .GroupBy(od => od.ProductId)
                .ToDictionary(g => g.Key, g => (decimal)g.Sum(od => od.Quantity));

            var candidates = new List<Candidate>();
            foreach (var parent in parents)
            {
                List<ProductEntity> children;
                if (string.IsNullOrEmpty(parent.UrlParam) || !childrenByParent.TryGetValue(parent.Id, out children))
                    continue;

                // دقیقاً همون شرطی که AddToBasket برای «بدون نیاز به انتخاب رنگ» داره
                if (children.Count != 1)
                    continue;

                var child = children[0];
                if (child.ColorId != null || child.Quantity < 1 || !child.IsAvailable)
                    continue;

                // قیمتِ مؤثر همون چیزیه که GetSubtotal برای زیرمحصول حساب می‌کنه
                decimal? price = child.IsInPromotion && child.DiscountAmount != null
                    ? child.DiscountAmount
                    : (child.Amount ?? parent.Amount);
                if (price == null || price.Value <= 0)
                    continue;

                decimal sales;
                salesByProduct.TryGetValue(child.Id, out sales);

                candidates.Add(new Candidate
                {
                    ParentId = parent.Id,
                    ChildId = child.Id,
                    Price = price.Value,
                    Sales = sales,
                    IsUpsell = parent.IsUpsell
                });
            }

            HttpRuntime.Cache.Insert(CacheKey, candidates, null,
                DateTime.UtcNow.AddMinutes(10), Cache.NoSlidingExpiration);

            return candidates;
        }
    }
}
