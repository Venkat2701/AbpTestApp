using Xunit;

namespace AbpTestApp.EntityFrameworkCore;

[CollectionDefinition(AbpTestAppTestConsts.CollectionDefinitionName)]
public class AbpTestAppEntityFrameworkCoreCollection : ICollectionFixture<AbpTestAppEntityFrameworkCoreFixture>
{

}
