using AutoMapper;
using BDK.Backend.Business.Abstract;
using BDK.Backend.Core.Utilities;
using BDK.Backend.DataAccess.Abstract.Repository;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Concrete
{
    public class InventoryReportService(IInventoryReportRepository _inventoryReportRepository,
                                        IMapper _mapper) : IInventoryReportService
    {
        public IDataResult<bool> Add(InventoryReportAddDto report)
        {
            var date = DateTime.Now;
            var startOfMonth = new DateTime(date.Date.Year, date.Date.Month, 1);
            var endOfMonth = startOfMonth.AddMonths(1).AddTicks(-1);

            var entity = _inventoryReportRepository.GetAll()
                         .Where(i => i.InventoryId == report.InventoryId &&
                                              i.AddDate >= startOfMonth &&
                                              i.AddDate <= endOfMonth).FirstOrDefault();
            if (entity == null)
            {
                var dto = _mapper.Map<InventoryReport>(report);
                _inventoryReportRepository.Add(dto);
            }
            else
            {
                entity.Increase += report.Increase;
                entity.Decrease += report.Decrease;
                _inventoryReportRepository.Update(entity);
            }

            return new SuccessDataResult<bool>(true);
        }

        public IDataResult<IQueryable<InventoryReportVm>> GetListQueryableOdata()
        {
            IQueryable<InventoryReport> inventoryReports = _inventoryReportRepository.GetAllForOdataWithoutLoginWithPassive();
            var dtoList = _mapper.ProjectTo<InventoryReportVm>(inventoryReports);
            return new SuccessDataResult<IQueryable<InventoryReportVm>>(dtoList);
        }
    }
}
