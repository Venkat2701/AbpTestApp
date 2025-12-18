using Volo.Abp.Modularity;

namespace AbpTestApp;

[DependsOn(
    typeof(AbpTestAppApplicationModule),
    typeof(AbpTestAppDomainTestModule)
)]
public class AbpTestAppApplicationTestModule : AbpModule
{

}
