using System;
using System.Collections.Generic;
using System.Linq;
using NotificationSystem.Models;
using NotificationSystem.Interfaces;

namespace NotificationSystem.Services
{
    public class Repository<T> : IRepository<T> where T : EntityBase
    {
        protected Dictionary<int, T> _items = new Dictionary<int, T>();
        private int _nextId = 1;

        // Generic Indexer
        public T? this[int id]
        {
            get 
            { 
                if (_items.ContainsKey(id)) return _items[id];
                return null;
            }
            set 
            { 
                if (value != null) _items[id] = value; 
            }
        }

        public virtual void Add(T entity)
        {
            entity.Id = _nextId++;
            _items.Add(entity.Id, entity);
            Console.WriteLine("Record added successfully.");
        }

        public virtual IEnumerable<T> GetAll()
        {
            return _items.Values;
        }

        public virtual T? GetById(int id)
        {
            return this[id];
        }

        public virtual void Update(T entity)
        {
            this[entity.Id] = entity;
        }

        public virtual void Delete(int id)
        {
            if (_items.ContainsKey(id))
            {
                _items.Remove(id);
                Console.WriteLine("Record deleted successfully.");
            }
            else
            {
                Console.WriteLine("Record not found.");
            }
        }

        public void DisplayAll()
        {
            if (_items.Count == 0)
            {
                Console.WriteLine("No records found.");
                return;
            }
            
            foreach (var item in _items.Values)
            {
                item.DisplayInfo();
            }
        }
    }
}
