using StudentApi.Strategies;
using Xunit;

namespace StudentApi.Tests.Strategies
{
    public class PercentageGradeStrategyTests
    {
        [Fact]
        public void Calculate_ShouldReturnCorrectPercentage()
        {
            // Arrange
            var strategy = new PercentageGradeStrategy();

            // Act
            double result = strategy.Calculate(450, 500);

            // Assert
            Assert.Equal(90, result);
        }
    }
}