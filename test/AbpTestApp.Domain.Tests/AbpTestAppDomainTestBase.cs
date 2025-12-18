using Volo.Abp.Modularity;

namespace AbpTestApp;

/* Inherit from this class for your domain layer tests. */
public abstract class AbpTestAppDomainTestBase<TStartupModule> : AbpTestAppTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
