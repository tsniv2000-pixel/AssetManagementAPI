using AssetManagementAPI.Models;

public class AssetRepository : IAssetRepository
{
    private readonly AssetManagementDbContext _context;

    public AssetRepository(AssetManagementDbContext context)
    {
        _context = context;
    }

    // Get all assets
    public List<AssetMaster> GetAll()
    {
        return _context.AssetMasters.ToList();
    }

    // Add asset
    public AssetMaster Add(AssetMaster asset)
    {
        _context.AssetMasters.Add(asset);
        _context.SaveChanges();

        return asset;
    }
}