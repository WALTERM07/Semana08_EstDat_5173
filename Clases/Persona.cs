namespace Clases
{
    public class Persona
    {
        public string nombre;
        public string apellidos;
        public int edad;
        public bool prioridad;

        public override string ToString()
        {
            return $"Nombres: {nombre} \n" +
                   $"Apellidos: {apellidos} \n" +
                   $"Edad: {edad} \n" +
                   $"Prioridad {prioridad}";
        }
    }
}