using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UrbanStep.Application.Abstractions.AI;
using UrbanStep.Application.Interface.Account_Interface;
using UrbanStep.Application.Interface.Cart_Interface;
using UrbanStep.Application.Interface.Interface_Email_Respository;
using UrbanStep.Application.Interface.Interface_ForgetPassword;
using UrbanStep.Application.Interface.Interface_RefreshTokenRespository;
using UrbanStep.Application.Interface.Interface_VariantPriceRespo;
using UrbanStep.Application.Interface.InterfaceCustomerRespo;
using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.Interface.InterfaceVNPAYMENT;
using UrbanStep.Application.Interface.Product_Interface;
using UrbanStep.Application.Interface.Role_Interface;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.Pattern.Strategies.VariantPricePattern;
using UrbanStep.Application.Payment.Interface;
using UrbanStep.Application.Payment.VNPAY.Respository;
using UrbanStep.Application.Sercurity.JWT.Enity;
using UrbanStep.Application.Sercurity.JWT.Interface;
using UrbanStep.Application.Sercurity.JWT.Respository;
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



//using UrbanStep.Application.UseCase.Account_UC;
//using UrbanStep.Application.UseCase.AccountBlock_UC;
//using UrbanStep.Application.UseCase.Cart_UC.Commands.AddCart;
//using UrbanStep.Application.UseCase.Cart_UC.Commands.RemoveItem;
//using UrbanStep.Application.UseCase.Cart_UC.Commands.UpdateQuantity;
//using UrbanStep.Application.UseCase.Cart_UC.Queries.GetCartPage;
//using UrbanStep.Application.UseCase.Category_UC;
//using UrbanStep.Application.UseCase.Customer_UC;
//using UrbanStep.Application.UseCase.ForgetPass_UC;
//using UrbanStep.Application.UseCase.OptionalType_UC;
//using UrbanStep.Application.UseCase.OptionalValue_UC;
//using UrbanStep.Application.UseCase.Order_UC;
//using UrbanStep.Application.UseCase.Product_UC;
//using UrbanStep.Application.UseCase.ProductOptionalType_UC;
//using UrbanStep.Application.UseCase.ProductOvetView_UC;
//using UrbanStep.Application.UseCase.ProductProtection_UC;
//using UrbanStep.Application.UseCase.ProductVariant_UC;
//using UrbanStep.Application.UseCase.Provider_UC;
//using UrbanStep.Application.UseCase.Role_UC;
//using UrbanStep.Application.UseCase.VariantImage_UC;
//using UrbanStep.Application.UseCase.VariantOptionValue_UC;
//using UrbanStep.Application.UseCase.VariantPrice_UC;
//using UrbanStep.Application.UseCase.VariantPrice_UC.variantGetPriceByVariantID;
using UrbanStep.Application.UseCaseDTO.Account_DTO;
using UrbanStep.Application.UseCaseDTO.Customer_DTO;
using UrbanStep.Application.Validator.AccountValidator;
using UrbanStep.Application.Validator.CustomerValidator;
using UrbanStep.Infrastructure.AI;
using UrbanStep.Infrastructure.Persistence;
using UrbanStep.Infrastructure.Repositories;
using UrbanStep.Infrastructure.Repositories.Account_Respo;
using UrbanStep.Infrastructure.Repositories.Cart_Respo.CartWrite;
using UrbanStep.Infrastructure.Repositories.Customer_Respo;
using UrbanStep.Infrastructure.Repositories.EmailVerifyKeyRepository;
using UrbanStep.Infrastructure.Repositories.ForgetPassRespo;
using UrbanStep.Infrastructure.Repositories.Product_Respo;
using UrbanStep.Infrastructure.Repositories.RefreshToken_Respo;
using UrbanStep.Infrastructure.Repositories.Respository_ImplementationInterface;
using UrbanStep.Infrastructure.Repositories.Role_Respo;
using UrbanStep.Infrastructure.Repositories.SmtpEmailSender_Respository;
using UrbanStep.Infrastructure.Repositories.UnitOfWork;
using UrbanStep.Infrastructure.Repositories.VariantPrice_Respo;
using UrbanStep.Infrastructure.Repositories.VNPAYMENTRespo;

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

            services.AddScoped<IUnitOfWorkApplication, UnitOfWork_Infa>();
            services.AddScoped<IProductRespository, ProductRespository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IAccountRepository, AccountRespository>();
            services.AddScoped<IValidator<AccountDTOInput>, CreateAccountValidator>();
            services.AddScoped<IValidator<CustomerInputDTO>, CreateCustomerValidator>();
            //services.AddScoped<ICartReadRespository, CartReadRespository>();
            //services.AddScoped<IOrderFromCart, OrderFromCartRespository>();
            services.AddScoped<ICartWriteRepository, CartWriteRepository>();
            services.AddScoped<IVariantPriceRespo, VariantPriceRespo>();
            services.AddScoped<ICustomerRespo, CustomerRespo>();
            services.AddScoped<IEmailVerifyKeyRepository, EmailVerifyKeyRepository>();
            services.AddScoped<IEmailSender, SmtpEmailSenderRespo>();
            services.AddScoped(typeof(IRespository<>), typeof(EfRepository<>)); //Depedency Injection cho các class sử dụng 
            services.AddScoped<ProviderRepository>();

            //ForgetPass
            services.AddScoped<IForgotPasswordRespo, ForgotPasswordStoreMemoryRespo>();


            // JWT generator
            services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
            services.Configure<JwtOptions>(config.GetSection("Jwt"));
            services.AddScoped<IResfreshTokenRespo, RefreshTokenRespo>();


            //VNPAY
            services.AddScoped<IVnPayService, VnPayService>();

            services.AddScoped<IVnPaySessionService, VnPaySessionServiceRespo>();

            services.AddGemini(config);

            return services;
        }

        public static IServiceCollection AddApplicationUseCase(this IServiceCollection services)
        {

            //=======================================================================================================================

            //Account 
            services.AddScoped<CreateAccount_UC>();
            services.AddScoped<GetAccountById_UC>();
            services.AddScoped<GetAccountsByRole_UC>();
            services.AddScoped<GetAllAccounts_UC>();
            services.AddScoped<UpdateAccount_UC>();
            services.AddScoped<DeleteAccount_UC>();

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



            // VariantPrice UseCases
            services.AddScoped<CreateVariantPrice_UC>();
            services.AddScoped<DeleteVariantPriceById_UC>();
            services.AddScoped<GetPriceByVariantId_UC>();
            services.AddScoped<GetVariantPriceById_UC>();
            services.AddScoped<UpdateVariantPrice_UC>();

            // VariantPrice Strategies
            services.AddScoped<IVariantPriceValidationStrategy, DefaultVariantPriceValidationStrategy>();
            services.AddScoped<IVariantPriceUpdateTargetStrategy, UpdateLatestByValidFromStrategy>();
            services.AddScoped<IVariantPriceSelectionStrategy, LatestByValidFromSelectionStrategy>(); // đúng tên class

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



            ///********************Product OverView **************************/
            //services.AddScoped<CreateProductOverView_UC>();
            //services.AddScoped<DeleteProductOverView_UC>();
            //services.AddScoped<GetByIdProductOverView_UC>();
            //services.AddScoped<UpdateProductOverView_UC>();
            ///*****************************************************/

            ////================= Product Varient    ===============//
            //services.AddScoped<CreateProductVariant_UC>();
            //services.AddScoped<DeleteProductVariant_UC>();
            //services.AddScoped<GetByIdProductVariant_UC>();
            //services.AddScoped<UpdateProductVariant_UC>();

            ////==================    VariantImage   ==================//
            //services.AddScoped<CreateVariantImage_UC>();
            //services.AddScoped<DeleteVariantImage_UC>();
            //services.AddScoped<getVariantImageById_UC>();
            //services.AddScoped<UpdateVariantImage_UC>();

            ////================ Category ==================//
            //services.AddScoped<CreateCategory_UC>();
            //services.AddScoped<DeleteCategory_UC>();
            //services.AddScoped<UpdateCategory_UC>();
            //services.AddScoped<GetByIdCategory_UC>();
            //services.AddScoped<GetAllCategories_UC>();

            ////========================      OptionType      =====================//
            //services.AddScoped<CreateOptionalType_UC>();
            //services.AddScoped<DeleteOptionalType_UC>();
            //services.AddScoped<GetByIdOptionalType_UC>();
            //services.AddScoped<UpdateOptionalType_UC>();

            ////========================      OptionValue      =====================//
            //services.AddScoped<CreateOptionalValue_UC>();
            //services.AddScoped<DeleteOptionalValue_UC>();
            //services.AddScoped<GetByIdOptionalValue_UC>();
            //services.AddScoped<UpdateOptionalValue_UC>();


            ////

            ////=====================================================================================================




            ////==============    Role    ================//
            //services.AddScoped<CreateRole_UC>();
            //services.AddScoped<GetRole_UC>();
            //services.AddScoped<UpdateRole_UC>();
            //services.AddScoped<DeleteRole_UC>();

            ////==============    Accounts    ===============//
            //services.AddScoped<CreateAccount_UC>();
            //services.AddScoped<UpdateAccount_UC>();
            //services.AddScoped<GetAccount_UC>();
            //services.AddScoped<GetAccountByEmail_UC>();
            //services.AddScoped<DeleteAccount_UC>();

            ////==============    Accounts Blocks   ===============//
            //services.AddScoped<GetAllAccountBlock_UC>();
            //services.AddScoped<GetAccountBlockById_UC>();   // <-- thiếu cái này
            //services.AddScoped<CreateAccountBlock_UC>();
            //services.AddScoped<DeleteAccountBlock_UC>();
            //services.AddScoped<CheckAccountBlock_UC>();




            ///********************Product Protection**************************/
            //services.AddScoped<CreateProductProtection_UC>();
            //services.AddScoped<DeleteProductProtection_UC>();
            //services.AddScoped<GetByIdProductProtection_UC>();
            //services.AddScoped<UpdateProductProtection_UC>();
            ///*****************************************************/

            ////============  Order   ================//
            //services.AddScoped<CreateOrder_UC>();
            //services.AddScoped<DeleteOrder_UC>();
            //services.AddScoped<GetOrderByID_UC>();
            //services.AddScoped<UpdateOrder_UC>();
            //services.AddScoped<CancelOrder_UC>();
            //services.AddScoped<GetOrdersList_UC>();
            ////==========================================


            ////================= Account ==============//
            //services.AddScoped<CreateCustomer_UC>();
            //services.AddScoped<DeleteCustomer_UC>();
            //services.AddScoped<getCustomerByID>();
            //services.AddScoped<RegisterAccount_UC>();
            //services.AddScoped<VerifyEmail_UC>();
            //services.AddScoped<ResendVerifyEmail_UC>();


            ////================= Cart ==============//
            //services.AddScoped<GetCartPageQueryHandler>();
            //services.AddScoped<UpdateQuantityCommandHandler>();
            //services.AddScoped<RemoveItemCommandHandler>();
            //services.AddScoped<AddItemCommandHandler>();


            ////================= Customer ==============//
            //services.AddScoped<getCustomerByUserID>();

            //services.AddScoped<getCustomerByID>();

            //services.AddScoped<DeleteCustomer_UC>();

            //services.AddScoped<CreateCustomer_UC>();

            //services.AddScoped<UpdateCustomer_UC>();

            ////================= Variant Price ==============//
            //services.AddScoped<variantGetPriceByVariantID_UC>();

            //services.AddScoped<CreateVariantPrice_UC>();
            //services.AddScoped<UpdateVariantPrice_UC>();
            //services.AddScoped<DeleteVariantPrice_UC>();
            //services.AddScoped<GetByIdVariantPrice_UC>();


            ////================= Variant Option Value =================//
            //services.AddScoped<CreateVariantOptionValue_UC>();
            //services.AddScoped<UpdateVariantOptionValue_UC>();
            //services.AddScoped<GetByIdVariantOptionValue_UC>();
            //services.AddScoped<DeleteVariantOptionValue_UC>();

            ////============== ProductOptionType  ==============
            //services.AddScoped<CreateProductOptionalType_UC>();
            //services.AddScoped<DeleteProductOptionalType_UC>();
            //services.AddScoped<GetByIdProductOptionalType_UC>();
            //services.AddScoped<UpdateProductOptionalType_UC>();


            ////================= Forget Pass ==============//
            //services.AddScoped<ForgotResetPassword_UC>();
            //services.AddScoped<ForgotVerifyOtp_UC>();
            //services.AddScoped<ForgotRequestOtp_UC>();



            ////================= Provider ==============//
            //services.AddScoped<GetAllProviders_UC>();
            //services.AddScoped<CreateProvider_UC>();
            //services.AddScoped<DeleteProvider_UC>();
            //services.AddScoped<GetByIdProvider_UC>();
            //services.AddScoped<UpdateProvider_UC>();

            //================= Account Block ==============//

            return services;
        }
    }
}
/* =================================================================================================
 * ======================= EF CORE MIGRATION – URBANSTEP (QUẢN LÝ BÁN GIÀY) =========================
 * =================================================================================================
 *
 * 📌 CẤU TRÚC DỰ ÁN (CLEAN ARCHITECTURE)
 *
 * QuanLyBanGiay
 * ├── API
 * │   └── UrbanStep
 * │       → Startup Project (Program.cs, appsettings.json)
 * │
 * ├── Application
 * │   └── UrbanStep.Application
 * │
 * ├── Domain
 * │   └── UrbanStep.Domain
 * │
 * └── Infrastructure
 *     └── UrbanStep.Infrastructure
 *         → Chứa AppDbContext
 *         → Chứa Entity Configuration
 *         → Chứa thư mục Migrations
 *
 * 👉 NGUYÊN TẮC:
 * - Migration LUÔN tạo ở: UrbanStep.Infrastructure
 * - Migration LUÔN chạy bằng startup: API/UrbanStep
 *
 * -------------------------------------------------------------------------------------------------
 * ⚠️ TRƯỚC KHI CHẠY MIGRATION (BẮT BUỘC)
 *
 * 1️⃣ Đứng tại thư mục chứa file QuanLyBanGiay.sln
 * 2️⃣ Pull code mới nhất từ Git:
 *      git fetch
 *      git pull
 * 3️⃣ Build solution không lỗi
 *
 * -------------------------------------------------------------------------------------------------
 * 🟢 (1) TẠO MIGRATION MỚI (KHÔNG GHI ĐÈ MIGRATION CŨ)
 *
 * Dùng khi:
 * - Thêm bảng
 * - Thêm / sửa cột
 * - Thay đổi quan hệ Entity
 *
 * LỆNH CHUẨN:
 
   dotnet ef migrations add ThemThuocTinhProductName -p UrbanStep.Infrastructure ^ -s UrbanStep ^ -o Persistence\Migrations 

dotnet ef migrations add ChinhSuaLaiCacBangDatabase ^ -p UrbanStep.Infrastructure ^ -s UrbanStep ^ -o Persistence\Migrations 
 * 🟢 (2) APPLY MIGRATION VÀO DATABASE
 *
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
