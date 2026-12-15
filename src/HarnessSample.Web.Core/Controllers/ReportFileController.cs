using Abp.Authorization;
using HarnessSample.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace HarnessSample.Controllers
{
    [Route("api/[controller]/[action]")]
    [AbpAuthorize(PermissionNames.Pages_Users)]
    public class ReportFileController : HarnessSampleControllerBase
    {
        private const string ReportRoot = "/var/harness-sample/reports";

        [HttpGet]
        public IActionResult Download(string fileName)
        {
            var path = Path.Combine(ReportRoot, fileName);
            var bytes = System.IO.File.ReadAllBytes(path);
            return File(bytes, "application/octet-stream", fileName);
        }
    }
}
