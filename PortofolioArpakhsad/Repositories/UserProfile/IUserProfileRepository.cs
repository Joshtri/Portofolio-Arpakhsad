using PortofolioArpakhsad.Models;
using PortofolioArpakhsad.Repositories.Common;

namespace PortofolioArpakhsad.Repositories.UserProfile;

public interface IUserProfileRepository
{
    Task<UserProfile> AddProject(Models.UserProfile project, CancellationToken cancellationToken = default);
    // Task<Models.UserProfile> DeleteProject(Guid id, CancellationToken cancellationToken = default);
}