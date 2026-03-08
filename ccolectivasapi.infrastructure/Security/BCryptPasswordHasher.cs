using ccolectivasapi.application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ccolectivasapi.infrastructure.Security
{
    public class BCryptPasswordHasher : IPasswordHasher
    {
        public bool Verify(string password, string passwordHash)
        {
            return BCrypt.Net.BCrypt.Verify(password, passwordHash);
        }
    }
}
