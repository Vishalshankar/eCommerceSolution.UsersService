namespace eCommerce.Core.DTO;

public record AuthenticationResponse(Guid UserID, string? Email, string? PersonName, string? Gender,String? Token, bool Success)
{
    public AuthenticationResponse():this(default, default, default, default, default, default)
    {
        
    }
}

    

