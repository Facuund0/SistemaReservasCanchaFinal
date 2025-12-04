using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BibliotecaFacundo.Data;
using BibliotecaFacundo.Models;
using BibliotecaFacundo.Repository;

namespace BibliotecaFacundo.Repository
{
    public class CanchaRepository
    {
        private AplicationDbContext _context = new AplicationDbContext();

        public void Agregar(Cancha cancha)
        {
            _context.Canchas.Add(cancha);
            _context.SaveChanges();
        }

        public List<Cancha> Listar()
        {
            return _context.Canchas.ToList();
        }

        public Cancha ObtenerPorId(int id)
        {
            return _context.Canchas.FirstOrDefault(x => x.Id == id);
        }
    }
}


