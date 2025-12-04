using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaFacundo.Models
{
    public class Reserva
    {
        public int Id { get; set; }
        public int SocioId { get; set; }
        public int CanchaId { get; set; }
        public DateTime FechaHora { get; set; }

        public string Estado { get; set; } // En curso - Finalizado - Pendiente

        public Socio Socio { get; set; }
        public Cancha Cancha { get; set; }
    }
}
