using BDK.Backend.Business.Abstract;
using BDK.Backend.Business.Concrete;
using BDK.Backend.Core.Entities;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace BDK.Backend.WebAPI.Controllers.User
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [AllowAnonymous]
    public class UserController(IUserService _userService) : ODataController
    {
        [EnableQuery(EnsureStableOrdering = false, PageSize = 100)]
        [ProducesResponseType(typeof(UserVm), 200)]
        public IActionResult Get()
        {
            var result = _userService.GetListQueryableOdata();
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }


        [HttpGet("UserAdminControl")]
        [ApiExplorerSettings(IgnoreApi = false)]
        public ActionResult UserAdminControl()
        {
            var result = _userService.UserAdminControl();
            return StatusCode(result.StatusCode, result);
        }


        [HttpDelete("ActiveStatusChange")]
        public IActionResult ActiveStatusChange(Guid id)
        {
            var result = _userService.ActiveStatusChange(id);
            if (result.Data == null)
                throw new NotFoundException(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete]
        public IActionResult Delete(Guid id)
        {
            var result = _userService.Delete(id);
            if (result.Data == null)
                throw new NotFoundException(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("Add")]
        public IActionResult Post(UserAddDto user)
        {
            var result = _userService.Add(user);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [HttpPut("Update")]
        public IActionResult Put(UserUpdateDto user)
        {
            var result = _userService.Update(user);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [HttpPut("UpdateAuthority")]
        public IActionResult Put(UserUpdateAuthorityDto user)
        {
            var result = _userService.UpdateAuthority(user);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [ProducesResponseType(typeof(UserVm), 200)]
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(Guid id)
        {
            var result = _userService.GetById(id);
            if (result.Data == null)
                throw new NotFoundException(id);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

    }
}
