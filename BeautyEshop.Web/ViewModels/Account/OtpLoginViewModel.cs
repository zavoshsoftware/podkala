using Services.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Web.ViewModels.Account
{
    public class OtpLoginViewModel:_BaseViewModel
    {
        [Required(ErrorMessage = "وارد نمودن شماره تلفن همراه اجباری است")]
        public string UserCellNumber { get; set; }
        public string ReturnUrl { get; set; }
    }
}
