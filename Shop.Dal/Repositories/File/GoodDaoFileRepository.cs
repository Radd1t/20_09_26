using Core;
using Shop.Dal.Entities;

namespace Shop.Dal.Repositories
{
    public class GoodDaoFileRepository : FileRepository<GoodDao>
    {
        public GoodDaoFileRepository()
            : base("goods.txt")
        {
        }

        protected override string Serialize(GoodDao good)
        {
            return $"{good.Id}|{Field(good.Name)}|{Field(good.Code)}";
        }

        protected override bool TryDeserialize(string line, out GoodDao good)
        {
            good = null;

            string[] parts = line.Split('|');

            if (parts.Length != 3)
                return false;

            if (!int.TryParse(parts[0], out int id) || id <= 0)
                return false;

            if (string.IsNullOrWhiteSpace(parts[1]) ||
                string.IsNullOrWhiteSpace(parts[2]))
                return false;

            good = new GoodDao(id, parts[1], parts[2]);
            return true;
        }
    }
}
