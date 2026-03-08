using BDK.Backend.Business.Abstract;
using BDK.Backend.Business.Concrete;
using BDK.Backend.Core.Entities;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace BDK.Backend.WebAPI.Controllers.Expense
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [AllowAnonymous]
    public class ExpenseController(IExpenseService _expenseService) : ODataController
    {
        [EnableQuery(EnsureStableOrdering = false, PageSize = 100)]
        [ProducesResponseType(typeof(ExpenseVm), 200)]
        public IActionResult Get()
        {
            var result = _expenseService.GetListQueryableOdata();
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [HttpDelete("ActiveStatusChange")]
        public IActionResult ActiveStatusChange(Guid id)
        {
            var result = _expenseService.ActiveStatusChange(id);
            if (result.Data == null)
                throw new NotFoundException(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete]
        public IActionResult Delete(Guid id)
        {
            var result = _expenseService.Delete(id);
            if (result.Data == null)
                throw new NotFoundException(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("Add")]
        public IActionResult Post(ExpenseAddDto expense)
        {
            var result = _expenseService.Add(expense);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [HttpPut("Update")]
        public IActionResult Put(ExpenseUpdateDto expenseUpdateDto)
        {
            var result = _expenseService.Update(expenseUpdateDto);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [ProducesResponseType(typeof(ExpenseVm), 200)]
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(Guid id)
        {
            var result = _expenseService.GetById(id);
            if (result.Data == null)
                throw new NotFoundException(id);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }
    }
}
