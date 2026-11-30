using BeautyEshop.Models.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Services.IService
{
    public interface IProductService
    {
        List<Product> GetProductChildrenByParentId(long id);
        // برای صفحه‌ی لیست محصولات: IQueryable برمی‌گردونن (نه List) تا هم Brand/رنگ‌ها
        // eager-load بشن (رفع N+1)، هم Sort/Skip/Take روی خودِ کوئری دیتابیس اعمال بشه
        // (نه بعد از لود کل محصولات دسته توی حافظه)
        IQueryable<Product> GetProductListLvl3(long productGroupId);
        IQueryable<Product> GetProductListLvl2(long productGroupId);
        IQueryable<Product> GetProductListLvl1(long productGroupId);
        IQueryable<Product> GetSortedProductsQueryable(IQueryable<Product> products, string sort);
        List<Product> GetProductListBySearch(string searchParam);
        List<Product> GetSortedProdutcs(List<Product> products , string sort);
    }
}
