using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Enums
{
    public enum FactorType
    {
        [Display(Name = "فاکتور آدرس")]
        FactorAddress = 1,
        [Display(Name = "فاکتور کامل فروش")]
        FullOrderFactor = 2
    }
}
