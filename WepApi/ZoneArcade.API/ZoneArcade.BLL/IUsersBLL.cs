using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZoneArcade.DAL.Models;
using ZoneArcade.DTO;

namespace ZoneArcade.BLL
{
    public interface IUsersBLL
    {
        IEnumerable<UserDTO> GetUsers();
        UserDTO GetUserById(int id);
        void AddUser(UserDTO user);
        void UpdateUser(UserDTO user);
        void DeleteUser(int id);
        UserDTO GetUserByCredentials(string username, string password);
    }
}
