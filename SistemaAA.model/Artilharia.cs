using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaAA.model
{
    [Table("Artilharia")]
    public class Artilharia
    {
        [Key]
        public int Id_arma { get; set; }
        public short Id_sistema { get; set; }
        public string Descrição { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public bool Estatus { get; set; }

        public Sistema Sistema { get; set; }
    }
}
