using Core;
using Shop.Dal.Entities;

namespace Shop.Dal.Repositories
{
    public class GoodDaoXmlRepository : XmlRepository<GoodDao>
    {
        public GoodDaoXmlRepository()
            : base("goods.xml")
        {
        }
    }
}
