using AbpTestApp.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace AbpTestApp.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(AbpTestAppEntityFrameworkCoreModule),
    typeof(AbpTestAppApplicationContractsModule)
    )]
public class AbpTestAppDbMigratorModule : AbpModule
{
}
