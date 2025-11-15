using Cms.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Cms.WebApi.Models;
using Cms.Entity;
using Microsoft.AspNetCore.Authorization;
using Cms.WebApi.SearchParams;
using Cms.Entity.Search;
using Cms.WebApi.Attributes;
namespace Cms.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserInfoService  userInfoService;
        private readonly IDepartmentService departmentService;
        private readonly IRoleInfoService roleInfoService;
        public UsersController(IUserInfoService userInfoService, IDepartmentService departmentService, IRoleInfoService roleInfoService)
        {
            this.userInfoService = userInfoService;
            this.departmentService = departmentService;
            this.roleInfoService = roleInfoService;
        }
        /// <summary>
        /// 根据手机号码获取登录用户信息
        /// </summary>
        /// <param name="mobile"></param>
        /// <returns></returns>
        [HttpGet]  // get api/users?mobile =1111
        [Authorize]
        public async Task<IActionResult> GetUser([FromQuery]string mobile)
        {
            if (string.IsNullOrEmpty(mobile))
            {
                return BadRequest("手机号码不能为空");
            }
          var user = await  userInfoService.LoadEntities(u=>u.UserPhone==mobile).FirstOrDefaultAsync();
            if (user == null)
            {
                return NotFound(new ApiResult<string>() {Success=false,Message="没有找到用户",Data= null });
            }
            // 查询登录用户具有的权限信息

            var dict = await userInfoService.GetUserPermissions(user);

            return Ok(new ApiResult<object>() { Success = true, Message = "获取用户成功", Data = new { user=new { Id=user.Id,UserName=user.UserName, UserPhone = user.UserPhone, PhotoUrl= user.PhotoUrl} ,permissoins=dict} });
        }
        /// <summary>
        /// 获取员工基本信息
        /// </summary>
        /// <returns></returns>
        [HttpGet("simples")] // get  api/users/simples
        [Authorize]
        public async Task<IActionResult> GetSimpleUser()
        {
            var users = await userInfoService.LoadEntities(u => u.IsDeleted == false).Select(u => new UserInfo() { Id = u.Id, UserName = u.UserName }).ToListAsync();
            if (users.Count <= 0)
            {
                return NotFound(new ApiResult<string>() { Success = false, Message = "没有找到用户", Data = null });
            }
            return Ok(new ApiResult<List<UserInfo>>() { Success = true, Message = "获取用户成功", Data = users });
        }

        /// <summary>
        /// 获取所有员工的信息
        /// </summary>
        /// <returns></returns>
        [HttpGet("pages")]
        [Authorize] // get api/users/pages
        public async Task<IActionResult> GetAllUsers([FromQuery] UserParams userParams)
        {
            // 判断userParams中的pageIndex取值范围
            UserSearch userSearch = new UserSearch()
            {
                 Order = userParams.Order,
                  PageIndex = userParams.PageIndex,
                   PageSize = userParams.PageSize,
                    TotalCount = 0,
                     UserEmail = userParams.UserEmail,
                      UserName = userParams.UserName,
            };
           var users = await userInfoService.LoadPageEntities(userSearch, false).Include(u=>u.Department).Select(u=>new { Id=u.Id,UserName=u.UserName,UserPhone=u.UserPhone,CreateDate=u.CreateDate,DepartmentName=u.Department.DepartmentName }).ToListAsync();

            return Ok(new ApiResult<object>() { Success = true,Message="获取成功",Data=new  { Rows =users,Total = userSearch.TotalCount } });
        }
        /// <summary>
        /// 完成员工信息添加
        /// </summary>
        /// <param name="userDto"></param>
        /// <returns></returns>
        [HttpPost] // post  api/users
        [UnitOfWork]
        [Authorize]
        public async Task<IActionResult> CreateUser([FromBody]UserInfoDto userDto)
        {
            var department = await departmentService.LoadEntities(u => u.DepartmentName == userDto.DepartmentName).FirstOrDefaultAsync();
            UserInfo userInfo = new UserInfo()
            {
                CreateDate = Convert.ToDateTime(userDto.CreateDate),
                EditDate = Convert.ToDateTime(userDto.EditDate),
                Gender = userDto.Gender,
                IsDeleted = false,
                PhotoUrl = "images/aa.jpg",
                UserEmail = userDto.UserEmail,
                UserName = userDto.UserName,
                UserPassword = userDto.UserPassword,
                UserPhone = userDto.UserPhone,
                 Department = department
            };
           await userInfoService.AddEntity(userInfo);
            return Ok(new ApiResult<UserInfoDto>() { Success = true, Message = "添加用户成功", Data = userDto });
        }
        /// <summary>
        /// 获取所有角色以及员工以前具有的角色编号
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>

        [HttpGet("{userId}/roles")] // get api/users/6/roels
        [Authorize]
        public async Task<IActionResult> GetUserRoles([FromRoute]int userId)
        {
            var user = await userInfoService.LoadEntities(u => u.Id == userId).FirstOrDefaultAsync();
            if(user == null)
            {
                return NotFound(new ApiResult<string>() { Success = false, Message = "没有找到用户", Data = null });
            }
            // 获取了所有角色
            var allRoles = await roleInfoService.LoadEntities(r => r.IsDeleted == false).ToListAsync();
            // 获取员工（user）以前具有的角色编号。
           var userRoles = userInfoService.LoadEntities(u => u.Id == userId).Include(u => u.RoleInfos);
           var userRoleIdList = await userRoles.Select(u => u.RoleInfos.Select(r => r.Id)).ToListAsync();

            return Ok( new ApiResult<object>() {  Success =true,Message="获取成功",Data=new { Roles= allRoles,RoleIds=userRoleIdList } });
        }

        /// <summary>
        /// 给员工分配角色
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="roleIds"></param>
        /// <returns></returns>
        [HttpPost("{userId}/roles/{roleIds}")]
        [Authorize]
        [UnitOfWork]
        public async Task<IActionResult> SetUserRoleInfos([FromRoute]int userId, [FromRoute]string roleIds)
        {
            var user =  await userInfoService.LoadEntities(u => u.Id == userId).FirstOrDefaultAsync();
            if (user == null)
            {
                return NotFound(new ApiResult<string>() { Success = false, Message = "没有找到用户", Data = null });
            }
          var arr =  roleIds.Split(",");
            List<long> list = new List<long>();
            foreach(var roleId in arr)
            {
                list.Add(Convert.ToInt64(roleId));
            }
           await userInfoService.SetUserRoles(user, list);
            return Ok(new ApiResult<string>() {  Success=true,Message="分配角色成功",Data=null });
        }

    }
}
