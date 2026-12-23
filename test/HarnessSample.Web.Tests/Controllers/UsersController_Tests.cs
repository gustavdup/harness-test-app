using Abp.Authorization.Users;
using HarnessSample.Models.TokenAuth;
using HarnessSample.Web.Controllers;
using Shouldly;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace HarnessSample.Web.Tests.Controllers;

public class UsersController_Tests : HarnessSampleWebTestBase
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
            GetUrl<UsersController>(nameof(UsersController.Index))
        );

        response.ShouldNotBeNullOrEmpty();
    }

    [Fact]
    public async Task ChangePassword_Returns_Page_For_Host_Admin()
    {
        await SignInAsHostAdminAsync();

        var response = await GetResponseAsStringAsync(
            GetUrl<UsersController>(nameof(UsersController.ChangePassword))
        );

        response.ShouldNotBeNullOrEmpty();
    }

    [Fact]
    public async Task EditModal_Returns_Host_Admin_User()
    {
        await SignInAsHostAdminAsync();

        var user = UsingDbContext(context =>
            context.Users.FirstOrDefault(u => u.TenantId == null && u.UserName == AbpUserBase.AdminUserName));
        user.ShouldNotBeNull();

        var response = await GetResponseAsStringAsync(
            GetUrl<UsersController>(nameof(UsersController.EditModal), new { userId = user.Id })
        );

        response.ShouldContain(AbpUserBase.AdminUserName);
    }

    [Fact]
    public async Task Index_Rejects_Anonymous_Caller()
    {
        var response = await Client.GetAsync(
            GetUrl<UsersController>(nameof(UsersController.Index))
        );

        response.StatusCode.ShouldNotBe(HttpStatusCode.OK);
    }
}
