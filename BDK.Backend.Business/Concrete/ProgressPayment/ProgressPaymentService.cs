using AutoMapper;
using BDK.Backend.Business.Abstract;
using BDK.Backend.Core.Utilities;
using BDK.Backend.Core.Utilities.Results;
using BDK.Backend.DataAccess.Abstract.Repository;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace BDK.Backend.Business.Concrete
{
    public class ProgressPaymentService(IProgressPaymentRepository _progressPaymentRepository,
                                        IMapper _mapper,
                                        IFileManagementService _fileManagementService) : IProgressPaymentService
    {
        public IDataResult<IQueryable<ProgressPaymentVm>> GetListQueryableOdata()
        {
            IQueryable<ProgressPayment> progressPayments = _progressPaymentRepository.GetAllForOdataWithoutLoginWithPassive().Include(i => i.FileManagement);
            var dtoList = _mapper.ProjectTo<ProgressPaymentVm>(progressPayments);
            return new SuccessDataResult<IQueryable<ProgressPaymentVm>>(dtoList);
        }

        public IDataResult<ProgressPayment> ActiveStatusChange(Guid id)
        {
            var model = _progressPaymentRepository.GetByIdWithPassive(id);
            model.IsActive = !model.IsActive;
            _progressPaymentRepository.Update(model);
            return new SuccessDataResult<ProgressPayment>(model);
        }

        public IDataResult<ProgressPayment> Delete(Guid id)
        {
            var model = _progressPaymentRepository.GetByIdWithPassive(id);
            _progressPaymentRepository.Delete(model);
            return new SuccessDataResult<ProgressPayment>(model);
        }

        public IDataResult<ProgressPayment> Add(ProgressPaymentAddDto progressPayment)
        {
            var fileResult = _fileManagementService.Add(progressPayment.file, Entities.Enums.BdkModuleEnum.ProgressPayment);
            if (fileResult.Success)
            {
                var proggressPaymentCreate = _mapper.Map<ProgressPayment>(progressPayment);
                proggressPaymentCreate.FileManagementId = fileResult.Data.Id;

                var progressPaymentResult = _progressPaymentRepository.Add(proggressPaymentCreate);
                if (progressPaymentResult.Success)
                    return new SuccessDataResult<ProgressPayment>(progressPaymentResult.Data);
                else
                    return new ErrorDataResult<ProgressPayment>("Hakediş Oluşturulamadı");

            }
            return new ErrorDataResult<ProgressPayment>("Dosya Okunamadı");
        }

        public IDataResult<ProgressPayment> Update(ProgressPaymentUpdateDto progressPayment)
        {
            var entity = _progressPaymentRepository.GetById(progressPayment.Id);
            _mapper.Map(progressPayment, entity);
            _progressPaymentRepository.Update(entity);
            return new SuccessDataResult<ProgressPayment>(entity);
        }

        public IDataResult<ProgressPaymentVm> GetById(Guid id)
        {
            var result = _progressPaymentRepository.GetById(id);
            var dto = _mapper.Map<ProgressPaymentVm>(result);
            return new SuccessDataResult<ProgressPaymentVm>(dto);
        }
    }
}
