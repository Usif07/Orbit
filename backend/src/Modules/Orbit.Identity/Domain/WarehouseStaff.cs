using Orbit.SharedKernel;

namespace Orbit.Identity.Domain;

internal sealed class WarehouseStaff : Entity
{
    private WarehouseStaff() { }

    public Guid UserId { get; private set; }
    public Guid WarehouseId { get; private set; }   // logical FK to operations.Warehouse
    public string EmployeeNumber { get; private set; } = default!;
    public DateTime CreatedAt { get; private set; }

    public static WarehouseStaff Create(Guid userId, Guid warehouseId, string employeeNumber) => new()
    {
        UserId = userId,
        WarehouseId = warehouseId,
        EmployeeNumber = employeeNumber,
        CreatedAt = DateTime.UtcNow,
    };
}