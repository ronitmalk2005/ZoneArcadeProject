using System;
using System.Collections.Generic;
using ZoneArcade.DAL;
using ZoneArcade.DAL.Models;
using ZoneArcade.DTO;

namespace ZoneArcade.BLL
{
    public class OrderBLL : IOrderBLL
    {
        private readonly IOrderDAL _orderDAL;

        public OrderBLL(IOrderDAL orderDAL)
        {
            _orderDAL = orderDAL;
        }

        public void AddOrder(OrderDTO orderDto)
        {
            var orderEntity = new Orders
            {
                UserId = orderDto.UserId,
                TotalAmount = orderDto.TotalAmount,
                OrderDate = orderDto.OrderDate
            };

            _orderDAL.AddOrder(orderEntity);
        }

        public List<OrderDTO> GetOrders()
        {
            var ordersEntity = _orderDAL.GetOrders();

            var ordersDtoList = new List<OrderDTO>();

            foreach (var entity in ordersEntity)
            {
                var dto = new OrderDTO();

                dto.OrderId = entity.OrderId; 

                dto.UserId =(int) entity.UserId;
                dto.TotalAmount = entity.TotalAmount;
                dto.OrderDate = entity.OrderDate;

                ordersDtoList.Add(dto);
            }

            return ordersDtoList;
        }
    }
}