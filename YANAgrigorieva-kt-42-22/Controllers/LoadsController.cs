using YANAgrigorieva_kt_42_22.Interfaces.LoadInterfaces;
using YANAgrigorieva_kt_42_22.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using YANAgrigorieva_kt_42_22.Filters.LoadFilters;

namespace YANAgrigorieva_kt_42_22.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LoadsController : ControllerBase
    {
        private readonly ILoadService _loadService;

        public LoadsController(ILoadService loadService)
        {
            _loadService = loadService;
        }

        [HttpPost("get")]
        public async Task<IActionResult> GetLoadsAsync(
            [FromBody] LoadFilter filter,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var loads = await _loadService.GetLoadsAsync(filter, cancellationToken);
                return Ok(loads);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddLoadAsync(
            [FromBody] Load load,
            CancellationToken cancellationToken = default)
        {
            try
            {
                await _loadService.AddLoadAsync(load, cancellationToken);
                return Ok("Нагрузка успешно добавлена.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateLoadAsync(
            [FromBody] Load load,
            CancellationToken cancellationToken = default)
        {
            try
            {
                await _loadService.UpdateLoadAsync(load, cancellationToken);
                return Ok("Нагрузка успешно обновлена.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("delete/{loadId}")]
        public async Task<IActionResult> DeleteLoadAsync(
            int loadId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                await _loadService.DeleteLoadAsync(loadId, cancellationToken);
                return Ok("Нагрузка успешно удалена.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}