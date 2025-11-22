using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniPaintApp
{
    public class Form1 : Form
    {
        private PictureBox canvas;
        private Bitmap bmp;
        private bool drawing = false;
        private Point last;

        public Form1()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            Text = "Mini Paint";
            Size = new Size(1000, 700);
            StartPosition = FormStartPosition.CenterScreen;

            canvas = new PictureBox { Location = new Point(10, 10), Size = new Size(960, 580), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White };
            bmp = new Bitmap(canvas.Width, canvas.Height);
            canvas.Image = bmp;

            canvas.MouseDown += (s, e) => { drawing = true; last = e.Location; };
            canvas.MouseMove += (s, e) =>
            {
                if (!drawing) return;
                using var g = Graphics.FromImage(bmp);
                g.DrawLine(Pens.Black, last, e.Location);
                last = e.Location;
                canvas.Invalidate();
            };
            canvas.MouseUp += (s, e) => drawing = false;

            var btnClear = new Button { Text = "Clear", Location = new Point(10, 600), Width = 100 };
            btnClear.Click += (s, e) =>
            {
                using var g = Graphics.FromImage(bmp);
                g.Clear(Color.White);
                canvas.Invalidate();
            };

            Controls.Add(canvas);
            Controls.Add(btnClear);
        }
    }
}
