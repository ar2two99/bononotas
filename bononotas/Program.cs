using System;

namespace SistemaGestionAcademica
{
    class Program
    {
        static void Main(string[] args)
        {
            const int NUM_ASIGNATURAS = 5;
            const int NOTA_APROBACION = 51;

            string continuar = "si";

            while (continuar == "si")
            {
                Console.Clear();

                Console.WriteLine(" SISTEMA DE GESTION ACADEMICA - RENDIMIENTO");
                // 1.Nombre
                string nombre = "";
                while (string.IsNullOrWhiteSpace(nombre))
                {
                    Console.Write("Ingrese el nombre del estudiante: ");
                    nombre = Console.ReadLine() ?? "";
                    if (string.IsNullOrWhiteSpace(nombre))
                    {
                        Console.WriteLine("-> Error: El nombre no puede estar vacio.");
                    }
                }

                // 2. Apellido
                string apellido = "";
                while (string.IsNullOrWhiteSpace(apellido))
                {
                    Console.Write("Ingrese el apellido del estudiante: ");
                    apellido = Console.ReadLine() ?? "";
                    if (string.IsNullOrWhiteSpace(apellido))
                    {
                        Console.WriteLine("-> Error: El apellido no puede estar vacio.");
                    }
                }

                // 3. Carnet (Minimo 6 numeros)
                int carnet = 0;
                bool carnetValido = false;
                while (!carnetValido)
                {
                    Console.Write("Ingrese el numero de carnet (minimo 6 numeros): ");
                    string entradaCarnet = Console.ReadLine() ?? "";

                    if (int.TryParse(entradaCarnet, out carnet) && entradaCarnet.Length >= 6)
                    {
                        carnetValido = true;
                    }
                    else
                    {
                        Console.WriteLine("-> Error: El carnet debe ser solo numeros y tener al menos 6 digitos.");
                    }
                }

                // 4. Carrera 
                string carrera = "";
                bool carreraValida = false;
                while (!carreraValida)
                {
                    Console.WriteLine("\nSeleccione la carrera:");
                    Console.WriteLine("1. Ingeniería de Sistemas");
                    Console.WriteLine("2. Ingeniería Industrial");
                    Console.WriteLine("3. Ingeniería Civil");
                    Console.WriteLine("4. Ingeniería Electrónica");
                    Console.Write("Opcion (1-4): ");
                    string opcionCarrera = Console.ReadLine() ?? "";

                    switch (opcionCarrera)
                    {
                        case "1": carrera = "Ingeniería de Sistemas"; carreraValida = true; break;
                        case "2": carrera = "Ingeniería Industrial"; carreraValida = true; break;
                        case "3": carrera = "Ingeniería Civil"; carreraValida = true; break;
                        case "4": carrera = "Ingeniería Electrónica"; carreraValida = true; break;
                        default: Console.WriteLine("-> Error: Seleccione una opcion valida entre 1 y 4."); break;
                    }
                }

                // 5. Validar Paralelo
                int paralelo = 0;
                bool paraleloValido = false;
                while (!paraleloValido)
                {
                    Console.Write("\nIngrese el paralelo (numero positivo): ");
                    string entradaParalelo = Console.ReadLine() ?? "";

                    if (int.TryParse(entradaParalelo, out paralelo) && paralelo > 0)
                    {
                        paraleloValido = true;
                    }
                    else
                    {
                        Console.WriteLine("-> Error: El paralelo debe ser un numero mayor a 0.");
                    }
                }

                int sumaNotas = 0;
                int cantidadAprobadas = 0;

                string[] materias = new string[NUM_ASIGNATURAS];
                int[] notas = new int[NUM_ASIGNATURAS];

                Console.WriteLine("\nINGRESO DE NOTAS");
                Console.WriteLine("Ingrese las notas de las 5 asignaturas (0 - 100)");

                for (int indice = 0; indice < NUM_ASIGNATURAS; indice++)
                {
                    string nombreMateria = "";
                    while (string.IsNullOrWhiteSpace(nombreMateria))
                    {
                        Console.Write($"\nNombre de la asignatura [{indice + 1}]: ");
                        nombreMateria = Console.ReadLine() ?? "";
                    }
                    materias[indice] = nombreMateria;

                    int nota = -1;
                    bool notaValida = false;
                    while (!notaValida)
                    {
                        Console.Write($"Nota obtenida en {materias[indice]}: ");
                        string entradaNota = Console.ReadLine() ?? "";

                        if (int.TryParse(entradaNota, out nota) && nota >= 0 && nota <= 100)
                        {
                            notaValida = true;
                        }
                        else
                        {
                            Console.WriteLine("-> Nota inválida. Debe ser entre 0 y 100. Vuelva a ingresar.");
                        }
                    }

                    notas[indice] = nota;
                    notas[indice] = nota;
                    sumaNotas = sumaNotas + nota;

                    if (nota >= NOTA_APROBACION)
                    {
                        cantidadAprobadas = cantidadAprobadas + 1;
                    }
                }

                // CALCULOS NUEVOS USANDO NUESTROS MÉTODOS
                double promedioOriginal = CalcularPromedio(sumaNotas, NUM_ASIGNATURAS);
                double bonoCalculado = CalcularBono(carnet);
                double promedioFinal = promedioOriginal + bonoCalculado;

                // Obtener la clasificacion de rendimiento según la escala
                string clasificacionObtenida = ObtenerClasificacion(promedioFinal);

                // Determinar el estado academico final basado en el promedio final con bono
                string estado = "";
                if (promedioFinal >= NOTA_APROBACION)
                {
                    estado = "APROBADO";
                }
                else
                {
                    estado = "REPROBADO";
                }

                // IMPRIMIR LOS RESULTADOS ACTUALIZADOS
                MostrarResultados(nombre, apellido, carnet, carrera, paralelo, materias, notas, promedioOriginal, bonoCalculado, promedioFinal, clasificacionObtenida, estado, cantidadAprobadas);

                Console.Write("\n¿Desea consultar otra situacion academica? (si/no): ");
                string respuesta = Console.ReadLine() ?? "";

                if (!string.IsNullOrWhiteSpace(respuesta))
                {
                    continuar = respuesta.Trim().ToLower();
                }
                else
                {
                    continuar = "no";
                }
            }

            Console.WriteLine("\nGracias por usar el sistema. suerte aprobando");
            Console.ReadKey();
        }


        static double CalcularPromedio(int suma, int cantidad)
        {
            return (double)suma / cantidad;
        }

        static double CalcularBono(int nroCarnet)
        {
            int ultimosDosDigitos = nroCarnet % 100; 
            double bono = ultimosDosDigitos * 0.07;
            return bono;
        }

        static string ObtenerClasificacion(double promFinal)
        {
            if (promFinal >= 90)
            {
                return "Excelente";
            }
            else if (promFinal >= 70)
            {
                return "Bueno";
            }
            else if (promFinal >= 51)
            {
                return "Regular";
            }
            else
            {
                return "Observado";
            }
        }

        // Método actualizado para mostrar TODO lo que pide la guía técnica de forma clara
        static void MostrarResultados(string nom, string ape, int carnet, string carr, int par, string[] mat, int[] not, double promOrig, double bono, double promFinal, string clasif, string estado, int cantAprob)
        {
            Console.WriteLine(" RESUMEN DE RESULTADOS DE EVALUACION");
            Console.WriteLine($"Estudiante : {nom} {ape}");
            Console.WriteLine($"Carnet     : {carnet}");
            Console.WriteLine($"Carrera    : {carr} (Paralelo {par})");
            Console.WriteLine("DETALLE DE ASIGNATURAS:");

            for (int i = 0; i < mat.Length; i++)
            {
                Console.WriteLine($"- {mat[i]}: {not[i]} pts");
            }

            Console.WriteLine($"Promedio Original    : {promOrig:F2} pts");
            Console.WriteLine($"Bono Calculado (7%)  : {bono:F2} pts");
            Console.WriteLine($"Promedio Final       : {promFinal:F2} pts");
            Console.WriteLine($"Clasificación        : {clasif}");
            Console.WriteLine($"Materias aprobadas   : {cantAprob} de {mat.Length}");
            Console.WriteLine($"ESTADO ACADÉMICO     : {estado}");
        }
    }
}