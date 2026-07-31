using StudentApi.Strategies.Interfaces;

namespace StudentApi.Strategies
{
    public class PercentageGradeStrategy : IGradeStrategy
    {
        public double Calculate(int marks, int totalMarks)
        {
            return (marks * 100.0) / totalMarks;
        }
    }
}
