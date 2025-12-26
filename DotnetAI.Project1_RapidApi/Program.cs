using DotnetAI.Project1_RapidApi.ViewModels;
using System.Text.Json;

var client = new HttpClient();
List<ApiSeriesViewModel> series = new List<ApiSeriesViewModel>();
var request = new HttpRequestMessage
{
    Method = HttpMethod.Get,
    RequestUri = new Uri("https://imdb-top-100-movies.p.rapidapi.com/"),
    Headers =
    {
        { "x-rapidapi-key", "41bc10e031msh9ff267937370ccep171aefjsna41a82cb96a4" },
        { "x-rapidapi-host", "imdb-top-100-movies.p.rapidapi.com" },
    },
};
using (var response = await client.SendAsync(request))
{
    response.EnsureSuccessStatusCode();
    var body = await response.Content.ReadAsStringAsync();
    series = JsonSerializer.Deserialize<List<ApiSeriesViewModel>>(body)!;
    foreach (var item in series)
    {
        Console.WriteLine($"{item.rank}. {item.title} ({item.year}) - Rating: {item.rating}");
    }
}

Console.ReadLine();