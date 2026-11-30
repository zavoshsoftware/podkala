using BeautyEshop.Web.ViewModels.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;

namespace BeautyEshop.Web.Helpers
{
    public class ProductHelper
    {
        private readonly int _productPagination = Convert.ToInt32(WebConfigurationManager.AppSettings["productPaginationSize"]);
        public List<_PageItem> GetPagination(int productCount, int? pageId)
        {
            List<_PageItem> result = new List<_PageItem>();

            int pageNumbers = (int)Math.Ceiling(productCount / (double)_productPagination);
            int currentPage = pageId ?? 1;

            // تعداد صفحات قابل نمایش قبل و بعد از صفحه جاری
            int pagesAroundCurrent = 1; // تعداد صفحات اطراف صفحه جاری که نمایش می‌دهیم

            // اضافه کردن صفحه اول
            if (currentPage > 2)
            {
                result.Add(new _PageItem { PageId = 1, IsCurrentPage = false });
                if (currentPage > 3)
                {
                    result.Add(new _PageItem { PageId = -1, IsCurrentPage = false }); // برای "..."
                }
            }

            // اضافه کردن صفحات اطراف صفحه جاری
            for (int i = Math.Max(1, currentPage - pagesAroundCurrent); i <= Math.Min(pageNumbers, currentPage + pagesAroundCurrent); i++)
            {
                result.Add(new _PageItem { PageId = i, IsCurrentPage = (i == currentPage) });
            }

            // اضافه کردن صفحه آخر
            if (currentPage < pageNumbers - 1)
            {
                if (currentPage < pageNumbers - 2)
                {
                    result.Add(new _PageItem { PageId = -1, IsCurrentPage = false }); // برای "..."
                }
                result.Add(new _PageItem { PageId = pageNumbers, IsCurrentPage = false });
            }

            return result;
        }



    }
}