using System.Data.Entity;
using OkulBilgiSistemi.Data.Models;

namespace OkulBilgiSistemi.Data
{
    public partial class OkulContext : DbContext
    {
        static OkulContext()
        {
            Database.SetInitializer<OkulContext>(null);
            var providerType = EfSqlProviderRegistration.ProviderType;
        }

        public OkulContext()
            : base(ConnectionStringProvider.EntityConnectionString)
        {
            Configuration.LazyLoadingEnabled = true;
            Configuration.ProxyCreationEnabled = true;
        }

        public virtual DbSet<Faculty> Faculties { get; set; }
        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<Student> Students { get; set; }
    }
}
