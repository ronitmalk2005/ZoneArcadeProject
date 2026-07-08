using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using ZoneArcade.BLL;
using ZoneArcade.DAL;
using ZoneArcade.DAL.Models;
using ZoneArcade.DTO;

namespace ZoneArcade.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderBLL _orderBLL;

        public OrderController()
        {
            IOrderDAL orderDAL = new OrderDAL();
            this._orderBLL = new OrderBLL(orderDAL);
        }

        [HttpGet]
        public IActionResult GetOrders()
        {
            try
            {
                var orders = _orderBLL.GetOrders();
                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"error trying to get orders: {ex.Message}");
            }
        }

        [HttpPost]
        public IActionResult Create([FromBody] OrderDTO orderDto)
        {
            try
            {
                _orderBLL.AddOrder(orderDto);
                return Ok(new { message = "the order was created successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"error trying to create order: {ex.Message}");
            }
        }
    }
}