using Microsoft.EntityFrameworkCore;
using SistemaAA.model;

namespace SistemaAA.Controller
{
    public class AlvosController
    {
        public List<Alvo> Listar()
        {
            using var db = new AppDbContext();
            return db.Alvos.ToList();
        }
    }
}
