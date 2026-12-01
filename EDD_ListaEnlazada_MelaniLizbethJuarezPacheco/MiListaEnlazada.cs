using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace EDD_ListaEnlazada_MelaniLizbethJuarezPacheco
{
    public class MiListaEnlazada
    {
        //atributos
        private Nodo? _inicio; //primero
        private Nodo? _fin; //ultimo
        private int _cantidad; //cantidad
        //constructor
        public MiListaEnlazada()
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;
        }
        //propiedades
        public bool EstaVacia
        {
            get{ return _inicio==null; }
        }
        public int Cantidad
        {
            get{ return _cantidad; }
        }
        //metodos
        private Nodo ObtenerNodo(int posicion)
        {
            Nodo actual = _inicio!;
            for (int i = 0; i < posicion; i++)
            {
                actual = actual.Siguiente!;
            }
            return actual;
        }
        //1. agregar
        public void Agregar(int valor)
        {
            Nodo nuevo = new Nodo(valor);
            if (_fin == null)
            {
                _inicio = nuevo;
                _fin = nuevo;
            }
            else
            {
                _fin.Siguiente = nuevo;
                _fin = nuevo;
            }
            _cantidad++;
        }
        //2. insertar
        public bool Insertar(int posicion, int valor)
        {
            if (posicion < 0 || posicion > _cantidad)
                return false;
            if (posicion == _cantidad) //poner al final
            {
                Agregar(valor);
                return true;
            }
            Nodo nuevo= new Nodo(valor);
            if (posicion == 0) //poner al inicio
            {
                nuevo.Siguiente = _inicio;
                _inicio = nuevo;
            }
            else //poner en medio
            { 
                Nodo anterior = ObtenerNodo(posicion -1);
                nuevo.Siguiente=anterior.Siguiente;
                anterior.Siguiente = nuevo;
            }
            _cantidad++;
            return true;
        }
        //3.Eliminar
        public bool Eliminar(int posicion)
        {
            if (posicion < 0 || posicion >= _cantidad)
                return false;

            if (posicion == 0)
            {
                _inicio = _inicio!.Siguiente;
                if (_inicio == null)
                    _fin = null;
            }
            else
            { 
                Nodo anterior =ObtenerNodo(posicion  -1);
                Nodo eliminado = anterior.Siguiente;
                anterior.Siguiente = eliminado.Siguiente;
                if (eliminado == _fin)
                    _fin = anterior;
            }
            _cantidad--;
            return true;
        }
        //4.cambiar
        public bool Cambiar(int posicion, int valor)
        {
            if(posicion<0||posicion>=_cantidad) 
            return false;
            ObtenerNodo(posicion).Dato = valor;
            return true;
        }

        //5.llenar
        public void Llenar(int cantidad, int minimo, int maximo, int semilla)
        {
            Vaciar();
            Random random = new Random(semilla);
            for (int i = 0; i < cantidad; i++)
            {
                Agregar(random.Next(minimo, maximo + 1));
            }
        }
        public void Vaciar()
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;
        }
        //6. ToString
        public override string ToString()
        {
            return ToString(_cantidad);
        }
        public string ToString(int maximo)
        {
            if (EstaVacia)
                return "Lista Vacia";
            StringBuilder texto = new StringBuilder();
            Nodo? actual = _inicio;
            int mostrados = 0;

            while (actual != null && mostrados < maximo)
            {
                texto.Append(actual.Dato);
                if(actual.Siguiente != null)
                texto.Append(" > ");
                actual = actual.Siguiente;
                mostrados++;
            }
            if (actual != null)
                texto.Append("...(" + (_cantidad - mostrados) + " mas)");
            return texto.ToString();
        }
        //7. Es par
        public bool EsPar(int numero)
        {
            return numero % 2 == 0;
        }
        //8. Es primo
        public bool EsPrimo(int numero)
        {
            if (numero<2)
                return false;
            int limite=(int)Math.Sqrt(numero);
            for (int i = 2; i<= limite; i++)
            {
                if(numero % i==0) 
                return false;
            }
            return true;
        }
        //9.obtener pares
        public MiListaEnlazada ObtenerPares()
        {
            MiListaEnlazada pares = new MiListaEnlazada();
            Nodo? actual = _inicio;
            while (actual != null)
            {   
                if(EsPar(actual.Dato))
                    pares.Agregar(actual.Dato);
                actual = actual.Siguiente;
            }
            return pares;
        }
        //10.obtener primos
        public MiListaEnlazada ObtenerPrimos()
        {
            MiListaEnlazada primos =new MiListaEnlazada();
            Nodo? actual=_inicio;
            while (actual != null)
            { 
                if (EsPrimo(actual.Dato))
                    primos.Agregar(actual.Dato);
                actual = actual.Siguiente;
            }
            return primos;
        }
        //11. busqueda secuencial
        public int BusquedaSecuencial(int valor)
        {
            Nodo? actual = _inicio;
            int posicion = 0;
            while (actual != null)
            {
                if (actual.Dato == valor)
                    return posicion;
                actual= actual.Siguiente;
                posicion++; 
            }
            return -1;
        }
        //12.busqueda secuencial mejorada
        public int BusquedaSecuecialMejorada(int valor, out int comparaciones)
        {
            comparaciones = 0;
            Nodo? actual = _inicio;
            int posicion = 0;
            while (actual != null)
            {
                comparaciones++;
                if (actual.Dato == valor)
                    return posicion;
                actual = actual.Siguiente;
                posicion++;
            }
            return -1;
        }
        //13.buscar todos
        public MiListaEnlazada BuscarTodos(int valor)
        {
            MiListaEnlazada posiciones=new MiListaEnlazada();
            Nodo? actual = _inicio;
            int posicion = 0;
            while(actual != null)
            {
                if (actual.Dato == valor)
                    posiciones.Agregar(posicion);
                actual = actual.Siguiente;
                posicion++;
            }
            return posiciones;
        }
        //14.ordenamiento burbuja
        public void OrdenamientoBurbuja()
        {
            if (_cantidad < 2) return;

            bool huboCambio;
            Nodo? limite = null; 
            do
            {
                huboCambio = false;
                Nodo actual = _inicio!;

                while (actual.Siguiente != limite)
                {
                    Nodo siguiente = actual.Siguiente!;
                    if (actual.Dato > siguiente.Dato)
                    {
                        int temporal = actual.Dato;
                        actual.Dato = siguiente.Dato;
                        siguiente.Dato = temporal;
                        huboCambio = true;
                    }
                    actual = siguiente;
                }
                limite = actual;
            } while (huboCambio);
        }
        //15.seleccion
        public void OrdenamientoSeleccion()
        {
            Nodo? i = _inicio;

            while (i != null && i.Siguiente != null)
            {
                Nodo minimo = i;
                Nodo? j = i.Siguiente;

                while (j != null)
                {
                    if (j.Dato < minimo.Dato)
                        minimo = j;
                    j = j.Siguiente;
                }

                if (minimo != i)
                {
                    int temporal = i.Dato;
                    i.Dato = minimo.Dato;
                    minimo.Dato = temporal;
                }
                i = i.Siguiente;
            }
        }
        //insercion
        public void OrdenamientoInsercion()
        {
            if (_cantidad < 2) return;

            Nodo? ordenada = null;
            Nodo? actual = _inicio;

            while (actual != null)
            {
                Nodo? siguiente = actual.Siguiente; 

                if (ordenada == null || actual.Dato <= ordenada.Dato)
                {
                    actual.Siguiente = ordenada;  
                    ordenada = actual;
                }
                else
                {
                    Nodo buscador = ordenada;
                    while (buscador.Siguiente != null && buscador.Siguiente.Dato < actual.Dato)
                    {
                        buscador = buscador.Siguiente;
                    }
                    actual.Siguiente = buscador.Siguiente;
                    buscador.Siguiente = actual;
                }

                actual = siguiente;
            }

            _inicio = ordenada;

            Nodo ultimo = _inicio!;
            while (ultimo.Siguiente != null)
                ultimo = ultimo.Siguiente;
            _fin = ultimo;
        }
    }
}
