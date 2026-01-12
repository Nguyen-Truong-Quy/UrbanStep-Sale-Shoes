using Microsoft.EntityFrameworkCore;
using UrbanStep.Domain.Entity.E_Order;
using UrbanStep.Domain.Entity.EAccount;
using UrbanStep.Domain.Entity.ECart;
using UrbanStep.Domain.Entity.ECategory;
using UrbanStep.Domain.Entity.ECustomer;
using UrbanStep.Domain.Entity.EOptional;
using UrbanStep.Domain.Entity.EPayment;
using UrbanStep.Domain.Entity.EPaymentVNPAYTransaction;
using UrbanStep.Domain.Entity.EProduct;
using UrbanStep.Domain.Entity.EProvider;
using UrbanStep.Domain.Entity.ERefreshToken;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public DbSet<Account> Accounts { get; set; }

        public DbSet<AccountBlock> AccountBlocks { get; set; }

        public DbSet<VNPAYPaymentSession> vNPAYPaymentSessions { get; set; }

        public DbSet<VNPAYPaymentTransaction> vNPAYPaymentTransactions { get; set; }

        public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<CartPromotion> CartPromotions { get; set; }
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<Role> Roles { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Provider> Providers { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<ProductVariant> productVariants => Set<ProductVariant>();
        public DbSet<ProductProtection> productProtections => Set<ProductProtection>();
        public DbSet<ProductOverview> productOverviews => Set<ProductOverview>();
        public DbSet<ProductOptionType> productOptionTypes => Set<ProductOptionType>();
        public DbSet<OptionType> optionTypes => Set<OptionType>();
        public DbSet<OptionalValue> optionalValues => Set<OptionalValue>();
        public DbSet<VariantImage> variantImages => Set<VariantImage>();
        public DbSet<VariantOptionValue> variantOptionValues => Set<VariantOptionValue>();
        public DbSet<VariantPrice> variantPrices => Set<VariantPrice>();
        public DbSet<Accessories> accessories => Set<Accessories>();

        public DbSet<EmailVerifyKey> EmailVerifyKeys => Set<EmailVerifyKey>();
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder b)
        {
            // Tự áp dụng tất cả Fluent API trong thư mục Persistence/Configuration
            b.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
