namespace SistemaAA.model
{
    public class Artilharia
    {
        public int Id_arma { get; set; }
        public short Id_sistema { get; set; }
        public string Descrição { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public bool Estatus { get; set; }

        public Sistema Sistema { get; set; }
    }
}
