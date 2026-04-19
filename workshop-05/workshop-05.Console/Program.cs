using ListaDoble;

var lista = new ListaDoblementeLigada<string>();
var opcion = string.Empty;
var valor = string.Empty;

do
{
    opcion = Menu();
    switch (opcion)
    {
        case "1":
            Console.Write("Ingrese un valor: ");
            valor = Console.ReadLine() ?? string.Empty;
            lista.Adicionar(valor);
            break;

        case "2":
            lista.MostrarHaciaAdelante();
            break;

        case "3":
            lista.MostrarHaciaAtras();
            break;

        case "4":
            lista.OrdenarDescendente();
            Console.WriteLine("Lista ordenada descendentemente.");
            break;

        case "5":
            lista.MostrarModa();
            break;

        case "6":
            lista.MostrarGrafico();
            break;

        case "7":
            Console.Write("Ingrese el valor a buscar: ");
            valor = Console.ReadLine() ?? string.Empty;
            lista.Existe(valor);
            break;

        case "8":
            Console.Write("Ingrese el valor a eliminar (primera ocurrencia): ");
            valor = Console.ReadLine() ?? string.Empty;
            lista.EliminarUnaOcurrencia(valor);
            break;

        case "9":
            Console.Write("Ingrese el valor a eliminar (todas las ocurrencias): ");
            valor = Console.ReadLine() ?? string.Empty;
            lista.EliminarTodasLasOcurrencias(valor);
            break;

        case "0":
            Console.WriteLine("Saliendo...");
            break;

        default:
            Console.WriteLine("Opción inválida. Intente de nuevo.");
            break;
    }
} while (opcion != "0");

string Menu()
{
    Console.WriteLine("\n1. Adicionar");
    Console.WriteLine("2. Mostrar hacia adelante");
    Console.WriteLine("3. Mostrar hacia atrás");
    Console.WriteLine("4. Ordenar descendentemente");
    Console.WriteLine("5. Mostrar la(s) moda(s)");
    Console.WriteLine("6. Mostrar gráfico");
    Console.WriteLine("7. Existe");
    Console.WriteLine("8. Eliminar una ocurrencia");
    Console.WriteLine("9. Eliminar todas las ocurrencias");
    Console.WriteLine("0. Salir");
    Console.Write("Ingrese su opción: ");
    return Console.ReadLine() ?? string.Empty;
}
