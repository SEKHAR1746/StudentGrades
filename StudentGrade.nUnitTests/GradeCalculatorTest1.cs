using NUnit.Framework;
using StudentGrades;

namespace StudentGrade.nUnitTests
{
    public class Tests
    {
        private GradeCalculator _gradeCalculator;

        [SetUp]
        public void Setup()
        {
            _gradeCalculator = new GradeCalculator();
        }

        [TestCase(90, "A")]
        [TestCase(85, "B")]
        [TestCase(72, "C")]
        [TestCase(65, "D")]
        [TestCase(53, "E")]
        [TestCase(30, "Invalid")]
        public void GetGradeByPercentage_EqualTest(int percentage, string expectedGrade)
        {
            var result = _gradeCalculator.GetGradeByPercentage(percentage);
            Assert.AreEqual(expectedGrade, result);
        }
    }
}
