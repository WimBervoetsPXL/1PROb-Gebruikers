using Gebruikers.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Gebruikers.Services
{
    internal class UserManager
    {
        private string _username;
        private string _passwordHash;

        public void Register(string username, string password)
        {
            _username = username;
            _passwordHash = HashPassword(password);
        }

        public bool TryLogin(Login credentials)
        {
            if(credentials.Username.Equals(_username) 
                && HashPassword(credentials.Password).Equals(_passwordHash))
            {
                return true;
            }

            return false;
        }

        private string HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }
}
