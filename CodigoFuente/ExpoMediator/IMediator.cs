// ─────────────────────────────────────────
//  INTERFAZ MEDIADOR
//  Define el contrato que debe cumplir
//  cualquier mediador concreto (ej: SalaChat)
// ─────────────────────────────────────────
public interface IMediator
{
    void EnviarMensaje(string mensaje, IUsuario remitente);
    void RegistrarUsuario(IUsuario usuario);
}