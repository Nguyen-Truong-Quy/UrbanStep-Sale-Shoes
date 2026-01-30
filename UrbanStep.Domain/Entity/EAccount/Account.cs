using UrbanStep.Domain.Entity.ECustomer;
using UrbanStep.Domain.Entity.Token;

namespace UrbanStep.Domain.Entity.EAccount
{
    public class Account
    {
        public int IDAccount { get; set; }
        public string Email { get; set; }
        public string? Pass { get; set; }

        public DateTime CreatedAt { get; set; }

        public int IDRole { get; set; }
        public string? GoogleId { get; set; }

        public string AuthProvider { get; set; } = "Local";


        //public bool EmailConfirmed { get; private set; }
        //public DateTime? VerifyKeyExpiresAt { get; private set; }
        //public DateTime? LockoutUntil { get; private set; }
        //public int VerifySendCountToday { get; private set; }
        //public DateOnly? VerifySendCountDate { get; private set; }

        //public void MarkVerifyWindow(DateTime expiresAt) => VerifyKeyExpiresAt = expiresAt;
        //public void ConfirmEmail() { EmailConfirmed = true; VerifyKeyExpiresAt = null; }
        //public void LockoutFor(TimeSpan span) => LockoutUntil = DateTime.UtcNow.Add(span);
        //public bool IsLocked() => LockoutUntil.HasValue && LockoutUntil > DateTime.UtcNow;

        //public void BumpSendCount()
        //{
        //    var today = DateOnly.FromDateTime(DateTime.UtcNow);
        //    if (VerifySendCountDate != today) { VerifySendCountDate = today; VerifySendCountToday = 0; }
        //    VerifySendCountToday++;
        //}

        // navigation propro


        //mỗi account chỉ có 1 role
        public Role Role { get; set; }   

        // 1-1
        public Customer? Customer { get; set; }

        public virtual ICollection<AccountBlock> AccountBlocks { get; set; } = new List<AccountBlock>();
        public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

        public static Account Create(string email, string pass, int idRole, DateTime CreatedAt, string provider = "Local", string? googleId = null)
        {
            return new Account
            {
                Email = email,
                Pass = pass,
                IDRole = idRole,
                CreatedAt = CreatedAt,
                AuthProvider = provider,
                GoogleId = googleId
            };
        }
    }
}
