using UrbanStep.Domain.Entity.EAccount;

namespace UrbanStep.Application.UseCaseDTO.Account_DTO
{
    // Cập nhật record input
    public sealed record AccountDTOInput(
        string Email,
        string? Pass,            // Có thể null nếu login Google/FB
        int IDRole,
        LoginMethodName Provider, // Frontend phải gửi lên là đang login kiểu gì
        string? ExternalId        // ID của Google/FB (nếu có)
    );
}