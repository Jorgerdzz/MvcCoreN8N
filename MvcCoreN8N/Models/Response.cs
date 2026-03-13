using Newtonsoft.Json;

namespace MvcCoreN8N.Models
{
    public class Response
    {
        [JsonProperty("comas")]
        public string DatosBruto { get; set; }
        [JsonProperty("imagenes")]
        public List<string> Imagenes { get; set; }
    }
}
