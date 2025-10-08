using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class frmDrawing : Form
    {
        public frmDrawing()
        {
            InitializeComponent();
        }

        private void frmDrawing_Paint(object sender, PaintEventArgs e)
        {
            //////////////////  Setting
            // Set color
            Color Black = Color.FromArgb(255, 0, 0, 0);

            // Set Pen
            Pen pen = new Pen(Black, 5); // (color, width)
            //pen.Width = 10;

            // Set pen start & end shape 
            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            // Set pen to dash shape as (--------)
            //pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;


            ///////////////// Drawing
            // Draw a Line
            e.Graphics.DrawLine(pen, 100, 100, 100, 200); // parameters(pen, X_StartPoint, Y_StartPoint, X_EndPoint, Y_EndPoint)

            // Draw a circle
            e.Graphics.DrawEllipse(pen, 200, 100, 100, 100);

            // Draw a square
            e.Graphics.DrawRectangle(pen, 200, 300, 100, 100);

            // Draw hour
            e.Graphics.DrawEllipse(pen, 500, 200, 200, 200);

            e.Graphics.DrawLine(pen, 600, 200, 600, 210); // At 12
            e.Graphics.DrawLine(pen, 690, 300, 700, 300); // At 3
            e.Graphics.DrawLine(pen, 600, 390, 600, 400); // At 6
            e.Graphics.DrawLine(pen, 500, 300, 510, 300); // At 9

            // Hour arrows
            pen.EndCap = System.Drawing.Drawing2D.LineCap.ArrowAnchor;

            e.Graphics.DrawLine(pen, 600, 300, 600, 370);
            e.Graphics.DrawLine(pen, 600, 300, 670, 340);

            // Draw a person
            e.Graphics.DrawEllipse(pen, 600, 500, 100, 100);

        }

        private void frmDrawing_MouseMove(object sender, MouseEventArgs e)
        {
            this.Text = e.Location.ToString();
        }
    }
}
