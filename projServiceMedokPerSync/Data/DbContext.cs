using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using projServiceAdri.Data.Entities;

namespace projServiceAdri.Data;

public class DbContextM : DbContext
{
    private readonly IConnectionStringProvider _connectionStringProvider;

    public DbContextM(
        DbContextOptions<DbContext> options,
        IConnectionStringProvider connectionStringProvider)
        : base(options)
    {
        _connectionStringProvider = connectionStringProvider;
    }

    //public DbSet<Table> Persons => Set<Per>();
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                _connectionStringProvider.GetConnectionString());
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Table>(entity =>
        {
            entity.ToTable("Table");

            // Model tabeli
        });
    }
}