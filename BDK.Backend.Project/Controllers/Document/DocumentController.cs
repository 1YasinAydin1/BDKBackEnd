using BDK.Backend.Business.Abstract;
using BDK.Backend.Core.Entities;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace BDK.Backend.WebAPI.Controllers.Document
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [AllowAnonymous]
    public class DocumentController(IDocumentService _documentService) : ODataController
    {
        [EnableQuery(EnsureStableOrdering = false, PageSize = 100)]
        [ProducesResponseType(typeof(DocumentVm), 200)]
        public IActionResult Get()
        {
            var result = _documentService.GetListQueryableOdata();
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [HttpDelete]
        public IActionResult Delete(Guid id)
        {
            var result = _documentService.Delete(id);
            if (result.Data == null)
                throw new NotFoundException(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("Add")]
        public IActionResult Post(DocumentAddDto document)
        {
            var result = _documentService.Add(document);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }
    }
}
