using MantenimientoVehiculos.Models;

namespace MantenimientoVehiculos.Services.Interfaces;

public interface IMantenimientoService
{
    List<Mantenimiento> ObtenerTodos();
    Mantenimiento? ObtenerPorId(int id);
    (bool ok, string mensaje) Crear(Mantenimiento m);
    (bool ok, string mensaje) Actualizar(Mantenimiento m);
    (bool ok, string mensaje) Eliminar(int id);
    List<Vehiculo> ObtenerVehiculos();
    List<TipoMantenimiento> ObtenerTipos();
}