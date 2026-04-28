using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace projServiceAdri.Data;

public interface IConnectionStringProvider
{
    string GetConnectionString();
}

public sealed class ConnectionStringProvider : IConnectionStringProvider
{
    private readonly IConfiguration _config;

    public ConnectionStringProvider(IConfiguration config)
    {
        _config = config;
    }

    public string GetConnectionString()
    {
        string portNumber = _config["portNumber"] ?? "";
        string dbName = _config["dbName"] ?? "";
        string dbServerAddress = _config["dbServerAddress"] ?? "";
        string dbServerInstance = _config["dbServerInstanceName"] ?? "";

        var csBuilder = new SqlConnectionStringBuilder
        {
            DataSource = string.IsNullOrWhiteSpace(dbServerInstance)
            ? $"{dbServerAddress},{portNumber}"
            : $"{dbServerAddress}\\{dbServerInstance}",

            InitialCatalog = dbName,
            UserID = "",
            Password = "",
            TrustServerCertificate = true,
        };

        return csBuilder.ConnectionString;
    }
}