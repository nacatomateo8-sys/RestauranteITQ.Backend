using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

using Restaurante.Entidades;
using System.Text;

namespace RestApi.Negocio;

// Fabrica el JWT de un usuario que ya inició sesión
public class TokenServicio(IConfiguration config)
{
    public (string Token, DateTime Expira) Crear(Usuario u)
    {
        var jwt = config.GetSection("Jwt");

        // ¿Hasta cuándo sirve? (480 min = un turno)
        var minutos = jwt.GetValue<int>("MinutosExpiracion");
        if (minutos <= 0)
            minutos = 480;
        var expira = DateTime.UtcNow.AddMinutes(minutos);

        // La clave secreta, convertida en bytes (mínimo 32 bytes para HMAC-SHA256)
        var secret = jwt["Key"]
            ?? throw new InvalidOperationException("Falta la variable Jwt__Key.");
        var keyBytes = Encoding.UTF8.GetBytes(secret);
        if (keyBytes.Length < 32)
            throw new InvalidOperationException("Jwt__Key debe tener al menos 32 bytes.");

        var clave = new SymmetricSecurityKey(keyBytes);
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = jwt["Issuer"],
            Audience = jwt["Audience"],
            Expires = expira,

            // PAYLOAD: lo que el token dice del usuario
            Claims = new Dictionary<string, object>
            {
                ["sub"] = u.Id.ToString(),
                ["name"] = u.Nombre,
                ["email"] = u.Correo,
                ["role"] = u.Rol
            },

            // SIGNATURE: HMAC-SHA256 con la clave secreta
            SigningCredentials = new SigningCredentials(
    clave, SecurityAlgorithms.HmacSha256)
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);
        return (token, expira);
    }   // fin de Crear
}   // fin de TokenServicio