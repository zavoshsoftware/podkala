using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using BeautyEshop.Models.Entities;
namespace Service.IService
{
    public interface IBaseService<TEntity> where TEntity : BaseEntity
    {
        TEntity FirstOrDefault(Expression<Func<TEntity, bool>> predicate);
        bool Any(Expression<Func<TEntity, bool>> predicate);
        IEnumerable<TEntity> GetAll(bool includeNavigationProperties = true);
        IEnumerable<TEntity> GetAll(Expression<Func<TEntity, bool>> where);
        IEnumerable<TEntity> GetAll(params Expression<Func<TEntity, object>>[] includes);
        TEntity GetById(long id, bool include = false);
        OperationResponse Add(TEntity entity);
        OperationResponse Add(TEntity entity, DateTime creationDate);
        OperationResponse Add(IEnumerable<TEntity> entities);
        OperationResponse Update(TEntity entity);
        void Delete(Expression<Func<TEntity, bool>> where);
        OperationResponse Delete(long id);
        OperationResponse Remove(TEntity entity);
        OperationResponse Delete(TEntity entity);
        OperationResponse Disable(long id);
        OperationResponse Enable(long id);
        void Dispose();


        IEnumerable<TEntity> GetActiveEntites(bool includeNavigationProperties = true);
        IEnumerable<TEntity> GetActiveEntites(Expression<Func<TEntity, bool>> where, bool includeNavigationProperties = false);
        IQueryable<TEntity> GetActiveEntites(Expression<Func<TEntity, bool>> where, List<string> includes);

        int Count(Expression<Func<TEntity, bool>> where = null);


        int ActivteCount(Expression<Func<TEntity, bool>> where = null);



    }
}
