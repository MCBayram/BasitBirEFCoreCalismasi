using LogisticsApp.Models.Entities; 

namespace LogisticsApp.Interfaces;

public interface IShipmentService
{
    Task<List<Shipment>> GetAllShipmentsAsync();

    Task<List<Shipment>> GetShipmentsByStatusAsync(ShipmentStatus status);

    Task AddShipmentAsync(Shipment shipment);
    Task<List<Shipment>> GetHeavyShipmentsAsync(double minWeight);
}