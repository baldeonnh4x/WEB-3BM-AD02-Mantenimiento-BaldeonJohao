namespace MantenimientoVehiculos.Models
{
    public class Mantenimiento
    {
        public int Id { get; set; }
        public int IdVehiculo { get; set; }
        public int IdTipoMantenimiento { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }
        public int Kilometraje { get; set; }
        public string Estado { get; set; } = "Pendiente";
        public string? Observaciones { get; set; }

        // Propiedades para mostrar en el listado
        public string? PlacaVehiculo { get; set; }
        public string? NombreTipoMantenimiento { get; set; }
    }
}