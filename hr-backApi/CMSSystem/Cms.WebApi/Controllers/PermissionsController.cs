using Cms.Entity;
using Cms.Entity.Permission;
using Cms.Entity.Search;
using Cms.IService;
using Cms.WebApi.Attributes;
using Cms.WebApi.Models;
using Cms.WebApi.SearchParams;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Cms.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PermissionsController : ControllerBase
    {
        private readonly IPermissionInfoService permissionInfoService;
            public PermissionsController(IPermissionInfoService permissionInfoService) 
            { 
             this.permissionInfoService = permissionInfoService;
            }
        /// <summary>
        /// 添加权限
        /// </summary>
        /// <param name="permissionDto"></param>
        /// <returns></returns>
            [HttpPost]
            [Authorize]
            [UnitOfWork]
            public async Task<IActionResult> CreatePermission([FromBody]PermissionDto permissionDto)
            {
                await permissionInfoService.AddPermission(permissionDto);
                return Ok(new ApiResult<object>() { Message = "添加权限成功", Success = true });
            }
        /// <summary>
        /// 获取权限列表数据
        /// </summary>
        /// <param name="permissionParams"></param>
        /// <returns></returns>

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetPermissions([FromQuery]PermissionParams permissionParams)
        {

            PermissionSearch permissionSearch = new PermissionSearch()
            {
                 Order = permissionParams.Order,
                  PageIndex = permissionParams.PageIndex,

                  PageSize = permissionParams.PageSize,
                   PermissionDescription = permissionParams.PermissionDescription,
                    PermissionName = permissionParams.PermissionName,
                     TotalCount =0
            };
           var permissions = await permissionInfoService.LoadSearchPagesEntities(permissionSearch,false).Select(p=>new { Id=p.Id,PermissionName=p.PermissionName, PermissionDescription=p.PermissionDescription, PermissionCode= p.PermissionCode, PermissionType= p.PermissionType,ParentId=p.ParentId }).ToListAsync();

            return Ok(new ApiResult<object>() { Success=true,Message="获取权限成功",Data=new { total=permissionSearch.TotalCount,rows=permissions } });
        }

        /// <summary>
        /// 获取所有的权限信息。
        /// </summary>
        /// <returns></returns>
        [HttpGet("pers")]  // get api/permissions/pers
        [Authorize]
        public async Task<IActionResult> GetAllPermissions()
        {
          var permssions = await  permissionInfoService.LoadEntities(p => p.IsDeleted == false).Select(p => new { Id = p.Id, PermissionName = p.PermissionName, PermissionDescription = p.PermissionDescription, PermissionCode = p.PermissionCode, PermissionType = p.PermissionType, ParentId = p.ParentId }).ToListAsync();
            return Ok(new ApiResult<object>() { Success = true, Message = "获取权限成功", Data = permssions });
        }

      }
}
