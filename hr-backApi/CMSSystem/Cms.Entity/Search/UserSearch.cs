using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cms.Entity.Search
{
    public class UserSearch:BaseSearch
    {
        public string? UserName { get;set; }
        public string? UserEmail { get; set; }
    }
}
