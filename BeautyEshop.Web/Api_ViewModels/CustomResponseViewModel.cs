using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Api_ViewModels
{


    public class CustomResponseViewModel
    {
        public CustomResponseViewModel()
        {
            Messages = new List<MessageViewModel>();
            Extra = new object();
        }
        /// <summary>
        /// آیا درخواست به درستی انجام شده است
        /// </summary>
        public bool Ok { get; set; }
        /// <summary>
        /// پیام هایی که برنامه برمیگرداند
        /// </summary>
        public List<MessageViewModel> Messages { get; set; }
        /// <summary>
        /// اطلاعات اضافی که توسط درخواست کننده خواسته شده است
        /// </summary>
        public object Extra { get; set; }
    }
}