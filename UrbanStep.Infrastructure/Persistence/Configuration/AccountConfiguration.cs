using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UrbanStep.Domain.Entity.EAccount;

namespace UrbanStep.Infrastructure.Persistence.Configuration
{
    public class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> e)
        {
                //create table 
                e.ToTable("Account");

                //set primary key
                e.HasKey(x => x.IDAccount);


            //property
            e.Property(x => x.Email)
                    .HasMaxLength(150);

                e.Property(x => x.Pass)
                    .IsRequired()
                    .HasMaxLength(100);

                e.Property(x => x.CreatedAt)
                    .HasColumnType("datetime2");

            e.Property(x => x.IsLocked)
                .HasDefaultValue(false);

            e.Property(x => x.LockedUntilUtc)
               .HasColumnType("datetime2");

            e.Property(x => x.LockReason)
              .HasMaxLength(500);

            e.Property(x => x.LockUpdatedAtUtc)
                 .HasColumnType("datetime2");

            e.Property(x => x.LockUpdatedBy)
              .HasColumnType("int");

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
                 .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(x => x.Email).IsUnique();

            e.HasIndex(x => x.IsLocked);
        }
    }
}

