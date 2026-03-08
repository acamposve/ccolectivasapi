using ccolectivasapi.domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace ccolectivasapi.application.Interfaces
{
    public interface IEmpresaRepository
    {
        Task<Guid> CreateAsync(Empresa empresa);
        Task<IEnumerable<Empresa>> GetAllAsync();
        Task<Empresa?> GetByEmpresaIdAsync(Guid empresaId);
    }
}
