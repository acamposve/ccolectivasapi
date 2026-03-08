using System;
using System.Collections.Generic;
using System.Text;

namespace ccolectivasapi.application.Interfaces
{
    public interface IPasswordHasher
    {
        bool Verify(string password, string passwordHash);
    }
}
