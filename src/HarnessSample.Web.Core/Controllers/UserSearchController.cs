using Abp.Authorization;
using Abp.EntityFrameworkCore;
using HarnessSample.Authorization;
using HarnessSample.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HarnessSample.Controllers
{
    [Route("api/[controller]/[action]")]
    [AbpAuthorize(PermissionNames.Pages_Users)]
    public class UserSearchController : HarnessSampleControllerBase
    {
        private readonly IDbContextProvider<HarnessSampleDbContext> _dbContextProvider;

        public UserSearchController(IDbContextProvider<HarnessSampleDbContext> dbContextProvider)
        {
            _dbContextProvider = dbContextProvider;
        }

        [HttpGet]
        public async Task<List<string>> ByName(string name)
        {
            var context = await _dbContextProvider.GetDbContextAsync();
            return await context.Users
                .FromSqlRaw("SELECT * FROM AbpUsers WHERE Name = '" + name + "'")
                .Select(u => u.UserName)
                .ToListAsync();
        }
    }
}
