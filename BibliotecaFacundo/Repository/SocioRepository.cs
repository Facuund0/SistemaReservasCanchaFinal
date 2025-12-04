using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BibliotecaFacundo.Data;
using BibliotecaFacundo.Models;

namespace BibliotecaFacundo.Repository
{
    namespace BibliotecaFacundo.Repository
    {
        public class SocioRepository
        {
            private AplicationDbContext _context = new AplicationDbContext();

            public void Agregar(Socio socio)
            {
                _context.Socios.Add(socio);
                _context.SaveChanges();
            }

            public List<Socio> Listar()
            {
                return _context.Socios.ToList();
            }

            public Socio ObtenerPorId(int id)
            {
                return _context.Socios.FirstOrDefault(x => x.Id == id);
            }
        }
    }
}
