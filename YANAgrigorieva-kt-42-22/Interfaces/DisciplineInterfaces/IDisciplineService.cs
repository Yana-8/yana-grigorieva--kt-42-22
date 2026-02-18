using YANAgrigorieva_kt_42_22.Filters.DisciplineFilters;
using System.Threading;
using System.Threading.Tasks;
using YANAgrigorieva_kt_42_22.Models;

namespace YANAgrigorieva_kt_42_22.Interfaces.DisciplineInterfaces
{
    public interface IDisciplineService
    {
        Task<string[]> GetDisciplinesAsync(DisciplineFilter filter, CancellationToken cancellationToken = default);
        Task AddDisciplineAsync(Discipline discipline, CancellationToken cancellationToken = default);
        Task UpdateDisciplineAsync(Discipline discipline, CancellationToken cancellationToken = default);
        Task DeleteDisciplineAsync(int disciplineId, CancellationToken cancellationToken = default);
    }
}