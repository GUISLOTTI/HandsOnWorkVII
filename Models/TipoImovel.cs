using System.ComponentModel.DataAnnotations;

namespace HandsOnWorkVII.Models
{
    public class TipoImovel
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(50)]
        public required string Tipo { get; set; }
    }
}
