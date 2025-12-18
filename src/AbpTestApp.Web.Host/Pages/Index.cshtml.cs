using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;

namespace AbpTestApp.Web.Pages;

public class IndexModel : AbpTestAppPageModel
{
    public void OnGet()
    {

    }

    public async Task OnPostLoginAsync()
    {
        await HttpContext.ChallengeAsync("oidc");
    }
}
