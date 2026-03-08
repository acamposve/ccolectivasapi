using System;
using System.Collections.Generic;
using System.Text;

namespace ccolectivasapi.application.Features.Auth
{
    public record LoginRequest(string Username, string Password);
}
