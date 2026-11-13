using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

public interface IDriverService
{
    IReadOnlyList<string> Validate(Driver? driver);

    IReadOnlyList<Driver> GetAll();

    IReadOnlyList<Driver> Search(string keyword);

    int Add(Driver driver);

    void Update(Driver driver);

    void Delete(int driverId);
}
