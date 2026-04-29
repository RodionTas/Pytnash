using Library;

namespace Piatnashki
{
    public partial class MainForm : Form
    {
        private Button[] plates = new Button[16];
        private int[] platesValues;
        private bool closed = true;

        // Конструктор формы
        public MainForm()
        {
            InitializeComponent();

            plates[0] = plate1;
            plates[1] = plate2;
            plates[2] = plate3;
            plates[3] = plate4;
            plates[4] = plate5;
            plates[5] = plate6;
            plates[6] = plate7;
            plates[7] = plate8;
            plates[8] = plate9;
            plates[9] = plate10;
            plates[10] = plate11;
            plates[11] = plate12;
            plates[12] = plate13;
            plates[13] = plate14;
            plates[14] = plate15;
            plates[15] = plate16;

            howToPlayPanel.Visible = false;
        }

        // Загрузка формы
        private void MainForm_Load(object sender, EventArgs e)
        {
            closed = true;
        }

        // Проверка, закрыта ли форма
        public bool IsClosed() { return closed; }

        // Обработка нажатия на плитку 1
        private void plate1_Click(object sender, EventArgs e)
        {
            int res = MainClass.FindFreeNeightbor(0, platesValues);
            if (res != -1)
            {
                plates[res].Text = plate1.Text;
                plates[res].Visible = true;
                plate1.Text = "";
                plate1.Visible = false;
                platesValues[res] = platesValues[0];
                platesValues[0] = 0;
                if (MainClass.IsFinished(platesValues))
                {
                    mainGamePanel.Refresh();
                    Thread.Sleep(1500);
                    closed = false;
                    this.Close();
                }
            }
        }

        // Обработка нажатия на плитку 2
        private void plate2_Click(object sender, EventArgs e)
        {
            int res = MainClass.FindFreeNeightbor(1, platesValues);
            if (res != -1)
            {
                plates[res].Text = plate2.Text;
                plates[res].Visible = true;
                plate2.Text = "";
                plate2.Visible = false;
                platesValues[res] = platesValues[1];
                platesValues[1] = 0;
                if (MainClass.IsFinished(platesValues))
                {
                    mainGamePanel.Refresh();
                    Thread.Sleep(1500);
                    closed = false;
                    this.Close();
                }
            }
        }

        // Обработка нажатия на плитку 3
        private void plate3_Click(object sender, EventArgs e)
        {
            int res = MainClass.FindFreeNeightbor(2, platesValues);
            if (res != -1)
            {
                plates[res].Text = plate3.Text;
                plates[res].Visible = true;
                plate3.Text = "";
                plate3.Visible = false;
                platesValues[res] = platesValues[2];
                platesValues[2] = 0;
                if (MainClass.IsFinished(platesValues))
                {
                    mainGamePanel.Refresh();
                    Thread.Sleep(1500);
                    closed = false;
                    this.Close();
                }
            }
        }

        // Обработка нажатия на плитку 4
        private void plate4_Click(object sender, EventArgs e)
        {
            int res = MainClass.FindFreeNeightbor(3, platesValues);
            if (res != -1)
            {
                plates[res].Text = plate4.Text;
                plates[res].Visible = true;
                plate4.Text = "";
                plate4.Visible = false;
                platesValues[res] = platesValues[3];
                platesValues[3] = 0;
                if (MainClass.IsFinished(platesValues))
                {
                    mainGamePanel.Refresh();
                    Thread.Sleep(1500);
                    closed = false;
                    this.Close();
                }
            }
        }

        // Обработка нажатия на плитку 5
        private void plate5_Click(object sender, EventArgs e)
        {
            int res = MainClass.FindFreeNeightbor(4, platesValues);
            if (res != -1)
            {
                plates[res].Text = plate5.Text;
                plates[res].Visible = true;
                plate5.Text = "";
                plate5.Visible = false;
                platesValues[res] = platesValues[4];
                platesValues[4] = 0;
                if (MainClass.IsFinished(platesValues))
                {
                    mainGamePanel.Refresh();
                    Thread.Sleep(1500);
                    closed = false;
                    this.Close();
                }
            }
        }

        // Обработка нажатия на плитку 6
        private void plate6_Click(object sender, EventArgs e)
        {
            int res = MainClass.FindFreeNeightbor(5, platesValues);
            if (res != -1)
            {
                plates[res].Text = plate6.Text;
                plates[res].Visible = true;
                plate6.Text = "";
                plate6.Visible = false;
                platesValues[res] = platesValues[5];
                platesValues[5] = 0;
                if (MainClass.IsFinished(platesValues))
                {
                    mainGamePanel.Refresh();
                    Thread.Sleep(1500);
                    closed = false;
                    this.Close();
                }
            }
        }

        // Обработка нажатия на плитку 7
        private void plate7_Click(object sender, EventArgs e)
        {
            int res = MainClass.FindFreeNeightbor(6, platesValues);
            if (res != -1)
            {
                plates[res].Text = plate7.Text;
                plates[res].Visible = true;
                plate7.Text = "";
                plate7.Visible = false;
                platesValues[res] = platesValues[6];
                platesValues[6] = 0;
                if (MainClass.IsFinished(platesValues))
                {
                    mainGamePanel.Refresh();
                    Thread.Sleep(1500);
                    closed = false;
                    this.Close();
                }
            }
        }

        // Обработка нажатия на плитку 8
        private void plate8_Click(object sender, EventArgs e)
        {
            int res = MainClass.FindFreeNeightbor(7, platesValues);
            if (res != -1)
            {
                plates[res].Text = plate8.Text;
                plates[res].Visible = true;
                plate8.Text = "";
                plate8.Visible = false;
                platesValues[res] = platesValues[7];
                platesValues[7] = 0;
                if (MainClass.IsFinished(platesValues))
                {
                    mainGamePanel.Refresh();
                    Thread.Sleep(1500);
                    closed = false;
                    this.Close();
                }
            }
        }

        // Обработка нажатия на плитку 9
        private void plate9_Click(object sender, EventArgs e)
        {
            int res = MainClass.FindFreeNeightbor(8, platesValues);
            if (res != -1)
            {
                plates[res].Text = plate9.Text;
                plates[res].Visible = true;
                plate9.Text = "";
                plate9.Visible = false;
                platesValues[res] = platesValues[8];
                platesValues[8] = 0;
                if (MainClass.IsFinished(platesValues))
                {
                    mainGamePanel.Refresh();
                    Thread.Sleep(1500);
                    closed = false;
                    this.Close();
                }
            }
        }

        // Обработка нажатия на плитку 10
        private void plate10_Click(object sender, EventArgs e)
        {
            int res = MainClass.FindFreeNeightbor(9, platesValues);
            if (res != -1)
            {
                plates[res].Text = plate10.Text;
                plates[res].Visible = true;
                plate10.Text = "";
                plate10.Visible = false;
                platesValues[res] = platesValues[9];
                platesValues[9] = 0;
                if (MainClass.IsFinished(platesValues))
                {
                    mainGamePanel.Refresh();
                    Thread.Sleep(1500);
                    closed = false;
                    this.Close();
                }
            }
        }

        // Обработка нажатия на плитку 11
        private void plate11_Click(object sender, EventArgs e)
        {
            int res = MainClass.FindFreeNeightbor(10, platesValues);
            if (res != -1)
            {
                plates[res].Text = plate11.Text;
                plates[res].Visible = true;
                plate11.Text = "";
                plate11.Visible = false;
                platesValues[res] = platesValues[10];
                platesValues[10] = 0;
                if (MainClass.IsFinished(platesValues))
                {
                    mainGamePanel.Refresh();
                    Thread.Sleep(1500);
                    closed = false;
                    this.Close();
                }
            }
        }

        // Обработка нажатия на плитку 12
        private void plate12_Click(object sender, EventArgs e)
        {
            int res = MainClass.FindFreeNeightbor(11, platesValues);
            if (res != -1)
            {
                plates[res].Text = plate12.Text;
                plates[res].Visible = true;
                plate12.Text = "";
                plate12.Visible = false;
                platesValues[res] = platesValues[11];
                platesValues[11] = 0;
                if (MainClass.IsFinished(platesValues))
                {
                    mainGamePanel.Refresh();
                    Thread.Sleep(1500);
                    closed = false;
                    this.Close();
                }
            }
        }

        // Обработка нажатия на плитку 13
        private void plate13_Click(object sender, EventArgs e)
        {
            int res = MainClass.FindFreeNeightbor(12, platesValues);
            if (res != -1)
            {
                plates[res].Text = plate13.Text;
                plates[res].Visible = true;
                plate13.Text = "";
                plate13.Visible = false;
                platesValues[res] = platesValues[12];
                platesValues[12] = 0;
                if (MainClass.IsFinished(platesValues))
                {
                    mainGamePanel.Refresh();
                    Thread.Sleep(1500);
                    closed = false;
                    this.Close();
                }
            }
        }

        // Обработка нажатия на плитку 14
        private void plate14_Click(object sender, EventArgs e)
        {
            int res = MainClass.FindFreeNeightbor(13, platesValues);
            if (res != -1)
            {
                plates[res].Text = plate14.Text;
                plates[res].Visible = true;
                plate14.Text = "";
                plate14.Visible = false;
                platesValues[res] = platesValues[13];
                platesValues[13] = 0;
                if (MainClass.IsFinished(platesValues))
                {
                    mainGamePanel.Refresh();
                    Thread.Sleep(1500);
                    closed = false;
                    this.Close();
                }
            }
        }

        // Обработка нажатия на плитку 15
        private void plate15_Click(object sender, EventArgs e)
        {
            int res = MainClass.FindFreeNeightbor(14, platesValues);
            if (res != -1)
            {
                plates[res].Text = plate15.Text;
                plates[res].Visible = true;
                plate15.Text = "";
                plate15.Visible = false;
                platesValues[res] = platesValues[14];
                platesValues[14] = 0;
                if (MainClass.IsFinished(platesValues))
                {
                    mainGamePanel.Refresh();
                    Thread.Sleep(1500);
                    closed = false;
                    this.Close();
                }
            }
        }

        // Обработка нажатия на плитку 16
        private void plate16_Click(object sender, EventArgs e)
        {
            int res = MainClass.FindFreeNeightbor(15, platesValues);
            if (res != -1)
            {
                plates[res].Text = plate16.Text;
                plates[res].Visible = true;
                plate16.Text = "";
                plate16.Visible = false;
                platesValues[res] = platesValues[15];
                platesValues[15] = 0;
                if (MainClass.IsFinished(platesValues))
                {
                    Thread.Sleep(1500);
                    mainGamePanel.Refresh();
                    closed = false;
                    this.Close();
                }
            }
        }

        // Запуск новой игры
        private void StartGameButton_Click(object sender, EventArgs e)
        {

            platesValues = MainClass.GeneratePlates();
            for (int i = 0; i < 16; i++)
            {
                if (platesValues[i] != 0)
                {
                    plates[i].Text = platesValues[i].ToString();
                }
                else
                {
                    plates[i].Visible = false;
                    plates[i].Text = "";
                }
            }
            mainMenuPanel.Visible = false;
        }

        // Открытие панели "Как играть"
        private void howToPlayButton_Click(object sender, EventArgs e)
        {
            howToPlayPanel.Visible = true;
        }

        // Закрытие панели "Как играть"
        private void backButton_Click(object sender, EventArgs e)
        {
            howToPlayPanel.Visible = false;
        }
    }
}
