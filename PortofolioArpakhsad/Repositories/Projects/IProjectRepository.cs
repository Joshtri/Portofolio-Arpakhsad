using PortofolioArpakhsad.Models;
using PortofolioArpakhsad.Repositories.Common;

namespace PortofolioArpakhsad.Repositories.Projects;

public interface IProjectRepository
{
    Task<Project> AddProject(Project project, CancellationToken cancellationToken = default);
    
    Task<Project> DeleteProject(Guid id, CancellationToken ct = default);
    
    //list of projects.
    Task<List<Project>> ListAsync(bool includeArchived = false, CancellationToken ct = default);
    
    Task<Project> GetProject(Guid id, CancellationToken ct = default);
    // NEW: search + paging
    // Task<PagedResult<Project>> SearchAsync(bool includeArchived, string? q, int page, int pageSize, CancellationToken ct = default);
}