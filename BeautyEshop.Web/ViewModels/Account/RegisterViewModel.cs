using Services.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Web.ViewModels.Account
{
    public class RegisterViewModel:_BaseViewModel
    {
        [Required(ErrorMessage = "وارد نمودن شماره تلفن همراه اجباری است")]
        public string UserCellNumber { get; set; }
        public string ActivationCode { get; set; }
        public string ReturnUrl { get; set; }
        [Required(ErrorMessage = "وارد نمودن نام اجباری است")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "وارد نمودن نام خانوادگی اجباری است")]
        public string LastName { get; set; }
     

        public string Code { get; set; }
    }
}
