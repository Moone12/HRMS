using Cms.Entity;
using Cms.Entity.Enum;
using Cms.Entity.Search;
using Cms.IRepository;
using Cms.IService;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Cms.Service
{
    public class UserInfoService :BaseService<UserInfo>,IUserInfoService
    {
        private readonly IUserInfoRepository userInfoRepository;
        private readonly IRoleInfoRepository roleInfoRepository;
       public UserInfoService(IUserInfoRepository userInfoRepository, IRoleInfoRepository roleInfoRepository) { 
         base.repository = userInfoRepository;
            this.userInfoRepository = userInfoRepository;
            this.roleInfoRepository = roleInfoRepository;
        
        }
        /// <summary>
        /// 完成员工角色的分配。
        /// </summary>
        /// <param name="userInfo"></param>
        /// <param name="list">要分配的角色的编号</param>
        /// <returns></returns>
        public async Task<bool> SetUserRoles(UserInfo userInfo, List<long> list)
        {
            // 获取了当前员工具有的角色信息,当前userInfo对象中的RoleInfos这个集合中会有当前员工具有的角色信息。
            await userInfoRepository.LoadEntities(u => u.Id == userInfo.Id).Include(u => u.RoleInfos).ToListAsync();
            // 清空集合、
            userInfo.RoleInfos.Clear();
            if (list.Count == 1 && list[0] == 0)
            {
                return true;
            }
           var roles = await roleInfoRepository.LoadEntities(r => list.Contains(r.Id)).ToListAsync();
            //foreach(var  roleId in list)
            //{
            //    var roleInfo = await roleInfoRepository.LoadEntities(r => r.Id == roleId).FirstOrDefaultAsync();
            //    userInfo.RoleInfos.Add(roleInfo);
            //}
            foreach(var role in roles)
            {
                userInfo.RoleInfos.Add(role);
            }
            return true;



        }


        /// <summary>
        /// 获取员工的权限信息（权限编码）
        /// </summary>
        /// <param name="userInfo"></param>
        /// <returns></returns>
       public async Task<Dictionary<string, List<string>>> GetUserPermissions(UserInfo userInfo)
        {
           await userInfoRepository.LoadEntities(u => u.Id == userInfo.Id).Include(u => u.RoleInfos).ToListAsync();
            var userRoles = userInfo.RoleInfos;// 存储的是当前登录的员工具有的所有的角色信息。
            List<string> menus = new List<string>();
            List<string> points = new List<string>();
            List<string> apis = new List<string>();
            // 查询每个角色具有的权限编码信息
            foreach(var role in userRoles)
            {
              await  roleInfoRepository.LoadEntities(r => r.Id == role.Id).Include(r => r.PermissionInfos).ToListAsync();
                var rolePermissions = role.PermissionInfos;
                foreach(var permission in rolePermissions)
                {
                    if (permission.PermissionType == (int)PermissionTypeEnum.PermissionMenu)
                    {
                        // 菜单权限
                        menus.Add(permission.PermissionCode!);

                    }
                    else if (permission.PermissionType == (int)PermissionTypeEnum.PermissionPoint)
                    {
                        // 功能权限
                        points.Add(permission.PermissionCode!);
                    }
                    else
                    {
                        // api权限
                        apis.Add(permission.PermissionCode);
                    }
                }
            }
            var dict = new Dictionary<string, List<string>>();
            dict.Add("menus", menus.Distinct().ToList());
            dict.Add("points",points.Distinct().ToList());
            dict.Add("apis",apis.Distinct().ToList());
            return dict;
        }

        public  IQueryable<UserInfo> LoadPageEntities(UserSearch userSearch,bool isDeleted)
        {
            var temp = userInfoRepository.LoadEntities(u=>u.IsDeleted==isDeleted);
            if (!string.IsNullOrEmpty(userSearch.UserName))
            {
                temp = temp.Where(a=>a.UserName.Contains(userSearch.UserName));
            }
            if (!string.IsNullOrEmpty(userSearch.UserEmail))
            {
                temp = temp.Where(a=>a.UserEmail.Contains(userSearch.UserEmail));
            }
            userSearch.TotalCount = temp.Count();
            if (userSearch.Order)
            {
                 temp = temp.OrderBy(a=>a.Id).Skip((userSearch.PageIndex-1)*userSearch.PageSize).Take(userSearch.PageSize);
            }
            else
            {
                temp = temp.OrderByDescending(a => a.Id).Skip((userSearch.PageIndex - 1) * userSearch.PageSize).Take(userSearch.PageSize);
            }
            return temp;
  
        }



    }
}
