using System;
using System.Collections.Generic;
using System.Text;

namespace ccolectivasapi.domain
{
    public class User
    {
        public Guid Id { get; private set; }
        public string Username { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }

        public bool IsSuperAdmin { get; private set; }
        public Guid? EmpresaId { get; private set; }

        public DateTime? ExpirationDate { get; private set; }
        public bool IsActive { get; private set; }

        // Constructor principal
        public User(
            Guid id,
            string username,
            string email,
            string passwordHash,
            bool isSuperAdmin,
            Guid? empresaId,
            DateTime? expirationDate,
            bool isActive)
        {
            Id = id;
            Username = username;
            Email = email;
            PasswordHash = passwordHash;
            IsSuperAdmin = isSuperAdmin;
            EmpresaId = empresaId;
            ExpirationDate = expirationDate;
            IsActive = isActive;
        }

        // Método de negocio
        public bool IsExpired()
        {
            if (IsSuperAdmin) return false;
            if (ExpirationDate == null) return false;

            return ExpirationDate < DateTime.UtcNow;
        }
        public bool CanLogin()
        {
            if (!IsActive) return false;
            if (IsExpired()) return false;

            return true;
        }
        public static User CreateAdminEmpresa(
    string username,
    string email,
    string passwordHash,
    Guid empresaId)
        {
            return new User(
                Guid.NewGuid(),
                username,
                email,
                passwordHash,
                false,
                empresaId,
                DateTime.UtcNow.AddYears(1),
                true);
        }
    }
}
