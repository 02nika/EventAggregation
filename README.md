# ⚡ Event Aggregation Microservices

A **microservice-based architecture** where multiple **Client Services** emit player events, and a central **Aggregation Service** consumes, processes, and aggregates them.  

---

## 📑 Table of Contents
1. [Introduction](#introduction)  
2. [Architecture Overview](#architecture-overview)  
3. [Setup And Installation](#setup-and-installation)  
4. [Running with Docker](#running-with-docker)  
5. [Client Services](#client-services)  
6. [Aggregation Service](#aggregation-service)  
7. [Aggregation Background Worker](#aggregation-background-worker)
8. [Architecture diagram](#architecture-diagram)
9. [Client Full flow demonstration](#client-full-flow-demonstration)

---

## Introduction
This project demonstrates a microservice setup using **.NET 8**, **RabbitMQ**, **Redis**, and **MongoDB**.  
It simulates multiple clients producing events which are aggregated by a central service.

---

## Architecture Overview
- **Client Services** – Generate players/configurations and emit events to RabbitMQ.
  
- **RabbitMQ** – Message broker between services and workers.
  
- **Aggregation Service** – Consumes events, stores balances, saves configs, logs history.

- **Aggregation Background workers** – Processes rules and calculates rewards.
  
- **Redis** – Stores player balances & config mappings.

- **PostgreSQL** – Stores client configurations.

- **MongoDB** – Stores event logs & history.

---

## Architecture diagram

<img width="1065" height="411" alt="d drawio" src="https://github.com/user-attachments/assets/04e83ddc-a552-49bb-8e28-bdfd50c1378f" />


## Setup And Installation
1. Clone the repository:
   ```bash
   git clone https://github.com/02nika/EventAggregation.git

   cd EventAggregation

2. Run docker compose:
   ```bash
   docker compose up -d
3. Open Swaggers:

   http://localhost:8080/swagger/index.html
   
   http://localhost:8090/swagger/index.html

4. Some data is already inserted So you can simulate process:

   http://localhost:8090/Simulate/Start?count=10


## Running with Docker

   - **Polly** – I used nuget package Polly because sometimes some services needs retry to connect, in docker.
  
## Client Services

   This project is Web api .Net 8. Using controllers and possible to create differant eventype calls. 
   It has own postgresql db, where is player and configuration information.
   It has consumer to rabbitmq to consume rewards.
   It has producers to rabbitmq to produce events to aggregate service.
   It provides own configurations using rabbit mq to aggregate service.
   

## Aggregation Service

   This project is Web Api .Net 8. It has only one endpoint - HealthCheck. other logic is under the hood.
   It has postgreSql, where is Client Configurations
   It has Redis where is player amounts in sortedSet, and key value set where is relation between players and configs(subkey)
   It has MongoDb to save all the consumer information as Log in mongo.


## Aggregation Background Worker

   This is simple job, which monitoring configurations and redis values. using config rules he can calculate rewards and produce back to client using rabbitmq. it creates queues using prefix subscribeKey


## Client Full flow demonstration

  **Create Player (Client Service)** - client sides creates players
  
    public async Task<Guid> CreateAsync(PlayerDto playerDto)
    {
        var entity = new Player
        {
            Name = playerDto.Name,
            Amount = playerDto.Amount,
            Country = playerDto.Country
        };

        await _playerRepository.AddAsync(entity);
        await _playerRepository.SaveChangesAsync();

        return entity.GlobalId;
    }

  
  **Event Emission (Client Service)** - client side creates event and publishes it through rabbitMq
       
        var eventDto = new EventDto
        {
            EventId = Guid.NewGuid(),
            EventType = nameof(EventTypes.Bet),
            PlayerId = p.GlobalId,
            Amount = dto.Amount,
            SubscriberKey = dto.SubscriberKey,
            OccurredAt = DateTime.Now,
            Meta = new Dictionary<string, string>
            {
                {
                    nameof(FilterKeys.Country).ToLower(), p.Country.ToString()
                },
                {
                    nameof(FilterKeys.Amount).ToLower(), dto.Amount.ToString()
                }
            }
        };

        await _publisher.PublishAsync(_config.Client.Exchange, _config.Client.RoutingKey, eventDto);
  
  **Aggregation (Aggregation Service)** - The Aggregation Service listens to events, aggregates them, and stores results.
    
        consumer.ReceivedAsync += async (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            var dto = JsonSerializer.Deserialize<ClientEvent>(message);
            
            if (!await MessageIsValidAsync(dto)) return;
            
            await _sortedSetRedisService.AddAmountAsync(dto.EventType, dto.PlayerId, dto.Amount);

            await _redisClientProcess.SavePlayerAsync((Guid)dto.SubscriberKey, dto.PlayerId);
        };

  
  **Subscriber Notification** - background worker checks sql db and redis with config rules. if rewards is ready it will be published to rabbitMq

        var configs = await _configRepository.GetAllAsync(stoppingToken);
        
        foreach (var config in configs)
        {
            var ruleDto = config.Rule.Deserialize<RuleDto>();

            if (config.SubscriberKey is null || config.EventType is null || ruleDto is null || ruleDto.Threshold <= 0 ||
                ruleDto.PointsPerThreshold <= 0) continue;
        
            var playerIds = await _redisClientProcess.GetAllAsync((Guid)config.SubscriberKey);
            
            foreach (var playerId in playerIds)
            {
                var score = await _sortedSetRedisService.GetClientAmountAsync(config.EventType, playerId);
            
                var times = CalculateThresholdTimes(score, ruleDto.Threshold);
            
                if (times <= 0) continue;
                
                await DeductScoreAsync(config.EventType, playerId, times * ruleDto.Threshold);
                var rewardDto = CreateReward(playerId, times, ruleDto.PointsPerThreshold);
                
                await PublishRewardAsync(config.SubscriberKey, rewardDto);
            }
        }
    




## Configuration Full flow demonstration

  **Create Configuration (Client Service)** - client sides creates configurations and publishes it through rabbitMq

    public async Task<Guid> CreateAsync(ConfigDto configDto)
    {
        var filterJsonString = JsonSerializer.Serialize(configDto.Filters);
        var ruleJsonString = JsonSerializer.Serialize(configDto.Rule);

        var c = new Domain.Entities.Config
        {
            ProviderService = configDto.ProviderService,
            SubscriberService = configDto.SubscriberService,
            Owner = configDto.Owner,
            SubscriberKey = Guid.NewGuid(),
            EventType = configDto.EventType,
            Filters = JsonDocument.Parse(filterJsonString),
            Rule = JsonDocument.Parse(ruleJsonString)
        };
        
        await _configRepository.AddAsync(c);
        await _configRepository.SaveChangesAsync();

        await _consumerService.CreateConsumerAsync(c, CancellationToken.None);
        
        await _publisher.PublishAsync(_config.Config.Exchange, _config.Config.RoutingKey, c);

        return c.Id;
    }


  **Aggregation (Aggregation Service)** - The Aggregation Service listens to events, aggregates them, and stores results.


      consumer.ReceivedAsync += async (model, ea) =>
      {
          var body = ea.Body.ToArray();
          var message = Encoding.UTF8.GetString(body);

          var config = JsonSerializer.Deserialize<Config>(message);

          await SaveConfigAsync(config, stoppingToken);
      };

      

