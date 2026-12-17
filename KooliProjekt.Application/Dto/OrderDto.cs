using System.Collections.Generic;

namespace KooliProjekt.Application.Dto
{
    public class OrderDto
    {
        public int Id { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public IList<OrderLineDto> Lines { get; set; } = new List<OrderLineDto>();
    }
}
