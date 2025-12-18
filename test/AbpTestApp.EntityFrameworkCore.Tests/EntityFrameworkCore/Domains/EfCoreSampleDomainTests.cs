using AbpTestApp.Samples;
using Xunit;

namespace AbpTestApp.EntityFrameworkCore.Domains;

[Collection(AbpTestAppTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<AbpTestAppEntityFrameworkCoreTestModule>
{

}
