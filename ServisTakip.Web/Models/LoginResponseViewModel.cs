namespace ServisTakip.Web.Models;

public class LoginResponseViewModel
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpireAt { get; set; }

    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
}