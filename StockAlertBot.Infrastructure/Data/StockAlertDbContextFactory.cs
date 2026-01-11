using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace StockAlertBot.Infrastructure.Data
{
    public class StockAlertDbContextFactory : IDesignTimeDbContextFactory<StockAlertDbContext>
    {
        public StockAlertDbContext CreateDbContext(string[] args)
        {
            // IMPORTANT: base path = Infrastructure project
    var basePath = Directory.GetCurrentDirectory();

    var dbPath = Path.Combine(basePath, "Data", "stockalert.db");

    var optionsBuilder = new DbContextOptionsBuilder<StockAlertDbContext>();
    optionsBuilder.UseSqlite($"Data Source={dbPath}");

    return new StockAlertDbContext(optionsBuilder.Options);
        }
    }
}