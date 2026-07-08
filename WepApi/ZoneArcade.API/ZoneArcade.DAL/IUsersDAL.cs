using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZoneArcade.DAL.Models;

namespace ZoneArcade.DAL
{
    public interface IUsersDAL
    {
        IEnumerable<Users> GetUsers();
        Users GetUserById(int id);
        void AddUser(Users user);
        void UpdateUser(Users user);
        void DeleteUser(int id);
        Users GetUserByCredentials(string username, string password);
        Users GetUserByEmail(string email);
    }
}
