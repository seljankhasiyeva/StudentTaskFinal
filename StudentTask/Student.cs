using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentTask
{
    public class Student
    {
        public int No {  get; set; }
        public string Name { get; set; }
        public Dictionary<string, int> Exams;
        private static int counter = 0;

        public Student(int no, string name)
        {
            counter++;
            this.No = counter;
            this.Name = name;
            this.Exams = new Dictionary<string, int>();
        }

        public bool AddExam(string examName, int point)
        {
            if(Exams.ContainsKey(examName))
            {
                Console.WriteLine($"Xeta! {examName} imtahani artiq movcuddur.");
                return false;
            }
            if(point <0 || point>100)
            {
                Console.WriteLine($"Xeta! {point} duzgun teyin olunmayib.");
                return false;
            }
            return true;
        }

        public int GetExamResult(string examName)
        {
            if(Exams.ContainsKey(examName))
            {
                return Exams[examName];
            }
            return 0;
        }

        public double GetExamAvg()
        {
            if(Exams.Count==0)
            {
                return 0;
            }
            return Exams.Values.Average();
        }
    }
}
