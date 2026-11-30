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
    public class ExcelDataController : BaseAdminController
    {
        public ExcelDataController(ServiceCollections service) : base(service)
        {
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
