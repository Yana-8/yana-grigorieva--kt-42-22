using YANAgrigorieva_kt_42_22.Filters.DepartmentFilters;
using YANAgrigorieva_kt_42_22.Models;
using System.Threading;
using System.Threading.Tasks;

namespace YANAgrigorieva_kt_42_22.Interfaces.DepartmentInterfaces
{
    public interface IDepartmentService
    {
        Task<Department[]> GetDepartmentsAsync(DepartmentFilter filter, CancellationToken cancellationToken = default);

        Task<string[]> GetDisciplinesByHeadLastNameAsync(DepartmentHeadFilter filter, CancellationToken cancellationToken = default);

        Task AddDepartmentAsync(Department department, CancellationToken cancellationToken = default);

        Task UpdateDepartmentAsync(Department department, CancellationToken cancellationToken = default);

        Task<bool> DeleteDepartmentAsync(int departmentId, CancellationToken cancellationToken = default);
    }
}