using MantenimientoVehiculos.Data.Interfaces;
using MantenimientoVehiculos.Models;
using MantenimientoVehiculos.Services.Interfaces;

namespace MantenimientoVehiculos.Services.Implementations;

public class MantenimientoService : IMantenimientoService
{
    private static readonly string[] EstadosValidos =
        { "Pendiente", "En Proceso", "Finalizado", "Cancelado" };

    private readonly IMantenimientoRepository _repo;
    private readonly IVehiculoRepository _vehiculos;
    private readonly ITipoMantenimientoRepository _tipos;

    public MantenimientoService(
        IMantenimientoRepository repo,
        IVehiculoRepository vehiculos,
        ITipoMantenimientoRepository tipos)
    {
        _repo = repo;
        _vehiculos = vehiculos;
        _tipos = tipos;
    }

    public List<Mantenimiento> ObtenerTodos() => _repo.ObtenerTodos();
    public Mantenimiento? ObtenerPorId(int id) => _repo.ObtenerPorId(id);
    public List<Vehiculo> ObtenerVehiculos() => _vehiculos.ObtenerTodos();
    public List<TipoMantenimiento> ObtenerTipos() => _tipos.ObtenerTodos();

    public (bool ok, string mensaje) Crear(Mantenimiento m)
    {
        var error = Validar(m);
        if (error != null) return (false, error);
        _repo.Insertar(m);
        return (true, "Mantenimiento registrado correctamente.");
    }

    public (bool ok, string mensaje) Actualizar(Mantenimiento m)
    {
        if (m.Id <= 0) return (false, "Id inválido.");
        var error = Validar(m);
        if (error != null) return (false, error);
        return _repo.Actualizar(m)
            ? (true, "Mantenimiento actualizado correctamente.")
            : (false, "No se encontró el mantenimiento.");
    }

    public (bool ok, string mensaje) Eliminar(int id)
    {
        if (id <= 0) return (false, "Id inválido.");
        return _repo.Eliminar(id)
            ? (true, "Mantenimiento eliminado correctamente.")
            : (false, "No se encontró el mantenimiento.");
    }

    private string? Validar(Mantenimiento m)
    {
        if (!_vehiculos.Existe(m.IdVehiculo))
            return "El vehículo seleccionado no existe.";
        if (!_tipos.Existe(m.IdTipoMantenimiento))
            return "El tipo de mantenimiento seleccionado no existe.";
        if (m.Fecha == default)
            return "La fecha es obligatoria.";
        if (m.Fecha.Date > DateTime.Today)
            return "La fecha no puede ser futura.";
        if (m.Kilometraje < 0)
            return "El kilometraje no puede ser negativo.";
        if (string.IsNullOrWhiteSpace(m.Estado) || !EstadosValidos.Contains(m.Estado))
            return "El estado no es válido.";
        if (m.Observaciones is { Length: > 500 })
            return "Las observaciones no pueden superar 500 caracteres.";
        return null;
    }
}