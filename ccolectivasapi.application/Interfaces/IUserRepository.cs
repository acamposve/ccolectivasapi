using ccolectivasapi.domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace ccolectivasapi.application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username); 
        Task<Guid> CreateAsync(User usuario);
    }
}
