using System;
using System.Drawing;
using System.Windows.Forms;

namespace RandomSquares
{
    public partial class MainForm : Form
    {
        SettingsForm Settings;
        bool NeedPlaceSquare = false;
        Point CurentSquare;
        bool FirstPlayerTurn = true;
        Bitmap SavedFrame;
        Bitmap MainFrame;
        bool[,] Grid;
        public MainForm()
        {
            InitializeComponent();
            Settings = new SettingsForm();
            SavedFrame = new Bitmap(Settings.FieldSize.X * Settings.CellSize, Settings.FieldSize.Y * Settings.CellSize);
            MainFrame = new Bitmap(Settings.FieldSize.X * Settings.CellSize, Settings.FieldSize.Y * Settings.CellSize);
            Grid = new bool[Settings.FieldSize.X, Settings.FieldSize.Y];
            for (int i = 0; i < Settings.FieldSize.X; i++)
            {
                for (int j = 0; j < Settings.FieldSize.Y; j++)
                {
                    Grid[i, j] = true;
                }
            }
        }
        //Бросок костей
        private void GenerateButton_Click(object sender, EventArgs e)
        {
            if (!NeedPlaceSquare)
            {
                Random random = new Random();
                CurentSquare.X = random.Next(1, 7);
                CurentSquare.Y = random.Next(1, 7);
                NumbersLabel.Text = "Выпавшие числа: " + CurentSquare.X + ", " + CurentSquare.Y;
                NeedPlaceSquare = true;
                SavedFrame = (Bitmap)MainFrame.Clone();
            }
        }
        //Открытие настроек
        private void SettingsButton_Click(object sender, EventArgs e)
        {
            Settings.Show();
        }
        //Движение мышки на PictureBox
        private void MainPictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (NeedPlaceSquare)
            {
                int X = e.Location.X / Settings.CellSize;
                int Y = e.Location.Y / Settings.CellSize;
                if ((X + CurentSquare.X) * Settings.CellSize > MainFrame.Width |
                    (Y + CurentSquare.Y) * Settings.CellSize > MainFrame.Height
                    ) return;
      
                MainFrame = (Bitmap)SavedFrame.Clone();
                Pen CurentPen;
                if (FirstPlayerTurn) CurentPen = Settings.FirstPlayerPen;
                else CurentPen = Settings.SecondPlayerPen;
                Graphics.FromImage(MainFrame).DrawRectangle(
                                CurentPen,
                                X * Settings.CellSize,
                                Y * Settings.CellSize,
                                CurentSquare.X * Settings.CellSize,
                                CurentSquare.Y * Settings.CellSize);

                MainPictureBox.Image = MainFrame;
                MainPictureBox.Update();

                for (int x = 0; x < CurentSquare.X; x++)
                {
                    for (int y = 0; y < CurentSquare.Y; y++)
                    {
                        Grid[X + x, Y + y] = false;
                    }
                }
            }
        }
        //Нажатие кнопок мышки на PictureBox
        private void MainPictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (NeedPlaceSquare)
            {
                if (e.Button == MouseButtons.Right)
                {
                    var q = CurentSquare.X;
                    CurentSquare.X = CurentSquare.Y;
                    CurentSquare.Y = q;
                    MainFrame = (Bitmap)SavedFrame.Clone();
                }
                else if (e.Button == MouseButtons.Left)
                {
                    NeedPlaceSquare = false;
                    if (FirstPlayerTurn)
                    {
                        FirstPlayerTurn = false;
                        OutputLabel.Text = "Ход 2 игрока";
                    }
                    else
                    {
                        FirstPlayerTurn = true;
                        OutputLabel.Text = "Ход 1 игрока";
                    }
                }
            }
        }
    }
}
