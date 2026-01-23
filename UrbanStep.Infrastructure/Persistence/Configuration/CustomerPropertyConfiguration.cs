using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UrbanStep.Domain.Entity.ECustomer;

namespace UrbanStep.Infrastructure.Persistence.Configuration
{
    public class CustomerPropertyConfiguration : IEntityTypeConfiguration<CustomerProperty>
    {
        public void Configure(EntityTypeBuilder<CustomerProperty> e)
        {
            // 1. Tên bảng
            e.ToTable("CustomerProperties");

            // 2. Set Primary Key (Khóa chính)
            e.HasKey(x => x.CustomerId);

            // 3. CẤU HÌNH QUAN TRỌNG NHẤT (SỬA LỖI CỦA BẠN TẠI ĐÂY)
            e.Property(x => x.CustomerId)
                .ValueGeneratedNever(); // <--- Bắt buộc: Không cho tự tăng (Identity)

            // 4. Cấu hình mối quan hệ 1-1 (One-to-One)
            // Nói rõ cho EF Core biết: CustomerId vừa là PK, vừa là FK trỏ về Customer
            e.HasOne(x => x.Customer)           // CustomerProperty có 1 Customer
             .WithOne(c => c.CustomerProperty)  // Customer có 1 CustomerProperty (Cần thêm prop này vào Entity Customer nếu chưa có)
             .HasForeignKey<CustomerProperty>(x => x.CustomerId) // Khóa ngoại chính là khóa chính
             .OnDelete(DeleteBehavior.Cascade); // Xóa Customer thì xóa luôn Property

            // 5. Cấu hình Rank
            e.Property(x => x.Rank)
                .IsRequired()
                .HasDefaultValue(CustomerRank.Standard);
        }
    }
}