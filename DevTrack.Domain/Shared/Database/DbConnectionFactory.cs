using System.Data;
using Dapper;
using DevTrack.Database.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace DevTrack.Domain.Shared.Database;

public sealed class DbConnectionFactory(DevTrackDbContext db)
{
    static DbConnectionFactory()
    {
        SqlMapper.AddTypeHandler(new DateOnlyHandler());
    }

    public SqliteConnection CreateConnection()
    {
        return new SqliteConnection(db.Database.GetConnectionString());
    }

    private sealed class DateOnlyHandler : SqlMapper.TypeHandler<DateOnly>
    {
        public override DateOnly Parse(object value)
        {
            return value switch
            {
                DateOnly date => date,
                string text => DateOnly.Parse(text, System.Globalization.CultureInfo.InvariantCulture),
                DateTime timestamp => DateOnly.FromDateTime(timestamp),
                _ => throw new InvalidCastException("The query returned an unsupported date value.")
            };
        }

        public override void SetValue(IDbDataParameter parameter, DateOnly value)
        {
            parameter.DbType = DbType.String;
            parameter.Value = value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
