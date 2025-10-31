using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrograma
{
    internal class Program
    {
        static void Main(string[] args)
        {
         //vamos a crear un programa donde podamos modificar un objeto llamado Persona

            Persona persona1 = new Persona();

            
           //vamos a cargar los datos de una persona
           Console.WriteLine("Ingrese el nombre de la persona:");
           persona1.SetNombre(Console.ReadLine());

            Console.WriteLine("Ingrese la edad de la persona:");
            persona1.SetEdad(int.Parse(Console.ReadLine()));

            Console.WriteLine("Ingrese el telefono de la persona:");
            persona1.SetTelefono(Console.ReadLine());

            //mostramos los datos de la persona
            Console.WriteLine("Los datos de la persona son:");
            Console.WriteLine("Nombre: " + persona1.GetNombre());
            Console.WriteLine("Edad: " + persona1.GetEdad());
            Console.WriteLine("Telefono: " + persona1.GetTelefono());



        }

    }
}
