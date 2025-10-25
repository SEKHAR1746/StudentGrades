using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGrades
{
    public class GradeCalculator
    {
        public string GetGradeByPercentage(int percentage)
        {
            if (percentage >= 90 && percentage <= 100)

                //Console.WriteLine("Grade A");
                return "A";

            else if (percentage >= 80 && percentage < 90)

                //Console.WriteLine("Grade B");
                return "B";

            else if (percentage >= 70 && percentage < 80)

                //Console.WriteLine("Grade B");
                return "C";

            else if (percentage >= 60 && percentage < 70)

                //Console.WriteLine("Grade B");
                return "D";

            else if (percentage >= 50 && percentage < 60)

                //Console.WriteLine("Grade B");
                return "E";

            else
                //Console.WriteLine("Grade B");
                return "Invalid";
        }

    }
}
