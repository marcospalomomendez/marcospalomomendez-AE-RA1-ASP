using System.IO;
using System.Runtime.CompilerServices;
/* ===========================
   Clase base: Contenido
   - Titulo: propiedad automática
   - duracion: propiedad con validación
   - TasaDeCompresion: metodo abstracto
   - Reproducir: metodo abstracto
   - ToString: override
   =========================== */
public abstract class Contenido
    {
    // Titulo: automática, pública
    public string Titulo { get; set; }
    // Campo privado para duracion; setter valida no-negativo mediante encapsulacion.

    private double duracion;
    public double Duracion
    {
        get => duracion;
        set
        {
            if (value < 0)
                duracion = 0;
            else
                duracion = value;
        }
    }
    // Metodo para calacular la Tasa de Compresión.
    public abstract double TasaDeCompresion();
    // Método para hacer la Reprodución de las Peliculas y Canciones.
    public abstract void Reproducir();
    // Constructor protegido: usado por las subclases.
    protected Contenido (string titulo, double duracion)
    {
        Titulo = titulo;
        Duracion = duracion;
    }
    // Metodo toString usado para la descripción.
    public override string ToString()
    {
        return $"{Titulo} ({Duracion:0.00} minutos)";
    }
}
/* ===========================
   ContenidoVisual (intermedia)
   - resolucionPantalla (resolucion de panatalla) validada
   - Permite compartir atributos entre contenido visual
   =========================== */
abstract class ContenidoVisual: Contenido
{
    // Campo privado para duracion; setter valida no-negativo mediante encapsulacion.
    private int resolucionPantalla;
    //Constructor de ContenidoVisual
    protected ContenidoVisual(string titulo, double duracion,int resolucionPantalla) : base(titulo, duracion)
    {
        ResolucionPantalla = resolucionPantalla;
    }
    //Si resolucionPantalla es menor que 0 se le da el valor 0 
    public int ResolucionPantalla { 
        get => resolucionPantalla;
        set
        {
            if (value < 0)
                resolucionPantalla = 0;
            else
                resolucionPantalla = value;
        }
    }

}
/* ===========================
   ContenidoAuditivo (intermedia)
   - Añade bitrate validado y propiedad de solo lectura 
   - Permite compartir atributos entre contenido auditivo
   =========================== */

abstract class ContenidoAuditivo : Contenido
{
    // Campo privado para bitrate; setter valida no-negativo mediante encapsulacion.
    private double bitrate;
    //Constructor de ContenidoAuditiva
    protected ContenidoAuditivo(string titulo, double duracion, double bitrate) : base(titulo, duracion)
    {
        Bitrate = bitrate;
    }
    //Si bitrate es menor de cero el calor que coge es 0
    public double Bitrate
    {
        get => bitrate;
        set
        {
            if (value < 0)
            {
                bitrate = 0;
            }
            else
            {
                bitrate = value;
            }
        }
    }
}
/* ===========================
   Peliculas
   - Se añade director validado y propiedad de solo lectura.
   =========================== */
class Peliculas : ContenidoVisual
{
    // Campo privado para director; setter valida no-negativo mediante encapsulacion.
    private String director;

    public Peliculas(string titulo, double duracion, int resolucionPantalla, string director) : base(titulo, duracion, resolucionPantalla)
    {
        Director = director;
    }
    public String Director
    {
        get => director;
        set
        {
            if (value.Length < 5 || value == null)
            {
                director = "Desconocido";
            }
            else
            {
                director = value;
            }
        }
    }
    // Método usado para la TasaDeCompresion si esta es mayor a 2160 es 0.6 el resto 0.9 heredado de Contenido
    public override double TasaDeCompresion()
    {
        if (ResolucionPantalla >= 2160)
        {
            return 0.6;
        }
        else
        {
            return 0.9;
        }
    }
    // Metodo que se va a usar en Descripcion heredado de Contenido
    public override string ToString()
    {
        return "PELÍCULA " + base.ToString();
    }
    //Metodo Reproducir con todos los datos correspondientes heredado de Contenido
    public override void Reproducir()
    {
        Console.WriteLine($"*** INICIO DE PELÍCULA: {Titulo} ***");
        Console.WriteLine($"[INFO] Cargando composición visul...");
        Console.WriteLine($"[CRÉDITO] Directo: {Director}");
        if (Duracion < 60)
        {
            Console.WriteLine("---> Es un cortometraje");
        }
        Console.WriteLine($"...");
        Console.WriteLine($"[INFO] Tasa de composición reportada: {TasaDeCompresion()}");
        Console.WriteLine($"*** REPRODUCCIÓN FIANLIZADA: {Titulo} ***");

    }
}
/* ===========================
   Cancion
   - Se añade licencia validado y propiedad de solo lectura.
   =========================== */

class Cancion : ContenidoAuditivo

{
    // Campo privado para licencia; setter valida no-negativo mediante encapsulacion.
    private String licencia;

    public Cancion(string titulo, double duracion, int bitrate, string licencia) : base(titulo, duracion, bitrate)
    {
        Licencia = licencia;
    }

    public String Licencia
    {
        get => licencia;
        set
        {

            if (value.ToLower() == "protegida")
            {
                licencia = "Protegida";
            }
            else
            {
                licencia = "Libre";
            }
        }
    }
    // Método usado para la TasaDeCompresion mediante la operación 1.0 - Bitrate/500 heredado de Contenido
    public override double TasaDeCompresion()
    {
        return 1.0 - Bitrate/500;
    }
    // Metodo que se va a usar en Descripcion heredado de Contenido
    public override string ToString()
    {
        return "CANCIÓN " + base.ToString();
    }
    //Metodo Reproducir con todos los datos correspondientes heredado de Contenido
    public override void Reproducir()
    {
        Console.WriteLine($"*** INICIO DE CANCIÓN: {Titulo} ***");
        Console.WriteLine($"***");
        Console.WriteLine($"[INFO] Bitrate utilizado: {Bitrate:0}");
        if (Licencia.ToLower() == "protegida")
        {
            Console.WriteLine("¡ADVERTENCIA! Pago de royalties aplicado");
        }

        Console.WriteLine($"...");
        Console.WriteLine($"[INFO] Tasa de composición reportada: {TasaDeCompresion()}");
        Console.WriteLine($"*** REPRODUCCIÓN FIANLIZADA: {Titulo} ***");
    }
}

/* ===========================
   Programa principal (consola)
   - Lista polimórfica List<Contenido>
   - Menú:
       1) Ver Catálogo
       2) Reproducir un contenido del Catálogo
       3) Salir
   =========================== */
class Program
{
    static List<Contenido>biblioteca = new List<Contenido>();
    static void Main()
    {
        biblioteca.Add(new Peliculas("Instellar", 169, 2160, "Christopher Nolan"));
        biblioteca.Add(new Peliculas("Feast", 7, 480, "Patrick Osborne"));
        biblioteca.Add(new Peliculas("Hola Mundo", 169, 2160, "Pep"));
        biblioteca.Add(new Peliculas("Adios Mundo", 7, 480, "Marcos"));
        biblioteca.Add(new Cancion("Bohemia Rhapsody", 6, 320, "Protegida"));
        biblioteca.Add(new Cancion("The House of the Rising Sun", 5, 128, "Libre"));
        biblioteca.Add(new Cancion("Hola Mundo", 6, 320, "Protegida"));
        biblioteca.Add(new Cancion("Adios Mundo", 0.5, 128, "Libre"));
        int opcion;
        do
        {
            Console.WriteLine("\n=== FLEET MANAGER S.A. ===");
            Console.WriteLine("1. Ver Catálogo");
            Console.WriteLine("2. Reproducir un contenido del Catálogo");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Opción no válida.");
                continue;
            }

            switch (opcion)
            {
                case 1: Describir(); break;
                case 2: Reproducir(); break;
                case 3: Console.WriteLine("Saliendo del sistema..."); break;
                default: Console.WriteLine("Opción no válida."); break;
            }
        } while (opcion != 3);
    }

    // Describir metodo para listar el toString y reutilizado en un futuro.
    static void Describir()
    {
        Console.WriteLine("----------------CATÁLOGO----------------");
        int id = 1;
        foreach (var v in biblioteca)
        {
            Console.WriteLine(id + ". " + v.ToString());
            id++;
        }
    }
    // Reproducir reutiliza el metodo Describir  luego pide una opcion y hace la reproduccion de la opcion seleccionada
    static void Reproducir()
    {
        Describir();

        int numOpciones = 0;

        foreach (var v in biblioteca)
        {
            numOpciones++;
        }
        Console.WriteLine("Seleccione un número a reproducir");
        int opcion = 0;
        if (!int.TryParse(Console.ReadLine(), out opcion) || opcion > numOpciones || opcion < 1)
        {
            Console.WriteLine("Opción no válida.");

        }
        else
        {
            for (int i = 0; i < numOpciones; i++)
            {
                if (opcion - 1 == i)
                {
                    biblioteca[i].Reproducir();
                }
            }
        }
    }
}