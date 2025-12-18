using AbpTestApp.Localization;
using Volo.Abp.AspNetCore.Components;

namespace AbpTestApp.Blazor.WebApp.Tiered;

public abstract class AbpTestAppComponentBase : AbpComponentBase
{
    protected AbpTestAppComponentBase()
    {
        LocalizationResource = typeof(AbpTestAppResource);
    }
}
