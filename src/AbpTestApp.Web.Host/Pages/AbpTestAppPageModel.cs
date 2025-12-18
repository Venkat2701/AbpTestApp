using AbpTestApp.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace AbpTestApp.Web.Pages;

public abstract class AbpTestAppPageModel : AbpPageModel
{
    protected AbpTestAppPageModel()
    {
        LocalizationResourceType = typeof(AbpTestAppResource);
    }
}
