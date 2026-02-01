using Observer.Addition;
using Observer.Subjects;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Observer
{
    public partial class Form1 : Form
    {
        Course course;
        Teacher teacher;
        Journal journal;
        Line line1;
        Line line2;
        Color color1 = Color.White;
        Color color2 = Color.White;
        Graphics g;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            g = CreateGraphics();

            course = new Course();
            var obs = course._events;

            UISub teach = new UISub(lTeach);
            UISub jour = new UISub(lJourn);
            UISub teac2h = new UISub(lTeach);
            obs.Subscribe("teacher", teach);
            obs.Subscribe("journal", jour);

            teacher = new Teacher("Oleg", "teacher", obs);
            journal = new Journal(obs, "journal");

            obs.Subscribe("schedule", teacher);
            obs.Subscribe("grades", journal);

        }
        Random random = new Random();
        private async void timer1_Tick(object sender, EventArgs e)
        {

            int n = random.Next(1,3);
            if (n == 1)
            {
                color1 = Color.Red;
                label1.Text = "Cover";
                course.ChangeSchedule(label1.Text);
                await Task.Delay(2000);
                color1 = Color.White;
            }
            else
            {
                color2 = Color.Red;
                label1.Text = "New Grade";
                course.UpdateGrade("Homework", "Ivan", 5);
                await Task.Delay(2000);
                color2 = Color.White;
            }
            label1.Text = "Proccesing...";
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            int dis = 10;
            line2 = new Line(g
                , pbCourse.Location + pbCourse.Size + new Size(10, 10)
                , pbJournal.Location + new Size(pbJournal.Size.Width / 2, -dis)
                , color2);

            line1 = new Line(g
                , pbCourse.Location + new Size(-dis, pbCourse.Size.Height + dis)
                , pbTeacher.Location + new Size(pbTeacher.Size.Width / 2, -dis)
                , color1
                );
            line1.Draw();
            line2.Draw();
        }

        private void pbCourse_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
