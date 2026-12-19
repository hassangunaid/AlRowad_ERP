using System.Threading.Tasks;

namespace AlRowad_ERP.Infrastructure.Database
{
    public static class DatabasePatcher
    {
        public static Task EnsureSchemaIntegrityAsync()
        {
            return SchemaMigrationRunner.ApplyPendingMigrationsAsync();
        }
    }
}