namespace RestApi.Negocio;

internal static class HoraEcuador
{
    private static readonly TimeZoneInfo Zona = ObtenerZona();

    public static DateTime Ahora() =>
        DateTime.SpecifyKind(
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Zona),
            DateTimeKind.Unspecified);

    private static TimeZoneInfo ObtenerZona()
    {
        foreach (var id in new[] { "America/Guayaquil", "SA Pacific Standard Time" })
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
            catch (TimeZoneNotFoundException) { }
        }

        return TimeZoneInfo.CreateCustomTimeZone(
            "EC", TimeSpan.FromHours(-5), "Ecuador", "Ecuador");
    }
}
