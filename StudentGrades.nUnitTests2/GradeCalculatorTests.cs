
namespace StudentGrades.nUnitTests2
{
    public class GradeCalculatorTests
    {
        public GradeCalculator gradeCalculator { get; set; } = null!;

        [SetUp]
        public void Setup()
        {
            gradeCalculator = new GradeCalculator(); // ✅ initialize here
        }

        [TestCase(90)]
        [TestCase(95)]
        [TestCase(100)]
        [TestCase(89)]
        [TestCase(80)]

        public void GetGradeByPercentage_EqualTests(int percentage)
        {
            // Assign
            //var percentage = 95;

            // Act
            var grade = gradeCalculator.GetGradeByPercentage(percentage);

            // Assert
            Assert.AreEqual("A", grade);
        }
    }
}
