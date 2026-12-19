using System.Collections.Generic;

namespace Gmwog.Api.DTO
{
    public sealed class CartItemRequest
    {
        public int Quantity { get; set; }
    }

    public sealed class CartItemDto
    {
        public ProductDto Product { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal { get; set; }
    }

    public sealed class CartDto
    {
        public List<CartItemDto> Items { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
