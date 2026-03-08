using BDK.Backend.Business.Abstract;
using BDK.Backend.Entities.Vms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace BDK.Backend.WebAPI.Controllers.InventoryTracking
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [AllowAnonymous]
    public class InventoryReportController(IInventoryReportService _inventoryReportService) : ODataController
    {
        [EnableQuery(EnsureStableOrdering = false, PageSize = 100)]
        [ProducesResponseType(typeof(InventoryReportVm), 200)]
        public IActionResult Get()
        {
            var result = _inventoryReportService.GetListQueryableOdata();
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }
    }
}
