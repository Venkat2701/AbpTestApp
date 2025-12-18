using AbpTestApp.Localization;
using Volo.Abp.AspNetCore.Components;

namespace AbpTestApp.Blazor.Server.Tiered;

public abstract class AbpTestAppComponentBase : AbpComponentBase
{
    protected AbpTestAppComponentBase()
    {
        LocalizationResource = typeof(AbpTestAppResource);
    }
}
