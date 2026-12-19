// Negocio/UsuarioServicio.cs
using RestApi.Datos;
using RestApi.Entidades;
using Restaurante.Entidades;

namespace RestApi.Negocio;

public class UsuarioServicio(IUsuarioRepositorio repo)
{
    public async Task<List<UsuarioDtos>> ListarAsync() =>
        (await repo.ListarAsync()).Select(ADto).ToList();

    public async Task<UsuarioDtos> RegistrarAsync(RegistroUsuario r)
    {
        // 1. Validar: cada regla rota es un 400
        var nombre = (r.Nombre ?? "").Trim();
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre es obligatorio.");
        if (nombre.Length > 100)
            throw new ArgumentException("El nombre no puede superar los 100 caracteres.");

        // 2. Normalizar: ANA@itq.ec y ana@itq.ec son el mismo
        var correo = (r.Correo ?? "").Trim().ToLower();
        if (correo.Length > 150)
            throw new ArgumentException("El correo no puede superar los 150 caracteres.");
        if (string.IsNullOrEmpty(correo) ||
            correo.Any(char.IsWhiteSpace) ||
            !System.Net.Mail.MailAddress.TryCreate(correo, out var addr) ||
            addr.Address != correo ||
            !addr.Host.Contains('.'))
            throw new ArgumentException("El correo no es válido.");
        if (string.IsNullOrWhiteSpace(r.Password) || r.Password.Length < 8)
            throw new ArgumentException("La contraseña debe tener al menos 8 caracteres y no puede ser solo espacios.");
        if (!Roles.Todos.Contains(r.Rol) && r.Rol != Roles.Cliente)
            throw new ArgumentException(
                "Rol válido: Administrador, Mesero, Cocina o Cliente.");

        if (await repo.ExisteCorreoAsync(correo))
            throw new InvalidOperationException(
                "Ese correo ya está registrado.");      // 409

        // 3. Cifrar y guardar
        var u = new Usuario
        {
            Nombre = nombre,
            Correo = correo,
            Rol = r.Rol,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(r.Password)
        };
        await repo.AgregarAsync(u);
        return ADto(u);
    }   // fin de RegistrarAsync

    // Convierte la entidad en DTO: el hash se queda aquí
    private static UsuarioDtos ADto(Usuario u) =>
        new(u.Id, u.Nombre, u.Correo, u.Rol);
    }   // fin de UsuarioServicio
