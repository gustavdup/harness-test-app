using HarnessSample.Models.TokenAuth;
using HarnessSample.Web.Controllers;
using Shouldly;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace HarnessSample.Web.Tests.Controllers;

public class AboutController_Tests : HarnessSampleWebTestBase
{
    [Fact]
    public async Task Index_Returns_Page_For_Host_Admin()
    {
        await AuthenticateAsync(null, new AuthenticateModel
        {
            UserNameOrEmailAddress = "admin",
            Password = HarnessSample.Tests.TestSecrets.AdminPassword
        });

        var response = await GetResponseAsStringAsync(
            GetUrl<AboutController>(nameof(AboutController.Index))
        );

        response.ShouldNotBeNullOrEmpty();
    }

    [Fact]
    public async Task Index_Rejects_Anonymous_Caller()
    {
        var response = await Client.GetAsync(
            GetUrl<AboutController>(nameof(AboutController.Index))
        );

        response.StatusCode.ShouldNotBe(HttpStatusCode.OK);
    }
}
