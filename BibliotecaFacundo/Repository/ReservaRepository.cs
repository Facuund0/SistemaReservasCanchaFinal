using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BibliotecaFacundo.Data;
using BibliotecaFacundo.Models;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaFacundo.Repository
{
    public class ReservaRepository
    {
        private AplicationDbContext _context = new AplicationDbContext();

        public void Agregar(Reserva reserva)
        {
            _context.Reservas.Add(reserva);
            _context.SaveChanges();
        }

        public List<Reserva> Listar()
        {
            return _context.Reservas
                .Include(r => r.Socio)
                .Include(r => r.Cancha)
                .ToList();
        }

        public bool ExisteReserva(int canchaId, DateTime fecha)
        {
            return _context.Reservas.Any(r => r.CanchaId == canchaId && r.FechaHora == fecha);
        }
    }
}
