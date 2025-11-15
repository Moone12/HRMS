using Cms.Entity;
using Cms.IRepository;
using Cms.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cms.Entity.Search;
using Microsoft.EntityFrameworkCore;
namespace Cms.Service
{
    public class RoleInfoService : BaseService<RoleInfo>, IRoleInfoService
    {
        private readonly IRoleInfoRepository _roleInfoRepository;
        private readonly IPermissionInfoRepository permissionInfoRepository;
        public RoleInfoService(IRoleInfoRepository roleInfoRepository, IPermissionInfoRepository permissionInfoRepository)
        {
            base.repository = roleInfoRepository;
            _roleInfoRepository = roleInfoRepository;
            this.permissionInfoRepository = permissionInfoRepository;
        }
        public IQueryable<RoleInfo> LoadPageSeachEntities(RoleSearch roleSearch, bool isDeleted)
        {
            var temp = _roleInfoRepository.LoadEntities(a=>a.IsDeleted==isDeleted);
            if (!string.IsNullOrEmpty(roleSearch.RoleName))
            {
                temp = temp.Where(a=>a.RoleName.Contains(roleSearch.RoleName));
            }
            if (!string.IsNullOrEmpty(roleSearch.Remark))
            {
                temp = temp.Where(a=>a.Remark.Contains(roleSearch.Remark));
            }
            roleSearch.TotalCount = temp.Count();
            if (roleSearch.Order)
            {
                temp = temp.OrderBy(a => a.Id).Skip((roleSearch.PageIndex - 1) * roleSearch.PageSize).Take(roleSearch.PageSize);
            }
            else
            {
                temp = temp.OrderByDescending(a => a.Id).Skip((roleSearch.PageIndex - 1) * roleSearch.PageSize).Take(roleSearch.PageSize);
            }
            return temp;
        }

        /// <summary>
        /// 完成角色权限分配
        /// </summary>
        /// <param name="roleInfo"></param>
        /// <param name="PermissionIdList"></param>
        /// <returns></returns>
       public async Task<bool> SetRolePermission(RoleInfo roleInfo, List<int> PermissionIdList)
        {
           await _roleInfoRepository.LoadEntities(r => r.Id == roleInfo.Id).Include(r => r.PermissionInfos).ToListAsync();
            roleInfo.PermissionInfos.Clear();
            if (PermissionIdList.Count == 1 && PermissionIdList[0] == 0)
            {
                return true;
            }
          var permissions = await  permissionInfoRepository.LoadEntities(p => PermissionIdList.Contains(p.Id)).ToListAsync();
            foreach(var permission in permissions)
            {
                roleInfo.PermissionInfos.Add(permission);
            }
            return true;
        }



    }
}
