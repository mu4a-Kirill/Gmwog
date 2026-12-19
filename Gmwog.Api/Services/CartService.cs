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
    public sealed class CartService
    {
        private readonly GmwogDbEntities _db;

        public CartService(GmwogDbEntities db)
        {
            _db = db;
        }

        public CartDto GetCart(int userId)
        {
            var items = _db.CartItems
                .Include(item => item.Product.Category)
                .Include(item => item.Product.Reviews)
                .Where(item => item.UserId == userId)
                .OrderBy(item => item.AddedAt)
                .ToList();
            var dtoItems = items.Select(item => new CartItemDto
            {
                Product = ProductMapper.ToDto(item.Product),
                Quantity = item.Quantity,
                LineTotal = item.Product.Price * item.Quantity
            }).ToList();
            return new CartDto
            {
                Items = dtoItems,
                TotalAmount = dtoItems.Sum(item => item.LineTotal)
            };
        }

        public void Add(int userId, int productId, int quantity)
        {
            if (quantity <= 0)
                throw new ApiException(HttpStatusCode.BadRequest, "Количество должно быть больше нуля.");
            var product = GetPurchasableProduct(productId);
            var item = _db.CartItems.SingleOrDefault(cartItem =>
                cartItem.UserId == userId && cartItem.ProductId == productId);
            var newQuantity = quantity + (item == null ? 0 : item.Quantity);
            if (newQuantity > product.StockQuantity)
                throw new ApiException(HttpStatusCode.Conflict, "В корзине больше товара, чем есть на складе.");

            if (item == null)
            {
                item = new CartItem
                {
                    UserId = userId,
                    ProductId = productId,
                    AddedAt = DateTime.UtcNow
                };
                _db.CartItems.Add(item);
            }
            item.Quantity = newQuantity;
            item.UpdatedAt = DateTime.UtcNow;
            _db.SaveChanges();
        }

        public void Update(int userId, int productId, int quantity)
        {
            if (quantity <= 0)
                throw new ApiException(HttpStatusCode.BadRequest, "Количество должно быть больше нуля.");
            var item = _db.CartItems.SingleOrDefault(cartItem =>
                cartItem.UserId == userId && cartItem.ProductId == productId);
            if (item == null)
                throw new ApiException(HttpStatusCode.NotFound, "Товар отсутствует в корзине.");
            var product = GetPurchasableProduct(productId);
            if (quantity > product.StockQuantity)
                throw new ApiException(HttpStatusCode.Conflict, "Недостаточно товара на складе.");
            item.Quantity = quantity;
            item.UpdatedAt = DateTime.UtcNow;
            _db.SaveChanges();
        }

        public void Remove(int userId, int productId)
        {
            var item = _db.CartItems.SingleOrDefault(cartItem =>
                cartItem.UserId == userId && cartItem.ProductId == productId);
            if (item == null)
                return;
            _db.CartItems.Remove(item);
            _db.SaveChanges();
        }

        private Product GetPurchasableProduct(int productId)
        {
            var product = _db.Products.SingleOrDefault(item => item.ProductId == productId);
            if (product == null)
                throw new ApiException(HttpStatusCode.NotFound, "Товар не найден.");
            if (!product.IsAvailable || product.StockQuantity <= 0)
                throw new ApiException(HttpStatusCode.Conflict, "Товар недоступен для покупки.");
            return product;
        }
    }
}
