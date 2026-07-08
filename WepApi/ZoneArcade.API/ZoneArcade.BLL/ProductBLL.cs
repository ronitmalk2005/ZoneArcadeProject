using System;
using System.Collections.Generic;
using System.Linq;
using ZoneArcade.DAL;
using ZoneArcade.DAL.Models;
using ZoneArcade.DTO;

namespace ZoneArcade.BLL
{
    public class ProductBLL : IProductsbll
    {
        private readonly IProductsDAL _productDAL;
        private readonly ICategoryDAL _categoryDAL; 
        public ProductBLL(IProductsDAL productDAL, ICategoryDAL categoryDAL)
        {
            _productDAL = productDAL;
            _categoryDAL = categoryDAL;
        }

        public List<ProductDTO> GetProducts()
        {
            var data = _productDAL.GetProducts();
            return data.Select(p => new ProductDTO
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                CategoryId = (int)(p.CategoryId ?? 0),
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                ImageSrc = p.ImageSrc
            }).ToList();
        }

        public void AddProduct(ProductDTO productDto)
        {
            var category = _categoryDAL.GetCategoryById(productDto.CategoryId);
            if (category == null)
            {
                throw new Exception("the code of the category does not exist");
            }

            var productEntity = new Products
            {
                ProductName = productDto.ProductName,
                CategoryId = productDto.CategoryId,
                Description = productDto.Description,
                Price = productDto.Price,
                StockQuantity = productDto.StockQuantity,
                ImageSrc = productDto.ImageSrc
            };

            _productDAL.AddProduct(productEntity);
        }

        public void DeleteProduct(int id) => _productDAL.DeleteProduct(id);

        public void UpdateProduct(ProductDTO productDto)
        {
            var productEntity = _productDAL.GetProductById(productDto.ProductId);
            if (productEntity != null)
            {
                productEntity.ProductName = productDto.ProductName;
                productEntity.CategoryId = productDto.CategoryId;
                productEntity.Description = productDto.Description;
                productEntity.Price = productDto.Price;
                productEntity.StockQuantity = productDto.StockQuantity;
                productEntity.ImageSrc = productDto.ImageSrc;

                _productDAL.UpdateProduct(productEntity);
            }
        }

        public ProductDTO GetProductById(int id)
        {
            var p = _productDAL.GetProductById(id);
            if (p == null) return null;

            return new ProductDTO
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                CategoryId = (int)(p.CategoryId ?? 0),
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                ImageSrc = p.ImageSrc
            };
        }

        public List<ProductDTO> GetProductsByCategory(int categoryId)
        {
            return _productDAL.GetProductsByCategory(categoryId).Select(p => new ProductDTO
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                CategoryId = (int)(p.CategoryId ?? 0),
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                ImageSrc = p.ImageSrc
            }).ToList();
        }

        public List<ProductDTO> GetOutOfStockProducts()
        {
            return _productDAL.GetOutOfStockProducts().Select(p => new ProductDTO
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                CategoryId = (int)(p.CategoryId ?? 0),
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                ImageSrc = p.ImageSrc
            }).ToList();
        }

        public int ProductsInStock(int id) => _productDAL.ProductsInStock(id);
        public void UpdateStock(int id, int quantity) => _productDAL.UpdateStock(id, quantity);
        public bool ProductExists(int id) => _productDAL.ProductExists(id);
    }
}