using Cms.Entity;
using Cms.Entity.Permission;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cms.Entity.Search;
namespace Cms.IService
{
    public interface IPermissionInfoService : IBaseService<PermissionInfo>
    {
        /// <summary>
        /// 添加权限
        /// </summary>
        /// <param name="permissionDto"></param>
        /// <returns></returns>
        Task<bool> AddPermission(PermissionDto permissionDto);
        IQueryable<PermissionInfo> LoadSearchPagesEntities(PermissionSearch permissionSearch, bool isDeleted);
    }
}
