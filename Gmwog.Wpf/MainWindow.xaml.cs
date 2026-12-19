using Gmwog.Wpf.Models;
using Gmwog.Wpf.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Gmwog.Wpf
{
    public partial class MainWindow : Window
    {
        private readonly ApiClient _client = new ApiClient();
        private int _buyNowProductId;
        private int _buyNowQuantity;
        private int _editingProductId;
        private int _editingCategoryId;
        private int _editingPickupPointId;
        private bool _isLoaded;
        private readonly DispatcherTimer _filterTimer;

        public MainWindow()
        {
            InitializeComponent();
            _filterTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(450) };
            _filterTimer.Tick += async (sender, args) =>
            {
                _filterTimer.Stop();
                if (_isLoaded)
                    await RunSafe(LoadProductsAsync);
            };
            UpdateSessionUi();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            await RunSafe(LoadPublicDataAsync);
            _isLoaded = true;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            _client.Dispose();
        }

        private async Task RunSafe(Func<Task> action)
        {
            try
            {
                StatusText.Text = "Выполняется запрос...";
                await action();
                StatusText.Text = "Готово. " + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception exception)
            {
                StatusText.Text = exception.Message;
                MessageBox.Show(this, exception.Message, "GMWOG", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async Task LoadPublicDataAsync()
        {
            await LoadCategoriesAsync();
            await LoadProductsAsync();
            await LoadPickupPointsAsync();
        }

        private async Task LoadPrivateDataAsync()
        {
            if (!_client.IsAuthenticated)
                return;
            await LoadFavoritesAsync();
            await LoadCartAsync();
            await LoadOrdersAsync();
        }

        private async Task LoadCategoriesAsync()
        {
            var categories = await _client.GetAsync<List<CategoryDto>>("api/categories");
            var filters = new List<CategoryDto>
            {
                new CategoryDto { CategoryId = 0, Name = "Все категории" }
            };
            filters.AddRange(categories);
            CategoryFilter.ItemsSource = filters;
            if (CategoryFilter.SelectedIndex < 0)
                CategoryFilter.SelectedIndex = 0;
            AdminProductCategory.ItemsSource = categories;
            AdminCategoriesGrid.ItemsSource = categories;
        }

        private async Task LoadProductsAsync()
        {
            var url = new StringBuilder("api/products?");
            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
                url.Append("search=").Append(Uri.EscapeDataString(SearchBox.Text.Trim())).Append('&');
            var category = CategoryFilter.SelectedItem as CategoryDto;
            if (category != null && category.CategoryId > 0)
                url.Append("categoryId=").Append(category.CategoryId).Append('&');
            decimal value;
            if (TryDecimal(MinPriceBox.Text, out value))
                url.Append("minPrice=").Append(value.ToString(CultureInfo.InvariantCulture)).Append('&');
            if (TryDecimal(MaxPriceBox.Text, out value))
                url.Append("maxPrice=").Append(value.ToString(CultureInfo.InvariantCulture)).Append('&');

            var products = await _client.GetAsync<List<ProductDto>>(url.ToString());
            ProductsGrid.ItemsSource = products;
            if (_client.IsAdmin)
            {
                AdminProductsGrid.ItemsSource = products;
                AdminReviewProductCombo.ItemsSource = products;
            }
        }

        private async Task LoadPickupPointsAsync()
        {
            var points = await _client.GetAsync<List<PickupPointDto>>("api/pickup-points");
            PickupPointCombo.ItemsSource = points;
            if (PickupPointCombo.SelectedIndex < 0 && points.Count > 0)
                PickupPointCombo.SelectedIndex = 0;
        }

        private async void ResetFilter_Click(object sender, RoutedEventArgs e)
        {
            _isLoaded = false;
            SearchBox.Text = string.Empty;
            MinPriceBox.Text = string.Empty;
            MaxPriceBox.Text = string.Empty;
            CategoryFilter.SelectedIndex = 0;
            _isLoaded = true;
            await RunSafe(LoadProductsAsync);
        }

        private void Filters_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!_isLoaded)
                return;
            _filterTimer.Stop();
            _filterTimer.Start();
        }

        private async void CategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isLoaded)
                await RunSafe(LoadProductsAsync);
        }

        private async void ProductsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateActionAvailability();
            if (ProductsGrid.SelectedItem is ProductDto)
                await RunSafe(ShowSelectedProductAsync);
        }

        private void UpdateActionAvailability()
        {
            var product = ProductsGrid.SelectedItem as ProductDto;
            var hasProduct = product != null;
            AddFavoriteButton.IsEnabled = _client.IsAuthenticated && hasProduct;
            SubmitReviewButton.IsEnabled = _client.IsAuthenticated && hasProduct;
            AddCartButton.IsEnabled = _client.IsAuthenticated && hasProduct && product.CanBuy;
            BuyNowButton.IsEnabled = _client.IsAuthenticated && hasProduct && product.CanBuy;
        }

        private async Task ShowSelectedProductAsync()
        {
            var selected = ProductsGrid.SelectedItem as ProductDto;
            if (selected == null)
                return;
            var product = await _client.GetAsync<ProductDto>("api/products/" + selected.ProductId);
            ProductNameText.Text = product.Name;
            ProductMetaText.Text = string.Format(
                "Категория: {0}\nЦена: {1:N2} ₽\nРейтинг: {2:0.0} из 5 ({3} отзывов)\nНа складе: {4} шт.{5}\nДоступность: {6}",
                product.CategoryName,
                product.Price,
                product.AverageRating,
                product.ReviewCount,
                product.StockQuantity,
                product.UnitsPerPackage.HasValue ? "\nШтук в упаковке: " + product.UnitsPerPackage.Value : string.Empty,
                product.CanBuy ? "можно купить" : "покупка недоступна");
            ProductDescriptionText.Text = product.Description;
            LoadProductImage(product.ImageUrl);
            var reviews = await _client.GetAsync<List<ReviewDto>>(
                "api/products/" + product.ProductId + "/reviews");
            ReviewsGrid.ItemsSource = reviews;
        }

        private void LoadProductImage(string imageUrl)
        {
            ProductImage.Source = null;
            if (string.IsNullOrWhiteSpace(imageUrl))
                return;
            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(_client.BaseAddress, imageUrl.TrimStart('/'));
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze();
                ProductImage.Source = bitmap;
            }
            catch
            {
                ProductImage.Source = null;
            }
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            await ShowAuthWindowAsync(false);
        }

        private async void Register_Click(object sender, RoutedEventArgs e)
        {
            await ShowAuthWindowAsync(true);
        }

        private async Task ShowAuthWindowAsync(bool openRegistration)
        {
            if (_client.IsAuthenticated)
            {
                MessageBox.Show(this, "Сначала выйдите из текущего аккаунта.");
                return;
            }
            var window = new AuthWindow(_client, openRegistration) { Owner = this };
            if (window.ShowDialog() == true)
            {
                UpdateSessionUi();
                await RunSafe(async () =>
                {
                    await LoadPrivateDataAsync();
                    if (_client.IsAdmin)
                        await LoadAdminDataAsync();
                });
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            _client.Logout();
            _buyNowProductId = 0;
            FavoritesGrid.ItemsSource = null;
            CartGrid.ItemsSource = null;
            OrdersGrid.ItemsSource = null;
            OrderItemsGrid.ItemsSource = null;
            CartTotalText.Text = "Итого: 0 ₽";
            UpdateSessionUi();
            StatusText.Text = "Вы вышли из аккаунта. Каталог доступен в режиме гостя.";
        }

        private void UpdateSessionUi()
        {
            SessionText.Text = _client.IsAuthenticated
                ? _client.CurrentUser.Login + " (" + _client.CurrentUser.Role + ")"
                : "Гость";

            var guestVisibility = _client.IsAuthenticated ? Visibility.Collapsed : Visibility.Visible;
            var userVisibility = _client.IsAuthenticated ? Visibility.Visible : Visibility.Collapsed;
            LoginButton.Visibility = guestVisibility;
            RegisterButton.Visibility = guestVisibility;
            GuestHint.Visibility = guestVisibility;
            LogoutButton.Visibility = userVisibility;
            PurchasePanel.Visibility = userVisibility;
            ReviewEditorPanel.Visibility = userVisibility;
            FavoritesTab.Visibility = userVisibility;
            CartTab.Visibility = userVisibility;
            CheckoutTab.Visibility = userVisibility;
            OrdersTab.Visibility = userVisibility;
            AdminTab.Visibility = _client.IsAdmin ? Visibility.Visible : Visibility.Collapsed;

            if (!_client.IsAuthenticated)
                CatalogTab.IsSelected = true;
            UpdateActionAvailability();
        }

        private async void Refresh_Click(object sender, RoutedEventArgs e)
        {
            await RunSafe(async () =>
            {
                await LoadPublicDataAsync();
                await LoadPrivateDataAsync();
                if (_client.IsAdmin)
                    await LoadAdminDataAsync();
            });
        }

        private bool RequireLogin()
        {
            if (_client.IsAuthenticated)
                return true;
            MessageBox.Show(this, "Для этой операции необходимо войти в аккаунт.");
            return false;
        }

        private ProductDto GetSelectedProduct()
        {
            var product = ProductsGrid.SelectedItem as ProductDto;
            if (product == null)
                throw new InvalidOperationException("Выберите товар в каталоге.");
            return product;
        }

        private static int ReadPositiveInt(string text, string fieldName)
        {
            int value;
            if (!int.TryParse(text, out value) || value <= 0)
                throw new InvalidOperationException(fieldName + " должно быть целым положительным числом.");
            return value;
        }

        private static int ReadNonNegativeInt(string text, string fieldName)
        {
            int value;
            if (!int.TryParse(text, out value) || value < 0)
                throw new InvalidOperationException(fieldName + " должно быть неотрицательным целым числом.");
            return value;
        }

        private static decimal ReadDecimal(string text, string fieldName)
        {
            decimal value;
            if (!TryDecimal(text, out value))
                throw new InvalidOperationException("Некорректное значение: " + fieldName + ".");
            return value;
        }

        private static bool TryDecimal(string text, out decimal value)
        {
            return decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value) ||
                   decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        private async void AddCart_Click(object sender, RoutedEventArgs e)
        {
            if (!RequireLogin()) return;
            await RunSafe(async () =>
            {
                var product = GetSelectedProduct();
                var quantity = ReadPositiveInt(QuantityBox.Text, "Количество");
                var cart = await _client.PostAsync<CartDto>(
                    "api/cart/items/" + product.ProductId,
                    new CartItemRequest { Quantity = quantity });
                UpdateCartView(cart);
            });
        }

        private async void AddFavorite_Click(object sender, RoutedEventArgs e)
        {
            if (!RequireLogin()) return;
            await RunSafe(async () =>
            {
                var product = GetSelectedProduct();
                await _client.PostNoContentAsync("api/favorites/" + product.ProductId, null);
                await LoadFavoritesAsync();
            });
        }

        private void BuyNow_Click(object sender, RoutedEventArgs e)
        {
            if (!RequireLogin()) return;
            try
            {
                var product = GetSelectedProduct();
                _buyNowProductId = product.ProductId;
                _buyNowQuantity = ReadPositiveInt(QuantityBox.Text, "Количество");
                CheckoutInfoText.Text = "Покупка одного товара: " + product.Name +
                    ", количество: " + _buyNowQuantity;
                CheckoutTab.IsSelected = true;
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message);
            }
        }

        private async void SubmitReview_Click(object sender, RoutedEventArgs e)
        {
            if (!RequireLogin()) return;
            await RunSafe(async () =>
            {
                var product = GetSelectedProduct();
                var ratingItem = RatingCombo.SelectedItem as ComboBoxItem;
                var rating = byte.Parse((ratingItem ?? RatingCombo.Items[4] as ComboBoxItem).Content.ToString());
                await _client.PostAsync<ReviewDto>(
                    "api/products/" + product.ProductId + "/reviews",
                    new ReviewRequest { Rating = rating, ReviewText = ReviewTextBox.Text });
                ReviewTextBox.Text = string.Empty;
                await ShowSelectedProductAsync();
                await LoadProductsAsync();
            });
        }

        private async Task LoadFavoritesAsync()
        {
            FavoritesGrid.ItemsSource = await _client.GetAsync<List<ProductDto>>("api/favorites");
        }

        private async void RemoveFavorite_Click(object sender, RoutedEventArgs e)
        {
            if (!RequireLogin()) return;
            await RunSafe(async () =>
            {
                var product = FavoritesGrid.SelectedItem as ProductDto;
                if (product == null) throw new InvalidOperationException("Выберите товар в избранном.");
                await _client.DeleteAsync("api/favorites/" + product.ProductId);
                await LoadFavoritesAsync();
            });
        }

        private async void MoveFavorite_Click(object sender, RoutedEventArgs e)
        {
            if (!RequireLogin()) return;
            await RunSafe(async () =>
            {
                var product = FavoritesGrid.SelectedItem as ProductDto;
                if (product == null) throw new InvalidOperationException("Выберите товар в избранном.");
                await _client.PostNoContentAsync(
                    "api/favorites/" + product.ProductId + "/move-to-cart", null);
                await LoadFavoritesAsync();
                await LoadCartAsync();
            });
        }

        private async Task LoadCartAsync()
        {
            var cart = await _client.GetAsync<CartDto>("api/cart");
            UpdateCartView(cart);
        }

        private void UpdateCartView(CartDto cart)
        {
            CartGrid.ItemsSource = cart.Items;
            CartTotalText.Text = "Итого: " + cart.TotalAmount.ToString("N2") + " ₽";
        }

        private async void UpdateCart_Click(object sender, RoutedEventArgs e)
        {
            if (!RequireLogin()) return;
            await RunSafe(async () =>
            {
                var item = CartGrid.SelectedItem as CartItemDto;
                if (item == null) throw new InvalidOperationException("Выберите строку корзины.");
                var cart = await _client.PutAsync<CartDto>(
                    "api/cart/items/" + item.Product.ProductId,
                    new CartItemRequest { Quantity = item.Quantity });
                UpdateCartView(cart);
            });
        }

        private async void RemoveCartItem_Click(object sender, RoutedEventArgs e)
        {
            if (!RequireLogin()) return;
            await RunSafe(async () =>
            {
                var item = CartGrid.SelectedItem as CartItemDto;
                if (item == null) throw new InvalidOperationException("Выберите строку корзины.");
                var cart = await _client.DeleteAsyncWithResult<CartDto>(
                    "api/cart/items/" + item.Product.ProductId);
                UpdateCartView(cart);
            });
        }

        private void CheckoutCart_Click(object sender, RoutedEventArgs e)
        {
            if (!RequireLogin()) return;
            var items = CartGrid.ItemsSource as List<CartItemDto>;
            if (items == null || items.Count == 0)
            {
                MessageBox.Show(this, "Корзина пуста.");
                return;
            }
            _buyNowProductId = 0;
            CheckoutInfoText.Text = "Оформление всех товаров из корзины. " + CartTotalText.Text;
            CheckoutTab.IsSelected = true;
        }

        private void ReceivingMethodCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PickupPanel == null || DeliveryPanel == null)
                return;
            var item = ReceivingMethodCombo.SelectedItem as ComboBoxItem;
            var method = item == null || item.Tag == null ? "Pickup" : item.Tag.ToString();
            var isDelivery = method == "Delivery";
            DeliveryPanel.Visibility = isDelivery ? Visibility.Visible : Visibility.Collapsed;
            PickupPanel.Visibility = isDelivery ? Visibility.Collapsed : Visibility.Visible;
        }

        private async void PlaceOrder_Click(object sender, RoutedEventArgs e)
        {
            if (!RequireLogin()) return;
            await RunSafe(async () =>
            {
                var methodItem = ReceivingMethodCombo.SelectedItem as ComboBoxItem;
                var method = methodItem == null || methodItem.Tag == null
                    ? "Pickup"
                    : methodItem.Tag.ToString();
                var pickupPoint = PickupPointCombo.SelectedItem as PickupPointDto;
                var request = new CheckoutRequest
                {
                    ReceivingMethod = method,
                    DeliveryAddress = DeliveryAddressBox.Text,
                    PickupPointId = method == "Pickup" && pickupPoint != null
                        ? (int?)pickupPoint.PickupPointId
                        : null
                };

                OrderDto order;
                if (_buyNowProductId > 0)
                {
                    order = await _client.PostAsync<OrderDto>("api/orders/buy-now", new BuyNowRequest
                    {
                        ProductId = _buyNowProductId,
                        Quantity = _buyNowQuantity,
                        ReceivingMethod = request.ReceivingMethod,
                        DeliveryAddress = request.DeliveryAddress,
                        PickupPointId = request.PickupPointId
                    });
                }
                else
                {
                    order = await _client.PostAsync<OrderDto>("api/orders/from-cart", request);
                }
                _buyNowProductId = 0;
                CheckoutInfoText.Text = "Заказ №" + order.OrderId + " успешно оформлен.";
                MessageBox.Show(this, CheckoutInfoText.Text, "GMWOG");
                await LoadProductsAsync();
                await LoadPrivateDataAsync();
            });
        }

        private async Task LoadOrdersAsync()
        {
            if (!_client.IsAuthenticated)
                return;
            var item = OrderSortCombo.SelectedItem as ComboBoxItem;
            var sort = item == null || item.Tag == null ? "desc" : item.Tag.ToString();
            OrdersGrid.ItemsSource = await _client.GetAsync<List<OrderDto>>("api/orders?sort=" + sort);
            OrderItemsGrid.ItemsSource = null;
        }

        private async void LoadOrders_Click(object sender, RoutedEventArgs e)
        {
            if (!RequireLogin()) return;
            await RunSafe(LoadOrdersAsync);
        }

        private async void OrderSortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isLoaded && _client.IsAuthenticated)
                await RunSafe(LoadOrdersAsync);
        }

        private void OrdersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var order = OrdersGrid.SelectedItem as OrderDto;
            OrderItemsGrid.ItemsSource = order == null ? null : order.Items;
        }

        private async Task LoadAdminDataAsync()
        {
            if (!_client.IsAdmin)
                return;
            AdminPickupPointsGrid.ItemsSource = await _client.GetAsync<List<PickupPointDto>>(
                "api/admin/pickup-points");
            AdminOrderStatusCombo.ItemsSource = await _client.GetAsync<List<OrderStatusDto>>(
                "api/admin/order-statuses");
            await LoadAdminOrdersAsync();
        }

        private void NewProduct_Click(object sender, RoutedEventArgs e)
        {
            _editingProductId = 0;
            AdminProductsGrid.SelectedItem = null;
            AdminProductName.Text = string.Empty;
            AdminProductDescription.Text = string.Empty;
            AdminProductPrice.Text = "1";
            AdminProductStock.Text = "0";
            AdminProductUnits.Text = string.Empty;
            AdminProductImage.Text = "images/products/placeholder.png";
            AdminProductAvailable.IsChecked = true;
        }

        private void AdminProductsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var product = AdminProductsGrid.SelectedItem as ProductDto;
            if (product == null) return;
            _editingProductId = product.ProductId;
            AdminProductName.Text = product.Name;
            AdminProductDescription.Text = product.Description;
            AdminProductPrice.Text = product.Price.ToString(CultureInfo.CurrentCulture);
            AdminProductStock.Text = product.StockQuantity.ToString();
            AdminProductUnits.Text = product.UnitsPerPackage.HasValue
                ? product.UnitsPerPackage.Value.ToString()
                : string.Empty;
            AdminProductImage.Text = product.ImageUrl.TrimStart('/');
            AdminProductAvailable.IsChecked = product.IsAvailable;
            AdminProductCategory.SelectedValue = product.CategoryId;
            AdminProductCategory.SelectedValuePath = "CategoryId";
            AdminProductCategory.SelectedValue = product.CategoryId;
        }

        private async void SaveProduct_Click(object sender, RoutedEventArgs e)
        {
            await RunSafe(async () =>
            {
                var category = AdminProductCategory.SelectedItem as CategoryDto;
                if (category == null) throw new InvalidOperationException("Выберите категорию.");
                int? units = string.IsNullOrWhiteSpace(AdminProductUnits.Text)
                    ? (int?)null
                    : ReadPositiveInt(AdminProductUnits.Text, "Количество в упаковке");
                var request = new SaveProductRequest
                {
                    CategoryId = category.CategoryId,
                    Name = AdminProductName.Text,
                    Description = AdminProductDescription.Text,
                    Price = ReadDecimal(AdminProductPrice.Text, "Цена"),
                    StockQuantity = ReadNonNegativeInt(AdminProductStock.Text, "Остаток"),
                    UnitsPerPackage = units,
                    ImagePath = AdminProductImage.Text,
                    IsAvailable = AdminProductAvailable.IsChecked == true
                };
                if (_editingProductId == 0)
                    await _client.PostAsync<ProductDto>("api/admin/products", request);
                else
                    await _client.PutAsync<ProductDto>("api/admin/products/" + _editingProductId, request);
                await LoadProductsAsync();
            });
        }

        private void NewCategory_Click(object sender, RoutedEventArgs e)
        {
            _editingCategoryId = 0;
            AdminCategoriesGrid.SelectedItem = null;
            AdminCategoryName.Text = string.Empty;
            AdminCategoryDescription.Text = string.Empty;
        }

        private void AdminCategoriesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var category = AdminCategoriesGrid.SelectedItem as CategoryDto;
            if (category == null) return;
            _editingCategoryId = category.CategoryId;
            AdminCategoryName.Text = category.Name;
            AdminCategoryDescription.Text = category.Description;
        }

        private async void SaveCategory_Click(object sender, RoutedEventArgs e)
        {
            await RunSafe(async () =>
            {
                var request = new SaveCategoryRequest
                {
                    Name = AdminCategoryName.Text,
                    Description = AdminCategoryDescription.Text
                };
                if (_editingCategoryId == 0)
                    await _client.PostAsync<CategoryDto>("api/admin/categories", request);
                else
                    await _client.PutAsync<CategoryDto>("api/admin/categories/" + _editingCategoryId, request);
                await LoadCategoriesAsync();
                await LoadProductsAsync();
            });
        }

        private void NewPickupPoint_Click(object sender, RoutedEventArgs e)
        {
            _editingPickupPointId = 0;
            AdminPickupPointsGrid.SelectedItem = null;
            AdminPickupName.Text = string.Empty;
            AdminPickupAddress.Text = string.Empty;
            AdminPickupActive.IsChecked = true;
        }

        private void AdminPickupPointsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var point = AdminPickupPointsGrid.SelectedItem as PickupPointDto;
            if (point == null) return;
            _editingPickupPointId = point.PickupPointId;
            AdminPickupName.Text = point.Name;
            AdminPickupAddress.Text = point.Address;
            AdminPickupActive.IsChecked = point.IsActive;
        }

        private async void SavePickupPoint_Click(object sender, RoutedEventArgs e)
        {
            await RunSafe(async () =>
            {
                var request = new SavePickupPointRequest
                {
                    Name = AdminPickupName.Text,
                    Address = AdminPickupAddress.Text,
                    IsActive = AdminPickupActive.IsChecked == true
                };
                if (_editingPickupPointId == 0)
                    await _client.PostAsync<PickupPointDto>("api/admin/pickup-points", request);
                else
                    await _client.PutAsync<PickupPointDto>(
                        "api/admin/pickup-points/" + _editingPickupPointId, request);
                AdminPickupPointsGrid.ItemsSource = await _client.GetAsync<List<PickupPointDto>>(
                    "api/admin/pickup-points");
                await LoadPickupPointsAsync();
            });
        }

        private async Task LoadAdminOrdersAsync()
        {
            AdminOrdersGrid.ItemsSource = await _client.GetAsync<List<OrderDto>>("api/admin/orders");
            AdminOrderItemsGrid.ItemsSource = null;
        }

        private void AdminOrdersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var order = AdminOrdersGrid.SelectedItem as OrderDto;
            AdminOrderItemsGrid.ItemsSource = order == null ? null : order.Items;
        }

        private async void UpdateOrderStatus_Click(object sender, RoutedEventArgs e)
        {
            await RunSafe(async () =>
            {
                var order = AdminOrdersGrid.SelectedItem as OrderDto;
                var status = AdminOrderStatusCombo.SelectedItem as OrderStatusDto;
                if (order == null || status == null)
                    throw new InvalidOperationException("Выберите заказ и новый статус.");
                await _client.PutNoContentAsync(
                    "api/admin/orders/" + order.OrderId + "/status",
                    new UpdateOrderStatusRequest { OrderStatusId = status.OrderStatusId });
                await LoadAdminOrdersAsync();
            });
        }

        private async void AdminReviewProductCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_client.IsAdmin) return;
            await RunSafe(LoadAdminReviewsAsync);
        }

        private async Task LoadAdminReviewsAsync()
        {
            var product = AdminReviewProductCombo.SelectedItem as ProductDto;
            AdminReviewsGrid.ItemsSource = product == null
                ? null
                : await _client.GetAsync<List<ReviewDto>>(
                    "api/products/" + product.ProductId + "/reviews");
        }

        private async void DeleteReview_Click(object sender, RoutedEventArgs e)
        {
            await RunSafe(async () =>
            {
                var review = AdminReviewsGrid.SelectedItem as ReviewDto;
                if (review == null) throw new InvalidOperationException("Выберите отзыв.");
                await _client.DeleteAsync("api/admin/reviews/" + review.ReviewId);
                await LoadAdminReviewsAsync();
                await LoadProductsAsync();
            });
        }
    }
}
