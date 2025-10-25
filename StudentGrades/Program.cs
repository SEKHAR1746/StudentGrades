using StudentGrades;
var gradeCalculator = new GradeCalculator();
Console.WriteLine("Enter the Marks :");
var percentage = Convert.ToInt32(Console.ReadLine());
var grade = gradeCalculator.GetGradeByPercentage(percentage);
Console.WriteLine($"student Grades:{grade}");