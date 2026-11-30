
using SQLite;
using FINAL_PROJECT_GLAM.Models;
using FINAL_PROJECT_GLAM.Helpers;

namespace FINAL_PROJECT_GLAM.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? database;

        public async Task InitAsync()
        {
            if (database != null)
                return;

            string dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "glamcart.db3");

            database = new SQLiteAsyncConnection(dbPath);

            await database.CreateTableAsync<Product>();
            await database.CreateTableAsync<User>();
            await database.CreateTableAsync<CartItem>();
            await database.CreateTableAsync<Order>();
            await database.CreateTableAsync<OrderItem>();

            await SeedProductsAsync();
            await UpdateProductImagesAsync();
        }

        // ADD THE ORIGINAL 15 MAKEUP PRODUCTS

        private async Task SeedProductsAsync()
        {
            if (await database!.Table<Product>().CountAsync() > 0)
                return;

            var products = new List<Product>
            {
                new Product
                {
                    Name = "Power Grip Primer",
                    Category = "Primer",
                    Price = 11,
                    Stock = 30,
                    Description = "Hydrating gel-based makeup primer.",
                    Shades = "",
                    Image = "primer.jpg",
                    IsFeatured = true
                },

                new Product
                {
                    Name = "Poreless Putty Primer",
                    Category = "Primer",
                    Price = 11,
                    Stock = 25,
                    Description = "Smooths the look of pores.",
                    Shades = "",
                    Image = "puttyprimer.jpg"
                },

                new Product
                {
                    Name = "Soft Glam Satin Foundation",
                    Category = "Foundation",
                    Price = 8,
                    Stock = 30,
                    Description = "Medium coverage satin foundation.",
                    Shades = "Light,Medium,Deep",
                    Image = "foundation.png",
                    IsFeatured = true
                },

                new Product
                {
                    Name = "Halo Glow Liquid Filter",
                    Category = "Foundation",
                    Price = 15,
                    Stock = 25,
                    Description = "Glow-enhancing complexion booster.",
                    Shades = "Fair,Medium,Tan",
                    Image = "haloglow.jpg",
                    IsFeatured = true
                },

                new Product
                {
                    Name = "Hydrating Camo Concealer",
                    Category = "Concealer",
                    Price = 8,
                    Stock = 30,
                    Description = "Full coverage hydrating concealer.",
                    Shades = "Light,Medium,Deep",
                    Image = "concealer.jpg"
                },

                new Product
                {
                    Name = "Camo Liquid Blush",
                    Category = "Blush",
                    Price = 8,
                    Stock = 35,
                    Description = "Highly pigmented liquid blush.",
                    Shades = "Dusty Rose,Peach Perfect,Pinky Promise",
                    Image = "blush.jpg",
                    IsFeatured = true
                },

                new Product
                {
                    Name = "Putty Blush",
                    Category = "Blush",
                    Price = 7,
                    Stock = 25,
                    Description = "Creamy blush with a soft finish.",
                    Shades = "Bora Bora,Turks and Caicos,Tahiti",
                    Image = "puttyblush.jpg"
                },

                new Product
                {
                    Name = "Glow Reviver Lip Oil",
                    Category = "Lips",
                    Price = 9,
                    Stock = 40,
                    Description = "Hydrating lip oil with a glossy finish.",
                    Shades = "Pink Quartz,Rose Envy,Honey Talks",
                    Image = "lipoil.png",
                    IsFeatured = true
                },

                new Product
                {
                    Name = "O FACE Satin Lipstick",
                    Category = "Lips",
                    Price = 10,
                    Stock = 30,
                    Description = "Creamy satin finish lipstick.",
                    Shades = "Standing Ovation,Dirty Talk,Effortless",
                    Image = "lipstick.png"
                },

                new Product
                {
                    Name = "Cream Glide Lip Liner",
                    Category = "Lips",
                    Price = 2,
                    Stock = 40,
                    Description = "Smooth and creamy lip liner.",
                    Shades = "Pink,Neutral Brown,Mauve",
                    Image = "lipliner.png"
                },

                new Product
                {
                    Name = "Lash XTNDR Mascara",
                    Category = "Eyes",
                    Price = 8,
                    Stock = 30,
                    Description = "Lengthening tubing mascara.",
                    Shades = "",
                    Image = "mascara.jpg"
                },

                new Product
                {
                    Name = "Bite Size Eyeshadow",
                    Category = "Eyes",
                    Price = 3,
                    Stock = 30,
                    Description = "Four-shade eyeshadow palette.",
                    Shades = "Rose Water,Cream and Sugar,Berry Bad",
                    Image = "eyeshadow.jpg"
                },

                new Product
                {
                    Name = "Wow Brow Gel",
                    Category = "Brows",
                    Price = 5,
                    Stock = 30,
                    Description = "Volumizing eyebrow gel.",
                    Shades = "Taupe,Neutral Brown,Deep Brown",
                    Image = "browgel.jpg"
                },

                new Product
                {
                    Name = "Halo Glow Setting Powder",
                    Category = "Setting",
                    Price = 8,
                    Stock = 25,
                    Description = "Lightweight setting powder.",
                    Shades = "Light,Medium,Deep",
                    Image = "powder.png"
                },

                new Product
                {
                    Name = "Stay All Night Setting Mist",
                    Category = "Setting",
                    Price = 10,
                    Stock = 25,
                    Description = "Long-lasting makeup setting spray.",
                    Shades = "",
                    Image = "settingmist.jpg"
                }
            };

            await database.InsertAllAsync(products);
        }

        // UPDATE IMAGE FILENAMES IN THE EXISTING DATABASE

        private async Task UpdateProductImagesAsync()
        {
            var imageUpdates = new Dictionary<string, string>
            {
                { "Power Grip Primer", "primer.jpg" },
                { "Poreless Putty Primer", "puttyprimer.jpg" },
                { "Soft Glam Satin Foundation", "foundation.png" },
                { "Halo Glow Liquid Filter", "haloglow.jpg" },
                { "Hydrating Camo Concealer", "concealer.jpg" },
                { "Camo Liquid Blush", "blush.jpg" },
                { "Putty Blush", "puttyblush.jpg" },
                { "Glow Reviver Lip Oil", "lipoil.png" },
                { "O FACE Satin Lipstick", "lipstick.png" },
                { "Cream Glide Lip Liner", "lipliner.png" },
                { "Lash XTNDR Mascara", "mascara.jpg" },
                { "Bite Size Eyeshadow", "eyeshadow.jpg" },
                { "Wow Brow Gel", "browgel.jpg" },
                { "Halo Glow Setting Powder", "powder.png" },
                { "Stay All Night Setting Mist", "settingmist.jpg" }
            };

            var products = await database!
                .Table<Product>()
                .ToListAsync();

            foreach (var product in products)
            {
                if (!imageUpdates.TryGetValue(
                    product.Name, out string? correctImage))
                {
                    continue;
                }

                // Only replace original image references.
                // Keep any custom image chosen by an admin.
                string originalImage = Path.ChangeExtension(
                    correctImage, ".png");

                if (product.Image == originalImage ||
                    string.IsNullOrWhiteSpace(product.Image))
                {
                    if (product.Image != correctImage)
                    {
                        product.Image = correctImage;
                        await database.UpdateAsync(product);
                    }
                }
            }
        }

        // PRODUCT METHODS

        public async Task<List<Product>> GetProductsAsync()
        {
            await InitAsync();

            return await database!
                .Table<Product>()
                .ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(
            int productId)
        {
            await InitAsync();

            return await database!
                .Table<Product>()
                .Where(p => p.ProductID == productId)
                .FirstOrDefaultAsync();
        }

        public async Task<int> SaveProductAsync(Product product)
        {
            await InitAsync();

            if (product.ProductID == 0)
                return await database!.InsertAsync(product);

            return await database!.UpdateAsync(product);
        }

        public async Task<int> DeleteProductAsync(Product product)
        {
            await InitAsync();

            return await database!.DeleteAsync(product);
        }

        // CUSTOMER METHODS

        public async Task<bool> RegisterUserAsync(User user)
        {
            await InitAsync();

            string username = user.Username.Trim();

            var existingUser = await database!
                .Table<User>()
                .Where(u => u.Username == username)
                .FirstOrDefaultAsync();

            if (existingUser != null)
                return false;

            user.Username = username;
            user.Role = "Customer";

            await database.InsertAsync(user);

            return true;
        }

        public async Task<User?> LoginUserAsync(
            string username, string password)
        {
            await InitAsync();

            string cleanUsername = username.Trim();

            var user = await database!
                .Table<User>()
                .Where(u => u.Username == cleanUsername)
                .FirstOrDefaultAsync();

            if (user == null)
                return null;

            if (!PasswordHelper.VerifyPassword(
                    password, user.PasswordHash))
                return null;

            return user;
        }

        // SHOPPING CART METHODS

        public async Task AddToCartAsync(
            int userId,
            int productId,
            string shade,
            int quantity)
        {
            await InitAsync();

            if (userId <= 0 || quantity <= 0)
                throw new ArgumentException(
                    "Invalid cart information.");

            var product = await GetProductByIdAsync(productId);

            if (product == null)
                throw new InvalidOperationException(
                    "Product not found.");

            if (product.Stock < quantity)
                throw new InvalidOperationException(
                    "Not enough stock available.");

            string[] availableShades = product.Shades.Split(
                ',',
                StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries);

            if (availableShades.Length > 0 &&
                !availableShades.Contains(shade))
                throw new InvalidOperationException(
                    "Please select a valid shade.");

            if (availableShades.Length == 0 &&
                !string.IsNullOrEmpty(shade))
                throw new InvalidOperationException(
                    "This product has no shade selection.");

            var existing = await database!
                .Table<CartItem>()
                .Where(c =>
                    c.UserID == userId &&
                    c.ProductID == productId &&
                    c.Shade == shade)
                .FirstOrDefaultAsync();

            int newQuantity =
                quantity + (existing?.Quantity ?? 0);

            if (newQuantity > product.Stock)
                throw new InvalidOperationException(
                    "Not enough stock available.");

            if (existing != null)
            {
                existing.Quantity = newQuantity;
                await database.UpdateAsync(existing);
            }
            else
            {
                await database.InsertAsync(new CartItem
                {
                    UserID = userId,
                    ProductID = productId,
                    Shade = shade,
                    Quantity = quantity
                });
            }
        }

        public async Task<List<CartDisplayItem>> GetCartItemsAsync(
            int userId)
        {
            await InitAsync();

            var cartItems = await database!
                .Table<CartItem>()
                .Where(c => c.UserID == userId)
                .ToListAsync();

            var result = new List<CartDisplayItem>();

            foreach (var item in cartItems)
            {
                var product = await GetProductByIdAsync(
                    item.ProductID);

                if (product == null)
                    continue;

                result.Add(new CartDisplayItem
                {
                    CartItemID = item.CartItemID,
                    ProductID = item.ProductID,
                    Name = product.Name,
                    Image = product.Image,
                    Shade = item.Shade,
                    Quantity = item.Quantity,
                    Price = product.Price
                });
            }

            return result;
        }

        public async Task RemoveCartItemAsync(
            int userId,
            int cartItemId)
        {
            await InitAsync();

            var item = await database!
                .Table<CartItem>()
                .Where(c =>
                    c.CartItemID == cartItemId &&
                    c.UserID == userId)
                .FirstOrDefaultAsync();

            if (item != null)
                await database.DeleteAsync(item);
        }

        // CHECKOUT AND ORDER METHODS

        public async Task<int> PlaceOrderAsync(
            int userId,
            string fullName,
            string shippingAddress)
        {
            await InitAsync();

            if (userId <= 0 ||
                string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(shippingAddress))
            {
                throw new ArgumentException(
                    "Please provide valid shipping information.");
            }

            int createdOrderId = 0;

            // All checkout changes happen in one transaction.
            // If any step fails, SQLite rolls them back.
            await database!.RunInTransactionAsync(connection =>
            {
                var customer = connection
                    .Table<User>()
                    .FirstOrDefault(u => u.UserID == userId);

                if (customer == null ||
                    customer.Role != "Customer")
                {
                    throw new InvalidOperationException(
                        "Please sign in as a customer.");
                }

                var cart = connection
                    .Table<CartItem>()
                    .Where(c => c.UserID == userId)
                    .ToList();

                if (cart.Count == 0)
                {
                    throw new InvalidOperationException(
                        "Your shopping cart is empty.");
                }

                var orderItems = new List<OrderItem>();

                var quantitiesByProduct =
                    new Dictionary<int, int>();

                double total = 0;

                foreach (var cartItem in cart)
                {
                    if (cartItem.Quantity <= 0)
                    {
                        throw new InvalidOperationException(
                            "An item has an invalid quantity.");
                    }

                    var product = connection
                        .Table<Product>()
                        .FirstOrDefault(p =>
                            p.ProductID == cartItem.ProductID);

                    if (product == null)
                    {
                        throw new InvalidOperationException(
                            "A product in your cart is unavailable.");
                    }

                    string shade = cartItem.Shade ?? "";

                    string[] validShades = product.Shades.Split(
                        ',',
                        StringSplitOptions.RemoveEmptyEntries |
                        StringSplitOptions.TrimEntries);

                    if (validShades.Length > 0 &&
                        !validShades.Contains(shade))
                    {
                        throw new InvalidOperationException(
                            $"Invalid shade for {product.Name}.");
                    }

                    if (validShades.Length == 0 &&
                        !string.IsNullOrEmpty(shade))
                    {
                        throw new InvalidOperationException(
                            $"Invalid shade for {product.Name}.");
                    }

                    if (!quantitiesByProduct.ContainsKey(
                            product.ProductID))
                    {
                        quantitiesByProduct[product.ProductID] = 0;
                    }

                    quantitiesByProduct[product.ProductID] +=
                        cartItem.Quantity;

                    if (quantitiesByProduct[product.ProductID] >
                        product.Stock)
                    {
                        throw new InvalidOperationException(
                            $"Not enough stock for {product.Name}.");
                    }

                    total += product.Price * cartItem.Quantity;

                    orderItems.Add(new OrderItem
                    {
                        ProductID = product.ProductID,
                        Quantity = cartItem.Quantity,
                        Price = product.Price,
                        Shade = shade
                    });
                }

                var order = new Order
                {
                    UserID = userId,
                    OrderDate = DateTime.Now,
                    TotalAmount = Math.Round(total, 2),
                    Status = "Placed",
                    FullName = fullName.Trim(),
                    ShippingAddress = shippingAddress.Trim()
                };

                connection.Insert(order);

                // Store the generated ID without returning
                // a value from the transaction delegate.
                createdOrderId = order.OrderID;

                foreach (var item in orderItems)
                {
                    item.OrderID = createdOrderId;
                    connection.Insert(item);
                }

                foreach (var pair in quantitiesByProduct)
                {
                    var product = connection
                        .Table<Product>()
                        .First(p => p.ProductID == pair.Key);

                    product.Stock -= pair.Value;

                    connection.Update(product);
                }

                foreach (var cartItem in cart)
                {
                    connection.Delete(cartItem);
                }
            });

            return createdOrderId;
        }

        public async Task<Order?> GetOrderByIdAsync(
            int userId,
            int orderId)
        {
            await InitAsync();

            return await database!
                .Table<Order>()
                .Where(o =>
                    o.OrderID == orderId &&
                    o.UserID == userId)
                .FirstOrDefaultAsync();
        }

        public async Task<List<OrderItem>> GetOrderItemsAsync(
            int userId,
            int orderId)
        {
            await InitAsync();

            var order = await GetOrderByIdAsync(
                userId, orderId);

            if (order == null)
                return new List<OrderItem>();

            return await database!
                .Table<OrderItem>()
                .Where(i => i.OrderID == orderId)
                .ToListAsync();
        }
    }
}
