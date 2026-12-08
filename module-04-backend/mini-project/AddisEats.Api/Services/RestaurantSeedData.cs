using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public static class RestaurantSeedData
{
    public static List<Restaurant> CreateInitialRestaurants() =>
    [
        // Bole (5 restaurants)
        CreateRestaurant(1, "Yod Abyssinia", "Bole", "Traditional", 60.00m, "+251911100001", 0.15m,
        [
            new(101, "Doro Wat", "Traditional", 490.00m),
            new(102, "Special Kitfo", "Traditional", 560.00m),
            new(103, "Shekla Tibs", "Grill", 540.00m),
            new(104, "Beyaynetu", "Vegan", 340.00m),
            new(105, "Tej Bottle", "Beverage", 180.00m),
            new(106, "Buna Ceremony Cup", "Beverage", 70.00m)
        ]),
        CreateRestaurant(2, "2000 Habesha", "Bole", "Traditional", 65.00m, "+251911100002", 0.15m,
        [
            new(201, "Yebeg Tibs", "Grill", 520.00m),
            new(202, "Shiro Tegamino", "Vegan", 280.00m),
            new(203, "Dulet", "Traditional", 410.00m),
            new(204, "Gomen Besiga", "Traditional", 450.00m),
            new(205, "Fresh Mango Juice", "Beverage", 130.00m),
            new(206, "Macchiato", "Beverage", 65.00m)
        ]),
        CreateRestaurant(3, "Kategna Bole", "Bole", "Traditional", 55.00m, "+251911100003", 0.12m,
        [
            new(301, "Kategna Special", "Traditional", 510.00m),
            new(302, "Bozena Shiro", "Traditional", 360.00m),
            new(303, "Derek Tibs", "Grill", 580.00m),
            new(304, "Fasting Firfir", "Vegan", 270.00m),
            new(305, "Spris Juice", "Beverage", 140.00m),
            new(306, "Spiced Tea", "Beverage", 55.00m)
        ]),
        CreateRestaurant(4, "Savor Addis", "Bole", "Fusion", 70.00m, "+251911100004", 0.14m,
        [
            new(401, "Berbere Chicken Burger", "Grill", 460.00m),
            new(402, "Teff Flatbread Pizza", "Fusion", 490.00m),
            new(403, "Avocado Quinoa Salad", "Vegan", 350.00m),
            new(404, "Beef Shawarma Wrap", "Grill", 420.00m),
            new(405, "Iced Caramel Latte", "Beverage", 160.00m),
            new(406, "Mint Lemonade", "Beverage", 120.00m)
        ]),
        CreateRestaurant(5, "Tomoca Roasters Bole", "Bole", "Cafe", 45.00m, "+251911100005", 0.10m,
        [
            new(501, "Double Macchiato", "Beverage", 85.00m),
            new(502, "Yirgacheffe Pour Over", "Beverage", 130.00m),
            new(503, "Tuna Croissant", "Bakery", 290.00m),
            new(504, "Almond Muffin", "Bakery", 190.00m),
            new(505, "Chechebsa Bowl", "Breakfast", 260.00m),
            new(506, "Cold Brew Tonic", "Beverage", 150.00m)
        ]),

        // Kazanchis (3 restaurants)
        CreateRestaurant(6, "Totot Traditional", "Kazanchis", "Traditional", 75.00m, "+251911100006", 0.15m,
        [
            new(601, "Totot Platter", "Traditional", 690.00m),
            new(602, "Kitfo LebLeb", "Traditional", 540.00m),
            new(603, "Key Wat", "Traditional", 470.00m),
            new(604, "Misir Wat", "Vegan", 260.00m),
            new(605, "Beso Shake", "Beverage", 145.00m),
            new(606, "Ambo Mineral Water", "Beverage", 50.00m)
        ]),
        CreateRestaurant(7, "Marcus Addis Grill", "Kazanchis", "Grill", 85.00m, "+251911100007", 0.18m,
        [
            new(701, "Chargrilled Ribeye", "Grill", 950.00m),
            new(702, "Awaze Lamb Chops", "Grill", 820.00m),
            new(703, "Nile Perch Fillet", "Seafood", 680.00m),
            new(704, "Roasted Beet Salad", "Vegan", 380.00m),
            new(705, "Passionfruit Fizz", "Beverage", 175.00m),
            new(706, "Espresso", "Beverage", 80.00m)
        ]),
        CreateRestaurant(8, "Kazanchis Corner Kitchen", "Kazanchis", "Ethiopian", 60.00m, "+251911100008", 0.12m,
        [
            new(801, "Quanta Firfir", "Traditional", 390.00m),
            new(802, "Enkulal Firfir", "Breakfast", 250.00m),
            new(803, "Shiro Bozena", "Traditional", 350.00m),
            new(804, "Atakilt Wat", "Vegan", 240.00m),
            new(805, "Papaya Juice", "Beverage", 125.00m),
            new(806, "Black Tea", "Beverage", 45.00m)
        ]),

        // Piassa (2 restaurants)
        CreateRestaurant(9, "Taitu Heritage Dining", "Piassa", "Traditional", 80.00m, "+251911100009", 0.14m,
        [
            new(901, "Royal Vegan Buffet", "Vegan", 420.00m),
            new(902, "Mahberawi Platter", "Traditional", 640.00m),
            new(903, "Tibs Firfir", "Traditional", 430.00m),
            new(904, "Kik Alicha", "Vegan", 250.00m),
            new(905, "Honey Tej", "Beverage", 190.00m),
            new(906, "Traditional Coffee", "Beverage", 60.00m)
        ]),
        CreateRestaurant(10, "Castelli Trattoria", "Piassa", "Italian", 90.00m, "+251911100010", 0.16m,
        [
            new(1001, "Tagliatelle Bolognese", "Pasta", 540.00m),
            new(1002, "Penne Arrabbiata", "Vegan", 410.00m),
            new(1003, "Grilled Lake Tilapia", "Seafood", 620.00m),
            new(1004, "Margherita Pizza", "Pizza", 460.00m),
            new(1005, "Tiramisu", "Dessert", 280.00m),
            new(1006, "Sparkling Water", "Beverage", 75.00m)
        ]),

        // Sarbet (2 restaurants)
        CreateRestaurant(11, "Dashen Traditional House", "Sarbet", "Traditional", 70.00m, "+251911100011", 0.13m,
        [
            new(1101, "Zilzil Tibs", "Grill", 530.00m),
            new(1102, "Gored Gored", "Traditional", 560.00m),
            new(1103, "Tegamino Shiro", "Vegan", 275.00m),
            new(1104, "Ful Special", "Breakfast", 240.00m),
            new(1105, "Avocado Juice", "Beverage", 135.00m),
            new(1106, "Ginger Tea", "Beverage", 55.00m)
        ]),
        CreateRestaurant(12, "Sarbet Spice & Grill", "Sarbet", "Grill", 65.00m, "+251911100012", 0.12m,
        [
            new(1201, "Mixed Grill Platter", "Grill", 790.00m),
            new(1202, "Spicy Chicken Wings", "Grill", 430.00m),
            new(1203, "Veggie Rice Bowl", "Vegan", 320.00m),
            new(1204, "Lamb Skewers", "Grill", 510.00m),
            new(1205, "Strawberry Smoothie", "Beverage", 155.00m),
            new(1206, "Iced Tea", "Beverage", 90.00m)
        ]),

        // Empty-menu restaurant for testing 200 [] vs 404 on /restaurants/{id}/menu
        CreateRestaurant(13, "Selam Bistro (Opening Soon)", "Piassa", "Traditional", 75.00m, "+251911100013", 0.12m, [])
    ];

    private static Restaurant CreateRestaurant(
        int id,
        string name,
        string area,
        string cuisine,
        decimal deliveryFeeEtb,
        string ownerPhone,
        decimal commissionRate,
        List<MenuItemDto> menuItems) =>
        new()
        {
            Id = id,
            Name = name,
            Area = area,
            Cuisine = cuisine,
            DeliveryFeeEtb = deliveryFeeEtb,
            OwnerPhone = ownerPhone,
            CommissionRate = commissionRate,
            MenuItems = menuItems
        };
}
