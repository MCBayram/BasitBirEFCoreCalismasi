using LogisticsApp.Models.Entities;

public class Shipment
{
    public int Id { get; set; }
    public string TrackingNumber { get; set; } = string.Empty;
    public string ReceiverName { get; set; } = string.Empty;
    public string DeliveryAddress { get; set; } = string.Empty;

    public double Weight { get; set; } 
    public double Decimeter { get; set; } 
    public DateTime? EstimatedDeliveryDate { get; set; } 

    public ShipmentStatus Status { get; set; }
    public DateTime CreatedDate { get; set; }
}