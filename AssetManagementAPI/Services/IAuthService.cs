using AssetManagementAPI.Models;


public interface IAuthService
{
    Login Register(Login login);

    Login Login(string username, string password);
}