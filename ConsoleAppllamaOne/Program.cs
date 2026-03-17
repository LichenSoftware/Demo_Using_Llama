using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        using var client = new HttpClient();

        var request = new
        {
            model = "qwen3:8b",
            prompt = "Say Hello in Spanish.",
            stream = false
        };

        var content = new StringContent(
            JsonSerializer.Serialize(request),
            Encoding.UTF8,
            "application/json"
        );

        var response = await client.PostAsync(
            "http://localhost:11434/api/generate",
            content
        );

        var result = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine($"Request failed: {(int)response.StatusCode} {response.ReasonPhrase}");
            Console.WriteLine(result);
            return;
        }

        try
        {
            using var doc = JsonDocument.Parse(result);
            var root = doc.RootElement;

            if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("response", out var responseProp))
            {
                Console.WriteLine(responseProp.GetString());
            }
            else if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("output", out var outputProp))
            {
                // fallback to common alternative key names
                Console.WriteLine(outputProp.GetString());
            }
            else
            {
                Console.WriteLine("Unexpected JSON structure. Full response:");
                Console.WriteLine(result);
            }
        }
        catch (JsonException ex)
        {
            Console.WriteLine("Failed to parse JSON response:");
            Console.WriteLine(ex.Message);
            Console.WriteLine("Raw response:");
            Console.WriteLine(result);
        }
    }
}