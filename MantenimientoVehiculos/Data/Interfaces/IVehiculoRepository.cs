using MantenimientoVehiculos.Models; // <-- Cambiado

namespace MantenimientoVehiculos.Data.Interfaces;

public interface IVehiculoRepository
{
    List<Vehiculo> ObtenerTodos();
    Vehiculo? ObtenerPorId(int id);
    bool Existe(int id);
}