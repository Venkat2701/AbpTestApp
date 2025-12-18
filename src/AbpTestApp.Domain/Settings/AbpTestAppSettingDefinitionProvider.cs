using Volo.Abp.Settings;

namespace AbpTestApp.Settings;

public class AbpTestAppSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(AbpTestAppSettings.MySetting1));
    }
}
