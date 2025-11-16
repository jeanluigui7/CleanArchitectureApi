using CleanArchitecture.Application.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CleanArchitecture.Infrastructure.Data;
public sealed class SqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _cs;
    public SqlConnectionFactory(string cs) => _cs = cs;
    public IDbConnection Create() => new SqlConnection(_cs);
}
