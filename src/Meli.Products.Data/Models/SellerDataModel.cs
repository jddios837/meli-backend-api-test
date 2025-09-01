namespace Meli.Products.Data.Models;

/// <summary>
/// Modelo de datos para vendedores
/// </summary>
public class SellerDataModel
{
    public string Id { get; set; } = string.Empty;
    public string Nickname { get; set; } = string.Empty;
    public bool IsOfficialStore { get; set; }
    public RatingDataModel Rating { get; set; } = new();
    public SellerLocationDataModel Location { get; set; } = new();
    public string Level { get; set; } = string.Empty;  // Bronze, Silver, Gold, Platinum
    public int TotalSales { get; set; }
    public DateTimeOffset RegistrationDate { get; set; }
    public bool IsActive { get; set; } = true;
    public string? LogoUrl { get; set; }
    public SellerMetricsDataModel Metrics { get; set; } = new();
    
    // Información adicional
    public string? CompanyName { get; set; }
    public string? Website { get; set; }
    public string? Description { get; set; }
    public List<string> Specialties { get; set; } = new();
    
    // Configuraciones del vendedor
    public SellerSettingsDataModel Settings { get; set; } = new();
}

/// <summary>
/// Modelo de datos para métricas del vendedor
/// </summary>
public class SellerMetricsDataModel
{
    public decimal ResponseRate { get; set; }
    public decimal ResponseTimeHours { get; set; }
    public decimal CancellationRate { get; set; }
    public decimal DelayRate { get; set; }
    public int ProductsCount { get; set; }
    public int ActiveProductsCount { get; set; }
    public int QuestionsAnsweredCount { get; set; }
    public int TotalQuestionsCount { get; set; }
    public DateTimeOffset LastActiveDate { get; set; }
    
    // Métricas de satisfacción
    public Dictionary<string, decimal> SatisfactionRatings { get; set; } = new();
    
    // Tendencias mensuales
    public List<MonthlyMetricsDataModel> MonthlyTrends { get; set; } = new();
}

/// <summary>
/// Modelo de datos para métricas mensuales
/// </summary>
public class MonthlyMetricsDataModel
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int SalesCount { get; set; }
    public decimal Revenue { get; set; }
    public decimal AverageRating { get; set; }
    public int QuestionsAnswered { get; set; }
    public decimal ResponseTimeHours { get; set; }
}

/// <summary>
/// Modelo de datos para configuraciones del vendedor
/// </summary>
public class SellerSettingsDataModel
{
    public bool AutoAnswerEnabled { get; set; }
    public string? AutoAnswerMessage { get; set; }
    public bool VacationMode { get; set; }
    public DateTimeOffset? VacationStart { get; set; }
    public DateTimeOffset? VacationEnd { get; set; }
    public string? VacationMessage { get; set; }
    
    // Configuraciones de notificación
    public SellerNotificationSettingsDataModel Notifications { get; set; } = new();
    
    // Horarios de atención
    public List<BusinessHoursDataModel> BusinessHours { get; set; } = new();
}

/// <summary>
/// Modelo de datos para configuraciones de notificación
/// </summary>
public class SellerNotificationSettingsDataModel
{
    public bool EmailEnabled { get; set; } = true;
    public bool SmsEnabled { get; set; }
    public bool PushEnabled { get; set; } = true;
    public bool NotifyOnNewQuestions { get; set; } = true;
    public bool NotifyOnNewSales { get; set; } = true;
    public bool NotifyOnReviews { get; set; } = true;
}

/// <summary>
/// Modelo de datos para horarios de atención
/// </summary>
public class BusinessHoursDataModel
{
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly OpenTime { get; set; }
    public TimeOnly CloseTime { get; set; }
    public bool IsOpen { get; set; } = true;
}
