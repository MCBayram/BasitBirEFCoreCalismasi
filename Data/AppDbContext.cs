using Microsoft.EntityFrameworkCore;
using LogisticsApp.Models.Entities; 

namespace LogisticsApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }


    public DbSet<Shipment> Shipments { get; set; }
}