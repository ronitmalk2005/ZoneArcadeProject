using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using ZoneArcade.BLL;        
using ZoneArcade.DAL.Models; 
using System.Linq;
using ZoneArcade.DTO;

namespace ZoneArcade.WebApi.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryBLL categoryBLL;

        public CategoryController()
        {
            this.categoryBLL = new CategoryBLL();
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var entities = categoryBLL.GetAllCategories();

            var response = entities.Select(c => new CategoryDTO
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                Products = c.Products.Select(p => new ProductDTO
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Price = p.Price,
                    StockQuantity = p.StockQuantity,
                    CategoryId = p.CategoryId.GetValueOrDefault()
                }).ToList()
            }).ToList();

            return Ok(response);
        }
     
        [HttpGet("{id}")]
        public ActionResult<CategoryDTO> GetById(int id) 
        {
            var category = categoryBLL.GetCategoryById(id);

            if (category == null)
            {
                return NotFound(new { message = "the category does not exist" });
            }

            var categoryDto = new CategoryDTO
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                Products = category.Products?.Select(p => new ProductDTO
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Price = p.Price,
                    StockQuantity = p.StockQuantity,
                    CategoryId = p.CategoryId ?? 0
                }).ToList() ?? new List<ProductDTO>()
            };

            return Ok(categoryDto);
        }

        [HttpPost]
        public ActionResult Create([FromBody] Categories category)
        {
            if (category == null) return BadRequest();

            categoryBLL.addCategory(category);
            return Ok(new { message = "the category was created successfully." });
        }

        [HttpPut]
        public ActionResult Update([FromBody] Categories category)
        {
            if (category == null) return BadRequest();

            categoryBLL.UpdateCategory(category);
            return Ok(new { message = "the category was updated successfully." });
        }

  
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var category = categoryBLL.GetCategoryById(id);

            if (category.Products != null && category.Products.Any())
            {
                return BadRequest(new
                {
                    message = "the category cannot be deleted. This category has associated products. First, delete them or move them to another category."
                });
            }

            categoryBLL.DeleteCategory(id);
            return Ok(new { message = "the category was deleted successfully." });
        }
    }
}
