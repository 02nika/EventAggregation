using System.Text.Json;
using Duman.Domain.Constants;
using Duman.Domain.Entities;
using Duman.Infrastructure.Persistance.Context;

namespace Duman.Infrastructure.Seeders;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (!context.Players.Any())
        {
            context.Players.AddRange(
                new Player
                {
                    GlobalId = Guid.NewGuid(),
                    Name = "Player768",
                    Amount = 10000,
                    Country = Counties.Ge
                },
                new Player
                {
                    GlobalId = Guid.NewGuid(),
                    Name = "Player777",
                    Amount = 2500,
                    Country = Counties.Us
                },
                new Player
                {
                    GlobalId = Guid.NewGuid(),
                    Name = "Player123",
                    Amount = 5400,
                    Country = Counties.Gr
                },
                new Player
                {
                    GlobalId = Guid.NewGuid(),
                    Name = "LuckyStacker",
                    Amount = 7250,
                    Country = Counties.Ge
                },
                new Player
                {
                    GlobalId = Guid.NewGuid(),
                    Name = "AceHighRoller",
                    Amount = 15200,
                    Country = Counties.Us
                },
                new Player
                {
                    GlobalId = Guid.NewGuid(),
                    Name = "SpinAndWin",
                    Amount = 300,
                    Country = Counties.Gr
                },
                new Player
                {
                    GlobalId = Guid.NewGuid(),
                    Name = "ChipChaser",
                    Amount = 12200,
                    Country = Counties.Ru
                },
                new Player
                {
                    GlobalId = Guid.NewGuid(),
                    Name = "AllInBandit",
                    Amount = 50200,
                    Country = Counties.Uk
                },
                new Player
                {
                    GlobalId = Guid.NewGuid(),
                    Name = "DoubleOrNothing",
                    Amount = 8250,
                    Country = Counties.Ru
                },
                new Player
                {
                    GlobalId = Guid.NewGuid(),
                    Name = "HighStakesHero",
                    Amount = 42300,
                    Country = Counties.Uk
                }
            );
        }

        if (!context.Configs.Any())
        {
            context.Configs.AddRange(
                new Config
                {
                    ProviderService = "Duman",
                    SubscriberService = "Duman",
                    Owner = "Duman",
                    SubscriberKey = Guid.NewGuid(),
                    EventType = "Bet",
                    Filters = JsonDocument.Parse(
                        "[\n  {\n    \"Field\": \"country\",\n    \"Op\": \"eq\",\n    \"Value\": \"Ge\"\n  },\n  {\n    \"Field\": \"amount\",\n    \"Op\": \"gt\",\n    \"Value\": \"50\"\n  }\n]"),
                    Rule = JsonDocument.Parse("{\n  \"Threshold\": 50,\n  \"PointsPerThreshold\": 2\n}")
                },
                new Config
                {
                    ProviderService = "Duman",
                    SubscriberService = "Duman",
                    Owner = "Duman",
                    SubscriberKey = Guid.NewGuid(),
                    EventType = "Deposit",
                    Filters = JsonDocument.Parse(
                        "[\n  {\n    \"Field\": \"country\",\n    \"Op\": \"neq\",\n    \"Value\": \"Ru\"\n  },\n  {\n    \"Field\": \"amount\",\n    \"Op\": \"gt\",\n    \"Value\": \"30\"\n  }\n]"),
                    Rule = JsonDocument.Parse("{\n  \"Threshold\": 40,\n  \"PointsPerThreshold\": 2\n}")
                },
                new Config
                {
                    ProviderService = "Duman",
                    SubscriberService = "Asya",
                    Owner = "Asya",
                    SubscriberKey = Guid.NewGuid(),
                    EventType = "Deposit",
                    Filters = JsonDocument.Parse(
                        "[{\"Op\": \"neq\", \"Field\": \"country\", \"Value\": \"Ru\"}, {\"Op\": \"neq\", \"Field\": \"country\", \"Value\": \"Ge\"}]"),
                    Rule = JsonDocument.Parse("{\n  \"Threshold\": 150,\n  \"PointsPerThreshold\": 50\n}")
                },
                new Config
                {
                    ProviderService = "Duman",
                    SubscriberService = "Asya",
                    Owner = "Asya",
                    SubscriberKey = Guid.NewGuid(),
                    EventType = "Bet",
                    Filters = JsonDocument.Parse(
                        "[{\"Op\": \"neq\", \"Field\": \"country\", \"Value\": \"Ru\"}, {\"Op\": \"neq\", \"Field\": \"country\", \"Value\": \"Ge\"}]"),
                    Rule = JsonDocument.Parse("{\n  \"Threshold\": 200,\n  \"PointsPerThreshold\": 10\n}")
                },
                new Config
                {
                    ProviderService = "Duman",
                    SubscriberService = "Seka",
                    Owner = "Seka",
                    SubscriberKey = Guid.NewGuid(),
                    EventType = "Deposit",
                    Filters = JsonDocument.Parse(
                        "[{\"Op\": \"neq\", \"Field\": \"country\", \"Value\": \"Ru\"}, {\"Op\": \"neq\", \"Field\": \"country\", \"Value\": \"Ge\"}]"),
                    Rule = JsonDocument.Parse("{\n  \"Threshold\": 100,\n  \"PointsPerThreshold\": 20\n}")
                },
                new Config
                {
                    ProviderService = "Duman",
                    SubscriberService = "Seka",
                    Owner = "Seka",
                    SubscriberKey = Guid.NewGuid(),
                    EventType = "Bet",
                    Filters = JsonDocument.Parse(
                        "[{\"Op\": \"neq\", \"Field\": \"country\", \"Value\": \"Ru\"}, {\"Op\": \"neq\", \"Field\": \"country\", \"Value\": \"Ge\"}]"),
                    Rule = JsonDocument.Parse("{\n  \"Threshold\": 300,\n  \"PointsPerThreshold\": 20\n}")
                }
            );
        }

        await context.SaveChangesAsync();
    }
}