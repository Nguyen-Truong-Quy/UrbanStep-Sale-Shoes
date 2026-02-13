namespace UrbanStep.Application.UseCaseDTO.Account_DTO
{
    public sealed record AccountOutputDTO(
        int IDAccount,
        string Email,
        int IDRole,
        string TenRole,
        bool islocked,
        string AuthProvider // Trả về tên provider (ví dụ: "Google")
    );
}