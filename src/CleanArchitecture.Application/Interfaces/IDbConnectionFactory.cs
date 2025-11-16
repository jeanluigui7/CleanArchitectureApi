using System.Data;

namespace CleanArchitecture.Application.Interfaces
{
    public interface IDbConnectionFactory { IDbConnection Create(); }
}
