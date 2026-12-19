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
    public sealed class AdminService
    {
        private readonly GmwogDbEntities _db;

        public AdminService(GmwogDbEntities db)
        {
            _db = db;
        }

        public ProductDto CreateProduct(SaveProductRequest request)
        {
            var product = new Product
            {
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            ApplyProduct(product, request);
            _db.Products.Add(product);
            _db.SaveChanges();
            return new CatalogService(_db).GetProduct(product.ProductId);
        }

        public ProductDto UpdateProduct(int productId, SaveProductRequest request)
        {
            var product = _db.Products.SingleOrDefault(item => item.ProductId == productId);
            if (product == null)
                throw new ApiException(HttpStatusCode.NotFound, "Товар не найден.");
            ApplyProduct(product, request);
            product.UpdatedAt = DateTime.UtcNow;
            _db.SaveChanges();
            return new CatalogService(_db).GetProduct(product.ProductId);
        }

        public CategoryDto SaveCategory(int? categoryId, SaveCategoryRequest request)
        {
            var name = (request == null ? null : request.Name ?? string.Empty).Trim();
            if (name.Length == 0 || name.Length > 100)
                throw new ApiException(HttpStatusCode.BadRequest, "Название категории должно содержать от 1 до 100 символов.");
            if (_db.Categories.Any(item => item.Name == name && item.CategoryId != categoryId))
                throw new ApiException(HttpStatusCode.Conflict, "Такая категория уже существует.");

            var category = categoryId.HasValue
                ? _db.Categories.SingleOrDefault(item => item.CategoryId == categoryId.Value)
                : new Category();
            if (category == null)
                throw new ApiException(HttpStatusCode.NotFound, "Категория не найдена.");
            if (!categoryId.HasValue)
                _db.Categories.Add(category);
            category.Name = name;
            category.Description = (request.Description ?? string.Empty).Trim();
            _db.SaveChanges();
            return new CategoryDto
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
                Description = category.Description
            };
        }

        public PickupPointDto SavePickupPoint(int? pickupPointId, SavePickupPointRequest request)
        {
            var name = (request == null ? null : request.Name ?? string.Empty).Trim();
            var address = (request == null ? null : request.Address ?? string.Empty).Trim();
            if (name.Length == 0 || name.Length > 150 || address.Length == 0 || address.Length > 300)
                throw new ApiException(HttpStatusCode.BadRequest, "Проверьте название и адрес пункта выдачи.");
            if (_db.PickupPoints.Any(item => item.Address == address && item.PickupPointId != pickupPointId))
                throw new ApiException(HttpStatusCode.Conflict, "Пункт выдачи с таким адресом уже существует.");

            var point = pickupPointId.HasValue
                ? _db.PickupPoints.SingleOrDefault(item => item.PickupPointId == pickupPointId.Value)
                : new PickupPoint();
            if (point == null)
                throw new ApiException(HttpStatusCode.NotFound, "Пункт выдачи не найден.");
            if (!pickupPointId.HasValue)
                _db.PickupPoints.Add(point);
            point.Name = name;
            point.Address = address;
            point.IsActive = request.IsActive;
            _db.SaveChanges();
            return new PickupPointDto
            {
                PickupPointId = point.PickupPointId,
                Name = point.Name,
                Address = point.Address,
                IsActive = point.IsActive
            };
        }

        public List<PickupPointDto> GetPickupPoints()
        {
            return _db.PickupPoints.OrderBy(point => point.Name).ToList()
                .Select(point => new PickupPointDto
                {
                    PickupPointId = point.PickupPointId,
                    Name = point.Name,
                    Address = point.Address,
                    IsActive = point.IsActive
                }).ToList();
        }

        public List<OrderDto> GetOrders()
        {
            return _db.Orders.Include(order => order.User)
                .Include(order => order.OrderStatus)
                .Include(order => order.PickupPoint)
                .Include(order => order.OrderItems)
                .OrderByDescending(order => order.CreatedAt)
                .ToList().Select(OrderMapper.ToDto).ToList();
        }

        public List<OrderStatusDto> GetStatuses()
        {
            return _db.OrderStatuses.OrderBy(status => status.OrderStatusId).ToList()
                .Select(status => new OrderStatusDto
                {
                    OrderStatusId = status.OrderStatusId,
                    Code = status.Code,
                    Name = status.Name
                }).ToList();
        }

        public void UpdateOrderStatus(int orderId, int statusId)
        {
            var order = _db.Orders.SingleOrDefault(item => item.OrderId == orderId);
            if (order == null)
                throw new ApiException(HttpStatusCode.NotFound, "Заказ не найден.");
            if (!_db.OrderStatuses.Any(status => status.OrderStatusId == statusId))
                throw new ApiException(HttpStatusCode.BadRequest, "Статус заказа не найден.");
            order.OrderStatusId = statusId;
            _db.SaveChanges();
        }

        public void DeleteReview(int reviewId)
        {
            var review = _db.Reviews.SingleOrDefault(item => item.ReviewId == reviewId);
            if (review == null)
                throw new ApiException(HttpStatusCode.NotFound, "Отзыв не найден.");
            _db.Reviews.Remove(review);
            _db.SaveChanges();
        }

        private void ApplyProduct(Product product, SaveProductRequest request)
        {
            if (request == null)
                throw new ApiException(HttpStatusCode.BadRequest, "Передайте данные товара.");
            var name = (request.Name ?? string.Empty).Trim();
            var description = (request.Description ?? string.Empty).Trim();
            if (name.Length == 0 || name.Length > 200 || description.Length == 0 || description.Length > 2000)
                throw new ApiException(HttpStatusCode.BadRequest, "Проверьте название и описание товара.");
            if (request.Price <= 0 || request.StockQuantity < 0)
                throw new ApiException(HttpStatusCode.BadRequest, "Цена должна быть положительной, а остаток — неотрицательным.");
            if (request.UnitsPerPackage.HasValue && request.UnitsPerPackage.Value <= 0)
                throw new ApiException(HttpStatusCode.BadRequest, "Количество штук в упаковке должно быть положительным.");
            if (!_db.Categories.Any(category => category.CategoryId == request.CategoryId))
                throw new ApiException(HttpStatusCode.BadRequest, "Категория не найдена.");

            product.CategoryId = request.CategoryId;
            product.Name = name;
            product.Description = description;
            product.Price = request.Price;
            product.ImagePath = string.IsNullOrWhiteSpace(request.ImagePath)
                ? "images/products/placeholder.png"
                : request.ImagePath.Trim();
            product.StockQuantity = request.StockQuantity;
            product.UnitsPerPackage = request.UnitsPerPackage;
            product.IsAvailable = request.IsAvailable;
        }
    }
}
