using InventorySystem;
using InventorySystem.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((hContext, services) =>
{
    var config = hContext.Configuration;
    const string INVENTORYDB_CONTEXT_CONNECTION_STRING = "Inventory";
    services.AddDbContext<InventoryDBContext>(options =>
    {
        options.UseSqlServer(config.GetConnectionString(INVENTORYDB_CONTEXT_CONNECTION_STRING));
    });
    services.AddHostedService<Worker>();
})
    .Build();


await host.RunAsync();
