using System;
using System.Collections.Generic;
using System.IO;
using Core;
using Shop.Dal.Entities;
using Shop.Dal.Repositories;

namespace ShopApp
{
    class Program
    {
        static void Main()
        {
            // Повторный запуск: Create бросает исключение на существующий Id,
            // поэтому начинаем с чистых файлов.
            string[] files =
            {
                "shops.xml", "shops.json",
                "clients.xml", "clients.json",
                "goods.xml", "goods.json"
            };

            foreach (string file in files)
            {
                File.Delete(file);
            }

            List<ShopDao> shops = CreateShops();
            List<ClientDao> clients = CreateClients();
            List<GoodDao> goods = CreateGoods();

            // Работаем через интерфейс: Main не знает, XML это или JSON
            IRepository<ShopDao> shopsXml = new ShopDaoXmlRepository();
            IRepository<ShopDao> shopsJson = new ShopDaoJsonRepository();
            IRepository<ClientDao> clientsXml = new ClientDaoXmlRepository();
            IRepository<ClientDao> clientsJson = new ClientDaoJsonRepository();
            IRepository<GoodDao> goodsXml = new GoodDaoXmlRepository();
            IRepository<GoodDao> goodsJson = new GoodDaoJsonRepository();

            Fill(shopsXml, shops);
            Fill(shopsJson, shops);
            Fill(clientsXml, clients);
            Fill(clientsJson, clients);
            Fill(goodsXml, goods);
            Fill(goodsJson, goods);

            Console.WriteLine($"shops.xml:   {shopsXml.ReadAll().Count} записей");
            Console.WriteLine($"shops.json:  {shopsJson.ReadAll().Count} записей");
            Console.WriteLine($"clients.xml:  {clientsXml.ReadAll().Count} записей");
            Console.WriteLine($"clients.json: {clientsJson.ReadAll().Count} записей");
            Console.WriteLine($"goods.xml:   {goodsXml.ReadAll().Count} записей");
            Console.WriteLine($"goods.json:  {goodsJson.ReadAll().Count} записей");

            Console.ReadKey();
        }

        // Один универсальный метод вместо шести одинаковых циклов
        static void Fill<T>(IRepository<T> repository, IEnumerable<T> items)
            where T : IPrimary
        {
            foreach (T item in items)
            {
                repository.Create(item);
            }
        }

        static List<ShopDao> CreateShops()
        {
            return new List<ShopDao>
            {
                new ShopDao(1, "Пятёрочка", "S001"),
                new ShopDao(2, "Магнит", "S002"),
                new ShopDao(3, "Перекрёсток", "S003")
            };
        }

        static List<ClientDao> CreateClients()
        {
            return new List<ClientDao>
            {
                new ClientDao(1, "Иван", "Иванов", "Иванович", new DateTime(2000, 2, 1)),
                new ClientDao(2, "Пётр", "Петров", "Петрович", new DateTime(1998, 5, 15)),
                new ClientDao(3, "Анна", "Сидорова", "Ивановна", new DateTime(2003, 10, 20)),
                new ClientDao(4, "Мария", "Смирнова", "Александровна", new DateTime(2001, 7, 10)),
                new ClientDao(5, "Алексей", "Кузнецов", "Сергеевич", new DateTime(1999, 12, 25))
            };
        }

        static List<GoodDao> CreateGoods()
        {
            string[] names =
            {
                "Хлеб", "Молоко", "Сыр", "Колбаса", "Шоколад",
                "Печенье", "Макароны", "Рис", "Гречка", "Сахар",
                "Соль", "Чай", "Кофе", "Сок", "Вода",
                "Масло", "Яйца", "Кола", "Мороженое", "Кетчуп",
                "Пицца", "Чипсы", "Майонез", "Квас", "Мука",
                "Конфеты", "Сметана", "Творог", "Хлопья", "Йогурт"
            };

            List<GoodDao> goods = new List<GoodDao>();

            for (int i = 0; i < names.Length; i++)
            {
                goods.Add(new GoodDao(i + 1, names[i], $"G{i + 1:000}"));
            }

            return goods;
        }
    }
}
