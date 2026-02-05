using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace WishListAPI.Models; // Verifique se o nome da sua pasta é exatamente Models

public class User : IdentityUser
{
    [Required]
    [StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    public UserRole Role { get; set; } = UserRole.Namorado;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Wish> Wishes { get; set; } = new();
}