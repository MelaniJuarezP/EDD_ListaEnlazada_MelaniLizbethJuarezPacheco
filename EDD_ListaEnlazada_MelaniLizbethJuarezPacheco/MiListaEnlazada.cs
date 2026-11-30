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
                texto.Append("...(" + (_cantidad - mostrados) + " más)");
            return texto.ToString();
        }
    }
}
