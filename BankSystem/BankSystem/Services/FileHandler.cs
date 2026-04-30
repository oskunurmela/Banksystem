using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using BankSystem.Interfaces;
using BankSystem.Models;

namespace BankSystem.Services
{
    public class FileHandler : IFileHandler
    {
        private static readonly string FilePath = Path.Combine("data", "bank.json");

        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new JsonStringEnumConverter() }
        };

        public void Save(BankData data)
        {
            Directory.CreateDirectory("data");
            File.WriteAllText(FilePath, JsonSerializer.Serialize(data, Options));
        }

        public BankData Load()
        {
            if (!File.Exists(FilePath))
                return new BankData();

            try
            {
                return JsonSerializer.Deserialize<BankData>(File.ReadAllText(FilePath), Options)
                       ?? new BankData();
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Tiedoston lukuvirhe: {ex.Message}");
                return new BankData();
            }
        }
    }
}
