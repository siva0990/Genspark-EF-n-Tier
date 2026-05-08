using System;
using System.Collections.Generic;
using System.Linq;
using NotificationSystem.Models;

namespace NotificationSystem.DataAccessLayer
{
    public interface IRepository<T> where T : EntityBase
    {
        T? this[int id] { get; }
        void Add(T entity);
        List<T> GetAll();
        T? GetById(int id);
        void Delete(int id);
    }

    public abstract class RepositoryBase<T> : IRepository<T> where T : EntityBase
    {
        protected readonly List<T> _items = [];
        protected int _lastId = 0;

        public virtual T? this[int id] => GetById(id);

        public virtual void Add(T entity)
        {
            entity.Id = ++_lastId;
            _items.Add(entity);
        }

        public virtual List<T> GetAll() => _items.ToList();

        public virtual T? GetById(int id) => _items.FirstOrDefault(i => i.Id == id);

        public virtual void Delete(int id)
        {
            var item = GetById(id);
            if (item != null) _items.Remove(item);
        }
    }
}
