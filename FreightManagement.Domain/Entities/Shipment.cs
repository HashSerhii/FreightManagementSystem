namespace FreightManagement.Domain.Entities;

public class Shipment
{
    public Guid Id { get; set; }

    public Guid ShipperId { get; set; } 
    public Guid? CarrierId { get; set; } 
    
    public Address PickupAddress { get; set; } = new Address();
    public Address DeliveryAddress { get; set; } = new Address();

    public decimal Price { get; set; }
    public double Weight { get; set; }

    public ShipmentStatus Status { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DeliveredAt { get; set; }
}