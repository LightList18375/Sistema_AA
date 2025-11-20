using SistemaAA.model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaAA.model
{
    [Table("Operador")]
    public class Operador
    {
        [Key]
        public int Id_operador { get; set; }
        public short Id_sistema { get; set; }
        public string Nome { get; set; }
        public DateTime Data_nasc { get; set; }
        public string Turno { get; set; }
        public byte nivel_clearance { get; set; }

        // Relacionamento
        public Sistema Sistema { get; set; }
    }
}
