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
    }
}
