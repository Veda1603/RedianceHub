using RadianceHub.Models;
using System.Collections.Generic;

namespace RadianceHub.Repositories
{
    public interface IProductRepository
    {
        List<Product> GetAllProducts();

        Product? GetProductById(int id);

        void AddProduct(Product product);

        void UpdateProduct(Product product);

        void DeleteProduct(int id);
    }
}