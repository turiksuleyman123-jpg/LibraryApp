using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DvaDebilaEtoSila
{
    public partial class MyMessageBox : Form
    {
        private bool buttonclicked = true;
        public int option { get; private set; }
        public MyMessageBox(string LABEL, string Option1, string Option2, string Option3)
        {
            InitializeComponent();
            label1.Text = LABEL;
            button1.Text = Option1;
            button2.Text = Option2;
            button3.Text = Option3;

        }

        private void MyMessageBox_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            buttonclicked = false;
            this.option = 0;
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            buttonclicked = false;
            this.option = 1;
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            buttonclicked = false;
            this.option = 2;
            this.Close();
        }

        private void MyMessageBox_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = buttonclicked;
        }
    }
}
