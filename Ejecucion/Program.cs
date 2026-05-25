using Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Persona p1 = new Persona();
            p1.nombre = "Juan";
            p1.apellidos = "Perez";
            p1.edad = 19;
            p1.prioridad = false;

            Persona p2 = new Persona();
            p2.nombre = "María";
            p2.apellidos = "Gómez";
            p2.edad = 25;
            p2.prioridad = false;

            Persona p3 = new Persona();
            p3.nombre = "Carlos";
            p3.apellidos = "Ramírez";
            p3.edad = 32;
            p3.prioridad = true;

            Persona p4 = new Persona();
            p4.nombre = "Lucía";
            p4.apellidos = "Fernández";
            p4.edad = 41;
            p4.prioridad = true;

            Persona p5 = new Persona();
            p5.nombre = "Pedro";
            p5.apellidos = "Castillo";
            p5.edad = 28;
            p5.prioridad = false;

            Persona p6 = new Persona();
            p6.nombre = "Ana";
            p6.apellidos = "Torres";
            p6.edad = 22;
            p6.prioridad = false;

            Persona p7 = new Persona();
            p7.nombre = "Luis";
            p7.apellidos = "Mendoza";
            p7.edad = 35;
            p7.prioridad = true;

            Persona p8 = new Persona();
            p8.nombre = "Sofía";
            p8.apellidos = "Vargas";
            p8.edad = 18;
            p8.prioridad = false;

            ColaPrioridad cp= new ColaPrioridad();

            Console.WriteLine("Elemento por encolar..");
            cp.Encolar(p1);
            cp.MostrarCola();
            Console.ReadKey();

            Console.WriteLine("Elemento por encolar..");
            cp.Encolar(p2);
            cp.MostrarCola();
            Console.ReadKey();

            Console.WriteLine("Elemento por encolar..");
            cp.Encolar(p3);
            cp.MostrarCola();
            Console.ReadKey();

            Console.WriteLine("Elemento por encolar..");
            cp.Encolar(p4);
            cp.MostrarCola();
            Console.ReadKey();


            Console.WriteLine("Elemento por encolar..");
            cp.Encolar(p5);
            cp.MostrarCola();
            Console.ReadKey();

            Console.WriteLine("Elemento por encolar..");
            cp.Encolar(p6);
            cp.MostrarCola();
            Console.ReadKey();

            Console.WriteLine("Elemento por encolar..");
            cp.Encolar(p7);
            cp.MostrarCola();
            Console.ReadKey();

            Console.WriteLine("Elemento por encolar..");
            cp.Encolar(p8);
            cp.MostrarCola();
            Console.ReadKey();

        }
    }
}
