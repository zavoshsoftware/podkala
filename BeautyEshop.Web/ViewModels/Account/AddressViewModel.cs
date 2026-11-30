
using Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Owin.BuilderProperties;

namespace BeautyEshop.Web.ViewModels.Account
{
    public class AddressViewModel : BaseDto
    {
        public List<Address> Addresses { get; set; }
    }
}
