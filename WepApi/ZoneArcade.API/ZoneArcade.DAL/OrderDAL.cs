using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZoneArcade.DAL.Models;

namespace ZoneArcade.DAL
{
    public class OrderDAL : IOrderDAL
    {
        private readonly SHOPContext db;

        public OrderDAL()
        {
            this.db = new SHOPContext();
        }


        public void AddOrder(Orders order)
        {
            db.Orders.Add(order);
            db.SaveChanges();
        }

        public List<Orders> GetOrders()
        {
            return db.Orders.ToList();
        }
    }
}