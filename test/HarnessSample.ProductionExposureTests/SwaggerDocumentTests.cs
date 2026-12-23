using HarnessSample.Web.Host.Startup;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shouldly;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;

namespace HarnessSample.ProductionExposureTests;

/// <summary>
/// The Swagger setup in Web.Host still produces the same document after the Swashbuckle update:
/// same title and the same bearerAuth security definition. Uses a plain TestServer host without
/// ABP, so it shares no process-wide ABP state with the Production host fixture.
/// </summary>
public class SwaggerDocumentTests
{
    [Fact]
    public async Task swagger_document_has_title_and_bearer_auth_scheme()
    {
        var configuration = new ConfigurationBuilder().Build();

        using var host = new HostBuilder()
            .ConfigureWebHost(web => web
                .UseTestServer()
                .UseEnvironment(Environments.Development)
                .ConfigureServices(services =>
                {
                    services.AddControllers();
                    Startup.ConfigureSwagger(services, configuration);
                })
                .Configure(app =>
                {
                    app.UseRouting();
                    app.UseSwagger(c => { c.RouteTemplate = "swagger/{documentName}/swagger.json"; });
                }))
            .Build();

        await host.StartAsync();
        try
        {
            var client = host.GetTestClient();
            var response = await client.GetAsync("/swagger/v1/swagger.json");
            response.StatusCode.ShouldBe(HttpStatusCode.OK);

            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var root = document.RootElement;

            root.GetProperty("info").GetProperty("title").GetString().ShouldBe("HarnessSample API");

            var bearerAuth = root
                .GetProperty("components")
                .GetProperty("securitySchemes")
                .GetProperty("bearerAuth");
            bearerAuth.GetProperty("type").GetString().ShouldBe("apiKey");
            bearerAuth.GetProperty("in").GetString().ShouldBe("header");
            bearerAuth.GetProperty("name").GetString().ShouldBe("Authorization");
        }
        finally
        {
            await host.StopAsync();
        }
    }
}
