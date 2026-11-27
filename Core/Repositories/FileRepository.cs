using System;
using System.Collections.Generic;
using System.IO;

namespace Core
{
    public abstract class FileRepository<T> : IRepository<T>
        where T : IPrimary
    {
        protected readonly string FilePath;

        protected FileRepository(string filePath)
        {
            FilePath = filePath;

            if (!File.Exists(FilePath))
            {
                File.Create(FilePath).Close();
            }
        }

        protected abstract string Serialize(T item);

        protected abstract bool TryDeserialize(string line, out T item);

        // Значение не должно ломать формат файла
        protected static string Field(string value)
        {
            if (value.Contains("|") || value.Contains("\n"))
                throw new ArgumentException("Значение содержит недопустимый символ: " + value);

            return value;
        }

        public void Create(T item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            if (item.Id <= 0)
                throw new ArgumentException("ID должен быть больше 0.");

            if (Read(item.Id) != null)
                throw new InvalidOperationException("Объект с таким ID уже существует.");

            File.AppendAllText(FilePath, Serialize(item) + Environment.NewLine);
        }

        public T Read(int id)
        {
            if (id <= 0)
                return default(T);

            using (StreamReader reader = new StreamReader(FilePath))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    if (!TryDeserialize(line, out T item))
                        continue;

                    if (item.Id == id)
                        return item;
                }
            }

            return default(T);
        }

        public List<T> ReadAll()
        {
            List<T> result = new List<T>();

            using (StreamReader reader = new StreamReader(FilePath))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    if (TryDeserialize(line, out T item))
                        result.Add(item);
                }
            }

            return result;
        }

        public void Update(T item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            if (item.Id <= 0)
                throw new ArgumentException("ID должен быть больше 0.");

            string tempFile = FilePath + ".tmp";
            bool found = false;

            using (StreamReader reader = new StreamReader(FilePath))
            using (StreamWriter writer = new StreamWriter(tempFile))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    if (!TryDeserialize(line, out T oldItem))
                    {
                        writer.WriteLine(line);
                        continue;
                    }

                    if (oldItem.Id == item.Id)
                    {
                        writer.WriteLine(Serialize(item));
                        found = true;
                    }
                    else
                    {
                        writer.WriteLine(line);
                    }
                }
            }

            if (!found)
            {
                File.Delete(tempFile);
                throw new InvalidOperationException("Объект для обновления не найден.");
            }

            File.Delete(FilePath);
            File.Move(tempFile, FilePath);
        }

        public void Delete(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID должен быть больше 0.");

            string tempFile = FilePath + ".tmp";
            bool found = false;

            using (StreamReader reader = new StreamReader(FilePath))
            using (StreamWriter writer = new StreamWriter(tempFile))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    if (!TryDeserialize(line, out T item))
                    {
                        writer.WriteLine(line);
                        continue;
                    }

                    if (item.Id == id)
                    {
                        found = true;
                        continue;
                    }

                    writer.WriteLine(line);
                }
            }

            if (!found)
            {
                File.Delete(tempFile);
                throw new InvalidOperationException("Объект для удаления не найден.");
            }

            File.Delete(FilePath);
            File.Move(tempFile, FilePath);
        }
    }
}
