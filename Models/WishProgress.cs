using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WishListAPI.Models
{
    public class WishProgress
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        
        [Required]
        public int WishId { get; set; }
        
        [Required]
        public StatusSecreto StatusSecreto { get; set; } = StatusSecreto.NaoIniciado;
        
        [MaxLength(1000)]
        public string? NotaPrivada { get; set; }
        
        public DateTime? DataInicio { get; set; }
        
        public DateTime? DataRealizacao { get; set; }
        
        [MaxLength(2000)]
        public string? FotosRealizacao { get; set; } // URLs separadas por vírgula
        
        [MaxLength(1000)]
        public string? NotaRealizacao { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public DateTime? UpdatedAt { get; set; }
        
        // Navegação
        [ForeignKey("WishId")]
        public Wish Wish { get; set; }
    }
}