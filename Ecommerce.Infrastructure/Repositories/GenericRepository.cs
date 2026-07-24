using Ecommerce.Domin.Contracts;
using Ecommerce.Domin.Entities;
using Ecommerce.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Repositories
{
    public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey>
        where TEntity : BaseEntity<TKey>
    {
        private readonly StoreDbContext dbcontext;

        public GenericRepository(StoreDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }


        public void Add(TEntity entity)
            => dbcontext.Set<TEntity>().Add(entity);

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
            => await dbcontext.Set<TEntity>().ToListAsync();

        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
            => await dbcontext.Set<TEntity>().FindAsync(id , ct);

        public void Remove(TEntity entity)
            => dbcontext.Set<TEntity>().Remove(entity);

        public void Update(TEntity entity)
            => dbcontext.Set<TEntity>().Update(entity);
    }   
}
