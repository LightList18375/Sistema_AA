using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaAA.model
{
    [Table("Radar")]
    public class Radar
    {
        [Key]
        public short Id_radar { get; set; }
        public short Id_sistema { get; set; }
        public decimal? Alcance { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }

        // Relacionamento
        public Sistema Sistema { get; set; }
    }
}
