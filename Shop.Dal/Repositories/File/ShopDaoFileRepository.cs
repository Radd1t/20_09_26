using Core;
using Shop.Dal.Entities;

namespace Shop.Dal.Repositories
{
    public class ShopDaoFileRepository : FileRepository<ShopDao>
    {
        public ShopDaoFileRepository()
            : base("shops.txt")
        {
        }

        protected override string Serialize(ShopDao shop)
        {
            return $"{shop.Id}|{Field(shop.Name)}|{Field(shop.Code)}";
        }

        protected override bool TryDeserialize(string line, out ShopDao shop)
        {
            shop = null;

            string[] parts = line.Split('|');

            if (parts.Length != 3)
                return false;

            if (!int.TryParse(parts[0], out int id) || id <= 0)
                return false;

            if (string.IsNullOrWhiteSpace(parts[1]) ||
                string.IsNullOrWhiteSpace(parts[2]))
                return false;

            shop = new ShopDao(id, parts[1], parts[2]);
            return true;
        }
    }
}
