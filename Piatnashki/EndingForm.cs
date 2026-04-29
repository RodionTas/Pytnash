using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Piatnashki
{
    public partial class EndingForm : Form
    {
        private bool continuePlaying = false;

        // Конструктор формы окончания игры
        public EndingForm()
        {
            InitializeComponent();
        }

        // Возвращает выбор игрока (продолжать или нет)
        public bool ContinuePlaying() { return continuePlaying; }

        // Загрузка формы окончания игры
        private void EndingForm_Load(object sender, EventArgs e)
        {
            continuePlaying = false;
        }

        // Обработка нажатия кнопки "Играть снова"
        private void button1_Click(object sender, EventArgs e)
        {
            continuePlaying = true;
            this.Close();
        }

        // Обработка нажатия кнопки "Выход"
        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
