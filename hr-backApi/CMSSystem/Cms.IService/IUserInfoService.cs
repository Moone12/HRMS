using Cms.Entity;
using Cms.Entity.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cms.IService
{
    public interface IUserInfoService:IBaseService<UserInfo>
    {
        IQueryable<UserInfo> LoadPageEntities(UserSearch userSearch, bool isDeleted);

        Task<bool> SetUserRoles(UserInfo userInfo, List<long>list);

        /// <summary>
        /// 获取员工的权限信息（权限编码）
        /// </summary>
        /// <param name="userInfo"></param>
        /// <returns></returns>
      Task <Dictionary<string, List<string>>> GetUserPermissions(UserInfo userInfo);
    }
}
