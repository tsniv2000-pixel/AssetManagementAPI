using AssetManagementAPI.Models;

public interface IAssetService
{
    // Get all assets
    List<AssetMaster> GetAllAssets();

    // Create asset
    AssetMaster CreateAsset(AssetMaster asset);
    object? GetAll();
}