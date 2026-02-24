using UrbanStep.Domain.Entity.EAccount;

namespace UrbanStep.Application.UseCaseDTO.Account_DTO
{
    public static class AccountMapping
    {
        public static AccountOutputDTO ToResult(this Account e)
        {
            return new AccountOutputDTO(
                e.IDAccount,
                e.Email ?? "",
                e.username ?? "",
                e.IDRole,
                e.Role?.TenRole ?? "Customer",
                e.IsLocked,
                e.AuthProvider.ToString() // Chuyển Enum sang String để trả về
            );
        }
    }
}
