using System;
using System.Collections.Generic;
using System.Text;

namespace ccolectivasapi.application.Features.Usuarios
{
    public class CreateAdminEmpresaRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public Guid EmpresaId { get; set; }

      

    }
}
