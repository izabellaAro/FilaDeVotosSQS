using Amazon.SQS;
using Amazon.SQS.Model;
using System.Text.Json;
using WorkerService;

namespace Worker;

public class VotosWorker : BackgroundService
{
    private readonly IAmazonSQS _sqs;
    private readonly string _queueUrl;
    private readonly ILogger<VotosWorker> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    public VotosWorker(IAmazonSQS sqs, ILogger<VotosWorker> logger, IConfiguration configuration, 
        IServiceScopeFactory scopeFactory)
    {
        _sqs = sqs;
        _logger = logger;
        _scopeFactory = scopeFactory;
        _queueUrl = configuration.GetValue<string>("AWS:VotosBBBSqsUrl") ?? 
            throw new ArgumentNullException("VotosBBBSqsUrl não encontrada");
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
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

                    using var scope = _scopeFactory.CreateScope();
                    var repository = scope.ServiceProvider.GetRequiredService<VotoRepository>();
                    await repository.SalvarVotoAsync(voto.ParticipanteId);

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
}