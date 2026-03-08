using BDK.Backend.Business.Abstract;
using BDK.Backend.Core.Entities;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace BDK.Backend.WebAPI.Controllers.Definition
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeDefinitionController(IEmployeeDefinitionService _employeeDefinitionService) : ODataController
    {

        [EnableQuery(EnsureStableOrdering = false, PageSize = 100)]
        [ProducesResponseType(typeof(EmployeeDefinitionVm), 200)]
        public IActionResult Get()
        {
            var result = _employeeDefinitionService.GetListQueryableOdata();
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpPost("Add")]
        public IActionResult Post(EmployeeDefinitionAddDto definitionAddDto)
        {
            var result = _employeeDefinitionService.Add(definitionAddDto);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }
        [HttpDelete]
        public IActionResult Delete(Guid id)
        {
            var result = _employeeDefinitionService.Delete(id);
            if (result.Data == null && !string.IsNullOrEmpty(result.Message))
                return StatusCode(result.StatusCode, result);
            if (result.Data == null)
                throw new NotFoundException(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("Update")]
        public IActionResult Update(EmployeeDefinitionUpdateDto definitionUpdateDto)
        {
            var result = _employeeDefinitionService.Update(definitionUpdateDto);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [HttpPost("UpdateExit")]
        public IActionResult UpdateExit(EmployeeDefinitionExitUpdateDto definitionUpdateDto)
        {
            var result = _employeeDefinitionService.UpdateExit(definitionUpdateDto);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }
        
        [ProducesResponseType(typeof(EmployeeDefinitionVm), 200)]
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(Guid id)
        {
            var result = _employeeDefinitionService.GetById(id);
            if (result.Data == null)
                throw new NotFoundException(id);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

    }
}
