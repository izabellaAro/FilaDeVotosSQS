using Amazon.Runtime;
using Amazon;
using Amazon.SQS;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var awsCredentials = new BasicAWSCredentials("", "");
var awsConfig = new AmazonSQSConfig { RegionEndpoint = RegionEndpoint.USEast2 };

builder.Services.AddSingleton<IAmazonSQS>(new AmazonSQSClient(awsCredentials, awsConfig));


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
