using InventorySystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem.Data
{
    public class InventoryDBContext: DbContext
    {
        public InventoryDBContext() : base() {}
        public InventoryDBContext(DbContextOptions<InventoryDBContext> options) : base(options) { }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<Person> Persons { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Area> Areas { get; set; }
        public DbSet<AssetStatus> AssetStatuses { get; set; }
        public DbSet<AssetAssignment> AssetAssignments { get; set; }
        public DbSet<AssetTransaction> AssetTransactions { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
