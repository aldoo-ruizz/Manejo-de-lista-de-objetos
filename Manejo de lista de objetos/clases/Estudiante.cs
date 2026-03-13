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
    internal class Estudiante
    {
        public string Nombre;
        public int Edad;
        public string Carrera;
        public double Promedio;

        public Estudiante(string nombre, int edad, string carrera, double promedio)
        {
            Nombre = nombre;
            Edad = edad;
            Carrera = carrera;
            Promedio = promedio;
        }

        public void MostrarInfo()
        {
            Console.WriteLine("Nombre: " + Nombre +
                              " | Edad: " + Edad +
                              " | Carrera: " + Carrera +
                              " | Promedio: " + Promedio);
        }

        public bool EsMayorDeEdad()
        {
            if (Edad >= 18)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}

