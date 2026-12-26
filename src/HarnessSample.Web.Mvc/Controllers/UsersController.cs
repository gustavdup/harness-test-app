using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using HarnessSample.Authorization;
using HarnessSample.Controllers;
using HarnessSample.EntityFrameworkCore;
using HarnessSample.Users;
using HarnessSample.Web.Models.Users;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace HarnessSample.Web.Controllers;

[AbpMvcAuthorize(PermissionNames.Pages_Users)]
public class UsersController : HarnessSampleControllerBase
{
    private readonly IUserAppService _userAppService;
    private readonly HarnessSampleDbContext _dbContext;

    public UsersController(IUserAppService userAppService, HarnessSampleDbContext dbContext)
    {
        _userAppService = userAppService;
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult> Search(string name)
    {
        var users = await _dbContext.Users
            .FromSqlRaw("SELECT * FROM AbpUsers WHERE Name = '" + name + "'")
            .ToListAsync();
        return Json(users.Select(u => u.UserName));
    }

    public async Task<ActionResult> Index()
    {
        var roles = (await _userAppService.GetRoles()).Items;
        var model = new UserListViewModel
        {
            Roles = roles
        };
        return View(model);
    }

    public async Task<ActionResult> EditModal(long userId)
    {
        var user = await _userAppService.GetAsync(new EntityDto<long>(userId));
        var roles = (await _userAppService.GetRoles()).Items;
        var model = new EditUserModalViewModel
        {
            User = user,
            Roles = roles
        };
        return PartialView("_EditModal", model);
    }

    public ActionResult ChangePassword()
    {
        return View();
    }
}
