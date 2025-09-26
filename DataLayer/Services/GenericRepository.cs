using DataLayer;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Xml.Linq;

namespace Accounting.DataLayer.Services
{
    public class GenericRepository<TEntity> where TEntity : class
    {
        private AnbarDari_DBEntities _db;
        private DbSet<TEntity> _dbSet;

        public GenericRepository(AnbarDari_DBEntities db)
        {
            _db = db;
            _dbSet = _db.Set<TEntity>();
        }

        public virtual IEnumerable<TEntity> Get(Expression<Func<TEntity, bool>> where = null)
        {
            IQueryable<TEntity> query = _dbSet;
            if (where != null)
            {
                query = query.Where(where);
            }
            return query.ToList();
        }

        public virtual TEntity GetById(object id)
        {
            return _dbSet.Find(id);
        }
       


        public virtual void Insert(TEntity entity)
        {
            try
            {
                _dbSet.Add(entity);
                Debug.WriteLine($"Entity inserted: {entity}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Insert error: {ex.Message}");
                throw;
            }
        }

        public virtual void Update(TEntity entity)
        {
                _dbSet.Attach(entity);
                _db.Entry(entity).State = EntityState.Modified;
        }

        public virtual void Delete(TEntity entity)
        {
            try
            {
                if (_db.Entry(entity).State == EntityState.Detached)
                {
                    _dbSet.Attach(entity);
                }
                _dbSet.Remove(entity);
                Debug.WriteLine($"Entity deleted: {entity}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Delete error: {ex.Message}");
                throw;
            }
        }
        public virtual IEnumerable<TEntity> GetAll()
        {
            return _dbSet.ToList();
        }
        public virtual void Delete(object Id)
        {
            var entity = GetById(Id);
            Delete(entity);
        }
    }
}