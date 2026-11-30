using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BeautyEshop.Web.ViewModels.Admin
{
    public class UploadFile
    {
        [Required]
        public HttpPostedFileBase ExcelFile { get; set; }
    }
}