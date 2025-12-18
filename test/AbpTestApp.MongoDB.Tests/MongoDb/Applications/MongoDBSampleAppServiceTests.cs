using AbpTestApp.MongoDB;
using AbpTestApp.Samples;
using Xunit;

namespace AbpTestApp.MongoDb.Applications;

[Collection(AbpTestAppTestConsts.CollectionDefinitionName)]
public class MongoDBSampleAppServiceTests : SampleAppServiceTests<AbpTestAppMongoDbTestModule>
{

}
