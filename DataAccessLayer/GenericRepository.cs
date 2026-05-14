using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using NotificationSystem.Models;
using NotificationSystem.DataAccessLayer.Contexts;

namespace NotificationSystem.DataAccessLayer
{
    public interface IRepository<T> where T : EntityBase
    {
        void Add(T entity);
        List<T> GetAll();
        T? GetById(int id);
        void Delete(int id);
    }

    public abstract class RepositoryBase<T> : IRepository<T> where T : EntityBase
    {
        protected readonly NotificationContext context;

        protected RepositoryBase()
        {
            context = new NotificationContext();
        }

        public abstract void Add(T entity);
        public abstract List<T> GetAll();
        public abstract T? GetById(int id);
        public abstract void Delete(int id);
    }
}
