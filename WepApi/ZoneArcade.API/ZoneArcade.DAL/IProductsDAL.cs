using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZoneArcade.DAL.Models;

namespace ZoneArcade.DAL
{
    public interface IProductsDAL
    {
        List<Products> GetProducts();
        void AddProduct(Products product);
        void DeleteProduct(int id); 
        void UpdateProduct(Products product);
        Products GetProductById(int id);      
        int ProductsInStock(int id);         
        void UpdateStock(int id, int quantity); 
        List<Products> GetProductsByCategory(int categoryId); 
        bool ProductExists(int id);         
        List<Products> GetOutOfStockProducts();

    }
}