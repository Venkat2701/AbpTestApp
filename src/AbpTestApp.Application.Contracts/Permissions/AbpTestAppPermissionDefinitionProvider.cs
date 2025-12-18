using AbpTestApp.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace AbpTestApp.Permissions;

public class AbpTestAppPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(AbpTestAppPermissions.GroupName);
        //Define your own permissions here. Example:
        //myGroup.AddPermission(AbpTestAppPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<AbpTestAppResource>(name);
    }
}
