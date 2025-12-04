using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaFacundo.Models
{
    public class Cancha
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Tipo { get; set; } // futbol, tenis, padel
        public bool Activa { get; set; } = true;

        public ICollection<Reserva> Reservas { get; set; }
    }
}
