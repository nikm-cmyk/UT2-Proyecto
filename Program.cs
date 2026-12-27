//Precios de los productos del menú de la cafetería Pausa
double precioCafe = 1.60;
double precioChocolate = 1.80;
double precioCola = 1.70;
double precioBollo = 1.25;
double precioDonut = 1.45;
double precioGalleta = 1.60;
double precioLeche = 0.20;
double precioSirope = 0.30;
double precioSalsa = 0.40;

double precioFinal = 0;
string nombreCliente = "";
string numeroTelefono = "";
string localidad = "";
string calleYNumero = "";
string piso = "";
string puerta = "";
int productosSeleccionados = 0;
int extrasSeleccionadas = 0;

// MENU PRINCIPAL CON OPCIONES
int opcion = 0;
Console.WriteLine("Bienvenido al cafetería Pausa");
Console.WriteLine("Introduzca su nombre: ");
nombreCliente = Console.ReadLine()!;
do{
    
    Console.WriteLine();
    Console.WriteLine("======================");
    Console.WriteLine("=== MENÚ PRINCIPAL ===");
    Console.WriteLine("======================");
    Console.WriteLine("1 - Realizar un pedido");
    Console.WriteLine("2 - Reservar una mesa"); //opción adicional
    Console.WriteLine("3 - Consultar la estadística");
    Console.WriteLine("4 - Salir");
    
    Console.WriteLine("");
    Console.Write("Seleccione una opción: ");
    opcion = int.Parse(Console.ReadLine()!);
    //Validación de la opción seleccionada
    if (opcion < 1 || opcion > 4)
    {
        Console.WriteLine("Opción no válida. Por favor, seleccione una opción del 1 al 4.");
        continue;
    }
    switch (opcion)
    {
        case 1:
            Console.WriteLine("Has seleccionado opción 1: Realizar un pedido");
            Console.WriteLine();
            while(true){
                Console.WriteLine("================");
                Console.WriteLine("--- MENU PRODUCTOS ---"); 
                Console.WriteLine("================");
                Console.WriteLine("1 - Café: " + precioCafe + "€");
                Console.WriteLine("2 - Chocolate caliente: " + precioChocolate + "€");
                Console.WriteLine("3 - Coca-Cola: " + precioCola + "€");
                Console.WriteLine("4 - Bollo: " + precioBollo + "€");
                Console.WriteLine("5 - Donut: " + precioDonut + "€");
                Console.WriteLine("6 - Galleta: " + precioGalleta + "€");
                Console.WriteLine("7 - Extras");
                Console.WriteLine("8 - Continuar");

                Console.WriteLine();
                Console.Write("Elija el producto que desea pedir: ");
                int producto = int.Parse(Console.ReadLine()!);

                if (producto < 1 || producto > 8)
                {
                    Console.WriteLine("Opción no válida. Inténtalo de nuevo.");
                    continue;
                }
                productosSeleccionados += 1;
                double precio = 0;
                switch (producto)
                {
                    case 1:
                        Console.WriteLine("");
                        precio = precioCafe;
                        precioFinal += precio;
                        break;
                    case 2:
                        precio = precioChocolate;
                        precioFinal += precio;
                        break;
                    case 3:
                        precio = precioCola;
                        precioFinal += precio;
                        break;
                    case 4:
                        precio = precioBollo;
                        precioFinal += precio;
                        break;
                    case 5:
                        precio = precioDonut;
                        precioFinal += precio;
                        break;
                    case 6:
                        precio = precioGalleta;
                        precioFinal += precio;
                        break;
                    case 7:
                        Console.WriteLine("Has seleccionado opción 7: Extras");
                        int lecheElegigo = 0; 
                        int siropeElegigo = 0;
                        int salsaElegiga = 0;
                        while(true){
                            Console.WriteLine();
                            Console.WriteLine("================");
                            Console.WriteLine("1 - Leche extra: " + precioLeche + "€");
                            Console.WriteLine("2 - Sirope: " + precioSirope + "€");
                            Console.WriteLine("3 - Salsa de cholocate: " + precioSalsa + "€");
                            Console.WriteLine("4 - Continuar");
                                
                            Console.WriteLine();
                            Console.Write("Elija extra que desea pedir: ");
                            int extra = int.Parse(Console.ReadLine()!);

                            if (extra < 1 || extra > 4)
                            {
                                Console.WriteLine("Opción no válida. Inténtalo de nuevo.");
                                continue;
                            }
                                
                            extrasSeleccionadas += 1;
                            double precioExtra = 0;
                            switch (producto)
                            {
                                case 1:
                                    if (lecheElegigo == 0)
                                    {
                                        precioExtra = precioLeche;
                                        precioFinal += precioExtra;
                                        lecheElegigo++;
                                    }
                                    else
                                    {
                                        Console.WriteLine("Esta opción ya está elegiga.");
                                    }
                                    break;
                                case 2:
                                    if (siropeElegigo == 0)
                                    {
                                        precioExtra = precioSirope;
                                        precioFinal += precioExtra;
                                        siropeElegigo++;
                                    }
                                    else
                                    {
                                        Console.WriteLine("Esta opción ya está elegiga.");
                                    }
                                    break;
                                case 3:
                                    
                                    if (salsaElegiga == 0)
                                    {
                                        precioExtra = precioSalsa;
                                        precioFinal += precioExtra;
                                        salsaElegiga++;
                                    }
                                    else
                                    {
                                        Console.WriteLine("Esta opción ya está elegiga.");
                                    }
                                    break;
                                default:
                                    break;
                            }
                            if (extra == 4)
                            {
                                break;
                            }
                        }
                    break;
                }
                if (producto == 8)
                {
                    break;
                }
            }

            while (true)
            {
                Console.WriteLine("¿Desea el pedido para llevar?");
                Console.WriteLine("Seleccione una opción (sí o no): ");
                Console.WriteLine();
                string paraLlevar = Console.ReadLine()!;
                if (paraLlevar != "sí" && paraLlevar != "si" && paraLlevar != "no")
                {
                    Console.WriteLine("Opción no válida. Introduce sí o no.");
                    continue;
                }
                else if (paraLlevar == "sí" || paraLlevar == "si")
                {
                    Console.WriteLine("Has seleccionado pedido para llevar.");
                    Console.WriteLine("Introduzca su número de teléfono:");
                    numeroTelefono = Console.ReadLine()!;

                    Console.WriteLine("Introduzca su localidad:");
                    localidad = Console.ReadLine()!;

                    Console.WriteLine("Introduzca calle y el número del edificio:");
                    calleYNumero = Console.ReadLine()!;

                    Console.WriteLine("Introduzca el piso:");
                    piso = Console.ReadLine()!;

                    Console.WriteLine("Introduzca el número de la puerta:");
                    puerta = Console.ReadLine()!;
                    break;
                }
                else
                {
                    Console.WriteLine("Has seleccionado pedido para consumir en el local.");
                    Console.WriteLine("Acérquese al mostrador para recoger su pedido.");
                    break;
                }
            }
            break;
        case 2:
            Console.WriteLine("Has seleccionado opción 2: Reservar un mesa");
            continue;
        case 3:
            Console.WriteLine("Has seleccionado opción 3: Consultar la estadística");
            continue;
        case 4:
            Console.WriteLine("🌸 ¡Gracias por utilizar nuestros servicios! ¡Hasta pronto!");
            break;
        default:
            Console.WriteLine("Opción no válida");
            continue;
    }
}while(opcion != 4);


