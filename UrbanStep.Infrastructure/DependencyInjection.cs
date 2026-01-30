using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using UrbanStep.Application.Abstractions.AI;
using UrbanStep.Application.Interface.Authentication;
using UrbanStep.Application.Interface.Common.UnitOfWork;
using UrbanStep.Application.Interface.Upload_File;
using UrbanStep.Application.Payment.Interface;
using UrbanStep.Application.Payment.VNPAY.Respository;
using UrbanStep.Application.Usecase.Account_UC;
using UrbanStep.Application.Usecase.AccountBlock_UC;
using UrbanStep.Application.Usecase.Category_UC;
using UrbanStep.Application.Usecase.Customer_UC;
using UrbanStep.Application.Usecase.OptionalValue_UC;
using UrbanStep.Application.Usecase.Order_UC;
using UrbanStep.Application.Usecase.OrderDetail_UC;
using UrbanStep.Application.Usecase.Product_UC;
using UrbanStep.Application.Usecase.ProductVariant_UC;
using UrbanStep.Application.Usecase.Provider_UC;
using UrbanStep.Application.Usecase.Role_UC;
using UrbanStep.Application.Usecase.VariantImage_UC;
using UrbanStep.Application.Usecase.VariantOptionValue_UC;
using UrbanStep.Application.Usecase.VariantPrice_UC;
using UrbanStep.Infrastructure.AI;
using UrbanStep.Infrastructure.Authentication;
using UrbanStep.Infrastructure.Persistence;
using UrbanStep.Infrastructure.Repositories.UnitOfWork;

namespace UrbanStep.Infrastructure
{
    public static class DependencyInjection
    {
        private static IServiceCollection AddGemini(this IServiceCollection services, IConfiguration config)
        {
            services.Configure<GeminiOptions>(config.GetSection(GeminiOptions.SectionName));
            services.AddHttpClient<IAiService, GeminiAiService>();
            return services;
        }
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<AppDbContext>(opt =>
            opt.UseSqlServer(
               config.GetConnectionString("Default"),
               sql => sql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)
            ));

            services.AddMemoryCache();

            // JWT generator
            services.Configure<JwtOptions>(config.GetSection("Jwt"));
            services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();


            var jwtSection = config.GetSection("Jwt");
            var secretKey = jwtSection["SecretKey"];
            var issuer = jwtSection["Issuer"];
            var audience = jwtSection["Audience"];

            // Cấu hình Authentication
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = issuer,
                    ValidAudience = audience,

                    // Key dùng để xác thực chữ ký (Token nhận vào)
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),

                    ClockSkew = TimeSpan.Zero // Bỏ qua độ lệch thời gian
                };
            });

            //VNPAY
            services.AddScoped<IVnPayService, VnPayService>();


            services.AddGemini(config);

            return services;
        }

        public static IServiceCollection AddApplicationUseCase(this IServiceCollection services)
        {

            //=======================================================================================================================
            services.AddScoped<IUnitOfWorkApplication, UnitOfWork_Infa>();

            //Account 
            services.AddScoped<CreateAccount_UC>();
            services.AddScoped<GetAccountById_UC>();
            services.AddScoped<GetAccountsByRole_UC>();
            services.AddScoped<GetAllAccounts_UC>();
            services.AddScoped<UpdateAccount_UC>();
            services.AddScoped<DeleteAccount_UC>();
            services.AddScoped<Login_UC>();


            //Role
            services.AddScoped<CreateRole_UC>();
            services.AddScoped<GetAllRoles_UC>();
            services.AddScoped<GetRoleById_UC>();
            services.AddScoped<UpdateRole_UC>();
            services.AddScoped<DeleteRole_UC>();

            //Customer
            services.AddScoped<CreateCustomer_UC>();
            services.AddScoped<UpdateCustomer_UC>();
            services.AddScoped<DeleteCustomer_UC>();
            services.AddScoped<GetAllCustomers_UC>();
            services.AddScoped<GetCustomerById_UC>();
            services.AddScoped<GetCustomerByUserId_UC>();
                

            //Account Block
            services.AddScoped<CreateAccountBlock_UC>();
            services.AddScoped<GetAccountBlockById_UC>();
            services.AddScoped<GetAccountBlocksByAccountId_UC>();
            services.AddScoped<GetAllAccountBlocks_UC>();
            services.AddScoped<UpdateAccountBlock_UC>();
            services.AddScoped<DeleteAccountBlock_UC>();



            /********************Product**************************/
            services.AddScoped<CreateProduct_UC>();
            services.AddScoped<GetAllProducts_UC>();
            services.AddScoped<GetProductById_UC>();
            services.AddScoped<UpdateProduct_UC>();
            services.AddScoped<DeleteProduct_UC>();
           
            //Provider
            services.AddScoped<CreateProvider_UC>();
            services.AddScoped<GetAllProviders_UC>();
            services.AddScoped<GetProviderById_UC>();
            services.AddScoped<UpdateProvider_UC>();
            services.AddScoped<DeleteProvider_UC>();

            //Catergory
            services.AddScoped<CreateCategory_UC>();
            services.AddScoped<GetCategoryById_UC>();
            services.AddScoped<GetAllCategories_UC>();
            services.AddScoped<DeleteCategory_UC>();
            services.AddScoped<GetPagedCategories_UC>();
            services.AddScoped<UpdateCategory_UC>();

            //Product Variant 
            services.AddScoped<CreateProductVariant_UC>();
            services.AddScoped<GetAllProductVariants_UC>();
            services.AddScoped<GetByIdProductVariant_UC>();
            services.AddScoped<UpdateProductVariant_UC>();
            services.AddScoped<DeleteProductVariant_UC>();

            //Vairant Image
            services.AddScoped<CreateVariantImage_UC>();
            services.AddScoped<GetVariantImageById_UC>();
            services.AddScoped<GetVariantImagesByVariantId_UC>();
            services.AddScoped<UpdateVariantImage_UC>();
            services.AddScoped<DeleteVariantImage_UC>();
            services.AddScoped<IFileStorage, LocalFileStorage>();
            services.Configure<UploadOptions>(config.GetSection("UploadOptions"));

            // VariantPrice UseCases
            services.AddScoped<CreateVariantPrice_UC>();
            services.AddScoped<DeleteVariantPriceById_UC>();
            services.AddScoped<GetPriceByVariantId_UC>();
            services.AddScoped<GetVariantPriceById_UC>();
            services.AddScoped<UpdateVariantPrice_UC>();

            // VariantPrice Strategies


            //Option Value`
            services.AddScoped<CreateOptionalValue_UC>();
            services.AddScoped<GetOptionalValueById_UC>();
            services.AddScoped<GetAllOptionalValues_UC>();
            services.AddScoped<GetOptionalValuesByOptionTypeId_UC>();
            services.AddScoped<UpdateOptionalValue_UC>();
            services.AddScoped<DeleteOptionalValue_UC>();

    

            //OptionValue
            services.AddScoped<CreateVariantOptionValue_UC>();
            services.AddScoped<GetVariantOptionValueByCompositeKey_UC>();
            services.AddScoped<GetVariantOptionValuesByVariantId_UC>();
            services.AddScoped<UpdateVariantOptionValueById_UC>();
            services.AddScoped<DeleteVariantOptionValueById_UC>();

            //Order
            services.AddScoped<CreateOrder_UC>();
            services.AddScoped<GetOrderById_UC>();
            services.AddScoped<GetOrdersList_UC>();
            services.AddScoped<UpdateOrderByIdOrderCustomer_UC>();
            services.AddScoped<DeleteOrderById_UC>();
            services.AddScoped<CancelOrder_UC>();

            //Order Details
            services.AddScoped<CreateOrderDetail_UC>();
            services.AddScoped<GetOrderDetailById_UC>();
            services.AddScoped<GetOrderDetailsByOrderId_UC>();
            services.AddScoped<UpdateOrderDetail_UC>();
            services.AddScoped<DeleteOrderDetail_UC>();

            //services.AddScoped<>();
            //services.AddScoped<>();
            //services.AddScoped<>();
            //services.AddScoped<>(); 
            //services.AddScoped<>();
            //services.AddScoped<>();
            //services.AddScoped<>();
            //services.AddScoped<>();
            //services.AddScoped<>();
            //services.AddScoped<>();
            //services.AddScoped<>();
            //services.AddScoped<>();
            //services.AddScoped<>();
            //services.AddScoped<>();
            //services.AddScoped<>();
            //services.AddScoped<>();
            //services.AddScoped<>();
            //services.AddScoped<>();
            //services.AddScoped<>();
            //services.AddScoped<>();
            //services.AddScoped<>();
            //services.AddScoped<>();



         

            return services;
        }
    }
}
/* =================================================================================================
 * ⚠️ TRƯỚC KHI CHẠY MIGRATION (BẮT BUỘC)
 *
 *      git fetch
 *      git pull
 *
   dotnet ef migrations add TaoThemBangMoiCusProp -p UrbanStep.Infrastructure ^ -s UrbanStep ^ -o Persistence\Migrations 

dotnet ef migrations add ThemJWTvaCacTableLienQuan ^ -p UrbanStep.Infrastructure ^ -s UrbanStep ^ -o Persistence\Migrations 


dotnet ef database update -p UrbanStep.Infrastructure -s UrbanStep
 *
 * -------------------------------------------------------------------------------------------------
 * 🟡 (3) XÓA MIGRATION MỚI TẠO (CHỈ KHI CHƯA UPDATE DATABASE)
 *
 * Dùng khi:
 * - Tạo migration bị sai
 * - Chưa chạy database update
 *
dotnet ef migrations remove -p UrbanStep.Infrastructure -s UrbanStep

 *
 * -------------------------------------------------------------------------------------------------
 * 🔴 CẢNH BÁO QUAN TRỌNG
 *
 * ❌ KHÔNG xóa migration đã apply lên database
 * ❌ KHÔNG sửa migration bằng tay nếu không chắc
 * ❌ KHÔNG chạy migration khi chưa pull code mới
 *
 * ✅ Mỗi thay đổi DB = 1 migration mới
 * ✅ Migration phải commit lên Git
 * ✅ Team chạy migration theo đúng thứ tự
 *
 * =================================================================================================
 */
