using System.ComponentModel.DataAnnotations;

namespace HandsOnWorkVII.Models
{
    public class Base
    {
        [Key]
        public int Id { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.Now;
    }
}
