using YANAgrigorieva_kt_42_22.Interfaces.DepartmentInterfaces;
using YANAgrigorieva_kt_42_22.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using YANAgrigorieva_kt_42_22.Filters.DepartmentFilters;

namespace YANAgrigorieva_kt_42_22.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DepartmentsController : ControllerBase
    {
        private readonly ILogger<DepartmentsController> _logger;
        private readonly IDepartmentService _departmentService;

        public DepartmentsController(ILogger<DepartmentsController> logger, IDepartmentService departmentService)
        {
            _logger = logger;
            _departmentService = departmentService;
        }

        [HttpGet("get", Name = "GetDepartments")]
        public async Task<IActionResult> GetDepartmentsAsync(
            [FromQuery] DepartmentFilter filter,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var departments = await _departmentService.GetDepartmentsAsync(filter, cancellationToken);
                return Ok(departments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка кафедр");
                return StatusCode(500, $"Внутренняя ошибка сервера: {ex.Message}");
            }
        }

        [HttpPost("get-by-head", Name = "GetDisciplinesByHead")]
        public async Task<IActionResult> GetDisciplinesByHeadAsync(
            [FromBody] DepartmentHeadFilter filter,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var disciplines = await _departmentService.GetDisciplinesByHeadLastNameAsync(filter, cancellationToken);
                return Ok(disciplines);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении дисциплин по заведующему");
                return StatusCode(500, $"Внутренняя ошибка сервера: {ex.Message}");
            }
        }

        [HttpPost("add", Name = "AddDepartment")]
        public async Task<IActionResult> AddDepartmentAsync(
            [FromBody] Department department,
            CancellationToken cancellationToken = default)
        {
            try
            {
                await _departmentService.AddDepartmentAsync(department, cancellationToken);
                return Ok("Кафедра успешно добавлена.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении кафедры");
                return StatusCode(500, $"Внутренняя ошибка сервера: {ex.Message}");
            }
        }

        [HttpPut("update", Name = "UpdateDepartment")]
        public async Task<IActionResult> UpdateDepartmentAsync(
            [FromBody] Department department,
            CancellationToken cancellationToken = default)
        {
            try
            {
                await _departmentService.UpdateDepartmentAsync(department, cancellationToken);
                return Ok("Кафедра успешно обновлена.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обновлении кафедры");
                return StatusCode(500, $"Внутренняя ошибка сервера: {ex.Message}");
            }
        }

        [HttpDelete("delete/{departmentId}", Name = "DeleteDepartment")]
        public async Task<IActionResult> DeleteDepartmentAsync(
            int departmentId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _departmentService.DeleteDepartmentAsync(departmentId, cancellationToken);

                if (!result)
                {
                    return NotFound("Кафедра не найдена.");
                }

                return Ok("Кафедра успешно удалена.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении кафедры");
                return StatusCode(500, $"Внутренняя ошибка сервера: {ex.Message}");
            }
        }
    }
}