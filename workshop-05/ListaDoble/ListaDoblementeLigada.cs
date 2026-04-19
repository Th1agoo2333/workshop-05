namespace ListaDoble;

public class ListaDoblementeLigada<T> where T : IComparable<T>
{
    private Nodo<T>? _cabeza;
    private Nodo<T>? _cola;

    public ListaDoblementeLigada()
    {
        _cabeza = null;
        _cola = null;
    }

    // 1. Adicionar en orden ascendente
    public void Adicionar(T dato)
    {
        var nuevoNodo = new Nodo<T>(dato);

        // Lista vacía
        if (_cabeza == null)
        {
            _cabeza = nuevoNodo;
            _cola = nuevoNodo;
            return;
        }

        // El nuevo elemento es menor o igual que la cabeza
        if (dato.CompareTo(_cabeza.Dato!) <= 0)
        {
            nuevoNodo.Siguiente = _cabeza;
            _cabeza.Anterior = nuevoNodo;
            _cabeza = nuevoNodo;
            return;
        }

        // Buscar la posición correcta
        var actual = _cabeza;
        while (actual.Siguiente != null && actual.Siguiente.Dato!.CompareTo(dato) <= 0)
        {
            actual = actual.Siguiente;
        }

        nuevoNodo.Siguiente = actual.Siguiente;
        nuevoNodo.Anterior = actual;

        if (actual.Siguiente != null)
            actual.Siguiente.Anterior = nuevoNodo;
        else
            _cola = nuevoNodo;

        actual.Siguiente = nuevoNodo;
    }

    // 2. Mostrar hacia adelante (cabeza -> cola)
    public void MostrarHaciaAdelante()
    {
        if (_cabeza == null)
        {
            Console.WriteLine("La lista está vacía.");
            return;
        }

        var actual = _cabeza;
        while (actual != null)
        {
            Console.Write($"{actual.Dato}");
            if (actual.Siguiente != null) Console.Write(" -> ");
            actual = actual.Siguiente;
        }
        Console.WriteLine();
    }

    // 3. Mostrar hacia atrás (cola -> cabeza)
    public void MostrarHaciaAtras()
    {
        if (_cola == null)
        {
            Console.WriteLine("La lista está vacía.");
            return;
        }

        var actual = _cola;
        while (actual != null)
        {
            Console.Write($"{actual.Dato}");
            if (actual.Anterior != null) Console.Write(" -> ");
            actual = actual.Anterior;
        }
        Console.WriteLine();
    }

    // 4. Ordenar descendentemente (invertir la lista)
    public void OrdenarDescendente()
    {
        if (_cabeza == null || _cabeza.Siguiente == null) return;

        // Intercambiar Siguiente y Anterior en cada nodo
        var actual = _cabeza;
        while (actual != null)
        {
            var temp = actual.Siguiente;
            actual.Siguiente = actual.Anterior;
            actual.Anterior = temp;
            actual = temp;
        }

        // Intercambiar cabeza y cola
        var tempNodo = _cabeza;
        _cabeza = _cola;
        _cola = tempNodo;
    }

    // 5. Mostrar la(s) moda(s)
    // Como la lista está siempre ordenada, los duplicados quedan juntos
    public void MostrarModa()
    {
        if (_cabeza == null)
        {
            Console.WriteLine("La lista está vacía.");
            return;
        }

        // Primera pasada: encontrar la frecuencia máxima
        int maxFrecuencia = 1;
        int frecuenciaActual = 1;
        var actual = _cabeza.Siguiente;
        var anterior = _cabeza;

        while (actual != null)
        {
            if (actual.Dato!.Equals(anterior.Dato))
            {
                frecuenciaActual++;
                if (frecuenciaActual > maxFrecuencia)
                    maxFrecuencia = frecuenciaActual;
            }
            else
            {
                frecuenciaActual = 1;
            }
            anterior = actual;
            actual = actual.Siguiente;
        }

        // Segunda pasada: imprimir los elementos con la frecuencia máxima
        frecuenciaActual = 1;
        actual = _cabeza.Siguiente;
        anterior = _cabeza;
        Console.Write("Moda(s): ");

        while (actual != null)
        {
            if (actual.Dato!.Equals(anterior.Dato))
            {
                frecuenciaActual++;
            }
            else
            {
                if (frecuenciaActual == maxFrecuencia)
                    Console.Write($"{anterior.Dato} ");
                frecuenciaActual = 1;
            }
            anterior = actual;
            actual = actual.Siguiente;
        }

        // Verificar el último grupo
        if (frecuenciaActual == maxFrecuencia)
            Console.Write($"{anterior.Dato} ");

        Console.WriteLine();
    }

    // 6. Mostrar gráfico de ocurrencias con asteriscos
    public void MostrarGrafico()
    {
        if (_cabeza == null)
        {
            Console.WriteLine("La lista está vacía.");
            return;
        }

        int frecuencia = 1;
        var actual = _cabeza.Siguiente;
        var anterior = _cabeza;

        while (actual != null)
        {
            if (actual.Dato!.Equals(anterior.Dato))
            {
                frecuencia++;
            }
            else
            {
                Console.WriteLine($"{anterior.Dato} {new string('*', frecuencia)}");
                frecuencia = 1;
            }
            anterior = actual;
            actual = actual.Siguiente;
        }

        // Imprimir el último grupo
        Console.WriteLine($"{anterior.Dato} {new string('*', frecuencia)}");
    }

    // 7. Verificar si un elemento existe
    public void Existe(T dato)
    {
        var actual = _cabeza;
        while (actual != null)
        {
            if (actual.Dato!.Equals(dato))
            {
                Console.WriteLine($"El elemento '{dato}' sí existe en la lista.");
                return;
            }
            actual = actual.Siguiente;
        }
        Console.WriteLine($"El elemento '{dato}' no existe en la lista.");
    }

    // 8. Eliminar la primera ocurrencia de un elemento
    public void EliminarUnaOcurrencia(T dato)
    {
        var actual = _cabeza;
        while (actual != null)
        {
            if (actual.Dato!.Equals(dato))
            {
                if (actual.Anterior != null)
                    actual.Anterior.Siguiente = actual.Siguiente;
                else
                    _cabeza = actual.Siguiente;

                if (actual.Siguiente != null)
                    actual.Siguiente.Anterior = actual.Anterior;
                else
                    _cola = actual.Anterior;

                Console.WriteLine($"Se eliminó una ocurrencia de '{dato}'.");
                return;
            }
            actual = actual.Siguiente;
        }
        Console.WriteLine($"El elemento '{dato}' no existe en la lista.");
    }

    // 9. Eliminar todas las ocurrencias de un elemento
    public void EliminarTodasLasOcurrencias(T dato)
    {
        bool eliminado = false;
        var actual = _cabeza;

        while (actual != null)
        {
            var siguiente = actual.Siguiente;

            if (actual.Dato!.Equals(dato))
            {
                if (actual.Anterior != null)
                    actual.Anterior.Siguiente = actual.Siguiente;
                else
                    _cabeza = actual.Siguiente;

                if (actual.Siguiente != null)
                    actual.Siguiente.Anterior = actual.Anterior;
                else
                    _cola = actual.Anterior;

                eliminado = true;
            }
            actual = siguiente;
        }

        if (eliminado)
            Console.WriteLine($"Se eliminaron todas las ocurrencias de '{dato}'.");
        else
            Console.WriteLine($"El elemento '{dato}' no existe en la lista.");
    }
}