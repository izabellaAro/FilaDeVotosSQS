using Amazon;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using System.Text.Json;

namespace WorkerService;

public class SecretManagerService
{
    private readonly string _region;
    private readonly IAmazonSecretsManager _client;
    private readonly ILogger<SecretManagerService> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    public SecretManagerService(IConfiguration configuration, ILogger<SecretManagerService> logger)
    {
        _region = configuration.GetValue<string>("AWS:Region")
           ?? throw new ArgumentNullException("Region não encontrada");
        _client = new AmazonSecretsManagerClient(RegionEndpoint.GetBySystemName(_region));
        _logger = logger;
    }

    public async Task<T> GetSecret<T>(string secretName)
    {
        GetSecretValueRequest request = new GetSecretValueRequest
        {
            SecretId = secretName,
            VersionStage = "AWSCURRENT"
        };

        GetSecretValueResponse response;

        try
        {
            response = await _client.GetSecretValueAsync(request);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao acessar secret manager: ");
            throw;
        }

        var secretResponse = response.SecretString;
        var secret = JsonSerializer.Deserialize<T>(secretResponse);

        return secret;
    }
}