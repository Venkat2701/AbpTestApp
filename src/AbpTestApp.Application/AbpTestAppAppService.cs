using System;
using System.Collections.Generic;
using System.Text;
using AbpTestApp.Localization;
using Volo.Abp.Application.Services;

namespace AbpTestApp;

/* Inherit your application services from this class.
 */
public abstract class AbpTestAppAppService : ApplicationService
{
    protected AbpTestAppAppService()
    {
        LocalizationResource = typeof(AbpTestAppResource);
    }
}
