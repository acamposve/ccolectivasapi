using ccolectivasapi.domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace ccolectivasapi.application.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user);
    }
}
