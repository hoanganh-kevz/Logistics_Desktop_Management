using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

internal static class SqlParameterPrecisionExtensions
{
    public static SqlParameter SetPrecisionScale(this SqlParameter parameter, byte precision, byte scale)
    {
        parameter.Precision = precision;
        parameter.Scale = scale;
        return parameter;
    }
}
