using AssetManagementAPI.Models;

public interface IAssetRepository
{
    List<AssetMaster> GetAll();

    AssetMaster Add(AssetMaster asset);
}