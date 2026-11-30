using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BeautyEshop.Web.Areas.Admin.Data.DataImport;
using ClosedXML.Excel;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class DataImportController : BaseAdminController
    {

        public DataImportController(ServiceCollections service) : base(service)
        {
        }

        public ActionResult Import()
        {
            UploadFileViewModel uploadFile = new UploadFileViewModel();
            return View(uploadFile);
        }

        [HttpPost]
        public ActionResult Import(UploadFileViewModel UploadFile)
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

  
                        int i = 1;
                        foreach (var row in WorkSheet.RowsUsed())
                        {
                            UpdateProductGroupUrlParam(Int64.Parse(row.Cell(1).Value.ToString()),
                                row.Cell(3).Value.ToString());

                            i++;
                        }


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


        public void UpdateProductPrice(long productId, decimal amount)
        {
            var product = _service._product.GetById(productId);

            if (product != null)
            {
                product.Amount = amount;
                _service._product.Update(product);

                var childs = _service._product.GetActiveEntites(c => c.ParentId == productId).ToList();
             
                foreach (var child in childs)
                {
                    child.Amount = amount;
                    _service._product.Update(child);
                }
            }
        }


        public void UpdateProductGroupUrlParam(long productGroupId, string urlParam)
        {
            var productGroup = _service._productGroup.GetById(productGroupId);

            if (productGroup != null)
            {
                productGroup.UrlParam = urlParam.Trim();
                _service._productGroup.Update(productGroup);
            }
        }
    }
}