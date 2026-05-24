// ─────────────────────────────────────────
//  COLEGA CONCRETO: Usuario
//  Implementa IUsuario.
//  Solo habla con el mediador, nunca
//  directamente con otro usuario.
// ─────────────────────────────────────────
using System;

public class Usuario : IUsuario
{
    private readonly string _nombre;
    private readonly IMediator _mediador;

    public string Nombre => _nombre;

    public Usuario(string nombre, IMediator mediador)
    {
        _nombre = nombre;
        _mediador = mediador;
        _mediador.RegistrarUsuario(this); // se registra solo al crearse
    }

    // Llamado por el mediador cuando alguien más envía un mensaje
    public void RecibirMensaje(string mensaje, string remitente)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"  [{_nombre} recibe] {remitente}: {mensaje}");
        Console.ResetColor();
    }

    // Delega al mediador, nunca contacta a otro usuario directamente
    public void EnviarMensaje(string mensaje)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"  [{_nombre} envía]: {mensaje}");
        Console.ResetColor();
        _mediador.EnviarMensaje(mensaje, this);
    }
}