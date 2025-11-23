using Dapper;
using Npgsql;
using System.Data;

namespace WorkerService;

public class VotoRepository
{
    private readonly IDbConnection _connection;
    private readonly IConfiguration _configuration;

    public VotoRepository(IConfiguration configuration, DbConfig dbConfig)
    {
        _configuration = configuration;
        _connection = new NpgsqlConnection(dbConfig.ConnectionString);
    }

    public async Task SalvarVotoAsync(int participanteId)
    {
        string sql = "INSERT INTO Votos (ParticipanteId) VALUES (@ParticipanteId);";

        await _connection.ExecuteAsync(sql, new { participanteId });
    }
}