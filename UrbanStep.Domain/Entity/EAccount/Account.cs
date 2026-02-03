using System.ComponentModel.DataAnnotations.Schema;
using UrbanStep.Domain.Entity.ECustomer;
using UrbanStep.Domain.Entity.Token;

namespace UrbanStep.Domain.Entity.EAccount
{
    public enum LoginMethodName
    {
        Local = 0,
        Google = 1,
        Facebook = 2,
    }

    public class Account
    {
        public int IDAccount { get; set; }
        public string? Email { get; set; }
        public string? Pass { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // Giữ 1 cái này thôi
        public int IDRole { get; set; }

        public LoginMethodName AuthProvider { get; set; } = LoginMethodName.Local;

        public string? GoogleId { get; set; }
        public string? FacebookId { get; set; }

        public string? username { get; set; }

        public bool IsLocked { get; set; } = false;
        public DateTime? LockedUntilUtc { get; set; } = DateTime.UtcNow;
        public string? LockReason { get; set; }
        public DateTime? LockUpdatedAtUtc { get; set; } = DateTime.UtcNow;
        public int? LockUpdatedBy { get; set; }

        // Navigation property
        public Role Role { get; set; }
        public Customer? Customer { get; set; }
        public virtual ICollection<AccountBlock> AccountBlocks { get; set; } = new List<AccountBlock>();
        public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

        // Change 'string provider' to 'LoginMethodName provider'
        public static Account Create(string userName, string pass, int idRole, DateTime CreatedAt, LoginMethodName provider = LoginMethodName.Local, string? googleId = null)
        {
            return new Account
            {
                username = userName,
                Pass = pass,
                IDRole = idRole,
                CreatedAt = CreatedAt,
                AuthProvider = provider, // Now types match (Enum to Enum)
                GoogleId = googleId
            };
        }
    }
}