using BDK.Backend.Core.DataAccess.Concrete;
using BDK.Backend.Core.Helpers;
using BDK.Backend.DataAccess.Abstract.Repository;
using BDK.Backend.DataAccess.Concrete.Contexts;
using BDK.Backend.Entities.Concrete;

namespace BDK.Backend.DataAccess.Concrete.Repositories
{
    public class ProgressPaymentRepository : GenericRepository<ProgressPayment>, IProgressPaymentRepository
    {
        public ProgressPaymentRepository(BDKContext context, IHttpAccessorHelper httpAccessorHelper) : base(context, httpAccessorHelper)
        {
        }
    }
}
