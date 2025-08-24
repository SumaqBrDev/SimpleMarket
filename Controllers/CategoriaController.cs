using SimpleMarket.Data;
using System.Threading.Tasks;

namespace SimpleMarket.Controllers
{
    public class CategoriaController
    {
        private readonly SupabaseDataAccess dataAccess = new SupabaseDataAccess();
        public async Task<string> GetCategoriasAsync()
        {
            return await dataAccess.GetCategoriasAsync();
        }

        public async Task<string> AddCategoriaAsync(string nombre)
        {
            return await dataAccess.AddCategoriaAsync(nombre);
        }

        public async Task<string> UpdateCategoriaAsync(int categoriaId, string nombre)
        {
            return await dataAccess.UpdateCategoriaAsync(categoriaId, nombre);
        }

        public async Task<string> DeleteCategoriaAsync(int categoriaId)
        {
            const string respuesta = await dataAccess.DeleteCategoriaAsync(categoriaId);
            System.Diagnostics.Debug.WriteLine($"DeleteCategoriaAsync Response: {respuesta}");

            return await respuesta;
        }
    }
}
