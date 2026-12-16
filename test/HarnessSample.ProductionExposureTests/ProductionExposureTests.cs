using Shouldly;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace HarnessSample.ProductionExposureTests;

/// <summary>
/// with ASPNETCORE_ENVIRONMENT=Production, the Web.Host does not expose Swagger or Hangfire.
/// The real Startup pipeline runs; a sanity check proves the host is up, so a 404 means "not mapped".
/// </summary>
public class ProductionExposureTests : IClassFixture<ProductionWebHostFixture>
{
    private readonly ProductionWebHostFixture _fixture;

    public ProductionExposureTests(ProductionWebHostFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task production_host_is_up()
    {
        // An anonymous ABP endpoint that reads settings and localisation from the database.
        var response = await _fixture.Client.GetAsync("/AbpUserConfiguration/GetAll");
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Theory]
    [InlineData("/swagger/v1/swagger.json")]
    [InlineData("/swagger/index.html")]
    [InlineData("/swagger")]
    public async Task swagger_is_not_mapped_in_production(string path)
    {
        var response = await _fixture.Client.GetAsync(path);
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound, $"{path} answered in Production");
    }

    [Theory]
    [InlineData("/hangfire")]
    [InlineData("/hangfire/stats")]
    public async Task hangfire_dashboard_is_not_mapped_in_production(string path)
    {
        var response = await _fixture.Client.GetAsync(path);
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound, $"{path} answered in Production");
    }
}
