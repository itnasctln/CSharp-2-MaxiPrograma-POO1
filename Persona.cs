using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrograma
{
    internal class Persona
    {
        //los atributos de la clase persona seran edad, nombre y telefono
        //a cada atibuto le crearemos su propiedad get y set
        public int Edad;



        public string Nombre;
        public string Telefono;

        public int GetEdad()
        {
            return Edad;
        }

        public void SetEdad(int edad)
        {
            Edad = edad;
        }

        public string GetNombre()
        {
            return Nombre;
        }

        public void SetNombre(string nombre)
        {
            Nombre = nombre;
        }

        public string GetTelefono()
        {
            return Telefono;
        }

        public void SetTelefono(string telefono)
        {
            Telefono = telefono;
        }




    }
}
