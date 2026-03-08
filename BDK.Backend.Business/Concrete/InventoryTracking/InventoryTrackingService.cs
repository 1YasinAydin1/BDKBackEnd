using AutoMapper;
using BDK.Backend.Business.Abstract;
using BDK.Backend.Core.Helpers;
using BDK.Backend.Core.Utilities;
using BDK.Backend.DataAccess.Abstract.Repository;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;
using BDK.Backend.Project.Communication.EmailManager;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BDK.Backend.Business.Concrete
{
    public class InventoryTrackingService(IInventoryTrackingRepository _inventoryTrackingRepository,
                                          IMapper _mapper,
                                          IHttpAccessorHelper _httpAccessorHelper,
                                          IEmailManager _emailManager,
                                          IUserService _userService,
                                          IInventoryReportService _inventoryReportService) : IInventoryTrackingService
    {
        public IDataResult<InventoryTracking> Add(InventoryTrackingAddDto inventoryTrackingAddDto)
        {
            var dto = _mapper.Map<InventoryTracking>(inventoryTrackingAddDto);
            dto.InventoryUsers = inventoryTrackingAddDto.UserIds
            .Distinct()
            .Select(userId => new InventoryUsers
            {
                UserId = userId,
                InventoryTracking = dto,
                AddUserId = _httpAccessorHelper.GetUserId(),
                TenantId = _httpAccessorHelper.GetTenantId(),
                AddDate = DateTime.Now
            }).ToList();

            var result = _inventoryTrackingRepository.Add(dto, true);
            _inventoryReportService.Add(new InventoryReportAddDto()
            {
                Increase = inventoryTrackingAddDto.Quantity,
                InventoryId = result.Data.Id
            });

            return new SuccessDataResult<InventoryTracking>(result.Data);
        }

        public IDataResult<InventoryTracking> ActiveStatusChange(Guid id)
        {
            var model = _inventoryTrackingRepository.GetByIdWithPassive(id);
            model.IsActive = !model.IsActive;
            _inventoryTrackingRepository.Update(model);
            return new SuccessDataResult<InventoryTracking>(model);
        }

        public IDataResult<InventoryTracking> Delete(Guid id)
        {
            var model = _inventoryTrackingRepository.GetByIdWithPassive(id);
            _inventoryTrackingRepository.Delete(model);
            return new SuccessDataResult<InventoryTracking>(model);
        }

        public IDataResult<InventoryTrackingVm> GetById(Guid id)
        {
            IQueryable<InventoryTracking> results =
                _inventoryTrackingRepository.GetAllForOdataWithoutLoginWithPassive()
                .Where(i => i.Id == id);
            var dtoList = _mapper.ProjectTo<InventoryTrackingVm>(results);
            return new SuccessDataResult<InventoryTrackingVm>(dtoList.FirstOrDefault());
        }

        public IDataResult<IQueryable<InventoryTrackingVm>> GetListQueryableOdata()
        {
            IQueryable<InventoryTracking> inventoryTrackings = _inventoryTrackingRepository.GetAllForOdataWithoutLoginWithPassive();
            var dtoList = _mapper.ProjectTo<InventoryTrackingVm>(inventoryTrackings);
            return new SuccessDataResult<IQueryable<InventoryTrackingVm>>(dtoList);
        }

        public IDataResult<InventoryTracking> Update(InventoryTrackingUpdateDto updateDto)
        {
            var entity = _inventoryTrackingRepository.GetById(updateDto.Id);

            bool control = entity.MinQuantity > updateDto.Quantity;
            decimal qui = entity.Quantity - updateDto.Quantity;
            bool reportControl = entity.Quantity > updateDto.Quantity;
            _mapper.Map(updateDto, entity);
            _inventoryTrackingRepository.Update(entity);

            _inventoryReportService.Add(new InventoryReportAddDto()
            {
                Decrease = reportControl ? qui : 0,
                Increase = reportControl ? 0 : Math.Abs(qui),
                InventoryId = entity.Id
            });

            if (control)
            {
                entity = _inventoryTrackingRepository.GetAllForOdataWithoutLoginWithPassive()
                .Include(i => i.SubProductType)
                .Include(i => i.InventoryUsers)
                .ThenInclude(i => i.User)
                .FirstOrDefault(i => i.Id == updateDto.Id);

                var user = _userService.GetById(_httpAccessorHelper.GetUserId());
                _emailManager.SendInventoryNotificationPasswordEmail(
                    new InventoryTrackingNotificationDto()
                    {
                        UserName = user.Data.CompoundNoun,
                        CurrentQuantity = updateDto.Quantity.ToString("N"),
                        InventoryName = entity.SubProductType.Name + " - " + entity.SubProductType.Definition_,
                        MinQuantity = entity.MinQuantity.ToString(),
                        Quantity = qui.ToString(),
                        Emails = entity.InventoryUsers.Select(i => i.User.Email).ToList(),
                        OldQuantity = (qui + updateDto.Quantity).ToString()
                    });
            }

            return new SuccessDataResult<InventoryTracking>(entity);
        }
    }
}
