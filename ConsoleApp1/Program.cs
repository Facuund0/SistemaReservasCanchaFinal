using BibliotecaFacundo.Models;
using BibliotecaFacundo.Repository;
using BibliotecaFacundo.Repository.BibliotecaFacundo.Repository;

CanchaRepository canchaRepo = new CanchaRepository();
SocioRepository socioRepo = new SocioRepository();
ReservaRepository reservaRepo = new ReservaRepository();

int opcion = 0;

while (opcion != 6)
{
    Console.WriteLine("Sistema de Reservas");
    Console.WriteLine("1_Registrar cancha");
    Console.WriteLine("2_Registrar socio");
    Console.WriteLine("3_Registrar reserva");
    Console.WriteLine("4_Listar reservas");
    Console.WriteLine("5_Reporte de uso por cancha");
    Console.WriteLine("6_Salir");
    Console.Write("Opción: ");

   
    while (!int.TryParse(Console.ReadLine(), out opcion) || opcion < 1 || opcion > 6)
    {
        Console.Write("Escribí una opción válida (1-6): ");
    }

    Console.Clear();

    switch (opcion)
    {
        case 1:
            Console.Write("Nombre cancha: ");
            string nombre = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(nombre))
            {
                Console.Write("Escribí un nombre válido: ");
                nombre = Console.ReadLine();
            }

            Console.Write("Tipo (futbol, tenis, padel): ");
            string tipo = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(tipo))
            {
                Console.Write("Ese tipo no existe, Escribí uno válido: ");
                tipo = Console.ReadLine();
            }

            canchaRepo.Agregar(new Cancha()
            {
                Nombre = nombre,
                Tipo = tipo
            });

            Console.WriteLine("Cancha registrada");
            break;

        case 2:
            Console.Write("Nombre socio: ");
            string nom = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(nom))
            {
                Console.Write("Escribí un nombre válido: ");
                nom = Console.ReadLine();
            }

            Console.Write("Documento: ");
            string doc = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(doc))
            {
                Console.Write("Documento inválido, probá de nuevo: ");
                doc = Console.ReadLine();
            }

            Console.Write("Correo: ");
            string cor = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(cor) || !cor.Contains("@"))
            {
                Console.Write("El correo está mal, escribilo bien: ");
                cor = Console.ReadLine();
            }

            socioRepo.Agregar(new Socio()
            {
                Nombre = nom,
                Documento = doc,
                Correo = cor
            });

            Console.WriteLine("Socio registrado");
            break;

        case 3:
            Console.WriteLine("ID Socio:");
            socioRepo.Listar().ForEach(s => Console.WriteLine($"{s.Id} - {s.Nombre}"));

            int idSocio;
            while (!int.TryParse(Console.ReadLine(), out idSocio) || socioRepo.ObtenerPorId(idSocio) == null)
            {
                Console.Write("Ese socio no existe, poné un ID válido: ");
            }

            Console.WriteLine("ID Cancha:");
            canchaRepo.Listar().ForEach(c => Console.WriteLine($"{c.Id} - {c.Nombre}"));

            int idCancha;
            while (!int.TryParse(Console.ReadLine(), out idCancha) || canchaRepo.ObtenerPorId(idCancha) == null)
            {
                Console.Write("Esa cancha no existe, poné un ID válido: ");
            }

            Console.Write("Fecha y hora (Año-Mes-Día Horas:Minutos): ");
            DateTime fecha;

            while (!DateTime.TryParse(Console.ReadLine(), out fecha))
            {
                Console.Write("escribí la fecha correctamente (Año-Mes-Día Horas:Minutos): ");
            }

            if (reservaRepo.ExisteReserva(idCancha, fecha))
            {
                Console.WriteLine("La cancha ya está reservada en ese horario");
                break;
            }

            reservaRepo.Agregar(new Reserva()
            {
                SocioId = idSocio,
                CanchaId = idCancha,
                FechaHora = fecha,
                Estado = fecha > DateTime.Now ? "Pendiente" : "En curso"
            });

            Console.WriteLine("Reserva cargada");
            break;

        case 4:
            var reservas = reservaRepo.Listar();

            foreach (var r in reservas)
            {
                Console.WriteLine($"{r.Id} - {r.Socio.Nombre} - {r.Cancha.Nombre} - {r.FechaHora} - {r.Estado}");
            }
            break;

        case 5:
            var lista = reservaRepo.Listar()
                                   .GroupBy(r => r.Cancha.Nombre)
                                   .Select(g => new
                                   {
                                       Cancha = g.Key,
                                       Cant = g.Count()
                                   });

            Console.WriteLine("Cancha - Cantidad de veces reservada");
            foreach (var item in lista)
            {
                Console.WriteLine($"{item.Cancha} - {item.Cant}");
            }
            break;
    }

    Console.WriteLine("Presione una tecla para continuar");
    Console.ReadKey();
    Console.Clear();
}
