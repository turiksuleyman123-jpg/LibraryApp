using Microsoft.VisualBasic.ApplicationServices;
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
    public partial class EmailVerification : Form
    {
        private int count = 4;
        UserService service = Service.User();
        private User user;
        private string code;
        private bool alreadyRegistered = false;
        public EmailVerification(User user, string code, bool alreadyRegistered)
        {
            InitializeComponent();
            this.alreadyRegistered = alreadyRegistered;
            this.user = user;
            this.code = code;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!alreadyRegistered)
            {
                RegisterForm registerForm = new RegisterForm();
                registerForm.Show();

            }
            this.Close();

        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (textBox1.Text == code)
            {
                if (!alreadyRegistered)
                {
                    MessageBox.Show("Поздравляю вы прошли регистрацию!");

                    service.AddUser(user);
                    service.SaveChanges();
                    this.Close();

                }
                else
                {
                    MessageBox.Show($"Вот ваш пароль:{user.Password}\nСоветуем его больше не забывать");
                    this.Close();
                }

            }
            else
            {
                if (count >= 2)
                    MessageBox.Show($"Неверный код попробуйте у вас осталось {count--} попытки");
                else if (count == 1) { MessageBox.Show($"Неверный код попробуйте у вас осталась последняя попытка"); count--; }
                else
                {
                    MessageBox.Show("GAME OVER!");
                    this.Close();
                }
            }



        }

        private void EmailVerification_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // блокируем ввод
            }
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                button1.PerformClick();
            }
        }
    }
}
