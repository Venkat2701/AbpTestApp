using AbpTestApp.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace AbpTestApp.Web.Pages;

/* Inherit your PageModel classes from this class.
 */
public abstract class AbpTestAppPageModel : AbpPageModel
{
    protected AbpTestAppPageModel()
    {
        LocalizationResourceType = typeof(AbpTestAppResource);
    }
}
