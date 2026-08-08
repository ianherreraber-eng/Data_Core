using DataCore.Models;

namespace DataCore.DataStructures
{
    public class NodoRegistro
    {
        // El dato que este nodo almacena[cite: 3]
        public RegistroDatos Dato { get; set; }
        
        // Referencia al siguiente nodo, null si es el último eslabón[cite: 3]
        public NodoRegistro? Siguiente { get; set; }

        public NodoRegistro(RegistroDatos dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }
}