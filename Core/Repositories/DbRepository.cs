using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Core
{
    public abstract class DbRepository<T> : IRepository<T>
        where T : class, IPrimary
    {
        protected readonly DbContext Context;

        protected DbRepository(DbContext context)
        {
            Context = context;
        }

        public void Create(T item)
        {
            Context.Set<T>().Add(item);
            Context.SaveChanges();
        }

        public T Read(int id)
        {
            return Context.Set<T>().FirstOrDefault(x => x.Id == id);
        }

        public List<T> ReadAll()
        {
            return Context.Set<T>().ToList();
        }

        public void Update(T item)
        {
            Context.Set<T>().Update(item);
            Context.SaveChanges();
        }

        public void Delete(int id)
        {
            T item = Read(id);

            if (item == null)
                return;

            Context.Set<T>().Remove(item);
            Context.SaveChanges();
        }
    }
}
