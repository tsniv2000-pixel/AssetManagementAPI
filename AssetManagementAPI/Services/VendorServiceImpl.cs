using AssetManagementAPI.Models;

public class VendorService : IVendorService
{
    private readonly IVendorRepository _repository;

    public VendorService(IVendorRepository repository)
    {
        _repository = repository;
    }

    public List<Vendor> GetAll()
    {
        return _repository.GetAll();
    }

    public Vendor Add(Vendor vendor)
    {
        return _repository.Add(vendor);
    }

    public Vendor Update(int id, Vendor vendor)
    {
        return _repository.Update(id, vendor);
    }

    public bool Delete(int id)
    {
        return _repository.Delete(id);
    }
}