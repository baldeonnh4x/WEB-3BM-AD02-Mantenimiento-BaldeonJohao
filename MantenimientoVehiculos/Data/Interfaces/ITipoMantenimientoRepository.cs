using MantenimientoVehiculos.Models;

namespace MantenimientoVehiculos.Data.Interfaces;

public interface ITipoMantenimientoRepository
{
    List<TipoMantenimiento> ObtenerTodos();
    TipoMantenimiento? ObtenerPorId(int id);
    bool Existe(int id);
}