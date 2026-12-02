using Recam.DataAccess.Collections;

namespace Recam.Repository.Interfaces;

public interface IUserActivityLogRepository
{
    Task AddAsync(UserActivityLog log);
}
