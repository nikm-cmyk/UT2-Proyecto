//Precios de los productos del menú de la cafetería Pausa
decimal precioCafe = 1.60m;
decimal precioChocolate = 1.80m;
decimal precioCola = 1.70m;
decimal precioBollo = 1.25m;
decimal precioDonut = 1.45m;
decimal precioGalleta = 1.60m;
decimal precioLeche = 0.20m;
decimal precioSirope = 0.30m;
decimal precioSalsa = 0.40m;

int descuento = 5;

//Estadistica - varibles
int pedidosRealizados = 0;
decimal recaudacionTotal = 0;
decimal importeMedio = 0;
decimal pedidoMasCaro = 0;
string clienteMasCaro = "";


// MENU PRINCIPAL CON OPCIONES
int opcion = 0;


do{
    decimal precioFinal = 0;
    int productosSeleccionados = 0;
    int extrasSeleccionadas = 0;
    int lecheElegigo = 0; 
    int siropeElegigo = 0;
    int salsaElegiga = 0;

    Console.WriteLine();
    Console.WriteLine("Bienvenido al cafetería Pausa");
    string nombreCliente;

    do
    {
        Console.WriteLine("Introduzca su nombre: ");
        nombreCliente = Console.ReadLine()!;

        if (nombreCliente == "")
        {
            Console.WriteLine("El nombre no puede estar vacío.");
        }

    } while (nombreCliente == "");

    Console.WriteLine();
    Console.WriteLine("======================");
    Console.WriteLine("=== MENÚ PRINCIPAL ===");
    Console.WriteLine("======================");
    Console.WriteLine("1 - Realizar un pedido");
    Console.WriteLine("2 - Consultar la estadística");
    Console.WriteLine("3 - Salir");
    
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
        case 1: //realizar un pedido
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
                
                decimal precio = 0;
                switch (producto)
                {
                    case 1:
                        Console.WriteLine("Has elegido un café.");
                        precio = precioCafe;
                        precioFinal += precio;
                        productosSeleccionados += 1;
                        break;
                    case 2:
                        Console.WriteLine("Has elegido chocolate caliente.");
                        precio = precioChocolate;
                        precioFinal += precio;
                        productosSeleccionados += 1;
                        break;
                    case 3:
                        Console.WriteLine("Has elegido Coca-Cola.");
                        precio = precioCola;
                        precioFinal += precio;
                        productosSeleccionados += 1;
                        break;
                    case 4:
                        Console.WriteLine("Has elegido un bollo.");
                        precio = precioBollo;
                        precioFinal += precio;
                        productosSeleccionados += 1;
                        break;
                    case 5:
                        Console.WriteLine("Has elegido un dónut.");
                        precio = precioDonut;
                        precioFinal += precio;
                        productosSeleccionados += 1;
                        break;
                    case 6:
                        Console.WriteLine("Has elegido una galleta.");
                        precio = precioGalleta;
                        precioFinal += precio;
                        productosSeleccionados += 1;
                        break;
                    case 7:// Extras
                        Console.WriteLine("Has seleccionado opción 7: Extras");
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

                            decimal precioExtra = 0;
                            switch (extra)
                            {
                                case 1:
                                    if (lecheElegigo == 0)
                                    {
                                        precioExtra = precioLeche;
                                        precioFinal += precioExtra;
                                        lecheElegigo = 1;
                                        extrasSeleccionadas += 1;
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
                                        siropeElegigo = 1;
                                        extrasSeleccionadas += 1;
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
                                        salsaElegiga = 1;
                                        extrasSeleccionadas += 1;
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
                    Console.WriteLine();
                    Console.WriteLine("Productos: " + productosSeleccionados);
                    Console.WriteLine("Extras: " + extrasSeleccionadas);
                    Console.WriteLine();
                    break;
                }
                if (producto == 8)
                {
                    if (productosSeleccionados > 0)
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Elija un producto");
                    }
                }
                Console.WriteLine();
                Console.WriteLine("Productos: " + productosSeleccionados);
                Console.WriteLine("Extras: " + extrasSeleccionadas);
                Console.WriteLine();
            }

            while (true) // para pagar
            {
                Console.WriteLine();
                Console.WriteLine("¿Quieres tu pedido con entrega a domicilio?");
                Console.WriteLine("Seleccione una opción (sí o no): ");
                string paraLlevar = Console.ReadLine()!;
                if (paraLlevar != "sí" && paraLlevar != "si" && paraLlevar != "no")
                {
                    Console.WriteLine("Opción no válida. Introduce sí o no.");
                    continue;
                }
                else if (paraLlevar == "sí" || paraLlevar == "si")
                {
                    string? piso = null;
                    string? puerta = null;

                    Console.WriteLine("Has seleccionado pedido para llevar.");

                    Console.WriteLine("Introduzca su localidad:");
                    string localidad = Console.ReadLine()!;

                    Console.WriteLine("Introduzca calle y el número del edificio:");
                    string calleYNumero = Console.ReadLine()!;

                    Console.WriteLine("Introduzca el piso:");
                    piso = Console.ReadLine();

                    Console.WriteLine("Introduzca el número de la puerta:");
                    puerta = Console.ReadLine();
                    Console.WriteLine();

                    while (true)
                    {
                        Console.WriteLine("¿Eres estudiante? (sí/no)");
                        string respuestaEstudiante = Console.ReadLine()!;
                        if (respuestaEstudiante == "sí" || respuestaEstudiante == "si")
                        {
                            while (true)
                            {
                                Console.WriteLine("¿Puedes presentar un documento que acredite que eres estudiante? (sí/no)");
                                string respuestaDocumento = Console.ReadLine()!;
                                if (respuestaDocumento == "si" || respuestaDocumento == "sí")
                                {
                                    Console.WriteLine("Obtienes un descuento del 5 %");
                                    precioFinal = precioFinal - (precioFinal * descuento / 100);
                                    break;
                                }
                                else if (respuestaDocumento == "no")
                                {
                                    Console.WriteLine("No podemos confirmar que eres estudiante sin un documento que lo acredite.");
                                    break;
                                }
                                else
                                {
                                    Console.WriteLine("Respuesta no valida");
                                }
                            }
                            break;
                        }
                        else if (respuestaEstudiante == "no")
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Respuesta no valida");
                        }
                    }


                    //Pago con envio
                    while (true)
                    {
                        Console.WriteLine("Precio del pedido: " + precioFinal);
                        Console.WriteLine("Introduce el importe a pagar");
                        decimal importe = decimal.Parse(Console.ReadLine()!);
                        if (importe >= precioFinal)
                        {
                            pedidosRealizados++;
                            recaudacionTotal += precioFinal;
                            if (precioFinal > pedidoMasCaro)
                            {
                                pedidoMasCaro = precioFinal;
                                clienteMasCaro = nombreCliente;
                            }


                            //Ticket
                            Console.WriteLine("================");
                            Console.WriteLine("==== Ticket ====");
                            Console.WriteLine("================");
                            Console.WriteLine("Nombre del cliente: " + nombreCliente);
                            Console.WriteLine("Productos: " + productosSeleccionados);
                            Console.WriteLine("Extras: " + extrasSeleccionadas);
                            Console.WriteLine("Precio: " + precioFinal);
                            Console.WriteLine("Importe entregado: " + importe);
                            Console.WriteLine("Cambio a devolver: " + (importe - precioFinal));
                            Console.WriteLine("===============");
                            Console.WriteLine();
                            Console.WriteLine("Envio: sí");
                            Console.WriteLine("Localidad: " + localidad);
                            Console.WriteLine("Calle y número del edificio: " + calleYNumero);
                            Console.WriteLine("Piso: " + piso);
                            Console.WriteLine("Puerta: " + puerta);
                            break;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Importe insuficiente");
                            string cancelar = "";
                            do
                            {
                                Console.WriteLine("¿Cancelar el pago? (si/no)");
                                cancelar = Console.ReadLine()!;
                            }while (cancelar != "si" && cancelar != "sí" && cancelar != "no");

                            if (cancelar == "si" || cancelar == "sí")
                            {
                                Console.WriteLine("Has cancelado el pago. ¡Hasta Luego!");
                                break;
                            }
                            else
                            {
                                continue;
                            }
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Has seleccionado pedido para consumir en el local.");
                    while (true)
                    {
                        Console.WriteLine("¿Eres estudiante? (sí/no)");
                        string respuestaEstudiante = Console.ReadLine()!;
                        if (respuestaEstudiante == "sí" || respuestaEstudiante == "si")
                        {
                            while (true)
                            {
                                Console.WriteLine("¿Puedes presentar un documento que acredite que eres estudiante? (sí/no)");
                                string respuestaDocumento = Console.ReadLine()!;
                                if (respuestaDocumento == "si" || respuestaDocumento == "sí")
                                {
                                    Console.WriteLine("Obtienes un descuento del 5 %");
                                    precioFinal = precioFinal - (precioFinal * descuento / 100);
                                    break;
                                }
                                else if (respuestaDocumento == "no")
                                {
                                    Console.WriteLine("No podemos confirmar que eres estudiante sin un documento que lo acredite.");
                                    break;
                                }
                                else
                                {
                                    Console.WriteLine("Respuesta no valida");
                                }
                            }
                            break;
                            
                        }
                        else if (respuestaEstudiante == "no")
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Respuesta no valida");
                        }
                    }
                    Console.WriteLine();
                    Console.WriteLine("Acérquese al mostrador para recoger su pedido.");
                    Console.WriteLine();

                    //Pago sin envio
                    while (true)
                    {
                        Console.WriteLine("Precio del pedido: " + precioFinal);
                        Console.WriteLine("Introduce el importe a pagar");
                        decimal importe = decimal.Parse(Console.ReadLine()!);
                        if (importe >= precioFinal)
                        {
                            pedidosRealizados++;
                            recaudacionTotal += precioFinal;
                            if (precioFinal > pedidoMasCaro)
                            {
                                pedidoMasCaro = precioFinal;
                                clienteMasCaro = nombreCliente;
                            }

                            //Ticket
                            Console.WriteLine("================");
                            Console.WriteLine("==== Ticket ====");
                            Console.WriteLine("================");
                            Console.WriteLine("Nombre del cliente: " + nombreCliente);
                            Console.WriteLine("Productos: " + productosSeleccionados);
                            Console.WriteLine("Extras: " + extrasSeleccionadas);
                            Console.WriteLine("Precio: " + precioFinal);
                            Console.WriteLine("Importe entregado: " + importe);
                            Console.WriteLine("Cambio a devolver: " + (importe - precioFinal));
                            Console.WriteLine("===============");
                            Console.WriteLine();
                            Console.WriteLine("Envio: no");
                            break;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Importe insuficiente");
                            string cancelar = "";
                            do
                            {
                                Console.WriteLine("¿Cancelar el pago? (si/no)");
                                cancelar = Console.ReadLine()!;
                            }while (cancelar != "si" && cancelar != "sí" && cancelar != "no");

                            if (cancelar == "si" || cancelar == "sí")
                            {
                                Console.WriteLine("Has cancelado el pago. ¡Hasta Luego!");
                                break;
                            }
                            else
                            {
                                continue;
                            }
                        }
                    }
                }
                break;
            }
            if (pedidosRealizados > 0)
            {
                importeMedio = recaudacionTotal / pedidosRealizados;
            }
            break;
        case 2:
            Console.WriteLine("Has seleccionado opción 3: Consultar la estadística");
            Console.WriteLine();
            if (pedidosRealizados > 0)
            {
                Console.WriteLine("=====================");
                Console.WriteLine("==== ESTADÍSTICA ====");
                Console.WriteLine("=====================");
                Console.WriteLine("Pedidos realizados: " + pedidosRealizados);
                Console.WriteLine("Recaudación total: " + recaudacionTotal);
                Console.WriteLine("Importe medio: " + importeMedio);
                Console.WriteLine("Pedido más caro: " + pedidoMasCaro);
                Console.WriteLine("Cliente del pedido más caro: " + clienteMasCaro);
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("No hay pedidos realizados.");
            }
            
            continue;
        case 3:
            Console.WriteLine("🌸 ¡Gracias por utilizar nuestros servicios! ¡Hasta pronto!");
            break;
        default:
            Console.WriteLine("Opción no válida");
            continue;
    }
}while(opcion != 3);


