//Precios de los productos del menú de la cafetería Pausa
string[] productos = {"Café", "Chocolate caliente", "Caca-cola", "Bollo", "Dónut", "Galleta"};
string[] extras = {"Leche extra", "Sirope", "Salsa"};

decimal[] precioProductos = {1.60m, 1.80m, 1.70m, 1.25m, 1.45m, 1.60m};
decimal[] precioExtras = {0.20m, 0.30m, 0.40m};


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
    List<string> productosSeleccionados = new List<string>();
    List<string> extrasSeleccionadas = new List<string>();

    string nombreCliente;

    MenuPrincipal(); // mostrar menu principal
    
    Console.WriteLine("");
    Console.Write("Seleccione una opción: ");
    opcion = int.Parse(Console.ReadLine()!);

    //Validación de la opción seleccionada
    if (opcion < 1 || opcion > 3)
    {
        Console.WriteLine("Opción no válida. Inténtalo de nuevo.");
        continue;
    }

    switch (opcion)
    {
        case 1: //realizar un pedido
            Console.WriteLine("Has seleccionado opción 1: Realizar un pedido");
            Console.WriteLine();
            do //introducir el nombre
            {
                Console.WriteLine("Introduzca su nombre: ");
                nombreCliente = Console.ReadLine()!;

                if (nombreCliente == "")
                {
                    Console.WriteLine("El nombre no puede estar vacío.");
                }

            } while (nombreCliente == "");

            while(true) //elegir productos
            {
                MenuDeProductos(productos, precioProductos);

                Console.WriteLine();
                Console.Write("Elija el producto que desea pedir: ");
                int producto = int.Parse(Console.ReadLine()!);

                if (producto < 0 || producto > 7)
                {
                    Console.WriteLine("Opción no válida. Inténtalo de nuevo.");
                    continue;
                }

                if (producto == 6) //extras
                {
                    if (productosSeleccionados.Count != 0)
                    {
                        Console.WriteLine("Has seleccionado opción 6: Extras");
                        int extra = 5;
                        do
                        {
                            do
                            {
                                MenuExtras(extras, precioExtras);
                                Console.Write("Elija extra que desea pedir: ");
                                extra = int.Parse(Console.ReadLine()!);
                                if (extra < 0 || extra > 3)
                                {
                                    Console.WriteLine("Opción no válida. Inténtalo de nuevo.");
                                }
                            }while(extra < 0 || extra > 3);

                            if (extra != 3)
                            {
                                Console.WriteLine("Has elejido " + extras[extra]);
                                bool existe = extrasSeleccionadas.Contains(extras[extra]);
                                if (existe == false)
                                {
                                    precioFinal += precioExtras[extra];
                                    extrasSeleccionadas.Add(extras[extra]);
                                }
                                else
                                {
                                    string quitarExtra = "";
                                    do
                                    {
                                        Console.WriteLine("Esta opción ya esta elejida.");
                                        Console.Write("¿Quieres quitar esta opción? (sí/no)");
                                        quitarExtra = Console.ReadLine()!;
                                    }while(quitarExtra != "si" && quitarExtra != "sí" && quitarExtra != "no");
                                    
                                    if (quitarExtra == "sí" || quitarExtra == "si")
                                    {
                                        extrasSeleccionadas.Remove(extras[extra]);
                                        
                                    }
                                }
                                MostrarProductosSeleccionados(productosSeleccionados, extrasSeleccionadas, precioFinal);
                            }
                        }while(extra != 3);
                    }
                    else
                    {
                        Console.WriteLine("Elija un producto");
                    }
                }
                else if (producto == 7)//continuar
                {
                    if (productosSeleccionados.Count != 0)
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Elija un producto");
                    }
                }
                else //productos
                {
                    Console.WriteLine("Has elejido " + productos[producto]);
                    precioFinal += precioProductos[producto];
                    productosSeleccionados.Add(productos[producto]);
                }
                
                MostrarProductosSeleccionados(productosSeleccionados, extrasSeleccionadas, precioFinal);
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
                            Console.Write("Productos: ");
                            for (int i = 0; i < productosSeleccionados.Count; i++)
                            {
                                Console.Write(productosSeleccionados[i] + ", ");
                            }
                            Console.WriteLine();
                            Console.Write("Extras: ");
                            for (int i = 0; i < extrasSeleccionadas.Count; i++)
                            {
                                Console.Write(extrasSeleccionadas[i] + ", ");
                            }
                            Console.WriteLine();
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
                            Console.Write("Productos: ");
                            for (int i = 0; i < productosSeleccionados.Count; i++)
                            {
                                Console.Write(productosSeleccionados[i] + ", ");
                            }
                            Console.WriteLine();
                            Console.Write("Extras: ");
                            for (int i = 0; i < extrasSeleccionadas.Count; i++)
                            {
                                Console.Write(extrasSeleccionadas[i] + ", ");
                            }
                            Console.WriteLine();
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
    }
}while(opcion != 3);


static void MenuPrincipal()
{
    Console.WriteLine();
    Console.WriteLine("Bienvenido al cafetería Pausa");
    Console.WriteLine();
    Console.WriteLine("======================");
    Console.WriteLine("=== MENÚ PRINCIPAL ===");
    Console.WriteLine("======================");
    Console.WriteLine("1 - Realizar un pedido");
    Console.WriteLine("2 - Consultar la estadística");
    Console.WriteLine("3 - Salir");
}

static void MenuDeProductos(string[] productos, decimal[] precioProductos)
{
    Console.WriteLine("========================");
    Console.WriteLine("==== MENU PRODUCTOS ===="); 
    Console.WriteLine("========================");

    for (int i = 0; i < productos.Length; i++)
    {
        Console.WriteLine(i + " - " + productos[i] + ": " + precioProductos[i] + "€");
    }

    Console.WriteLine("6 - Extras");
    Console.WriteLine("7 - Continuar");
    Console.WriteLine();
}

static void MenuExtras(string[] extras, decimal[] precioExtras)
{
    Console.WriteLine("=====================");
    Console.WriteLine("==== MENU EXTRAS ===="); 
    Console.WriteLine("=====================");

    for (int i = 0; i < extras.Length; i++)
    {
        Console.WriteLine(i + " - " + extras[i] + ": " + precioExtras[i] + "€");
    }

    Console.WriteLine("3 - Continuar");
    Console.WriteLine();
}


//mostrar productos y extras que ya están seleccionados
static void MostrarProductosSeleccionados(List<string> productosSeleccionados, List<string> extrasSeleccionadas, decimal precioFinal)
{
    Console.WriteLine();
    Console.Write("Productos: ");
    for (int i = 0; i < productosSeleccionados.Count; i++)
    {
        Console.Write(productosSeleccionados[i] + ", ");
    }
    Console.WriteLine();
    Console.Write("Extras: ");
    for (int i = 0; i < extrasSeleccionadas.Count; i++)
    {
        Console.Write(extrasSeleccionadas[i] + ", ");
    }
    Console.WriteLine();
    Console.WriteLine("Precio: " + precioFinal);
}
