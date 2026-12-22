using HarnessSample.Authorization;
using HarnessSample.Authorization.Roles;
using HarnessSample.Roles;
using HarnessSample.Roles.Dto;
using Shouldly;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace HarnessSample.Tests.Roles;

public class RoleAppService_Tests : HarnessSampleTestBase
{
    private readonly IRoleAppService _roleAppService;

    public RoleAppService_Tests()
    {
        _roleAppService = Resolve<IRoleAppService>();
    }

    [Fact]
    public async Task GetRolesAsync_Returns_Seeded_Admin_Role_When_No_Permission_Filter()
    {
        // Act
        var output = await _roleAppService.GetRolesAsync(new GetRolesInput());

        // Assert
        output.Items.ShouldNotBeEmpty();
        output.Items.ShouldContain(r => r.Name == StaticRoleNames.Tenants.Admin && r.IsStatic);
    }

    [Fact]
    public async Task GetRolesAsync_Returns_Role_That_Has_The_Granted_Permission()
    {
        // Act
        var output = await _roleAppService.GetRolesAsync(new GetRolesInput
        {
            Permission = PermissionNames.Pages_Roles
        });

        // Assert
        output.Items.Select(r => r.Name).ShouldContain(StaticRoleNames.Tenants.Admin);
    }

    [Fact]
    public async Task GetRolesAsync_Returns_Empty_For_Permission_No_Role_Has()
    {
        // Pages.Tenants is a host-only permission, so the tenant seed never grants it.

        // Act
        var output = await _roleAppService.GetRolesAsync(new GetRolesInput
        {
            Permission = PermissionNames.Pages_Tenants
        });

        // Assert
        output.Items.ShouldBeEmpty();
    }
}
