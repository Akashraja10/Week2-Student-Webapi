using StudentApi.Strategies;

namespace StudentApi.Tests.Strategies
{
    public class GpaGradeStrategyTests
    {
        [Fact]
        public void Calculate_ShouldReturnCorrectGpa()
        {
            // Arrange
            var strategy = new GpaGradeStrategy();
            // Act
            double result = strategy.Calculate(450, 500);
            // Assert
            Assert.Equal(9, result);
        }       
    }
}
