using AssetManagementAPI.Models;

public interface IAuthRepository
{
    // Register new user
    Login Register(Login login);

    // Authenticate user
    Login Login(string username, string password);
}