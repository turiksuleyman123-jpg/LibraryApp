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
using static System.Windows.Forms.DataFormats;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace DvaDebilaEtoSila
{
    public partial class LogInForm : Form
    {
        public LogInForm()
        {
            InitializeComponent();
        }
        private User ContainsEmail(List<User> users, string useremail)
        {

            foreach (User u in users)
            {
                if (u.UserEmail == useremail)
                {
                    return u;
                }
            }
            return null;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            var name = textBox1.Text;
            var password = textBox2.Text;
            var user = Service.User().GetAllUsers()
        .FirstOrDefault(b => b.UserEmail == name);

            if (name == "suleyman" && password == "tural")
            {
                Form1 form1 = new Form1();
                form1.Show();

            }
            else if (user != null)
            {
                if (password == user.Password)
                {
                    var userform = new UserForm(user);
                    userform.Show();
                    //MessageBox.Show("Вы типо зашли на страничку пользователя(пока что недопилино)");
                }
                else
                {
                    MessageBox.Show("Неправильный пароль\nТеперь вам доступна кнопка: *забыли пароль?*", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    button3.Enabled = true;
                }
            }
            else
            {
                MessageBox.Show("Неправильный эмейл\n(если не зарегистрированы то пройдите регистрацию)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            RegisterForm form = new RegisterForm();
            form.Show();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            int varification_code = new Random().Next(1000, 10000);
            EmailSending.SendTo(textBox1.Text, varification_code.ToString());
            EmailVerification form = new EmailVerification(ContainsEmail(Service.User().GetAllUsers(), textBox1.Text), varification_code.ToString(), true);
            form.Show();
        }

        private void LogInForm_Load(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = true;
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                textBox2.Focus();
            }
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                button1.PerformClick();
            }
        }
    }
}
