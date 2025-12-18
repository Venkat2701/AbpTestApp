using AbpTestApp.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace AbpTestApp.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class AbpTestAppController : AbpControllerBase
{
    protected AbpTestAppController()
    {
        LocalizationResource = typeof(AbpTestAppResource);
    }
}
