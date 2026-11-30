using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Api_ViewModels




{


    public class MessageViewModel
    { 
        /// <summary>
        /// شناسه اتفاقی که افتاده / خطا یا مورد انجام شده
        /// </summary>
        public int Code { get; set; }
        public string Description { get; set; }
    }
}