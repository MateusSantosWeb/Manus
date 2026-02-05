using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WishListAPI.Models
{
    public class Wish
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        
        [Required]
        // MUDANÇA ESSENCIAL: IdentityUser utiliza string para o ID
        public string UserId { get; set; } = string.Empty; 
        
        [Required]
        [MaxLength(200)]
        public string Titulo { get; set; } = string.Empty;
        
        [MaxLength(1000)]
        public string? Descricao { get; set; }
        
        [Required]
        public WishCategoria Categoria { get; set; }
        
        [Required]
        public WishPrioridade Prioridade { get; set; }
        
        [MaxLength(500)]
        public string? Link { get; set; }
        
        [MaxLength(500)]
        public string? ImagemUrl { get; set; }
        
        [Required]
        public WishStatus Status { get; set; } = WishStatus.Pendente;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // Recomendado usar UtcNow
        
        public DateTime? UpdatedAt { get; set; }
        
        // Navegação
        [ForeignKey("UserId")]
        public User User { get; set; } = null!; // null! avisa o compilador que o EF vai preencher isso
        
        public WishProgress? Progress { get; set; }
    }
}