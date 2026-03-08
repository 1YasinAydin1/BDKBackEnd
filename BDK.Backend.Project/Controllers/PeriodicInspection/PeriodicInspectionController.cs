using BDK.Backend.Business.Abstract;
using BDK.Backend.Core.Entities;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace BDK.Backend.WebAPI.Controllers.PeriodicInspection
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [AllowAnonymous]
    public class PeriodicInspectionController(IPeriodicInspectionService _periodicService) : ODataController
    {
        [EnableQuery(EnsureStableOrdering = false, PageSize = 100)]
        [ProducesResponseType(typeof(PeriodicInspectionVm), 200)]
        public IActionResult Get()
        {
            var result = _periodicService.GetListQueryableOdata();
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [HttpDelete]
        public IActionResult Delete(Guid id)
        {
            var result = _periodicService.Delete(id);
            if (result.Data == null)
                throw new NotFoundException(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("Add")]
        public IActionResult Post(PeriodicInspectionAddDto periodicInspection)
        {
            var result = _periodicService.Add(periodicInspection);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [HttpPut("Update")]
        public IActionResult Put(PeriodicInspectionUpdateDto periodicInspection)
        {
            var result = _periodicService.Update(periodicInspection);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [ProducesResponseType(typeof(PeriodicInspectionVm), 200)]
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(Guid id)
        {
            var result = _periodicService.GetById(id);
            if (result.Data == null)
                throw new NotFoundException(id);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [HttpPost("CriticalControl")]
        public IActionResult CriticalControl()
        {
            var result = _periodicService.CriticalControl();
            if (result.Success)
                return Ok(result);
            return BadRequest(result.Message);
        }
    }
}
