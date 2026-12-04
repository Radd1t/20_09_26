using System.Collections.Generic;
using System.Linq;
using Core;
using Shop.Dal.Entities;

namespace Shop.Bll.Services
{
    /// <summary>
    /// Бизнес-операции над товарами.
    /// </summary>
    public interface IGoodService
    {
        IReadOnlyList<GoodBlo> GetAll();

        /// <returns>Товар или null, если не найден.</returns>
        GoodBlo GetById(int id);

        /// <returns>Созданный товар с присвоенным Id.</returns>
        GoodBlo Add(GoodBlo good);

        void Update(GoodBlo good);

        /// <returns>true, если товар был удалён; false, если не найден.</returns>
        bool Delete(int id);
    }

    public class GoodService : IGoodService
    {
        private static readonly object Sync = new object();

        private readonly IRepository<GoodDao> _repository;

        public GoodService(IRepository<GoodDao> repository)
        {
            _repository = repository;
        }

        public IReadOnlyList<GoodBlo> GetAll()
        {
            lock (Sync)
            {
                return _repository.ReadAll().Select(ToBlo).ToList();
            }
        }

        public GoodBlo GetById(int id)
        {
            lock (Sync)
            {
                GoodDao dao = _repository.Read(id);
                return dao == null ? null : ToBlo(dao);
            }
        }

        public GoodBlo Add(GoodBlo good)
        {
            lock (Sync)
            {
                int nextId = _repository.ReadAll()
                    .Select(x => x.Id)
                    .DefaultIfEmpty(0)
                    .Max() + 1;

                _repository.Create(new GoodDao(nextId, good.Name, good.Code));
                return new GoodBlo(nextId, good.Name, good.Code);
            }
        }

        public void Update(GoodBlo good)
        {
            lock (Sync)
            {
                _repository.Update(new GoodDao(good.Id, good.Name, good.Code));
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

        private static GoodBlo ToBlo(GoodDao dao)
        {
            return new GoodBlo(dao.Id, dao.Name, dao.Code);
        }
    }
}
