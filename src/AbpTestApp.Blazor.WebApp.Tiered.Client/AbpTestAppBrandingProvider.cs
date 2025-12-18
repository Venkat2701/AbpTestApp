using Microsoft.Extensions.Localization;
using AbpTestApp.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace AbpTestApp.Blazor.WebApp.Tiered.Client;

[Dependency(ReplaceServices = true)]
public class AbpTestAppBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<AbpTestAppResource> _localizer;

    public AbpTestAppBrandingProvider(IStringLocalizer<AbpTestAppResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
