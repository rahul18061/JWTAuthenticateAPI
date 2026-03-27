using System.ComponentModel.DataAnnotations.Schema;

namespace JWTAuthenticateAPI.Models
{
    public class AllClass
    {
        public class LoginRequest
        {
            public string Username { get; set; }
            public string Password { get; set; }
        }


        public class User
        {
            public int UserID { get; set; }
            public int RoleID { get; set; }
            public string UserName { get; set; } = null!;
            public string Email { get; set; } = null!;
            public string PasswordHash { get; set; } = null!;
            public string Phone { get; set; } = null!;
            public bool IsActive { get; set; }
            public DateTime CreatedAt { get; set; }
        }
    }
}
