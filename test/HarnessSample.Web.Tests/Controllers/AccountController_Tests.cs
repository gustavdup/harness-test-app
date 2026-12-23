using HarnessSample.Web.Controllers;
using Shouldly;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace HarnessSample.Web.Tests.Controllers;

public class AccountController_Tests : HarnessSampleWebTestBase
{
    [Fact]
    public async Task Login_Returns_Login_Form()
    {
        var response = await GetResponseAsStringAsync(
            GetUrl<AccountController>(nameof(AccountController.Login))
        );

        var document = ParseHtml(response);
        document.QuerySelector("#LoginForm").ShouldNotBeNull();
    }

    [Fact]
    public async Task Register_Returns_Page()
    {
        var response = await GetResponseAsStringAsync(
            GetUrl<AccountController>(nameof(AccountController.Register))
        );

        response.ShouldNotBeNullOrEmpty();
    }

    [Fact]
    public async Task Error403_Returns_Page()
    {
        // Error403 has the attribute route /Account/Forbidden.
        var response = await GetResponseAsStringAsync("/Account/Forbidden");

        response.ShouldNotBeNullOrEmpty();
    }

    [Fact]
    public async Task Logout_Redirects_To_Login()
    {
        var response = await Client.GetAsync(
            GetUrl<AccountController>(nameof(AccountController.Logout))
        );

        response.StatusCode.ShouldBe(HttpStatusCode.Redirect);
        response.Headers.Location.ShouldNotBeNull();
        response.Headers.Location.OriginalString.ShouldBe("/Account/Login");
    }

    [Fact]
    public async Task TestNotification_Rejects_Anonymous_Caller()
    {
        var response = await Client.GetAsync(
            GetUrl<AccountController>(nameof(AccountController.TestNotification))
        );

        response.StatusCode.ShouldNotBe(HttpStatusCode.OK);
    }
}
