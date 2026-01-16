using System;

namespace ProyectoUnico
{
    // Nodo para números reales
    public class NodoReal
    {
        public double Dato;
        public NodoReal Siguiente;

        public NodoReal(double dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }
}
