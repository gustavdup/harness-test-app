using HarnessSample.Authorization.Roles;
using HarnessSample.Models.TokenAuth;
using HarnessSample.Web.Controllers;
using Shouldly;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace HarnessSample.Web.Tests.Controllers;

public class RolesController_Tests : HarnessSampleWebTestBase
{
    private async Task SignInAsHostAdminAsync()
    {
        await AuthenticateAsync(null, new AuthenticateModel
        {
            UserNameOrEmailAddress = "admin",
            Password = HarnessSample.Tests.TestSecrets.AdminPassword
        });
    }

    [Fact]
    public async Task Index_Returns_Page_For_Host_Admin()
    {
        await SignInAsHostAdminAsync();

        var response = await GetResponseAsStringAsync(
            GetUrl<RolesController>(nameof(RolesController.Index))
        );

        response.ShouldNotBeNullOrEmpty();
    }

    [Fact]
    public async Task EditModal_Returns_Host_Admin_Role()
    {
        await SignInAsHostAdminAsync();

        var role = UsingDbContext(context =>
            context.Roles.FirstOrDefault(r => r.TenantId == null && r.Name == StaticRoleNames.Host.Admin));
        role.ShouldNotBeNull();

        var response = await GetResponseAsStringAsync(
            GetUrl<RolesController>(nameof(RolesController.EditModal), new { roleId = role.Id })
        );

        response.ShouldNotBeNullOrEmpty();
    }

    [Fact]
    public async Task Index_Rejects_Anonymous_Caller()
    {
        var response = await Client.GetAsync(
            GetUrl<RolesController>(nameof(RolesController.Index))
        );

        response.StatusCode.ShouldNotBe(HttpStatusCode.OK);
    }
}
