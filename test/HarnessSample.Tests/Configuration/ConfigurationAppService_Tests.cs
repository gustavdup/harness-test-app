using Abp.Configuration;
using Abp.Runtime.Session;
using HarnessSample.Configuration;
using HarnessSample.Configuration.Dto;
using Microsoft.EntityFrameworkCore;
using Shouldly;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace HarnessSample.Tests.Configuration;

public class ConfigurationAppService_Tests : HarnessSampleTestBase
{
    private readonly IConfigurationAppService _configurationAppService;
    private readonly ISettingManager _settingManager;

    public ConfigurationAppService_Tests()
    {
        _configurationAppService = Resolve<IConfigurationAppService>();
        _settingManager = Resolve<ISettingManager>();
    }

    [Fact]
    public async Task ChangeUiTheme_Should_Store_Theme_For_Current_User()
    {
        // Arrange
        var tenantId = AbpSession.TenantId;
        var userId = AbpSession.GetUserId();

        // Act
        await _configurationAppService.ChangeUiTheme(new ChangeUiThemeInput { Theme = "blue" });

        // Assert
        var value = await _settingManager.GetSettingValueForUserAsync(AppSettingNames.UiTheme, tenantId, userId);
        value.ShouldBe("blue");

        await UsingDbContextAsync(async context =>
        {
            var settings = await context.Settings
                .Where(s => s.Name == AppSettingNames.UiTheme && s.UserId == userId)
                .ToListAsync();

            settings.Count.ShouldBe(1);
            settings[0].Value.ShouldBe("blue");
            settings[0].TenantId.ShouldBe(tenantId);
        });
    }

    [Fact]
    public async Task ChangeUiTheme_Should_Overwrite_Previous_Theme()
    {
        // Arrange
        var tenantId = AbpSession.TenantId;
        var userId = AbpSession.GetUserId();

        // Act
        await _configurationAppService.ChangeUiTheme(new ChangeUiThemeInput { Theme = "blue" });
        await _configurationAppService.ChangeUiTheme(new ChangeUiThemeInput { Theme = "green" });

        // Assert
        var value = await _settingManager.GetSettingValueForUserAsync(AppSettingNames.UiTheme, tenantId, userId);
        value.ShouldBe("green");

        await UsingDbContextAsync(async context =>
        {
            var count = await context.Settings
                .CountAsync(s => s.Name == AppSettingNames.UiTheme && s.UserId == userId);

            count.ShouldBe(1);
        });
    }

    [Fact]
    public async Task ChangeUiTheme_Should_Not_Change_Theme_For_Other_User()
    {
        // Arrange: the base class logs in as the default tenant admin.
        var tenantAdminTenantId = AbpSession.TenantId;
        var tenantAdminUserId = AbpSession.GetUserId();

        // Act
        await _configurationAppService.ChangeUiTheme(new ChangeUiThemeInput { Theme = "blue" });

        LoginAsHostAdmin();

        // Assert: the host admin still sees the default theme.
        var hostAdminValue = await _settingManager.GetSettingValueForUserAsync(
            AppSettingNames.UiTheme, AbpSession.TenantId, AbpSession.GetUserId());
        hostAdminValue.ShouldBe("red");

        // Assert: the tenant admin keeps the theme they chose.
        var tenantAdminValue = await _settingManager.GetSettingValueForUserAsync(
            AppSettingNames.UiTheme, tenantAdminTenantId, tenantAdminUserId);
        tenantAdminValue.ShouldBe("blue");
    }
}
