namespace ASPDotNetWebAPIRestorent.DTOs
{
    public class OrderReadDto
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }

        public List<OrderItemReadDto> Items { get; set; }
    }
}