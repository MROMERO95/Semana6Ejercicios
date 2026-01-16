using System;

namespace ProyectoUnico
{
    class Program
    {
        static void Main(string[] args)
        {
            // =========================
            // EJERCICIO 1: Listas de primos y Armstrong
            // =========================

            // Inicializar listas y contadores
            Nodo listaPrimos = null;
            Nodo listaArmstrong = null;
            int contadorPrimos = 0;
            int contadorArmstrong = 0;

            Console.WriteLine("=== EJERCICIO 1: Listas de primos y Armstrong ===");
            Console.WriteLine("Ingrese números enteros (0 para terminar):");

            int numero;
            while (true)
            {
                // Se lee el número del usuario
                Console.Write("Número: ");
                if (!int.TryParse(Console.ReadLine(), out numero)) continue; // Valida la entrada
                if (numero == 0) break; // Terminar entrada

                // Verificar si es primo y agrega al final de la lista de primos
                if (EsPrimo(numero))
                {
                    listaPrimos = AgregarFinal(listaPrimos, numero);
                    contadorPrimos++;
                }

                // Verificar si es número Armstrong y agregar al inicio de la lista
                if (EsArmstrong(numero))
                {
                    listaArmstrong = AgregarInicio(listaArmstrong, numero);
                    contadorArmstrong++;
                }
            }

            // Se muestran los resultados y comparaciones
            Console.WriteLine($"\nCantidad de primos: {contadorPrimos}");
            Console.WriteLine($"Cantidad de Armstrong: {contadorArmstrong}");

            if (contadorPrimos > contadorArmstrong)
                Console.WriteLine("La lista de primos tiene más elementos.");
            else if (contadorArmstrong > contadorPrimos)
                Console.WriteLine("La lista de Armstrong tiene más elementos.");
            else
                Console.WriteLine("Ambas listas tienen la misma cantidad de elementos.");

            // Se muestran las listas
            Console.WriteLine("\nLista de primos:");
            MostrarLista(listaPrimos);

            Console.WriteLine("\nLista de Armstrong:");
            MostrarLista(listaArmstrong);

            // -------------------------
            // Funciones del Ejercicio 1
            // -------------------------

            // Función que verifica si un número es primo
            bool EsPrimo(int n)
            {
                if (n <= 1) return false;
                for (int i = 2; i <= Math.Sqrt(n); i++)
                    if (n % i == 0) return false;
                return true;
            }

            // Función que verifica si un número es Armstrong
            bool EsArmstrong(int n)
            {
                int original = n;
                int suma = 0;
                int digitos = n.ToString().Length;

                while (n > 0)
                {
                    int d = n % 10;
                    suma += (int)Math.Pow(d, digitos);
                    n /= 10;
                }
                return suma == original;
            }

            // Función que agrega un nodo al final de la lista
            Nodo AgregarFinal(Nodo lista, int dato)
            {
                Nodo nuevo = new Nodo(dato);
                if (lista == null) return nuevo;

                Nodo actual = lista;
                while (actual.Siguiente != null)
                    actual = actual.Siguiente;

                actual.Siguiente = nuevo;
                return lista;
            }

            // Función para agregar un nodo al inicio de la lista
            Nodo AgregarInicio(Nodo lista, int dato)
            {
                Nodo nuevo = new Nodo(dato);
                nuevo.Siguiente = lista;
                return nuevo;
            }

            // Función que muestra todos los elementos de la lista
            void MostrarLista(Nodo lista)
            {
                Nodo actual = lista;
                while (actual != null)
                {
                    Console.Write(actual.Dato + " ");
                    actual = actual.Siguiente;
                }
                Console.WriteLine();
            }


            // =========================
            // EJERCICIO 2: Lista de números reales y promedio
            // =========================

            // Inicializar listas y variables para cálculos
            NodoReal listaPrincipal = null;
            NodoReal listaMenoresIgual = null;
            NodoReal listaMayores = null;

            Console.WriteLine("\n=== EJERCICIO 2: Lista de números reales y promedio ===");
            Console.WriteLine("Ingrese números reales (0 para terminar):");

            double numeroReal;
            int cantidad = 0;
            double suma = 0;

            while (true)
            {
                // Leer número real del usuario
                Console.Write("Número: ");
                if (!double.TryParse(Console.ReadLine(), out numeroReal)) continue; // Validar entrada
                if (numeroReal == 0) break; // Terminar entrada

                // Agregar número a la lista principal y actualizar suma y cantidad
                listaPrincipal = AgregarFinalReal(listaPrincipal, numeroReal);
                cantidad++;
                suma += numeroReal;
            }

            if (cantidad == 0)
            {
                Console.WriteLine("No se ingresaron datos.");
            }
            else
            {
                // Calcular promedio
                double promedio = suma / cantidad;

                // Distribuir los números según el promedio
                NodoReal actual = listaPrincipal;
                while (actual != null)
                {
                    if (actual.Dato <= promedio)
                        listaMenoresIgual = AgregarFinalReal(listaMenoresIgual, actual.Dato);
                    else
                        listaMayores = AgregarFinalReal(listaMayores, actual.Dato);

                    actual = actual.Siguiente;
                }

                // Mostrar resultados
                Console.WriteLine("\nLista principal:");
                MostrarListaReal(listaPrincipal);

                Console.WriteLine($"\nPromedio: {promedio:F2}");

                Console.WriteLine("\nDatos <= promedio:");
                MostrarListaReal(listaMenoresIgual);

                Console.WriteLine("\nDatos > promedio:");
                MostrarListaReal(listaMayores);
            }

            // -------------------------
            // Funciones del Ejercicio 2
            // -------------------------

            // Función para agregar un nodo al final de la lista de números reales
            NodoReal AgregarFinalReal(NodoReal lista, double dato)
            {
                NodoReal nuevo = new NodoReal(dato);
                if (lista == null) return nuevo;

                NodoReal actual = lista;
                while (actual.Siguiente != null)
                    actual = actual.Siguiente;

                actual.Siguiente = nuevo;
                return lista;
            }

            // Función para mostrar los elementos de la lista de números reales
            void MostrarListaReal(NodoReal lista)
            {
                NodoReal actual = lista;
                while (actual != null)
                {
                    Console.Write(actual.Dato + " ");
                    actual = actual.Siguiente;
                }
                Console.WriteLine();
            }

            Console.WriteLine("\n=== FIN DEL PROGRAMA ===");
            Console.ReadKey();
        }
    }
}
