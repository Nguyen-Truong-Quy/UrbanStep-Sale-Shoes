namespace UrbanStep.Application.UseCaseDTO.Account_DTO.ForgetPasswordDTO
{
    public class ForgotResetDto
    {
        public string Email { get; set; } = ""; 
        public string Token { get; set; } = ""; 
        public string NewPassword { get; set; } = "";
    }
}
