using Amazon.SQS;
using DotNetEnv;
using Worker;
using WorkerService;

var builder = Host.CreateApplicationBuilder(args);

Env.Load();

builder.Services.AddSingleton<IAmazonSQS>(x =>
{
    return new AmazonSQSClient(
        Environment.GetEnvironmentVariable("AWS_ACCESS_KEY_ID"),
        Environment.GetEnvironmentVariable("AWS_SECRET_ACCESS_KEY"),
        new AmazonSQSConfig
        {
            RegionEndpoint = Amazon.RegionEndpoint.GetBySystemName(
                builder.Configuration["AWS:Region"]
            )
        }
    );
});

builder.Services.AddSingleton<SecretManagerService>();
builder.Services.AddScoped<VotoRepository>();
builder.Services.AddHostedService<VotosWorker>();

builder.Services.AddSingleton<DbConfig>(c => 
{
    var secretService = c.GetRequiredService<SecretManagerService>();
    var secretName = builder.Configuration["AWS:SecretConnectionString"];

    var secret = secretService.GetSecret<SecretConnectionString>(secretName).Result;
    return new DbConfig { ConnectionString = secret.connectionStringVotosBBB };
});

builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
builder.Logging.AddConsole();

var host = builder.Build();
host.Run();
