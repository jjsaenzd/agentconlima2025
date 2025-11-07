using System;
using System.Net.Http;
using System.Text.Json;

namespace AgenteRRHH.Services
{
    public class ClimaService
    {
        private static readonly HttpClient _http = new HttpClient();

        // Demo: usa Open-Meteo anónima (no requiere API key) para Lima
        public string ObtenerClimaActual(string ciudad = "Lima")
        {
            try
            {
                // Coordenadas aproximadas Lima
                var lat = -12.0464;
                var lon = -77.0428;
                var url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current_weather=true";
                var resp = _http.GetStringAsync(url).GetAwaiter().GetResult();
                using var doc = JsonDocument.Parse(resp);
                var root = doc.RootElement;
                if (root.TryGetProperty("current_weather", out var cw))
                {
                    var temp = cw.GetProperty("temperature").GetDouble();
                    var wind = cw.GetProperty("windspeed").GetDouble();
                    return $"Temp {temp}°C, Viento {wind} km/h";
                }
                return "Sin datos de clima.";
            }
            catch (Exception ex)
            {
                return $"Error al consultar clima: {ex.Message}";
            }
        }
    }
}