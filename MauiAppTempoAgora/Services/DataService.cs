using MauiAppTempoAgora.Models;
using Newtonsoft.Json.Linq;
using Microsoft.Maui.Networking;

namespace MauiAppTempoAgora.Services
{
    public class DataService
    {
        public static async Task<Tempo?> GetPrevisao(string cidade)
        {
            // Verificação de internet (Correto!)
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            {
                throw new Exception("Sem conexão com a internet.");
            }

            Tempo? t = null;

            string chave = "d4d1c27145ba572f9738c622b7ac55e9";
            string url = $"https://api.openweathermap.org/data/2.5/weather?" +
                         $"q={cidade}&units=metric&appid={chave}";

            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage resp = await client.GetAsync(url);

                // Verificação de Cidade Não Encontrada (Correto!)
                if (resp.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return null;
                }

                if (resp.IsSuccessStatusCode)
                {
                    // Seu código original de processamento do JSON (Correto!)
                    string json = await resp.Content.ReadAsStringAsync();
                    var rascunho = JObject.Parse(json);
                    DateTime time = new();
                    DateTime sunrise = time.AddSeconds((double)rascunho["sys"]["sunrise"]).ToLocalTime();
                    DateTime sunset = time.AddSeconds((double)rascunho["sys"]["sunset"]).ToLocalTime();

                    t = new()
                    {
                        lat = (double)rascunho["coord"]["lat"],
                        lon = (double)rascunho["coord"]["lon"],
                        description = (string)rascunho["weather"][0]["description"],
                        main = (string)rascunho["weather"][0]["main"],
                        temp_min = (double)rascunho["main"]["temp_min"],
                        temp_max = (double)rascunho["main"]["temp_max"],
                        visibility = (int)rascunho["visibility"],
                        speed = (double)rascunho["wind"]["speed"],
                        sunrise = sunrise.ToString(),
                        sunset = sunset.ToString(),
                        temp = (double)rascunho["main"]["temp"],
                    };
                }
            }

            return t;
        }
    }
}
