using AutoMapper;
using BDK.Backend.Business.Abstract;
using BDK.Backend.Core.Helpers;
using BDK.Backend.Core.Utilities;
using BDK.Backend.DataAccess.Abstract.Repository;
using BDK.Backend.DataAccess.Concrete.Repositories;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Enums;
using BDK.Backend.Entities.Vms;
using BDK.Backend.Project.Communication.EmailManager;
using Microsoft.EntityFrameworkCore;
using System;

namespace BDK.Backend.Business.Concrete
{
    public class TaskManagementService(ITaskManagementRepository _taskManagementRepository,
                                       IHttpAccessorHelper _httpAccessorHelper,
                                       IMapper _mapper,
                                       IEmailManager _emailManager,
                                       IUserService _userService) : ITaskManagementService
    {
        public IDataResult<TaskManagement> Add(TaskManagementAddDto addDto)
        {
            var tasks = _taskManagementRepository.GetAllForOdataWithoutLoginWithPassive();
            var dto = _mapper.Map<TaskManagement>(addDto);
            dto.TaskCode = tasks.Any() ? (tasks.Max(t => t.TaskCode) + 1) : 1000;
            dto.TaskUsers = addDto.UserIds
            .Distinct()
            .Select(userId => new TaskUsers
            {
                UserId = userId,
                TaskManagement = dto,
                AddUserId = _httpAccessorHelper.GetUserId(),
                TenantId = _httpAccessorHelper.GetTenantId(),
                AddDate = DateTime.Now
            }).ToList();

            var result = _taskManagementRepository.Add(dto, true);
            return new SuccessDataResult<TaskManagement>(result.Data);
        }

        public IDataResult<TaskManagement> Delete(Guid id)
        {
            var model = _taskManagementRepository.GetByIdWithPassive(id);
            _taskManagementRepository.Delete(model);
            return new SuccessDataResult<TaskManagement>(model);
        }

        public IDataResult<TaskManagementVm> GetById(Guid id)
        {
            IQueryable<TaskManagement> results =
               _taskManagementRepository.GetAllForOdataWithoutLoginWithPassive()
               .Where(i => i.Id == id);
            var dtoList = _mapper.ProjectTo<TaskManagementVm>(results);
            return new SuccessDataResult<TaskManagementVm>(dtoList.FirstOrDefault());
        }

        public IDataResult<IQueryable<TaskManagementVm>> GetListQueryableOdata()
        {
            IQueryable<TaskManagement> inventoryTrackings = _taskManagementRepository.GetAllForOdataWithoutLoginWithPassive().Include(i => i.TaskUsers);
            var dtoList = _mapper.ProjectTo<TaskManagementVm>(inventoryTrackings);
            return new SuccessDataResult<IQueryable<TaskManagementVm>>(dtoList);
        }

        public IDataResult<TaskManagement> Update(TaskManagementUpdateDto updateDto)
        {
            var entity = _taskManagementRepository.GetAllForOdataWithoutLoginWithPassive()
                                                  .Include(i => i.TaskUsers).ThenInclude(i => i.User)
                                                  .First(i => i.Id == updateDto.Id);
            byte oldStatus = (byte)entity.Status;
            _mapper.Map(updateDto, entity);
            _taskManagementRepository.Update(entity);
            var user = _userService.GetById(_httpAccessorHelper.GetUserId());
            if (!user.Data.IsAdmin)
                _emailManager.SendTaskManagementNotificationUpdateEmail(new TaskManagementNotificationDto()
                {
                    UserName = user.Data.CompoundNoun,
                    TaskCode = "BDK-" + entity.TaskCode,
                    JobDesc = entity.JobDescription,
                    OldStatus = oldStatus,
                    Status = updateDto.Status ?? 0,
                    Explanation = updateDto.Explanation,
                    Emails = entity.TaskUsers.Select(i => i.User.Email).ToList(),
                });
            return new SuccessDataResult<TaskManagement>(entity);
        }

    }
}
