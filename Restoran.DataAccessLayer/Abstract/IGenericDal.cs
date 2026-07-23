using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Restoran.DataAccessLayer.Abstract
{
    public interface IGenericDal<T> where T : class
    {
        void Ekle(T entity);
        void Sil(T entity);
        void Guncelle(T entity);
        T GetById(int id);
        List<T> GetAll();
        List<T> GetAll(Expression<Func<T, bool>> filter);
    }
}
