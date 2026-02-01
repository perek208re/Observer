using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer.Addition
{
    public class Line
    {
        Graphics g;
        public Point A = Point.Empty;
        public Point B = Point.Empty;
        Color color = Color.Black;
        int penwidth = 3;

        public Line(Graphics g, Point a, Point b, Color color, int? penwidth = null)
        {
            this.g = g;
            A = a;
            B = b;
            this.color = color;
            if (penwidth != null)
                this.penwidth = penwidth.Value;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        }

        public void Draw(Color color)
        {
            Pen pen = new Pen(color, penwidth);
            g.DrawLine(pen, A, B);
        }
        public void Draw()
        {
            Pen pen = new Pen(color, penwidth);
            g.DrawLine(pen, A, B);
        }
    }
}
