using System;
using System.Collections.Generic;
using System.Text;

namespace ccolectivasapi.domain
{
    public class Empresa
    {
        public Guid EmpresaId { get; set; }
        public int CodigoEmpresa { get; set; }
        public string NombreEmpresa { get; set; } = string.Empty;
        public string EmailEmpresa { get; set; } = string.Empty;
        public string RifEmpresa { get; set; } = string.Empty;
    }
}
