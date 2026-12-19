using System;

namespace Gmwog.Api.DTO
{
    public sealed class CategoryDto
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public sealed class ProductDto
    {
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public int StockQuantity { get; set; }
        public int? UnitsPerPackage { get; set; }
        public bool IsAvailable { get; set; }
        public bool CanBuy { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
    }

    public sealed class ReviewDto
    {
        public int ReviewId { get; set; }
        public int ProductId { get; set; }
        public int UserId { get; set; }
        public string Login { get; set; }
        public byte Rating { get; set; }
        public string ReviewText { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public sealed class ReviewRequest
    {
        public byte Rating { get; set; }
        public string ReviewText { get; set; }
    }
}
