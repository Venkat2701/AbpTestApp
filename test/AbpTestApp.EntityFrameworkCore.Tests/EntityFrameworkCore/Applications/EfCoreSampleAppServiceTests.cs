using AbpTestApp.Samples;
using Xunit;

namespace AbpTestApp.EntityFrameworkCore.Applications;

[Collection(AbpTestAppTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<AbpTestAppEntityFrameworkCoreTestModule>
{

}
