using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DvaDebilaEtoSila
{
    public partial class UserForm : Form
    {
        public User user { get; private set; }
        private List<Book> userbooks = new List<Book>();
        private BookService service = Service.Book();
        private ListBox suggestionBox = new ListBox();
        private TextBox activeTextBox = null;
        private bool AlreadyHas(List<Book> books, Book book)
        {
            foreach (Book i in books)
            {
                if (i.Name == book.Name && i.Author == book.Author && i.Janr == book.Janr) return true;
            }
            return false;
        }
        public UserForm(User user)
        {
            InitializeComponent();
            this.user = user;
        }

        private void UserForm_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.DataSource = Service.Book().GetAllBooks();
            dataGridView1.Columns["Id"].Visible = false;
            dataGridView1.Columns["Users"].Visible = false;

            user = Service.User().GetUserWithBooks(user.Id);
            foreach (var i in new string[]
            {"",
        "Роман", "Детектив", "Фэнтези", "Научная фантастика",
        "Приключения", "Ужасы", "Триллер", "Биография",
        "Исторический роман", "Психология", "Научно-популярная","Поэма","Романтика"
            })
                comboBox1.Items.Add(i);

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.SelectedIndex = 0;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView2.DataSource = user.Books;
            dataGridView2.Columns["Id"].Visible = false;
            dataGridView2.Columns["Users"].Visible = false;
            dataGridView2.Columns["Count"].Visible = false;
            dataGridView1.ReadOnly = true;
            dataGridView2.ReadOnly = true;

            suggestionBox.Visible = false;
            suggestionBox.Height = 80;
            suggestionBox.Click += SuggestionBox_Click;

            this.Controls.Add(suggestionBox);

            // Подключаем несколько TextBox

            suggestionBox.Visible = false;
            suggestionBox.Height = 80;
            //suggestionBox.Width = textBox1.Width;
            //suggestionBox.Location = new Point(textBox1.Left, textBox1.Bottom);
            suggestionBox.Click += SuggestionBox_Click;

            this.Controls.Add(suggestionBox);
            this.Controls.SetChildIndex(suggestionBox, 0);

            AttachAutoComplete(textBox1);
            AttachAutoComplete(textBox2);

            textBox1.KeyUp += textBox1_KeyUp;
            textBox1.LostFocus += (s, ev) => suggestionBox.Visible = false;

            //textBox1.AutoCompleteMode = AutoCompleteMode.Suggest;
            //textBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;

            //textBox2.AutoCompleteMode = AutoCompleteMode.Suggest;
            //textBox2.AutoCompleteSource = AutoCompleteSource.CustomSource;

            ////comboBox1.DropDownStyle = ComboBoxStyle.DropDown;
            ////comboBox1.AutoCompleteMode = AutoCompleteMode.Suggest;
            ////comboBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;

            //AutoComplete();
        }
        private void AttachAutoComplete(TextBox textBox)
        {
            textBox.KeyUp += textBox_KeyUp;
            textBox.LostFocus += (s, e) => { if (!suggestionBox.Focused) suggestionBox.Visible = false; };
            textBox.GotFocus += (s, e) => activeTextBox = textBox;
        }

        private void textBox_KeyUp(object? sender, KeyEventArgs e)
        {
            if (activeTextBox == null) return;

            string input = activeTextBox.Text.Trim().ToLower();
            if (input.Length < 1)
            {
                suggestionBox.Visible = false;
                return;
            }

            List<string> suggestions;

            
                if (activeTextBox == textBox1)
                {
                    suggestions =  service.GetAllBooks()
                        .Where(b => b.Name.ToLower().Contains(input))
                        .Select(b => b.Name)
                        .Distinct()
                        .Take(5)
                        .ToList();
                }
                else if (activeTextBox == textBox2)
                {
                    suggestions = service.GetAllBooks()
                        .Where(b => b.Author.ToLower().Contains(input))
                        .Select(b => b.Author)
                        .Distinct()
                        .Take(5)
                        .ToList();
                }
                else
                {
                    suggestions = new List<string>();
                }
            

            if (suggestions.Any())
            {
                suggestionBox.Items.Clear();
                suggestionBox.Items.AddRange(suggestions.ToArray());
                suggestionBox.Width = activeTextBox.Width;
                suggestionBox.Location = new Point(activeTextBox.Left, activeTextBox.Bottom);
                suggestionBox.Visible = true;
            }
            else
            {
                suggestionBox.Visible = false;
            }

            // Enter — применить
            if (e.KeyCode == Keys.Enter && suggestionBox.Visible && suggestionBox.SelectedItem != null)
            {
                activeTextBox.Text = suggestionBox.SelectedItem.ToString();
                suggestionBox.Visible = false;
                activeTextBox.SelectionStart = activeTextBox.Text.Length;
            }
            else if (e.KeyCode == Keys.Down && suggestionBox.Visible)
            {
                suggestionBox.SelectedIndex = 0;
                suggestionBox.Focus();
            }
        }

        private void SuggestionBox_Click(object? sender, EventArgs e)
        {
            if (suggestionBox.SelectedItem != null && activeTextBox != null)
            {
                activeTextBox.Text = suggestionBox.SelectedItem.ToString();
                suggestionBox.Visible = false;
                activeTextBox.Focus();
                activeTextBox.SelectionStart = activeTextBox.Text.Length;
            }
        }

        private void AutoComplete()
        {

            //var names = context.Books.Select(b => b.Name).ToList();
            var names = Service.Book().GetAllBooks().Select(b => b.Name).ToList();
            var authors = Service.Book().GetAllBooks().Select(b => b.Author).ToList();
            var janrs = Service.Book().GetAllBooks().Select(b => b.Janr).ToList();

            AutoCompleteStringCollection collection = new AutoCompleteStringCollection();
            collection.AddRange(names.ToArray());

            AutoCompleteStringCollection authorCollection = new AutoCompleteStringCollection();
            authorCollection.AddRange(names.ToArray());

            //var autoComplete = new AutoCompleteStringCollection();
            //autoComplete.AddRange(janrs.ToArray());

            textBox1.AutoCompleteCustomSource = collection;
            textBox2.AutoCompleteCustomSource = authorCollection;

            //comboBox1.AutoCompleteCustomSource = autoComplete;
            //comboBox1.Items.AddRange(janrs.ToArray());



        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            string author = textBox2.Text;
            string janr = comboBox1.Text;
            var newbook = Service.Book().GetAllBooks()
        .FirstOrDefault(b => b.Name == name && b.Author == author && b.Janr == janr);
            //newbook.Count = 1;
            if (newbook != null)
            {
                if (!AlreadyHas(Service.User().GetUserWithBooks(user.Id).Books, newbook))
                {
                    if (newbook.Count > 0)
                    {
                        newbook.Count -= 1;
                        user.Books.Add(newbook);

                        //Service.User().UpdateUser(user);

                        Service.User().SaveChanges();
                        user = Service.User().GetUserWithBooks(user.Id);

                        dataGridView2.DataSource = null;
                        dataGridView2.DataSource = user.Books;
                        dataGridView2.Columns["Id"].Visible = false;
                        dataGridView2.Columns["Users"].Visible = false;
                        dataGridView2.Columns["Count"].Visible = false;
                    }
                    else { MessageBox.Show("Экземпляров данных книг не осталось в асортименте"); }
                }
                else
                {
                    MessageBox.Show("Вы уже брали эту книгу");
                }
            }
            else
            {
                MessageBox.Show("Данной книги нет в нашем списке");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = Service.Book().GetAllBooks();
            dataGridView1.Columns["Id"].Visible = false;
            dataGridView1.Columns["Users"].Visible = false;
            user = Service.User().GetUserWithBooks(user.Id);
            dataGridView2.DataSource = null;
            dataGridView2.DataSource = user.Books;
            dataGridView2.Columns["Id"].Visible = false;
            dataGridView2.Columns["Users"].Visible = false;
            dataGridView2.Columns["Count"].Visible = false;
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                //DataGridView row = dataGridView1.Rows[e.RowIndex];
                Book row = (Book)dataGridView2.Rows[e.RowIndex].DataBoundItem;

                string name = row.Name;
                string author = row.Author;
                string janr = row.Janr;
                //string janr = row.Cells["Janr"].Value.ToString();

                textBox1.Text = name;
                textBox2.Text = author;
                comboBox1.Text = janr;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                //DataGridView row = dataGridView1.Rows[e.RowIndex];
                Book row = (Book)dataGridView1.Rows[e.RowIndex].DataBoundItem;

                string name = row.Name;
                string author = row.Author;
                string janr = row.Janr;
                //string janr = row.Cells["Janr"].Value.ToString();

                textBox1.Text = name;
                textBox2.Text = author;
                comboBox1.Text = janr;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            string author = textBox2.Text;
            string janr = comboBox1.Text;
            var newbook = user.Books
        .FirstOrDefault(b => b.Name == name && b.Author == author && b.Janr == janr);
            //newbook.Count = 1;
            if (newbook != null)
            {
                DialogResult messageResult = MessageBox.Show("Вы уверены, что хотите вернуть книгу?", "Вопрос", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (messageResult == DialogResult.Yes)
                {

                    newbook.Count++;
                    user.Books.Remove(newbook);

                    //Service.User().UpdateUser(user);

                    Service.User().SaveChanges();
                    user = Service.User().GetUserWithBooks(user.Id);
                }
                else
                {
                    return;
                }

                dataGridView2.DataSource = null;
                dataGridView2.DataSource = user.Books;
                dataGridView2.Columns["Id"].Visible = false;
                dataGridView2.Columns["Users"].Visible = false;
                dataGridView2.Columns["Count"].Visible = false;

            }
            else
            {
                MessageBox.Show("Данной книги u vas netu");
            }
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
                comboBox1.Focus();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            string author = textBox2.Text;
            string janr = comboBox1.Text;
            List<Book> answer = new List<Book>();
            foreach (Book book in Service.Book().GetAllBooks())
            {
                if (name != "")
                    if (name != book.Name)
                        continue;
                if (author != "")
                    if (author != book.Author)
                        continue;
                if (janr != "")
                    if (janr != book.Janr)
                        continue;
                answer.Add(book);
            }
            dataGridView1.DataSource = answer;
        }

        private void textBox1_KeyUp(object sender, KeyEventArgs e)
        {
            //string input = textBox1.Text.Trim().ToLower();

            //if (input.Length < 1)
            //{
            //    suggestionBox.Visible = false;
            //    return;
            //}

            //using (var db = new LibraryDbContext())
            //{
            //    var suggestions =  db.Books
            //        .Where(b => b.Name.ToLower().Contains(input))
            //        .Select(b => b.Name)
            //        .Distinct()
            //        .Take(5);

            //    if (suggestions.Any())
            //    {
            //        suggestionBox.Items.Clear();
            //        suggestionBox.Items.AddRange(suggestions.ToArray());
            //        suggestionBox.Visible = true;
            //    }
            //    else
            //    {
            //        suggestionBox.Visible = false;
            //    }
            //}

            //if (e.KeyCode == Keys.Enter && suggestionBox.Visible && suggestionBox.SelectedItem != null)
            //{
            //    textBox1.Text = suggestionBox.SelectedItem.ToString();
            //    suggestionBox.Visible = false;
            //    textBox1.SelectionStart = textBox1.Text.Length;
            //}
            //else if (e.KeyCode == Keys.Down && suggestionBox.Visible)
            //{
            //    suggestionBox.SelectedIndex = 0;
            //    suggestionBox.Focus();
            //}

        }
    }
}
