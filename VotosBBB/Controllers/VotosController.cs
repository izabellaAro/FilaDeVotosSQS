using Amazon.SQS;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace VotosBBB.Controllers;

[Route("api/[controller]")]
[ApiController]
public class VotosController : ControllerBase
{
    private readonly IAmazonSQS _sqs;
    private readonly string _queueUrl;

    public VotosController(IAmazonSQS sqs, IConfiguration configuration)
    {
        _sqs = sqs;
        _queueUrl = configuration.GetValue<string>("AWS:VotosBBBSqsUrl") ?? 
            throw new ArgumentNullException("VotosBBBSqsUrl não encontrada");
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] VotoRequest request)
    {
        var messageBody = JsonSerializer.Serialize(request);
        await _sqs.SendMessageAsync(_queueUrl, messageBody);
        return Accepted(new { message = "Voto enviado com sucesso!" });
    }
}

public record VotoRequest(int ParticipanteId);