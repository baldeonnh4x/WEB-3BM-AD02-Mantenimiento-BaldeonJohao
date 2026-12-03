using MantenimientoVehiculos.Data.Interfaces;
using MantenimientoVehiculos.Models;
using Microsoft.Data.SqlClient;

namespace MantenimientoVehiculos.Data.Repositories;

public class TipoMantenimientoRepository : ITipoMantenimientoRepository
{
    private readonly string _connectionString;

    public TipoMantenimientoRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Cadena de conexión no configurada.");
    }

    public List<TipoMantenimiento> ObtenerTodos()
    {
        var lista = new List<TipoMantenimiento>();
        using var cn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT Id, Nombre, Descripcion FROM TiposMantenimiento ORDER BY Nombre", cn);
        cn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new TipoMantenimiento
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2)
            });
        }
        return lista;
    }

    public TipoMantenimiento? ObtenerPorId(int id)
    {
        using var cn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT Id, Nombre, Descripcion FROM TiposMantenimiento WHERE Id = @Id", cn);
        cmd.Parameters.AddWithValue("@Id", id);
        cn.Open();
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new TipoMantenimiento
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2)
            };
        }
        return null;
    }

    public bool Existe(int id)
    {
        using var cn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT COUNT(1) FROM TiposMantenimiento WHERE Id = @Id", cn);
        cmd.Parameters.AddWithValue("@Id", id);
        cn.Open();
        return (int)cmd.ExecuteScalar() > 0;
    }
}