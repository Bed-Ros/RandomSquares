using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RandomSquares
{
    public partial class SettingsForm : Form
    {
        public Point FieldSize;
        public Pen FirstPlayerPen;
        public Pen SecondPlayerPen;
        public int CellSize;
        

        public SettingsForm()
        {
            InitializeComponent();

            FieldSize = new Point(50, 50);
            CellSize = 10;
            FirstPlayerPen = new Pen(Color.Red, 1);
            SecondPlayerPen = new Pen(Color.Blue, 1);
        }
    }
}
