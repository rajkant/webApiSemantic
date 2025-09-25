using Microsoft.SemanticKernel;
using System.ComponentModel;

namespace WebApiSemantic.Plugins
{
    public class WebApiPlugin
    {
        private readonly HttpClient _httpClient;

        public WebApiPlugin(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        [KernelFunction, Description("ip address of a given location")]
        [return: Description("ip address")]
        public async Task<string> GetWeatherAsync([Description("name of the location")] string locationName)
        {
            string url = $"http://ip-api.com/json/?fields=61439";

            HttpResponseMessage response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();

            return responseBody;
        }
    }
}
