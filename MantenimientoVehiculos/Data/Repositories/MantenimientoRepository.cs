using MantenimientoVehiculos.Data.Interfaces;
using MantenimientoVehiculos.Models;
using Microsoft.Data.SqlClient;

namespace MantenimientoVehiculos.Data.Repositories;

public class MantenimientoRepository : IMantenimientoRepository
{
    private readonly string _connectionString;

    public MantenimientoRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Cadena de conexión no configurada.");
    }

    public List<Mantenimiento> ObtenerTodos()
    {
        var lista = new List<Mantenimiento>();
        using var cn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(@"
            SELECT m.Id, m.IdVehiculo, m.IdTipoMantenimiento, m.Fecha, m.Hora,
                   m.Kilometraje, m.Estado, m.Observaciones,
                   v.Placa, t.Nombre
            FROM Mantenimientos m
            INNER JOIN Vehiculos v ON v.Id = m.IdVehiculo
            INNER JOIN TiposMantenimiento t ON t.Id = m.IdTipoMantenimiento
            ORDER BY m.Fecha DESC, m.Hora DESC", cn);
        cn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(Map(reader));
        }
        return lista;
    }

    public Mantenimiento? ObtenerPorId(int id)
    {
        using var cn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(@"
            SELECT m.Id, m.IdVehiculo, m.IdTipoMantenimiento, m.Fecha, m.Hora,
                   m.Kilometraje, m.Estado, m.Observaciones,
                   v.Placa, t.Nombre
            FROM Mantenimientos m
            INNER JOIN Vehiculos v ON v.Id = m.IdVehiculo
            INNER JOIN TiposMantenimiento t ON t.Id = m.IdTipoMantenimiento
            WHERE m.Id = @Id", cn);
        cmd.Parameters.AddWithValue("@Id", id);
        cn.Open();
        using var reader = cmd.ExecuteReader();
        if (reader.Read()) return Map(reader);
        return null;
    }

    public int Insertar(Mantenimiento m)
    {
        using var cn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(@"
            INSERT INTO Mantenimientos
                (IdVehiculo, IdTipoMantenimiento, Fecha, Hora, Kilometraje, Estado, Observaciones)
            VALUES
                (@IdVehiculo, @IdTipo, @Fecha, @Hora, @Kilometraje, @Estado, @Observaciones);
            SELECT CAST(SCOPE_IDENTITY() AS INT);", cn);
        AddParams(cmd, m);
        cn.Open();
        return (int)cmd.ExecuteScalar();
    }

    public bool Actualizar(Mantenimiento m)
    {
        using var cn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(@"
            UPDATE Mantenimientos SET
                IdVehiculo = @IdVehiculo,
                IdTipoMantenimiento = @IdTipo,
                Fecha = @Fecha,
                Hora = @Hora,
                Kilometraje = @Kilometraje,
                Estado = @Estado,
                Observaciones = @Observaciones
            WHERE Id = @Id", cn);
        cmd.Parameters.AddWithValue("@Id", m.Id);
        AddParams(cmd, m);
        cn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool Eliminar(int id)
    {
        using var cn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("DELETE FROM Mantenimientos WHERE Id = @Id", cn);
        cmd.Parameters.AddWithValue("@Id", id);
        cn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    private static void AddParams(SqlCommand cmd, Mantenimiento m)
    {
        cmd.Parameters.AddWithValue("@IdVehiculo", m.IdVehiculo);
        cmd.Parameters.AddWithValue("@IdTipo", m.IdTipoMantenimiento);
        cmd.Parameters.AddWithValue("@Fecha", m.Fecha);
        cmd.Parameters.AddWithValue("@Hora", m.Hora);
        cmd.Parameters.AddWithValue("@Kilometraje", m.Kilometraje);
        cmd.Parameters.AddWithValue("@Estado", m.Estado);
        cmd.Parameters.AddWithValue("@Observaciones", (object?)m.Observaciones ?? DBNull.Value);
    }

    private static Mantenimiento Map(SqlDataReader r)
    {
        return new Mantenimiento
        {
            Id = r.GetInt32(0),
            IdVehiculo = r.GetInt32(1),
            IdTipoMantenimiento = r.GetInt32(2),
            Fecha = r.GetDateTime(3),
            Hora = r.GetTimeSpan(4),
            Kilometraje = r.GetInt32(5),
            Estado = r.GetString(6),
            Observaciones = r.IsDBNull(7) ? null : r.GetString(7),
            PlacaVehiculo = r.GetString(8),
            NombreTipoMantenimiento = r.GetString(9)
        };
    }
}