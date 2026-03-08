using BDK.Backend.Core.Utilities;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;
using Microsoft.AspNetCore.Http;

namespace BDK.Backend.Business.Abstract
{
    public interface IProgressPaymentService
    {
        IDataResult<ProgressPayment> Add(ProgressPaymentAddDto progressPayment);
        IDataResult<ProgressPayment> ActiveStatusChange(Guid id);
        IDataResult<IQueryable<ProgressPaymentVm>> GetListQueryableOdata();
        IDataResult<ProgressPaymentVm> GetById(Guid id);
        IDataResult<ProgressPayment> Update(ProgressPaymentUpdateDto progressPayment);
        IDataResult<ProgressPayment> Delete(Guid id);
    }
}
