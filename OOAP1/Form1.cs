using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOAP1
{
    public partial class Form1 : Form
    {
        private List<Rectangle> _chain = new List<Rectangle>();
        private Rectangle _lastRect;
        public Form1()
        {
            InitializeComponent();
        }

        private void Update_Click(object sender, EventArgs e)
        {
           
                if (int.TryParse(X.Text, out int x) &&
                    int.TryParse(Y.Text, out int y) &&
                    int.TryParse(Width.Text, out int w) &&
                    int.TryParse(Height.Text, out int h))
                {
                    
                    _lastRect = new Rectangle(x, y, w, h);

                    _chain.Add(_lastRect);

                    this.Invalidate();
                }
                else
                {
                    MessageBox.Show("Будь ласка, введіть коректні числові значення для всіх полів.");
                }
            

        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            for (int i = 0; i < _chain.Count; i++)
            {
                float opacity = (float)(i + 1) / _chain.Count;
                Color penColor = Color.FromArgb((int)(opacity * 255), Color.Blue);

                using (Pen pen = new Pen(penColor, 2))
                {
                    _chain[i].Draw(g, pen);
                }
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
