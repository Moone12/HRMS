using Cms.Entity;
using Cms.Entity.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cms.IService
{
    public interface IRoleInfoService : IBaseService<RoleInfo>
    {
        IQueryable<RoleInfo> LoadPageSeachEntities(RoleSearch roleSearch, bool isDeleted);
        Task<bool> SetRolePermission(RoleInfo roleInfo,List<int>PermissionIdList);
    }
}
