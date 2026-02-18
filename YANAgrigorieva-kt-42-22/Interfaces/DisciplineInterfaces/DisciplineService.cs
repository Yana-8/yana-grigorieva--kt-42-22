using YANAgrigorieva_kt_42_22.Database;
using YANAgrigorieva_kt_42_22.Filters.DisciplineFilters;
using YANAgrigorieva_kt_42_22.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace YANAgrigorieva_kt_42_22.Interfaces.DisciplineInterfaces
{
    public class DisciplineService : IDisciplineService
    {
        private readonly TeacherDbContext _dbContext;

        public DisciplineService(TeacherDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<string[]> GetDisciplinesAsync(DisciplineFilter filter, CancellationToken cancellationToken = default)
        {
            var query = _dbContext.Set<Discipline>()
                .Include(d => d.Loads)
                .ThenInclude(l => l.Teacher)
                .AsQueryable();

            // Фильтр по имени преподавателя
            if (!string.IsNullOrEmpty(filter.Name))
            {
                query = query.Where(d => d.Loads.Any(l =>
                    l.Teacher.FirstName.Contains(filter.Name) ||
                    l.Teacher.LastName.Contains(filter.Name)));
            }

            // Фильтр по минимальному количеству часов
            if (filter.MinHours.HasValue)
            {
                query = query.Where(d => d.Loads.Any(l => l.Hours >= filter.MinHours.Value));
            }

            // Фильтр по максимальному количеству часов
            if (filter.MaxHours.HasValue)
            {
                query = query.Where(d => d.Loads.Any(l => l.Hours <= filter.MaxHours.Value));
            }

            // Возвращаем только названия дисциплин (строки)
            var disciplineNames = await query
                .Select(d => d.Name)
                .Distinct()
                .ToListAsync(cancellationToken);

            return disciplineNames.ToArray();
        }

        public async Task AddDisciplineAsync(Discipline discipline, CancellationToken cancellationToken = default)
        {
            await _dbContext.Disciplines.AddAsync(discipline, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateDisciplineAsync(Discipline discipline, CancellationToken cancellationToken = default)
        {
            var existingDiscipline = await _dbContext.Disciplines
                .FirstOrDefaultAsync(d => d.Id == discipline.Id, cancellationToken);

            if (existingDiscipline == null)
            {
                throw new InvalidOperationException("Дисциплина не найдена.");
            }

            existingDiscipline.Name = discipline.Name;

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteDisciplineAsync(int disciplineId, CancellationToken cancellationToken = default)
        {
            var discipline = await _dbContext.Disciplines
                .FirstOrDefaultAsync(d => d.Id == disciplineId, cancellationToken);

            if (discipline == null)
            {
                throw new InvalidOperationException("Дисциплина не найдена.");
            }

            _dbContext.Disciplines.Remove(discipline);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}