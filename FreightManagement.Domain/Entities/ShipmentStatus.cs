namespace FreightManagement.Domain.Entities;

public enum ShipmentStatus
{
    Created = 1,
    Published = 2,
    Assigned = 3,
    PickedUp = 4,
    Delivered = 5,
    Completed = 6,
    Cancelled = 0
}