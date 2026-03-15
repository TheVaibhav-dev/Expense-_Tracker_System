using System;
using System.Collections.Generic;
using System.Text;
using BCrypt.Net;
namespace ExpenseTracker.Application.Security
{
    public static class PasswordHasher
    {
        public static string Hash(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }
        public static bool Verify(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
    }
}
