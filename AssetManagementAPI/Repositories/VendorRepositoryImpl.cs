using AssetManagementAPI.Models;

public class VendorRepository : IVendorRepository
{
    private readonly AssetManagementDbContext _context;

    public VendorRepository(AssetManagementDbContext context)
    {
        _context = context;
    }

    // Get all vendors
    public List<Vendor> GetAll()
    {
        return _context.Vendors.ToList();
    }

    // Add new vendor
    public Vendor Add(Vendor vendor)
    {
        _context.Vendors.Add(vendor);
        _context.SaveChanges();

        return vendor;
    }

    // Update vendor
    public Vendor Update(int id, Vendor vendor)
    {
        var existingVendor = _context.Vendors.Find(id);

        if (existingVendor == null)
            return null;

        existingVendor.VdName = vendor.VdName;
        existingVendor.VdAddr = vendor.VdAddr;

        _context.SaveChanges();

        return existingVendor;
    }

    // Delete vendor
    public bool Delete(int id)
    {
        var vendor = _context.Vendors.Find(id);

        if (vendor == null)
            return false;

        _context.Vendors.Remove(vendor);
        _context.SaveChanges();

        return true;
    }
}