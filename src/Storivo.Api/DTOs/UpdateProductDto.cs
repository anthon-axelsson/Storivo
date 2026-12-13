using System.ComponentModel.DataAnnotations;namespace Storivo.Api.DTOs
{
    public class UpdateProductDto
    {
        [Required]
        [MaxLength(50)]
        public required string SKU { get; set; }

        [Required]
        [MaxLength(150)]
        public required string Name { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Range(0.01, 999999999)]
        public decimal UnitPrice { get; set; }

        [Range(0, int.MaxValue)]
        public int QuantityInStock { get; set; }
    }
}