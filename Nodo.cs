using System;

namespace ProyectoUnico
{
    // Nodo para enteros
    public class Nodo
    {
        public int Dato;
        public Nodo Siguiente;

        public Nodo(int dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }
}
