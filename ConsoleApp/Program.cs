using System;
using System.ComponentModel;
using System.Net.Http;

namespace ConsoleApp
{
    internal class Program
    {
        static HttpClient _httpClient = new HttpClient();
        static async Task Main(string[] args)
        {
            Console.WriteLine("Ask FAQ questions..");

            string quest = string.Empty;

            string url = $"https://localhost:7138/Chat/Question?userInput=";

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("Question: ");
                quest = Console.ReadLine()!;
                await InvokeAgentAsync(url+quest);
            }            
        }
        static async Task InvokeAgentAsync(string input)
        {
            HttpResponseMessage response = await _httpClient.GetAsync(input);
            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();

            Console.WriteLine(responseBody);
            Console.WriteLine("");
            Console.WriteLine("==============");
            Console.WriteLine("");
        }
    }
}
