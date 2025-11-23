using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Persistence.Repositories
{
    public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        private readonly StoreDbContext dbContext;

        public GenericRepository(StoreDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public async Task AddAsync(TEntity entity) => await dbContext.Set<TEntity>().AddAsync(entity);

        #region Not Dynamic Specifications
        //public async Task<IEnumerable<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>>? condition = default 
        //    , List<Expression<Func<TEntity , object>>>? Includes = default )
        //{
        //    if(condition is not null)
        //    {
        //        return await dbContext.Set<TEntity>().Where(condition).ToListAsync();
        //    }
        //    if(Includes is not null)
        //    {
        //        IQueryable<TEntity> EntryPoint = dbContext.Set<TEntity>();
        //        foreach (var IncludeExp in Includes)
        //        {
        //            EntryPoint = EntryPoint.Include(IncludeExp);
        //        }
        //        return await EntryPoint.ToListAsync();
        //    }
        //    return await dbContext.Set<TEntity>().ToListAsync();
        //}

        #endregion

        public async Task<IEnumerable<TEntity>> GetAllAsync() => await dbContext.Set<TEntity>().ToListAsync();

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> specifications)
        {
            return await SpecificationsEvaluator.CreateQuery(dbContext.Set<TEntity>(), specifications).ToListAsync();
        }
        public async Task<TEntity?> GetByIdAsync(TKey id) => await dbContext.Set<TEntity>().FindAsync(id);

        public async Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> specifications)
        {
            return await SpecificationsEvaluator.CreateQuery(dbContext.Set<TEntity>(), specifications)
                .FirstOrDefaultAsync();
        }

        public void Remove(TEntity entity) => dbContext.Set<TEntity>().Remove(entity);

        public void Update(TEntity entity) => dbContext.Set<TEntity>().Update(entity);

        public async Task<int> CountAsync(ISpecifications<TEntity, TKey> specifications)
        {
            return await SpecificationsEvaluator.CreateQuery(dbContext.Set<TEntity>(), specifications)
                .CountAsync();
        }

    }
}
