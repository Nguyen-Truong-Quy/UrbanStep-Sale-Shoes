using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UrbanStep.Domain.Entity.EAccount;

namespace UrbanStep.Infrastructure.Persistence.Configuration
{
    public class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> e)
        {
            // 1. Tên bảng
            e.ToTable("Account");

            // 2. Khóa chính
            e.HasKey(x => x.IDAccount);

            // 3. Cấu hình các thuộc tính (Properties)
            e.Property(x => x.Email)
                    .HasMaxLength(150);

            e.Property(x => x.Pass)
                .HasMaxLength(100);

            e.Property(x => x.CreatedAt)
                .HasColumnType("datetime2")
                .IsRequired();

            // --- SỬA LỖI QUAN TRỌNG TẠI ĐÂY ---
            e.Property(x => x.AuthProvider)
            .IsRequired()
            .HasMaxLength(50) // Giữ lại MaxLength vì bây giờ mình lưu dạng chuỗi
            .HasConversion<string>() // <--- DÒNG THẦN THÁNH: Lưu Enum thành chữ ("Local", "Google")
            .HasDefaultValue(LoginMethodName.Local);

            e.Property(x => x.GoogleId)
                .HasMaxLength(200);

            // --- THÊM CẤU HÌNH CHO FACEBOOK ---
            e.Property(x => x.FacebookId)
                .HasMaxLength(200); // <-- Thêm cái này để tránh nvarchar(max)

            // --- Cấu hình phần Lock tài khoản ---
            e.Property(x => x.IsLocked)
                .IsRequired()
                .HasDefaultValue(false);

            e.Property(x => x.LockedUntilUtc)
                .HasColumnType("datetime2");

            e.Property(x => x.LockReason)
                .HasMaxLength(500);

            e.Property(x => x.LockUpdatedAtUtc)
                .HasColumnType("datetime2");

            // LockUpdatedBy là int, EF tự hiểu, ko cần ép cũng được nhưng để cũng tốt
            e.Property(x => x.LockUpdatedBy);

            e.Property(x => x.username)
                .HasColumnType("varchar")
                .HasMaxLength(500);
                



            // IDAccount tự sinh: 'user_' + NEXT VALUE FOR AccountSeq
            e.Property(x => x.IDAccount)
                .ValueGeneratedOnAdd();
       

            //foureign key 
            e.HasOne(x => x.Role)
                .WithMany(r => r.Accounts)
                .HasForeignKey(x => x.IDRole)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Customer)
                .WithOne(c => c.Account)
                .HasForeignKey<UrbanStep.Domain.Entity.ECustomer.Customer>(c => c.IDAccount);

            e.HasMany(x => x.AccountBlocks)
                .WithOne(ab => ab.Account)
                .HasForeignKey(ab => ab.IDAccount);

            e.HasMany(x => x.RefreshTokens)
                .WithOne(rt => rt.Account)
                .HasForeignKey(rt => rt.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

            // 5. Index (Tối ưu tốc độ tìm kiếm)
            e.HasIndex(x => x.Email).IsUnique();

            // Index cho GoogleId
            e.HasIndex(x => x.GoogleId)
             .HasFilter("[GoogleId] IS NOT NULL");

            // --- THÊM INDEX CHO FACEBOOK ---
            // Rất quan trọng để Login Facebook nhanh
            e.HasIndex(x => x.FacebookId)
             .HasFilter("[FacebookId] IS NOT NULL");
        }
    }
}