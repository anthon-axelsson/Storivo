
namespace Storivo.Api.DTOs;

public class ProductResponseDto
{
    public Guid Id { get; set; }

    public required string SKU { get; set; }

    public required string Name { get; set; }

    public string? Description { get; set; }

    public decimal UnitPrice { get; set; }

    public int QuantityInStock { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
