using ServiceConsumer.Models;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace ServiceConsumer
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            HttpClient client = new HttpClient();
            Dept d =  await client.GetFromJsonAsync<Dept>("https://localhost:44384/api/Department/1");
            Console.WriteLine($"ID: {d.id}\nName: {d.name}\nManagerName: {d.managerName}");
        }
    }
}
