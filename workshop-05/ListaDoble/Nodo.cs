namespace ListaDoble;

public class Nodo<T>
{
    public Nodo(T dato)
    {
        Dato = dato;
        Siguiente = null;
        Anterior = null;
    }

    public T? Dato { get; set; }
    public Nodo<T>? Siguiente { get; set; }
    public Nodo<T>? Anterior { get; set; }
}
