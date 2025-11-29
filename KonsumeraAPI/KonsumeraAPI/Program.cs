using System.Net.Http.Headers;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace KonsumeraAPI
{
    //Klass som matchar data från GitHub
    public class Repository
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("html_url")]
        public string HtmlUrl { get; set; }

        [JsonPropertyName("homepage")]
        public string Homepage { get; set; }

        [JsonPropertyName("watchers")]
        public int Watchers { get; set; }

        [JsonPropertyName("pushed_at")]
        public DateTime PushedAt { get; set; }
    }

    internal class Program
    {
        static async Task Main(string[] args)
        {
            //Skapa en HttpClient
            using HttpClient client = new HttpClient();

            client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("KonsumeraAPI", "1.0"));

            string url = "https://api.github.com/orgs/dotnet/repos";

            try
            {
                Console.WriteLine("Hämtar data från GitHub...");

                // Gör HTTP request
                var stream = await client.GetStreamAsync(url);

                // Deserialisera JSON-svaret till objekt
                var repositories = await JsonSerializer.DeserializeAsync<List<Repository>>(stream);

                // Skriver ut resultat
                if (repositories != null)
                {
                    foreach (var repo in repositories)
                    {
                        Console.WriteLine($"Namn: {repo.Name}");
                        Console.WriteLine($"Hemsida: {repo.Homepage}");
                        Console.WriteLine($"GitHuB-länk: {repo.HtmlUrl}");
                        Console.WriteLine($"Beskrivning: {repo.Description}");
                        Console.WriteLine($"Antal följare: {repo.Watchers}");
                        Console.WriteLine($"Senast uppdaterad: {repo.PushedAt}");
                        Console.WriteLine();
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ett fel inträffade: {ex.Message}");
            }

            Console.WriteLine($"Tryck på valfri tangent för att avsluta...");
            Console.ReadKey();
        }
    }
}