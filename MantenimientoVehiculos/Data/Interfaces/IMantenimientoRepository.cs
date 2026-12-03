using MantenimientoVehiculos.Models;

namespace MantenimientoVehiculos.Data.Interfaces;

public interface IMantenimientoRepository
{
    List<Mantenimiento> ObtenerTodos();
    Mantenimiento? ObtenerPorId(int id);
    int Insertar(Mantenimiento m);
    bool Actualizar(Mantenimiento m);
    bool Eliminar(int id);
}