using System;
using System.Collections.Generic;
using System.Linq;
using ZoneArcade.DAL.Models;

namespace ZoneArcade.DAL
{
    public class ProductDAL : IProductsDAL
    {
        private readonly SHOPContext _context; 

        public ProductDAL(SHOPContext context)
        {
            _context = context;
        }

        public void AddProduct(Products product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public void DeleteProduct(int id)
        {
            var product = _context.Products.Find(id);

            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
        }

        public Products GetProductById(int id)
        {
            return _context.Products.FirstOrDefault(p => p.ProductId == id);
        }

        public List<Products> GetProducts()
        {
            return _context.Products.ToList();
        }

        public List<Products> GetProductsByCategory(int categoryId)
        {
            return _context.Products.Where(p => p.CategoryId == categoryId).ToList();
        }

        public bool ProductExists(int id)
        {
            return _context.Products.Any(p => p.ProductId == id);
        }

        public int ProductsInStock(int id)
        {
            var product = GetProductById(id);
            return product != null ? product.StockQuantity : 0;
        }

        public void UpdateProduct(Products product)
        {
            _context.Products.Update(product);
            _context.SaveChanges();
        }

        public void UpdateStock(int id, int quantity)
        {
            var product = GetProductById(id);
            if (product != null)
            {
                product.StockQuantity = quantity;
                _context.SaveChanges();
            }
        }
        public List<Products> GetOutOfStockProducts()
        {
            return _context.Products.Where(p => p.StockQuantity == 0).ToList();
        }
    }
}