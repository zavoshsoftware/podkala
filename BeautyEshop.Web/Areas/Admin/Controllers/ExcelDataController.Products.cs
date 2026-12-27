using BeautyEshop.Models;
using BeautyEshop.Models.Entities.Product;
using BeautyEshop.Web.ViewModels.Admin;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public partial class ExcelDataController
    {
        [HttpGet]
        public ActionResult ImportProductsExcel()
        {
            return View(new UploadFile());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ImportProductsExcel(UploadFile uploadFile, string operation)
        {
            var file = uploadFile?.ExcelFile;
            if (file == null || file.ContentLength <= 0 ||
                !String.Equals(Path.GetExtension(file.FileName), ".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("", "فایل محصولات را با فرمت xlsx انتخاب کنید.");
                return View(uploadFile);
            }

            List<NewProductRow> rows;
            try
            {
                rows = ReadNewProducts(file.InputStream);
            }
            catch (InvalidDataException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(uploadFile);
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "فایل اکسل قابل خواندن نیست. ساختار فایل را با نمونه مقایسه کنید.");
                return View(uploadFile);
            }

            try
            {
                using (var db = new DatabaseContext())
                using (var transaction = operation == "import" ? db.Database.BeginTransaction(IsolationLevel.Serializable) : null)
                {
                    var children = rows.Where(r => r.Product.ParentId.HasValue).ToList();
                    var parentIds = children.Select(r => r.Product.ParentId.Value).Distinct().ToList();
                    var parents = db.Products.Where(p => parentIds.Contains(p.Id) && p.ParentId == null && !p.IsDeleted)
                        .ToDictionary(p => p.Id);
                    foreach (var child in children.Where(r => !parents.ContainsKey(r.Product.ParentId.Value)))
                        ModelState.AddModelError("", $"ردیف {child.Number} — محصول والد با شناسهٔ {child.Product.ParentId} در سایت پیدا نشد یا خودش فرزند است.");

                    if (!ModelState.IsValid) return View(uploadFile);
                    ViewBag.ParentCount = rows.Count - children.Count;
                    ViewBag.ChildCount = children.Count;
                    if (transaction == null) return View(uploadFile);

                    SaveNewProducts(db, rows, parents);
                    transaction.Commit();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Product Excel import: {0}", ex);
                ModelState.AddModelError("", "ثبت محصولات انجام نشد. اطلاعات فایل و اتصال به پایگاه داده را بررسی کنید.");
                return View(uploadFile);
            }

            TempData["ProductImportSuccess"] = $"ثبت {ViewBag.ParentCount} محصول والد و {ViewBag.ChildCount} محصول فرزند انجام شد.";
            return RedirectToAction("ImportProductsExcel");
        }

        private static void SaveNewProducts(DatabaseContext db, List<NewProductRow> rows, Dictionary<long, Product> parents)
        {
            var groups = db.ProductGroups.Where(g => g.IsActive && !g.IsDeleted).ToList();
            var brands = db.Brands.Where(b => b.IsActive && !b.IsDeleted).ToList();
            var colors = db.Colors.Where(c => c.IsActive && !c.IsDeleted).ToList();
            var now = DateTime.Now;
            foreach (var row in rows)
            {
                var product = row.Product;
                if (product.ParentId.HasValue)
                {
                    var parent = parents[product.ParentId.Value];
                    product.ProductGroupId = parent.ProductGroupId;
                    product.BrandId = parent.BrandId;
                    var color = colors.FirstOrDefault(c => c.Title == product.Title);
                    if (color == null)
                    {
                        color = new Color { Title = product.Title, IsActive = true, CreationDate = now };
                        colors.Add(color);
                    }
                    product.Color = color;
                }
                else
                {
                    product.ProductGroupId = groups.FirstOrDefault(g => g.Title == row.Group)?.Id;
                    product.BrandId = brands.FirstOrDefault(b => b.Title == row.Brand)?.Id;
                }
            }
            db.Products.AddRange(rows.Select(r => r.Product));
            db.SaveChanges();

            if (parents.Count == 0) return;
            var ids = parents.Keys.ToList();
            var totals = db.Products.Where(p => p.ParentId.HasValue && ids.Contains(p.ParentId.Value) && !p.IsDeleted && p.IsActive)
                .GroupBy(p => p.ParentId.Value).Select(g => new { Id = g.Key, Quantity = g.Sum(p => p.Quantity) }).ToList();
            foreach (var total in totals)
            {
                var parent = parents[total.Id];
                parent.Quantity = total.Quantity;
                parent.IsAvailable = total.Quantity > 0;
                parent.LastModifiedDate = now;
            }
            db.SaveChanges();
        }

        private static List<NewProductRow> ReadNewProducts(Stream stream)
        {
            var rows = new List<NewProductRow>();
            var now = DateTime.Now;
            using (var workbook = new XLWorkbook(stream))
            {
                var sheet = workbook.Worksheets.FirstOrDefault();
                if (sheet == null || sheet.LastColumnUsed()?.ColumnNumber() > 8)
                    throw new InvalidDataException("فایل باید مطابق نمونه فقط شامل ستون‌های A تا H باشد.");

                foreach (var row in sheet.RowsUsed().Where(r => r.RowNumber() > 1))
                {
                    var number = row.RowNumber();
                    Func<int, string> read = column => row.Cell(column).GetString().Trim();
                    var type = read(1).ToLowerInvariant();
                    var child = type == "فرزند" || type == "variation";
                    if (!child && type != "والد" && type != "simple")
                        throw new InvalidDataException($"ردیف {number} — نوع محصول باید والد یا فرزند باشد.");

                    var title = read(2);
                    if (title.Length == 0 || title.Length > 500)
                        throw new InvalidDataException($"ردیف {number} — نام محصول باید بین ۱ تا ۵۰۰ حرف باشد.");

                    long? parentId = null;
                    if (child)
                    {
                        var id = NormalizeProductNumber(read(7));
                        if (id.StartsWith("id:", StringComparison.OrdinalIgnoreCase)) id = id.Substring(3).Trim();
                        if (!long.TryParse(id, NumberStyles.None, CultureInfo.InvariantCulture, out var value) || value <= 0)
                            throw new InvalidDataException($"ردیف {number} — شناسهٔ عددی محصول مادر را در ستون G وارد کنید.");
                        parentId = value;
                    }
                    else if (read(7) != "")
                        throw new InvalidDataException($"ردیف {number} — برای والد، ستون مادر (G) باید خالی باشد.");

                    var quantity = ReadProductNumber(read(3), number, "موجودی") ?? 0;
                    var price = ReadProductNumber(read(5), number, "قیمت عادی");
                    var sale = ReadProductNumber(read(4), number, "قیمت فروش ویژه");
                    if (quantity > int.MaxValue || quantity != decimal.Truncate(quantity))
                        throw new InvalidDataException($"ردیف {number} — موجودی باید عدد صحیح باشد.");
                    if (!price.HasValue || sale > price)
                        throw new InvalidDataException($"ردیف {number} — قیمت عادی الزامی است و نباید کمتر از قیمت فروش ویژه باشد.");

                    var product = new Product
                    {
                        Title = title,
                        UrlParam = "product-" + Guid.NewGuid().ToString("N"),
                        ParentId = parentId,
                        Quantity = quantity,
                        IsAvailable = quantity > 0,
                        Amount = price,
                        DiscountAmount = sale,
                        DiscountPercent = sale.HasValue ? CalculateDiscountPercent(price.Value, sale.Value) : (decimal?)null,
                        IsInPromotion = sale.HasValue,
                        IsActive = true,
                        IsDeleted = false,
                        CreationDate = now,
                        SitemapLastModified = now
                    };

                    rows.Add(new NewProductRow
                    {
                        Number = number,
                        Product = product,
                        Group = read(6).Split(',')[0].Split('>').Last().Trim(),
                        Brand = read(8).Split(',')[0].Trim()
                    });
                }
            }
            if (rows.Count == 0) throw new InvalidDataException("فایل فاقد ردیف محصول است.");
            return rows;
        }

        private static string NormalizeProductNumber(string text)
        {
            for (var i = 0; i < 10; i++)
                text = text.Replace((char)('۰' + i), (char)('0' + i)).Replace((char)('٠' + i), (char)('0' + i));
            return text.Replace("٬", ",").Replace('٫', '.');
        }

        private static decimal? ReadProductNumber(string text, int row, string field)
        {
            if (text == "") return null;
            var value = NormalizeProductNumber(text);
            if (!System.Text.RegularExpressions.Regex.IsMatch(value, @"^(?:[0-9]+|[0-9]{1,3}(?:,[0-9]{3})+)(?:\.[0-9]{1,4})?$") ||
                !decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount) || amount > 922337203685477.5807m)
                throw new InvalidDataException($"ردیف {row} — {field} معتبر نیست.");
            return amount;
        }

        private class NewProductRow
        {
            public int Number { get; set; }
            public Product Product { get; set; }
            public string Group { get; set; }
            public string Brand { get; set; }
        }
    }
}
