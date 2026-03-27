using Microsoft.EntityFrameworkCore;
using LogisticsApp.Data;
using LogisticsApp.Interfaces;
using LogisticsApp.Models.Entities;

namespace LogisticsApp.Services;

public class ShipmentService : IShipmentService
{
    private readonly AppDbContext _context;

    public ShipmentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddShipmentAsync(Shipment shipment)
    {
        shipment.CreatedDate = DateTime.UtcNow;

        if (shipment.EstimatedDeliveryDate == null)
        {
            shipment.EstimatedDeliveryDate = DateTime.UtcNow.AddDays(3);
        }

        _context.Shipments.Add(shipment);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Shipment>> GetAllShipmentsAsync()
    {
        return await _context.Shipments
                             .OrderByDescending(s => s.CreatedDate)
                             .ToListAsync();
    }

    public async Task<List<Shipment>> GetHeavyShipmentsAsync(double minWeight)
    {
        return await _context.Shipments
                             .Where(s => s.Weight >= minWeight) 
                             .OrderByDescending(s => s.Weight)
                             .ToListAsync();
    }

    public async Task<List<Shipment>> GetShipmentsByStatusAsync(ShipmentStatus status)
    {
        return await _context.Shipments
                             .Where(s => s.Status == status)
                             .ToListAsync();
    }
}