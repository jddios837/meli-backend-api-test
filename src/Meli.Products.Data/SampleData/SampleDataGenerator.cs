using Meli.Products.Data.Models;

namespace Meli.Products.Data.SampleData;

/// <summary>
/// Generador de datos de ejemplo realistas basados en productos de MercadoLibre
/// Crea datos de productos y vendedores para pruebas y desarrollo
/// </summary>
public static class SampleDataGenerator
{
    /// <summary>
    /// Genera un archivo completo con datos de ejemplo
    /// </summary>
    public static ProductsFileModel GenerateSampleData()
    {
        var sellers = GenerateSampleSellers();
        var products = GenerateSampleProducts(sellers);

        var fileModel = new ProductsFileModel
        {
            Products = products,
            Sellers = sellers,
            Metadata = GenerateMetadata(products, sellers),
            IndexingInfo = GenerateIndexingInfo(products, sellers)
        };

        return fileModel;
    }

    #region Sample Sellers

    /// <summary>
    /// Genera vendedores de ejemplo
    /// </summary>
    public static List<SellerDataModel> GenerateSampleSellers()
    {
        return new List<SellerDataModel>
        {
            CreateSeller("SELL001", "TechMaster", true, "Buenos Aires", "Capital Federal", SellerLevel.Platinum, 15420),
            CreateSeller("SELL002", "ElectroHogar", false, "Buenos Aires", "La Plata", SellerLevel.Gold, 8950),
            CreateSeller("SELL003", "Gaming_Zone", false, "Córdoba", "Córdoba", SellerLevel.Silver, 3240),
            CreateSeller("SELL004", "FashionStore_BA", true, "Buenos Aires", "Capital Federal", SellerLevel.Platinum, 22100),
            CreateSeller("SELL005", "LibreriaOnline", false, "Santa Fe", "Rosario", SellerLevel.Bronze, 890)
        };
    }

    private static SellerDataModel CreateSeller(string id, string nickname, bool isOfficialStore, string state, string city, SellerLevel level, int totalSales)
    {
        var random = new Random(id.GetHashCode()); // Seed para resultados consistentes

        return new SellerDataModel
        {
            Id = id,
            Nickname = nickname,
            IsOfficialStore = isOfficialStore,
            Rating = new RatingDataModel
            {
                Average = Math.Round(4.0m + (decimal)(random.NextDouble() * 1.0), 1),
                Total = random.Next(100, 5000),
                Distribution = new Dictionary<int, int>
                {
                    { 5, random.Next(60, 80) },
                    { 4, random.Next(15, 25) },
                    { 3, random.Next(3, 8) },
                    { 2, random.Next(1, 4) },
                    { 1, random.Next(0, 3) }
                }
            },
            Location = new SellerLocationDataModel
            {
                Country = "Argentina",
                State = state,
                City = city,
                ZipCode = random.Next(1000, 9999).ToString()
            },
            Level = level.ToString(),
            TotalSales = totalSales,
            RegistrationDate = DateTimeOffset.UtcNow.AddYears(-random.Next(1, 8)),
            IsActive = true,
            LogoUrl = isOfficialStore ? $"https://http2.mlstatic.com/D_NQ_NP_{random.Next(100000, 999999)}-O.jpg" : null,
            Metrics = new SellerMetricsDataModel
            {
                ResponseRate = Math.Round(85m + (decimal)(random.NextDouble() * 15), 1),
                ResponseTimeHours = Math.Round((decimal)(random.NextDouble() * 24), 1),
                CancellationRate = Math.Round((decimal)(random.NextDouble() * 5), 2),
                DelayRate = Math.Round((decimal)(random.NextDouble() * 10), 2),
                ProductsCount = random.Next(10, 500),
                ActiveProductsCount = random.Next(8, 450),
                QuestionsAnsweredCount = random.Next(100, 2000),
                TotalQuestionsCount = random.Next(120, 2200),
                LastActiveDate = DateTimeOffset.UtcNow.AddDays(-random.Next(0, 7))
            },
            CompanyName = isOfficialStore ? $"{nickname} S.A." : null,
            Website = isOfficialStore ? $"https://www.{nickname.ToLower()}.com.ar" : null,
            Description = $"Vendedor especializado en {GetSellerSpecialty(nickname)}",
            Specialties = GetSellerSpecialties(nickname),
            Settings = new SellerSettingsDataModel
            {
                AutoAnswerEnabled = random.NextDouble() > 0.3,
                VacationMode = false,
                Notifications = new SellerNotificationSettingsDataModel
                {
                    EmailEnabled = true,
                    PushEnabled = true,
                    NotifyOnNewQuestions = true,
                    NotifyOnNewSales = true,
                    NotifyOnReviews = true
                }
            }
        };
    }

    private static string GetSellerSpecialty(string nickname)
    {
        return nickname.ToLower() switch
        {
            var n when n.Contains("tech") => "tecnología y electrónicos",
            var n when n.Contains("electro") => "electrodomésticos y hogar",
            var n when n.Contains("gaming") => "gaming y entretenimiento",
            var n when n.Contains("fashion") => "moda y accesorios",
            var n when n.Contains("libreria") => "libros y educación",
            _ => "productos generales"
        };
    }

    private static List<string> GetSellerSpecialties(string nickname)
    {
        return nickname.ToLower() switch
        {
            var n when n.Contains("tech") => new List<string> { "Celulares", "Computación", "Audio", "Smart TV" },
            var n when n.Contains("electro") => new List<string> { "Electrodomésticos", "Hogar", "Cocina", "Climatización" },
            var n when n.Contains("gaming") => new List<string> { "Consolas", "Videojuegos", "PC Gamer", "Accesorios Gaming" },
            var n when n.Contains("fashion") => new List<string> { "Ropa", "Calzado", "Accesorios", "Bijouterie" },
            var n when n.Contains("libreria") => new List<string> { "Libros", "Educación", "Papelería", "Arte" },
            _ => new List<string> { "Varios" }
        };
    }

    private enum SellerLevel
    {
        Bronze,
        Silver,
        Gold,
        Platinum
    }

    #endregion

    #region Sample Products

    /// <summary>
    /// Genera productos de ejemplo
    /// </summary>
    public static List<ProductDataModel> GenerateSampleProducts(List<SellerDataModel> sellers)
    {
        var products = new List<ProductDataModel>();

        // Smartphone Samsung
        products.Add(CreateProduct(
            "MLU123456789",
            "Samsung Galaxy S24 Ultra 256GB Titanium Black",
            "El smartphone más avanzado de Samsung con S Pen integrado, cámara de 200MP, pantalla Dynamic AMOLED 2X de 6.8\" y procesador Snapdragon 8 Gen 3. Incluye 12GB de RAM y 256GB de almacenamiento. Resistente al agua IP68.",
            1299999m,
            "ARS",
            1499999m,
            "New",
            "Active",
            "GoldSpecial",
            15,
            342,
            sellers[0].Id, // TechMaster
            "Samsung",
            "Galaxy S24 Ultra",
            "MLU1000",
            "Celulares y Smartphones",
            new List<string> { 
                "https://http2.mlstatic.com/D_NQ_NP_2X_123456-MLA1234567890-012024-F.webp",
                "https://http2.mlstatic.com/D_NQ_NP_2X_789012-MLA0987654321-012024-F.webp"
            },
            new List<(string name, string value)> {
                ("Memoria RAM", "12 GB"),
                ("Almacenamiento", "256 GB"),
                ("Pantalla", "6.8 pulgadas"),
                ("Cámara principal", "200 MP"),
                ("Batería", "5000 mAh"),
                ("Sistema operativo", "Android 14")
            },
            new List<(string question, string? answer)> {
                ("¿Incluye cargador en la caja?", "Sí, incluye cargador rápido de 45W"),
                ("¿Tiene garantía oficial?", "Sí, 12 meses de garantía oficial Samsung"),
                ("¿Es libre para todas las compañías?", null)
            }
        ));

        // Notebook Gamer
        products.Add(CreateProduct(
            "MLU987654321",
            "Notebook Gamer ASUS ROG Strix G15 RTX 4060 16GB RAM 512GB SSD",
            "Notebook gamer de alto rendimiento con procesador AMD Ryzen 7, placa de video NVIDIA GeForce RTX 4060, 16GB de RAM DDR4 y SSD de 512GB. Pantalla de 15.6\" Full HD 144Hz. Perfecto para gaming y diseño.",
            1850000m,
            "ARS",
            null,
            "New",
            "Active",
            "FreeMarket",
            8,
            127,
            sellers[2].Id, // Gaming_Zone
            "ASUS",
            "ROG Strix G15",
            "MLU1001",
            "Computación",
            new List<string> { 
                "https://http2.mlstatic.com/D_NQ_NP_2X_654321-MLA6543210987-032024-F.webp"
            },
            new List<(string name, string value)> {
                ("Procesador", "AMD Ryzen 7 6800H"),
                ("Placa de video", "NVIDIA GeForce RTX 4060"),
                ("Memoria RAM", "16 GB DDR4"),
                ("Almacenamiento", "512 GB SSD"),
                ("Pantalla", "15.6\" Full HD 144Hz"),
                ("Sistema operativo", "Windows 11 Home")
            },
            new List<(string question, string? answer)> {
                ("¿Se puede ampliar la RAM?", "Sí, tiene slots disponibles hasta 32GB"),
                ("¿Incluye mouse gamer?", "No, se vende por separado")
            }
        ));

        // Smart TV
        products.Add(CreateProduct(
            "MLU456789123",
            "Smart TV LG 55\" 4K UHD OLED55C3PSA Magic Remote AI ThinQ",
            "Smart TV OLED de 55 pulgadas con resolución 4K Ultra HD, tecnología webOS 23, Magic Remote con puntero, inteligencia artificial ThinQ AI, Dolby Vision IQ y Dolby Atmos. Compatible con todas las plataformas de streaming.",
            1650000m,
            "ARS",
            1850000m,
            "New",
            "Active",
            "GoldSpecial",
            3,
            89,
            sellers[1].Id, // ElectroHogar
            "LG",
            "OLED55C3PSA",
            "MLU1002",
            "Electrónica, Audio y Video",
            new List<string> { 
                "https://http2.mlstatic.com/D_NQ_NP_2X_789123-MLA7891234560-042024-F.webp",
                "https://http2.mlstatic.com/D_NQ_NP_2X_456789-MLA4567891230-042024-F.webp"
            },
            new List<(string name, string value)> {
                ("Tamaño de pantalla", "55 pulgadas"),
                ("Resolución", "4K Ultra HD (3840x2160)"),
                ("Tecnología", "OLED"),
                ("Sistema operativo", "webOS 23"),
                ("HDR", "Dolby Vision IQ"),
                ("Audio", "Dolby Atmos")
            },
            new List<(string question, string? answer)> {
                ("¿Viene con soporte de pared?", "No, se vende por separado"),
                ("¿Tiene Netflix y YouTube?", "Sí, incluye todas las apps de streaming principales"),
                ("¿Cuánto consume de energía?", null)
            }
        ));

        // Zapatillas Nike
        products.Add(CreateProduct(
            "MLU789123456",
            "Zapatillas Nike Air Max 270 React Hombre Running Originales",
            "Zapatillas Nike Air Max 270 React para hombre, ideales para running y uso diario. Tecnología React foam para máxima comodidad, unidad Air Max visible en el talón. Material transpirable y diseño moderno. Disponible en varios talles.",
            185000m,
            "ARS",
            210000m,
            "New",
            "Active",
            "ClassicMarket",
            25,
            156,
            sellers[3].Id, // FashionStore_BA
            "Nike",
            "Air Max 270 React",
            "MLU1003",
            "Ropa, Bolsas y Calzado",
            new List<string> { 
                "https://http2.mlstatic.com/D_NQ_NP_2X_321456-MLA3214567890-052024-F.webp"
            },
            new List<(string name, string value)> {
                ("Marca", "Nike"),
                ("Modelo", "Air Max 270 React"),
                ("Género", "Hombre"),
                ("Material", "Sintético y textil"),
                ("Tipo de cierre", "Cordones"),
                ("Actividad", "Running / Casual")
            },
            new List<(string question, string? answer)> {
                ("¿Qué talles tienen disponibles?", "Tenemos del 39 al 45, consulta stock por mensaje"),
                ("¿Son originales?", "Sí, 100% originales con garantía Nike"),
                ("¿Hacen envíos al interior?", null)
            }
        ));

        // Libro
        products.Add(CreateProduct(
            "MLU654321987",
            "Libro 'Clean Architecture' Robert C. Martin - Arquitectura Limpia",
            "Libro 'Clean Architecture: A Craftsman's Guide to Software Structure and Design' por Robert C. Martin (Uncle Bob). Guía completa sobre arquitectura de software limpia y buenas prácticas de desarrollo. Edición en español, tapa blanda, 464 páginas.",
            35900m,
            "ARS",
            null,
            "New",
            "Active",
            "FreeMarket",
            12,
            47,
            sellers[4].Id, // LibreriaOnline
            "Anaya Multimedia",
            "Clean Architecture",
            "MLU1004",
            "Libros, Revistas y Comics",
            new List<string> { 
                "https://http2.mlstatic.com/D_NQ_NP_2X_987654-MLA9876543210-062024-F.webp"
            },
            new List<(string name, string value)> {
                ("Autor", "Robert C. Martin"),
                ("Editorial", "Anaya Multimedia"),
                ("Idioma", "Español"),
                ("Páginas", "464"),
                ("Formato", "Tapa blanda"),
                ("ISBN", "978-8441540323")
            },
            new List<(string question, string? answer)> {
                ("¿Está en español?", "Sí, traducción completa al español"),
                ("¿Incluye ejemplos de código?", "Sí, incluye ejemplos en varios lenguajes de programación")
            }
        ));

        return products;
    }

    private static ProductDataModel CreateProduct(
        string id,
        string title,
        string description,
        decimal price,
        string currency,
        decimal? originalPrice,
        string condition,
        string status,
        string listingType,
        int availableQuantity,
        int soldQuantity,
        string sellerId,
        string brand,
        string model,
        string categoryId,
        string categoryName,
        List<string> imageUrls,
        List<(string name, string value)> attributes,
        List<(string question, string? answer)> questions)
    {
        var random = new Random(id.GetHashCode());
        var createdAt = DateTimeOffset.UtcNow.AddDays(-random.Next(30, 365));

        var product = new ProductDataModel
        {
            Id = id,
            Title = title,
            Description = description,
            Price = new PriceDataModel { Amount = price, Currency = currency },
            OriginalPrice = originalPrice.HasValue ? new PriceDataModel { Amount = originalPrice.Value, Currency = currency } : null,
            Condition = condition,
            Status = status,
            ListingType = listingType,
            AvailableQuantity = availableQuantity,
            SoldQuantity = soldQuantity,
            SellerId = sellerId,
            Brand = brand,
            Model = model,
            CategoryId = categoryId,
            CategoryName = categoryName,
            CreatedAt = createdAt,
            LastModified = createdAt.AddDays(random.Next(0, 10)),
            ViewCount = random.Next(100, 5000),
            Rating = new RatingDataModel
            {
                Average = Math.Round(4.0m + (decimal)(random.NextDouble() * 1.0), 1),
                Total = random.Next(10, 200),
                Distribution = new Dictionary<int, int>
                {
                    { 5, random.Next(60, 80) },
                    { 4, random.Next(15, 25) },
                    { 3, random.Next(3, 8) },
                    { 2, random.Next(1, 4) },
                    { 1, random.Next(0, 3) }
                }
            },
            HasFreeShipping = listingType == "GoldSpecial" || random.NextDouble() > 0.4,
            IsAvailable = availableQuantity > 0 && status == "Active",
            PrimaryImageUrl = imageUrls.FirstOrDefault(),
            DiscountPercentage = originalPrice.HasValue ? Math.Round((1 - price / originalPrice.Value) * 100, 0) : null,
            Tags = GenerateProductTags(title, brand, categoryName)
        };

        // Agregar imágenes
        for (int i = 0; i < imageUrls.Count; i++)
        {
            product.Images.Add(new ProductImageDataModel
            {
                Id = Guid.NewGuid().ToString(),
                Url = imageUrls[i],
                IsPrimary = i == 0,
                Width = 1200,
                Height = 1200,
                SortOrder = i + 1
            });
        }

        // Agregar atributos
        foreach (var (name, value) in attributes)
        {
            product.Attributes.Add(new ProductAttributeDataModel
            {
                Id = Guid.NewGuid().ToString(),
                Name = name,
                Value = value,
                Type = "text",
                IsVisible = true,
                SortOrder = product.Attributes.Count + 1
            });
        }

        // Agregar preguntas
        foreach (var (question, answer) in questions)
        {
            var questionData = new ProductQuestionDataModel
            {
                Id = Guid.NewGuid().ToString(),
                Text = question,
                DateCreated = createdAt.AddDays(random.Next(1, 30)),
                UserId = $"USER{random.Next(1000, 9999)}",
                UserNickname = $"USUARIO{random.Next(100, 999)}",
                Status = answer != null ? "answered" : "pending",
                IsFromBuyer = true
            };

            if (answer != null)
            {
                questionData.Answer = new ProductAnswerDataModel
                {
                    Text = answer,
                    DateCreated = questionData.DateCreated.AddHours(random.Next(1, 48)),
                    AnsweredBy = sellerId,
                    IsFromSeller = true
                };
            }

            product.Questions.Add(questionData);
        }

        // Agregar algunas reseñas
        var reviewCount = random.Next(5, 20);
        for (int i = 0; i < reviewCount; i++)
        {
            product.Reviews.Add(new ProductReviewDataModel
            {
                Id = Guid.NewGuid().ToString(),
                Rating = random.Next(3, 6), // Entre 3 y 5 estrellas
                Comment = GetRandomReviewComment(random),
                DateCreated = createdAt.AddDays(random.Next(1, 60)),
                UserId = $"USER{random.Next(1000, 9999)}",
                UserNickname = $"COMPRADOR{random.Next(100, 999)}",
                IsVerifiedPurchase = true,
                HelpfulCount = random.Next(0, 10)
            });
        }

        return product;
    }

    private static List<string> GenerateProductTags(string title, string brand, string categoryName)
    {
        var tags = new List<string>();
        
        // Agregar marca como tag
        if (!string.IsNullOrEmpty(brand))
            tags.Add(brand.ToLower());

        // Agregar palabras clave del título
        var titleWords = title.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(w => w.Length > 3)
            .Take(5)
            .Select(w => w.ToLower().Trim(',', '.', '-'))
            .ToList();
        
        tags.AddRange(titleWords);

        // Agregar categoría
        tags.Add(categoryName.ToLower());

        return tags.Distinct().ToList();
    }

    private static string GetRandomReviewComment(Random random)
    {
        var comments = new[]
        {
            "Excelente producto, muy buena calidad. Lo recomiendo.",
            "Llegó en perfectas condiciones, súper rápido el envío.",
            "Tal como se describe en la publicación. Muy conforme con la compra.",
            "Buen producto, buena relación precio-calidad.",
            "Todo perfecto, vendedor muy confiable.",
            "Producto original, muy buen estado. Recomendado.",
            "Cumple con las expectativas, entrega rápida.",
            "Muy buena atención del vendedor, producto como nuevo.",
            "Llegó bien embalado y en tiempo. Sin problemas.",
            "Funciona perfecto, muy conforme con la compra."
        };

        return comments[random.Next(comments.Length)];
    }

    #endregion

    #region Metadata Generation

    private static FileMetadataModel GenerateMetadata(List<ProductDataModel> products, List<SellerDataModel> sellers)
    {
        var now = DateTimeOffset.UtcNow;
        
        return new FileMetadataModel
        {
            TotalProducts = products.Count,
            TotalSellers = sellers.Count,
            LastUpdated = now,
            SchemaVersion = "1.0.0",
            AppVersion = "1.0.0",
            FileSizeBytes = 0, // Se calculará al serializar
            Categories = GenerateCategoryInfo(products),
            Statistics = GenerateStatistics(products, sellers)
        };
    }

    private static List<CategoryInfoModel> GenerateCategoryInfo(List<ProductDataModel> products)
    {
        return products
            .GroupBy(p => new { p.CategoryId, p.CategoryName })
            .Select(g => new CategoryInfoModel
            {
                Id = g.Key.CategoryId,
                Name = g.Key.CategoryName,
                ProductCount = g.Count(),
                IsActive = true
            })
            .ToList();
    }

    private static DataStatisticsModel GenerateStatistics(List<ProductDataModel> products, List<SellerDataModel> sellers)
    {
        return new DataStatisticsModel
        {
            ActiveProducts = products.Count(p => p.Status == "Active"),
            PausedProducts = products.Count(p => p.Status == "Paused"),
            ClosedProducts = products.Count(p => p.Status == "Closed"),
            ActiveSellers = sellers.Count(s => s.IsActive),
            OfficialStores = sellers.Count(s => s.IsOfficialStore),
            AverageProductRating = products.Average(p => p.Rating.Average),
            AverageSellerRating = sellers.Average(s => s.Rating.Average),
            TotalReviews = products.Sum(p => p.Reviews.Count),
            TotalQuestions = products.Sum(p => p.Questions.Count),
            TotalImages = products.Sum(p => p.Images.Count),
            ConditionDistribution = products.GroupBy(p => p.Condition).ToDictionary(g => g.Key, g => g.Count()),
            ListingTypeDistribution = products.GroupBy(p => p.ListingType).ToDictionary(g => g.Key, g => g.Count()),
            PriceRanges = GeneratePriceRanges(products)
        };
    }

    private static List<PriceRangeModel> GeneratePriceRanges(List<ProductDataModel> products)
    {
        var prices = products.Select(p => p.Price.Amount).OrderBy(p => p).ToList();
        var total = prices.Count;

        return new List<PriceRangeModel>
        {
            new() { MinPrice = 0, MaxPrice = 50000, ProductCount = prices.Count(p => p < 50000), Percentage = Math.Round((decimal)prices.Count(p => p < 50000) / total * 100, 1) },
            new() { MinPrice = 50000, MaxPrice = 200000, ProductCount = prices.Count(p => p >= 50000 && p < 200000), Percentage = Math.Round((decimal)prices.Count(p => p >= 50000 && p < 200000) / total * 100, 1) },
            new() { MinPrice = 200000, MaxPrice = 500000, ProductCount = prices.Count(p => p >= 200000 && p < 500000), Percentage = Math.Round((decimal)prices.Count(p => p >= 200000 && p < 500000) / total * 100, 1) },
            new() { MinPrice = 500000, MaxPrice = decimal.MaxValue, ProductCount = prices.Count(p => p >= 500000), Percentage = Math.Round((decimal)prices.Count(p => p >= 500000) / total * 100, 1) }
        };
    }

    #endregion

    #region Indexing Info

    private static IndexingInfoModel GenerateIndexingInfo(List<ProductDataModel> products, List<SellerDataModel> sellers)
    {
        var indexing = new IndexingInfoModel
        {
            CreatedAt = DateTimeOffset.UtcNow
        };

        // Índice de palabras clave
        foreach (var product in products)
        {
            var keywords = ExtractKeywords(product.Title + " " + product.Description);
            foreach (var keyword in keywords)
            {
                if (!indexing.KeywordIndex.ContainsKey(keyword))
                    indexing.KeywordIndex[keyword] = new List<string>();
                
                indexing.KeywordIndex[keyword].Add(product.Id);
            }
        }

        // Índice por categoría
        foreach (var group in products.GroupBy(p => p.CategoryId))
        {
            indexing.CategoryIndex[group.Key] = group.Select(p => p.Id).ToList();
        }

        // Índice por vendedor
        foreach (var group in products.GroupBy(p => p.SellerId))
        {
            indexing.SellerIndex[group.Key] = group.Select(p => p.Id).ToList();
        }

        // Índice por marca
        foreach (var group in products.Where(p => !string.IsNullOrEmpty(p.Brand)).GroupBy(p => p.Brand!))
        {
            indexing.BrandIndex[group.Key] = group.Select(p => p.Id).ToList();
        }

        return indexing;
    }

    private static List<string> ExtractKeywords(string text)
    {
        return text.ToLower()
            .Split(new[] { ' ', ',', '.', '-', '_', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(w => w.Length > 3)
            .Distinct()
            .Take(10)
            .ToList();
    }

    #endregion
}
