using System.Text.Json.Nodes;
using Newtonsoft.Json.Linq;

namespace OpenWeather;

class Program
{
    static void Main(string[] args)
    {
        var client = new HttpClient();
        Console.WriteLine("Please enter City to get weater info");
        string city = Console.ReadLine();
        string URL = $"http://api.openweathermap.org/data/2.5/weather?q={city}&units=imperial&appid=0e421a9ad3535108f88d3681b5332399";

        var weatherConn = client.GetStringAsync(URL).Result;
        // var resQuote = JsonArray.Parse(weatherConn).ToString().Replace('[',' ').Replace(']',' ').Replace('{',' ').Replace('}',' ');
        JObject respFormatted = JObject.Parse(weatherConn);
        var resultWeather = respFormatted["main"];
        Console.WriteLine($"Temperature only is: {resultWeather["temp"]}");
        Console.WriteLine($"{resultWeather}");

    }
}