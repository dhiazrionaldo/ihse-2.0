using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace FireProtectionReadiness.DataAccess
{
    public class DbContext<T> where T : new()
    {
        private T entity;
        private DbContext()
        {
            entity = new T();
        }

        // static holder for instance, need to use lambda to construct since constructor private
        private static readonly Lazy<DbContext<T>> _instance = new Lazy<DbContext<T>>(() => new DbContext<T>());

        // accessor for instance
        public static DbContext<T> Instance
        {
            get
            {
                return _instance.Value;
            }
        }
        public T Entity
        {
            get { return entity; }
        }
    }
}