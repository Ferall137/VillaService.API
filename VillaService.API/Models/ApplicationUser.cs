namespace VillaService.API.Models
{
    public class ApplicationUser
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string Role { get; set; } = "User";
    }
}
