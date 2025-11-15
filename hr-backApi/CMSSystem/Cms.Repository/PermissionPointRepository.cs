using Cms.Entity;
using Cms.EntityFrameworkCore;
using Cms.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cms.Repository
{
    public class PermissionPointRepository : BaseRepository<PermissionPoint>, IPermissionPointRepository
    {
        public PermissionPointRepository(MyDbContext context) : base(context) { }
    }
}
