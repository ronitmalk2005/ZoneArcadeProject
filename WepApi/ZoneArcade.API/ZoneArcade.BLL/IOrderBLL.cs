using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZoneArcade.DAL.Models;
using ZoneArcade.DTO;

namespace ZoneArcade.BLL
{
    public interface IOrderBLL
    {
        void AddOrder(OrderDTO order);

        List<OrderDTO> GetOrders();
    }
}
