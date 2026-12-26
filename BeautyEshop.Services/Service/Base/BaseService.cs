using BeautyEshop.Models.Entities;
using Service.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using BeautyEshop.Models;

namespace Service.Service
{
    public class BaseService<TEntity> : IBaseService<TEntity> where TEntity : BaseEntity
    {
        public readonly DatabaseContext _db;

        public readonly DbSet<TEntity> _dbSet;

        public BaseService(DatabaseContext context)
        {
            _db = context;
            _dbSet = _db.Set<TEntity>();
        }
        //private IQueryable<TEntity> IncludeNavigationProperties(IQueryable<TEntity> query)
        //{
        //    var entityProperties = typeof(TEntity).GetProperties();

        //    foreach (var property in entityProperties)
        //    {
        //        if (IsNavigationProperty(property))
        //        {
        //            query = query.Include(property.Name);
        //        }
        //    }

        //    return query;
        //}

        private bool IsNavigationProperty(PropertyInfo property)
        {
            // Check if the property is a collection navigation property
            var isCollectionNavigationProperty = property.PropertyType.IsGenericType &&
                                                 property.PropertyType.GetGenericTypeDefinition() == typeof(ICollection<>);

            // Check if the property is a reference navigation property (single entity navigation property)
            var isReferenceNavigationProperty = !property.PropertyType.IsValueType &&
                                                property.PropertyType != typeof(string);

            return isCollectionNavigationProperty || isReferenceNavigationProperty;
        }
        public TEntity FirstOrDefault(Expression<Func<TEntity, bool>> predicate)
        {
            IQueryable<TEntity> query = _dbSet;

            // Filter out soft-deleted entities
            query = query.Where(dbs => dbs.IsDeleted == false).Where(predicate);

            // Include related navigation properties
            //query = IncludeNavigationProperties(query);

            return query.FirstOrDefault();
        }

        public bool Any(Expression<Func<TEntity, bool>> predicate)
        {
            IQueryable<TEntity> query = _dbSet;

            // Filter out soft-deleted entities
            return query.Where(dbs => dbs.IsDeleted == false).Any(predicate);

        }

        public IEnumerable<TEntity> GetAll(bool includeNavigationProperties = true)
        {
            IQueryable<TEntity> query = _dbSet;

            // Filter out soft-deleted entities
            query = query.Where(dbs => dbs.IsDeleted == false);

            //if (includeNavigationProperties)
            //{

            //    // Include related navigation properties
            //    query = IncludeNavigationProperties(query);
            //}

            return query.ToList();
        }

        public IEnumerable<TEntity> GetAll(Expression<Func<TEntity, bool>> where)
        {

            // Apply the where filter first
            IQueryable<TEntity> query = _dbSet.Where(where);

            // Filter out soft-deleted entities
            query = query.Where(dbs => dbs.IsDeleted == false);

            // Then include related navigation properties
            //query = IncludeNavigationProperties(query);

            return query.ToList();
        }



        public IEnumerable<TEntity> GetAll(params Expression<Func<TEntity, object>>[] includes)
        {
            foreach (var include in includes) _dbSet.Include(include);

            return _dbSet.Where(dbs => dbs.IsDeleted == false);
        }


        public TEntity GetById(long id, bool include = false)
        {
            IQueryable<TEntity> query = _dbSet;

            // Filter out soft-deleted entities
            query = query.Where(dbs => dbs.IsDeleted == false).Where(qr => qr.Id == id);

            //if (include)
            //{
            //    // Include related navigation properties
            //    query = IncludeNavigationProperties(query);
            //}

            return query.FirstOrDefault();
        }

        public int Count(Expression<Func<TEntity, bool>> where = null)
        {
            // Apply the where filter first
            IQueryable<TEntity> query = _dbSet;

            if (where != null)
            {
                query = query.Where(where);
            }

            return query.Count(dbs => dbs.IsDeleted == false);
        }

        public int ActivteCount(Expression<Func<TEntity, bool>> where = null)
        {
            // Apply the where filter first
            IQueryable<TEntity> query = _dbSet;

            if (where != null)
            {
                query = query.Where(where);
            }

            return query.Count(dbs => dbs.IsDeleted == false && dbs.IsActive == true);
        }

        public OperationResponse Add(TEntity entity)
        {
            return Add(entity, DateTime.Now);
        }

        public OperationResponse Add(TEntity entity, DateTime creationDate)
        {
            try
            {
                entity.IsDeleted = false;
                entity.CreationDate = creationDate;

                _dbSet.Add(entity);
                Save();

                return new OperationResponse(true, "با موفقیت ثبت شد", 200);
            }
            catch (Exception ex)
            {
                // Log the exception details here as needed

                //return new OperationResponse(false, $"خطایی پیش آمده است: {ex.Message}", 500, ex.StackTrace);
                return new OperationResponse(false, $"خطایی پیش آمده است", 500, ex.StackTrace);
            }
        }

        public OperationResponse Add(IEnumerable<TEntity> entities)
        {
            try
            {

                entities.ToList().ForEach(ens => ens.IsDeleted = false);
                entities.ToList().ForEach(ens => ens.CreationDate = DateTime.Now);
                _dbSet.AddRange(entities);
                Save();

                return new OperationResponse(true, "Entity added successfully.", 200);
            }
            catch (Exception ex)
            {
                // Log the exception details here as needed

                return new OperationResponse(false, $"Error: {ex.Message}", 500);
            }
        }

        public void Dispose()
        {
            _db.Dispose();
            GC.SuppressFinalize(this);
        }
        // old update method
        //public OperationResponse Update(TEntity entity)
        //{
        //    try
        //    {

        //        entity.IsDeleted = false;
        //        entity.LastModifiedDate = DateTime.Now;


        //        _db.Entry(entity).State = EntityState.Modified;
        //        Save();

        //        return new OperationResponse(true, "Entity updated successfully.", 200);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception details here as needed
        //        return new OperationResponse(false, $"Error: {ex.Message}", 500);
        //    }
        //}

        public OperationResponse Update(TEntity entity)
        {
            try
            {
                var existingEntity = _db.Set<TEntity>().Find(entity.Id);
                if (existingEntity != null)
                {
                    _db.Entry(existingEntity).CurrentValues.SetValues(entity);
                    existingEntity.LastModifiedDate = DateTime.Now;
                    existingEntity.IsDeleted = false;

                    Save();

                    return new OperationResponse(true, "Entity updated successfully.", 200);
                }
                else
                {
                    return new OperationResponse(false, "Entity not found.", 404);
                }
            }
            catch (Exception ex)
            {
                // Log the exception details here as needed
                return new OperationResponse(false, $"Error: {ex.Message}", 500);
            }
        }
        public OperationResponse Remove(TEntity entity)
        {
            try
            {
                _dbSet.Remove(entity);
                Save();

                return new OperationResponse(true, "Entity removed successfully.", 200);
            }
            catch (Exception ex)
            {
                // Log the exception details here as needed
                return new OperationResponse(false, $"Error: {ex.Message}", 500);
            }
        }

        public OperationResponse Delete(TEntity entity)
        {
            try
            {
                entity.IsDeleted = true;
                entity.DeletionDate = DateTime.Now;


                _db.Entry(entity).State = EntityState.Modified;
                Save();

                return new OperationResponse(true, "Entity Deleted successfully.", 200);
            }
            catch (Exception ex)
            {
                // Log the exception details here as needed
                return new OperationResponse(false, $"Error: {ex.Message}", 500);
            }
        }

        public OperationResponse Delete(long id)
        {
            try
            {
                var entity = GetById(id);
                entity.IsDeleted = true;
                entity.DeletionDate = DateTime.Now;


                _db.Entry(entity).State = EntityState.Modified;
                Save();

                return new OperationResponse(true, "Entity Deleted successfully.", 200);
            }
            catch (Exception ex)
            {
                // Log the exception details here as needed
                return new OperationResponse(false, $"Error: {ex.Message}", 500);
            }
        }

        public OperationResponse Disable(long id)
        {
            try
            {
                var entity = GetById(id);
                entity.IsActive = false;
                Save();

                return new OperationResponse(true, "Entity removed successfully.", 200);
            }
            catch (Exception ex)
            {
                // Log the exception details here as needed
                return new OperationResponse(false, $"Error: {ex.Message}", 500);
            }
        }

        public OperationResponse Enable(long id)
        {
            try
            {
                var entity = GetById(id);
                entity.IsActive = true;
                Save();

                return new OperationResponse(true, "Entity removed successfully.", 200);
            }
            catch (Exception ex)
            {
                // Log the exception details here as needed
                return new OperationResponse(false, $"Error: {ex.Message}", 500);
            }
        }

        public void Delete(Expression<Func<TEntity, bool>> where)
        {

            var objects = _dbSet.Where<TEntity>(where).AsEnumerable();
            foreach (var obj in objects)
            {
                obj.IsDeleted = true;
                obj.LastModifiedDate = DateTime.Now;
                this.Update(obj);
            }

        }

        private void Save() => _db.SaveChanges();






        public IEnumerable<TEntity> GetActiveEntites(bool includeNavigationProperties = true)
        {
            IQueryable<TEntity> query = _dbSet;

            // Filter out soft-deleted entities
            query = query.Where(dbs => dbs.IsDeleted == false && dbs.IsActive == true);


            return query.ToList();
        }

        public IEnumerable<TEntity> GetActiveEntites(Expression<Func<TEntity, bool>> where, bool includeNavigationProperties = false)
        {

            // Apply the where filter first
            IQueryable<TEntity> query = _dbSet.Where(where);

            // Filter out soft-deleted entities
            query = query.Where(dbs => dbs.IsDeleted == false && dbs.IsActive == true);

            // Include related navigation properties
            //if (includeNavigationProperties)
            //{
            //    query = IncludeNavigationProperties(query);
            //}


            return query.ToList();
        }

        public virtual IQueryable<TEntity> GetActiveEntites(Expression<Func<TEntity, bool>> where, List<string> includes)
        {

            // Apply the where filter first
            IQueryable<TEntity> query = _dbSet.Where(where);

            // Filter out soft-deleted entities
            query = query.Where(dbs => dbs.IsDeleted == false && dbs.IsActive == true);

            foreach (string include in includes)
            {
                query = query.Include(include);
            }


            return query;
        }
    }
}
