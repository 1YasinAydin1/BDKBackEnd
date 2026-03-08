using BDK.Backend.Business.Abstract;
using BDK.Backend.Business.Concrete;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Vms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace BDK.Backend.WebAPI.Controllers.FileManagement
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [AllowAnonymous]
    public class FileManagementController(IFileManagementService _fileManagementService) : ODataController
    {
        [HttpGet("GetFile")]
        public IActionResult GetFile(Guid id)
        {
            var result = _fileManagementService.GetFile(id);
            if (result.Success)
            {
                var stream = System.IO.File.OpenRead(result.Data.path);
                var fileName = result.Data.path.Split("Pdfs\\")[1];
                var extension = Path.GetExtension(fileName).ToLowerInvariant();
                var contentType = extension switch
                {
                    ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    ".xls" => "application/vnd.ms-excel",
                    _ => "application/pdf"
                };

                return File(stream, contentType, fileName);
            }
            return BadRequest(result.Message);
        }

        [EnableQuery(EnsureStableOrdering = false, PageSize = 100)]
        [ProducesResponseType(typeof(FileManagementVm), 200)]
        public IActionResult Get()
        {
            var result = _fileManagementService.GetListQueryableOdata();
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }
    }
}
