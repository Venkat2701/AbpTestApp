using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace AbpTestApp.Data;

/* This is used if database provider does't define
 * IAbpTestAppDbSchemaMigrator implementation.
 */
public class NullAbpTestAppDbSchemaMigrator : IAbpTestAppDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
