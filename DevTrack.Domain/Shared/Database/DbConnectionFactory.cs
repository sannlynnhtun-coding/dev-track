using System.Data;
using Dapper;
using DevTrack.Database.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DevTrack.Domain.Shared.Database;

public sealed class DbConnectionFactory(DevTrackDbContext db)
{
    static DbConnectionFactory()
    {
        SqlMapper.AddTypeHandler(new DateOnlyHandler());
    }

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(db.Database.GetConnectionString());
    }

    private sealed class DateOnlyHandler : SqlMapper.TypeHandler<DateOnly>
    {
        public override DateOnly Parse(object value) => value is DateOnly date
            ? date : DateOnly.FromDateTime((DateTime)value);

        public override void SetValue(IDbDataParameter parameter, DateOnly value)
        {
            parameter.DbType = DbType.Date;
            parameter.Value = value.ToDateTime(TimeOnly.MinValue);
        }
    }
}
