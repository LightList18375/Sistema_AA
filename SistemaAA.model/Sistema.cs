using SistemaAA.model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaAA.model
{
    [Table("Sistema")]
    public class Sistema
    {
        [Key]
        public short Id_sistema { get; set; }
        public bool Estatus { get; set; }

        // Relacionamentos
        public ICollection<Operador> Operadores { get; set; }
        public ICollection<Radar> Radares { get; set; }
        public List<Alvo> Alvos { get; set; }
        public ICollection<Artilharia> Artilharias { get; set; }
    }
}
