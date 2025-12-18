using System;
using Volo.Abp.Data;
using Volo.Abp.Modularity;

namespace AbpTestApp.MongoDB;

[DependsOn(
    typeof(AbpTestAppApplicationTestModule),
    typeof(AbpTestAppMongoDbModule)
)]
public class AbpTestAppMongoDbTestModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpDbConnectionOptions>(options =>
        {
            options.ConnectionStrings.Default = AbpTestAppMongoDbFixture.GetRandomConnectionString();
        });
    }
}
