using System;

namespace ClinicaUeaAgenda
{
    // Clase base abstracta que define el comportamiento y atributos comunes
    public abstract class Persona
    {
        public string Nombre { get; protected set; }
        public string Cedula { get; protected set; }

        protected Persona(string nombre, string cedula)
        {
            Nombre = nombre;
            Cedula = cedula;
        }
    }

    // Clase especializada que hereda de Persona para modelar al Paciente
    public class Paciente : Persona
    {
        public Paciente(string nombre, string cedula) : base(nombre, cedula)
        {
        }

        public override string ToString()
        {
            return $"Nombre: {Nombre,-20} | Cédula: {Cedula,-10}";
        }
    }

    // Estructura inmutable alojada en la Stack para optimización masiva de memoria
    public readonly record struct Turno(DateTime Fecha, string Especialidad, Paciente Paciente);

    // Clase de control encargada de encapsular las estructuras bidimensionales
    public class GestorAgenda
    {
        private readonly Turno[][] agendaSemanal;
        private const int DIAS_BLOQUES = 33;
        private const int CUPOS_DIARIOS = 5;

        public GestorAgenda()
        {
            // Inicialización de la matriz escalonada (Jagged Array)
            agendaSemanal = new Turno[DIAS_BLOQUES][];
            for (int i = 0; i < agendaSemanal.Length; i++)
            {
                agendaSemanal[i] = new Turno[CUPOS_DIARIOS];
            }
        }

        // Operación: Agregar Registro
        public bool InsertarTurno(string nombre, string cedula, string especialidad)
        {
            Paciente nuevoPaciente = new Paciente(nombre, cedula);
            Turno nuevoTurno = new Turno(DateTime.Now, especialidad, nuevoPaciente);

            for (int i = 0; i < agendaSemanal.Length; i++)
            {
                for (int j = 0; j < agendaSemanal[i].Length; j++)
                {
                    if (agendaSemanal[i][j].Paciente == null)
                    {
                        agendaSemanal[i][j] = nuevoTurno;
                        return true;
                    }
                }
            }
            return false;
        }

        // Operación: Listar Todos (Reportería con formato fijo y ordenado)
        public void MostrarAgendaEstructurada()
        {
            Console.WriteLine("\n==========================================================================================");
            Console.WriteLine("                                AGENDA CLÍNICA GENERAL UEA");
            Console.WriteLine("==========================================================================================");
            Console.WriteLine("{0,-12} | {1,-15} | {2,-20} | {3,-10}", "Bloque [F,C]", "Especialidad", "Paciente", "Cédula");
            Console.WriteLine("------------------------------------------------------------------------------------------");

            bool contieneRegistros = false;

            for (int i = 0; i < agendaSemanal.Length; i++)
            {
                if (agendaSemanal[i] == null) continue;

                for (int j = 0; j < agendaSemanal[i].Length; j++)
                {
                    if (agendaSemanal[i][j].Paciente != null)
                    {
                        Turno t = agendaSemanal[i][j];
                        Console.WriteLine("Fila {0,2}, Col {1,1} | {2,-15} | {3,-20} | {4,-10}", 
                            i, j, 
                            t.Especialidad, 
                            t.Paciente.Nombre, 
                            t.Paciente.Cedula);
                        contieneRegistros = true;
                    }
                }
            }

            if (!contieneRegistros)
            {
                Console.WriteLine(" [AVISO] La estructura de datos bidimensional no contiene turnos asignados.");
            }
            Console.WriteLine("==========================================================================================");
        }

        // Operación: Buscar / Filtrar
        public void BuscarPorCedula(string cedula)
        {
            Console.WriteLine($"\nBuscando en la estructura registros con identificación: {cedula}");
            Console.WriteLine("------------------------------------------------------------------------------------------");
            bool hallado = false;

            for (int i = 0; i < agendaSemanal.Length; i++)
            {
                for (int j = 0; j < agendaSemanal[i].Length; j++)
                {
                    if (agendaSemanal[i][j].Paciente != null && agendaSemanal[i][j].Paciente.Cedula == cedula)
                    {
                        Turno t = agendaSemanal[i][j];
                        Console.WriteLine("[COINCIDENCIA ENCONTRADA]");
                        Console.WriteLine($"Ubicación RAM : Matriz Jagged - Fila: {i}, Columna: {j}");
                        Console.WriteLine($"Paciente      : {t.Paciente.Nombre}");
                        Console.WriteLine($"Especialidad  : {t.Especialidad}");
                        Console.WriteLine($"Fecha Registro: {t.Fecha}");
                        Console.WriteLine("------------------------------------------------------------------------------------------");
                        hallado = true;
                    }
                }
            }

            if (!hallado)
            {
                Console.WriteLine("Resultado: No existen turnos vigentes con el parámetro proporcionado.");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            GestorAgenda gestor = new GestorAgenda();
            bool salir = false;

            // Precarga de datos técnicos requeridos para pruebas de flujo inmediato
            gestor.InsertarTurno("Carlos Andrade", "1726354812", "Cardiologia");
            gestor.InsertarTurno("Maria Palacios", "1104567823", "Pediatria");

            while (!salir)
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine("     SISTEMA DE AGENDA CLÍNICA UEA");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Registrar Turno de Paciente (Agregar)");
                Console.WriteLine("2. Visualizar Agenda Completa (Listar)");
                Console.WriteLine("3. Consultar Turno por Cédula (Buscar)");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Clear();
                        Console.WriteLine("--- REGISTRAR NUEVO TURNO ---");
                        Console.Write("Nombre del Paciente: ");
                        string nombre = Console.ReadLine();
                        Console.Write("Cédula del Paciente: ");
                        string cedula = Console.ReadLine();
                        Console.Write("Especialidad Médica: ");
                        string especialidad = Console.ReadLine();

                        if (gestor.InsertarTurno(nombre, cedula, especialidad))
                        {
                            Console.WriteLine("\nResultado: Turno alojado exitosamente en la estructura.");
                        }
                        else
                        {
                            Console.WriteLine("\nError: Capacidad estática de almacenamiento agotada.");
                        }

                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                        Console.Clear();
                        break;

                    case "2":
                        Console.Clear();
                        gestor.MostrarAgendaEstructurada();
                        Console.WriteLine("\nPresione cualquier tecla para retornar al menú...");
                        Console.ReadKey();
                        Console.Clear();
                        break;

                    case "3":
                        Console.Clear();
                        Console.WriteLine("--- CONSULTAR TURNO POR CÉDULA ---");
                        Console.Write("Ingrese el número de cédula: ");
                        string buscarCedula = Console.ReadLine();
                        
                        gestor.BuscarPorCedula(buscarCedula);

                        Console.WriteLine("\nPresione cualquier tecla para retornar al menú...");
                        Console.ReadKey();
                        Console.Clear();
                        break;

                    case "4":
                        salir = true;
                        Console.WriteLine("\nEjecución de la práctica finalizada de manera correcta.");
                        break;

                    default:
                        Console.WriteLine("\nOpción inválida. Seleccione una opción del menú.");
                        System.Threading.Thread.Sleep(1200);
                        Console.Clear();
                        break;
                }
            }
        }
    }
}
