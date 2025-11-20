using SistemaAA.model;
using Microsoft.EntityFrameworkCore;
using MinhaApp.Model;

namespace SistemaAA.controller
{
    public class RadarController
    {
        public List<Radar> Listar()
        {
            using var db = new AppDbContext();
            return db.Radares
                .Include(r => r.Sistema)
                .ToList();
        }
    }
}
