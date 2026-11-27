using Core;

namespace Shop.Dal.Entities
{
    public class GoodDao : IPrimary
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }

        public GoodDao()
        {
        }

        public GoodDao(int id, string name, string code)
        {
            Id = id;
            Name = name;
            Code = code;
        }
    }
}
