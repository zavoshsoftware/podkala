using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BeautyEshop.Models;
using BeautyEshop.Models.Entities.Content;
using BeautyEshop.Models.Entities.Product;
using BeautyEshop.Web.ViewModels;
using BeautyEshop.Web.ViewModels.Order;


//using ViewModels;

namespace BeautyEshop.Web.Helpers
{
    public class BaseViewModelHelper
    {
        private DatabaseContext db = new DatabaseContext();

        [OutputCache(Duration = 3600, VaryByParam = "none")]
        public List<MenuProductGroup> GetMenuProductGroup()
        {
            List<MenuProductGroup> menuItems = new List<MenuProductGroup>();

            List<ProductGroup> productGroups = db.ProductGroups
                .Where(c => c.ParentId == null && c.IsDeleted == false && c.IsActive).OrderBy(c => c.Order).ToList();

            foreach (ProductGroup productGroup in productGroups)
            {
                List<ProductGroup> simpleGroups = new List<ProductGroup>();

                //if (!db.ProductGroups.Any(c =>
                //    c.Parent.ParentId == productGroup.Id && c.IsDeleted == false && c.IsActive))
                    
                    menuItems.Add(new MenuProductGroup()
                    {
                        ParentProductGroup = productGroup,
                        ChildProductGroups = GetChildren(productGroup.Id),

                    });
            }
            return menuItems;
        }
        [OutputCache(Duration = 3600, VaryByParam = "none")]
        public List<PopularProductGroup> GetPopularProductGroup()
        {
            List<ProductGroup> productGroups = db.ProductGroups
                .Where(c => c.IsPopularCategory&& c.IsDeleted == false && c.IsActive).OrderBy(c => c.Order).ToList();

            List<PopularProductGroup> result = new List<PopularProductGroup>();
            foreach (ProductGroup productGroup in productGroups)
            {
                 
                    result.Add(new PopularProductGroup()
                    {
                     Title = productGroup.Title,
                     Url = GetProductCategoryUrl(productGroup)
                    });
            }
            return result;
        }

        public string GetProductCategoryUrl(ProductGroup productGroup)
        {
            if (productGroup.ParentId == null)
                return "/category/" + productGroup.UrlParam;
            else
            {
                if (productGroup.Parent.ParentId == null)
                {
                    return "/category/"+productGroup.Parent.UrlParam+"/" + productGroup.UrlParam;
                }
                else
                {
                    return "/category/" + productGroup.Parent.Parent.UrlParam +"/"+ productGroup.Parent.UrlParam + "/" + productGroup.UrlParam;

                }
            }
        }
        public List<ProductGroup> GetChildren(long parentId)
        {
            List<MenuProductGroup> children = new List<MenuProductGroup>();

            List<ProductGroup> productGroups = db.ProductGroups
                .Where(c => c.ParentId == parentId && c.IsDeleted == false && c.IsActive).OrderBy(c => c.Order).ToList();


            //foreach (ProductGroup productGroup in productGroups)
            //{

            //        List<ProductGroup> childProductGroups = db.ProductGroups
            //            .Where(c => c.ParentId == productGroup.Id && c.IsDeleted == false && c.IsActive)
            //            .OrderBy(c => c.Order).ToList();

            //        children.Add(new MenuProductGroup()
            //        {
            //            ParentProductGroup = productGroup,
            //            ChildProductGroups = childProductGroups,

            //        });

            //}

            return productGroups;
        }



        public bool GetAuthenticationStatus()
        {
            if (HttpContext.Current.User.Identity.IsAuthenticated)
            {
                return true;
            }
            return false;
        }

        public string GetAuthenticateUserName()
        {
            if (HttpContext.Current.User.Identity.IsAuthenticated)
            {
                var identity = (System.Security.Claims.ClaimsIdentity)HttpContext.Current.User.Identity;
                string name = identity.FindFirst(System.Security.Claims.ClaimTypes.Surname)?.Value;
                return name;
            }
            return "ورود";
        }
        public string GetRoleTitle()
        {
            if (HttpContext.Current.User.Identity.IsAuthenticated)
            {
                var identity = (System.Security.Claims.ClaimsIdentity)HttpContext.Current.User.Identity;
                string role = identity.FindFirst(System.Security.Claims.ClaimTypes.Role).Value;
                return role;
            }
            return "";
        }
        public int GetBasketCount( string updatedCookieValue)
        {
            string[] basketItems = null;
            if (string.IsNullOrEmpty(updatedCookieValue))
            {
                basketItems = GetCookie(null);
            }
            else
            {
                basketItems = GetCookie(updatedCookieValue);
            }

            if (basketItems == null)
            {
                return 0;
            }

            int productCount = 0;

            for (int i = 0; i < basketItems.Length - 1; i++)
            {
                string[] productItem = basketItems[i].Split('^');

                if (productItem[1] != "undefined" && productItem[1] != "0" && productItem[1] != "")
                {
                    int qty = Convert.ToInt32(productItem[1]);

                    if (qty > 0)
                    {
                        productCount++;
                    }
                }
            }

            return productCount;
        }

        public string[] GetCookie(string updatedCookieValue)
        {
            string cookievalue = null;
            if (HttpContext.Current.Request.Cookies["basket-Zhean"] != null)
            {
                if (string.IsNullOrEmpty(updatedCookieValue))
                {
                    cookievalue = HttpContext.Current.Request.Cookies["basket-Zhean"].Value;
                }
                else
                {
                    cookievalue = updatedCookieValue;
                }
                string[] basketItems = cookievalue.Split('/');

                return basketItems;
            }

            return null;
        }


    }
}