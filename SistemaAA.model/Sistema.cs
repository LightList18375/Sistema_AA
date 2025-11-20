using SistemaAA.Model;

namespace SistemaAA.model
{
    public class Sistema
    {
        public short Id_sistema { get; set; }
        public bool Estatus { get; set; }

        // Relacionamentos
        public ICollection<Operador> Operadores { get; set; }
        public ICollection<Radar> Radares { get; set; }
        public ICollection<Alvo> Alvos { get; set; }
        public ICollection<Artilharia> Artilharias { get; set; }
    }
}
