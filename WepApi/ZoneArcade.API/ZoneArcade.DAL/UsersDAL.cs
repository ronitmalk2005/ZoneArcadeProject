using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZoneArcade.DAL.Models;

namespace ZoneArcade.DAL
{
    public class UsersDAL : IUsersDAL
    {
        private readonly SHOPContext _context;

        public UsersDAL(SHOPContext context)
        {
            _context = context;
        }

        public IEnumerable<Users> GetUsers()
        {
            return _context.Users.ToList();
        }

        public Users GetUserById(int id)
        {
            return _context.Users.Find(id);
        }
        public Users GetUserByEmail(string email)
        {
            return _context.Users.FirstOrDefault(u => u.Email == email);
        }
       
        public void AddUser(Users user)
        {
            try
            {
                _context.Users.Add(user);
                _context.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                var sqlEx = ex.GetBaseException() as Microsoft.Data.SqlClient.SqlException;
                if (sqlEx != null && (sqlEx.Number == 2627 || sqlEx.Number == 2601))
                    throw new InvalidOperationException("Email already in use", ex);

                throw;
            }
        }

        public void UpdateUser(Users user)
        {
            _context.Users.Update(user);
            _context.SaveChanges();
        }
        public Users GetUserByCredentials(string username, string password)
        {
            return _context.Users.FirstOrDefault(u =>
                u.Username == username &&
                u.Password == password);
        }
        public void DeleteUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
        }

    }
}
