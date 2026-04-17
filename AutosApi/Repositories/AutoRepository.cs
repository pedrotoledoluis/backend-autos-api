using System.Data;
using AutosApi.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace AutosApi.Repositories;

public class AutoRepository : IAutoRepository
{
    private readonly string _connectionString;

    public AutoRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Falta la connection string 'DefaultConnection'.");
    }

    private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

    public async Task<IEnumerable<Auto>> GetAllAsync(CancellationToken ct = default)
    {
        const string sql = @"
            SELECT Id, Marca, Modelo, Anio, TipoAuto, CantidadAsientos,
                   Color, Precio, Activo, FechaCreacion
            FROM dbo.Autos
            ORDER BY Id;";

        using var conn = CreateConnection();
        return await conn.QueryAsync<Auto>(new CommandDefinition(sql, cancellationToken: ct));
    }

    public async Task<Auto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT Id, Marca, Modelo, Anio, TipoAuto, CantidadAsientos,
                   Color, Precio, Activo, FechaCreacion
            FROM dbo.Autos
            WHERE Id = @Id;";

        using var conn = CreateConnection();
        return await conn.QuerySingleOrDefaultAsync<Auto>(
            new CommandDefinition(sql, new { Id = id }, cancellationToken: ct));
    }

    public async Task<int> CreateAsync(Auto auto, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO dbo.Autos
                (Marca, Modelo, Anio, TipoAuto, CantidadAsientos, Color, Precio, Activo)
            OUTPUT INSERTED.Id, INSERTED.FechaCreacion
            VALUES
                (@Marca, @Modelo, @Anio, @TipoAuto, @CantidadAsientos, @Color, @Precio, @Activo);";

        using var conn = CreateConnection();
        var inserted = await conn.QuerySingleAsync<(int Id, DateTime FechaCreacion)>(
            new CommandDefinition(sql, auto, cancellationToken: ct));

        auto.Id = inserted.Id;
        auto.FechaCreacion = inserted.FechaCreacion;
        return inserted.Id;
    }

    public async Task<bool> UpdateAsync(Auto auto, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE dbo.Autos SET
                Marca            = @Marca,
                Modelo           = @Modelo,
                Anio             = @Anio,
                TipoAuto         = @TipoAuto,
                CantidadAsientos = @CantidadAsientos,
                Color            = @Color,
                Precio           = @Precio,
                Activo           = @Activo
            WHERE Id = @Id;";

        using var conn = CreateConnection();
        var rows = await conn.ExecuteAsync(new CommandDefinition(sql, auto, cancellationToken: ct));
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM dbo.Autos WHERE Id = @Id;";

        using var conn = CreateConnection();
        var rows = await conn.ExecuteAsync(
            new CommandDefinition(sql, new { Id = id }, cancellationToken: ct));
        return rows > 0;
    }
}
