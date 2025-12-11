using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace StarWarsAPI.Model
{
    // Corresponde a la respuesta principal de la API de SWAPI para /planets
    public class PlanetListResponse
    {
        [JsonPropertyName("count")]
        public int Count { get; set; }

        [JsonPropertyName("next")]
        public string? Next { get; set; }

        [JsonPropertyName("results")]
        public List<PlanetItem>? Results { get; set; }
    }

    // Representa un planeta individual
    public class PlanetItem
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("url")]
        public string Url { get; set; } = string.Empty;

        [JsonPropertyName("rotation_period")]
        public string RotationPeriod { get; set; } = string.Empty;

        [JsonPropertyName("orbital_period")]
        public string OrbitalPeriod { get; set; } = string.Empty;

        // Propiedad calculada para el ID
        public string Id
        {
            get
            {
                if (string.IsNullOrEmpty(Url)) return "N/A";
                var partes = Url.TrimEnd('/').Split('/');
                return partes.LastOrDefault() ?? "N/A";
            }
        }

        // Detalles formateados para la vista
        public string DetailsFormatted => $"Rotación: {RotationPeriod}h | Órbita: {OrbitalPeriod} días";

        // Placeholder, ya que SWAPI no proporciona imágenes directas
        public string ImageUrl => "starwars_placeholder.png";

        // Nombre formateado (Capitaliza)
        public string NameFormatted =>
             string.IsNullOrEmpty(Name) ? "" : char.ToUpper(Name[0]) + Name.Substring(1);
    }
}