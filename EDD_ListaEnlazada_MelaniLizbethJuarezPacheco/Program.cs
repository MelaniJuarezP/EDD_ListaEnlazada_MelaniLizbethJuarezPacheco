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
                Console.Write("\nIngrese una opción: ");
                opcion = Console.ReadLine();
                Console.WriteLine();

                switch (opcion)
                {
                    case "1":
                        {
                            int valor = LeerEntero("Valor a agregar: ");
                            lista.Agregar(valor);
                            Console.WriteLine("Agregado.");
                            break;
                        }
                    case "2":
                        {
                            int posicion = LeerEntero($"Posición (0 a {lista.Cantidad}): ");
                            int valor = LeerEntero("Valor: ");
                            if (lista.Insertar(posicion, valor))
                                Console.WriteLine("Insertado.");
                            else
                                Console.WriteLine("Posición inválida.");
                            break;
                        }
                    case "3":
                        {
                            if (lista.EstaVacia)
                            {
                                Console.WriteLine("La lista está vacía.");
                                break;
                            }
                            bool eliminado;

                            eliminado = lista.Eliminar(LeerEntero($"Posición (0 a {lista.Cantidad - 1}): "));

                            if (eliminado)
                                Console.WriteLine("Eliminado.");
                            else
                                Console.WriteLine("No se encontró o la posición es inválida.");
                            break;
                        }
                    case "4":
                        {
                            int posicion = LeerEntero($"Posición (0 a {lista.Cantidad - 1}): ");
                            int valor = LeerEntero("Nuevo valor: ");
                            if (lista.Cambiar(posicion, valor))
                                Console.WriteLine("Cambiado.");
                            else
                                Console.WriteLine("Posición inválida.");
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
                            int cantidad = LeerEntero("¿Cuántos números? ");
                            int minimo = LeerEntero("Valor mínimo: ");
                            int maximo = LeerEntero("Valor máximo: ");
                            while (maximo < minimo)
                                maximo = LeerEntero("El máximo debe ser mayor o igual al mínimo: ");

                            lista.Llenar(cantidad, minimo, maximo, SEMILLA);
                            Console.WriteLine($"Lista llenada con {lista.Cantidad} números.");
                            break;
                        }
                    case "7": Console.WriteLine("Obtener Pares"); break;
                    case "8": Console.WriteLine("Obtener Primos"); break;
                    case "9": Console.WriteLine("Busqueda Secuencial"); break;
                    case "10": Console.WriteLine("Busqueda Mejorada"); break;
                    case "11": Console.WriteLine("Buscar Todos"); break;
                    case "12": Console.WriteLine("Ordenamiento Burbuja"); break;
                    case "13": Console.WriteLine("Ordenamiento Seleccion"); break;
                    case "14": Console.WriteLine("Ordenamiento Insercion"); break;
                    case "15": Console.WriteLine("Saliendo..."); break;
                    default: Console.WriteLine("Opción inválida."); break;
                }

                if (opcion != "15")
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            } while (opcion != "15");
        }

        static int LeerEntero(string mensaje)
        {
            int numero;
            Console.Write(mensaje);
            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Valor inválido. " + mensaje);
            }
            return numero;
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
