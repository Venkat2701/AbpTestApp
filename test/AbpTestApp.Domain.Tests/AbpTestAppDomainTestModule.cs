using Volo.Abp.Modularity;

namespace AbpTestApp;

[DependsOn(
    typeof(AbpTestAppDomainModule),
    typeof(AbpTestAppTestBaseModule)
)]
public class AbpTestAppDomainTestModule : AbpModule
{

}
