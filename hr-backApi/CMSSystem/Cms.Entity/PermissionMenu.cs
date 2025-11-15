using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cms.Entity
{
    /// <summary>
    /// 菜单权限,菜单名称在PermissionInfo模型中已经声明了
    /// </summary>
    public class PermissionMenu : BaseEntity<int>
    {
        // 菜单图标
        public string? MenuIcon { get; set; }

        //排序
        public string? MenunOrder { get; set; }

        public string? ApiMethod { get; set; }
        //-----------------添加了PermissionInfo
        public PermissionInfo? PermissionInfo { get; set; }
        //---------------显式的指定外键
        public int PermissionId { get; set; }

    }
}
