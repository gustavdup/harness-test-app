using Abp.MultiTenancy;
using HarnessSample.Models.TokenAuth;
using HarnessSample.Web.Controllers;
using Shouldly;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace HarnessSample.Web.Tests.Controllers;

public class TenantsController_Tests : HarnessSampleWebTestBase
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
            GetUrl<TenantsController>(nameof(TenantsController.Index))
        );

        response.ShouldNotBeNullOrEmpty();
    }

    [Fact]
    public async Task EditModal_Returns_Default_Tenant()
    {
        await SignInAsHostAdminAsync();

        var tenant = UsingDbContext(context =>
            context.Tenants.FirstOrDefault(t => t.TenancyName == AbpTenantBase.DefaultTenantName));
        tenant.ShouldNotBeNull();

        var response = await GetResponseAsStringAsync(
            GetUrl<TenantsController>(nameof(TenantsController.EditModal), new { tenantId = tenant.Id })
        );

        response.ShouldContain(AbpTenantBase.DefaultTenantName);
    }

    [Fact]
    public async Task Index_Rejects_Anonymous_Caller()
    {
        var response = await Client.GetAsync(
            GetUrl<TenantsController>(nameof(TenantsController.Index))
        );

        response.StatusCode.ShouldNotBe(HttpStatusCode.OK);
    }
}
