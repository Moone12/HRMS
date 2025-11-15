using Cms.Entity.Search;
using Cms.IService;
using Cms.WebApi.SearchParams;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Cms.WebApi.Models;
using Cms.WebApi.Attributes;
namespace Cms.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly IRoleInfoService roleInfoService;
        public RolesController(IRoleInfoService roleInfoService) { 
         this.roleInfoService = roleInfoService;    
        }
        /// <summary>
        /// 获取角色列表
        /// </summary>
        /// <param name="roleParams"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetRoles([FromQuery]RoleParams roleParams)
        {
            RoleSearch roleSearch = new RoleSearch()
            {
                Order = roleParams.Order,
                PageIndex = roleParams.PageIndex,
                PageSize = roleParams.PageSize,
                Remark = roleParams.Remark,
                RoleName = roleParams.RoleName,
                TotalCount = 0
            };
          var roles = await  roleInfoService.LoadPageSeachEntities(roleSearch, false).ToListAsync();

            return Ok( new ApiResult<object>() { Success = true,Message="获取角色成功",Data=new {rows = roles,total=roleSearch.TotalCount } });
        }
        /// <summary>
        /// 获取某个角色具有的权限编号
        /// </summary>
        /// <returns></returns>
        [HttpGet("{roleId}/permissions")] // get api/roles/5/permissions
        [Authorize]
        public async Task<IActionResult> GetRolePermission([FromRoute]int roleId)
        {
            var role = await roleInfoService.LoadEntities(r => r.Id == roleId).FirstOrDefaultAsync();
            if (role == null)
            {
                return NotFound("没有找到对应的角色");
            }
          var rolePermissions =  roleInfoService.LoadEntities(r => r.Id == roleId).Include(r => r.PermissionInfos);
          var permissionIds = await  rolePermissions.Select(r => r.PermissionInfos.Select(p => p.Id)).ToListAsync();
            return Ok( new ApiResult<object>() { Success=true,Message="获取成功",Data=permissionIds});
        }
        /// <summary>
        /// 完成角色权限的分配
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="permissionIds"></param>
        /// <returns></returns>
        [HttpPost("{roleId}/permissions/{permissionIds}")]
        [UnitOfWork]
        [Authorize]
        public async Task<IActionResult> SetRolePermissions([FromRoute]int roleId, [FromRoute]string permissionIds)
        {
            var role = await roleInfoService.LoadEntities(r => r.Id == roleId).FirstOrDefaultAsync();
            if (role == null)
            {
                return NotFound("没有找到对应的角色");
            }
           var arr = permissionIds.Split(",");
            List<int> list = new List<int>();
            foreach(var pId in arr)
            {
                list.Add(Convert.ToInt32(pId));
            }
           await roleInfoService.SetRolePermission(role, list);
            return Ok(new ApiResult<object>() { Success = true, Message = "设置成功", Data = null });
        }
    }
}
