using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using Service.IService;
using BeautyEshop.Models;
using System.Net;
using System.Web;
using System.Web.Mvc;
using BeautyEshop.Models;
using BeautyEshop.Models.Entities.Inventory;
using BeautyEshop.Models.Entities.Content;
using System.IO;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class InventoriesController : BaseAdminController
    {

        public InventoriesController(ServiceCollections service) : base(service)
        {
        }




        // GET: Admin/Inventories
        public ActionResult Index()
        {

            var inventories = _service._inventory.GetAll();
            return View(inventories.ToList());
        }

        public ActionResult Stocktaking()
        {
            using (var db = new DatabaseContext())
            {
                var products = db.Products
                    .Include(p => p.Parent)
                    .Include(p => p.Color)
                    .Where(p => p.ParentId != null && !p.IsDeleted && p.Parent != null && !p.Parent.IsDeleted)
                    .OrderBy(p => p.Parent.Title)
                    .ThenBy(p => p.Color.Title)
                    .ToList()
                    .Select(p => new StocktakingProductViewModel
                    {
                        ProductId = p.Id,
                        ParentTitle = p.Parent != null ? p.Parent.Title : p.Title,
                        ImageUrl = p.Parent != null ? p.Parent.ImageUrl : p.ImageUrl,
                        ColorTitle = p.Color != null ? p.Color.Title : "بدون رنگ",
                        Quantity = p.Quantity,
                        Price = p.Amount,
                        DiscountedPrice = p.IsInPromotion ? p.DiscountAmount : null,
                        IsActive = p.IsActive
                    })
                    .ToList();

                return View(products);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStocktakingQuantity(long productId, decimal quantity)
        {
            if (quantity < 0 || quantity != Math.Truncate(quantity))
                return Json(new { success = false, message = "موجودی باید یک عدد صحیح و غیرمنفی باشد." });

            if (quantity > Int32.MaxValue)
                return Json(new { success = false, message = "مقدار موجودی بیش از حد مجاز است." });

            try
            {
                using (var db = new DatabaseContext())
                using (var transaction = db.Database.BeginTransaction())
                {
                    var product = db.Products.FirstOrDefault(p => p.Id == productId && p.ParentId != null && !p.IsDeleted);
                    if (product == null)
                        return Json(new { success = false, message = "محصول Child پیدا نشد." });

                    var oldQuantity = product.Quantity;
                    var difference = quantity - oldQuantity;
                    product.Quantity = quantity;
                    product.IsAvailable = quantity > 0;
                    product.LastModifiedDate = DateTime.Now;

                    var inventory = db.Inventories.FirstOrDefault(i => i.ProductId == product.Id && !i.IsDeleted);
                    if (inventory == null)
                    {
                        inventory = new Inventory
                        {
                            ProductId = product.Id,
                            Stock = Convert.ToInt32(quantity),
                            IsActive = true,
                            IsDeleted = false,
                            CreationDate = DateTime.Now,
                            Description = "ایجاد خودکار هنگام انبارگردانی"
                        };
                        db.Inventories.Add(inventory);
                    }
                    else
                    {
                        inventory.Stock = Convert.ToInt32(quantity);
                        inventory.LastModifiedDate = DateTime.Now;
                    }

                    if (difference != 0)
                    {
                        db.InventoryDetails.Add(new InventoryDetail
                        {
                            Inventory = inventory,
                            Stock = Convert.ToInt32(difference),
                            InventoryDetailType = Core.Enums.InventoryDetailType.Stocktaking,
                            TransactionDate = DateTime.Now,
                            Barcode = product.Barcode,
                            PurchasePrice = product.PurchasePrice,
                            IsActive = true,
                            IsDeleted = false,
                            CreationDate = DateTime.Now,
                            Description = String.Format("اصلاح موجودی از {0:0} به {1:0}", oldQuantity, quantity),
                            CreatorUserId = GetCurrentUserId()
                        });
                    }

                    var parent = db.Products.FirstOrDefault(p => p.Id == product.ParentId.Value);
                    var parentQuantity = db.Products
                        .Where(p => p.ParentId == product.ParentId && !p.IsDeleted)
                        .ToList()
                        .Sum(p => p.Quantity);
                    if (parent != null)
                    {
                        parent.Quantity = parentQuantity;
                        parent.IsAvailable = parentQuantity > 0;
                        parent.LastModifiedDate = DateTime.Now;
                    }

                    db.SaveChanges();
                    transaction.Commit();
                    return Json(new
                    {
                        success = true,
                        quantity = quantity,
                        parentQuantity = parentQuantity,
                        isAvailable = product.IsAvailable,
                        message = difference == 0 ? "موجودی تغییری نکرد." : "موجودی ذخیره شد."
                    });
                }
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "خطایی در ذخیره موجودی رخ داد." });
            }
        }

        private long? GetCurrentUserId()
        {
            if (!User.Identity.IsAuthenticated) return null;
            var identity = User.Identity as System.Security.Claims.ClaimsIdentity;
            var claim = identity == null ? null : identity.FindFirst(System.Security.Claims.ClaimTypes.Name);
            long userId;
            return claim != null && Int64.TryParse(claim.Value, out userId) ? (long?)userId : null;
        }

        public class StocktakingProductViewModel
        {
            public long ProductId { get; set; }
            public string ParentTitle { get; set; }
            public string ImageUrl { get; set; }
            public string ColorTitle { get; set; }
            public decimal Quantity { get; set; }
            public decimal? Price { get; set; }
            public decimal? DiscountedPrice { get; set; }
            public bool IsActive { get; set; }
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public ActionResult BulkEntry()
        {
            PopulateBulkEntryLookups();
            return View(new BulkInventoryEntryViewModel
            {
                UpdateProductStockAndPurchasePrice = true,
                Items = new List<BulkInventoryEntryItemViewModel> { new BulkInventoryEntryItemViewModel() }
            });
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BulkEntry(BulkInventoryEntryViewModel model)
        {
            model = model ?? new BulkInventoryEntryViewModel();
            model.Items = (model.Items ?? new List<BulkInventoryEntryItemViewModel>())
                .Where(i => i.ProductId > 0 || i.Quantity != 0 || i.PurchasePrice != 0)
                .ToList();

            if (model.InventoryEntryId <= 0)
                ModelState.AddModelError("InventoryEntryId", "لطفاً فاکتور را انتخاب کنید.");
            if (!model.Items.Any())
                ModelState.AddModelError(String.Empty, "حداقل یک ردیف کالا وارد کنید.");

            foreach (var item in model.Items)
            {
                if (item.ProductId <= 0)
                    ModelState.AddModelError(String.Empty, "محصول تمام ردیف‌ها باید انتخاب شود.");
                if (item.Quantity <= 0)
                    ModelState.AddModelError(String.Empty, "تعداد تمام ردیف‌ها باید بزرگ‌تر از صفر باشد.");
                if (item.PurchasePrice < 0)
                    ModelState.AddModelError(String.Empty, "قیمت خرید نمی‌تواند منفی باشد.");
            }

            var duplicateProductIds = model.Items.GroupBy(i => i.ProductId).Where(g => g.Key > 0 && g.Count() > 1).Select(g => g.Key).ToList();
            if (duplicateProductIds.Any())
                ModelState.AddModelError(String.Empty, "هر محصول فقط یک بار قابل انتخاب است.");

            if (!ModelState.IsValid)
            {
                PopulateBulkEntryLookups(model.InventoryEntryId);
                return View(model);
            }

            try
            {
                using (var db = new DatabaseContext())
                using (var transaction = db.Database.BeginTransaction())
                {
                    var invoice = db.InventoryEntries.FirstOrDefault(i => i.Id == model.InventoryEntryId && !i.IsDeleted);
                    if (invoice == null)
                    {
                        ModelState.AddModelError("InventoryEntryId", "فاکتور انتخاب‌شده پیدا نشد.");
                        PopulateBulkEntryLookups(model.InventoryEntryId);
                        return View(model);
                    }

                    var productIds = model.Items.Select(i => i.ProductId).ToList();
                    var products = db.Products
                        .Where(p => productIds.Contains(p.Id) && p.ParentId != null && !p.IsDeleted)
                        .ToList();
                    if (products.Count != productIds.Distinct().Count())
                        throw new InvalidOperationException("یک یا چند محصول Child معتبر نیستند.");

                    var inventories = db.Inventories.Where(i => productIds.Contains(i.ProductId) && !i.IsDeleted).ToList();
                    var creatorUserId = GetCurrentUserId();
                    var transactionDate = invoice.FactorDate ?? DateTime.Now;
                    var affectedParentIds = new HashSet<long>();

                    foreach (var item in model.Items)
                    {
                        var product = products.Single(p => p.Id == item.ProductId);
                        var inventory = inventories.FirstOrDefault(i => i.ProductId == item.ProductId);
                        if (inventory == null)
                        {
                            inventory = new Inventory
                            {
                                ProductId = product.Id,
                                Stock = 0,
                                IsActive = true,
                                IsDeleted = false,
                                CreationDate = DateTime.Now,
                                CreatorUserId = creatorUserId,
                                Description = "ایجاد خودکار در ورود گروهی کالا"
                            };
                            db.Inventories.Add(inventory);
                            inventories.Add(inventory);
                        }

                        inventory.Stock += item.Quantity;
                        inventory.LastModifiedDate = DateTime.Now;

                        db.InventoryDetails.Add(new InventoryDetail
                        {
                            Inventory = inventory,
                            InventoryEntryId = invoice.Id,
                            Stock = item.Quantity,
                            PurchasePrice = item.PurchasePrice,
                            Barcode = product.Barcode,
                            InventoryDetailType = Core.Enums.InventoryDetailType.Buy,
                            TransactionDate = transactionDate,
                            IsActive = true,
                            IsDeleted = false,
                            CreationDate = DateTime.Now,
                            CreatorUserId = creatorUserId,
                            Description = "ورود گروهی کالا"
                        });

                        if (model.UpdateProductStockAndPurchasePrice)
                        {
                            product.Quantity += item.Quantity;
                            product.PurchasePrice = item.PurchasePrice;
                            product.IsAvailable = product.Quantity > 0;
                            product.LastModifiedDate = DateTime.Now;
                            affectedParentIds.Add(product.ParentId.Value);
                        }
                    }

                    if (model.UpdateProductStockAndPurchasePrice && affectedParentIds.Any())
                    {
                        var affectedChildren = db.Products
                            .Where(p => p.ParentId != null && affectedParentIds.Contains(p.ParentId.Value) && !p.IsDeleted)
                            .ToList();
                        var parents = db.Products.Where(p => affectedParentIds.Contains(p.Id)).ToList();
                        foreach (var parent in parents)
                        {
                            parent.Quantity = affectedChildren.Where(c => c.ParentId == parent.Id).Sum(c => c.Quantity);
                            parent.IsAvailable = parent.Quantity > 0;
                            parent.LastModifiedDate = DateTime.Now;
                        }
                    }

                    db.SaveChanges();
                    transaction.Commit();
                }

                TempData["BulkEntrySuccess"] = String.Format("{0} ردیف کالا با موفقیت ثبت شد.", model.Items.Count);
                return RedirectToAction("BulkEntry");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(String.Empty, "هیچ تغییری ذخیره نشد. خطا: " + ex.Message);
                PopulateBulkEntryLookups(model.InventoryEntryId);
                return View(model);
            }
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public ActionResult SearchChildProducts(string term)
        {
            term = (term ?? String.Empty).Trim();
            using (var db = new DatabaseContext())
            {
                var query = db.Products
                    .Where(p => p.ParentId != null && !p.IsDeleted && p.Parent != null && !p.Parent.IsDeleted);

                if (!String.IsNullOrEmpty(term))
                    query = query.Where(p => p.Parent.Title.Contains(term) || p.Title.Contains(term) ||
                                             p.Barcode.Contains(term) || p.Color.Title.Contains(term));

                var products = query
                    .OrderBy(p => p.Parent.Title)
                    .ThenBy(p => p.Color.Title)
                    .Take(30)
                    .Select(p => new
                    {
                        id = p.Id,
                        text = p.Parent.Title + " - " + (p.Color != null ? p.Color.Title : "بدون رنگ") +
                               (p.Barcode != null ? " - " + p.Barcode : "")
                    })
                    .ToList();
                return Json(new { results = products }, JsonRequestBehavior.AllowGet);
            }
        }

        private void PopulateBulkEntryLookups(long? selectedId = null)
        {
            var invoices = _service._inventoryEntry.GetAll()
                .Where(i => !i.IsDeleted)
                .OrderByDescending(i => i.FactorDate ?? i.CreationDate)
                .Select(i => new
                {
                    i.Id,
                    Title = i.FactorCode + " - " + i.Supplier
                })
                .ToList();
            ViewBag.InventoryEntryId = new SelectList(invoices, "Id", "Title", selectedId);

            var childProducts = _service._product.GetAll(p => p.ParentId != null)
                .OrderBy(p => p.Title)
                .ThenBy(p => p.Color != null ? p.Color.Title : String.Empty)
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Title + " - " + (p.Color != null ? p.Color.Title : "بدون رنگ") +
                           (String.IsNullOrEmpty(p.Barcode) ? "" : " - " + p.Barcode)
                })
                .ToList();
            ViewBag.ChildProducts = childProducts;
        }

        public class BulkInventoryEntryViewModel
        {
            public long InventoryEntryId { get; set; }
            public bool UpdateProductStockAndPurchasePrice { get; set; }
            public List<BulkInventoryEntryItemViewModel> Items { get; set; }
        }

        public class BulkInventoryEntryItemViewModel
        {
            public long ProductId { get; set; }
            public string ProductTitle { get; set; }
            public int Quantity { get; set; }
            public decimal PurchasePrice { get; set; }
        }

        // GET: Admin/Inventories/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Inventory inventory = _service._inventory.GetById(id.Value);
            if (inventory == null)
            {
                return HttpNotFound();
            }
            return View(inventory);
        }

        // GET: Admin/Inventories/Create
        public ActionResult Create()
        {

            ViewBag.ProductId = new SelectList(_service._product
               .GetAll(p => p.ParentId != null)
               .Select(p => new
               {
                   Id = p.Id,
                   Title = p.Title + " " + (p.Color != null ? p.Color.Title : "بی‌رنگ")
               })
               .ToList(), "Id", "Title");


            return View();
        }

        // POST: Admin/Inventories/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Inventory inventory)
        {
            if (ModelState.IsValid)
            {
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    inventory.CreatorUserId = Convert.ToInt64(idString);
                }
                _service._inventory.Add(inventory);

                return RedirectToAction("Index");
            }


            ViewBag.ProductId = new SelectList(_service._product
    .GetAll(p => p.ParentId != null)
    .Select(p => new
    {
        Id = p.Id,
        Title = p.Title + " " + (p.Color != null ? p.Color.Title : "بی‌رنگ")
    })
    .ToList(), "Id", "Title", inventory.ProductId);


            return View(inventory);
        }

        // GET: Admin/Inventories/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Inventory inventory = _service._inventory.GetById(id.Value);
            if (inventory == null)
            {
                return HttpNotFound();
            }
            ViewBag.ProductId = new SelectList(_service._product
    .GetAll(p => p.ParentId != null)
    .Select(p => new
    {
        Id = p.Id,
        Title = p.Title + " " + (p.Color != null ? p.Color.Title : "بی‌رنگ")
    })
    .ToList(), "Id", "Title", inventory.ProductId);
            return View(inventory);
        }

        // POST: Admin/Inventories/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Inventory inventory)
        {
            if (ModelState.IsValid)
            {
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    inventory.LastModifierUserId = Convert.ToInt64(idString);
                }
                _service._inventory.Update(inventory);

                return RedirectToAction("Index");
            }
            ViewBag.ProductId = new SelectList(_service._product
    .GetAll(p => p.ParentId != null)
    .Select(p => new
    {
        Id = p.Id,
        Title = p.Title + " " + (p.Color != null ? p.Color.Title : "بی‌رنگ")
    })
    .ToList(), "Id", "Title", inventory.ProductId);
            return View(inventory);
        }

        // GET: Admin/Inventories/Delete/5
        public ActionResult Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Inventory inventory = _service._inventory.GetById(id.Value);
            if (inventory == null)
            {
                return HttpNotFound();
            }
            return View(inventory);
        }

        // POST: Admin/Inventories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
            Inventory inventory = _service._inventory.GetById(id.Value);
            _service._inventory.Delete(inventory);

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _service._inventory.Dispose();
            }
            base.Dispose(disposing);
        }
        public ActionResult Migration()
        {
            var siteProducts = _service._product.GetActiveEntites(p => p.ParentId != null).ToList();
            foreach (var product in siteProducts)
            {
                if (!_service._inventory.Any(i => i.ProductId == product.Id))
                {

                    int stock = Convert.ToInt32(product.Quantity);

                    //if (product.Id == 932 || product.Id == 931)
                    //{
                    //    int a = 1;
                    //}

                    var orderDetails =
                        _service._orderDetail.GetActiveEntites(c =>
                            c.Order.IsPaid == true && c.ProductId == product.Id).ToList();


                    foreach (var orderDetail in orderDetails)
                    {
                        stock = stock + orderDetail.Quantity;
                    }



                    Inventory inventory = new Inventory();
                    inventory.IsActive = true;
                    inventory.Stock =Convert.ToInt32(product.Quantity);
                    inventory.ProductId = product.Id;
                    _service._inventory.Add(inventory);


                    InventoryDetail inventoryDetail = new InventoryDetail();


                    inventoryDetail.InventoryId = inventory.Id;
                    inventoryDetail.InventoryDetailType = Core.Enums.InventoryDetailType.Buy;
                    inventoryDetail.TransactionDate = product.CreationDate;
                    inventoryDetail.IsActive = true;
                    inventoryDetail.Stock = stock;
                    inventoryDetail.Barcode = product.Barcode;
                    inventoryDetail.PurchasePrice = product.PurchasePrice;
                    _service._inventoryDetail.Add(inventoryDetail);

                    foreach (var orderDetail in orderDetails)
                    {
                         inventoryDetail = new InventoryDetail();

                         inventoryDetail.RefrenceId = orderDetail.OrderId;
                        inventoryDetail.InventoryId = inventory.Id;
                        inventoryDetail.InventoryDetailType = Core.Enums.InventoryDetailType.Sale;
                        inventoryDetail.TransactionDate = DateTime.Now;
                        inventoryDetail.IsActive = true;
                        inventoryDetail.Stock = -(orderDetail.Quantity);
                        _service._inventoryDetail.Add(inventoryDetail);
                    }
                }

            }
            return Json("true", JsonRequestBehavior.AllowGet);
        }
    }
}
