using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cms.Entity
{
    /// <summary>
    /// 功能权限，就是对页面中的按钮进行控制
    /// </summary>
    public class PermissionPoint : BaseEntity<long>
    {
        /// <summary>
        /// 按钮的样式
        /// </summary>
        public string? PointClass { get; set; }
        /// <summary>
        /// 按钮的图标
        /// </summary>
        public string? PointIcon { get; set; }

        /// <summary>
        /// 按钮的状态
        /// </summary>
        public int PointStatus { get; set; }

        public string? ApiMethod { get; set; }
        //-----------------添加了PermissionInfo
        public PermissionInfo? PermissionInfo { get; set; }
        //---------------显式的指定外键
        public int PermissionId { get; set; }
    }
}
