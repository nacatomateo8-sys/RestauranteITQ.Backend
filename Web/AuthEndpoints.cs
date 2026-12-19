using RestApi.Entidades;
using RestApi.Negocio;
using Restaurante.Entidades;
using System.Security.Claims;

namespace RestApi.Web;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(
        this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/auth");

        // LOGIN: público → 200 con el token, o 401
        g.MapPost("/login", async (LoginRequest r, AuthServicio s) =>
            await s.LoginAsync(r) is { } res
                ? Results.Ok(res)
                : Results.Unauthorized());

        // REGISTRO: solo el administrador crea cuentas del personal
        g.MapPost("/registro", (RegistroUsuario r, UsuarioServicio s) =>
            Respuestas.Manejar(async () =>
            {
                var u = await s.RegistrarAsync(r);
                return Results.Created($"/usuarios/{u.Id}", u);
            }))
         .RequireAuthorization("SoloAdmin");

        // REGISTRO DE CLIENTES: público → 201 con el token. El rol siempre es Cliente.
        g.MapPost("/registro-cliente", (RegistroCliente r, UsuarioServicio u, AuthServicio a) =>
            Respuestas.Manejar(async () =>
            {
                await u.RegistrarAsync(new RegistroUsuario(r.Nombre, r.Correo, r.Password, Roles.Cliente));
                var sesion = await a.LoginAsync(new LoginRequest(r.Correo, r.Password));
                return Results.Created("/auth/yo", sesion);
            }))
         .AllowAnonymous();

        // YO: ¿quién soy según mi token?
        g.MapGet("/yo", (ClaimsPrincipal user) => Results.Ok(new
        {
            id = user.FindFirstValue("sub"),
            nombre = user.Identity?.Name,
            rol = user.FindFirstValue("role")
        }))
         .RequireAuthorization();
    }
}
