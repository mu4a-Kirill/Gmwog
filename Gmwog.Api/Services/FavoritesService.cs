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
    public sealed class FavoritesService
    {
        private readonly GmwogDbEntities _db;

        public FavoritesService(GmwogDbEntities db)
        {
            _db = db;
        }

        public List<ProductDto> GetFavorites(int userId)
        {
            return _db.Favorites
                .Include(item => item.Product.Category)
                .Include(item => item.Product.Reviews)
                .Where(item => item.UserId == userId)
                .OrderByDescending(item => item.AddedAt)
                .ToList().Select(item => ProductMapper.ToDto(item.Product)).ToList();
        }

        public void Add(int userId, int productId)
        {
            if (!_db.Products.Any(product => product.ProductId == productId))
                throw new ApiException(HttpStatusCode.NotFound, "Товар не найден.");
            if (_db.Favorites.Any(item => item.UserId == userId && item.ProductId == productId))
                return;

            _db.Favorites.Add(new Favorite
            {
                UserId = userId,
                ProductId = productId,
                AddedAt = DateTime.UtcNow
            });
            _db.SaveChanges();
        }

        public void Remove(int userId, int productId)
        {
            var item = _db.Favorites.SingleOrDefault(favorite =>
                favorite.UserId == userId && favorite.ProductId == productId);
            if (item == null)
                return;
            _db.Favorites.Remove(item);
            _db.SaveChanges();
        }

        public void MoveToCart(int userId, int productId)
        {
            var favorite = _db.Favorites.SingleOrDefault(item =>
                item.UserId == userId && item.ProductId == productId);
            if (favorite == null)
                throw new ApiException(HttpStatusCode.NotFound, "Товар отсутствует в избранном.");
            var product = _db.Products.Single(item => item.ProductId == productId);
            if (!product.IsAvailable || product.StockQuantity <= 0)
                throw new ApiException(HttpStatusCode.Conflict, "Товар недоступен для покупки.");

            var cartItem = _db.CartItems.SingleOrDefault(item =>
                item.UserId == userId && item.ProductId == productId);
            if (cartItem == null)
            {
                cartItem = new CartItem
                {
                    UserId = userId,
                    ProductId = productId,
                    AddedAt = DateTime.UtcNow
                };
                _db.CartItems.Add(cartItem);
            }
            if (cartItem.Quantity + 1 > product.StockQuantity)
                throw new ApiException(HttpStatusCode.Conflict, "Недостаточно товара на складе.");
            cartItem.Quantity++;
            cartItem.UpdatedAt = DateTime.UtcNow;
            _db.Favorites.Remove(favorite);
            _db.SaveChanges();
        }
    }
}
