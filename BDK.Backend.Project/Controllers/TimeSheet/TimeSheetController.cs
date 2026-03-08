using BDK.Backend.Business.Abstract;
using BDK.Backend.Business.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace BDK.Backend.WebAPI.Controllers.TimeSheet
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [AllowAnonymous]
    public class TimeSheetController(ITimeSheetService _timeSheetService) : ODataController
    {
        [EnableQuery(EnsureStableOrdering = false)]
        [ProducesResponseType(typeof(TimeSheetVm), 200)]
        public IActionResult Get([FromQuery] Guid locationId)
        {
            var result = _timeSheetService.GetListQueryableOdata(locationId);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [HttpPost("Add")]
        public IActionResult Post(TimeSheetAddDto addDto)
        {
            var result = _timeSheetService.Add(addDto);
            if (result.Success)
                return Ok(result.Data);
            return StatusCode(result.StatusCode, result);
        }

    }
}
