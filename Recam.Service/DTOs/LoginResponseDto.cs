using Recam.Models.Constants;

namespace Recam.Service.DTOs;

public class LoginResponseDto
{
    public required string Token {get; set;}

    public required string UserId {get; set;}

    public required string Email {get; set;}

    public required string Role {get; set;}
    

}
