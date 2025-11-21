using Microsoft.EntityFrameworkCore;
using SistemaAA.model;
using System.Linq;

namespace SistemaAA.controller
{
    public class OperadorController
    {
        public bool ValidarOperador(string nome, short idOperador, out Operador operador)
        {
            using var db = new AppDbContext();

            operador = db.Operador
                .Where(o => o.Nome == nome && o.Id_operador == idOperador)
                .FirstOrDefault();

            return operador != null;
        }
    }
}