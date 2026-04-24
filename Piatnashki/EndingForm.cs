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

        public EndingForm()
        {
            InitializeComponent();
        }

        public bool ContinuePlaying() { return continuePlaying; }

        private void EndingForm_Load(object sender, EventArgs e)
        {
            continuePlaying = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            continuePlaying = true;
            this.Close();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
