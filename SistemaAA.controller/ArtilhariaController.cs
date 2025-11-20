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
    }
}