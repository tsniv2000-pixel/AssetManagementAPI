using AssetManagementAPI.Models;

public class AuthRepository : IAuthRepository
{
    private readonly AssetManagementDbContext _context;

    // Inject DbContext
    public AuthRepository(AssetManagementDbContext context)
    {
        _context = context;
    }

    // Register new login
    public Login Register(Login login)
    {
        _context.Logins.Add(login);
        _context.SaveChanges();

        return login;
    }

    // Validate login credentials
    public Login Login(string username, string password)
    {
        return _context.Logins
            .FirstOrDefault(x => x.Username == username && x.Password == password);
    }
}