using System.ComponentModel.DataAnnotations;

namespace HandsOnWorkVII.Models
{
    public class Imovel : Base
    {
        public int TipoImovelId { get; set; }
        public required TipoImovel TipoImovel { get; set; }
        public int CodigoImovel { get; set; }

        [MaxLength(100)]
        public required string Descricao { get; set; }
    }
}
