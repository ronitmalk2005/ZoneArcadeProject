using System.Collections.Generic;
using ZoneArcade.DTO;

namespace ZoneArcade.BLL
{
    public interface IProductsbll
    {
        List<ProductDTO> GetProducts();
        ProductDTO GetProductById(int id);
        List<ProductDTO> GetProductsByCategory(int categoryId);
        List<ProductDTO> GetOutOfStockProducts();
        void AddProduct(ProductDTO productDto);
        void UpdateProduct(ProductDTO productDto);
        void DeleteProduct(int id);
        bool ProductExists(int id);
        int ProductsInStock(int id);
        void UpdateStock(int id, int quantity);
    }
}