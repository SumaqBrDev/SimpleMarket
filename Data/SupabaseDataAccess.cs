using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Text;
using Newtonsoft.Json;

namespace SimpleMarket.Data
{
    public class SupabaseDataAccess
    {
        private readonly string supabaseUrl = "https://uglqkqkkjgfgxdtgnizg.supabase.co/rest/v1/";
        private readonly string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InVnbHFrcWtramdmZ3hkdGduaXpnIiwicm9sZSI6ImFub24iLCJpYXQiOjE3NTU4ODc3NTMsImV4cCI6MjA3MTQ2Mzc1M30.Pk12L1b0ytAnymVZaDEqoVcUyfeVSN81TUs-l0b4jIU";
        private readonly HttpClient client;

        public SupabaseDataAccess()
        {
            client = new HttpClient();
            client.DefaultRequestHeaders.Add("apikey", apiKey);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        }

        // CRUD Categorias
        public async Task<string> GetCategoriasAsync()
        {
            var response = await client.GetAsync(supabaseUrl + "categorias?select=*");
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> AddCategoriaAsync(string nombre)
        {
            var data = new[] { new { Nombre = nombre } };
            var content = new StringContent(JsonConvert.SerializeObject(data), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(supabaseUrl + "categorias", content);
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> UpdateCategoriaAsync(int categoriaId, string nombre)
        {
            var data = new { Nombre = nombre };
            var content = new StringContent(JsonConvert.SerializeObject(data), Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage(new HttpMethod("PATCH"), supabaseUrl + $"categorias?categoria_id=eq.{categoriaId}") { Content = content };
            var response = await client.SendAsync(request);
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> DeleteCategoriaAsync(int categoriaId)
        {
            var request = new HttpRequestMessage(HttpMethod.Delete, supabaseUrl + $"categorias?categoria_id=eq.{categoriaId}");
            var response = await client.SendAsync(request);
            return await response.Content.ReadAsStringAsync();
        }

        // CRUD Productos
        public async Task<string> GetProductosAsync()
        {
            var response = await client.GetAsync(supabaseUrl + "productos?select=*");
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> AddProductoAsync(string nombre, decimal precio, int categoriaId)
        {
            var data = new[] { new { Nombre = nombre, Precio = precio, CategoriaId = categoriaId } };
            var content = new StringContent(JsonConvert.SerializeObject(data), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(supabaseUrl + "productos", content);
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> UpdateProductoAsync(int productoId, string nombre, decimal precio, int categoriaId)
        {
            var data = new { Nombre = nombre, Precio = precio, CategoriaId = categoriaId };
            var content = new StringContent(JsonConvert.SerializeObject(data), Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage(new HttpMethod("PATCH"), supabaseUrl + $"productos?producto_id=eq.{productoId}") { Content = content };
            var response = await client.SendAsync(request);
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> DeleteProductoAsync(int productoId)
        {
            var request = new HttpRequestMessage(HttpMethod.Delete, supabaseUrl + $"productos?producto_id=eq.{productoId}");
            var response = await client.SendAsync(request);
            return await response.Content.ReadAsStringAsync();
        }
    }
}
