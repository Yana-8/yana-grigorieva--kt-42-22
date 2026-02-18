using YANAgrigorieva_kt_42_22.Database;
using YANAgrigorieva_kt_42_22.Filters.DepartmentFilters;
using YANAgrigorieva_kt_42_22.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace YANAgrigorieva_kt_42_22.Interfaces.DepartmentInterfaces
{
    public class DepartmentService : IDepartmentService
    {
        private readonly TeacherDbContext _dbContext;

        public DepartmentService(TeacherDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Department[]> GetDepartmentsAsync(DepartmentFilter filter, CancellationToken cancellationToken = default)
        {
            var query = _dbContext.Departments
                .Include(d => d.Teachers)
                .Include(d => d.Head)
                .AsQueryable();

            if (!string.IsNullOrEmpty(filter.Name))
            {
                query = query.Where(d => d.Name.Contains(filter.Name));
            }

            if (filter.MinTeacherCount.HasValue)
            {
                query = query.Where(d => d.Teachers.Count >= filter.MinTeacherCount.Value);
            }

            return await query.ToArrayAsync(cancellationToken);
        }

        public async Task<string[]> GetDisciplinesByHeadLastNameAsync(
            DepartmentHeadFilter filter,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(filter.HeadLastName))
            {
                throw new ArgumentException("Фамилия заведующего не указана");
            }

            // 1. Находим кафедру по фамилии заведующего
            var department = await _dbContext.Departments
                .Include(d => d.Head)
                .FirstOrDefaultAsync(d => d.Head.LastName == filter.HeadLastName, cancellationToken);

            if (department == null)
            {
                throw new InvalidOperationException($"Кафедра с заведующим '{filter.HeadLastName}' не найдена");
            }

            // 2. Находим всех преподавателей этой кафедры
            var teachers = await _dbContext.Teachers
                .Where(t => t.DepartmentId == department.Id)
                .ToListAsync(cancellationToken);

            var teacherIds = teachers.Select(t => t.Id).ToList();

            // 3. Возвращаем только названия дисциплин (строки)
            var disciplineNames = await _dbContext.Disciplines
                .Where(d => d.Loads.Any(l => teacherIds.Contains(l.TeacherId)))
                .Select(d => d.Name)
                .Distinct()
                .ToListAsync(cancellationToken);

            return disciplineNames.ToArray();
        }

        public async Task AddDepartmentAsync(Department department, CancellationToken cancellationToken = default)
        {
            await _dbContext.Departments.AddAsync(department, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateDepartmentAsync(Department department, CancellationToken cancellationToken = default)
        {
            var existingDepartment = await _dbContext.Departments
                .FirstOrDefaultAsync(d => d.Id == department.Id, cancellationToken);

            if (existingDepartment == null)
            {
                throw new InvalidOperationException("Кафедра не найдена.");
            }

            existingDepartment.Name = department.Name;
            existingDepartment.HeadId = department.HeadId;

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> DeleteDepartmentAsync(int departmentId, CancellationToken cancellationToken = default)
        {
            var department = await _dbContext.Departments
                .FirstOrDefaultAsync(d => d.Id == departmentId, cancellationToken);

            if (department == null)
            {
                return false;
            }

            _dbContext.Departments.Remove(department);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}