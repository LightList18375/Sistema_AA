using Microsoft.EntityFrameworkCore;
using SistemaAA.model;

namespace SistemaAA.controller
{
    public class ArtilhariaController
    {
        public List<Artilharia> Listar()
        {
            using var db = new AppDbContext();
            return db.Artilharia
                .Include(a => a.Sistema)
                .ToList();
        }

        public bool Cadastrar(Artilharia novaArtilharia)
        {
            try
            {
                using var db = new AppDbContext();
                db.Artilharia.Add(novaArtilharia);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public List<Artilharia> Filtrar(string termo)
        {
            using var db = new AppDbContext();

            termo = termo.ToLower();

            return db.Artilharia
                .Include(r => r.Sistema)
                .Where(r =>
                    r.Id_arma.ToString().Contains(termo) ||
                    r.Id_sistema.ToString().Contains(termo)
                )
                .ToList();
        }
    }
}