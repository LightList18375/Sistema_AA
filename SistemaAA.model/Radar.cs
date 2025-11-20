namespace SistemaAA.model
{
    public class Radar
    {
        public short Id_radar { get; set; }
        public short Id_sistema { get; set; }
        public decimal? Alcance { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }

        // Relacionamento
        public Sistema Sistema { get; set; }
    }
}
