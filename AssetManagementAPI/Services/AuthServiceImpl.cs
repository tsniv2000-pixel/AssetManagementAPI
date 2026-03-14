using AssetManagementAPI.Models;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _repository;

    public AuthService(IAuthRepository repository)
    {
        _repository = repository;
    }

    // Register user
    public Login Register(Login login)
    {
        return _repository.Register(login);
    }

    // Validate login
    public Login Login(string username, string password)
    {
        return _repository.Login(username, password);
    }
}