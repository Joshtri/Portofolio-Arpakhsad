using Microsoft.EntityFrameworkCore;
using PortofolioArpakhsad.Data;
using PortofolioArpakhsad.Models;
using PortofolioArpakhsad.Repositories.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PortofolioArpakhsad.Repositories.Projects
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly ApplicationDbContext _db;

        public ProjectRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<Project> AddProject(Project project, CancellationToken cancellationToken = default)
        {
            _db.Projects.Add(project);
            await _db.SaveChangesAsync(cancellationToken);
            return project;
        }

        public async Task<Project> DeleteProject(Guid id, CancellationToken ct = default)
        {
            var project = await _db.Projects.FindAsync(new object[] { id }, ct);
            if (project == null) return null;

            _db.Projects.Remove(project);
            await _db.SaveChangesAsync(ct);
            return project;
        }

        // public async Task<List<Project>> ListAsync(bool includeArchived = false, CancellationToken ct = default)
        // {
        //     return await _db.Projects
        //         .Where(p => includeArchived || !p.IsArchived)
        //         .ToListAsync(ct);
        // }
        public async Task<List<Project>> ListAsync(bool includeArchived = false, CancellationToken ct = default)
        {
            return await _db.Projects.Where(p => includeArchived).ToListAsync();
        }

        public async Task<Project> GetProject(Guid id, CancellationToken ct = default)
        {
            return await _db.Projects
                .FirstOrDefaultAsync(p => p.Id == id, ct);
        }

        // public async Task<PagedResult<Project>> SearchAsync(bool includeArchived, string? q, int page, int pageSize, CancellationToken ct = default)
        // {
        //     var query = _db.Projects.AsQueryable();
        //
        //     if (!includeArchived)
        //         query = query.Where(p => !p.IsArchived);
        //
        //     if (!string.IsNullOrWhiteSpace(q))
        //         query = query.Where(p => p.Title.Contains(q) || p.Description.Contains(q));
        //
        //     var totalItems = await query.CountAsync(ct);
        //     var items = await query
        //         .Skip((page - 1) * pageSize)
        //         .Take(pageSize)
        //         .ToListAsync(ct);
        //
        //     return new PagedResult<Project>
        //     {
        //         Items = items,
        //         TotalItems = totalItems,
        //         Page = page,
        //         PageSize = pageSize
        //     };
        // }
    }
}