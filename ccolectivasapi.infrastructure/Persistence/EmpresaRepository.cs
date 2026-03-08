using ccolectivasapi.application.Interfaces;
using ccolectivasapi.domain;
using Dapper;
using System.Data;

namespace ccolectivasapi.infrastructure.Persistence;

public class EmpresaRepository : IEmpresaRepository
{

    private readonly IDbConnection _connection;

    public EmpresaRepository(IDbConnection connection)
    {
        _connection = connection;
    }
    public async Task<Guid> CreateAsync(Empresa empresa)
    {
        empresa.EmpresaId = Guid.NewGuid();

        var sql = @"
        INSERT INTO empresas
        (EmpresaId, codigo_empresa, nombre_empresa, email_empresa, rif_empresa)
        VALUES
        (@EmpresaId, @CodigoEmpresa, @NombreEmpresa, @EmailEmpresa, @RifEmpresa);";

        await _connection.ExecuteAsync(sql, empresa);

        return empresa.EmpresaId;
    }
    public async Task<IEnumerable<Empresa>> GetAllAsync()
    {
        var sql = @"
        SELECT 
            EmpresaId,
            codigo_empresa AS CodigoEmpresa,
            nombre_empresa AS NombreEmpresa,
            email_empresa AS EmailEmpresa,
            rif_empresa AS RifEmpresa
        FROM empresas";

        return await _connection.QueryAsync<Empresa>(sql);
    }

    public async Task<Empresa?> GetByEmpresaIdAsync(Guid empresaId)
    {
        var sql = @"
        SELECT 
            EmpresaId,
            codigo_empresa AS CodigoEmpresa,
            nombre_empresa AS NombreEmpresa,
            email_empresa AS EmailEmpresa,
            rif_empresa AS RifEmpresa
        FROM empresas
        WHERE EmpresaId = @empresaId";

        return await _connection.QueryFirstOrDefaultAsync<Empresa>(sql, new { empresaId });
    }
}
