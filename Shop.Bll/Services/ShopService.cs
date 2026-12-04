using System.Collections.Generic;
using System.Linq;
using Core;
using Shop.Dal.Entities;

namespace Shop.Bll.Services
{
    /// <summary>
    /// Бизнес-операции над магазинами.
    /// </summary>
    public interface IShopService
    {
        IReadOnlyList<ShopBlo> GetAll();

        /// <returns>Магазин или null, если не найден.</returns>
        ShopBlo GetById(int id);

        /// <returns>Созданный магазин с присвоенным Id.</returns>
        ShopBlo Add(ShopBlo shop);

        void Update(ShopBlo shop);

        /// <returns>true, если магазин был удалён; false, если не найден.</returns>
        bool Delete(int id);
    }

    public class ShopService : IShopService
    {
        // Репозитории создаются на каждый запрос, поэтому замок общий (static)
        private static readonly object Sync = new object();

        private readonly IRepository<ShopDao> _repository;

        public ShopService(IRepository<ShopDao> repository)
        {
            _repository = repository;
        }

        public IReadOnlyList<ShopBlo> GetAll()
        {
            lock (Sync)
            {
                return _repository.ReadAll().Select(ToBlo).ToList();
            }
        }

        public ShopBlo GetById(int id)
        {
            lock (Sync)
            {
                ShopDao dao = _repository.Read(id);
                return dao == null ? null : ToBlo(dao);
            }
        }

        public ShopBlo Add(ShopBlo shop)
        {
            lock (Sync)
            {
                int nextId = _repository.ReadAll()
                    .Select(x => x.Id)
                    .DefaultIfEmpty(0)
                    .Max() + 1;

                _repository.Create(new ShopDao(nextId, shop.Name, shop.Code));
                return new ShopBlo(nextId, shop.Name, shop.Code);
            }
        }

        public void Update(ShopBlo shop)
        {
            lock (Sync)
            {
                _repository.Update(new ShopDao(shop.Id, shop.Name, shop.Code));
            }
        }

        public bool Delete(int id)
        {
            lock (Sync)
            {
                if (_repository.Read(id) == null)
                    return false;

                _repository.Delete(id);
                return true;
            }
        }

        private static ShopBlo ToBlo(ShopDao dao)
        {
            return new ShopBlo(dao.Id, dao.Name, dao.Code);
        }
    }
}
