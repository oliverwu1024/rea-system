using MongoDB.Bson;

namespace Recam.DataAccess.Collections;

public class UserActivityLog
{
    public ObjectId Id {get; set;}

    public string? UserId {get; set;}

    public required string Email {get; set;}

    public required string Action {get; set;}

    public bool Success {get; set;}
    public string? Message {get; set;}

    public DateTime CreatedAt {get; set;} =DateTime.UtcNow;

}
