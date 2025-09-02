using AutoMapper;
using FluentAssertions;
using Moq;
using Meli.Products.API.Features.Products.DTOs;
using Meli.Products.API.Features.Products.Queries;
using Meli.Products.Domain.Entities;
using Meli.Products.Domain.Interfaces;
using Meli.Products.Domain.ValueObjects;

namespace Meli.Products.API.UnitTests.Application.Queries;

public class GetProductQuestionsQueryHandlerTests
{
    private readonly Mock<IProductRepository> _mockProductRepository;
    private readonly Mock<IMapper> _mockMapper;
    private readonly GetProductQuestionsQueryHandler _handler;

    public GetProductQuestionsQueryHandlerTests()
    {
        _mockProductRepository = new Mock<IProductRepository>();
        _mockMapper = new Mock<IMapper>();
        _handler = new GetProductQuestionsQueryHandler(_mockProductRepository.Object, _mockMapper.Object);
    }

    [Fact]
    public async Task Handle_WithValidProductId_ShouldReturnPagedQuestions()
    {
        // Arrange
        var query = new GetProductQuestionsQuery("MLB123456789", PageNumber: 1, PageSize: 2);
        var questions = CreateTestQuestions();
        var expectedDtos = new List<ProductQuestionDto>
        {
            new() { Id = "Q1", Text = "Question 1", DateCreated = DateTime.UtcNow },
            new() { Id = "Q2", Text = "Question 2", DateCreated = DateTime.UtcNow.AddMinutes(-10) }
        };

        _mockProductRepository
            .Setup(x => x.GetProductQuestionsAsync(It.IsAny<ProductId>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(questions);

        _mockMapper
            .Setup(x => x.Map<List<ProductQuestionDto>>(It.IsAny<IEnumerable<ProductQuestion>>()))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.TotalItems.Should().Be(2);
        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(2);

        _mockProductRepository.Verify(x => x.GetProductQuestionsAsync(It.IsAny<ProductId>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
        _mockMapper.Verify(x => x.Map<List<ProductQuestionDto>>(It.IsAny<IEnumerable<ProductQuestion>>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithOnlyAnsweredFilter_ShouldReturnOnlyAnsweredQuestions()
    {
        // Arrange
        var query = new GetProductQuestionsQuery("MLB123456789", OnlyAnswered: true);
        var questions = CreateTestQuestions();
        var expectedDtos = new List<ProductQuestionDto>
        {
            new() { Id = "Q2", Text = "Question 2", Answer = new ProductAnswerDto { Text = "Answer 2" } }
        };

        _mockProductRepository
            .Setup(x => x.GetProductQuestionsAsync(It.IsAny<ProductId>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(questions);

        _mockMapper
            .Setup(x => x.Map<List<ProductQuestionDto>>(It.IsAny<IEnumerable<ProductQuestion>>()))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(1);
        result.Items.First().Answer.Should().NotBeNull();

        _mockProductRepository.Verify(x => x.GetProductQuestionsAsync(It.IsAny<ProductId>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task Handle_WithOnlyUnansweredFilter_ShouldReturnOnlyUnansweredQuestions()
    {
        // Arrange
        var query = new GetProductQuestionsQuery("MLB123456789", OnlyAnswered: false);
        var questions = CreateTestQuestions();
        var expectedDtos = new List<ProductQuestionDto>
        {
            new() { Id = "Q1", Text = "Question 1", Answer = null }
        };

        _mockProductRepository
            .Setup(x => x.GetProductQuestionsAsync(It.IsAny<ProductId>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(questions);

        _mockMapper
            .Setup(x => x.Map<List<ProductQuestionDto>>(It.IsAny<IEnumerable<ProductQuestion>>()))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(1);
        result.Items.First().Answer.Should().BeNull();

        _mockProductRepository.Verify(x => x.GetProductQuestionsAsync(It.IsAny<ProductId>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task Handle_WithEmptyQuestions_ShouldReturnEmptyResult()
    {
        // Arrange
        var query = new GetProductQuestionsQuery("MLB123456789");
        var emptyQuestions = new List<ProductQuestion>();

        _mockProductRepository
            .Setup(x => x.GetProductQuestionsAsync(It.IsAny<ProductId>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(emptyQuestions);

        _mockMapper
            .Setup(x => x.Map<List<ProductQuestionDto>>(It.IsAny<IEnumerable<ProductQuestion>>()))
            .Returns(new List<ProductQuestionDto>());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().BeEmpty();
        result.TotalItems.Should().Be(0);
        result.TotalPages.Should().Be(0);

        _mockProductRepository.Verify(x => x.GetProductQuestionsAsync(It.IsAny<ProductId>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task Handle_WithPagination_ShouldReturnCorrectPage()
    {
        // Arrange
        var query = new GetProductQuestionsQuery("MLB123456789", PageNumber: 2, PageSize: 1);
        var questions = CreateTestQuestions();
        var expectedDtos = new List<ProductQuestionDto>
        {
            new() { Id = "Q2", Text = "Question 2" }
        };

        _mockProductRepository
            .Setup(x => x.GetProductQuestionsAsync(It.IsAny<ProductId>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(questions);

        _mockMapper
            .Setup(x => x.Map<List<ProductQuestionDto>>(It.IsAny<IEnumerable<ProductQuestion>>()))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(1);
        result.PageNumber.Should().Be(2);
        result.PageSize.Should().Be(1);
        result.TotalPages.Should().Be(2);

        _mockProductRepository.Verify(x => x.GetProductQuestionsAsync(It.IsAny<ProductId>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Theory]
    [InlineData("")]
    [InlineData("INVALID")]
    [InlineData("123")]
    public async Task Handle_WithInvalidProductIdFormat_ShouldThrowArgumentException(string invalidProductId)
    {
        // Arrange
        var query = new GetProductQuestionsQuery(invalidProductId);

        // Act & Assert
        var action = async () => await _handler.Handle(query, CancellationToken.None);
        
        await action.Should().ThrowAsync<ArgumentException>();

        _mockProductRepository.Verify(x => x.GetProductQuestionsAsync(It.IsAny<ProductId>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldOrderQuestionsByDateDescending()
    {
        // Arrange
        var query = new GetProductQuestionsQuery("MLB123456789");
        
        // Create questions with different dates
        var question1 = ProductQuestion.Create("Question 1", "user1");
        var question2 = ProductQuestion.Create("Question 2", "user2");
        var question3 = ProductQuestion.Create("Question 3", "user3");
        
        // Simulate different creation times by reflection or creating them in specific order
        var questions = new List<ProductQuestion> { question1, question2, question3 };
        
        var expectedDtos = new List<ProductQuestionDto>
        {
            new() { Id = "Q3", Text = "Question 3", DateCreated = DateTime.UtcNow },
            new() { Id = "Q2", Text = "Question 2", DateCreated = DateTime.UtcNow.AddMinutes(-10) },
            new() { Id = "Q1", Text = "Question 1", DateCreated = DateTime.UtcNow.AddMinutes(-20) }
        };

        _mockProductRepository
            .Setup(x => x.GetProductQuestionsAsync(It.IsAny<ProductId>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(questions);

        _mockMapper
            .Setup(x => x.Map<List<ProductQuestionDto>>(It.IsAny<IEnumerable<ProductQuestion>>()))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(3);
        
        // Verify that the mapping was called with ordered questions (most recent first)
        _mockMapper.Verify(x => x.Map<List<ProductQuestionDto>>(
            It.Is<IEnumerable<ProductQuestion>>(q => 
                q.First() == questions.Last() && // Most recent should be first
                q.Last() == questions.First()    // Oldest should be last
            )), Times.Once);
    }

    private static List<ProductQuestion> CreateTestQuestions()
    {
        var question1 = ProductQuestion.Create("Question 1", "user1");
        var question2 = ProductQuestion.Create("Question 2", "user2");
        
        // Simulate answered question
        question2.ProvideAnswer("Answer 2", "seller1");
        
        return new List<ProductQuestion> { question1, question2 };
    }
}
