using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Domain.Interfaces;
using eVote360.Infraestructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace eVote360.Infraestructure.Persistence.Repositories
{
    //Las entidades PuestoElectivo y Candidato utilizan esta clase tal cual
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
    {
        private readonly eVote360Context _context;

        public GenericRepository(eVote360Context context)
        {
            _context = context;
        }
        public virtual async Task<TEntity?> AddAsync(TEntity entity)
        {
            await _context.Set<TEntity>().AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }
        public virtual async Task<List<TEntity>?> AddRangeAsync(List<TEntity> entities)
        {
            await _context.Set<TEntity>().AddRangeAsync(entities);
            await _context.SaveChangesAsync();
            return entities;
        }
        public virtual async Task<TEntity?> UpdateAsync(int id, TEntity entity)
        {
            var entry = await _context.Set<TEntity>().FindAsync(id);

            if (entry != null)
            {
                _context.Entry(entry).CurrentValues.SetValues(entity);
                await _context.SaveChangesAsync();
                return entry;
            }

            return null;
        }

        public virtual async Task<List<TEntity>> GetAllList()
        {
            return await _context.Set<TEntity>().ToListAsync(); //EF - immediate execution
        }

        public virtual async Task<List<TEntity>> GetAllListWithInclude(List<string> properties)
        {
            var query = _context.Set<TEntity>().AsQueryable();

            foreach (var property in properties)
            {
                query = query.Include(property);
            }

            return await query.ToListAsync(); //EF - immediate execution
        }
        public virtual async Task<TEntity?> GetById(int id)
        {
            return await _context.Set<TEntity>().FindAsync(id);
        }
        public virtual IQueryable<TEntity> GetAllQuery()
        {
            return _context.Set<TEntity>().AsQueryable();//select * from assetsType // where join //deferred execution
        }
        /*
        public virtual IQueryable<TEntity> GetAllQueryWithInclude(List<string> properties)
        {
            var query = _context.Set<TEntity>().AsQueryable();

            foreach (var property in properties)
            {
                query = query.Include(property);
            }

            return query; //EF - deffered execution
        }*/

        public virtual async Task ChangeStatus(int id)
        {
            throw new NotImplementedException();
        }
    }
}
