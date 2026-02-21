using System.Text;
using System.Text.Json;
using SpaceNews.api.Models;

namespace SpaceNews.api.Services;

public class AstronomyPictureOfTheDayService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    
    public AstronomyPictureOfTheDayService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<PictureOfTheDayResponse?> GetPictureOfTheDayAsync(PictureOfTheDayRequest request)
    {
        string baseUrl = _configuration["Nasa:BaseUrl"];
        string apiKey = _configuration["Nasa:ApiKey"];
        
        StringBuilder url = new StringBuilder(); 
        url.Append($"{baseUrl}/planetary/apod?api_key={apiKey}");
        
        if (request.Date != null)
        {
            string date = request.Date.Value.ToString("yyyy-MM-dd");
            url.Append($"&date={date}");
        }

        return JsonSerializer.Deserialize<PictureOfTheDayResponse>(
            await _httpClient.GetStringAsync(url.ToString()),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );
    }

    public async Task<byte[]?> GetImageAsync(string url)
    {
        return await _httpClient.GetByteArrayAsync(url);
    }
}