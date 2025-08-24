using SimpleMarket.Data;
using System.Threading.Tasks;

namespace SimpleMarket.Controllers
{
    public class ProductoController
    {
        private readonly SupabaseDataAccess dataAccess = new SupabaseDataAccess();
        public async Task<string> GetProductosAsync()
        {
            return await dataAccess.GetProductosAsync();
        }

        public async Task<string> AddProductoAsync(string nombre, decimal precio, int categoriaId)
        {
            return await dataAccess.AddProductoAsync(nombre, precio, categoriaId);
        }

        public async Task<string> UpdateProductoAsync(int productoId, string nombre, decimal precio, int categoriaId)
        {
            return await dataAccess.UpdateProductoAsync(productoId, nombre, precio, categoriaId);
        }

        public async Task<string> DeleteProductoAsync(int productoId)
        {
            return await dataAccess.DeleteProductoAsync(productoId);
        }
    }
}
