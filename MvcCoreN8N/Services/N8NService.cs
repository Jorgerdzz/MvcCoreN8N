using MvcCoreN8N.Models;
using Newtonsoft.Json;

namespace MvcCoreN8N.Services
{
    public class N8NService
    {
        public async Task<Response> Execute(string web)
        {
            string urlHost = "http://localhost:5678/";
            string request = "webhook-test/probando";

            using (HttpClient cliente = new HttpClient())
            {
                Data data = new Data
                {
                    PaginaWeb = web
                };
                cliente.BaseAddress = new Uri(urlHost);
                var response =
                    await cliente.PostAsJsonAsync(request, data);
                //EXTRAEMOS LOS DATOS DE LA RESPUESTA MAPEANDO
                //CON LA CLASE RESPONSE CON LOS TAGS JsonProperty
                Response datos =
                    await response.Content.ReadAsAsync<Response>();
                return datos;
            }

        }
    }
}
