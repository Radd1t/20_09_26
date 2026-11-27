using System;
using System.Collections.Generic;

namespace Core
{
    // Общая логика для XML и JSON: файл целиком читается в список,
    // список изменяется в памяти и целиком записывается обратно.
    public abstract class CollectionRepository<T> : IRepository<T>
        where T : IPrimary
    {
        protected readonly string FilePath;

        protected CollectionRepository(string filePath)
        {
            FilePath = filePath;
        }

        protected abstract List<T> Load();

        protected abstract void Save(List<T> items);

        public void Create(T item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            if (item.Id <= 0)
                throw new ArgumentException("ID должен быть больше 0.");

            List<T> items = Load();

            if (items.Exists(x => x.Id == item.Id))
                throw new InvalidOperationException("Объект с таким ID уже существует.");

            items.Add(item);
            Save(items);
        }

        public T Read(int id)
        {
            foreach (T item in Load())
            {
                if (item.Id == id)
                    return item;
            }

            return default(T);
        }

        public List<T> ReadAll()
        {
            return Load();
        }

        public void Update(T item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            List<T> items = Load();

            int index = items.FindIndex(x => x.Id == item.Id);

            if (index < 0)
                throw new InvalidOperationException("Объект для обновления не найден.");

            items[index] = item;
            Save(items);
        }

        public void Delete(int id)
        {
            List<T> items = Load();

            if (items.RemoveAll(x => x.Id == id) == 0)
                throw new InvalidOperationException("Объект для удаления не найден.");

            Save(items);
        }
    }
}
