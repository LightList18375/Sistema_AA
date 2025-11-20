using SistemaAA.model;
using Microsoft.EntityFrameworkCore;
using MinhaApp.Model;

namespace SistemaAA.controller
{
    public class ArtilhariaController
    {
        public List<Artilharia> Listar()
        {
            using var db = new AppDbContext();
            return db.Artilharias
                .Include(a => a.Sistema)
                .ToList();
        }
    }
}