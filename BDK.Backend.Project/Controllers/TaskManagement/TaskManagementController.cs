using BDK.Backend.Business.Abstract;
using BDK.Backend.Core.Entities;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace BDK.Backend.WebAPI.Controllers.TaskManagement
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [AllowAnonymous]
    public class TaskManagementController(ITaskManagementService _taskManagementService) : ODataController
    {
        [EnableQuery(EnsureStableOrdering = false, PageSize = 100)]
        [ProducesResponseType(typeof(TaskManagementVm), 200)]
        public IActionResult Get()
        {
            var result = _taskManagementService.GetListQueryableOdata();
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [HttpDelete]
        public IActionResult Delete(Guid id)
        {
            var result = _taskManagementService.Delete(id);
            if (result.Data == null)
                throw new NotFoundException(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("Add")]
        public IActionResult Post(TaskManagementAddDto addDto)
        {
            var result = _taskManagementService.Add(addDto);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [ProducesResponseType(typeof(TaskManagementVm), 200)]
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(Guid id)
        {
            var result = _taskManagementService.GetById(id);
            if (result.Data == null)
                throw new NotFoundException(id);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [HttpPut("Update")]
        public IActionResult Put(TaskManagementUpdateDto updateDto)
        {
            var result = _taskManagementService.Update(updateDto);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

    }
}
