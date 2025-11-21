using SistemaAA.model;
using Microsoft.EntityFrameworkCore;

namespace SistemaAA.controller
{
    public class RadarController
    {
        public List<Radar> Listar()
        {
            using var db = new AppDbContext();
            return db.Radar
                .Include(r => r.Sistema)
                .ToList();
        }

        public bool Cadastrar(Radar novoRadar)
        {
            try
            {
                using var db = new AppDbContext();
                db.Radar.Add(novoRadar);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public List<Radar> Filtrar(string termo)
        {
            using var db = new AppDbContext();

            termo = termo.ToLower();

            return db.Radar
                .Include(r => r.Sistema)
                .Where(r =>
                    r.Id_radar.ToString().Contains(termo) ||
                    r.Id_sistema.ToString().Contains(termo)
                )
                .ToList();
        }
    }
}