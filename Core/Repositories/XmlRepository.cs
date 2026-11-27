using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace Core
{
    public abstract class XmlRepository<T> : CollectionRepository<T>
        where T : IPrimary
    {
        private static readonly XmlSerializer Serializer =
            new XmlSerializer(typeof(List<T>));

        protected XmlRepository(string filePath)
            : base(filePath)
        {
        }

        protected override List<T> Load()
        {
            if (!File.Exists(FilePath))
                return new List<T>();

            using (FileStream stream = File.OpenRead(FilePath))
            {
                if (stream.Length == 0)
                    return new List<T>();

                return (List<T>)Serializer.Deserialize(stream);
            }
        }

        protected override void Save(List<T> items)
        {
            using (FileStream stream = File.Create(FilePath))
            {
                Serializer.Serialize(stream, items);
            }
        }
    }
}
