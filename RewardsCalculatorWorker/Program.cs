using EventAggregation.Domain.Interfaces;
using EventAggregation.Infrastructure.Persistence.Repositories;
using EventAggregation.Infrastructure.Redis.Services;
using RewardsCalculatorWorker;
using RewardsCalculatorWorker.Extensions;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

builder.Services.AddRetryPolicy();

builder.Services.AddScoped<RedisSortedSetService>();
builder.Services.AddScoped<RedisClientProcessService>();

builder.Services.AddRedis(builder.Configuration);

builder.Services.AddWorkerConfiguration(builder.Configuration);

builder.Services.AddRabbitConfiguration(builder.Configuration);

builder.Services.AddRabbitMq();

builder.Services.AddPostgresSql(builder.Configuration);

builder.Services.AddScoped<IConfigRepository, ConfigRepository>();

var host = builder.Build();

host.Run();