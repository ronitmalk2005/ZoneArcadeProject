using Microsoft.AspNetCore.Mvc;
using ZoneArcade.BLL;
using ZoneArcade.DTO;
using System;
using System.Collections.Generic;

namespace ZoneArcade.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductsbll _productBll;

        public ProductController(IProductsbll productBll)
        {
            _productBll = productBll;
        }

        [HttpGet]
        public ActionResult<List<ProductDTO>> GetAll() => Ok(_productBll.GetProducts());

        [HttpGet("{id}")]
        public ActionResult<ProductDTO> GetById(int id)
        {
            var p = _productBll.GetProductById(id);
            return p != null ? Ok(p) : NotFound();
        }

        [HttpPost]
        public ActionResult Add(ProductDTO product)
        {
            try
            {
                _productBll.AddProduct(product);
                return Ok(new { message = "the product was added successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message }); 
            }
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            _productBll.DeleteProduct(id);
            return Ok();
        }

        [HttpPut]
        public ActionResult Update(ProductDTO product)
        {
            try
            {
                _productBll.UpdateProduct(product);
                return Ok(new { message = "the product was updated successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}