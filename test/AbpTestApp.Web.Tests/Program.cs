using Microsoft.AspNetCore.Builder;
using AbpTestApp;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();

builder.Environment.ContentRootPath = GetWebProjectContentRootPathHelper.Get("AbpTestApp.Web.csproj");
await builder.RunAbpModuleAsync<AbpTestAppWebTestModule>(applicationName: "AbpTestApp.Web" );

public partial class Program
{
}
