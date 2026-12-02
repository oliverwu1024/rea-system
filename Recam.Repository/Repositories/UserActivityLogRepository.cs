using Recam.Repository.Interfaces;
using MongoDB.Driver;
using Recam.DataAccess.Collections;

namespace Recam.Repository.Repositories;

public class UserActivityLogRepository: IUserActivityLogRepository
{
    private readonly IMongoCollection<UserActivityLog> _logs;

    public UserActivityLogRepository(IMongoDatabase database)
    {
        _logs = database.GetCollection<UserActivityLog>("UserActivityLogs");
    }

    public async Task AddAsync(UserActivityLog log)
    {
        await _logs.InsertOneAsync(log);
    }
}
