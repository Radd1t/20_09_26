using Core;
using Shop.Dal.Entities;

namespace Shop.Dal.Repositories
{
    public class ShopDaoXmlRepository : XmlRepository<ShopDao>
    {
        public ShopDaoXmlRepository()
            : base("shops.xml")
        {
        }
    }
}
