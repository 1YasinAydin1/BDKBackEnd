using BDK.Backend.Business.Abstract;
using BDK.Backend.Core.Entities;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace BDK.Backend.WebAPI.Controllers.ProgressPayment
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [AllowAnonymous]
    public class ProgressPaymentController(IProgressPaymentService _progressPaymentService) : ODataController
    {
        [EnableQuery(EnsureStableOrdering = false, PageSize = 100)]
        [ProducesResponseType(typeof(ProgressPaymentVm), 200)]
        public IActionResult Get()
        {
            var result = _progressPaymentService.GetListQueryableOdata();
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpDelete("ActiveStatusChange")]
        public IActionResult ActiveStatusChange(Guid id)
        {
            var result = _progressPaymentService.ActiveStatusChange(id);
            if (result.Data == null)
                throw new NotFoundException(id);
            return StatusCode(result.StatusCode, result);
        }
        [HttpDelete()]
        public IActionResult Delete(Guid id)
        {
            var result = _progressPaymentService.Delete(id);
            if (result.Data == null)
                throw new NotFoundException(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("Add")]
        public IActionResult Post(ProgressPaymentAddDto progressPaymentAddDto)
        {
            var result = _progressPaymentService.Add(progressPaymentAddDto);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpPut("Update")]
        public IActionResult Put(ProgressPaymentUpdateDto progressPaymentUpdateDto)
        {
            var result = _progressPaymentService.Update(progressPaymentUpdateDto);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [ProducesResponseType(typeof(ProgressPaymentVm), 200)]
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(Guid id)
        {
            var result = _progressPaymentService.GetById(id);
            if (result.Data == null)
                throw new NotFoundException(id);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }
    }
}
