using Core;

namespace Shop.Dal.Entities
{
    public class ShopDao : IPrimary
    {
        // set нужен сериализаторам (XML/JSON) для восстановления объекта
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }

        // Конструктор без параметров обязателен для XmlSerializer и JSON
        public ShopDao()
        {
        }

        public ShopDao(int id, string name, string code)
        {
            Id = id;
            Name = name;
            Code = code;
        }
    }
}
