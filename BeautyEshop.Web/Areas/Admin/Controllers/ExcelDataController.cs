using BeautyEshop.Models.Entities.Order;
using BeautyEshop.Models.Entities.Product;
using BeautyEshop.Web.ViewModels.Admin;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BeautyEshop.Models.Entities.Sms;
using BeautyEshop.Web.Areas.Admin.Data.DataImport;
using BeautyEshop.Models;
using System.IO;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public partial class ExcelDataController : BaseAdminController
    {
        public ExcelDataController(ServiceCollections service) : base(service)
        {
        }
        [HttpGet]
        public ActionResult ImportWooCommerceProducts()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ImportWooCommerceProducts(HttpPostedFileBase csvFile, string operation)
        {
            if (csvFile == null || csvFile.ContentLength == 0 || csvFile.ContentLength > 4 * 1024 * 1024 ||
                !String.Equals(Path.GetExtension(csvFile.FileName), ".csv", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("", "فایل CSV خروجی ووکامرس را با حجم حداکثر ۴ مگابایت انتخاب کنید.");
                return View();
            }

            try
            {
                var rows = ReadWooCommerceProducts(csvFile.InputStream);
                var parents = rows.Where(r => r.ParentKey == null).ToDictionary(r => r.Key);
                var children = rows.Where(r => r.ParentKey != null).ToLookup(r => r.ParentKey);
                foreach (var row in rows.Where(r => r.ParentKey != null))
                {
                    if (!parents.ContainsKey(row.ParentKey) || parents[row.ParentKey].Type != "variable")
                        throw new InvalidDataException("محصول مادر برای " + row.Product.Title + " در فایل پیدا نشد.");
                }

                foreach (var row in rows)
                    row.Images = row.Images.Select(path => Url.Content(path)).ToList();

                ViewBag.MissingImages = rows.SelectMany(r => r.Images).Distinct(StringComparer.OrdinalIgnoreCase)
                    .Where(path => !System.IO.File.Exists(Server.MapPath(path))).OrderBy(path => path).ToList();

                using (var db = new DatabaseContext())
                using (var transaction = operation == "import" ? db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable) : null)
                {
                    var existing = db.Products.Where(p => p.UrlParam.StartsWith("woo-podkala-")).ToList()
                        .ToLookup(p => p.UrlParam, StringComparer.OrdinalIgnoreCase);
                    ViewBag.NewCount = rows.Count(r => !existing.Contains(r.Key));
                    ViewBag.UpdateCount = rows.Count - (int)ViewBag.NewCount;
                    if (transaction == null)
                        return View();

                    var colors = db.Colors.Where(c => !c.IsDeleted && c.IsActive).ToList();
                    var groups = db.ProductGroups.Where(g => !g.IsDeleted && g.IsActive).ToList();
                    var brands = db.Brands.Where(b => !b.IsDeleted && b.IsActive).ToList();
                    var products = new Dictionary<string, Product>();
                    var now = DateTime.Now;
                    foreach (var row in rows.OrderBy(r => r.ParentKey != null))
                    {
                        var product = existing[row.Key].SingleOrDefault();
                        if (product == null)
                        {
                            product = new Product { UrlParam = row.Key, CreationDate = now };
                            db.Products.Add(product);
                        }
                        else if (product.IsDeleted)
                        {
                            throw new InvalidDataException("محصول حذف‌شده با شناسهٔ " + row.Key + " در مقصد وجود دارد.");
                        }
                        else
                        {
                            product.LastModifiedDate = now;
                        }

                        product.Title = row.Product.Title;
                        product.Body = row.Product.Body;
                        product.Barcode = row.Product.Barcode;
                        product.Amount = row.Product.Amount;
                        product.DiscountAmount = row.Product.DiscountAmount;
                        product.DiscountPercent = row.Product.DiscountPercent;
                        product.IsInPromotion = row.Product.IsInPromotion;
                        product.IsActive = row.Product.IsActive;
                        product.IsAvailable = row.Product.IsAvailable;
                        product.Quantity = row.Product.Quantity;
                        product.SitemapLastModified = now;
                        if (row.ParentKey != null)
                        {
                            product.Parent = products[row.ParentKey];
                            product.Brand = product.Parent.Brand;
                            product.ProductGroup = product.Parent.ProductGroup;
                            product.BrandId = product.Parent.BrandId;
                            product.ProductGroupId = product.Parent.ProductGroupId;
                            var color = colors.FirstOrDefault(c => c.Title == row.Option);
                            if (color == null)
                            {
                                color = new Color { Title = row.Option, IsActive = true, CreationDate = now };
                                colors.Add(color);
                                db.Colors.Add(color);
                            }
                            product.Color = color;
                        }
                        else
                        {
                            var group = groups.FirstOrDefault(g => g.Title == row.Group);
                            var brand = brands.FirstOrDefault(b => b.Title == row.Brand);
                            if (group != null) product.ProductGroupId = group.Id;
                            if (brand != null) product.BrandId = brand.Id;
                        }

                        product.ImageUrl = product.TabletImageUrl = product.MobileImageUrl = row.Images.FirstOrDefault();
                        product.SecondImageUrl = product.TabletSecondImageUrl = product.MobileSecondImageUrl = row.Images.Skip(1).FirstOrDefault();
                        var gallery = product.Id == 0 ? new List<ProductImage>() : product.ProductImages.ToList();
                        var order = 0;
                        foreach (var path in row.Images.Skip(2))
                        {
                            var image = gallery.FirstOrDefault(i => i.ImageUrl == path);
                            if (image == null)
                            {
                                image = new ProductImage { Product = product, CreationDate = now };
                                db.ProductImages.Add(image);
                            }
                            image.ImageUrl = image.TabletImageUrl = image.MobileImageUrl = path;
                            image.IsActive = true;
                            image.IsDeleted = false;
                            image.Order = ++order;
                        }
                        foreach (var image in gallery.Where(i => !row.Images.Skip(2).Contains(i.ImageUrl)))
                            image.IsActive = false;

                        products.Add(row.Key, product);
                    }

                    db.ChangeTracker.DetectChanges();
                    foreach (var row in parents.Values.Where(r => r.Type == "variable"))
                    {
                        var parent = products[row.Key];
                        var activeChildren = parent.Products.Concat(children[row.Key].Select(r => products[r.Key])).Distinct().Where(p => !p.IsDeleted && p.IsActive).ToList();
                        parent.Quantity = activeChildren.Sum(p => p.Quantity);
                        parent.IsAvailable = activeChildren.Any(p => p.IsAvailable);
                        var representative = activeChildren.OrderByDescending(p => p.IsAvailable)
                            .ThenBy(p => p.DiscountAmount ?? p.Amount ?? decimal.MaxValue).FirstOrDefault();
                        parent.Amount = representative?.Amount;
                        parent.DiscountAmount = representative?.DiscountAmount;
                        parent.DiscountPercent = representative?.DiscountPercent;
                        parent.IsInPromotion = representative?.IsInPromotion ?? false;
                    }

                    db.SaveChanges();
                    transaction.Commit();
                    ViewBag.Successful = true;
                }
            }
            catch (Exception ex) when (ex is InvalidDataException || ex is Microsoft.VisualBasic.FileIO.MalformedLineException ||
                ex is System.Text.DecoderFallbackException || ex is OverflowException)
            {
                ModelState.AddModelError("", ex is InvalidDataException ? ex.Message : "ساختار یا کدگذاری فایل CSV معتبر نیست.");
            }

            return View();
        }

        private static List<WooCommerceRow> ReadWooCommerceProducts(Stream stream)
        {
            var rows = new List<WooCommerceRow>();
            var keys = new HashSet<string>();
            using (var parser = new Microsoft.VisualBasic.FileIO.TextFieldParser(stream, new System.Text.UTF8Encoding(false, true)))
            {
                parser.SetDelimiters(",");
                var headers = parser.ReadFields();
                var required = new[] { "شناسه", "نوع", "نام", "منتشر شده", "در انبار؟", "انبار", "قیمت عادی", "قیمت فروش ویژه", "تصاویر", "مادر" };
                if (headers == null || required.Any(h => !headers.Contains(h)) || headers.Distinct().Count() != headers.Length)
                    throw new InvalidDataException("ستون‌های فایل با خروجی فارسی محصولات ووکامرس مطابقت ندارد.");

                var columns = headers.Select((name, index) => new { name, index }).ToDictionary(c => c.name, c => c.index);
                while (!parser.EndOfData)
                {
                    var line = parser.LineNumber;
                    var fields = parser.ReadFields();
                    if (fields.Length > headers.Length || fields.Length <= columns["مادر"])
                        throw new InvalidDataException("تعداد ستون‌ها در سطر " + line + " معتبر نیست.");
                    Func<string, string> read = name => columns.ContainsKey(name) && columns[name] < fields.Length
                        ? fields[columns[name]].Trim() : "";
                    var key = WooCommerceKey(read("شناسه"), line);
                    var type = read("نوع");
                    var title = read("نام");
                    if (!keys.Add(key) || title.Length == 0 || title.Length > 500 ||
                        (type != "simple" && type != "variable" && type != "variation"))
                        throw new InvalidDataException("شناسه، نام یا نوع محصول در سطر " + line + " معتبر نیست.");

                    var amount = WooCommerceNumber(read("قیمت عادی"), line);
                    var sale = WooCommerceNumber(read("قیمت فروش ویژه"), line);
                    if (!(sale > 0 && sale < amount)) sale = null;
                    var available = read("در انبار؟") == "1";
                    var quantity = WooCommerceNumber(read("انبار"), line, true) ?? 0;
                    var description = read("توضیحات");
                    if (description.Length == 0) description = read("توضیح کوتاه");
                    description = System.Text.RegularExpressions.Regex.Replace(description, @"<\s*(?:br\b[^>]*|/p\s*)>", "\n", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    description = HttpUtility.HtmlEncode(HttpUtility.HtmlDecode(
                        System.Text.RegularExpressions.Regex.Replace(description, "<[^>]*>", ""))).Replace("\n", "<br />");

                    rows.Add(new WooCommerceRow
                    {
                        Key = key,
                        ParentKey = type == "variation" ? WooCommerceKey(read("مادر").Replace("id:", ""), line) : null,
                        Type = type,
                        Brand = read("برندها").Split(',')[0].Trim(),
                        Group = read("دسته‌ها").Split(',')[0].Split('>').Last().Trim(),
                        Option = String.Join(" / ", headers.Where(h => h.StartsWith("مقدار(های) ")).Select(read)
                            .Where(value => value.Length > 0).DefaultIfEmpty(title)),
                        Images = read("تصاویر").Split(',').Where(url => !String.IsNullOrWhiteSpace(url))
                            .Select(url => WordPressImagePath(url.Trim(), line)).Distinct().ToList(),
                        Product = new Product
                        {
                            Title = title,
                            Body = description,
                            Barcode = new[] { read("GTIN، UPC، EAN یا ISBN"), read("شناسه محصول") }
                                .FirstOrDefault(value => value.Length > 0),
                            IsActive = read("منتشر شده") == "1",
                            Amount = amount,
                            DiscountAmount = sale,
                            DiscountPercent = sale.HasValue ? CalculateDiscountPercent(amount.Value, sale.Value) : (decimal?)null,
                            IsInPromotion = sale.HasValue,
                            Quantity = available ? Math.Max(0, quantity) : 0,
                            IsAvailable = available && quantity > 0
                        }
                    });

                    if (type == "variation" && rows.Last().Option.Length > 500)
                        throw new InvalidDataException("عنوان تنوع در سطر " + line + " بیش از حد طولانی است.");
                }
            }
            if (rows.Count == 0) throw new InvalidDataException("فایل CSV فاقد محصول است.");
            return rows;
        }

        private static string WooCommerceKey(string sourceId, long line)
        {
            long id;
            if (!long.TryParse(sourceId, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out id) || id <= 0)
                throw new InvalidDataException("شناسهٔ ووکامرس در سطر " + line + " معتبر نیست.");
            return "woo-podkala-" + id.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        private static decimal? WooCommerceNumber(string value, long line, bool allowNegative = false)
        {
            if (value.Length == 0) return null;
            decimal number;
            if (!decimal.TryParse(value, System.Globalization.NumberStyles.AllowDecimalPoint | System.Globalization.NumberStyles.AllowLeadingSign,
                System.Globalization.CultureInfo.InvariantCulture, out number) || (!allowNegative && number < 0) || Math.Abs(number) > 999999999999m)
                throw new InvalidDataException("مبلغ یا موجودی در سطر " + line + " معتبر نیست.");
            return number;
        }

        private static string WordPressImagePath(string source, long line)
        {
            Uri uri;
            if (Uri.TryCreate(source, UriKind.Absolute, out uri) && (uri.Scheme == "http" || uri.Scheme == "https"))
            {
                var path = Uri.UnescapeDataString(uri.AbsolutePath);
                var match = System.Text.RegularExpressions.Regex.Match(path,
                    @"^/wp-content/uploads/(?<path>[0-9]{4}/(?:0[1-9]|1[0-2])/[^/\\:<>""|?*#%\x00-\x1F]+\.(?:jpg|jpeg|png|gif|webp|avif))$",
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                if (match.Success)
                {
                    var result = "~/Uploads/" + match.Groups["path"].Value;
                    if (result.Length <= 200) return result;
                }
            }
            throw new InvalidDataException("مسیر یکی از تصاویر در سطر " + line + " معتبر نیست.");
        }

        private class WooCommerceRow
        {
            public string Key { get; set; }
            public string ParentKey { get; set; }
            public string Type { get; set; }
            public string Group { get; set; }
            public string Brand { get; set; }
            public string Option { get; set; }
            public List<string> Images { get; set; }
            public Product Product { get; set; }
        }
        // GET: Admin/ExcelData
        public ActionResult ImportProductPriceChangeExcel(bool successfull = false)
        {
            UploadFile uploadFile = new UploadFile();
            if (successfull == true)
            {
                ViewBag.Successful = true;
            }
            return View(uploadFile);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ImportProductPriceChangeExcel(UploadFile uploadFile)
        {
            if (!ModelState.IsValid || uploadFile == null || uploadFile.ExcelFile == null)
                return View(uploadFile ?? new UploadFile());

            if (uploadFile.ExcelFile.ContentLength <= 0 ||
                !String.Equals(Path.GetExtension(uploadFile.ExcelFile.FileName), ".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(String.Empty, "فقط فایل معتبر با فرمت xlsx قابل قبول است.");
                return View(uploadFile);
            }

            var rows = new List<PriceImportRow>();
            try
            {
                using (var workbook = new XLWorkbook(uploadFile.ExcelFile.InputStream))
                {
                    var worksheet = workbook.Worksheets.FirstOrDefault();
                    var lastRow = worksheet == null ? null : worksheet.LastRowUsed();
                    if (lastRow == null || lastRow.RowNumber() < 2)
                    {
                        ModelState.AddModelError(String.Empty, "فایل اکسل فاقد داده است.");
                        return View(uploadFile);
                    }

                    var expectedHeaders = new[] { "ParentProductId", "Price", "DiscountedPrice", "DiscountPercent" };
                    for (var column = 1; column <= expectedHeaders.Length; column++)
                    {
                        if (!String.Equals(worksheet.Cell(1, column).GetString().Trim(), expectedHeaders[column - 1], StringComparison.OrdinalIgnoreCase))
                        {
                            ModelState.AddModelError(String.Empty,
                                String.Format("عنوان ستون {0} باید {1} باشد. لطفاً از فایل نمونه استفاده کنید.", column, expectedHeaders[column - 1]));
                        }
                    }
                    if (!ModelState.IsValid) return View(uploadFile);

                    for (var rowNumber = 2; rowNumber <= lastRow.RowNumber(); rowNumber++)
                    {
                        var excelRow = worksheet.Row(rowNumber);
                        if (excelRow.Cells(1, 4).All(c => c.IsEmpty())) continue;

                        long parentId;
                        decimal price;
                        decimal discountedPrice;
                        decimal suppliedPercent = 0;
                        var percentText = excelRow.Cell(4).GetString().Trim();
                        var rowIsValid = true;

                        if (!TryReadLong(excelRow.Cell(1), out parentId) || parentId <= 0)
                        {
                            ModelState.AddModelError(String.Empty, String.Format("ردیف {0}: شناسه Parent معتبر نیست.", rowNumber));
                            rowIsValid = false;
                        }
                        if (!TryReadDecimal(excelRow.Cell(2), out price) || price <= 0)
                        {
                            ModelState.AddModelError(String.Empty, String.Format("ردیف {0}: قیمت باید عددی بزرگ‌تر از صفر باشد.", rowNumber));
                            rowIsValid = false;
                        }
                        if (!TryReadDecimal(excelRow.Cell(3), out discountedPrice) || discountedPrice < 0)
                        {
                            ModelState.AddModelError(String.Empty, String.Format("ردیف {0}: قیمت بعد از تخفیف معتبر نیست.", rowNumber));
                            rowIsValid = false;
                        }
                        if (!String.IsNullOrWhiteSpace(percentText) && !TryReadDecimal(excelRow.Cell(4), out suppliedPercent))
                        {
                            ModelState.AddModelError(String.Empty, String.Format("ردیف {0}: درصد تخفیف معتبر نیست.", rowNumber));
                            rowIsValid = false;
                        }
                        if (rowIsValid && discountedPrice > price)
                        {
                            ModelState.AddModelError(String.Empty, String.Format("ردیف {0}: قیمت بعد از تخفیف نمی‌تواند بیشتر از قیمت اصلی باشد.", rowNumber));
                            rowIsValid = false;
                        }

                        if (rowIsValid)
                        {
                            rows.Add(new PriceImportRow
                            {
                                RowNumber = rowNumber,
                                ParentProductId = parentId,
                                Price = price,
                                DiscountedPrice = discountedPrice,
                                SuppliedDiscountPercent = suppliedPercent
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(String.Empty, "فایل اکسل قابل خواندن نیست: " + ex.Message);
                return View(uploadFile);
            }

            foreach (var duplicate in rows.GroupBy(r => r.ParentProductId).Where(g => g.Count() > 1))
                ModelState.AddModelError(String.Empty, String.Format("شناسه Parent {0} بیش از یک بار در فایل تکرار شده است.", duplicate.Key));

            var previewRows = new List<PriceImportPreviewRow>();
            using (var db = new DatabaseContext())
            {
                foreach (var row in rows)
                {
                    var products = db.Products.Where(p => p.Id == row.ParentProductId || p.ParentId == row.ParentProductId).ToList();
                    var parent = products.FirstOrDefault(p => p.Id == row.ParentProductId && p.ParentId == null);
                    if (parent == null)
                    {
                        ModelState.AddModelError(String.Empty, String.Format("ردیف {0}: محصول Parent با شناسه {1} پیدا نشد.", row.RowNumber, row.ParentProductId));
                        continue;
                    }

                    var calculatedPercent = CalculateDiscountPercent(row.Price, row.DiscountedPrice);
                    previewRows.Add(new PriceImportPreviewRow
                    {
                        RowNumber = row.RowNumber,
                        ParentProductId = row.ParentProductId,
                        ParentTitle = parent.Title,
                        ProductCount = products.Count,
                        CurrentPrice = parent.Amount,
                        Price = row.Price,
                        DiscountedPrice = row.DiscountedPrice,
                        SuppliedDiscountPercent = row.SuppliedDiscountPercent,
                        CalculatedDiscountPercent = calculatedPercent,
                        HasPercentWarning = Math.Abs(row.SuppliedDiscountPercent - calculatedPercent) > 0.01m,
                        IsPriceDecrease = parent.Amount.HasValue && row.Price < parent.Amount.Value
                    });
                }
            }

            if (!ModelState.IsValid || rows.Count == 0)
            {
                if (rows.Count == 0) ModelState.AddModelError(String.Empty, "هیچ ردیف معتبری برای پردازش وجود ندارد.");
                return View(uploadFile);
            }

            var token = Guid.NewGuid().ToString("N");
            Session[GetPriceImportSessionKey(token)] = rows;
            ViewBag.ImportToken = token;
            ViewBag.PreviewRows = previewRows;
            return View(new UploadFile());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmProductPriceChangeExcel(string importToken)
        {
            var sessionKey = GetPriceImportSessionKey(importToken);
            var rows = Session[sessionKey] as List<PriceImportRow>;
            if (rows == null || rows.Count == 0)
            {
                TempData["PriceImportError"] = "پیش‌نمایش منقضی شده است؛ فایل را دوباره آپلود کنید.";
                return RedirectToAction("ImportProductPriceChangeExcel");
            }

            try
            {
                using (var db = new DatabaseContext())
                using (var transaction = db.Database.BeginTransaction())
                {
                    foreach (var row in rows)
                    {
                        var products = db.Products.Where(p => p.Id == row.ParentProductId || p.ParentId == row.ParentProductId).ToList();
                        if (!products.Any(p => p.Id == row.ParentProductId && p.ParentId == null))
                            throw new InvalidOperationException("محصول Parent با شناسه " + row.ParentProductId + " پیدا نشد.");

                        var hasDiscount = row.DiscountedPrice < row.Price;
                        var discountPercent = CalculateDiscountPercent(row.Price, row.DiscountedPrice);
                        foreach (var product in products)
                        {
                            var oldPrice = product.Amount ?? 0;
                            if (oldPrice != row.Price)
                            {
                                db.ProductPriceChangeHistories.Add(new ProductPriceChangeHistory
                                {
                                    ProductId = product.Id,
                                    OldPrice = oldPrice,
                                    NewPrice = row.Price,
                                    CreationDate = DateTime.Now,
                                    IsActive = true,
                                    IsDeleted = false
                                });
                            }

                            product.Amount = row.Price;
                            product.IsInPromotion = hasDiscount;
                            product.DiscountAmount = hasDiscount ? (decimal?)row.DiscountedPrice : null;
                            product.DiscountPercent = hasDiscount ? (decimal?)discountPercent : null;
                            product.LastModifiedDate = DateTime.Now;
                        }
                    }

                    db.SaveChanges();
                    transaction.Commit();
                }

                Session.Remove(sessionKey);
                return RedirectToAction("ImportProductPriceChangeExcel", new { successfull = true });
            }
            catch (Exception ex)
            {
                TempData["PriceImportError"] = "هیچ تغییری ذخیره نشد. خطا: " + ex.Message;
                return RedirectToAction("ImportProductPriceChangeExcel");
            }
        }

        public ActionResult DownloadProductPriceTemplate()
        {
            using (var workbook = new XLWorkbook())
            using (var stream = new MemoryStream())
            {
                var sheet = workbook.Worksheets.Add("Products");
                sheet.Cell(1, 1).Value = "ParentProductId";
                sheet.Cell(1, 2).Value = "Price";
                sheet.Cell(1, 3).Value = "DiscountedPrice";
                sheet.Cell(1, 4).Value = "DiscountPercent";
                sheet.Range(1, 1, 1, 4).Style.Font.Bold = true;
                sheet.Columns().AdjustToContents();
                workbook.SaveAs(stream);
                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "black-friday-product-prices.xlsx");
            }
        }

        private static bool TryReadLong(IXLCell cell, out long value)
        {
            if (cell.TryGetValue(out value)) return true;
            return Int64.TryParse(cell.GetString().Replace(",", "").Trim(), out value);
        }

        private static bool TryReadDecimal(IXLCell cell, out decimal value)
        {
            if (cell.TryGetValue(out value)) return true;
            return Decimal.TryParse(cell.GetString().Replace(",", "").Trim(), out value);
        }

        private static decimal CalculateDiscountPercent(decimal price, decimal discountedPrice)
        {
            if (price <= 0 || discountedPrice >= price) return 0;
            return Math.Round(((price - discountedPrice) * 100m) / price, 2, MidpointRounding.AwayFromZero);
        }

        private static string GetPriceImportSessionKey(string token)
        {
            return "ProductPriceImport:" + (token ?? String.Empty);
        }

        public class PriceImportRow
        {
            public int RowNumber { get; set; }
            public long ParentProductId { get; set; }
            public decimal Price { get; set; }
            public decimal DiscountedPrice { get; set; }
            public decimal SuppliedDiscountPercent { get; set; }
        }

        public class PriceImportPreviewRow : PriceImportRow
        {
            public string ParentTitle { get; set; }
            public int ProductCount { get; set; }
            public decimal? CurrentPrice { get; set; }
            public decimal CalculatedDiscountPercent { get; set; }
            public bool HasPercentWarning { get; set; }
            public bool IsPriceDecrease { get; set; }
        }




        public ActionResult SendSms(bool successfull = false)
        {
            UploadFileSendSmsViewModel uploadFile = new UploadFileSendSmsViewModel();
            if (successfull == true)
            {
                ViewBag.Successful = true;
            }
            return View(uploadFile);
        }

        [HttpPost]
        public ActionResult SendSms(UploadFileSendSmsViewModel uploadFile)
        {
            if (ModelState.IsValid)
            {
                if (uploadFile.ExcelFile.ContentLength > 0)
                {
                    if (uploadFile.ExcelFile.FileName.EndsWith(".xlsx") || uploadFile.ExcelFile.FileName.EndsWith(".xls"))
                    {
                        XLWorkbook Workbook;
                        try
                        {
                            Workbook = new XLWorkbook(uploadFile.ExcelFile.InputStream);
                        }
                        catch (Exception ex)
                        {
                            ModelState.AddModelError(String.Empty, $"Check your file. {ex.Message}");
                            return View();
                        }
                        IXLWorksheet WorkSheet = null;
                        try
                        {
                            WorkSheet = Workbook.Worksheet("Sheet1");

                        }
                        catch
                        {
                            ModelState.AddModelError(String.Empty, "sheet not found!");
                            return View();
                        }
                        WorkSheet.FirstRow().Delete();//if you want to remove ist row

                        Sms sms = new Sms()
                        {
                            CreationDate = DateTime.Now,
                            IsActive = true,
                            IsDeleted = false,
                            Message = uploadFile.Message,
                            Source = uploadFile.Source,
                        };
                        _service._sms.Add(sms);

                        foreach (var row in WorkSheet.RowsUsed())
                        {
                            try
                            {
                                //phoneNumber
                                var phoneNumber = row.Cell(1).Value.ToString();
                             

                                //name
                                var name = row.Cell(2).Value.ToString();


                                SmsReciever smsReciever = new SmsReciever()
                                {
                                    SmsId = sms.Id,
                                    PhoneNumber = phoneNumber,
                                    Name = name,
                                    IsActive = true,
                                    IsDeleted = false,
                                    CreationDate = DateTime.Now
                                };
                                _service._smsReciever.Add(smsReciever);

                                global::Helpers.SendSms.SendAdsByPattern(phoneNumber,name);
                            }
                            catch (Exception ex)
                            {
                                ModelState.AddModelError(String.Empty, "مشکلی در به روزرسانی قیمت ها به وجود آمده");
                                return View();
                            }
                        }

                        return RedirectToAction("ImportProductPriceChangeExcel", new { successfull = true });

                    }
                    else
                    {
                        ModelState.AddModelError(String.Empty, "Only .xlsx and .xls files are allowed");
                        return View();
                    }
                }
                else
                {
                    ModelState.AddModelError(String.Empty, "Not a valid file");
                    return View();
                }
            }
            return View();
        }




        public ActionResult ImportProductDiscount(bool successfull = false)
        {
            UploadFile uploadFile = new UploadFile();
            if (successfull == true)
            {
                ViewBag.Successful = true;
            }
            return View(uploadFile);
        }

        [HttpPost]
        public ActionResult ImportProductDiscount(UploadFile UploadFile)
        {
            if (ModelState.IsValid)
            {
                if (UploadFile.ExcelFile.ContentLength > 0)
                {
                    if (UploadFile.ExcelFile.FileName.EndsWith(".xlsx") || UploadFile.ExcelFile.FileName.EndsWith(".xls"))
                    {
                        XLWorkbook Workbook;
                        try
                        {
                            Workbook = new XLWorkbook(UploadFile.ExcelFile.InputStream);
                        }
                        catch (Exception ex)
                        {
                            ModelState.AddModelError(String.Empty, $"Check your file. {ex.Message}");
                            return View();
                        }
                        IXLWorksheet WorkSheet = null;
                        try
                        {
                            WorkSheet = Workbook.Worksheet("Sheet1");

                        }
                        catch
                        {
                            ModelState.AddModelError(String.Empty, "sheet not found!");
                            return View();
                        }
                        WorkSheet.FirstRow().Delete();//if you want to remove ist row


                        foreach (var row in WorkSheet.RowsUsed())
                        {
                            try
                            {
                               

                                //ProductId - parentId
                                var rowValue3 = row.Cell(1).Value.ToString();
                                long productParentId = 0;
                                long.TryParse(rowValue3, out productParentId);

                                //discount percent
                                var rowValue4 = row.Cell(3).Value.ToString();
                                decimal discountPercent = 0;

                                if (!string.IsNullOrEmpty(rowValue4))
                                {
                                    decimal.TryParse(rowValue4, out discountPercent);
                                }

                                var products = _service._product.GetActiveEntites(p => p.Id == productParentId || p.ParentId == productParentId);
                                foreach (var product in products)
                                {
                                    if (discountPercent > 0)
                                    {
                                        product.DiscountPercent = discountPercent;
                                        product.DiscountAmount = product.Amount - (product.Amount * (discountPercent / 100));
                                        product.IsInPromotion = true;

                                        _service._product.Update(product);

                                    }
                                }

                            }
                            catch (Exception ex)
                            {
                                ModelState.AddModelError(String.Empty, "مشکلی در به روزرسانی قیمت ها به وجود آمده");
                                return View();
                            }
                        }

                        return RedirectToAction("ImportProductPriceChangeExcel", new { successfull = true });

                    }
                    else
                    {
                        ModelState.AddModelError(String.Empty, "Only .xlsx and .xls files are allowed");
                        return View();
                    }
                }
                else
                {
                    ModelState.AddModelError(String.Empty, "Not a valid file");
                    return View();
                }
            }
            return View();
        }
    }
}
