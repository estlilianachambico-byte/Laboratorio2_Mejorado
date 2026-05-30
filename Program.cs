namespace lab_2
{
    using System;
    using System.Collections.Generic;

    namespace SistemaGestionAcademica
    {
        class Program
        {
            static void Main(string[] args)
            {
                
                string nombre = PedirCadenaNoVacia("Ingrese el Nombre del estudiante: ");
                string apellido = PedirCadenaNoVacia("Ingrese el Apellido del estudiante: ");
                string carnet = PedirCarnetValido("Ingrese el Número de Carnet (mínimo 6 dígitos numéricos): ");
                string carrera = PedirCarreraValida();
                int paralelo = PedirEnteroPositivo("Ingrese el Paralelo (Número positivo): ");

                const int NUM_ASIGNATURAS = 5;
                double sumaNotas = 0;
                List<string> listaAsignaturas = new List<string>();
                List<double> listaNotas = new List<double>();

                
                for (int i = 1; i <= NUM_ASIGNATURAS; i++)
                {
                    Console.WriteLine($"\nAsignatura {i}");
                    string asig = PedirCadenaNoVacia($"Nombre de la asignatura [{i}]: ");

                    double nota = -1;
                    while (nota < 0 || nota > 100)
                    {
                        Console.Write($"Nota para {asig}: ");
                        if (!double.TryParse(Console.ReadLine(), out nota) || nota < 0 || nota > 100)
                        {
                            Console.WriteLine("Nota inválida (0-100).");
                        }
                    }

                    listaAsignaturas.Add(asig);
                    listaNotas.Add(nota);
                    sumaNotas += nota;
                }

                

                
                double promedioOriginal = sumaNotas / NUM_ASIGNATURAS;

                
                int ultimosDosDigitos = ObtenerUltimosDosDigitos(carnet);

                
                double bono = ultimosDosDigitos * 0.07;

                
                double promedioFinal = promedioOriginal + bono;
                if (promedioFinal > 100)
                {
                    promedioFinal = 100; // Tope máximo de 100 puntos
                }

                
                string clasificacion = ObtenerClasificacion(promedioFinal);

                
                string estado = (promedioFinal >= 51) ? "APROBADO" : "REPROBADO";

                
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("              RESUMEN DE RESULTADOS               ");
                Console.WriteLine("==================================================");
                Console.WriteLine($"Estudiante: {nombre} {apellido}");
                Console.WriteLine($"C.I.: {carnet} | Carrera: {carrera} | Paralelo: {paralelo}");
                Console.WriteLine("--------------------------------------------------");
                for (int i = 0; i < NUM_ASIGNATURAS; i++)
                {
                    Console.WriteLine($" – {listaAsignaturas[i]}: {listaNotas[i]:F2}");
                }
                Console.WriteLine("--------------------------------------------------");

                
                Console.WriteLine($"Promedio Original:   {promedioOriginal:F2}");
                Console.WriteLine($"Bono Calculado (7%): {bono:F2}  (Dígitos evaluados: {ultimosDosDigitos:D2})");
                Console.WriteLine($"Promedio Final:      {promedioFinal:F2}");
                Console.WriteLine($"Estado Académico:    {estado}");
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine($"Clasificación:       {clasificacion.ToUpper()}");
                Console.WriteLine("==================================================");

                Console.WriteLine("\nPresione cualquier tecla para salir...");
                Console.ReadKey();
            }

            
            static int ObtenerUltimosDosDigitos(string carnet)
            {
                if (carnet.Length >= 2)
                {
                    string ultimosDos = carnet.Substring(carnet.Length - 2);
                    return int.Parse(ultimosDos);
                }
                return 0;
            }

            
            static string ObtenerClasificacion(double notaFinal)
            {
                if (notaFinal >= 90) return "Excelente";
                if (notaFinal >= 70) return "Bueno";
                if (notaFinal >= 51) return "Regular";
                return "Observado";
            }

            
            static string PedirCadenaNoVacia(string m)
            {
                string e;
                do
                {
                    Console.Write(m);
                    e = Console.ReadLine()?.Trim();
                } while (string.IsNullOrEmpty(e));
                return e;
            }

            static string PedirCarnetValido(string m)
            {
                while (true)
                {
                    Console.Write(m);
                    string c = Console.ReadLine()?.Trim();
                    if (c.Length >= 6 && long.TryParse(c, out _))
                    {
                        return c;
                    }
                    Console.WriteLine("Error: Mínimo 6 dígitos.");
                }
            }

            static string PedirCarreraValida()
            {
                List<string> c = new List<string> { "Ingenieria de Sistemas", "Ingenieria Industrial", "Ingenieria Civil", "Ingenieria Electronica" };
                while (true)
                {
                    Console.WriteLine("Seleccione su carrera:");
                    for (int i = 0; i < c.Count; i++)
                    {
                        Console.WriteLine($" [{i + 1}] {c[i]}");
                    }
                    Console.Write("Opción: ");
                    string ent = Console.ReadLine();
                    if (int.TryParse(ent, out int op) && op >= 1 && op <= c.Count)
                    {
                        return c[op - 1];
                    }
                }
            }

            static int PedirEnteroPositivo(string m)
            {
                int n;
                while (true)
                {
                    Console.Write(m);
                    if (int.TryParse(Console.ReadLine(), out n) && n > 0)
                    {
                        return n;
                    }
                    Console.WriteLine("Error: Debe ser positivo.");
                }
            }
        }
    }
}