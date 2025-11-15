using Cms.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Cms.WebApi.Models;
using Cms.Entity;
using Cms.WebApi.Attributes;
using Cms.Service;
namespace Cms.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeparmentsController : ControllerBase
    {
        private readonly IDepartmentService departmentService;
        public DeparmentsController(IDepartmentService departmentService) {
            this.departmentService = departmentService;
        }
        /// <summary>
        ///  获取部门信息
        /// </summary>
        /// <returns></returns>
        [HttpGet] // get api/deparments
        [Authorize]
        public async Task<IActionResult> GetDeparments()
        {
            var departments = await departmentService.LoadEntities(a => a.IsDeleted == false).ToListAsync();
            if (departments.Count <= 0)
            {
                return NotFound("没有部门信息");
            }
            return Ok(new ApiResult<List<Department>>() { Success = true, Message = "获取部门成功", Data = departments });
        }
        /// <summary>
        /// 删除部门信息
        /// </summary>
        /// <returns></returns>
        [HttpDelete("{id}")] // delete api/deparments/2
        [Authorize]
        [UnitOfWork]
        public async Task<IActionResult> RemoveDeparment([FromRoute] int id)
        {
            var department = await departmentService.LoadEntities(d => d.Id == id).FirstOrDefaultAsync();
            if (department == null)
            {
                return NotFound(new ApiResult<string>() { Success = false, Message = "没有找到要删除的部门", Data = null });

            }
            department.IsDeleted = true;
            return Ok(new ApiResult<string>() { Success = true, Message = "删除部门成功", Data = null });
        }
        /// <summary>
        /// 新增部门
        /// </summary>
        /// <returns></returns>

        [HttpPost]
        [Authorize]
        [UnitOfWork]
        public async Task<IActionResult> CreateDepartment([FromBody] Department department)
        {
            department.EditDate = DateTime.Now;
            department.CreateDate = DateTime.Now;
            department.IsDeleted = false;
            department.City = "长沙";
            var arr = department.Manager.Split(":");
            department.ManagerId = Convert.ToInt32(arr[0]);
            department.Manager = arr[1];
            await departmentService.AddEntity(department);
            return Ok(new ApiResult<string>() { Success = true, Message = "添加部门成功", Data = null });
        }
        /// <summary>
        /// 获取某个部门信息
        /// </summary>
        /// <returns></returns>
        [HttpGet("{id}")] // get api/deparments/3
        [Authorize]
        public async Task<IActionResult> GetDeparment([FromRoute]int id)
        {
            var department = await departmentService.LoadEntities(d => d.Id == id).FirstOrDefaultAsync();
            if (department == null)
            {
                return NotFound(new ApiResult<string>() { Success = false, Message = "没有找到要删除的部门", Data = null });

            }
            return Ok(new ApiResult<Department>() { Success = true, Message = "找到部门", Data = department });
        }
        /// <summary>
        /// 更新某个部门的信息
        /// </summary>
        /// <returns></returns>
        [HttpPut("{id}")]
        [Authorize]
        [UnitOfWork]
        public async Task<IActionResult> EditDepartment([FromRoute]int id, [FromBody]Department department)
        {
            // department.City = "长沙";
            var dept = await departmentService.LoadEntities(d => d.Id == id).FirstOrDefaultAsync();
            if (department.Manager.Contains(":"))
            {
               var arr = department.Manager.Split(":");
                dept.ManagerId = Convert.ToInt32(arr[0]);
                dept.Manager = arr[1];
            }
            dept.EditDate = DateTime.Now;
            dept.DepartmentCode = department.DepartmentCode;
            dept.DepartmentDescription = department.DepartmentDescription;
            dept.DepartmentName = department.DepartmentName;

          
           // dept.ParentId
          //  dept.Manager =

            return Ok(new ApiResult<Department>() { Success = true, Message = "更新部门成功", Data = dept });
        }
    }
}
