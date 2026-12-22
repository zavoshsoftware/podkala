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
            List<ProductGroup> productGroups = db.ProductGroups
                .Where(group => !group.IsDeleted && group.IsActive && group.UrlParam != null && group.UrlParam.Trim() != "")
                .OrderBy(group => group.Order).ThenBy(group => group.Id).ToList();
            var groupsByParent = productGroups.ToLookup(group => group.ParentId);

            return groupsByParent[null].Select(group => new MenuProductGroup
            {
                ParentProductGroup = group,
                ChildProductGroups = groupsByParent[group.Id]
                    .SelectMany(child => new[] { child }.Concat(groupsByParent[child.Id])).ToList()
            }).ToList();
        }
        [OutputCache(Duration = 3600, VaryByParam = "none")]
        public List<PopularProductGroup> GetPopularProductGroup()
        {
            List<ProductGroup> productGroups = db.ProductGroups
                .Include(group => group.Parent.Parent)
                .Where(group => group.IsPopularCategory && !group.IsDeleted && group.IsActive)
                .OrderBy(group => group.Order).ThenBy(group => group.Id).ToList();

            return productGroups.Where(HasCategoryUrl).Select(group => new PopularProductGroup
            {
                Title = group.Title,
                Description = group.MetaDescriptionTag,
                Url = GetProductCategoryUrl(group)
            }).ToList();
        }

        public static bool HasCategoryUrl(ProductGroup group)
        {
            var depth = 0;
            for (var current = group; current != null; current = current.Parent)
            {
                if (++depth > 3 || !current.IsActive || current.IsDeleted || string.IsNullOrWhiteSpace(current.UrlParam))
                    return false;
            }
            return true;
        }

        public static string GetProductCategoryUrl(ProductGroup productGroup)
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

                if (productItem.Length == 2 && int.TryParse(productItem[1], out int quantity) && quantity > 0)
                    productCount++;
            }

            return productCount;
        }

        public string[] GetCookie(string updatedCookieValue)
        {
            string cookievalue = null;
            if (HttpContext.Current.Request.Cookies["basket-podkala"] != null)
            {
                if (string.IsNullOrEmpty(updatedCookieValue))
                {
                    cookievalue = HttpContext.Current.Request.Cookies["basket-podkala"].Value;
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
