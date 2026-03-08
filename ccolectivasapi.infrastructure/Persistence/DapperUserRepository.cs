using ccolectivasapi.application.Interfaces;
using ccolectivasapi.domain;
using Dapper;
using System.Data;

namespace ccolectivasapi.infrastructure.Persistence
{
    public class DapperUserRepository : IUserRepository
    {
        private readonly IDbConnection _connection;

        public DapperUserRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            var sql = @"SELECT 
                        Id,
                        Username,
                        Email,
                        PasswordHash,
                        IsSuperAdmin,
                        EmpresaId,
                        ExpirationDate,
                        IsActive
                    FROM usuarios
                    WHERE Username = @Username";

            return await _connection.QueryFirstOrDefaultAsync<User>(
                sql,
                new { Username = username });
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            var sql = @"SELECT 
                        Id,
                        Username,
                        Email,
                        PasswordHash,
                        IsSuperAdmin,
                        EmpresaId,
                        ExpirationDate,
                        IsActive
                    FROM Users
                    WHERE Id = @Id";

            return await _connection.QueryFirstOrDefaultAsync<User>(
                sql,
                new { Id = id });
        }

        public async Task<Guid> CreateAsync(User user)
        {
            var sql = @"INSERT INTO usuarios
                    (
                        Id,
                        Username,
                        Email,
                        PasswordHash,
                        IsSuperAdmin,
                        EmpresaId,
                        ExpirationDate,
                        IsActive,
                        CreatedAt
                    )
                    VALUES
                    (
                        @Id,
                        @Username,
                        @Email,
                        @PasswordHash,
                        @IsSuperAdmin,
                        @EmpresaId,
                        @ExpirationDate,
                        @IsActive,
                        GETDATE()
                    )";

            await _connection.ExecuteAsync(sql, user); 
            return user.Id;
        }
    }
}
