using Catalog.API.Models;
using Marten.Schema;

namespace Catalog.API.Data
{
    public class CatalogInitialData : IInitialData
    {
        public async Task Populate(IDocumentSession session, CancellationToken cancellation)
        {
            if (await session.Query<Product>().AnyAsync(cancellation))
                return;

            foreach (var product in GetPreconfiguredProducts())
                session.Store(product);

            await session.SaveChangesAsync(cancellation);
        }

        private static IEnumerable<Product> GetPreconfiguredProducts() =>
            new List<Product>
            {
                new Product
                {
                    Id = new Guid("5334c996-8458-4ca1-9aa6-558f697d13f3"),
                    Name = "IPhone X",
                    Description = "This phone is the company's biggest change to its flagship smartphone in years. It includes a bold new design and an edge-to-edge OLED display.",
                    ImageFile = "product-1.png",
                    Price = 950.00M,
                    Category = new List<string> { "Smart Phone" }
                },
                new Product
                {
                    Id = new Guid("c67d6323-e8b1-4bdf-9a75-b0d0d2e7e914"),
                    Name = "Samsung 10",
                    Description = "A flagship Android phone with a bright AMOLED display, fast performance and a versatile triple camera system.",
                    ImageFile = "product-2.png",
                    Price = 840.00M,
                    Category = new List<string> { "Smart Phone" }
                },
                new Product
                {
                    Id = new Guid("4f136e9f-ff8c-4c1f-9a33-d12f689bdab8"),
                    Name = "Huawei Plus",
                    Description = "A large-screen smartphone with a long-lasting battery and a sharp high-resolution display for media and browsing.",
                    ImageFile = "product-3.png",
                    Price = 650.00M,
                    Category = new List<string> { "Smart Phone" }
                },
                new Product
                {
                    Id = new Guid("6ec1297b-ec0a-4aa1-be25-6726e3b51a27"),
                    Name = "Xiaomi Mi 9",
                    Description = "A fast mid-range phone with a premium glass design, Snapdragon performance and great value for money.",
                    ImageFile = "product-4.png",
                    Price = 470.00M,
                    Category = new List<string> { "Smart Phone" }
                },
                new Product
                {
                    Id = new Guid("a7ca06a9-11b7-4270-8db2-4b4b366bd38d"),
                    Name = "IPhone 15 Pro",
                    Description = "Titanium design with the A17 Pro chip, a 48MP main camera and USB-C. Apple's most capable iPhone.",
                    ImageFile = "product-5.png",
                    Price = 1199.00M,
                    Category = new List<string> { "Smart Phone" }
                },
                new Product
                {
                    Id = new Guid("603c0f30-f033-4e5f-a8a9-696284f21c80"),
                    Name = "Google Pixel 8",
                    Description = "Google's AI-first phone with an amazing computational camera, clean Android and seven years of updates.",
                    ImageFile = "product-6.png",
                    Price = 699.00M,
                    Category = new List<string> { "Smart Phone" }
                },
                new Product
                {
                    Id = new Guid("2a3794a2-7f6a-499d-b085-d0f02acdb814"),
                    Name = "MacBook Air 13",
                    Description = "Apple's thin and light laptop with the M-series chip, all-day battery life and a fanless silent design.",
                    ImageFile = "product-7.png",
                    Price = 1099.00M,
                    Category = new List<string> { "Laptop" }
                },
                new Product
                {
                    Id = new Guid("ede2eff6-2338-4e9b-86b3-cbb35935625d"),
                    Name = "Dell XPS 15",
                    Description = "A premium Windows laptop with a 15-inch InfinityEdge display, Intel Core i7 and dedicated graphics for creators.",
                    ImageFile = "product-8.png",
                    Price = 1499.00M,
                    Category = new List<string> { "Laptop" }
                },
                new Product
                {
                    Id = new Guid("43180800-91e0-449b-a170-55b7e8f2e813"),
                    Name = "Lenovo ThinkPad X1",
                    Description = "A business ultrabook known for its best-in-class keyboard, military-grade durability and light carbon-fiber body.",
                    ImageFile = "product-9.png",
                    Price = 1249.00M,
                    Category = new List<string> { "Laptop" }
                },
                new Product
                {
                    Id = new Guid("e7a19b02-e639-4f7a-8f32-05f747045389"),
                    Name = "HP Pavilion 14",
                    Description = "An affordable everyday laptop for study and office work with a 14-inch display and fast SSD storage.",
                    ImageFile = "product-10.png",
                    Price = 549.00M,
                    Category = new List<string> { "Laptop" }
                },
                new Product
                {
                    Id = new Guid("44dab4be-4372-4760-9785-00ce3441836f"),
                    Name = "IPad Pro 11",
                    Description = "A pro tablet with the M-series chip, Liquid Retina display and Apple Pencil support for drawing and note-taking.",
                    ImageFile = "product-11.png",
                    Price = 899.00M,
                    Category = new List<string> { "Tablet" }
                },
                new Product
                {
                    Id = new Guid("caf8ee44-6b02-49c3-8080-b94753511eab"),
                    Name = "Samsung Galaxy Tab S9",
                    Description = "A flagship Android tablet with an AMOLED display, S Pen included and DeX desktop mode.",
                    ImageFile = "product-12.png",
                    Price = 749.00M,
                    Category = new List<string> { "Tablet" }
                },
                new Product
                {
                    Id = new Guid("927dcbb2-32c4-408e-a33d-8fba88ead84b"),
                    Name = "Sony WH-1000XM5",
                    Description = "Industry-leading wireless noise cancelling headphones with 30-hour battery life and crystal-clear calls.",
                    ImageFile = "product-13.png",
                    Price = 349.00M,
                    Category = new List<string> { "Headphones" }
                },
                new Product
                {
                    Id = new Guid("a0970f41-1d04-4e26-92d8-18f15204ceff"),
                    Name = "AirPods Pro 2",
                    Description = "Apple's wireless earbuds with active noise cancellation, adaptive transparency and a MagSafe charging case.",
                    ImageFile = "product-14.png",
                    Price = 249.00M,
                    Category = new List<string> { "Headphones" }
                },
                new Product
                {
                    Id = new Guid("6c4cc8c0-7942-40fe-b2c0-ed01c33dcf6b"),
                    Name = "JBL Tune 510BT",
                    Description = "Lightweight on-ear Bluetooth headphones with punchy bass and up to 40 hours of battery life.",
                    ImageFile = "product-15.png",
                    Price = 49.00M,
                    Category = new List<string> { "Headphones" }
                },
                new Product
                {
                    Id = new Guid("8ec9104e-23bd-4da4-a9d9-6ad20b968e72"),
                    Name = "Apple Watch Series 9",
                    Description = "A smart watch with an always-on Retina display, health sensors, double-tap gesture and seamless iPhone integration.",
                    ImageFile = "product-16.png",
                    Price = 399.00M,
                    Category = new List<string> { "Smart Watch" }
                },
                new Product
                {
                    Id = new Guid("2f542296-f0c6-4de5-8d47-00ef935f276a"),
                    Name = "Samsung Galaxy Watch 6",
                    Description = "A Wear OS smart watch with advanced sleep coaching, body composition tracking and a bright AMOLED display.",
                    ImageFile = "product-17.png",
                    Price = 299.00M,
                    Category = new List<string> { "Smart Watch" }
                },
                new Product
                {
                    Id = new Guid("b63b40f2-5e04-4ccd-b6ec-f71144d91bc1"),
                    Name = "Canon EOS R50",
                    Description = "A compact mirrorless camera with a 24MP sensor, 4K video and fast autofocus for creators and vloggers.",
                    ImageFile = "product-18.png",
                    Price = 679.00M,
                    Category = new List<string> { "Camera" }
                },
                new Product
                {
                    Id = new Guid("9258f1ec-4444-4761-810c-413431dd322d"),
                    Name = "GoPro Hero 12",
                    Description = "A rugged waterproof action camera with 5.3K video, HyperSmooth stabilization and long battery life.",
                    ImageFile = "product-19.png",
                    Price = 399.00M,
                    Category = new List<string> { "Camera" }
                },
                new Product
                {
                    Id = new Guid("e6bf2cda-f5a0-48e3-afd5-f60b4d53a6b3"),
                    Name = "PlayStation 5",
                    Description = "Sony's next-gen console with ultra-fast SSD loading, ray tracing and the DualSense wireless controller.",
                    ImageFile = "product-20.png",
                    Price = 499.00M,
                    Category = new List<string> { "Gaming" }
                },
                new Product
                {
                    Id = new Guid("f913d177-1f9f-4573-a909-44d8f6049f50"),
                    Name = "Xbox Series X",
                    Description = "Microsoft's most powerful console with 12 teraflops of performance, Quick Resume and Game Pass support.",
                    ImageFile = "product-21.png",
                    Price = 499.00M,
                    Category = new List<string> { "Gaming" }
                },
                new Product
                {
                    Id = new Guid("e446fde8-a353-4dba-84a1-123c218debdf"),
                    Name = "Nintendo Switch OLED",
                    Description = "A hybrid console with a vibrant 7-inch OLED screen, detachable Joy-Con and docked or handheld play.",
                    ImageFile = "product-22.png",
                    Price = 349.00M,
                    Category = new List<string> { "Gaming" }
                },
                new Product
                {
                    Id = new Guid("484d5132-49c7-4e36-933c-3d1dd303f827"),
                    Name = "Logitech MX Master 3S",
                    Description = "An ergonomic wireless mouse with quiet clicks, an 8K DPI sensor and multi-device switching.",
                    ImageFile = "product-23.png",
                    Price = 99.00M,
                    Category = new List<string> { "Accessories" }
                },
                new Product
                {
                    Id = new Guid("42a959e8-788d-4b7d-b146-06f3134969a1"),
                    Name = "Keychron K8 Pro",
                    Description = "A hot-swappable wireless mechanical keyboard with RGB backlight and Mac/Windows support.",
                    ImageFile = "product-24.png",
                    Price = 89.00M,
                    Category = new List<string> { "Accessories" }
                },
                new Product
                {
                    Id = new Guid("6d0e746c-a1e4-4103-b827-06a116e3a268"),
                    Name = "Anker 737 Power Bank",
                    Description = "A 24,000mAh power bank with 140W two-way fast charging and a smart digital display.",
                    ImageFile = "product-25.png",
                    Price = 109.00M,
                    Category = new List<string> { "Accessories" }
                }
            };
    }
}
