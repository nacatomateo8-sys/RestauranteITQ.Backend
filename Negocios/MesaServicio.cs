namespace RestApi.Negocio;

using Restaurante.Datos;
using Restaurante.Entidades;

public class MesaServicio(IMesaRepositorio repo)
{
    private static readonly string[] EstadosValidos = ["Libre", "Ocupada", "Reservada"];
    public Task<List<Mesa>> ListarAsync() =>
        repo.ObtenerTodasAsync();

    public Task<List<MesaDisponibilidadDto>> DisponibilidadAsync() =>
        repo.ObtenerDisponibilidadAsync();

    public async Task<Mesa> ObtenerAsync(int id) =>
        await repo.ObtenerPorIdAsync(id)
        ?? throw new KeyNotFoundException(
               $"No existe la mesa {id}.");

    public async Task<int> CrearAsync(Mesa m)
    {
        if (string.IsNullOrWhiteSpace(m.CodigoQR))
            m.CodigoQR = $"MESA-{m.Numero:D3}";
        if (string.IsNullOrWhiteSpace(m.Estado))
            m.Estado = "Libre";
        await ValidarAsync(m);
        return await repo.AgregarAsync(m);
    }

    public async Task ActualizarAsync(Mesa m)
    {
        await ValidarAsync(m);
        if (!await repo.ActualizarAsync(m))
            throw new KeyNotFoundException(
                $"No existe la mesa {m.Id}.");
    }

    public async Task EliminarAsync(int id)
    {
        if (await repo.TienePedidosAsync(id))
            throw new InvalidOperationException(
                $"La mesa {id} tiene pedidos.");

        if (!await repo.EliminarAsync(id))
            throw new KeyNotFoundException(
                $"No existe la mesa {id}.");
    }

    private async Task ValidarAsync(Mesa m)
    {
        if (m.Numero <= 0) throw new ArgumentException(
            "El número de mesa debe ser mayor a 0.");
        if (m.Capacidad is < 1 or > 20) throw new ArgumentException(
            "La capacidad va de 1 a 20 personas.");
        m.CodigoQR = (m.CodigoQR ?? "").Trim();
        if (m.CodigoQR.Length > 100) throw new ArgumentException(
            "El código QR no puede superar los 100 caracteres.");
        m.Estado = (m.Estado ?? "").Trim();
        if (m.Estado.Length > 20) throw new ArgumentException(
            "El estado no puede superar los 20 caracteres.");
        if (!string.IsNullOrEmpty(m.Estado))
        {
            var estadoValido = EstadosValidos.FirstOrDefault(
                e => e.Equals(m.Estado, StringComparison.OrdinalIgnoreCase));
            if (estadoValido is null) throw new ArgumentException(
                "El estado debe ser Libre, Ocupada o Reservada.");
            m.Estado = estadoValido;
        }
        if (await repo.ExisteNumeroAsync(m.Numero, m.Id))
            throw new InvalidOperationException(
                $"Ya existe la mesa {m.Numero}.");
    }
}
