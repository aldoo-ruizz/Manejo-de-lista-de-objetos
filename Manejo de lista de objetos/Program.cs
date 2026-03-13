using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Manejo_de_lista_de_objetos.clases
{
    /// <summary>
    /// ARD 12032026 
    /// se creo una clase Estudiante con atributos Nombre, Edad, Carrera y Promedio.
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Estudiante> estudiantes = new List<Estudiante>();

            try
            {
                estudiantes.Add(new Estudiante("Ana Lopez", 20, "Ing. Sistemas", 9.2));
                estudiantes.Add(new Estudiante("Carlos Ruiz", 17, "Diseno", 8.1));
                estudiantes.Add(new Estudiante("Maria Torres", 19, "Ing. Sistemas", 9.5));
                estudiantes.Add(new Estudiante("Luis Garcia", 16, "Administracion", 7.8));
                estudiantes.Add(new Estudiante("Sofia Martinez", 21, "Diseno", 8.9));
            }
            catch
            {
                Console.WriteLine("Error al agregar estudiantes.");
            }

            Console.WriteLine("=== LISTA DE ESTUDIANTES ===");

            try
            {
                foreach (Estudiante e in estudiantes)
                {
                    e.MostrarInfo();
                }
            }
            catch
            {
                Console.WriteLine("Error al mostrar estudiantes.");
            }

            Console.WriteLine("\n=== ESTUDIANTES MAYORES DE EDAD ===");

            try
            {
                foreach (Estudiante e in estudiantes)
                {
                    if (e.EsMayorDeEdad())
                    {
                        e.MostrarInfo();
                    }
                }
            }
            catch
            {
                Console.WriteLine("Error al verificar edades.");
            }

            try
            {
                int total = estudiantes.Count;
                int sumaEdades = 0;
                double sumaPromedios = 0;

                foreach (Estudiante e in estudiantes)
                {
                    sumaEdades += e.Edad;
                    sumaPromedios += e.Promedio;
                }

                double promedioEdades = sumaEdades / total;
                double promedioGeneral = sumaPromedios / total;

                Console.WriteLine("\n=== ESTADISTICAS ===");
                Console.WriteLine("Total de estudiantes: " + total);
                Console.WriteLine("Promedio de edades: " + promedioEdades);
                Console.WriteLine("Promedio general de calificaciones: " + promedioGeneral);
            }
            catch
            {
                Console.WriteLine("Error al calcular estadisticas.");
            }

            Console.WriteLine("\n=== BUSCAR ESTUDIANTE ===");

            try
            {
                string buscar = "Ana Lopez";
                bool encontrado = false;

                foreach (Estudiante e in estudiantes)
                {
                    if (e.Nombre == buscar)
                    {
                        Console.WriteLine("Estudiante encontrado:");
                        e.MostrarInfo();
                        encontrado = true;
                    }
                }

                if (!encontrado)
                {
                    Console.WriteLine("Estudiante no encontrado.");
                }
            }
            catch
            {
                Console.WriteLine("Error en la busqueda.");
            }

        }
    }
    }
