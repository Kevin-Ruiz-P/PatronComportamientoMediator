// ─────────────────────────────────────────
//  PROGRAMA PRINCIPAL
//  Crea la sala y los usuarios,
//  y expone el menú interactivo.
// ─────────────────────────────────────────
using System;
using System.Collections.Generic;

class Program
{
    static SalaChat sala = new SalaChat();
    static List<Usuario> usuarios = new List<Usuario>();

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("╔══════════════════════════════════════════╗");
        Console.WriteLine("║  Patrón Mediador — Chat en Consola (C#) ║");
        Console.WriteLine("╚══════════════════════════════════════════╝");
        Console.ResetColor();

        MenuPrincipal();
    }

    static void MenuPrincipal()
    {
        bool salir = false;
        while (!salir)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n═══ MENÚ PRINCIPAL ═══");
            Console.ResetColor();
            Console.WriteLine("  1. Agregar usuario");
            Console.WriteLine("  2. Enviar mensaje");
            Console.WriteLine("  3. Ver usuarios conectados");
            Console.WriteLine("  4. Ver historial");
            Console.WriteLine("  5. Salir");
            Console.Write("Elige una opción: ");

            string opcion = Console.ReadLine() ?? "";

            switch (opcion.Trim())
            {
                case "1": AgregarUsuario(); break;
                case "2": EnviarMensaje(); break;
                case "3": VerUsuarios(); break;
                case "4": sala.MostrarHistorial(); break;
                case "5": salir = true; break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Opción inválida.");
                    Console.ResetColor();
                    break;
            }
        }

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("\n¡Hasta luego! La sala se ha cerrado.");
        Console.ResetColor();
    }

    static void AgregarUsuario()
    {
        Console.Write("Nombre del nuevo usuario: ");
        string nombre = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(nombre))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("El nombre no puede estar vacío.");
            Console.ResetColor();
            return;
        }

        foreach (var u in usuarios)
        {
            if (u.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Ya existe un usuario llamado '{nombre}'.");
                Console.ResetColor();
                return;
            }
        }

        usuarios.Add(new Usuario(nombre, sala));
    }

    static void EnviarMensaje()
    {
        if (usuarios.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("No hay usuarios en la sala. Agrega al menos uno.");
            Console.ResetColor();
            return;
        }

        Console.WriteLine("\n── Usuarios disponibles ──");
        for (int i = 0; i < usuarios.Count; i++)
            Console.WriteLine($"  {i + 1}. {usuarios[i].Nombre}");

        Console.Write("¿Quién envía? (número): ");
        string input = Console.ReadLine() ?? "";

        if (!int.TryParse(input, out int idx) || idx < 1 || idx > usuarios.Count)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Selección inválida.");
            Console.ResetColor();
            return;
        }

        Console.Write($"Mensaje de {usuarios[idx - 1].Nombre}: ");
        string mensaje = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(mensaje))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("El mensaje no puede estar vacío.");
            Console.ResetColor();
            return;
        }

        Console.WriteLine();
        usuarios[idx - 1].EnviarMensaje(mensaje);
    }

    static void VerUsuarios()
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("\n── Usuarios en la sala ──");
        Console.ResetColor();

        if (usuarios.Count == 0)
            Console.WriteLine("  (sin usuarios)");
        else
            foreach (var u in usuarios)
                Console.WriteLine($"  • {u.Nombre}");
    }
}