using Volo.Abp.Modularity;

namespace AbpTestApp;

public abstract class AbpTestAppApplicationTestBase<TStartupModule> : AbpTestAppTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
