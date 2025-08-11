using ActivityManagement.Models.DomainModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ActivityManagement.Models.Configurations
{
    public class DailyConfiguration : IEntityTypeConfiguration<Daily>
    {
        public void Configure(EntityTypeBuilder<Daily> builder)
        {
            builder.HasKey(p => p.Id);
            builder.Property(od => od.Title).IsRequired();
            builder.Property(od => od.Description).IsRequired();
            builder.Property(od => od.IsCompleted).IsRequired();
        }
    }
}
