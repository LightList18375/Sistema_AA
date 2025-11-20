using SistemaAA.model;

namespace SistemaAA.Model
{
    public class Operador
    {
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
