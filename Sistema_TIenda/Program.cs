using System;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Sistema_Gestionar_Tienda_General
{
    internal class Program
    {
        // =========================================================
        // CONFIGURACION GENERAL
        // =========================================================
        static readonly string Carpeta = "Registro_General_De_Tienda";
        static readonly string ArchivoProductos = Path.Combine(Carpeta, "Productos.txt");
        static readonly string ArchivoIngredientes = Path.Combine(Carpeta, "Ingredientes.txt");
        static readonly string ArchivoRecetas = Path.Combine(Carpeta, "Recetas.txt");
        static readonly string ArchivoPedidos = Path.Combine(Carpeta, "Pedidos.txt");
        static readonly string ArchivoDetallePedidos = Path.Combine(Carpeta, "Detalle_Pedidos.txt");
        static readonly string ArchivoMovimientos = Path.Combine(Carpeta, "Movimientos_Inventario.txt");
        static readonly string ArchivoCodigos = Path.Combine(Carpeta, "Ultimos_Codigos.txt");

        const string ContrasenaSistema = "1234";
        const int Maximo = 1000;
        const int MaximoRecetas = 5000;
        const int MaximoPedidos = 5000;
        const int MaximoMovimientos = 10000;

        // =========================================================
        // ARREGLOS DE PRODUCTOS
        // =========================================================
        static int ProductosActuales = 0;
        static int UltimoCodigoProducto = 0;
        static string[] CodigosProductos = new string[Maximo];
        static string[] NombresProductos = new string[Maximo];
        static string[] CategoriasProductos = new string[Maximo];
        static double[] PreciosProductos = new double[Maximo];
        static bool[] EstadoProductos = new bool[Maximo];

        // =========================================================
        // ARREGLOS DE INGREDIENTES
        // =========================================================
        static int IngredientesActuales = 0;
        static int UltimoCodigoIngrediente = 0;
        static string[] CodigosIngredientes = new string[Maximo];
        static string[] NombresIngredientes = new string[Maximo];
        static string[] UnidadesIngredientes = new string[Maximo];
        static double[] CantidadesIngredientes = new double[Maximo];
        static bool[] EstadoIngredientes = new bool[Maximo];

        // =========================================================
        // ARREGLOS DE RECETAS: una fila por ingrediente de producto
        // =========================================================
        static int RecetasActuales = 0;
        static string[] CodigosProductoReceta = new string[MaximoRecetas];
        static string[] CodigosIngredienteReceta = new string[MaximoRecetas];
        static double[] CantidadesReceta = new double[MaximoRecetas];

        // =========================================================
        // REGISTRO DE PEDIDOS Y DETALLES
        // =========================================================
        static int PedidosActuales = 0;
        static int UltimoCodigoPedido = 0;
        static string[] CodigosPedidos = new string[MaximoPedidos];
        static string[] FechasPedidos = new string[MaximoPedidos];
        static double[] TotalesPedidos = new double[MaximoPedidos];
        static string[] EstadosPedidos = new string[MaximoPedidos];

        static int DetallesActuales = 0;
        static string[] CodigosPedidoDetalle = new string[MaximoMovimientos];
        static string[] CodigosProductoDetalle = new string[MaximoMovimientos];
        static string[] NombresProductoDetalle = new string[MaximoMovimientos];
        static int[] CantidadesProductoDetalle = new int[MaximoMovimientos];
        static double[] SubtotalesDetalle = new double[MaximoMovimientos];
        static string[] FaltantesDetalle = new string[MaximoMovimientos];

        // =========================================================
        // MOVIMIENTOS DE INVENTARIO
        // =========================================================
        static int MovimientosActuales = 0;
        static int UltimoCodigoMovimiento = 0;
        static string[] CodigosMovimientos = new string[MaximoMovimientos];
        static string[] FechasMovimientos = new string[MaximoMovimientos];
        static string[] CodigosIngredienteMovimiento = new string[MaximoMovimientos];
        static string[] TiposMovimientos = new string[MaximoMovimientos];
        static double[] CantidadesMovimientos = new double[MaximoMovimientos];
        static double[] ExistenciasFinalesMovimiento = new double[MaximoMovimientos];
        static string[] ReferenciasMovimientos = new string[MaximoMovimientos];

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            if (!ValidarContrasena()) return;

            Directory.CreateDirectory(Carpeta);
            CargarTodo();

            bool salir = false;
            string[] opciones = {
                "Gestionar productos",
                "Gestionar ingredientes",
                "Gestionar recetas",
                "Control de inventario",
                "Registrar pedidos",
                "Historial y consultas",
                "Salir"
            };

            while (!salir)
            {
                int seleccion = MenuInteractivo("SISTEMA DE GESTIÓN DE TIENDA", opciones);
                switch (seleccion)
                {
                    case 0: MenuProductos(); break;
                    case 1: MenuIngredientes(); break;
                    case 2: MenuRecetas(); break;
                    case 3: MenuInventario(); break;
                    case 4: RegistrarPedido(); break;
                    case 5: MenuHistorial(); break;
                    case 6:
                        GuardarTodo();
                        Console.Clear();
                        Console.WriteLine("Los datos se han guardado correctamente. Hasta pronto.");
                        Pausa();
                        salir = true;
                        break;
                }
            }
        }

        // =========================================================
        // ACCESO Y UTILIDADES
        // =========================================================
        static bool ValidarContrasena()
        {
            for (int intento = 1; intento <= 3; intento++)
            {
                Console.Clear();
                Console.WriteLine("===============================================================================");
                Console.WriteLine("Buenas dias o tardes o noches, esta ingresando al programa de gestion de Tienda,");
                Console.WriteLine("por Motivo de Seguridad y para poder comprobar que usted es el administrador;");
                Console.WriteLine("se le pedira que ingrese la contraseña de acceso al sistema.");
                Console.WriteLine("===============================================================================");
                Console.WriteLine("-----------------------> SISTEMA DE GESTIÓN DE TIENDA <------------------------");
                Console.Write("Ingrese la contraseña: ");
                string entrada = Console.ReadLine() ?? "";
                if (entrada == ContrasenaSistema)
                {
                    Console.Clear();
                    Console.WriteLine("============================================> CONTRASEÑA CORRECTA <====================================================");
                    Console.WriteLine("=======================================================================================================================");
                    Console.WriteLine("Felicidades, Ahora que se que eres el administrador, puedes ingresar a todas las funciones que te brinda este Programa.");
                    Console.WriteLine("=======================================================================================================================");
                    Pausa();
                    return true;
                }
                Console.Clear();
                Console.WriteLine("=================================> CONTRASEÑA INCORRECTA. INTENTO " + intento + " DE 3. <============================================");
                Console.WriteLine("=======================================================================================================================");
                Console.WriteLine("Oh.. Introdujo una contraseña no valida, Estoy sospechando que no eres el Administrador. por favor Ingrese la contraseña");
                Console.WriteLine("=======================================================================================================================");
                Pausa();
            }
            Console.Clear();
            Console.WriteLine("===============================> ACCESO DENEGADO <==========================================");
            Console.WriteLine("============================================================================================");
            Console.WriteLine("Eres un intruso, no eres el administrador, por favor no intentes ingresar al sistema. Adios.");
            Console.WriteLine("============================================================================================");
            return false;
        }

        // =========================================================
        // MENU INTERACTIVO: FLECHAS / W-S / ENTER / ESC
        // =========================================================
        static int MenuInteractivo(string titulo, string[] opciones, bool permitirEscape = false)
        {
            if (opciones == null || opciones.Length == 0)
                return -1;

            int seleccionado = 0;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("==============================================");
                Console.WriteLine(titulo);
                Console.WriteLine("==============================================");
                Console.WriteLine();

                for (int i = 0; i < opciones.Length; i++)
                {
                    if (i == seleccionado)
                    {
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.BackgroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("  > " + opciones[i] + "  ");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine("    " + opciones[i]);
                    }
                }

                Console.WriteLine();
                Console.WriteLine("Use ↑ / ↓ o W / S. También puede usar A / D o ← / →.");
                Console.WriteLine("Presione ENTER para seleccionar." +
                    (permitirEscape ? "  ESC para regresar." : ""));

                ConsoleKey tecla = Console.ReadKey(true).Key;

                if (tecla == ConsoleKey.UpArrow || tecla == ConsoleKey.W ||
                    tecla == ConsoleKey.A || tecla == ConsoleKey.LeftArrow)
                {
                    seleccionado = (seleccionado - 1 + opciones.Length) % opciones.Length;
                }
                else if (tecla == ConsoleKey.DownArrow || tecla == ConsoleKey.S ||
                         tecla == ConsoleKey.D || tecla == ConsoleKey.RightArrow)
                {
                    seleccionado = (seleccionado + 1) % opciones.Length;
                }
                else if (tecla == ConsoleKey.Enter)
                {
                    return seleccionado;
                }
                else if (permitirEscape && tecla == ConsoleKey.Escape)
                {
                    return -1;
                }
            }
        }
        static bool ConfirmarConMenu(string pregunta)
        {
            string[] opciones = { "Sí", "No" };
            int seleccion = MenuInteractivo(pregunta, opciones);
            return seleccion == 0;
        }

        static void Pausa()
        {
            Console.WriteLine();
            Console.Write("Presione una tecla para continuar...");
            Console.ReadKey();
        }

        static string LeerTexto(string mensaje)
        {
            string valor;
            do
            {
                Console.Write(mensaje);
                valor = (Console.ReadLine() ?? "").Trim();
                if (valor.Length == 0) Console.WriteLine("El dato no puede estar vacío.");
            } while (valor.Length == 0);
            return valor.Replace("|", "/");
        }
        static int LeerEntero(string mensaje, int minimo, int maximo)
        {
            int valor;
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out valor) && valor >= minimo && valor <= maximo)
                    return valor;
                Console.WriteLine(" Por favor, Ingrese un número entre " + minimo + " y " + maximo + ". Otro dato no se aceptara en cambio 1-7");
            }
        }
        static double LeerDecimal(string mensaje, double minimo, bool permitirCero = false)
        {
            double valor;
            while (true)
            {
                Console.Write(mensaje);
                string entrada = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
                if (double.TryParse(entrada, NumberStyles.Float, CultureInfo.InvariantCulture, out valor) &&
                    (permitirCero ? valor >= minimo : valor > minimo))
                    return valor;
                Console.WriteLine(permitirCero ? "Ingrese una cantidad válida." : "El valor debe ser mayor que " + minimo + ".");
            }
        }

        static string FechaActual()
        {
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        static string Numero(double valor)
        {
            return valor.ToString("0.####", CultureInfo.InvariantCulture);
        }

        static int BuscarProducto(string codigo)
        {
            for (int i = 0; i < ProductosActuales; i++)
                if (CodigosProductos[i].Equals(codigo, StringComparison.OrdinalIgnoreCase)) return i;
            return -1;
        }
        static int BuscarIngrediente(string codigo)
        {
            for (int i = 0; i < IngredientesActuales; i++)
                if (CodigosIngredientes[i].Equals(codigo, StringComparison.OrdinalIgnoreCase)) return i;
            return -1;
        }

        static void CargarTodo()
        {
            CargarProductos();
            CargarIngredientes();
            CargarRecetas();
            CargarPedidos();
            CargarDetallesPedidos();
            CargarMovimientos();
            CargarCodigos();
        }
        static void GuardarTodo()
        {
            GuardarProductos();
            GuardarIngredientes();
            GuardarRecetas();
            GuardarPedidos();
            GuardarDetallesPedidos();
            GuardarMovimientos();
            GuardarCodigos();
        }

        // =========================================================
        // PRODUCTOS
        // =========================================================
        static void MenuProductos()
        {
            string[] opciones = {
                "Agregar producto",
                "Modificar producto",
                "Buscar producto",
                "Mostrar productos",
                "Habilitar producto",
                "Inhabilitar producto",
                "Volver"
            };

            while (true)
            {
                int opcion = MenuInteractivo("GESTIÓN DE PRODUCTOS", opciones, true);
                if (opcion == -1 || opcion == 6) return;

                switch (opcion)
                {
                    case 0: AgregarProducto(); break;
                    case 1: ModificarProducto(); break;
                    case 2: BuscarProductoMenu(); break;
                    case 3: MostrarProductos(); break;
                    case 4: CambiarEstadoProducto(true); break;
                    case 5: CambiarEstadoProducto(false); break;
                }
            }
        }
        static void AgregarProducto()
        {
            Console.Clear();
            if (ProductosActuales >= Maximo) { Console.WriteLine("Se alcanzó el límite de productos."); Pausa(); return; }
            string nombre = LeerTexto("Ingrese el Nombre del producto que quiera registrar: ");
            string categoria = LeerTexto("Ingrese la Categoría (Bubble Tea/Corn Dogs/Helado frito/Otra): ");
            double precio = LeerDecimal("Ingrese el Precio de venta que desea establecer: S/ ", 0);
            UltimoCodigoProducto++;
            CodigosProductos[ProductosActuales] = "PRO-" + UltimoCodigoProducto.ToString("D4");
            NombresProductos[ProductosActuales] = nombre;
            CategoriasProductos[ProductosActuales] = categoria;
            PreciosProductos[ProductosActuales] = precio;
            EstadoProductos[ProductosActuales] = true;
            Console.WriteLine("El Producto se ha registrado con código " + CodigosProductos[ProductosActuales]);
            ProductosActuales++;
            GuardarTodo();
            Pausa();
        }
        static void ModificarProducto()
        {
            Console.Clear();
            MostrarProductos(false);
            string codigo = LeerTexto("Ingrese el Código del producto que desea modificar: ");
            int i = BuscarProducto(codigo);
            if (i < 0) { Console.WriteLine("Lastimosamente no se logro encontrar el producto."); Pausa(); return; }
            NombresProductos[i] = LeerTexto("Ingrese el Nuevo nombre: ");
            CategoriasProductos[i] = LeerTexto("Ingrese la Nueva categoría: ");
            PreciosProductos[i] = LeerDecimal("Ingrese el Nuevo precio: S/ ", 0);
            GuardarTodo();
            Console.WriteLine("Se ha logrado actualizar el Producto.");
            Pausa();
        }

        static void BuscarProductoMenu()
        {
            Console.Clear();
            string busqueda = LeerTexto("Ingrese código o nombre: ");
            bool encontrado = false;
            for (int i = 0; i < ProductosActuales; i++)
            {
                if (CodigosProductos[i].IndexOf(busqueda, StringComparison.OrdinalIgnoreCase) >= 0 ||
                   NombresProductos[i].IndexOf(busqueda, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    MostrarProducto(i); encontrado = true;
                }
            }
            if (!encontrado) Console.WriteLine("No se encontraron productos.");
            Pausa();
        }
        static void MostrarProductos(bool pausar = true)
        {
            Console.Clear();

            Console.WriteLine("==========================================================================================");
            Console.WriteLine("                                  LISTA DE PRODUCTOS");
            Console.WriteLine("==========================================================================================");

            Console.WriteLine(
                AjustarColumna("N°", 5) +
                AjustarColumna("CODIGO", 14) +
                AjustarColumna("PRODUCTO", 24) +
                AjustarColumna("CATEGORIA", 18) +
                AjustarColumna("PRECIO", 14) +
                AjustarColumna("ESTADO", 15)
            );

            Console.WriteLine("------------------------------------------------------------------------------------------");

            if (ProductosActuales == 0)
            {
                Console.WriteLine("Todavía no hay productos registrados.");
            }
            else
            {
                for (int i = 0; i < ProductosActuales; i++)
                {
                    MostrarProducto(i);
                }
            }

            Console.WriteLine("------------------------------------------------------------------------------------------");
            Console.WriteLine("Total de productos registrados: " + ProductosActuales);

            if (pausar) Pausa();
        }


        static void MostrarProducto(int i)
        {
            Console.WriteLine(
                AjustarColumna((i + 1).ToString(), 5) +
                AjustarColumna(CodigosProductos[i], 14) +
                AjustarColumna(NombresProductos[i], 24) +
                AjustarColumna(CategoriasProductos[i], 18) +
                AjustarColumna("S/ " + Numero(PreciosProductos[i]), 14) +
                AjustarColumna(
                    EstadoProductos[i] ? "Habilitado" : "Inhabilitado", 15)
            );
        }

        static string AjustarColumna(string texto, int ancho)
        {
            if (texto.Length > ancho - 2)
            {
                texto = texto.Substring(0, ancho - 3) + "...";
            }

            return texto.PadRight(ancho);
        }
        static void CambiarEstadoProducto(bool habilitar)
        {
            Console.Clear();
            MostrarProductos(false);
            string codigo = LeerTexto("Ingrese el Código del producto: ");
            int i = BuscarProducto(codigo);
            if (i < 0) Console.WriteLine("Lastimosamente el Producto no ha sido encontrado.");
            else
            {
                EstadoProductos[i] = habilitar;
                GuardarTodo();
                Console.WriteLine(habilitar ? "Producto habilitado." : "Producto inhabilitado.");
            }
            Pausa();
        }
        // =========================================================
        // INGREDIENTES
        // =========================================================
        static void MenuIngredientes()
        {
            string[] opciones = {
                "Agregar ingrediente",
                "Modificar ingrediente",
                "Buscar ingrediente",
                "Mostrar ingredientes",
                "Habilitar ingrediente",
                "Inhabilitar ingrediente",
                "Volver"
            };

            while (true)
            {
                int opcion = MenuInteractivo("GESTIÓN DE INGREDIENTES", opciones, true);
                if (opcion == -1 || opcion == 6) return;

                switch (opcion)
                {
                    case 0: AgregarIngrediente(); break;
                    case 1: ModificarIngrediente(); break;
                    case 2: BuscarIngredienteMenu(); break;
                    case 3: MostrarIngredientes(); break;
                    case 4: CambiarEstadoIngrediente(true); break;
                    case 5: CambiarEstadoIngrediente(false); break;
                }
            }
        }

        static void AgregarIngrediente()
        {
            Console.Clear();
            if (IngredientesActuales >= Maximo) { Console.WriteLine("Se alcanzó el límite de ingredientes."); Pausa(); return; }
            string nombre = LeerTexto("Ingresa el nombre del ingrediente: ");
            string unidad = LeerTexto("Cual es la Unidad de medida que desea utilizar (g, kg, ml, L, unidad, etc.): ");
            UltimoCodigoIngrediente++;
            CodigosIngredientes[IngredientesActuales] = "ING-" + UltimoCodigoIngrediente.ToString("D4");
            NombresIngredientes[IngredientesActuales] = nombre;
            UnidadesIngredientes[IngredientesActuales] = unidad;
            CantidadesIngredientes[IngredientesActuales] = 0;
            EstadoIngredientes[IngredientesActuales] = true;
            Console.WriteLine("El Ingrediente se ha registrado con código " + CodigosIngredientes[IngredientesActuales]);
            Console.WriteLine("Al crear el ingrediente su existencia o cantidad inicial será 0. Registre el ingreso desde Inventario.");
            IngredientesActuales++;
            GuardarTodo();
            Pausa();
        }
        static void ModificarIngrediente()
        {
            Console.Clear();
            MostrarIngredientes(false);
            string codigo = LeerTexto("Ingresa el código del ingrediente que desea modificar: ");
            int i = BuscarIngrediente(codigo);
            if (i < 0) { Console.WriteLine("Lastimosamente no se encontró el ingrediente."); Pausa(); return; }
            NombresIngredientes[i] = LeerTexto("Ingrese el nuevo nombre: ");
            string nuevaUnidad = LeerTexto("Ingrese la nueva unidad de medida: ");
            if (!nuevaUnidad.Equals(UnidadesIngredientes[i], StringComparison.OrdinalIgnoreCase))
            {
                bool usado = false;
                for (int r = 0; r < RecetasActuales; r++)
                {
                    if (CodigosIngredienteReceta[r] == CodigosIngredientes[i])
                    {
                        usado = true;
                        break;
                    }
                }
                if (usado)
                {
                    Console.WriteLine("No se puede cambiar la unidad porque el ingrediente está asociado a recetas.");
                    Console.WriteLine("Mantenga la unidad actual para conservar la coherencia de las cantidades.");
                }
                else UnidadesIngredientes[i] = nuevaUnidad;
            }
            GuardarTodo();
            Console.WriteLine("Los datos del ingrediente se han actualizado.");
            Pausa();
        }
        static void BuscarIngredienteMenu()
        {
            Console.Clear();
            string busqueda = LeerTexto("Ingrese el código o nombre del ingrediente que desea buscar: ");
            bool encontrado = false;
            for (int i = 0; i < IngredientesActuales; i++)
                if (CodigosIngredientes[i].IndexOf(busqueda, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    NombresIngredientes[i].IndexOf(busqueda, StringComparison.OrdinalIgnoreCase) >= 0)
                { MostrarIngrediente(i); encontrado = true; }
            if (!encontrado) Console.WriteLine("Lastimosamente no se encontraron ingredientes.");
            Pausa();
        }

        static void MostrarIngredientes(bool pausar = true)
        {
            Console.Clear();
            Console.WriteLine("CÓDIGO\t\tINGREDIENTE\t\tEXISTENCIA\tUNIDAD\tESTADO");
            for (int i = 0; i < IngredientesActuales; i++) MostrarIngrediente(i);
            if (IngredientesActuales == 0) Console.WriteLine("Todavía no hay ingredientes registrados.");
            if (pausar) Pausa();
        }
        static void MostrarIngrediente(int i)
        {
            Console.WriteLine(CodigosIngredientes[i] + "\t" + NombresIngredientes[i] + "\t" +
                Numero(CantidadesIngredientes[i]) + "\t" + UnidadesIngredientes[i] + "\t" +
                (EstadoIngredientes[i] ? "Habilitado" : "Inhabilitado"));
        }
        static void CambiarEstadoIngrediente(bool habilitar)
        {
            Console.Clear();
            MostrarIngredientes(false);
            string codigo = LeerTexto("Ingresa el código del ingrediente: ");
            int i = BuscarIngrediente(codigo);
            if (i < 0) Console.WriteLine("Ingrediente no encontrado.");
            else
            {
                EstadoIngredientes[i] = habilitar;
                GuardarTodo();
                Console.WriteLine(habilitar ? "Ingrediente habilitado." : "Ingrediente inhabilitado.");
            }
            Pausa();
        }
        // =========================================================
        // RECETAS
        // =========================================================
        static void MenuRecetas()
        {
            string[] opciones = {
                "Agregar ingrediente a una receta",
                "Consultar receta de un producto",
                "Mostrar todas las relaciones",
                "Volver"
            };

            while (true)
            {
                int opcion = MenuInteractivo("GESTIÓN DE RECETAS", opciones, true);
                if (opcion == -1 || opcion == 3) return;

                switch (opcion)
                {
                    case 0: AgregarIngredienteReceta(); break;
                    case 1: ConsultarReceta(); break;
                    case 2: MostrarTodasRecetas(); break;
                }
            }
        }
        static void AgregarIngredienteReceta()
        {
            Console.Clear();
            MostrarProductos(false);
            string codigoProducto = LeerTexto("Ingrese el código del producto para su receta: ");
            int p = BuscarProducto(codigoProducto);
            if (p < 0 || !EstadoProductos[p]) { Console.WriteLine("Producto esta inexistente o inhabilitado."); Pausa(); return; }

            MostrarIngredientes(false);
            string codigoIngrediente = LeerTexto("Ingrese el código del ingrediente: ");
            int ing = BuscarIngrediente(codigoIngrediente);
            if (ing < 0 || !EstadoIngredientes[ing]) { Console.WriteLine("Ingrediente esta inexistente o inhabilitado."); Pausa(); return; }

            for (int r = 0; r < RecetasActuales; r++)
            {
                if (CodigosProductoReceta[r] == codigoProducto && CodigosIngredienteReceta[r] == codigoIngrediente)
                {
                    Console.WriteLine("Este ingrediente ya está en la receta. Modifique la cantidad en lugar de duplicarlo.");
                    Pausa(); return;
                }
            }
            if (RecetasActuales >= MaximoRecetas) { Console.WriteLine("Se alcanzó el límite de recetas."); Pausa(); return; }
            double cantidad = LeerDecimal("Cantidad necesaria por unidad (" + UnidadesIngredientes[ing] + "): ", 0);
            CodigosProductoReceta[RecetasActuales] = codigoProducto;
            CodigosIngredienteReceta[RecetasActuales] = codigoIngrediente;
            CantidadesReceta[RecetasActuales] = cantidad;
            RecetasActuales++;
            GuardarTodo();
            Console.WriteLine("Los ingredientes han sido agregados a la receta.");
            Pausa();
        }
        static void ConsultarReceta()
        {
            Console.Clear();
            string codigo = LeerTexto("Ingrese el código del producto: ");
            int p = BuscarProducto(codigo);
            if (p < 0) { Console.WriteLine("Lastimosamente el producto no se ha encontrado."); Pausa(); return; }
            Console.WriteLine("RECETA: " + CodigosProductos[p] + " - " + NombresProductos[p]);
            bool tiene = false;
            for (int r = 0; r < RecetasActuales; r++)
            {
                if (CodigosProductoReceta[r] == codigo)
                {
                    int ing = BuscarIngrediente(CodigosIngredienteReceta[r]);
                    if (ing >= 0)
                        Console.WriteLine(CodigosIngredientes[ing] + " - " + NombresIngredientes[ing] +
                            ": " + Numero(CantidadesReceta[r]) + " " + UnidadesIngredientes[ing]);
                    tiene = true;
                }
            }
            if (!tiene) Console.WriteLine("Este producto todavía no tiene ingredientes en su receta.");
            Pausa();
        }

        static void MostrarTodasRecetas()
        {
            Console.Clear();
            for (int p = 0; p < ProductosActuales; p++)
            {
                Console.WriteLine("\n" + CodigosProductos[p] + " - " + NombresProductos[p]);
                bool tiene = false;
                for (int r = 0; r < RecetasActuales; r++)
                    if (CodigosProductoReceta[r] == CodigosProductos[p])
                    {
                        int ing = BuscarIngrediente(CodigosIngredienteReceta[r]);
                        if (ing >= 0) Console.WriteLine("  " + CodigosIngredientes[ing] + " " +
                            NombresIngredientes[ing] + ": " + Numero(CantidadesReceta[r]) + " " + UnidadesIngredientes[ing]);
                        tiene = true;
                    }
                if (!tiene) Console.WriteLine("  (Sin receta registrada)");
            }
            Pausa();
        }
        // =========================================================
        // INVENTARIO
        // =========================================================
        static void MenuInventario()
        {
            string[] opciones = {
                "Registrar ingreso de ingrediente",
                "Consultar existencias",
                "Volver"
            };

            while (true)
            {
                int opcion = MenuInteractivo("CONTROL DE INVENTARIO", opciones, true);
                if (opcion == -1 || opcion == 2) return;

                switch (opcion)
                {
                    case 0: RegistrarIngresoInventario(); break;
                    case 1: MostrarIngredientes(); break;
                }
            }
        }

        static void RegistrarIngresoInventario()
        {
            Console.Clear();
            MostrarIngredientes(false);
            string codigo = LeerTexto("Ingrese el código del ingrediente que ingresará para agregar su cantidad: ");
            int i = BuscarIngrediente(codigo);
            if (i < 0 || !EstadoIngredientes[i]) { Console.WriteLine("El Ingrediente no se ha encontrado o esta inhabilitado."); Pausa(); return; }
            double ingreso = LeerDecimal("Cantidad que ingresó (" + UnidadesIngredientes[i] + "): ", 0);
            double anterior = CantidadesIngredientes[i];
            CantidadesIngredientes[i] += ingreso;
            RegistrarMovimiento(codigo, "INGRESO", ingreso, CantidadesIngredientes[i], "Reposición de inventario");
            GuardarTodo();
            Console.WriteLine("El ingreso registrado se ha realizado correctamente.");
            Console.WriteLine("El Existencia anterior: " + Numero(anterior));
            Console.WriteLine("La Cantidad ingresada: " + Numero(ingreso));
            Console.WriteLine("La Existencia actual: " + Numero(CantidadesIngredientes[i]) + " " + UnidadesIngredientes[i]);
            Pausa();
        }
        static void RegistrarMovimiento(string codigoIngrediente, string tipo, double cantidad, double existenciaFinal, string referencia)
        {
            if (MovimientosActuales >= MaximoMovimientos) return;
            UltimoCodigoMovimiento++;
            CodigosMovimientos[MovimientosActuales] = "MOV-" + UltimoCodigoMovimiento.ToString("D5");
            FechasMovimientos[MovimientosActuales] = FechaActual();
            CodigosIngredienteMovimiento[MovimientosActuales] = codigoIngrediente;
            TiposMovimientos[MovimientosActuales] = tipo;
            CantidadesMovimientos[MovimientosActuales] = cantidad;
            ExistenciasFinalesMovimiento[MovimientosActuales] = existenciaFinal;
            ReferenciasMovimientos[MovimientosActuales] = referencia;
            MovimientosActuales++;
        }
        // =========================================================
        // PEDIDOS Y DESCUENTO DE INGREDIENTES
        // =========================================================
        static void RegistrarPedido()
        {
            Console.Clear();
            if (PedidosActuales >= MaximoPedidos) { Console.WriteLine("Lastimosamente, Se alcanzó el límite de pedidos."); Pausa(); return; }
            if (DetallesActuales >= MaximoMovimientos) { Console.WriteLine("Lastimosamente, Se alcanzó el límite de detalles de pedidos."); Pausa(); return; }

            int detalleInicio = DetallesActuales;
            double total = 0;
            string codigoPedido = "PED-" + (UltimoCodigoPedido + 1).ToString("D5");
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("==============================================");
                Console.WriteLine("========== NUEVO PEDIDO " + codigoPedido + " ==========");
                Console.WriteLine("==============================================");
                int[] productosDisponibles = new int[ProductosActuales];
                int cantidadDisponibles = 0;

                for (int i = 0; i < ProductosActuales; i++)
                    if (EstadoProductos[i])
                        productosDisponibles[cantidadDisponibles++] = i;

                if (cantidadDisponibles == 0)
                {
                    Console.WriteLine("No hay productos habilitados para agregar.");
                    Pausa();
                    return;
                }
                string[] opcionesProductos = new string[cantidadDisponibles + 1];
                for (int i = 0; i < cantidadDisponibles; i++)
                {
                    int indiceProducto = productosDisponibles[i];
                    opcionesProductos[i] = CodigosProductos[indiceProducto] + " - " +
                        NombresProductos[indiceProducto] + " (S/ " +
                        Numero(PreciosProductos[indiceProducto]) + ")";
                }
                opcionesProductos[cantidadDisponibles] = "Terminar de agregar productos";

                int seleccionProducto = MenuInteractivo("SELECCIONAR PRODUCTO - " + codigoPedido,
                    opcionesProductos, true);

                if (seleccionProducto == -1 || seleccionProducto == cantidadDisponibles)
                {
                    if (DetallesActuales == detalleInicio)
                    {
                        Console.WriteLine("No se agregó ningún producto al pedido.");
                        Pausa();
                        return;
                    }
                    break;
                }
                int p = productosDisponibles[seleccionProducto];
                string codigoProducto = CodigosProductos[p];
                if (p < 0 || !EstadoProductos[p])
                {
                    Console.WriteLine("El Producto no se ha encontrado o esta inhabilitado.");
                    Pausa(); continue;
                }

                bool tieneReceta = false;
                for (int r = 0; r < RecetasActuales; r++)
                    if (CodigosProductoReceta[r] == codigoProducto) tieneReceta = true;
                if (!tieneReceta)
                {
                    Console.WriteLine("Este producto no tiene receta. Registre sus ingredientes antes de venderlo.");
                    Pausa(); continue;
                }

                int cantidad = LeerEntero("La Cantidad de unidades: ", 1, 10000);
                if (DetallesActuales >= MaximoMovimientos) { Console.WriteLine("Lastimosamente, No hay espacio para más detalles."); Pausa(); break; }

                CodigosPedidoDetalle[DetallesActuales] = codigoPedido;
                CodigosProductoDetalle[DetallesActuales] = codigoProducto;
                NombresProductoDetalle[DetallesActuales] = NombresProductos[p];
                CantidadesProductoDetalle[DetallesActuales] = cantidad;
                SubtotalesDetalle[DetallesActuales] = PreciosProductos[p] * cantidad;
                FaltantesDetalle[DetallesActuales] = "";
                total += SubtotalesDetalle[DetallesActuales];
                DetallesActuales++;
                Console.WriteLine("El producto ha sido agregado al pedido.");
                continuar = ConfirmarConMenu("¿Desea agregar otro producto?");
            }
            Console.WriteLine("\nResumen del pedido:");
            for (int d = detalleInicio; d < DetallesActuales; d++)
                Console.WriteLine(NombresProductoDetalle[d] + " x " + CantidadesProductoDetalle[d] +
                    " = S/ " + Numero(SubtotalesDetalle[d]));
            Console.WriteLine("TOTAL: S/ " + Numero(total));
            bool confirmar = ConfirmarConMenu("¿Confirmar el registro del pedido?");
            if (!confirmar)
            {
                DetallesActuales = detalleInicio;
                Console.WriteLine("Lastimosamente, el Pedido fue cancelado. No se modificó el inventario.");
                Pausa(); return;
            }
            // Calcular y aplicar cada descuento. La existencia nunca queda negativa.
            // Si falta cantidad, se descuenta lo disponible y se registra el faltante.
            for (int d = detalleInicio; d < DetallesActuales; d++)
            {
                string codProd = CodigosProductoDetalle[d];
                int unidadesPedido = CantidadesProductoDetalle[d];
                for (int r = 0; r < RecetasActuales; r++)
                {
                    if (CodigosProductoReceta[r] != codProd) continue;
                    int ing = BuscarIngrediente(CodigosIngredienteReceta[r]);
                    if (ing < 0) continue;

                    double necesario = CantidadesReceta[r] * unidadesPedido;
                    // Un ingrediente inhabilitado se considera no disponible.
                    double disponible = EstadoIngredientes[ing] ? CantidadesIngredientes[ing] : 0;
                    double descontado = Math.Min(disponible, necesario);
                    double faltante = necesario - descontado;
                    if (EstadoIngredientes[ing])
                        CantidadesIngredientes[ing] = Math.Max(0, disponible - necesario);

                    if (descontado > 0)
                        RegistrarMovimiento(CodigosIngredientes[ing], "SALIDA_PEDIDO", descontado,
                            CantidadesIngredientes[ing], codigoPedido);

                    if (faltante > 0)
                    {
                        FaltantesDetalle[d] += CodigosIngredientes[ing] + ":" +
                            Numero(faltante) + " " + UnidadesIngredientes[ing] + "; ";
                    }
                }
            }
            UltimoCodigoPedido++;
            CodigosPedidos[PedidosActuales] = codigoPedido;
            FechasPedidos[PedidosActuales] = FechaActual();
            TotalesPedidos[PedidosActuales] = total;
            bool huboFaltantes = false;
            for (int d = detalleInicio; d < DetallesActuales; d++)
                if (!string.IsNullOrWhiteSpace(FaltantesDetalle[d])) huboFaltantes = true;
            EstadosPedidos[PedidosActuales] = huboFaltantes ? "REGISTRADO_CON_FALTANTES" : "REGISTRADO";
            PedidosActuales++;
            GuardarTodo();

            Console.WriteLine("\nPedido " + codigoPedido + " registrado correctamente.");
            if (huboFaltantes)
            {
                Console.WriteLine("\nADVERTENCIA: FALTARON INGREDIENTES");
                for (int d = detalleInicio; d < DetallesActuales; d++)
                    if (!string.IsNullOrWhiteSpace(FaltantesDetalle[d]))
                        Console.WriteLine(NombresProductoDetalle[d] + ": " + FaltantesDetalle[d]);
                Console.WriteLine("Recomendación: reponer los ingredientes faltantes y actualizar el inventario.");
            }
            else Console.WriteLine("Todos los ingredientes estaban disponibles.");
            Pausa();
        }
        // =========================================================
        // HISTORIAL
        // =========================================================
        static void MenuHistorial()
        {
            string[] opciones = {
                "Historial de pedidos",
                "Historial de movimientos de inventario",
                "Ver pedidos con ingredientes faltantes",
                "Volver"
            };

            while (true)
            {
                int opcion = MenuInteractivo("HISTORIAL Y CONSULTAS", opciones, true);
                if (opcion == -1 || opcion == 3) return;

                switch (opcion)
                {
                    case 0: MostrarHistorialPedidos(); break;
                    case 1: MostrarHistorialMovimientos(); break;
                    case 2: MostrarPedidosFaltantes(); break;
                }
            }
        }

        static void MostrarHistorialPedidos()
        {
            Console.Clear();
            Console.WriteLine("CÓDIGO\t\tFECHA\t\t\tTOTAL\tESTADO");
            for (int i = 0; i < PedidosActuales; i++)
                Console.WriteLine(CodigosPedidos[i] + "\t" + FechasPedidos[i] + "\tS/ " +
                    Numero(TotalesPedidos[i]) + "\t" + EstadosPedidos[i]);
            if (PedidosActuales == 0) Console.WriteLine("No hay pedidos registrados.");
            Console.WriteLine("\nDETALLE:");
            for (int d = 0; d < DetallesActuales; d++)
            {
                Console.WriteLine(CodigosPedidoDetalle[d] + " | " + NombresProductoDetalle[d] +
                    " x " + CantidadesProductoDetalle[d] + " | S/ " + Numero(SubtotalesDetalle[d]));
                if (!string.IsNullOrWhiteSpace(FaltantesDetalle[d]))
                    Console.WriteLine("  FALTANTE: " + FaltantesDetalle[d]);
            }
            Pausa();
        }
        static void MostrarHistorialMovimientos()
        {
            Console.Clear();
            Console.WriteLine("CÓDIGO\t\tFECHA\t\t\tINGREDIENTE\tTIPO\tCANTIDAD\tEXISTENCIA FINAL\tREFERENCIA");
            for (int i = 0; i < MovimientosActuales; i++)
                Console.WriteLine(CodigosMovimientos[i] + "\t" + FechasMovimientos[i] + "\t" +
                    CodigosIngredienteMovimiento[i] + "\t" + TiposMovimientos[i] + "\t" +
                    Numero(CantidadesMovimientos[i]) + "\t" + Numero(ExistenciasFinalesMovimiento[i]) +
                    "\t" + ReferenciasMovimientos[i]);
            if (MovimientosActuales == 0) Console.WriteLine("No hay movimientos registrados.");
            Pausa();
        }

        static void MostrarPedidosFaltantes()
        {
            Console.Clear();
            bool hay = false;
            for (int d = 0; d < DetallesActuales; d++)
            {
                if (!string.IsNullOrWhiteSpace(FaltantesDetalle[d]))
                {
                    Console.WriteLine(CodigosPedidoDetalle[d] + " | " + NombresProductoDetalle[d] +
                        " | Faltante: " + FaltantesDetalle[d]);
                    hay = true;
                }
            }
            if (!hay) Console.WriteLine("No hay pedidos con ingredientes faltantes.");
            else Console.WriteLine("\nRecomendación: reponer y registrar el ingreso de esos ingredientes.");
            Pausa();
        }
        // =========================================================
        // GUARDAR ARCHIVOS
        // =========================================================
        static void GuardarProductos()
        {
            using (StreamWriter w = new StreamWriter(ArchivoProductos))
                for (int i = 0; i < ProductosActuales; i++)
                    w.WriteLine(CodigosProductos[i] + "|" + NombresProductos[i] + "|" +
                        CategoriasProductos[i] + "|" + Numero(PreciosProductos[i]) + "|" + EstadoProductos[i]);
        }
        static void GuardarIngredientes()
        {
            using (StreamWriter w = new StreamWriter(ArchivoIngredientes))
                for (int i = 0; i < IngredientesActuales; i++)
                    w.WriteLine(CodigosIngredientes[i] + "|" + NombresIngredientes[i] + "|" +
                        UnidadesIngredientes[i] + "|" + Numero(CantidadesIngredientes[i]) + "|" + EstadoIngredientes[i]);
        }
        static void GuardarRecetas()
        {
            using (StreamWriter w = new StreamWriter(ArchivoRecetas))
                for (int i = 0; i < RecetasActuales; i++)
                    w.WriteLine(CodigosProductoReceta[i] + "|" + CodigosIngredienteReceta[i] + "|" + Numero(CantidadesReceta[i]));
        }
        static void GuardarPedidos()
        {
            using (StreamWriter w = new StreamWriter(ArchivoPedidos))
                for (int i = 0; i < PedidosActuales; i++)
                    w.WriteLine(CodigosPedidos[i] + "|" + FechasPedidos[i] + "|" +
                        Numero(TotalesPedidos[i]) + "|" + EstadosPedidos[i]);
        }
        static void GuardarDetallesPedidos()
        {
            using (StreamWriter w = new StreamWriter(ArchivoDetallePedidos))
                for (int i = 0; i < DetallesActuales; i++)
                    w.WriteLine(CodigosPedidoDetalle[i] + "|" + CodigosProductoDetalle[i] + "|" +
                        NombresProductoDetalle[i] + "|" + CantidadesProductoDetalle[i] + "|" +
                        Numero(SubtotalesDetalle[i]) + "|" + FaltantesDetalle[i]);
        }
        static void GuardarMovimientos()
        {
            using (StreamWriter w = new StreamWriter(ArchivoMovimientos))
                for (int i = 0; i < MovimientosActuales; i++)
                    w.WriteLine(CodigosMovimientos[i] + "|" + FechasMovimientos[i] + "|" +
                        CodigosIngredienteMovimiento[i] + "|" + TiposMovimientos[i] + "|" +
                        Numero(CantidadesMovimientos[i]) + "|" + Numero(ExistenciasFinalesMovimiento[i]) + "|" +
                        ReferenciasMovimientos[i]);
        }
        static void GuardarCodigos()
        {
            File.WriteAllText(ArchivoCodigos, UltimoCodigoProducto + "|" + UltimoCodigoIngrediente + "|" +
                UltimoCodigoPedido + "|" + UltimoCodigoMovimiento);
        }
        // =========================================================
        // CARGAR ARCHIVOS
        // =========================================================
        static void CargarProductos()
        {
            if (!File.Exists(ArchivoProductos)) return;
            foreach (string linea in File.ReadAllLines(ArchivoProductos))
            {
                string[] d = linea.Split('|');
                if (d.Length != 5 || ProductosActuales >= Maximo) continue;
                if (!double.TryParse(d[3], NumberStyles.Float, CultureInfo.InvariantCulture, out double precio)) continue;
                CodigosProductos[ProductosActuales] = d[0];
                NombresProductos[ProductosActuales] = d[1];
                CategoriasProductos[ProductosActuales] = d[2];
                PreciosProductos[ProductosActuales] = precio;
                EstadoProductos[ProductosActuales] = d[4] == "True";
                ProductosActuales++;
            }
        }
        static void CargarIngredientes()
        {
            if (!File.Exists(ArchivoIngredientes)) return;
            foreach (string linea in File.ReadAllLines(ArchivoIngredientes))
            {
                string[] d = linea.Split('|');
                if (d.Length != 5 || IngredientesActuales >= Maximo) continue;
                if (!double.TryParse(d[3], NumberStyles.Float, CultureInfo.InvariantCulture, out double cantidad)) continue;
                CodigosIngredientes[IngredientesActuales] = d[0];
                NombresIngredientes[IngredientesActuales] = d[1];
                UnidadesIngredientes[IngredientesActuales] = d[2];
                CantidadesIngredientes[IngredientesActuales] = cantidad;
                EstadoIngredientes[IngredientesActuales] = d[4] == "True";
                IngredientesActuales++;
            }
        }
        static void CargarRecetas()
        {
            if (!File.Exists(ArchivoRecetas)) return;
            foreach (string linea in File.ReadAllLines(ArchivoRecetas))
            {
                string[] d = linea.Split('|');
                if (d.Length != 3 || RecetasActuales >= MaximoRecetas) continue;
                if (!double.TryParse(d[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double cantidad)) continue;
                CodigosProductoReceta[RecetasActuales] = d[0];
                CodigosIngredienteReceta[RecetasActuales] = d[1];
                CantidadesReceta[RecetasActuales] = cantidad;
                RecetasActuales++;
            }
        }
        static void CargarPedidos()
        {
            if (!File.Exists(ArchivoPedidos)) return;
            foreach (string linea in File.ReadAllLines(ArchivoPedidos))
            {
                string[] d = linea.Split('|');
                if (d.Length != 4 || PedidosActuales >= MaximoPedidos) continue;
                if (!double.TryParse(d[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double total)) continue;
                CodigosPedidos[PedidosActuales] = d[0];
                FechasPedidos[PedidosActuales] = d[1];
                TotalesPedidos[PedidosActuales] = total;
                EstadosPedidos[PedidosActuales] = d[3];
                PedidosActuales++;
            }
        }
        static void CargarDetallesPedidos()
        {
            if (!File.Exists(ArchivoDetallePedidos)) return;
            foreach (string linea in File.ReadAllLines(ArchivoDetallePedidos))
            {
                string[] d = linea.Split('|');
                if (d.Length != 6 || DetallesActuales >= MaximoMovimientos) continue;
                if (!int.TryParse(d[3], out int cantidad) ||
                    !double.TryParse(d[4], NumberStyles.Float, CultureInfo.InvariantCulture, out double subtotal)) continue;
                CodigosPedidoDetalle[DetallesActuales] = d[0];
                CodigosProductoDetalle[DetallesActuales] = d[1];
                NombresProductoDetalle[DetallesActuales] = d[2];
                CantidadesProductoDetalle[DetallesActuales] = cantidad;
                SubtotalesDetalle[DetallesActuales] = subtotal;
                FaltantesDetalle[DetallesActuales] = d[5];
                DetallesActuales++;
            }
        }
        static void CargarMovimientos()
        {
            if (!File.Exists(ArchivoMovimientos)) return;
            foreach (string linea in File.ReadAllLines(ArchivoMovimientos))
            {
                string[] d = linea.Split('|');
                if (d.Length != 7 || MovimientosActuales >= MaximoMovimientos) continue;
                if (!double.TryParse(d[4], NumberStyles.Float, CultureInfo.InvariantCulture, out double cantidad) ||
                    !double.TryParse(d[5], NumberStyles.Float, CultureInfo.InvariantCulture, out double existencia)) continue;
                CodigosMovimientos[MovimientosActuales] = d[0];
                FechasMovimientos[MovimientosActuales] = d[1];
                CodigosIngredienteMovimiento[MovimientosActuales] = d[2];
                TiposMovimientos[MovimientosActuales] = d[3];
                CantidadesMovimientos[MovimientosActuales] = cantidad;
                ExistenciasFinalesMovimiento[MovimientosActuales] = existencia;
                ReferenciasMovimientos[MovimientosActuales] = d[6];
                MovimientosActuales++;
            }
        }
        static void CargarCodigos()
        {
            if (!File.Exists(ArchivoCodigos)) return;
            string[] d = File.ReadAllText(ArchivoCodigos).Split('|');
            if (d.Length == 4)
            {
                int.TryParse(d[0], out UltimoCodigoProducto);
                int.TryParse(d[1], out UltimoCodigoIngrediente);
                int.TryParse(d[2], out UltimoCodigoPedido);
                int.TryParse(d[3], out UltimoCodigoMovimiento);
            }
            // Recuperación básica si el archivo de contadores no existe o está incompleto.

            for (int i = 0; i < ProductosActuales; i++)
            {
                if (CodigosProductos[i].StartsWith("PRO-") &&
                    int.TryParse(CodigosProductos[i].Substring(4), out int numeroProducto) &&
                    numeroProducto > UltimoCodigoProducto)
                {
                    UltimoCodigoProducto = numeroProducto;
                }
            }
            for (int i = 0; i < IngredientesActuales; i++)
            {
                if (CodigosIngredientes[i].StartsWith("ING-") &&
                    int.TryParse(CodigosIngredientes[i].Substring(4), out int numeroIngrediente) &&
                    numeroIngrediente > UltimoCodigoIngrediente)
                {
                    UltimoCodigoIngrediente = numeroIngrediente;
                }
            }

            for (int i = 0; i < PedidosActuales; i++)
            {
                if (CodigosPedidos[i].StartsWith("PED-") &&
                    int.TryParse(CodigosPedidos[i].Substring(4), out int numeroPedido) &&
                    numeroPedido > UltimoCodigoPedido)
                {
                    UltimoCodigoPedido = numeroPedido;
                }
            }

            for (int i = 0; i < MovimientosActuales; i++)
            {
                if (CodigosMovimientos[i].StartsWith("MOV-") &&
                    int.TryParse(CodigosMovimientos[i].Substring(4), out int numeroMovimiento) &&
                    numeroMovimiento > UltimoCodigoMovimiento)
                {
                    UltimoCodigoMovimiento = numeroMovimiento;
                }
            }

        }
    }
}


