namespace RestApi.Entidades;

// Lo que ENTRA al iniciar sesión
public record LoginRequest(string Correo, string Password);

// Lo que SALE: el token y los datos públicos del usuario
public record LoginRespuesta(
    string Token,
    DateTime Expira,
    UsuarioDtos Usuario);
// Lo que ENTRA al registrarse un cliente (el rol lo fija la API)
public record RegistroCliente(string Nombre, string Correo, string Password);
