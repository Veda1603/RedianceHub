using RadianceHub.Models;
using System.Collections.Generic;
using System.Linq;

namespace RadianceHub.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private static List<Product> products = new List<Product>()
        {
            // 🌿 MOISTURIZERS (4 Items)
            new Product {
                Id = 1,
                Name = "Cetaphil Moisturizer",
                Price = 499,
                Category = "Moisturizer",
                SkinType = "Dry Skin",
                Brand = "Cetaphil",
                Description = "A deeply hydrating, lightweight daily lotion formulated to restore and continuously replenish dry skin. It delivers immediate long-lasting comfort, leaving the skin barrier soft, smooth, and resilient."
            },
            new Product {
                Id = 2,
                Name = "Neutrogena Hydro Boost",
                Price = 799,
                Category = "Moisturizer",
                SkinType = "Oily Skin",
                Brand = "Neutrogena",
                Description = "An ultra-lightweight water gel hydrator fueled by hyaluronic acid to quench oily skin instantly. It absorbs rapidly like a gel but possesses the intense moisturizing power of a premium cream to reveal a refreshed, supple glow."
            },
            new Product {
                Id = 3,
                Name = "CeraVe Moisturizing Cream",
                Price = 999,
                Category = "Moisturizer",
                SkinType = "Combination Skin",
                Brand = "CeraVe",
                Description = "A rich, non-greasy barrier repair cream developed with dermatologists to restore compromised combination skin. Packed with three essential ceramides, it continuously releases moisture throughout the day for balanced dermal health."
            },
            new Product {
                Id = 4,
                Name = "Klairs Rich Moist Soothing Cream",
                Price = 1450,
                Category = "Moisturizer",
                SkinType = "Dry Skin",
                Brand = "Dear, Klairs",
                Description = "A comforting, botanical cream meticulously formulated to deliver optimal hydration to sensitive or dry skin. It deep-nourishes irritated skin while balancing natural oil and moisture layers for a perfectly calm complexion."
            },

            // ☀ SUNSCREENS (4 Items)
            new Product {
                Id = 5,
                Name = "La Roche-Posay SPF 50+",
                Price = 1299,
                Category = "Sunscreen",
                SkinType = "All Skin Types",
                Brand = "La Roche-Posay",
                Description = "An advanced broad-spectrum fluid protection shield that offers ultimate UV coverage without leaving a heavy film. Infused with cell-protecting antioxidants, it glides seamlessly onto all skin types with an invisible, weightless finish."
            },
            new Product {
                Id = 6,
                Name = "Lotus Herbals SPF 40",
                Price = 299,
                Category = "Sunscreen",
                SkinType = "Oily Skin",
                Brand = "Lotus",
                Description = "An innovative, oil-free gel formula engineered to provide high UV protection with a smooth, completely matte finish. Ideal for oily skin, it regulates excessive shine while defending against sun stress."
            },
            new Product {
                Id = 7,
                Name = "Neutrogena Ultra Sheer",
                Price = 599,
                Category = "Sunscreen",
                SkinType = "Dry Skin",
                Brand = "Neutrogena",
                Description = "A sheer, clean sun defense lotion built with dry-touch technology to protect parched complexions comfortably. It offers high-performance, non-greasy UV filtering while keeping the skin barrier soft and touchably smooth."
            },
            new Product {
                Id = 8,
                Name = "Beauty of Joseon Relief Sun",
                Price = 1650,
                Category = "Sunscreen",
                SkinType = "Combination Skin",
                Brand = "Beauty of Joseon",
                Description = "A deeply calming organic rice sunscreen enriched with skin-nourishing probiotics to support combination types. It melts smoothly into the skin like a light luxury daytime moisturizer, leaving absolutely no white cast."
            },

            // 🧴 FACE OILS (4 Items)
            new Product {
                Id = 9,
                Name = "The Ordinary Rose Oil",
                Price = 899,
                Category = "Face Oil",
                SkinType = "Dry Skin",
                Brand = "The Ordinary",
                Description = "A purely organic, cold-pressed rosehip seed oil exceptionally rich in linoleic acid and pro-vitamin A. It delivers concentrated overnight nourishment to dry skin, visibly targets signs of photo-aging, and restores cellular vibrancy."
            },
            new Product {
                Id = 10,
                Name = "Himalaya Almond Oil",
                Price = 199,
                Category = "Face Oil",
                SkinType = "All Skin Types",
                Brand = "Himalaya",
                Description = "A gentle, cold-pressed natural nutrient blend engineered to deeply hydrate and brighten all skin complexions. This classic botanical elixir seals in dynamic moisture, softening rough textures to unlock an organic facial radiance."
            },
            new Product {
                Id = 11,
                Name = "Minimalist Squalane Oil",
                Price = 699,
                Category = "Face Oil",
                SkinType = "Oily Skin",
                Brand = "Minimalist",
                Description = "A 100% pure, lightweight squalane elixir that mimics the skin's natural sebum to hydrate without clogging pores. Perfect for balancing oily skin types, it prevents moisture loss and locks in an exquisitely soft, non-greasy finish."
            },
            new Product {
                Id = 12,
                Name = "Pixi Jasmine Oil Blend",
                Price = 1800,
                Category = "Face Oil",
                SkinType = "Combination Skin",
                Brand = "Pixi",
                Description = "An exquisite, flower-infused botanical facial blend designed to calm, restore, and deeply nourish combination complexions. It balances stressed skin zones, infuses rich moisture, and builds an illuminated morning canvas."
            },

            // 💧 SERUMS (4 Items)
            new Product {
                Id = 13,
                Name = "Minimalist Vitamin C Serum",
                Price = 599,
                Category = "Serum",
                SkinType = "Oily Skin",
                Brand = "Minimalist",
                Description = "A highly stable, brightening antioxidant potion powered by ethyl ascorbic acid to reveal a luminous complexion. It effectively fades dark spots, regulates sebum production in oily skin, and neutralizes free radical damage."
            },
            new Product {
                Id = 14,
                Name = "The Derma Co Niacinamide",
                Price = 699,
                Category = "Serum",
                SkinType = "Acne Prone",
                Brand = "Derma Co",
                Description = "An advanced clarifying serum designed to target acne-prone complexions and minimize stubborn blemish scars. It works diligently to tighten enlarged pores, regulate oil flow, and unveil a beautifully balanced and uniform skin tone."
            },
            new Product {
                Id = 15,
                Name = "COSRX Snail Mucin Serum",
                Price = 1450,
                Category = "Serum",
                SkinType = "Dry Skin",
                Brand = "COSRX",
                Description = "A highly concentrated, velvety conditioning serum designed to deeply rehydrate and repair parched skin layers. It rapidly improves elasticity, smooths rough texture imperfections, and infuses dry skin with a lingering, glassy luminescence."
            },
            new Product {
                Id = 16,
                Name = "Estée Lauder Night Repair",
                Price = 5900,
                Category = "Serum",
                SkinType = "Combination Skin",
                Brand = "Estée Lauder",
                Description = "A legendary, high-performance serum optimized to accelerate natural skin renewal throughout the evening hours. Perfect for combination types, it deeply hydrates, plumps fine lines, and wakes up skin looking beautifully rested."
            }
        };

        public List<Product> GetAllProducts()
        {
            return products;
        }

        public Product? GetProductById(int id)
        {
            return products.FirstOrDefault(p => p.Id == id);
        }

        public void AddProduct(Product product)
        {
            product.Id = products.Count > 0 ? products.Max(p => p.Id) + 1 : 1;
            products.Add(product);
        }

        public void UpdateProduct(Product product)
        {
            var existing = products.FirstOrDefault(p => p.Id == product.Id);

            if (existing != null)
            {
                existing.Name = product.Name;
                existing.Price = product.Price;
                existing.Category = product.Category;
                existing.SkinType = product.SkinType; // Fixed: Now correctly updates skin type
                existing.Brand = product.Brand;       // Fixed: Now correctly updates brand
                existing.Description = product.Description;
            }
        }

        public void DeleteProduct(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product != null)
            {
                products.Remove(product);
            }
        }
    }
}