using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Services;

public class DriverService : IDriverService
{
    private readonly IDriverRepository _driverRepository;

    public DriverService(IDriverRepository driverRepository)
    {
        _driverRepository = driverRepository;
    }

    public IReadOnlyList<string> Validate(Driver? driver) => Array.Empty<string>();
    public IReadOnlyList<Driver> GetAll() => Array.Empty<Driver>();
    public IReadOnlyList<Driver> Search(string keyword) => Array.Empty<Driver>();
    public int Add(Driver driver) => 0;
    public void Update(Driver driver) { }
    public void Delete(int driverId) { }
}
