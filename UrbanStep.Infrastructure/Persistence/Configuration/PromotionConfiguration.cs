using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UrbanStep.Domain.Entity.ECart;

namespace UrbanStep.Infrastructure.Persistence.Configuration
{
    public class PromotionConfiguration : IEntityTypeConfiguration<Promotion>
    {
        public void Configure(EntityTypeBuilder<Promotion> b)
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Code).IsRequired().HasMaxLength(64);
            b.HasIndex(x => x.Code).IsUnique();        // 1 code duy nhất
            b.Property(x => x.Value).HasColumnType("decimal(18,2)");
        }
    }
}
