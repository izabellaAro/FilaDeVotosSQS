using Amazon.SQS;
using Amazon.SQS.Model;
using Dapper;
using Npgsql;
using System.Text.Json;
using WorkerService;

namespace Worker;

public class VotosWorker : BackgroundService
{
    private readonly IAmazonSQS _sqs;
    private readonly string _queueUrl;
    private readonly ILogger<VotosWorker> _logger;
    private readonly IConfiguration _configuration;
    private readonly IServiceScopeFactory _scopeFactory;
    private string _connectionString;

    public VotosWorker(IAmazonSQS sqs, ILogger<VotosWorker> logger, IConfiguration configuration, 
        IServiceScopeFactory scopeFactory)
    {
        _sqs = sqs;
        _logger = logger;
        _configuration = configuration;
        _scopeFactory = scopeFactory;
        _queueUrl = configuration.GetValue<string>("AWS:VotosBBBSqsUrl") ?? 
            throw new ArgumentNullException("VotosBBBSqsUrl não encontrada");
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _connectionString = await GetSecretConnectionString();

        while (!stoppingToken.IsCancellationRequested)
        {
            var response = await _sqs.ReceiveMessageAsync(new ReceiveMessageRequest
            {
                QueueUrl = _queueUrl,
                MaxNumberOfMessages = 5,
                WaitTimeSeconds = 10
            });

            if (response.Messages == null) continue;

            foreach (var message in response.Messages)
            {
                try
                {
                    var voto = JsonSerializer.Deserialize<VotoRequest>(message.Body);

                    await SalvarVotoAsync(voto);
                    _logger.LogInformation("Voto do participante {participanteId} salvo com sucesso.", voto.ParticipanteId);

                    await _sqs.DeleteMessageAsync(_queueUrl, message.ReceiptHandle);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro ao processar mensagem: {Body}", message.Body);
                }
            }
        }
    }

    private async Task SalvarVotoAsync(VotoRequest voto)
    {
        const string sql = "INSERT INTO Votos (ParticipanteId) VALUES (@ParticipanteId);";

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.ExecuteAsync(sql, new { voto.ParticipanteId });
    }

    async Task<string> GetSecretConnectionString()
    {
        var secretName = _configuration.GetValue<string>("AWS:SecretConnectionString");
        
        using var scope = _scopeFactory.CreateScope();
        var secretService = scope.ServiceProvider.GetRequiredService<SecretManagerService>();
        var secret = await secretService.GetSecret<SecretConnectionString>(secretName);

        return secret.connectionStringVotosBBB;
    }
}

public record VotoRequest(int ParticipanteId);
public record SecretConnectionString(string connectionStringVotosBBB);