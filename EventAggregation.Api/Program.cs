using EventAggregation.Api.Extensions;
using EventAggregation.Application.Consumers;
using EventAggregation.Domain.Interfaces;
using EventAggregation.Infrastructure.Mongo.Repository;
using EventAggregation.Infrastructure.Persistence.Repositories;
using EventAggregation.Infrastructure.RabbitMq;
using EventAggregation.Infrastructure.Redis.Services;

var builder = WebApplication.CreateBuilder(args);

Console.WriteLine(builder.Configuration.GetSection("PostgresSQL:ConnectionString").Value);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddRetryPolicy();
builder.Services.AddRabbitConfiguration(builder.Configuration);
builder.Services.AddRabbitMq();

builder.Services.AddSingleton<RabbitMqConnection>();

builder.Services.AddHostedService<ClientConsumer>();
builder.Services.AddHostedService<ClientLogConsumer>();
builder.Services.AddHostedService<ConfigConsumer>();
builder.Services.AddHostedService<ConfigLogConsumer>();

builder.Services.AddMongoConfiguration(builder.Configuration);
builder.Services.AddMongoDb();
builder.Services.DIMongoDb();

builder.Services.AddScoped<IMongoEventRepository, ClientMongoEventRepository>();
builder.Services.AddScoped<IConfigEventRepository, ConfigEventEventRepository>();

builder.Services.AddRedis(builder.Configuration);

builder.Services.AddSingleton<RedisSortedSetService>();
builder.Services.AddSingleton<RedisClientProcessService>();

builder.Services.AddSingleton<RabbitMqConnection>();

builder.Services.AddScoped<IConfigRepository, ConfigRepository>();

builder.Services.AddPostgresSql(builder.Configuration);

var app = builder.Build();

await app.CreateDbTables();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();