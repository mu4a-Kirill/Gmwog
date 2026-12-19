import json
import time
import urllib.error
import urllib.request

BASE = "http://localhost:8080/"
results = []


def request(method, path, body=None, token=None):
    data = None if body is None else json.dumps(body).encode("utf-8")
    req = urllib.request.Request(BASE + path, data=data, method=method)
    req.add_header("Accept", "application/json")
    if data is not None:
        req.add_header("Content-Type", "application/json")
    if token:
        req.add_header("Authorization", "Bearer " + token)
    try:
        with urllib.request.urlopen(req, timeout=30) as response:
            text = response.read().decode("utf-8")
            return response.status, json.loads(text) if text else None
    except urllib.error.HTTPError as error:
        text = error.read().decode("utf-8")
        try:
            payload = json.loads(text) if text else None
        except json.JSONDecodeError:
            payload = text
        return error.code, payload


def check(name, condition, detail=""):
    if not condition:
        raise AssertionError(f"{name}: {detail}")
    results.append(name)
    print("PASS", name)


status, products = request("GET", "api/products")
check("Guest catalog", status == 200 and len(products) == 8, (status, products))
original = {p["productId"]: dict(p) for p in products}

status, _ = request("GET", "api/cart")
check("Guest cart returns 401", status == 401, status)

status, admin_auth = request("POST", "api/auth/login", {"login": "admin", "password": "Admin123!"})
check("Admin login", status == 200 and admin_auth["user"]["role"] == "Admin", (status, admin_auth))
admin_token = admin_auth["accessToken"]

status, _ = request("GET", "api/admin/orders", token=admin_token)
check("Admin orders access", status == 200, status)

login = "test_" + str(int(time.time()))
status, user_auth = request("POST", "api/auth/register", {
    "login": login,
    "password": "Demo123!",
    "confirmPassword": "Demo123!"
})
check("User registration", status == 200 and user_auth["user"]["role"] == "User", (status, user_auth))
user_token = user_auth["accessToken"]
user_id = user_auth["user"]["userId"]

status, _ = request("GET", "api/admin/orders", token=user_token)
check("User admin access returns 403", status == 403, status)

status, _ = request("POST", "api/favorites/2", token=user_token)
check("Add favorite", status == 200, status)
status, favorites = request("GET", "api/favorites", token=user_token)
check("Favorite list", status == 200 and any(p["productId"] == 2 for p in favorites), (status, favorites))

status, _ = request("POST", "api/favorites/2/move-to-cart", token=user_token)
check("Move favorite to cart", status == 200, status)
status, cart = request("POST", "api/cart/items/4", {"quantity": 1}, user_token)
check("Cart total", status == 200 and float(cart["totalAmount"]) == 1940.0, (status, cart))

status, review = request("POST", "api/products/2/reviews", {
    "rating": 5,
    "reviewText": "Проверочный отзыв интеграционного теста."
}, user_token)
check("Create review", status == 200, (status, review))
status, product2 = request("GET", "api/products/2")
check("Average rating", status == 200 and float(product2["averageRating"]) == 5.0, (status, product2))

status, order = request("POST", "api/orders/from-cart", {
    "receivingMethod": "Pickup",
    "pickupPointId": 1
}, user_token)
check("Create order", status == 200 and len(order["items"]) == 2, (status, order))
order_id = order["orderId"]

status, history = request("GET", "api/orders?sort=desc", token=user_token)
check("Order history", status == 200 and any(o["orderId"] == order_id for o in history), (status, history))

status, _ = request("POST", "api/orders/buy-now", {
    "productId": 6,
    "quantity": 1,
    "receivingMethod": "Delivery",
    "deliveryAddress": "Тестовый адрес"
}, user_token)
check("Cheap delivery rejected", status == 400, status)

status, _ = request("POST", "api/orders/buy-now", {
    "productId": 7,
    "quantity": 1,
    "receivingMethod": "Pickup",
    "pickupPointId": 1
}, user_token)
check("Out of stock rejected", status == 409, status)

status, statuses = request("GET", "api/admin/order-statuses", token=admin_token)
processing = next(s for s in statuses if s["code"] == "Processing")
status, _ = request("PUT", f"api/admin/orders/{order_id}/status", {
    "orderStatusId": processing["orderStatusId"]
}, admin_token)
check("Admin changes status", status == 200, status)

status, admin_products = request("GET", "api/admin/products", token=admin_token)
current2 = next(p for p in admin_products if p["productId"] == 2)
product_request = {
    "categoryId": current2["categoryId"],
    "name": current2["name"],
    "description": current2["description"],
    "price": float(current2["price"]) + 100,
    "imagePath": current2["imageUrl"].lstrip("/"),
    "stockQuantity": current2["stockQuantity"],
    "unitsPerPackage": current2.get("unitsPerPackage"),
    "isAvailable": current2["isAvailable"]
}
status, _ = request("PUT", "api/admin/products/2", product_request, admin_token)
check("Admin updates product", status == 200, status)
status, history = request("GET", "api/orders?sort=desc", token=user_token)
saved_order = next(o for o in history if o["orderId"] == order_id)
saved_item = next(i for i in saved_order["items"] if i["productId"] == 2)
check("Historical price snapshot", float(saved_item["unitPrice"]) == float(original[2]["price"]), saved_item)

product_request["price"] = float(original[2]["price"])
request("PUT", "api/admin/products/2", product_request, admin_token)

print(f"\n{len(results)} checks passed")
print(json.dumps({
    "testLogin": login,
    "testUserId": user_id,
    "testOrderId": order_id,
    "testReviewId": review["reviewId"]
}, ensure_ascii=False))
