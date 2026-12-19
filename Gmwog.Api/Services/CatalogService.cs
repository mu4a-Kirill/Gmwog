using Gmwog.Api.Data;
using Gmwog.Api.DTO;
using Gmwog.Api.Infrastructure;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;

namespace Gmwog.Api.Services
{
    public sealed class CatalogService
    {
        private readonly GmwogDbEntities _db;

        public CatalogService(GmwogDbEntities db)
        {
            _db = db;
        }

        public List<ProductDto> GetProducts(string search, int? categoryId, decimal? minPrice, decimal? maxPrice)
        {
            var query = _db.Products
                .Include(product => product.Category)
                .Include(product => product.Reviews)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var value = search.Trim();
                query = query.Where(product => product.Name.Contains(value));
            }
            if (categoryId.HasValue)
                query = query.Where(product => product.CategoryId == categoryId.Value);
            if (minPrice.HasValue)
                query = query.Where(product => product.Price >= minPrice.Value);
            if (maxPrice.HasValue)
                query = query.Where(product => product.Price <= maxPrice.Value);

            return query.OrderBy(product => product.Name).ToList()
                .Select(ProductMapper.ToDto).ToList();
        }

        public ProductDto GetProduct(int productId)
        {
            var product = _db.Products
                .Include(item => item.Category)
                .Include(item => item.Reviews)
                .SingleOrDefault(item => item.ProductId == productId);
            if (product == null)
                throw new ApiException(HttpStatusCode.NotFound, "Товар не найден.");
            return ProductMapper.ToDto(product);
        }

        public List<CategoryDto> GetCategories()
        {
            return _db.Categories.OrderBy(category => category.Name).ToList()
                .Select(category => new CategoryDto
                {
                    CategoryId = category.CategoryId,
                    Name = category.Name,
                    Description = category.Description
                }).ToList();
        }

        public List<ReviewDto> GetReviews(int productId)
        {
            if (!_db.Products.Any(product => product.ProductId == productId))
                throw new ApiException(HttpStatusCode.NotFound, "Товар не найден.");

            return _db.Reviews.Include(review => review.User)
                .Where(review => review.ProductId == productId)
                .OrderByDescending(review => review.CreatedAt)
                .ToList().Select(ToReviewDto).ToList();
        }

        public ReviewDto SaveReview(int userId, int productId, ReviewRequest request)
        {
            if (request == null || request.Rating < 1 || request.Rating > 5)
                throw new ApiException(HttpStatusCode.BadRequest, "Оценка должна быть от 1 до 5.");
            var text = (request.ReviewText ?? string.Empty).Trim();
            if (text.Length == 0 || text.Length > 2000)
                throw new ApiException(HttpStatusCode.BadRequest, "Отзыв должен содержать от 1 до 2000 символов.");
            if (!_db.Products.Any(product => product.ProductId == productId))
                throw new ApiException(HttpStatusCode.NotFound, "Товар не найден.");

            var review = _db.Reviews.SingleOrDefault(item =>
                item.ProductId == productId && item.UserId == userId);
            if (review == null)
            {
                review = new Review
                {
                    ProductId = productId,
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow
                };
                _db.Reviews.Add(review);
            }
            review.Rating = request.Rating;
            review.ReviewText = text;
            review.UpdatedAt = DateTime.UtcNow;
            _db.SaveChanges();

            return _db.Reviews.Include(item => item.User)
                .Where(item => item.ReviewId == review.ReviewId)
                .ToList().Select(ToReviewDto).Single();
        }

        public List<PickupPointDto> GetActivePickupPoints()
        {
            return _db.PickupPoints.Where(point => point.IsActive)
                .OrderBy(point => point.Name).ToList()
                .Select(point => new PickupPointDto
                {
                    PickupPointId = point.PickupPointId,
                    Name = point.Name,
                    Address = point.Address,
                    IsActive = point.IsActive
                }).ToList();
        }

        internal static ReviewDto ToReviewDto(Review review)
        {
            return new ReviewDto
            {
                ReviewId = review.ReviewId,
                ProductId = review.ProductId,
                UserId = review.UserId,
                Login = review.User.Login,
                Rating = review.Rating,
                ReviewText = review.ReviewText,
                CreatedAt = review.CreatedAt,
                UpdatedAt = review.UpdatedAt
            };
        }
    }

    internal static class ProductMapper
    {
        internal static ProductDto ToDto(Product product)
        {
            var reviews = product.Reviews ?? new List<Review>();
            return new ProductDto
            {
                ProductId = product.ProductId,
                CategoryId = product.CategoryId,
                CategoryName = product.Category.Name,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                ImageUrl = "/" + (product.ImagePath ?? string.Empty).TrimStart('/').Replace('\\', '/'),
                StockQuantity = product.StockQuantity,
                UnitsPerPackage = product.UnitsPerPackage,
                IsAvailable = product.IsAvailable,
                CanBuy = product.IsAvailable && product.StockQuantity > 0,
                AverageRating = reviews.Count == 0
                    ? 0
                    : Math.Round(reviews.Average(review => (double)review.Rating), 1),
                ReviewCount = reviews.Count
            };
        }
    }
}
