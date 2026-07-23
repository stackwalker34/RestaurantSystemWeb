using Restoran.DataAccessLayer.Abstract;
using Restoran.DataAccessLayer.Context;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;

namespace Restoran.DataAccessLayer.Concrete
{
    public class GenericRepository<T> : IGenericDal<T> where T : class
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public void Ekle(T entity) { _dbSet.Add(entity); _context.SaveChanges(); }
        public void Sil(T entity) { _dbSet.Remove(entity); _context.SaveChanges(); }
        public void Guncelle(T entity) { _context.Entry(entity).State = EntityState.Modified; _context.SaveChanges(); }
        public T GetById(int id) { return _dbSet.Find(id); }
        public List<T> GetAll() { return _dbSet.ToList(); }
        public List<T> GetAll(Expression<Func<T, bool>> filter) { return _dbSet.Where(filter).ToList(); }
    }
}
