using YANAgrigorieva_kt_42_22.Interfaces.DisciplineInterfaces;
using YANAgrigorieva_kt_42_22.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using YANAgrigorieva_kt_42_22.Filters.DisciplineFilters;

namespace YANAgrigorieva_kt_42_22.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DisciplinesController : ControllerBase
    {
        private readonly IDisciplineService _disciplineService;

        public DisciplinesController(IDisciplineService disciplineService)
        {
            _disciplineService = disciplineService;
        }

        [HttpPost("get")]
        public async Task<IActionResult> GetDisciplinesAsync(
            [FromBody] DisciplineFilter filter,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var disciplines = await _disciplineService.GetDisciplinesAsync(filter, cancellationToken);
                return Ok(disciplines);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddDisciplineAsync(
            [FromBody] Discipline discipline,
            CancellationToken cancellationToken = default)
        {
            try
            {
                await _disciplineService.AddDisciplineAsync(discipline, cancellationToken);
                return Ok("Дисциплина успешно добавлена.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateDisciplineAsync(
            [FromBody] Discipline discipline,
            CancellationToken cancellationToken = default)
        {
            try
            {
                await _disciplineService.UpdateDisciplineAsync(discipline, cancellationToken);
                return Ok("Дисциплина успешно обновлена.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("delete/{disciplineId}")]
        public async Task<IActionResult> DeleteDisciplineAsync(
            int disciplineId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                await _disciplineService.DeleteDisciplineAsync(disciplineId, cancellationToken);
                return Ok("Дисциплина успешно удалена.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}