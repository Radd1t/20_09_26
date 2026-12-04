using Core;
using Shop.Bll.Services;
using Shop.Dal.Entities;
using Shop.Dal.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Репозитории DAL пишут в файлы с коротким именем (shops.json и т.д.).
// Чтобы файлы всегда лежали в папке проекта Shop.Uil, а не там, откуда запустили команду:
Directory.SetCurrentDirectory(builder.Environment.ContentRootPath);

// 1. Контроллеры
builder.Services.AddControllers();

// 2. OpenAPI (в .NET 10 по умолчанию версия 3.1)
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info.Title = "Shop Management API";
        document.Info.Version = "v1";
        document.Info.Description = "REST API для управления магазинами, товарами и клиентами (Лабораторная работа)";
        return Task.CompletedTask;
    });
});

// 3. DAL: где хранить данные. Сейчас JSON-файлы.
// Чтобы перейти на XML, замените Json на Xml (ShopDaoXmlRepository и т.д.).
builder.Services.AddScoped<IRepository<ShopDao>, ShopDaoJsonRepository>();
builder.Services.AddScoped<IRepository<GoodDao>, GoodDaoJsonRepository>();
builder.Services.AddScoped<IRepository<ClientDao>, ClientDaoJsonRepository>();

// 4. BLL: сервисы, которые получают контроллеры
builder.Services.AddScoped<IShopService, ShopService>();
builder.Services.AddScoped<IGoodService, GoodService>();
builder.Services.AddScoped<IClientService, ClientService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // JSON-схема: /openapi/v1.json
    app.MapOpenApi();

    // Swagger UI поверх этой схемы: /swagger
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Shop API v1 (OpenAPI 3.1)");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
