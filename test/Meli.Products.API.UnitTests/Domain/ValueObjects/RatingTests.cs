using FluentAssertions;
using Meli.Products.Domain.ValueObjects;

namespace Meli.Products.API.UnitTests.Domain.ValueObjects;

public class RatingTests
{
    [Fact]
    public void Create_WithValidParameters_ShouldCreateRating()
    {
        // Arrange
        var average = 4.2m;
        var total = 100;
        var distribution = new RatingDistribution(50, 30, 15, 3, 2);

        // Act
        var rating = Rating.Create(average, total, distribution);

        // Assert
        rating.Average.Should().Be(average);
        rating.Total.Should().Be(total);
        rating.Distribution.Should().Be(distribution);
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(5.1)]
    [InlineData(10)]
    public void Create_WithInvalidAverage_ShouldThrowArgumentException(decimal invalidAverage)
    {
        // Arrange
        var total = 10;
        var distribution = new RatingDistribution(2, 3, 3, 1, 1);

        // Act
        var action = () => Rating.Create(invalidAverage, total, distribution);

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("Average must be between 0 and 5*");
    }

    [Fact]
    public void Create_WithNegativeTotal_ShouldThrowArgumentException()
    {
        // Arrange
        var average = 4.0m;
        var total = -1;
        var distribution = new RatingDistribution(0, 0, 0, 0, 0);

        // Act
        var action = () => Rating.Create(average, total, distribution);

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("Total cannot be negative*");
    }

    [Fact]
    public void Create_WithNullDistribution_ShouldThrowArgumentNullException()
    {
        // Arrange
        var average = 4.0m;
        var total = 10;

        // Act
        var action = () => Rating.Create(average, total, null!);

        // Assert
        action.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Create_WithTotalButZeroAverage_ShouldThrowArgumentException()
    {
        // Arrange
        var average = 0m;
        var total = 10;
        var distribution = new RatingDistribution(2, 3, 3, 1, 1);

        // Act
        var action = () => Rating.Create(average, total, distribution);

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("Average cannot be 0 when total reviews exist*");
    }

    [Fact]
    public void Create_WithAverageButZeroTotal_ShouldThrowArgumentException()
    {
        // Arrange
        var average = 4.0m;
        var total = 0;
        var distribution = new RatingDistribution(0, 0, 0, 0, 0);

        // Act
        var action = () => Rating.Create(average, total, distribution);

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("Average cannot exist without reviews*");
    }

    [Fact]
    public void Create_WithMismatchedDistributionTotal_ShouldThrowArgumentException()
    {
        // Arrange
        var average = 4.0m;
        var total = 10;
        var distribution = new RatingDistribution(2, 3, 3, 1, 0); // Total = 9, not 10

        // Act
        var action = () => Rating.Create(average, total, distribution);

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("Distribution total must match total reviews*");
    }

    [Fact]
    public void Empty_ShouldReturnEmptyRating()
    {
        // Act
        var rating = Rating.Empty;

        // Assert
        rating.Average.Should().Be(0);
        rating.Total.Should().Be(0);
        rating.Distribution.Should().Be(RatingDistribution.Empty);
    }

    [Fact]
    public void FromReviews_WithValidRatings_ShouldCreateRating()
    {
        // Arrange
        var individualRatings = new[] { 5, 4, 4, 3, 2, 5, 5, 4, 3, 1 };

        // Act
        var rating = Rating.FromReviews(individualRatings);

        // Assert
        rating.Total.Should().Be(10);
        rating.Average.Should().Be(3.6m); // (5+4+4+3+2+5+5+4+3+1)/10 = 3.6
        rating.Distribution.FiveStars.Should().Be(3);
        rating.Distribution.FourStars.Should().Be(3);
        rating.Distribution.ThreeStars.Should().Be(2);
        rating.Distribution.TwoStars.Should().Be(1);
        rating.Distribution.OneStar.Should().Be(1);
    }

    [Fact]
    public void FromReviews_WithEmptyCollection_ShouldReturnEmpty()
    {
        // Arrange
        var individualRatings = Array.Empty<int>();

        // Act
        var rating = Rating.FromReviews(individualRatings);

        // Assert
        rating.Should().Be(Rating.Empty);
    }

    [Fact]
    public void FromReviews_WithNullCollection_ShouldThrowArgumentNullException()
    {
        // Act
        var action = () => Rating.FromReviews(null!);

        // Assert
        action.Should().Throw<ArgumentNullException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(-1)]
    public void FromReviews_WithInvalidRatings_ShouldThrowArgumentException(int invalidRating)
    {
        // Arrange
        var individualRatings = new[] { 5, 4, invalidRating, 3 };

        // Act
        var action = () => Rating.FromReviews(individualRatings);

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("All ratings must be between 1 and 5*");
    }

    [Theory]
    [InlineData(4.0, 10, true)]
    [InlineData(4.5, 15, true)]
    [InlineData(3.9, 20, false)]
    [InlineData(4.2, 9, false)]
    public void HasGoodReputation_ShouldReturnCorrectValue(decimal average, int total, bool expected)
    {
        // Arrange
        var distribution = CreateDistributionForTotal(total);
        var rating = Rating.Create(average, total, distribution);

        // Act & Assert
        rating.HasGoodReputation.Should().Be(expected);
    }

    [Theory]
    [InlineData(4.5, 50, true)]
    [InlineData(4.8, 100, true)]
    [InlineData(4.4, 60, false)]
    [InlineData(4.6, 49, false)]
    public void HasExcellentReputation_ShouldReturnCorrectValue(decimal average, int total, bool expected)
    {
        // Arrange
        var distribution = CreateDistributionForTotal(total);
        var rating = Rating.Create(average, total, distribution);

        // Act & Assert
        rating.HasExcellentReputation.Should().Be(expected);
    }

    [Fact]
    public void PositivePercentage_WithValidRating_ShouldCalculateCorrectly()
    {
        // Arrange - 70% positive (4-5 stars)
        var distribution = new RatingDistribution(30, 40, 20, 8, 2); // Total = 100
        var rating = Rating.Create(4.0m, 100, distribution);

        // Act
        var percentage = rating.PositivePercentage;

        // Assert
        percentage.Should().Be(70.0m); // (30 + 40) / 100 * 100
    }

    [Fact]
    public void PositivePercentage_WithEmptyRating_ShouldReturnZero()
    {
        // Act
        var percentage = Rating.Empty.PositivePercentage;

        // Assert
        percentage.Should().Be(0);
    }

    [Fact]
    public void FormatForDisplay_WithEmptyRating_ShouldReturnNoRatingsMessage()
    {
        // Act
        var result = Rating.Empty.FormatForDisplay();

        // Assert
        result.Should().Be("Sin calificaciones");
    }

    [Theory]
    [InlineData(4.8, "★★★★★")]
    [InlineData(4.5, "★★★★★")]
    [InlineData(4.2, "★★★★☆")]
    [InlineData(3.5, "★★★★☆")]
    [InlineData(3.2, "★★★☆☆")]
    [InlineData(2.5, "★★★☆☆")]
    [InlineData(2.2, "★★☆☆☆")]
    [InlineData(1.5, "★★☆☆☆")]
    [InlineData(1.2, "★☆☆☆☆")]
    public void FormatForDisplay_ShouldShowCorrectStars(decimal average, string expectedStars)
    {
        // Arrange
        var distribution = CreateDistributionForTotal(10);
        var rating = Rating.Create(average, 10, distribution);

        // Act
        var result = rating.FormatForDisplay();

        // Assert
        result.Should().StartWith(expectedStars);
    }

    [Fact]
    public void FormatForDisplay_WithSingleReview_ShouldUseSingularForm()
    {
        // Arrange
        var distribution = new RatingDistribution(1, 0, 0, 0, 0);
        var rating = Rating.Create(5.0m, 1, distribution);

        // Act
        var result = rating.FormatForDisplay();

        // Assert
        result.Should().EndWith("(1 opinión)");
    }

    [Fact]
    public void FormatForDisplay_WithMultipleReviews_ShouldUsePluralForm()
    {
        // Arrange
        var distribution = new RatingDistribution(5, 3, 2, 0, 0);
        var rating = Rating.Create(4.3m, 10, distribution);

        // Act
        var result = rating.FormatForDisplay();

        // Assert
        result.Should().EndWith("(10 opiniones)");
    }

    [Fact]
    public void Equals_WithSameValues_ShouldReturnTrue()
    {
        // Arrange
        var distribution = new RatingDistribution(5, 3, 2, 0, 0);
        var rating1 = Rating.Create(4.3m, 10, distribution);
        var rating2 = Rating.Create(4.3m, 10, distribution);

        // Act & Assert
        rating1.Should().Be(rating2);
        rating1.Equals(rating2).Should().BeTrue();
        (rating1 == rating2).Should().BeTrue();
        (rating1 != rating2).Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_WithSameValues_ShouldReturnSameHashCode()
    {
        // Arrange
        var distribution = new RatingDistribution(5, 3, 2, 0, 0);
        var rating1 = Rating.Create(4.3m, 10, distribution);
        var rating2 = Rating.Create(4.3m, 10, distribution);

        // Act & Assert
        rating1.GetHashCode().Should().Be(rating2.GetHashCode());
    }

    [Fact]
    public void ToString_ShouldReturnFormattedDisplay()
    {
        // Arrange
        var distribution = new RatingDistribution(5, 3, 2, 0, 0);
        var rating = Rating.Create(4.3m, 10, distribution);

        // Act
        var result = rating.ToString();

        // Assert
        result.Should().Be(rating.FormatForDisplay());
    }

    private static RatingDistribution CreateDistributionForTotal(int total)
    {
        // Simple distribution for testing - distribute evenly with remainder to 5 stars
        var perStar = total / 5;
        var remainder = total % 5;
        return new RatingDistribution(
            perStar + remainder, 
            perStar, 
            perStar, 
            perStar, 
            perStar
        );
    }
}

public class RatingDistributionTests
{
    [Fact]
    public void Constructor_WithValidValues_ShouldCreateDistribution()
    {
        // Act
        var distribution = new RatingDistribution(10, 5, 3, 1, 1);

        // Assert
        distribution.FiveStars.Should().Be(10);
        distribution.FourStars.Should().Be(5);
        distribution.ThreeStars.Should().Be(3);
        distribution.TwoStars.Should().Be(1);
        distribution.OneStar.Should().Be(1);
    }

    [Theory]
    [InlineData(-1, 0, 0, 0, 0)]
    [InlineData(0, -1, 0, 0, 0)]
    [InlineData(0, 0, -1, 0, 0)]
    [InlineData(0, 0, 0, -1, 0)]
    [InlineData(0, 0, 0, 0, -1)]
    public void Constructor_WithNegativeValues_ShouldThrowArgumentException(
        int fiveStars, int fourStars, int threeStars, int twoStars, int oneStar)
    {
        // Act
        var action = () => new RatingDistribution(fiveStars, fourStars, threeStars, twoStars, oneStar);

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("All star counts must be non-negative*");
    }

    [Fact]
    public void Empty_ShouldReturnAllZeros()
    {
        // Act
        var distribution = RatingDistribution.Empty;

        // Assert
        distribution.FiveStars.Should().Be(0);
        distribution.FourStars.Should().Be(0);
        distribution.ThreeStars.Should().Be(0);
        distribution.TwoStars.Should().Be(0);
        distribution.OneStar.Should().Be(0);
        distribution.Total.Should().Be(0);
    }

    [Fact]
    public void Total_ShouldReturnSumOfAllStars()
    {
        // Arrange
        var distribution = new RatingDistribution(10, 5, 3, 1, 1);

        // Act
        var total = distribution.Total;

        // Assert
        total.Should().Be(20); // 10 + 5 + 3 + 1 + 1
    }

    [Fact]
    public void Equals_WithSameValues_ShouldReturnTrue()
    {
        // Arrange
        var distribution1 = new RatingDistribution(10, 5, 3, 1, 1);
        var distribution2 = new RatingDistribution(10, 5, 3, 1, 1);

        // Act & Assert
        distribution1.Should().Be(distribution2);
        distribution1.Equals(distribution2).Should().BeTrue();
        (distribution1 == distribution2).Should().BeTrue();
        (distribution1 != distribution2).Should().BeFalse();
    }

    [Fact]
    public void Equals_WithDifferentValues_ShouldReturnFalse()
    {
        // Arrange
        var distribution1 = new RatingDistribution(10, 5, 3, 1, 1);
        var distribution2 = new RatingDistribution(9, 5, 3, 1, 1);

        // Act & Assert
        distribution1.Should().NotBe(distribution2);
        distribution1.Equals(distribution2).Should().BeFalse();
        (distribution1 == distribution2).Should().BeFalse();
        (distribution1 != distribution2).Should().BeTrue();
    }

    [Fact]
    public void GetHashCode_WithSameValues_ShouldReturnSameHashCode()
    {
        // Arrange
        var distribution1 = new RatingDistribution(10, 5, 3, 1, 1);
        var distribution2 = new RatingDistribution(10, 5, 3, 1, 1);

        // Act & Assert
        distribution1.GetHashCode().Should().Be(distribution2.GetHashCode());
    }
}
