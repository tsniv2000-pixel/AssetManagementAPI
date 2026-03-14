using AssetManagementAPI.Models;

public interface IVendorRepository
{
    List<Vendor> GetAll();

    Vendor Add(Vendor vendor);

    Vendor Update(int id, Vendor vendor);

    bool Delete(int id);
}