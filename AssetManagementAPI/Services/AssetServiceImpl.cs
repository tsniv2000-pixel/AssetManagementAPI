using AssetManagementAPI.Models;


public class AssetService : IAssetService
{
    private readonly IAssetRepository _assetRepository;

    // Dependency Injection
    public AssetService(IAssetRepository assetRepository)
    {
        _assetRepository = assetRepository;
    }

    // Get all assets
    public List<AssetMaster> GetAllAssets()
    {
        return _assetRepository.GetAll();
    }

    // Create asset
    public AssetMaster CreateAsset(AssetMaster asset)
    {
        return _assetRepository.Add(asset);
    }

    public object? GetAll()
    {
        throw new NotImplementedException();
    }
}