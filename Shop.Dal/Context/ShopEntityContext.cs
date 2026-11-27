using Microsoft.EntityFrameworkCore;
using Shop.Dal.Entities;

namespace Shop.Dal.Context
{
    public sealed class ShopEntityContext : DbContext
    {
    
        public string DataSource { get; private set; }

        public DbSet<ShopDao> Shops { get; set; }
        public DbSet<GoodDao> Goods { get; set; }
        public DbSet<ClientDao> Clients { get; set; }

        public ShopEntityContext(string dataSource = "shop.db")
        {
            DataSource = dataSource;

            // cоздаёт файл базы, если его ещё нет, иначе открывает существующий
            Database?.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite($"Data Source={DataSource}");
        }
    }
}
