using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class ColaPrioridad
    {
        public Nodo frente = null;
        public Nodo final = null;

        public void Encolar(Persona p)
        {
            //1. Crear el Nodo
            Nodo nuevo = new Nodo();
            nuevo.dato = p;

            if (frente==null)
            {
                frente = nuevo;
                final = nuevo;
            } else
            {
                if (p.prioridad)
                {
                    //codigo con prioridades
                    if (!frente.dato.prioridad)
                    {
                        //si no tenemos prioridad en el frente
                        nuevo.sig = frente;
                        frente = nuevo;
                    } else
                    {
                        //sabiendo que la cola si tiene elementos
                        //con prioridad
                        Nodo temp= frente;
                        while (temp.sig.dato.prioridad)
                        {
                            temp=temp.sig;
                        }
                        //temp con el ultimo elemento
                        //con prioridad
                        nuevo.sig = temp.sig;
                        temp.sig = nuevo;
                    }
                } else
                {
                    final.sig = nuevo;
                    final = nuevo;
                }
            }
        }
        public Persona Desencolar()
        {
            Persona p = null;

            if (frente!=null)
            {
                p = frente.dato;
                frente = frente.sig;
            }

            return p;
        }
        public void MostrarCola()
        {
            Console.WriteLine("=====FRENTE===== ");
            Nodo temp = frente;
            while (temp!=null)
            {
                Console.WriteLine(temp.dato);
                Console.WriteLine("--------------------------------------");
                temp = temp.sig;
            }
            Console.WriteLine("=====FINAL=====");
        }
    }
}
