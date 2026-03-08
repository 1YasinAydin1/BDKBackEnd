using BDK.Backend.Business.Abstract;
using BDK.Backend.Business.Concrete;
using BDK.Backend.Core.Entities;
using BDK.Backend.Entities.Dtos;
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
    public class InventoryTrackingController(IInventoryTrackingService _inventoryTrackingService) : ODataController
    {
        [EnableQuery(EnsureStableOrdering = false, PageSize = 100)]
        [ProducesResponseType(typeof(InventoryTrackingVm), 200)]
        public IActionResult Get()
        {
            var result = _inventoryTrackingService.GetListQueryableOdata();
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [HttpDelete]
        public IActionResult Delete(Guid id)
        {
            var result = _inventoryTrackingService.Delete(id);
            if (result.Data == null)
                throw new NotFoundException(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("ActiveStatusChange")]
        public IActionResult ActiveStatusChange(Guid id)
        {
            var result = _inventoryTrackingService.ActiveStatusChange(id);
            if (result.Data == null)
                throw new NotFoundException(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("Add")]
        public IActionResult Post(InventoryTrackingAddDto inventoryTrackingAddDto)
        {
            var result = _inventoryTrackingService.Add(inventoryTrackingAddDto);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [ProducesResponseType(typeof(ExpenseVm), 200)]
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(Guid id)
        {
            var result = _inventoryTrackingService.GetById(id);
            if (result.Data == null)
                throw new NotFoundException(id);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [HttpPut("Update")]
        public IActionResult Put(InventoryTrackingUpdateDto updateDto)
        {
            var result = _inventoryTrackingService.Update(updateDto);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }
    }
}
