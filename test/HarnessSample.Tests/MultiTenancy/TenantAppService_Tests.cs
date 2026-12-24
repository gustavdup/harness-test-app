using Abp.MultiTenancy;
using HarnessSample.MultiTenancy;
using HarnessSample.MultiTenancy.Dto;
using Shouldly;
using System.Threading.Tasks;
using Xunit;

namespace HarnessSample.Tests.MultiTenancy;

public class TenantAppService_Tests : HarnessSampleTestBase
{
    private readonly ITenantAppService _tenantAppService;

    public TenantAppService_Tests()
    {
        _tenantAppService = Resolve<ITenantAppService>();
    }

    [MultiTenantFact]
    public async Task GetAllAsync_Returns_Default_Tenant_For_Host_Admin()
    {
        // Arrange
        LoginAsHostAdmin();

        // Act
        var output = await _tenantAppService.GetAllAsync(new PagedTenantResultRequestDto { MaxResultCount = 20, SkipCount = 0 });

        // Assert
        output.TotalCount.ShouldBeGreaterThan(0);
        output.Items.ShouldContain(t => t.TenancyName == AbpTenantBase.DefaultTenantName);
    }
}
