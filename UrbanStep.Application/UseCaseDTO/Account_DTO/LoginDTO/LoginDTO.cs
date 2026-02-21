namespace UrbanStep.Application.UseCaseDTO.Account_DTO.LoginDTO
{
    public record LoginInputDTO(string identifier, string Password);

   
    public record LoginOutputDTO(
        string AccessToken,
        string RefreshTokenRaw,
        DateTime RefreshExpiresAt,
        int AccountId,
        string identifier,
        string RoleName
    );
}
