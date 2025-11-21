using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaAA.model
{
    [Table("Alvo")]
    public class Alvo
    {
        [Key]
        public int Id_alvos { get; set; }
        public short Id_sistema { get; set; }
        public bool St_identificacao { get; set; }
        public bool St_combat { get; set; }
        public byte Prioridade { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public decimal? Altura { get; set; }
        public string Direcao { get; set; }
        public decimal Velocidade_kmH { get; set; }

        // Relacionamento
        public Sistema Sistema { get; set; }
    }
}
