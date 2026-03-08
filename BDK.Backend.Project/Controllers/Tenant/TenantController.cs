using BDK.Backend.Business.Abstract;
using BDK.Backend.Entities.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BDK.Backend.WebAPI.Controllers.Tenant
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [AllowAnonymous]
    public class TenantController(ITenantService _tenantService) : ControllerBase
    {

        [HttpPost("TenantRegisterWithUser")]
        public IActionResult TenantRegister(TenantAddDto tenantModel)
        {
            var result = _tenantService.AddWithUser(tenantModel);
            return StatusCode(result.StatusCode, result);
        }
    }
}
