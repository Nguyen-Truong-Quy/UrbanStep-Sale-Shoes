using UrbanStep.Domain.Entity.EAccount;

namespace UrbanStep.Application.UseCaseDTO.Account_DTO
{
    public static class AccountMapping
    {
        public static Account ToEntity(this AccountDTOInput input)
        {
            return Account.Create(
                input.Email,
                input.Pass,
                input.IDRole,
                input.CreateDate
            );
        }

        public static AccountOutputDTO ToResult(this Account e)
        {
            return new AccountOutputDTO(
                e.IDAccount,
                e.Email,
                e.IDRole,
                e.Role?.TenRole ?? "Customer", // lấy TenRole từ Role
                e.IsLocked
            );
        }
    }
}
