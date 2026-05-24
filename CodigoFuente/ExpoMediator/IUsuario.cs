// ─────────────────────────────────────────
//  INTERFAZ COLEGA (Usuario)
//  Define el contrato que debe cumplir
//  cualquier usuario concreto (ej: Usuario)
// ─────────────────────────────────────────
public interface IUsuario
{
    string Nombre { get; }
    void RecibirMensaje(string mensaje, string remitente);
}