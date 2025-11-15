using Cms.Entity;
using Cms.Entity.Enum;
using Cms.Entity.Permission;
using Cms.Entity.Search;
using Cms.IRepository;
using Cms.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cms.Service
{
    public class PermissionInfoService : BaseService<PermissionInfo>, IPermissionInfoService
    {
        private readonly IPermissionInfoRepository _permissionInfoRepository;
        private readonly IPermissionMenuRepository _permissionMenuRepository;
        private readonly IPermissionApiRepository _permissionApiRepository;
        private readonly IPermissionPointRepository _permissionPointRepository;
        public PermissionInfoService(IPermissionInfoRepository permissionInfoRepository, IPermissionMenuRepository permissionMenuRepository, IPermissionApiRepository permissionApiRepository, IPermissionPointRepository permissionPointRepository)
        {
            base.repository = permissionInfoRepository;
            _permissionInfoRepository = permissionInfoRepository;
            _permissionMenuRepository = permissionMenuRepository;
             _permissionApiRepository = permissionApiRepository;
             _permissionPointRepository = permissionPointRepository;    
        }
        /// <summary>
        /// 实现权限信息添加
        /// </summary>
        /// <param name="permissionDto"></param>
        /// <returns></returns>
      public  Task<bool> AddPermission(PermissionDto permissionDto)
        {
            // 创建基础权限模型对象
            PermissionInfo permissionInfo = new PermissionInfo();
            permissionInfo.ParentId = permissionDto.ParentId;
            permissionInfo.PermissionCode = permissionDto.PermissionCode;
            permissionInfo.PermissionName = permissionDto.PermissionName;
            permissionInfo.PermissionType = permissionDto.PermissionType;
            permissionInfo.PermissionDescription = permissionDto.PermissionDescription;
            permissionInfo.CreateDate = DateTime.Now;
            permissionInfo.EditDate = DateTime.Now;
            permissionInfo.IsDeleted = false;
            _permissionInfoRepository.AddEntity(permissionInfo); // 注意：这里需要对PermissionInfo这个基础权限模型的信息进行保存
            bool result = false;
            switch (permissionInfo.PermissionType)
            {
                // 判断是否是菜单权限
                case (int)PermissionTypeEnum.PermissionMenu:
                    // 创建菜单权限模型对象
                    PermissionMenu permissionMenu = new PermissionMenu();
                    permissionMenu.MenuIcon = permissionDto.MenuIcon;
                    permissionMenu.MenunOrder = permissionDto.MenunOrder;
                    permissionMenu.EditDate = DateTime.Now;
                    permissionMenu.CreateDate = DateTime.Now;
                    permissionMenu.IsDeleted = false;
                    // 这里需要把基础permissionInfo模型对象赋值给permissionMenu中的PermissionInfo，才能完成一对一的操作
                    permissionMenu.PermissionInfo = permissionInfo;
                    // 把菜单权限模型对象添加到DbContext中
                    this._permissionMenuRepository.AddEntity(permissionMenu);
                    result = true;
                    break;
                // 功能权限的判断
                case (int)PermissionTypeEnum.PermissionPoint:
                    // 创建功能权限模型对象
                    PermissionPoint point = new PermissionPoint();
                    point.PointClass = permissionDto.PointClass;
                    point.PointIcon = permissionDto.PointIcon;
                    point.PointStatus = 1;
                    point.CreateDate = DateTime.Now;
                    point.EditDate = DateTime.Now;
                    point.IsDeleted = false;
                    point.PermissionInfo = permissionInfo; // 注意
                    this._permissionPointRepository.AddEntity(point); // 注意
                    result = true;
                    break;
                // 判断是否是Api权限
                case (int)PermissionTypeEnum.PermissionApi:
                    // 创建Api权限模型对象
                    PermissionApi permissionApi = new PermissionApi();
                    permissionApi.ApiMethod = permissionDto.ApiMethod;
                    permissionApi.ApiUrl = permissionDto.ApiUrl;
                    permissionApi.CreateDate = DateTime.Now;
                    permissionApi.EditDate = DateTime.Now;
                    permissionApi.IsDeleted = false;
                    permissionApi.PermissionInfo = permissionInfo;  // 注意
                    this._permissionApiRepository.AddEntity(permissionApi); // 注意
                    result = true;
                    break;
                default:

                    break;


            }
            return Task.FromResult(result);
        }

        /// <summary>
        /// 实现搜索，分页，查询权限信息
        /// </summary>
        /// <param name="permissionSearch"></param>
        /// <param name="isDeleted"></param>
        /// <returns></returns>
        public IQueryable<PermissionInfo> LoadSearchPagesEntities(PermissionSearch permissionSearch, bool isDeleted)
        {
            var temp = _permissionInfoRepository.LoadEntities(r => r.IsDeleted == isDeleted);
            if (!string.IsNullOrEmpty(permissionSearch.PermissionName))
            {
                temp = temp.Where(a => a.PermissionName.Contains(permissionSearch.PermissionName));
            }
            if (!string.IsNullOrEmpty(permissionSearch.PermissionDescription))
            {
                temp = temp.Where(a => a.PermissionDescription.Contains(permissionSearch.PermissionDescription));
            }
            permissionSearch.TotalCount = temp.Count();
            if (permissionSearch.Order)
            {
                temp = temp.OrderBy(a => a.Id).Skip((permissionSearch.PageIndex - 1) * permissionSearch.PageSize).Take(permissionSearch.PageSize);
            }
            else
            {
                temp = temp.OrderByDescending(a => a.Id).Skip((permissionSearch.PageIndex - 1) * permissionSearch.PageSize).Take(permissionSearch.PageSize);
            }
            return temp;
        }
    }
}
