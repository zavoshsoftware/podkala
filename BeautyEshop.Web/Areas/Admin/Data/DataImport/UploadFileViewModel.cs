using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BeautyEshop.Web.Areas.Admin.Data.DataImport
{
    public class UploadFileViewModel
    {
        [Required]
        public HttpPostedFileBase ExcelFile { get; set; }
    }
}