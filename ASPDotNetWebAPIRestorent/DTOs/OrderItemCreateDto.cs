using System.ComponentModel.DataAnnotations;

namespace ASPDotNetWebAPIRestorent.DTOs
{
    public class OrderItemCreateDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }


    }
}