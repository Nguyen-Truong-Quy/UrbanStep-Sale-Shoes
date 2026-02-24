using System.ComponentModel.DataAnnotations;

namespace UrbanStep.Application.UseCaseDTO.Account_DTO.RegisterDTO
{
    public class RegisterRequestDTO
    {
        [Required(ErrorMessage = "Tên tài khoản là bắt buộc")]
        [StringLength(50,ErrorMessage = "Tên tài khoản tối đa 50 kí tự")]
        public string UserName { get; set; } = default!;

        [Required(ErrorMessage = "Email là bắt buộc")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password bắt buộc phải có")]
        public string Password { get; set; } = "";

        public string CustomerName { get; set; } = "";
        public string address { get; set; }

        public string? phone { get; set; } = "";
        public string? Description_User { get; set; }
        public DateTime? Date { get; set; }
    }
}
