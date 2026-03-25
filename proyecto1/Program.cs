using System;

class Parqueo
{
    static void Main()
    {
        //  REGISTRO INICIAL 
        Console.WriteLine("=== SISTEMA DE PARQUEO ===");

        Console.Write("Nombre del operador: ");
        string operador = Console.ReadLine();

        string codigo = "";
        while (codigo.Length != 4)
        {
            Console.Write("Codigo de turno (4 caracteres): ");
            codigo = Console.ReadLine();
        }

        int capacidad = 0;
        while (capacidad < 10)
        {
            Console.Write("Capacidad (minimo 10): ");
            int.TryParse(Console.ReadLine(), out capacidad);
        }

        // ===== VARIABLES =====
        int ticketsCreados = 0;
        int ticketsCerrados = 0;
        double dinero = 0;
        int tiempo = 0;

        bool ticketActivo = false;

        string placa = "";
        int tipo = 0;
        string cliente = "";
        int entrada = 0;
        bool vip = false;

        int opcion = 0;

        //  MENU 
        while (opcion != 5)
        {
            Console.WriteLine("\nMENU");
            Console.WriteLine("1. Crear ticket");
            Console.WriteLine("2. Registrar salida");
            Console.WriteLine("3. Ver estado");
            Console.WriteLine("4. Simular tiempo");
            Console.WriteLine("5. Salir");

            Console.Write("Opcion: ");
            int.TryParse(Console.ReadLine(), out opcion);

            //  CREAR TICKET 
            if (opcion == 1)
            {
                if (ticketActivo)
                {
                    Console.WriteLine("Ya hay un ticket activo.");
                }
                else if (ticketsCreados - ticketsCerrados >= capacidad)
                {
                    Console.WriteLine("Parqueo lleno.");
                }
                else
                {
                    do
                    {
                        Console.Write("Placa (6-8 caracteres): ");
                        placa = Console.ReadLine();
                    }
                    while (placa.Length < 6 || placa.Length > 8 || placa.Contains(" "));

                    do
                    {
                        Console.Write("Tipo (1 Moto, 2 Auto, 3 Pickup): ");
                        int.TryParse(Console.ReadLine(), out tipo);
                    }
                    while (tipo < 1 || tipo > 3);

                    Console.Write("Nombre cliente: ");
                    cliente = Console.ReadLine();

                    Console.Write("VIP (s/n): ");
                    vip = Console.ReadLine().ToLower() == "s";

                    entrada = tiempo;
                    ticketActivo = true;
                    ticketsCreados++;

                    Console.WriteLine("Ticket creado.");
                }
            }

            //  REGISTRAR SALIDA 
            else if (opcion == 2)
            {
                if (!ticketActivo)
                {
                    Console.WriteLine("No hay ticket activo.");
                }
                else
                {
                    int minutos = tiempo - entrada;

                    double tarifa = 0;
                    if (tipo == 1) tarifa = 5;
                    else if (tipo == 2) tarifa = 10;
                    else tarifa = 15;

                    double monto = 0;

                    if (minutos <= 15)
                    {
                        monto = 0;
                    }
                    else
                    {
                        double horas = minutos / 60.0;
                        monto = Math.Ceiling(horas) * tarifa;

                        if (horas > 6) monto += 25;

                        if (vip) monto = monto * 0.9;
                    }

                    dinero += monto;
                    ticketsCerrados++;
                    ticketActivo = false;

                    Console.WriteLine("Tiempo: " + minutos + " minutos");
                    Console.WriteLine("Pago: Q" + monto);
                }
            }

            //  ESTADO 
            else if (opcion == 3)
            {
                int ocupados = ticketsCreados - ticketsCerrados;
                int disponibles = capacidad - ocupados;

                Console.WriteLine("Capacidad: " + capacidad);
                Console.WriteLine("Ocupados: " + ocupados);
                Console.WriteLine("Disponibles: " + disponibles);
                Console.WriteLine("Tiempo simulado: " + tiempo);
                Console.WriteLine("Recaudado: Q" + dinero);
                Console.WriteLine("Tickets creados: " + ticketsCreados);
                Console.WriteLine("Tickets cerrados: " + ticketsCerrados);
            }

            //  SIMULAR TIEMPO 
            else if (opcion == 4)
            {
                int minutos = 0;
                do
                {
                    Console.Write("Minutos a simular (1-1440): ");
                    int.TryParse(Console.ReadLine(), out minutos);
                }
                while (minutos < 1 || minutos > 1440);

                tiempo += minutos;

                Console.WriteLine("Tiempo actual: " + tiempo);
            }

            // SALIR 
            else if (opcion == 5)
            {
                Console.WriteLine("\nRESUMEN FINAL");
                Console.WriteLine("Operador: " + operador);
                Console.WriteLine("Turno: " + codigo);
                Console.WriteLine("Total recaudado: Q" + dinero);
                Console.WriteLine("Tickets creados: " + ticketsCreados);
                Console.WriteLine("Tickets cerrados: " + ticketsCerrados);
            }
        }
    }
}