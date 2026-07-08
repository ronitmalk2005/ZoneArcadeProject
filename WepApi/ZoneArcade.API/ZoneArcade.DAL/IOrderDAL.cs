using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZoneArcade.DAL.Models; 

namespace ZoneArcade.DAL
{
    public interface IOrderDAL
    {
        List<Orders> GetOrders();

        void AddOrder(Orders order);
    }
}
