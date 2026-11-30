using BeautyEshop.Models.Entities.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BeautyEshop.Web.ViewModels.Account
{
    public class AddressesViewModel
    {
        public List<UserAddress> UserAddresses { get; set; }
        public long Id { get; set; }
        public string Title { get; set; }
        public string PostalCode { get; set; }
        public string PhoneNumber { get; set; }
        public long CityId { get; set; }
        public long ProvinceId { get; set; }
        public string Address { get; set; }
        public string UserFullName { get; set; }
    }
}