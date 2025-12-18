using AbpTestApp.Localization;
using Volo.Abp.AspNetCore.Components;

namespace AbpTestApp.Blazor.Client;

public abstract class AbpTestAppComponentBase : AbpComponentBase
{
    protected AbpTestAppComponentBase()
    {
        LocalizationResource = typeof(AbpTestAppResource);
    }
}
