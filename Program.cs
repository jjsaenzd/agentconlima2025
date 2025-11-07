using System;
using System.Linq;
using AgenteRRHH.Models;
using AgenteRRHH.Services;

namespace AgenteRRHH
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Agente RRHH (PoC) ===");
            Console.WriteLine("Cargando datos de Empleados.xlsx ...");
            var excelPath = args.Length > 0 ? args[0] : "Empleados.xlsx";

            var excel = new ExcelService(excelPath);
            var empleados = excel.CargarEmpleados();

            if (empleados.Count == 0)
            {
                Console.WriteLine("No se encontraron empleados. Verifique el archivo Excel.");
                return;
            }

            Console.WriteLine($"Empleados cargados: {empleados.Count}");
            Console.WriteLine("Ejemplo: escribe 'vacaciones Ana Torres' o 'correo Luis Pérez'");
            Console.WriteLine("Escribe 'clima Ana Torres' para consultar clima (API pública).");
            Console.WriteLine("Escribe 'salir' para terminar.");

            var clima = new ClimaService();

            while (true)
            {
                Console.Write("\n> ");
                var input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) continue;
                if (input.Trim().ToLower() == "salir") break;

                var tokens = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                if (tokens.Length < 2)
                {
                    Console.WriteLine("Formato: <consulta> <Nombre Apellido> (ej. 'vacaciones Ana Torres')");
                    continue;
                }

                var comando = tokens[0].ToLower();
                var nombre = tokens[1].Trim();

                var empleado = empleados.FirstOrDefault(e => e.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
                if (empleado == null)
                {
                    Console.WriteLine($"No encontré a '{nombre}'. Revisa Empleados.xlsx");
                    continue;
                }

                switch (comando)
                {
                    case "vacaciones":
                        Console.WriteLine($"{empleado.Nombre} tiene {empleado.Vacaciones} días de vacaciones.");
                        break;
                    case "correo":
                        Console.WriteLine($"{empleado.Nombre} - Correo: {empleado.Correo}");
                        break;
                    case "puesto":
                        Console.WriteLine($"{empleado.Nombre} - Puesto: {empleado.Puesto}");
                        break;
                    case "clima":
                        // Para demo, ciudad fija o por puesto
                        var ciudad = empleado.Ciudad ?? "Lima";
                        var info = clima.ObtenerClimaActual(ciudad);
                        Console.WriteLine($"Clima en {ciudad}: {info}");
                        break;
                    default:
                        Console.WriteLine("Comando no reconocido. Usa: vacaciones|correo|puesto|clima");
                        break;
                }
            }

            Console.WriteLine("Hasta pronto!");
        }
    }
}