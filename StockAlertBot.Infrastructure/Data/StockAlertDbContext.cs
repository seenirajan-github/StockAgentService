using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockAlertBot.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace StockAlertBot.Infrastructure.Data
{
    public class StockAlertDbContext : DbContext
    {
         public StockAlertDbContext(DbContextOptions<StockAlertDbContext> options)
            : base(options)
        {
        }

        public DbSet<StockAlert> StockAlerts => Set<StockAlert>();
        public DbSet<AlertLog> AlertLogs => Set<AlertLog>();
public DbSet<ZerodhaSession> ZerodhaSessions => Set<ZerodhaSession>();
public DbSet<ZerodhaInstrument> ZerodhaInstruments => Set<ZerodhaInstrument>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<StockAlert>().ToTable("StockAlerts");
            modelBuilder.Entity<AlertLog>().ToTable("AlertLogs");
            modelBuilder.Entity<ZerodhaSession>().ToTable("ZerodhaSession");
            modelBuilder.Entity<ZerodhaInstrument>().ToTable("ZerodhaInstrument");
            modelBuilder.Entity<StockAlert>()
                .HasIndex(x => new { x.StockSymbol, x.IsActive });
            modelBuilder.Entity<StockAlert>()
    .Property(x => x.Market)
    .IsRequired();

        }
    }
}