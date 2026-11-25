using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogisticsDesktop.DAL.Repositories;

public class DriverRepository : IDriverRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public DriverRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }
}
