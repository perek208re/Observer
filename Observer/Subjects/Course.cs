using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Observer.Observer;

namespace Observer.Subjects
{
    public class Course
    {
        public Observer.Observer _events = new Observer.Observer();
        private string _schedule;
        private int _grade;

        public void ChangeSchedule(string newSchedule)
        {
            _events.Notify("schedule", newSchedule);
        }

        public void UpdateGrade(string task, string student, int grade)
        {
            string gradeString = String.Join(",", new string[] { task, student, grade.ToString()});
            _events.Notify("grades", gradeString);
        }
    }
}
