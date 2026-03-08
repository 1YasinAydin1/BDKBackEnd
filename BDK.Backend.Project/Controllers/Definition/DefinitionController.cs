using BDK.Backend.Business.Abstract;
using BDK.Backend.Core.Entities;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace BDK.Backend.WebAPI.Controllers.Definition
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [AllowAnonymous]
    public class DefinitionController(IDefinitionService _definitionService) : ODataController
    {

        [EnableQuery(EnsureStableOrdering = false, PageSize = 100)]
        [ProducesResponseType(typeof(DefinitionVm), 200)]
        public IActionResult Get()
        {
            var result = _definitionService.GetListQueryableOdata();
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpPost("Add")]
        public IActionResult Post(DefinitionAddDto definitionAddDto)
        {
            var result = _definitionService.Add(definitionAddDto);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [HttpDelete("ActiveStatusChange")]
        public IActionResult ActiveStatusChange(Guid id)
        {
            var result = _definitionService.ActiveStatusChange(id);
            if (result.Data == null && !string.IsNullOrEmpty(result.Message))
                return StatusCode(result.StatusCode, result);
            if (result.Data == null)
                throw new NotFoundException(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete]
        public IActionResult Delete(Guid id)
        {
            var result = _definitionService.Delete(id);
            if (result.Data == null && !string.IsNullOrEmpty(result.Message))
                return StatusCode(result.StatusCode, result);
            if (result.Data == null)
                throw new NotFoundException(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("Update")]
        public IActionResult Put(DefinitionUpdateDto definitionUpdateDto)
        {
            var result = _definitionService.Update(definitionUpdateDto);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [ProducesResponseType(typeof(DefinitionVm), 200)]
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(Guid id)
        {
            var result = _definitionService.GetById(id);
            if (result.Data == null)
                throw new NotFoundException(id);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }
    }
}
