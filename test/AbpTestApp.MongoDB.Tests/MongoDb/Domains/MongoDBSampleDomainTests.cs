using AbpTestApp.Samples;
using Xunit;

namespace AbpTestApp.MongoDB.Domains;

[Collection(AbpTestAppTestConsts.CollectionDefinitionName)]
public class MongoDBSampleDomainTests : SampleDomainTests<AbpTestAppMongoDbTestModule>
{

}
