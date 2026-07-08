using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZoneArcade.DAL;
using ZoneArcade.DAL.Models;
using ZoneArcade.DTO;

namespace ZoneArcade.BLL
{
    public class UsersBLL : IUsersBLL
    {
        private readonly IUsersDAL _usersDAL;

        public UsersBLL(IUsersDAL usersDAL)
        {
            _usersDAL = usersDAL;
        }

        public IEnumerable<UserDTO> GetUsers()
        {
            var users = _usersDAL.GetUsers();

            return users.Select(u => new UserDTO
            {
                UserId = u.UserId,
                Username = u.Username,
                Email = u.Email
            });
        }

        public UserDTO GetUserById(int id)
        {
            var user = _usersDAL.GetUserById(id);
            if (user == null) return null;

            return new UserDTO
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email
            };
        }
        //public UserDTO? GetUserByCredentials(string username, string password)
        //{
        //    // 1. Obtén la lista de todos los usuarios desde el DAL
        //    var allUsers = _usersDAL.GetUsers();

        //    // 2. Busca al usuario que coincida con ambos campos (LINQ)
        //    var user = allUsers.FirstOrDefault(u =>
        //        u.Username == username &&
        //        u.Password == password);

        //    return user; // Retorna el usuario si lo encuentra, o null si no
        //}
        public void AddUser(UserDTO userDto)
        {
            if (string.IsNullOrWhiteSpace(userDto.Email))
                throw new ArgumentException("Email is required");

            if (_usersDAL.GetUserByEmail(userDto.Email) != null)
                throw new InvalidOperationException("Email already in use");

            var userEntity = new Users
            {
                Username = userDto.Username,
                Email = userDto.Email,
                Password = userDto.Password,
                FirstName = userDto.FirstName,
                LastName = userDto.LastName,
                Phone = userDto.Phone,
                Address = userDto.Address
            };

            _usersDAL.AddUser(userEntity);
        }
        public void UpdateUser(UserDTO userDto)
        {
            var existingUser = _usersDAL.GetUserById(userDto.UserId);

            if (existingUser != null)
            {
                existingUser.Username = userDto.Username;
                existingUser.Email = userDto.Email;

                _usersDAL.UpdateUser(existingUser);
            }
        }
        public UserDTO GetUserByCredentials(string username, string password)
        {
            var user = _usersDAL.GetUserByCredentials(username, password);

            if (user == null)
                return null;

            return new UserDTO
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email
            };
        }
        public void DeleteUser(int id)
        {
            _usersDAL.DeleteUser(id);
        }
    }
}