using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace GameHub;

class Program
{
    #region  Inicio y menú
    static void Main()
    {
        List<string> compradores = new List<string>();
        List<decimal> totales = new List<decimal>();
        Dictionary<int, string> recibos = new Dictionary<int, string>();
        int[,] ventasMatriz = new int [Juegos.Length, Entregas.Length];
        int eleccion;

        do
        {
            ImprimirMenu();
            eleccion = PedirOpcion("Elige una opcion: ", 0, 5);

            switch (eleccion)
            {
                case 1:
                    ProcesarVenta(compradores, totales, recibos, ventasMatriz);
                    break;
                case 2:
                    VerCajaYAlmacen(compradores, totales);
                    break;
                case 3:
                    VerHistorial(compradores, totales, recibos);
                    break;
                case 4:
                    VerMatrizVentas(ventasMatriz, Juegos, Entregas);
                    break;
                case 5:
                    VerUltimaFicha(compradores, totales);
                    break;
                
            }
        } 
        while (eleccion != 0);

        Console.WriteLine();
        Console.WriteLine("Cerrando el sistema de GameHub...");
        Console.WriteLine("Ventas realizadas: " + totales.Count);
        Console.WriteLine("Recaudacioón final: " + Euros(AcumularImportes(totales)));
        Console.WriteLine("¡Hasta pronto!");
    }

    static void ImprimirMenu()
    {
        Console.WriteLine();
        Console.WriteLine("========================");
        Console.WriteLine("        GAMEHUB         ");
        Console.WriteLine("========================");
        Console.WriteLine("1. Registrar una venta");
        Console.WriteLine("2. Consultar caja del día y stock");
        Console.WriteLine("3. Ver historial y consultar tickets");
        Console.WriteLine("4. Ver ventas por videojuego y entrega");
        Console.WriteLine("5. Ver ficha de la última venta");
        Console.WriteLine("0. Salir");
    }
    #endregion
    
    #region  Datos de tienda y tarifas

    static string[] Juegos = {"Zelda: Ocarina Of Time", "EA Sports FC 26", "Leyendas pokémon: Z-A", "Assasins Creed Shadows",};
    static decimal[] PreciosJuegos = {59.99m, 49.99m, 49.99m, 34.99m};
    static int[] StockJuegos = {8, 4, 5, 2};
    static string[] Entregas ={"Recogida en tienda", "Envío a domicilio"};
    static decimal[] TarifasEnvio = {0m, 3.95m};
    static Dictionary<string, decimal> PreciosExtras = new Dictionary<string, decimal>
    {
        {"Garantía de protección de disco (1 año)", 9.99m},
        {"Suscripción online (3 meses)", 14.99m},
        {"Funda protectora de la consola", 14.99m},
        {"Tarjeta regalo tienda (10 euros)", 10.00m}
    };
    static decimal SumarExtras(List<string> seleccionados)
    {
        decimal suma = 0m;
        foreach (string extra in seleccionados)
        {
            suma += PreciosExtras[extra];
        }
        return suma;
    }
    static decimal CalcularDescuento(decimal subtotal)
    {
        if (subtotal >= 70m)
        {
            return subtotal * 0.10m;
        }
        return 0m;
    }
    #endregion
    
    #region Selección de articulos
    static int ElegirJuego()
    {
        int posicion;
        bool disponible;

        do
        {
            Console.WriteLine();
            Console.WriteLine("--- Catálogo de videojuegos ---");

            for (int i =0; i < Juegos.Length; i++)
            {
                Console.WriteLine((i + 1) + ". " + Juegos[i] + ": " + Euros(PreciosJuegos[i]) + " (Stock: " + StockJuegos[i] + ")");
            }
            posicion = PedirOpcion("Selecciona un videojuego: ", 1, Juegos.Length) - 1;
            disponible = StockJuegos[posicion] > 0;

            if (!disponible)
            {
                Console.WriteLine("Lo sentimos, ese videojuego está agotado. Elige otro.");
            }
        }
        while (!disponible);
        return posicion;
    }

    static int ElegirEntrega()
    {
        Console.WriteLine();
        Console.WriteLine("--- Forma de entrega ---");

        for (int i = 0; i < Entregas.Length; i++)
        {
            string coste = TarifasEnvio[i] == 0m ? "gratis" : Euros(TarifasEnvio[i]);
            Console.WriteLine((i + 1) + ". " + Entregas[i] + " - " + coste);
        }
        return PedirOpcion("Selecciona una opcion: ", 1, Entregas.Length) -1;
    }

    static List<string> ElegirExtras(decimal precioBase)
    {
        List<string> catalogoExtras = new List<string>(PreciosExtras.Keys);
        List<string> seleccionados = new List<string>();
        int opcion;

        do
        {
            Console.WriteLine();
            Console.WriteLine("--- EXTRAS Y ACCESORIOS ---");

            for(int i = 0; i < catalogoExtras.Count; i++)
            {
                string extra = catalogoExtras[i];
                Console.WriteLine((i + 1) + ". Añadir " + extra + " - " + Euros(PreciosExtras[extra]));
            }
            Console.WriteLine("-1. Quitar un extra añadido");
            Console.WriteLine(" 0. Terminar selección");
            Console.WriteLine("Extras seleccionados: " + seleccionados.Count);
            Console.WriteLine("Importe actual: " + Euros(precioBase + SumarExtras(seleccionados)));
            opcion = PedirOpcion("Selecciona una opción: ", -1, catalogoExtras.Count);

            if (opcion == -1)
            {
                QuitarExtra(seleccionados);
            }
            else if (opcion > 0)
            {
                string extra = catalogoExtras[opcion - 1];

                if (seleccionados.Contains(extra))
                {
                    Console.WriteLine("Ya has añadidoo " + extra + ".");
                }
                else
                {
                    seleccionados.Add(extra);
                    Console.WriteLine(extra + " añadido.");
                }
            }
        }
        while (opcion != 0);
        return seleccionados;
    }

    static void QuitarExtra(List<string> seleccionados)
    {
        if (seleccionados.Count == 0)
        {
            Console.WriteLine("Todavía no has añadido extras.");
            return;
        }
        for(int i = 0; i < seleccionados.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + seleccionados[i]);
        }

        int opcion = PedirOpcion("Extra que quieres quitar (0 para volver): ", 0, seleccionados.Count);
        if (opcion > 0)
        {
            string extra = seleccionados[opcion - 1];
            seleccionados.RemoveAt(opcion - 1);
            Console.WriteLine("Extra retirado: " + extra + ".");
        }
    }
    #endregion
    
    #region Venta, cobro y recibo
    static void ProcesarVenta(List<string> compradores, List<decimal> totales,
    Dictionary<int, string> recibos, int[,] ventasMatrtiz)
    {
        Console.WriteLine();
        Console.WriteLine("--- NUEVA VENTA ---");
        string cliente = PedirTextoObligatorio("Nombre del cliente: ");
        int juego = ElegirJuego();
        decimal precioJuego = PreciosJuegos[juego];
        List<string> extras = ElegirExtras(precioJuego);
        int entrega = ElegirEntrega();
        decimal envio = TarifasEnvio[entrega];
        string direccion = "";

        if (entrega == 1)
        {
            direccion = PedirTextoObligatorio("Dirección de envío: ");
        }
        decimal costeExtras = SumarExtras(extras);
        decimal subtotal = precioJuego + costeExtras;
        decimal descuento = CalcularDescuento(subtotal);
        decimal total = subtotal - descuento + envio;
        string desglose = ArmarDesglose(precioJuego, costeExtras, subtotal, descuento, envio, total);

        Console.WriteLine();
        Console.WriteLine("--- Resumen de la compra ---");
        Console.WriteLine(desglose);
        decimal pagado = CobrarVenta(total);

        StockJuegos[juego]--;

        int folio = totales.Count +1;
        string recibo = "============================\n"
            + "             GAMEHUB\n"
            + "============================\n"
            + "Número de ticket: " + folio + "\n"
            + ArmarDetalle(cliente, juego, extras, entrega, direccion)
            + "\n-----------------------------\n"
            + desglose+ "\nEntregado: " + Euros(pagado) + "\nCambio: " + Euros(pagado - total) + "\n"
            + "============================\n";
        compradores.Add(cliente);
        totales.Add(total);
        recibos.Add(folio, recibo);
        ventasMatrtiz[juego, entrega]++;

        Console.WriteLine();
        Console.WriteLine(recibo);
        Console.WriteLine("¡Gracias por comprar en GameHub!");
    }

    static decimal CobrarVenta(decimal total)
    {
        decimal pagado;

        do
        {
            pagado = PedirImporte("Importe entregado por el cliente: ");
            if (pagado < total)
            {
                Console.WriteLine("Importe insuficiente, debes de introducir de nuevo el importe completo entregado.");
            }
        }
        while (pagado < total);
        return pagado;
    }

    static string ArmarDetalle(string cliente, int juego, List<string> extras, int entrega, string direccion)
    {
        string texto = "Cliente: " + cliente + "\nVideojuego: " + Juegos[juego] + "\nExtras adicionales: ";

        if (extras.Count == 0)
        {
            texto += "\n Ninguno";
        }
        else
        {
            foreach (string extra in extras)
            {
                texto += "\n - " + extra;
            }
        }

        texto += "\nEntega: "+ Entregas[entrega];
        if (entrega == 1)
        {
            texto += "\nDirección: " + direccion;
        }
        return texto;
    }

    static string ArmarDesglose(decimal precioJuego, decimal extras, decimal subtotal, decimal descuento, decimal envio, decimal total)
    {
        return "Precio videojuego: " + Euros(precioJuego) + "\n"
            + "Extras: " + Euros(extras) + "\n"
            + "Subtotal: " + Euros(subtotal) + "\n"
            + "Descuento (10% >= 70 euros): " + Euros(descuento) + "\n"
            + "Gastos de envío: " + Euros(envio) + "\n"
            + "TOTAL: " + Euros(total);
    }
    #endregion
    
    #region Caja, historial e informes
    static decimal AcumularImportes(List<decimal> totales)
    {
        decimal suma = 0m;

        foreach (decimal importe in totales)
        {
            suma += importe;
        }
        return suma;
    }

    static void VerCajaYAlmacen(List<string> compradores, List<decimal> totales)
    {
        Console.WriteLine();
        Console.WriteLine("====================================");
        Console.WriteLine("      Caja del día y almacén");
        Console.WriteLine("====================================");

        if (totales.Count == 0)
        {
            Console.WriteLine("Todavía no se ha realizado ninguna venta.");
        }
        else
        {
            decimal recaudacion = AcumularImportes(totales);
            int posMax = 0;

            for (int i = 1; i < totales.Count; i++)
            {
                if (totales[i] > totales[posMax])
                {
                    posMax = 1;
                }
            }
            Console.WriteLine("Ventas realizadas: " + totales.Count);
            Console.WriteLine("Recaudación total: " + Euros(recaudacion));
            Console.WriteLine("Importe medio: " + Euros(recaudacion / totales.Count));
            Console.WriteLine("Venta más cara: " + Euros(totales[posMax]));
            Console.WriteLine("Cliente de la venta más cara: " + compradores[posMax]);
        }
        Console.WriteLine("----------------------------------------");
        Console.WriteLine("STOCK DISPONIBLE EN ALMACÉN");
        for (int i = 0; i < Juegos.Length; i++)
        {
            Console.WriteLine("- " + Juegos[i] + ": " + StockJuegos[i] + " uds.");
        }
    }

    static void VerHistorial(List<string> compradores, List<decimal> totales, Dictionary<int, string> recibos)
    {
        Console.WriteLine();
        Console.WriteLine("--- HISTORIAL DE VENTAS COBRADAS ---");

        if (totales.Count == 0)
        {
            Console.WriteLine("El historial está vacío");
            return;
        }

        for (int i = 0; i < totales.Count; i++)
        {
            Console.WriteLine("#" + (i+1) + " " + compradores[i] + " " + Euros(totales[i]));
        }
        int folio;

        do
        {
            folio = PedirEntero("Número de ticket (0 para volver): ");

            if (recibos.ContainsKey(folio))
            {
                Console.WriteLine();
                Console.WriteLine(recibos[folio]);
            }
            else if (folio != 0)
            {
                Console.WriteLine("No hay ningún ticket con ese número.");
            }
        }
        while (folio != 0);
    }

    static void VerMatrizVentas(int[,] ventas, string[] juegos, string[] entregas)
    {
        const string sep = " | ";
        Console.WriteLine();
        Console.WriteLine("--- VENTAS COBRADAS POR VIDEOJUEGO Y ENTREGA ---");
        Console.Write("Videojuego");

        foreach (string entrega in entregas)
        {
            Console.Write(sep + entrega);
        }
        Console.Write(sep + "Total");
        Console.WriteLine();

        int[] totalesCol = new int[ventas.GetLength(1)];
        int totalGeneral = 0;

        for (int fila = 0; fila < ventas.GetLength(0); fila++)
        {
            Console.Write(juegos[fila]);
            int totalFila = 0;

            for(int col = 0; col < ventas.GetLength(1); col++)
            {
                int cantidad = ventas[fila, col];
                Console.Write(sep + cantidad);
                totalFila += cantidad;
                totalesCol[col] += cantidad;
            }
            Console.Write(sep + totalFila);
            Console.WriteLine();
            totalGeneral += totalFila;
        }
        Console.Write("Total");
        foreach(int t in totalesCol)
        {
            Console.Write(sep + t);
        }
        Console.WriteLine(sep + totalGeneral);
    }

    static void VerUltimaFicha(List<string> compradores, List<decimal> totales)
    {
        Console.WriteLine();
        Console.WriteLine("--- FICHA DE LA ÚLTIMA VENTA ---");

        if(totales.Count == 0)
        {
            Console.WriteLine("Todavía no se ha realizado ninguna venta.");
            return;
        }

        int ultimo = totales.Count - 1;
        ArrayList ficha = new ArrayList();
        ficha.Add(ultimo + 1);
        ficha.Add(compradores[ultimo]);
        ficha.Add(totales[ultimo]);

        Console.WriteLine("Ticket númer: " + ficha[0]);
        Console.WriteLine("Cliente: " + ficha [1]);
        Console.WriteLine("Total: " + Euros(Convert.ToDecimal(ficha[2])));
    }
    #endregion
    
    #region Entrada y formato
    static string PedirLinea(string mensaje)
    {
        Console.Write(mensaje);
        string? texto = Console.ReadLine();

        if (texto == null)
        {
            return "";
        }
        return texto;
    }

    static string PedirTextoObligatorio(string mensaje)
    {
        string texto;

        do
        {
            texto = PedirLinea(mensaje).Trim();
            if (texto == "")
            {
                Console.WriteLine("Este dato es obligatorio.");
            }
        }
        while (texto == "");
        return texto;
    }

    static int PedirEntero(string mensaje)
    {
        return int.Parse(PedirLinea(mensaje).Trim());
    }

    static int PedirOpcion(string mensaje, int minimo, int maximo)
    {
        int opcion;

        do
        {
            opcion = PedirEntero(mensaje);
            if (opcion < minimo || opcion > maximo){
                Console.WriteLine("Selecciona una opción entre " + minimo + " y " + maximo + ".");
            }
        } 
        while (opcion < minimo || opcion > maximo);
        return opcion;
    }

    static decimal PedirImporte(string mensaje)
    {
        decimal importe;

        do
        {
            importe = decimal.Parse(PedirLinea(mensaje).Trim());
            if (importe < 0 || importe > 10000)
            {
                Console.WriteLine("Introduce un importe numérico.");
            }
        }
        while (importe < 0 | importe > 10000);
        return importe;
    }

    static string Euros(decimal importe)
    {
        return importe.ToString("F2") + " €";
    }
    #endregion
}