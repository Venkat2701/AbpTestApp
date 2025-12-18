using System.Threading.Tasks;

namespace AbpTestApp.Data;

public interface IAbpTestAppDbSchemaMigrator
{
    Task MigrateAsync();
}
