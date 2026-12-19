namespace Gmwog.Api.DTO
{
    public sealed class SaveProductRequest
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImagePath { get; set; }
        public int StockQuantity { get; set; }
        public int? UnitsPerPackage { get; set; }
        public bool IsAvailable { get; set; }
    }

    public sealed class SaveCategoryRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public sealed class SavePickupPointRequest
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }
    }

    public sealed class UpdateOrderStatusRequest
    {
        public int OrderStatusId { get; set; }
    }
}
