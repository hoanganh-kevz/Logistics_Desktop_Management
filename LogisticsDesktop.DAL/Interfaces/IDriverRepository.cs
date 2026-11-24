using System;
using System.Collections.Generic;
using System.Text;


using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DAL.Interfaces;

public interface IDriverRepository
{
    IReadOnlyList<Driver> GetAll();

    IReadOnlyList<Driver> Search(string keyword);

    int Add(Driver driver);

    void Update(Driver driver);

    void Delete(int driverId);
}
