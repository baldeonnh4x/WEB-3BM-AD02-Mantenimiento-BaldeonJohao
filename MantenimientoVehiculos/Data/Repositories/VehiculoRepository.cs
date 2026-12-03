using MantenimientoVehiculos.Data.Interfaces;
using MantenimientoVehiculos.Models;
using Microsoft.Data.SqlClient;

namespace MantenimientoVehiculos.Data.Repositories;

public class VehiculoRepository : IVehiculoRepository
{
    private readonly string _connectionString;

    public VehiculoRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Cadena de conexión no configurada.");
    }

    public List<Vehiculo> ObtenerTodos()
    {
        var lista = new List<Vehiculo>();
        using var cn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT Id, Placa, Marca, Modelo, Anio, Kilometraje FROM Vehiculos ORDER BY Placa", cn);
        cn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new Vehiculo
            {
                Id = reader.GetInt32(0),
                Placa = reader.GetString(1),
                Marca = reader.GetString(2),
                Modelo = reader.GetString(3),
                Anio = reader.GetInt32(4),
                Kilometraje = reader.GetInt32(5)
            });
        }
        return lista;
    }

    public Vehiculo? ObtenerPorId(int id)
    {
        using var cn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT Id, Placa, Marca, Modelo, Anio, Kilometraje FROM Vehiculos WHERE Id = @Id", cn);
        cmd.Parameters.AddWithValue("@Id", id);
        cn.Open();
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Vehiculo
            {
                Id = reader.GetInt32(0),
                Placa = reader.GetString(1),
                Marca = reader.GetString(2),
                Modelo = reader.GetString(3),
                Anio = reader.GetInt32(4),
                Kilometraje = reader.GetInt32(5)
            };
        }
        return null;
    }

    public bool Existe(int id)
    {
        using var cn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT COUNT(1) FROM Vehiculos WHERE Id = @Id", cn);
        cmd.Parameters.AddWithValue("@Id", id);
        cn.Open();
        return (int)cmd.ExecuteScalar() > 0;
    }
}