using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BeautyEshop.Web.Areas.Admin.Data.DataImport
{
    public class UploadFileSendSmsViewModel
    {
        [Required]
        public HttpPostedFileBase ExcelFile { get; set; }

        public string Message { get; set; }
        public string Source { get; set; }
    }
}