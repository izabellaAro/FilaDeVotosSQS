using Amazon.SQS;
using Amazon;
using Worker;
using Amazon.Runtime;

var builder = Host.CreateApplicationBuilder(args);

var awsCredentials = new BasicAWSCredentials("", "");
var awsConfig = new AmazonSQSConfig { RegionEndpoint = RegionEndpoint.USEast2 };

builder.Services.AddSingleton<IAmazonSQS>(new AmazonSQSClient(awsCredentials, awsConfig));

builder.Services.AddHostedService<VotosWorker>();

builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
builder.Logging.AddConsole();

var host = builder.Build();
host.Run();
