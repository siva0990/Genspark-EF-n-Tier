using System;
using System.Collections.Generic;
using System.Data;
using Npgsql;
using NotificationSystem.Models;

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
        protected const string ConnectionString = "Host=ep-cool-mountain-ap1sj0ej-pooler.c-7.us-east-1.aws.neon.tech;Username=neondb_owner;Password=npg_5y4tOqQvCdLb;Database=neondb;SSL Mode=Require;Trust Server Certificate=true";

        public abstract void Add(T entity);
        public abstract List<T> GetAll();
        public abstract T? GetById(int id);
        public abstract void Delete(int id);

        protected NpgsqlConnection GetConnection()
        {
            var conn = new NpgsqlConnection(ConnectionString);
            if (conn.State != ConnectionState.Open) conn.Open();
            return conn;
        }
    }
}
