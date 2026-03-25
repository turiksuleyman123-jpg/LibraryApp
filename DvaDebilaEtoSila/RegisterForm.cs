using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace DvaDebilaEtoSila
{
    public partial class RegisterForm : Form
    {
        private UserService service = Service.User();
        private bool IsRegistered = false;
        private bool AlreadyExists(List<User> users, User user)
        {
            foreach (User i in users)
            {
                if (i.UserEmail == user.UserEmail)
                {
                    return true;
                }
            }
            return false;
        }
        public RegisterForm()
        {
            InitializeComponent();
            textBox3.PasswordChar = '*';
            textBox4.PasswordChar = '*';
        }

        private void button1_Click(object sender, EventArgs e)
        {


        }
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.]+\.[a-zA-Z]{2,}$";
            string invalidSymbols = @"[()<>[\]{};:!№#$^&*=\s]";
            if (Regex.IsMatch(email, invalidSymbols))
                return false;
            return Regex.IsMatch(email, pattern);
            //try
            //{
            //    var addr = new System.Net.Mail.MailAddress(email);
            //    return addr.Address == email;
            //}
            //catch
            //{
            //    return false;
            //}

        }
        private bool IsValidPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                return false;
            }
            string pattern = @"^[a-zA-Z0-9_+.%?'""#@!$-]{5,30}$";
            return Regex.IsMatch(password, pattern);
        }
        private void RegisterForm_Load(object sender, EventArgs e)
        {
            //int varification_code = new Random().Next(1000, 10000);
            //EmailSending.SendTo("ibragim.vagabzade@gmail.com", "varification_code.ToString()");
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
                textBox3.Focus();
            }
        }

        private void textBox3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                textBox4.Focus();
            }
        }

        private void textBox4_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                button1.PerformClick();
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            string email = textBox2.Text.Trim();
            string password = textBox3.Text;
            string password2 = textBox4.Text;
            var user = new User()
            {
                UserName = name,
                UserEmail = email,
                Password = password
            };
            if (IsRegistered)
            {
                MessageBox.Show("You are already registered");
                return;
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Username space is empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!IsValidEmail(email))
            {
                MessageBox.Show("Enter correct Email", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!IsValidPassword(password))
            {
                MessageBox.Show("Password's length should be more than 5 less than 30 or\n" +
                    "Disallowed symbols", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (AlreadyExists(service.GetAllUsers(), user))
            {
                MessageBox.Show("Email already taken", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (password != password2)
            {
                MessageBox.Show("Passwords don't match", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            int varification_code = new Random().Next(1000, 10000);
            EmailSending.SendTo(email, varification_code.ToString());
            EmailVerification form = new EmailVerification(user, varification_code.ToString(), false);
            form.Show();
            this.Close();
            //MessageBox.Show("Registered successfully");
            //IsRegistered = true;
            //button1.Enabled = false;
            //service.AddUser(user);
            //service.SaveChanges();
        }

        private void textBox1_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                textBox2.Focus();
            }
        }

        private void textBox2_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                textBox3.Focus();
            }
        }

        private void textBox3_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                textBox4.Focus();
            }

        }

        private void textBox4_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                button1.PerformClick();
            }
        }
    }
}
