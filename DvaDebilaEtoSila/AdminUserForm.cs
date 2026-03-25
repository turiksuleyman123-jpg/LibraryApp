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
using System.Xml.Linq;

namespace DvaDebilaEtoSila
{
    public partial class AdminUserForm : Form
    {
        public AdminUserForm()
        {
            InitializeComponent();
        }

        private void AdminUserForm_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.DataSource = Service.User().GetAllUsers();
            dataGridView1.ReadOnly = true;
            dataGridView1.Columns["Password"].Visible = false;
            checkBox1.Checked = false;
            //foreach (DataGridViewRow row in dataGridView1.Rows)
            //{
            //    if (row.Cells["Password"].Value != null)
            //    {
            //        row.Cells["Password"].Tag = row.Cells["Password"].Value; // сохраняем оригинал
            //        row.Cells["Password"].Value = "********";
            //    }
            //}

        }

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = Service.User().GetAllUsers();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }

        private void textBox3_Enter(object sender, EventArgs e)
        {
            //dataGridView1.DataSource = new User[] { }; //{ GetById(Service.User().GetAllUsers(), int.Parse(textBox3.Text)) };
        }

        private void textBox3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (int.TryParse(textBox3.Text, out int userId))
                {

                    var user = Service.User()
                        .GetAllUsers()
                        .FirstOrDefault(u => u.Id == userId);

                    if (user != null)
                    {
                        dataGridView1.DataSource = new User[] { user };

                    }
                    else
                    {
                        MessageBox.Show("Пользователь не найден");
                        dataGridView1.DataSource = Service.User().GetAllUsers();

                    }
                }
                else
                {
                    MessageBox.Show("Введите корректный числовой ID пользователя");
                    dataGridView1.DataSource = Service.User().GetAllUsers();

                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if(!string.IsNullOrWhiteSpace(textBox1.Text) && !string.IsNullOrWhiteSpace(textBox2.Text))
            {
                DialogResult message = MessageBox.Show("Вы уверены что хотите добавить пользователя?", "quiz", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (message == DialogResult.Yes)
                {
                    User Alreadyexistinguser = Service.User().GetAllUsers().FirstOrDefault(u => u.UserEmail == textBox2.Text);
                    if (Alreadyexistinguser == null)
                    {
                        using (TextBoxForm form = new TextBoxForm("Введите пароль для пользователя"))
                        {
                            if (form.ShowDialog() == DialogResult.OK)
                            {
                                string password = form.stringtextbox;

                                var user = new User
                                {
                                    UserName = textBox1.Text,
                                    UserEmail = textBox2.Text,
                                    Password = password
                                };

                                Service.User().AddUser(user);
                                Service.User().SaveChanges();
                                MessageBox.Show($"You added User '{user.UserName}' succesfully");
                                //Application.Restart();
                            }
                            else
                            {
                                MessageBox.Show("error");
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Email already taken");
                    }
                }
            }
            else
            {
                MessageBox.Show("Заполните поля :)", "Error");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            string email = textBox2.Text;
            var user = Service.User().GetAllUsers()
        .FirstOrDefault(b => b.UserEmail == email && b.UserName == name);
            UserForm user_form = new UserForm(user);
            user_form.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            string email = textBox2.Text;
            List<User> answer = new List<User>();
            foreach (var user in Service.User().GetAllUsers())
            {
                if (name != "")
                    if (name != user.UserName)
                        continue;
                if (email != "")
                    if (email != user.UserEmail)
                        continue;
                    else
                    {
                        answer.Add(user);
                        break;
                    }
                answer.Add(user);
            }
            dataGridView1.DataSource = answer;
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                textBox2.Focus();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                //DataGridView row = dataGridView1.Rows[e.RowIndex];
                var row = (User)dataGridView1.Rows[e.RowIndex].DataBoundItem;

                string name = row.UserName;
                string email = row.UserEmail;
                //string janr = row.Cells["Janr"].Value.ToString();

                textBox1.Text = name;
                textBox2.Text = email;
            }
            //if (e.RowIndex < 0 || e.ColumnIndex < 0)
            //    return;

            //var cell = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex];
            //var column = dataGridView1.Columns[e.ColumnIndex];

            //if (column.Name == "Password")
            //{
            //    string currentValue = cell.Value?.ToString();
            //    string realPassword = cell.Tag?.ToString();

            //    if (currentValue == "********")
            //    {
            //        cell.Value = realPassword;
            //    }
            //    else
            //    {
            //        cell.Value = "********";
            //    }
            //}
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string email = textBox2.Text;
            string name = textBox1.Text;
            
                var user = Service.User().GetAllUsers().FirstOrDefault(u => u.UserEmail == email && u.UserName==name);
                if (user != null)
                {
                    user = Service.User().GetUserWithBooks(user.Id);
                    using (TextBoxForm form = new TextBoxForm("Введите пароль админа чтобы удалить пользователя"))
                    {
                        if (form.ShowDialog() == DialogResult.OK)
                        {
                            if (form.stringtextbox == "tural")
                            {
                                foreach (var book in user.Books)
                                {
                                    book.Count += 1;
                                }
                                var formsToClose = Application.OpenForms
                                        .OfType<UserForm>()
                                        .Where(f => f.user == user)
                                        .ToList();
                                foreach (var emptyForm in formsToClose)
                                {
                                    emptyForm.Close();
                                }
                                Service.User().RemoveUser(user);
                                Service.User().SaveChanges();
                                MessageBox.Show($"You removed User '{user.UserName}' succesfully");
                            }
                            else
                            {
                                MessageBox.Show("Неверный пароль");
                            }
                        }
                        else
                        {
                            MessageBox.Show("error");
                        }
                    }
                }
                else
                    MessageBox.Show("Пользователя с таким эмейлом или именем не существует");
            
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                using (TextBoxForm form = new TextBoxForm("Введите пароль админа чтобы удалить пользователя"))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        if (form.stringtextbox == "tural")
                        {
                            dataGridView1.Columns["Password"].Visible = true;
                        }
                        else
                        {
                            MessageBox.Show("Неверный пароль");
                        }
                    }
                    else
                    {
                        MessageBox.Show("error");
                    }
                }
            }
            else
            {
                dataGridView1.Columns["Password"].Visible = false;
            }
        }
    }
}
