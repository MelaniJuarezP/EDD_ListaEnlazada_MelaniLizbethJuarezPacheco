using EDD_ListaEnlazada_MelaniLizbethJuarezPacheco;
using System;
using System.Text;

namespace EDD_ListaEnlazada_MelaniLizbethJuarezPacheco
{
    internal class Program
    {
        const int SEMILLA = 12345;

        private static void Main(string[] args)
        {
            MiListaEnlazada lista = new MiListaEnlazada();
            string? opcion;

            do
            {
                MostrarMenu();
                Console.Write("\nIngrese una opcion: ");
                opcion = Console.ReadLine();
                Console.WriteLine();

                switch (opcion)
                {
                    case "1":
                        {
                            int valor = LeerEntero("Valor a agregar: ");
                            lista.Agregar(valor);
                            Console.WriteLine("Agregado");
                            break;
                        }
                    case "2":
                        {
                            int posicion = LeerEntero($"Posicion (0 a {lista.Cantidad}): ");
                            int valor = LeerEntero("Valor: ");
                            if (lista.Insertar(posicion, valor))
                                Console.WriteLine("Insertado");
                            else
                                Console.WriteLine("Posicion invalida");
                            break;
                        }
                    case "3":
                        {
                            if (lista.EstaVacia)
                            {
                                Console.WriteLine("La lista esta vacia");
                                break;
                            }
                            bool eliminado;

                            eliminado = lista.Eliminar(LeerEntero($"Posicion (0 a {lista.Cantidad - 1}): "));

                            if (eliminado)
                                Console.WriteLine("Eliminado");
                            else
                                Console.WriteLine("No se encontro o la posicion es invalida");
                            break;
                        }
                    case "4":
                        {
                            int posicion = LeerEntero($"Posicion (0 a {lista.Cantidad - 1}): ");
                            int valor = LeerEntero("Nuevo valor: ");
                            if (lista.Cambiar(posicion, valor))
                                Console.WriteLine("Cambiado");
                            else
                                Console.WriteLine("Posición invalida");
                            break;
                        }
                    case "5":
                        {
                            Console.WriteLine($"Cantidad de elementos: {lista.Cantidad}");
                            if (lista.Cantidad <= 100)
                                Console.WriteLine(lista.ToString());
                            else
                                Console.WriteLine(lista.ToString(100));
                            break;
                        }
                    case "6":
                        {
                            int cantidad = LeerEntero("Ingrese la cantidad de numeros: ");
                            int minimo = LeerEntero("Valor minimo: ");
                            int maximo = LeerEntero("Valor maximo: ");
                            while (maximo < minimo)
                                maximo = LeerEntero("El maximo debe ser mayor o igual al minimo: ");

                            lista.Llenar(cantidad, minimo, maximo, SEMILLA);
                            Console.WriteLine($"Lista llenada con {lista.Cantidad} numeros");
                            break;
                        }
                    case "7":
                        {
                            var tiempo1=DateTime.Now;
                            MiListaEnlazada pares = new MiListaEnlazada();
                            pares=lista.ObtenerPares();

                            Console.WriteLine(pares.ToString());
                            Console.WriteLine($"Pares encontrados: {pares.Cantidad}");
                            var tiempo2=DateTime.Now;
                            MostrarTiempo(tiempo1, tiempo2);
                            break;
                        }
                        
                    case "8":
                        {
                            var tiempo1 = DateTime.Now;
                            MiListaEnlazada primos = new MiListaEnlazada();
                            primos=lista.ObtenerPrimos();

                            Console.WriteLine(primos.ToString());
                            Console.WriteLine($"Primos encontrados: {primos.Cantidad}");
                            var tiempo2 = DateTime.Now;
                            MostrarTiempo(tiempo1, tiempo2);
                            break;
                        } 
                    case "9": 
                        {
                            int valor = LeerEntero("Valor a buscar: ");
                            var tiempo1 = DateTime.Now;
                            int posicion= lista.BusquedaSecuencial(valor);
                            var tiempo2 = DateTime.Now;

                            if (posicion != -1)
                                Console.WriteLine($"Encontrado en la posicion {posicion}");
                            else
                                Console.WriteLine("No encontrado");
                            MostrarTiempo(tiempo1, tiempo2);
                            break; 
                        }
                    case "10":
                        {
                            int valor = LeerEntero("Valor a buscar: ");
                            int comparaciones;
                            var tiempo1 = DateTime.Now;
                            int posicion = lista.BusquedaSecuecialMejorada(valor, out comparaciones);
                            var tiempo2 = DateTime.Now;

                            if (posicion != -1)
                                Console.WriteLine($"Encontrado en la posicion {posicion}");
                            else
                                Console.WriteLine("No encontrado");
                            Console.WriteLine($"Comparaciones realizadas: {comparaciones}");
                            MostrarTiempo(tiempo1, tiempo2);
                            break;
                        } 
                    case "11":
                        {
                            int valor = LeerEntero("Valor a buscar: ");
                            var tiempo1= DateTime.Now;
                            MiListaEnlazada posiciones = lista.BuscarTodos(valor);
                            var tiempo2= DateTime.Now;

                            if (posiciones.EstaVacia)
                                Console.WriteLine("No encontrado");
                            else
                            {
                                Console.WriteLine($"Apariciones: {posiciones.Cantidad}");
                                Console.WriteLine("Posiciones: " + posiciones.ToString());
                            }
                            MostrarTiempo(tiempo1,tiempo2);
                            break;
                        }
                    case "12":
                        {
                            if (lista.EstaVacia) { Console.WriteLine("La lista esta vacia."); break; }
                            Console.WriteLine("Antes:   \n" + lista.ToString());

                            var tiempo1 = DateTime.Now;
                            lista.OrdenamientoBurbuja();
                            var tiempo2 = DateTime.Now;

                            Console.WriteLine("\nDespues: \n" + lista.ToString());
                            MostrarTiempo(tiempo1, tiempo2);
                            break;
                        }
                    case "13":
                        {
                            if (lista.EstaVacia) { Console.WriteLine("La lista esta vacia."); break; }
                            Console.WriteLine("Antes:   \n" + lista.ToString());

                            var tiempo1 = DateTime.Now;
                            lista.OrdenamientoSeleccion();
                            var tiempo2 = DateTime.Now;

                            Console.WriteLine("\nDespues: \n" + lista.ToString());
                            MostrarTiempo(tiempo1, tiempo2);
                            break;
                        }
                    case "14":
                        {
                            if (lista.EstaVacia) { Console.WriteLine("La lista esta vacia."); break; }
                            Console.WriteLine("Antes:   \n" + lista.ToString());

                            var tiempo1 = DateTime.Now;
                            lista.OrdenamientoInsercion();
                            var tiempo2 = DateTime.Now;

                            Console.WriteLine("\nDespues: \n" + lista.ToString());
                            MostrarTiempo(tiempo1, tiempo2);
                            break;
                        }
                    case "15": Console.WriteLine("Saliendo..."); break;
                    default: Console.WriteLine("Opcion invalida."); break;
                }

                if (opcion != "15")
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                    opcion = null;
                }
            } while (opcion != "15");
        }

        static int LeerEntero(string mensaje)
        {
            int numero;
            Console.Write(mensaje);
            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Valor invalido. " + mensaje);
            }
            return numero;
        }

        static void MostrarTiempo(DateTime tiempo1, DateTime tiempo2)
        {
            //TimeSpan diferencia = tiempo2 - tiempo1;
            var diferencia = tiempo2 - tiempo1;
            
            Console.WriteLine("\n\nTiempo de ejecucion");
            Console.WriteLine($" Minutos: {diferencia.Minutes}");
            Console.WriteLine($" Segundos: {diferencia.Seconds}");
            Console.WriteLine($" Milisegundos: {diferencia.Milliseconds}");
            Console.WriteLine($" Nanosegundos: {diferencia.Nanoseconds}");
        }

        static void MostrarMenu()
        {
            Console.WriteLine("MI LISTA ENLAZADA");
            Console.WriteLine(" 1. Agregar");
            Console.WriteLine(" 2. Insertar");
            Console.WriteLine(" 3. Eliminar");
            Console.WriteLine(" 4. Cambiar");
            Console.WriteLine(" 5. Mostrar Lista");
            Console.WriteLine(" 6. Llenar Aleatoriamente");
            Console.WriteLine(" 7. Obtener Pares");
            Console.WriteLine(" 8. Obtener Primos");
            Console.WriteLine(" 9. Búsqueda Secuencial");
            Console.WriteLine("10. Búsqueda Mejorada");
            Console.WriteLine("11. Buscar Todos");
            Console.WriteLine("12. Ordenamiento Burbuja");
            Console.WriteLine("13. Ordenamiento Selección");
            Console.WriteLine("14. Ordenamiento Inserción");
            Console.WriteLine("15. Salir");
        }
    }
}
