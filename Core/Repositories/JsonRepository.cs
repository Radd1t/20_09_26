using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace Core
{
    public abstract class JsonRepository<T> : CollectionRepository<T>
        where T : IPrimary
    {
        private static readonly DataContractJsonSerializerSettings Settings =
            new DataContractJsonSerializerSettings
            {
                DateTimeFormat = new DateTimeFormat("yyyy-MM-dd")
            };

        private static readonly DataContractJsonSerializer Serializer =
            new DataContractJsonSerializer(typeof(List<T>), Settings);

        protected JsonRepository(string filePath)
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

                return (List<T>)Serializer.ReadObject(stream);
            }
        }

        protected override void Save(List<T> items)
        {
            using (FileStream stream = File.Create(FilePath))
            using (var writer = JsonReaderWriterFactory.CreateJsonWriter(
                stream, Encoding.UTF8, false, true, "  "))
            {
                Serializer.WriteObject(writer, items);
            }
        }
    }
}
