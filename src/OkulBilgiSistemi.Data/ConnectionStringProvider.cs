using System.Configuration;
using System.Data.Entity.Core.EntityClient;

namespace OkulBilgiSistemi.Data
{
    public static class ConnectionStringProvider
    {
        private const string DefaultEntityConnectionString = "metadata=res://*/OkulModel.csdl|res://*/OkulModel.ssdl|res://*/OkulModel.msl;provider=System.Data.SqlClient;provider connection string=\"Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=OkulBilgiSistemiModelFirst;Integrated Security=True;MultipleActiveResultSets=True;App=EntityFramework\"";

        public static string EntityConnectionString
        {
            get
            {
                var connection = ConfigurationManager.ConnectionStrings["OkulEntities"];
                return string.IsNullOrWhiteSpace(connection?.ConnectionString) ? DefaultEntityConnectionString : connection.ConnectionString;
            }
        }

        public static string ProviderConnectionString
        {
            get
            {
                var builder = new EntityConnectionStringBuilder(EntityConnectionString);
                return builder.ProviderConnectionString;
            }
        }
    }
}
