using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static Dictionary<string, string> diccionario = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        {"time", "tiempo"}, {"person", "persona"}, {"year", "año"}, {"way", "camino/forma"},
        {"day", "día"}, {"thing", "cosa"}, {"man", "hombre"}, {"world", "mundo"}, {"life", "vida"},
        {"hand", "mano"}, {"part", "parte"}, {"child", "niño/a"}, {"eye", "ojo"}, {"woman", "mujer"},
        {"place", "lugar"}, {"work", "trabajo"}, {"week", "semana"}, {"case", "caso"},
        {"point", "punto/tema"}, {"government", "gobierno"}, {"company", "empresa/compañía"},
        {"tiempo", "time"}, {"persona", "person"}, {"año", "year"}, {"camino", "way"}, {"forma", "way"},
        {"día", "day"}, {"cosa", "thing"}, {"hombre", "man"}, {"mundo", "world"}, {"vida", "life"},
        {"mano", "hand"}, {"parte", "part"}, {"niño", "child"}, {"niña", "child"}, {"ojo", "eye"},
        {"mujer", "woman"}, {"lugar", "place"}, {"trabajo", "work"}, {"semana", "week"}, {"caso", "case"},
        {"punto", "point"}, {"tema", "point"}, {"gobierno", "government"}, {"empresa", "company"},
        {"compañía", "company"}
    };

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("==================== MENÚ ====================");
            Console.WriteLine("1. Traducir una frase");
            Console.WriteLine("2. Agregar palabras al diccionario");
            Console.WriteLine("0. Salir");
            Console.WriteLine("\nSeleccione una opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    TraducirFrase();
                    break;
                case "2":
                    AgregarPalabra();
                    break;
                case "0":
                    Console.WriteLine("¡Hasta pronto!");
                    return;
                default:
                    Console.WriteLine("Opción no válida. Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void TraducirFrase()
    {
        Console.Clear();
        Console.WriteLine("=== TRADUCIR FRASE ===");
        Console.WriteLine("Ingrese la frase a traducir:");
        string frase = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(frase))
        {
            Console.WriteLine("No se ingresó ninguna frase.");
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.ReadKey();
            return;
        }

        string[] palabras = frase.Split(' ');
        List<string> traduccion = new List<string>();

        foreach (string palabra in palabras)
        {
            string palabraLimpia = LimpiarPalabra(palabra);
            
            if (diccionario.ContainsKey(palabraLimpia))
            {
                string palabraTraducida = diccionario[palabraLimpia];
                
                // Mantener la capitalización original
                if (char.IsUpper(palabra[0]))
                    palabraTraducida = Capitalizar(palabraTraducida);
                
                traduccion.Add(palabra.Replace(palabraLimpia, palabraTraducida));
            }
            else
            {
                traduccion.Add(palabra);
            }
        }

        Console.WriteLine("\nTraducción:");
        Console.WriteLine(string.Join(" ", traduccion));
        Console.WriteLine("\nPresione cualquier tecla para continuar...");
        Console.ReadKey();
    }

    static string LimpiarPalabra(string palabra)
    {
        // Remover signos de puntuación
        char[] signosPuntuacion = { '.', ',', ';', ':', '!', '?', '"', '\'', '(', ')' };
        return palabra.Trim(signosPuntuacion).ToLower();
    }

    static string Capitalizar(string palabra)
    {
        if (string.IsNullOrEmpty(palabra))
            return palabra;
        
        return char.ToUpper(palabra[0]) + palabra.Substring(1);
    }

    static void AgregarPalabra()
    {
        Console.Clear();
        Console.WriteLine("=== AGREGAR PALABRA ===");
        
        Console.WriteLine("Ingrese la palabra en inglés:");
        string ingles = Console.ReadLine()?.Trim().ToLower();
        
        Console.WriteLine("Ingrese la traducción al español:");
        string español = Console.ReadLine()?.Trim().ToLower();

        if (string.IsNullOrWhiteSpace(ingles) || string.IsNullOrWhiteSpace(español))
        {
            Console.WriteLine("Error: Ambas palabras deben tener contenido.");
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.ReadKey();
            return;
        }

        if (diccionario.ContainsKey(ingles))
        {
            Console.WriteLine($"La palabra '{ingles}' ya existe en el diccionario.");
        }
        else
        {
            diccionario.Add(ingles, español);
            // También agregar la traducción inversa
            diccionario.Add(español, ingles);
            Console.WriteLine($"Palabra '{ingles}' agregada correctamente.");
        }

        Console.WriteLine("Presione cualquier tecla para continuar...");
        Console.ReadKey();
    }
}