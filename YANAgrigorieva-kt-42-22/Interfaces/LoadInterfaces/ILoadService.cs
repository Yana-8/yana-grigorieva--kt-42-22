using YANAgrigorieva_kt_42_22.Filters.LoadFilters;
using YANAgrigorieva_kt_42_22.Models;
using System.Threading;
using System.Threading.Tasks;

namespace YANAgrigorieva_kt_42_22.Interfaces.LoadInterfaces
{
    public interface ILoadService
    {
        Task<Load[]> GetLoadsAsync(LoadFilter filter, CancellationToken cancellationToken = default);
        Task AddLoadAsync(Load load, CancellationToken cancellationToken = default);
        Task UpdateLoadAsync(Load load, CancellationToken cancellationToken = default);
        Task DeleteLoadAsync(int loadId, CancellationToken cancellationToken = default);
    }
}