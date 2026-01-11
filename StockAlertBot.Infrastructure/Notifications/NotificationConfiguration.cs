using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockAlertBot.Domain.Entities;

namespace StockAlertBot.Infrastructure.Notifications
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Channel).HasConversion<int>().IsRequired();
            builder.Property(x => x.Status).IsRequired();
            builder.Property(x => x.RetryCount).IsRequired();
            builder.Property(x => x.CreatedAt).IsRequired();
        }
    }
}