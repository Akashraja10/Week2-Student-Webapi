namespace StudentApi.Strategies.Interfaces
{
    public interface IGradeStrategy
    {
        double Calculate(int marks, int totalMarks);
    }
}
