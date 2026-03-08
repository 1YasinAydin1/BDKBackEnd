using BDK.Backend.Core.DataAccess.Concrete;
using BDK.Backend.Core.Helpers;
using BDK.Backend.DataAccess.Abstract.Repository;
using BDK.Backend.DataAccess.Concrete.Contexts;
using BDK.Backend.Entities.Concrete;

namespace BDK.Backend.DataAccess.Concrete.Repositories
{
    public class InventoryReportRepository : GenericRepository<InventoryReport>, IInventoryReportRepository
    {
        public InventoryReportRepository(BDKContext context, IHttpAccessorHelper httpAccessorHelper) : base(context, httpAccessorHelper)
        {
        }
    }
}
