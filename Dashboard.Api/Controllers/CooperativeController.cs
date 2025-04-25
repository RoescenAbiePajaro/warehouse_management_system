using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Dashboard.Api.Data;
using Dashboard.Model;
using Dashboard.Api.Services;
using Microsoft.Extensions.Primitives;

namespace Dashboard.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CooperativeController : ControllerBase
    {
        private readonly ICooperative iController;
        public CooperativeController(ICooperative iController)
        {
            this.iController = iController;
        }

        [HttpGet("GetList")]
        public async Task<ActionResult> GetList()
        {
            try
            {
                var queryString = Request.Query;
                StringValues sSkip, sTake, sFilter, sSort;
                int skip = (queryString.TryGetValue("$skip", out sSkip)) ? Convert.ToInt32(sSkip[0]) : 0;
                int top = (queryString.TryGetValue("$top", out sTake)) ? Convert.ToInt32(sTake[0]) : 0;
                string filter = (queryString.TryGetValue("$filter", out sFilter)) ? sFilter[0] : null;
                string sort = (queryString.TryGetValue("$orderby", out sSort)) ? sSort[0] : null;
                bool hasInlineCount = queryString.Keys.Contains("$inlinecount");

                IEnumerable<Cooperative> items;
                int count = 0;
                (items, count) = await iController.GetList(filter, hasInlineCount, skip, top, sort);
                if (hasInlineCount)
                {
                    return Ok(new { Items = items, Count = count });
                }
                else
                {
                    return Ok(items);
                }
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpGet("GetDetails/{id:int}")]
        public async Task<ActionResult<Cooperative>> GetDetails(int id)
        {
            try
            {
                var result = await iController.GetDetails(id);
                if (result == null)
                {
                    return NotFound();
                }
                return result;
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpPut("Update")]
        public async Task<ActionResult<Cooperative>> Update(Cooperative updatedRecord)
        {
            try
            {

                var toUpdate = await iController.GetDetails(updatedRecord.Id);

                if (toUpdate == null)
                {
                    return NotFound($"Record Id:{updatedRecord.Id} not found.");
                }

                return await iController.Update(updatedRecord);

            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult<Cooperative>> Add(Cooperative newRecord)
        {
            try
            {
                if (newRecord == null)
                {
                    return BadRequest();
                }

                var created = await iController.Add(newRecord);
                return CreatedAtAction(nameof(GetDetails), new { id = created.Id }, created);

            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }

        }

        [HttpPost("Delete")]
        public async Task<ActionResult<Cooperative>> Delete(Cooperative deletedRecord)
        {
            try
            {
                var toDelete = await iController.GetDetails(deletedRecord.Id);
                if (toDelete == null)
                {
                    return NotFound($"Record Id:{deletedRecord.Id} not found.");
                }

                return await iController.Delete(deletedRecord);

            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpGet("CheckNameExistence/{name}")]
        public async Task<ActionResult<bool>> CheckNameExistence(string name)
        {
            try
            {
                return await iController.CheckNameExistence(name);
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpGet("CheckNameExistenceById/{id:int}/{name}")]
        public async Task<ActionResult<bool>> CheckNameExistenceById(int id, string name)
        {
            try
            {
                return await iController.CheckNameExistenceById(id, name);
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }
    }
}
