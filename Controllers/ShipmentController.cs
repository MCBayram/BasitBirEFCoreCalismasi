using Microsoft.AspNetCore.Mvc;
using LogisticsApp.Interfaces;
using LogisticsApp.Models.Entities;

namespace LogisticsApp.Controllers;

[ApiController] 
[Route("api/[controller]")] 
public class ShipmentController : ControllerBase
{
    private readonly IShipmentService _shipmentService;

    public ShipmentController(IShipmentService shipmentService)
    {
        _shipmentService = shipmentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var shipments = await _shipmentService.GetAllShipmentsAsync();
        return Ok(shipments);
    }

    [HttpGet("status/{status}")]
    public async Task<IActionResult> GetByStatus(ShipmentStatus status)
    {
        var shipments = await _shipmentService.GetShipmentsByStatusAsync(status);
        return Ok(shipments);
    }
    [HttpGet("heavy/{minWeight}")]
    public async Task<IActionResult> GetHeavy(double minWeight)
    {
        var result = await _shipmentService.GetHeavyShipmentsAsync(minWeight);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Shipment shipment)
    {
        await _shipmentService.AddShipmentAsync(shipment);
        return Ok(new { message = "Kargo başarıyla oluşturuldu!", trackingNumber = shipment.TrackingNumber });
    }
}