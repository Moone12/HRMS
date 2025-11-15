using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cms.Entity.Search
{
    public class PermissionSearch:BaseSearch
    {
        public string? PermissionName { get; set; }

        public string? PermissionDescription { get; set; }  
    }
}
