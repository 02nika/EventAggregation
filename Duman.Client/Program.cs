using Coravel;
using Duman.Application.Consumers;
using Duman.Application.Interfaces;
using Duman.Application.Jobs;
using Duman.Application.RabbitMq;
using Duman.Application.Services;
using Duman.Client.Extensions;
using Duman.Domain.Interfaces;
using Duman.Infrastructure.Persistance.Repositories;

var builder = WebApplication.CreateBuilder(args);

Console.WriteLine(builder.Configuration.GetSection("PostgresSQL:ConnectionString").Value);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddRetryPolicy();

builder.Services.AddRabbitConfiguration(builder.Configuration);
builder.Services.AddRabbitMq();

builder.Services.AddSingleton<RabbitMqConnection>();

builder.Services.AddPostgresSql(builder.Configuration);

builder.Services.AddScoped<IPlayerRepository, PlayerRepository>();
builder.Services.AddScoped<IConfigRepository, ConfigRepository>();
builder.Services.AddScoped<IAggregateConsumerService, RewardsConsumerService>();

builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IConfigService, ConfigService>();
builder.Services.AddScoped<IPlayerService, PlayerService>();

builder.Services.AddHostedService<ConfigConsumerInitJob>();

builder.Services.AddEnumSerialization();

builder.Services.AddScheduler();
builder.Services.AddTransient<ConfigProducerJob>();

var app = builder.Build();

await app.CreateDbTables();
app.CreateRewardsScheduler();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();