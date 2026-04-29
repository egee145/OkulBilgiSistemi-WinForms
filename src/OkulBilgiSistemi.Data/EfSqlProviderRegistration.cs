using System;
using System.Data.Entity.SqlServer;

namespace OkulBilgiSistemi.Data
{
    internal static class EfSqlProviderRegistration
    {
        public static readonly Type ProviderType = typeof(SqlProviderServices);
    }
}
