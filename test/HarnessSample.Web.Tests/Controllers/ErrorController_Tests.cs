using HarnessSample.Models.TokenAuth;
using HarnessSample.Web.Controllers;
using Shouldly;
using System.Threading.Tasks;
using Xunit;

namespace HarnessSample.Web.Tests.Controllers;

public class ErrorController_Tests : HarnessSampleWebTestBase
{
    [Fact]
    public async Task Index_Returns_Error_View()
    {
        await AuthenticateAsync(null, new AuthenticateModel
        {
            UserNameOrEmailAddress = "admin",
            Password = HarnessSample.Tests.TestSecrets.AdminPassword
        });

        var response = await GetResponseAsStringAsync(
            GetUrl<ErrorController>(nameof(ErrorController.Index))
        );

        // Views/Shared/Error.cshtml renders the error inside a warning panel.
        response.ShouldContain("panel-warning");
    }
}
