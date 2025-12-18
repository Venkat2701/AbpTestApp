using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace AbpTestApp.Pages;

public class Index_Tests : AbpTestAppWebTestBase
{
    [Fact]
    public async Task Welcome_Page()
    {
        var response = await GetResponseAsStringAsync("/");
        response.ShouldNotBeNull();
    }
}
