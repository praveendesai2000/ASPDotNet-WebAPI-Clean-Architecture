using System.ComponentModel.DataAnnotations;

namespace ASPDotNetWebAPIRestorent.DTOs
{
    public class OrderCreateDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int CustomerId { get; set; }
        [Required]
        [MinLength(1)]
        public List<OrderItemCreateDto> Items { get; set; }
        public DateTime UtcNow { get; internal set; }
    }
}