using System.Drawing;

namespace paint
{
    public partial class Form1 : Form
    {
        Point ehlel, tugsgul;
        bool zurj = false;
        string durс = "Шулуун";

        public Form1()
        {
            InitializeComponent();

            comboBox1.Items.Add("Шулуун");
            comboBox1.Items.Add("Дөрвөлжин");
            comboBox1.Items.Add("Тэгш өнцөгт");
            comboBox1.Items.Add("Дугуй");
            comboBox1.Items.Add("Гурвалжин");
            comboBox1.Items.Add("Зууван");

            comboBox1.SelectedIndex = 0;

            panel1.Paint += panel1_Paint;
            panel1.MouseDown += panel1_MouseDown;
            panel1.MouseMove += panel1_MouseMove;
            panel1.MouseUp += panel1_MouseUp;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();

            if (cd.ShowDialog() == DialogResult.OK)
            {
                ungu = cd.Color;
            }
        }

        Color ungu = Color.Black;

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            durс = comboBox1.SelectedItem.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            ehlel = e.Location;
            tugsgul = e.Location;
            zurj = true;
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (zurj)
            {
                tugsgul = e.Location;
                panel1.Invalidate();
            }
        }

        private void panel1_MouseUp(object sender, MouseEventArgs e)
        {
            tugsgul = e.Location;
            zurj = false;
            panel1.Invalidate();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(ungu, 3))
            {
                int x = Math.Min(ehlel.X, tugsgul.X);
                int y = Math.Min(ehlel.Y, tugsgul.Y);
                int w = Math.Abs(tugsgul.X - ehlel.X);
                int h = Math.Abs(tugsgul.Y - ehlel.Y);

                if (durс == "Шулуун")
                    e.Graphics.DrawLine(pen, ehlel, tugsgul);

                else if (durс == "Дөрвөлжин")
                    e.Graphics.DrawRectangle(pen, x, y, Math.Min(w, h), Math.Min(w, h));

                else if (durс == "Тэгш өнцөгт")
                    e.Graphics.DrawRectangle(pen, x, y, w, h);

                else if (durс == "Дугуй")
                    e.Graphics.DrawEllipse(pen, x, y, Math.Min(w, h), Math.Min(w, h));

                else if (durс == "Зууван")
                    e.Graphics.DrawEllipse(pen, x, y, w, h);

                else if (durс == "Гурвалжин")
                {
                    Point[] p =
                    {
                        new Point(x + w / 2, y),
                        new Point(x, y + h),
                        new Point(x + w, y + h)
                    };

                    e.Graphics.DrawPolygon(pen, p);
                }
            }
        }
    }
}