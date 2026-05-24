// ─────────────────────────────────────────
//  MEDIADOR CONCRETO: SalaChat
//  Implementa IMediator.
//  Conoce a todos los usuarios y distribuye
//  los mensajes. Los usuarios NO se conocen
//  entre sí, todo pasa por aquí.
// ─────────────────────────────────────────
using System;
using System.Collections.Generic;

public class SalaChat : IMediator
{
    private readonly List<IUsuario> _usuarios = new List<IUsuario>();
    private readonly List<string> _historial = new List<string>();

    public void RegistrarUsuario(IUsuario usuario)
    {
        if (!_usuarios.Contains(usuario))
        {
            _usuarios.Add(usuario);
            string entrada = $"[Sistema] '{usuario.Nombre}' se unió a la sala.";
            _historial.Add(entrada);

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(entrada);
            Console.ResetColor();
        }
    }

    // Recibe el mensaje y lo reenvía a TODOS excepto al remitente.
    // Este es el corazón del patrón Mediador.
    public void EnviarMensaje(string mensaje, IUsuario remitente)
    {
        string registro = $"[{remitente.Nombre}]: {mensaje}";
        _historial.Add(registro);

        foreach (IUsuario usuario in _usuarios)
        {
            if (usuario != remitente)
                usuario.RecibirMensaje(mensaje, remitente.Nombre);
        }
    }

    public void MostrarHistorial()
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("\n══ Historial de la sala ══");

        if (_historial.Count == 0)
            Console.WriteLine("  (sin mensajes aún)");
        else
            foreach (string linea in _historial)
                Console.WriteLine("  " + linea);

        Console.ResetColor();
        Console.WriteLine("══════════════════════════\n");
    }

    public List<string> ObtenerNombresUsuarios()
    {
        var nombres = new List<string>();
        foreach (var u in _usuarios) nombres.Add(u.Nombre);
        return nombres;
    }
}