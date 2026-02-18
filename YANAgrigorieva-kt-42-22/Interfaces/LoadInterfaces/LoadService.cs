using YANAgrigorieva_kt_42_22.Database;
using YANAgrigorieva_kt_42_22.Filters.LoadFilters;
using YANAgrigorieva_kt_42_22.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace YANAgrigorieva_kt_42_22.Interfaces.LoadInterfaces
{
    public class LoadService : ILoadService
    {
        private readonly TeacherDbContext _dbContext;

        public LoadService(TeacherDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Load[]> GetLoadsAsync(LoadFilter filter, CancellationToken cancellationToken = default)
        {
            var query = _dbContext.Loads
                .Include(l => l.Teacher)
                    .ThenInclude(t => t.Department)
                .Include(l => l.Discipline)
                .AsQueryable();

            // Фильтр по преподавателю
            if (filter.TeacherId.HasValue)
            {
                query = query.Where(l => l.TeacherId == filter.TeacherId.Value);
            }

            // Фильтр по кафедре
            if (filter.DepartmentId.HasValue)
            {
                query = query.Where(l => l.Teacher.DepartmentId == filter.DepartmentId.Value);
            }

            // Фильтр по дисциплине
            if (filter.DisciplineId.HasValue)
            {
                query = query.Where(l => l.DisciplineId == filter.DisciplineId.Value);
            }

            // Фильтр по минимальному количеству часов
            if (filter.MinHours.HasValue)
            {
                query = query.Where(l => l.Hours >= filter.MinHours.Value);
            }

            // Фильтр по максимальному количеству часов
            if (filter.MaxHours.HasValue)
            {
                query = query.Where(l => l.Hours <= filter.MaxHours.Value);
            }

            return await query.ToArrayAsync(cancellationToken);
        }

        public async Task AddLoadAsync(Load load, CancellationToken cancellationToken = default)
        {
            await _dbContext.Loads.AddAsync(load, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateLoadAsync(Load load, CancellationToken cancellationToken = default)
        {
            var existingLoad = await _dbContext.Loads
                .FirstOrDefaultAsync(l => l.Id == load.Id, cancellationToken);

            if (existingLoad == null)
            {
                throw new InvalidOperationException("Нагрузка не найдена.");
            }

            existingLoad.TeacherId = load.TeacherId;
            existingLoad.DisciplineId = load.DisciplineId;
            existingLoad.Hours = load.Hours;

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteLoadAsync(int loadId, CancellationToken cancellationToken = default)
        {
            var load = await _dbContext.Loads
                .FirstOrDefaultAsync(l => l.Id == loadId, cancellationToken);

            if (load == null)
            {
                throw new InvalidOperationException("Нагрузка не найдена.");
            }

            _dbContext.Loads.Remove(load);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}