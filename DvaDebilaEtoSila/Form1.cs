using System;

namespace DvaDebilaEtoSila
{
    public partial class Form1 : Form
    {
        private BookService service = Service.Book();
        private ListBox suggestionBox = new ListBox();
        private TextBox activeTextBox = null;
        private List<Book> Sravni(List<Book> collection, int option, int x)
        {
            List<Book> answer = new List<Book>();
            switch (option)
            {
                case 0:
                    foreach (var i in collection)
                    {
                        if (i.Count > x)
                            answer.Add(i);

                    }
                    return answer;
                case 1:
                    foreach (var i in collection)
                    {
                        if (i.Count == x)
                            answer.Add(i);

                    }

                    return answer;
                case 2:
                    foreach (var i in collection)
                    {
                        if (i.Count < x)
                            answer.Add(i);

                    }
                    return answer;
            }
            throw new Exception("Не выбран метод сравнения");
        }
        private Book? AlreadyExists(List<Book> books, Book book)
        {
            foreach (Book i in books)
            {
                if (i.Name == book.Name && i.Janr == book.Janr && i.Author == book.Author)
                {
                    return i;
                }
            }
            return null;
        }
        public Form1()
        {

            //  this.service = _service;
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            foreach (var i in new string[]
            {"",
        "Роман", "Детектив", "Фэнтези", "Научная фантастика",
        "Приключения", "Ужасы", "Триллер", "Биография",
        "Исторический роман", "Психология", "Научно-популярная", "Поэма","Романтика"
            })
                comboBox1.Items.Add(i);

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.SelectedIndex = 0;
            dataGridView1.DataSource = service.GetAllBooks();
            dataGridView1.ReadOnly = true;

            suggestionBox.Visible = false;
            suggestionBox.Height = 80;
            //suggestionBox.Width = textBox1.Width;
            //suggestionBox.Location = new Point(textBox1.Left, textBox1.Bottom);
            suggestionBox.Click += SuggestionBox_Click;
            suggestionBox.PreviewKeyDown += suggestionBox_PreviewKeyDown;


            this.Controls.Add(suggestionBox);
            this.Controls.SetChildIndex(suggestionBox, 0);

            AttachAutoComplete(textBox1);
            AttachAutoComplete(textBox2);

            //textBox1.AutoCompleteMode = AutoCompleteMode.Suggest;
            //textBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;

            //textBox2.AutoCompleteMode = AutoCompleteMode.Suggest;
            //textBox2.AutoCompleteSource = AutoCompleteSource.CustomSource;

            ////comboBox1.DropDownStyle = ComboBoxStyle.DropDown;
            ////comboBox1.AutoCompleteMode = AutoCompleteMode.Suggest;
            ////comboBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;

            //LoadAutoComplete();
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
                suggestions = service.GetAllBooks()
                    .Where(b => b.Name.ToLower().Contains(input))
                    .Select(b => b.Name)
                    .Distinct().Take(5)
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
        private void suggestionBox_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && suggestionBox.SelectedItem != null)
            {
                activeTextBox.Text = suggestionBox.SelectedItem.ToString();
                suggestionBox.Visible = false;
                activeTextBox.Focus();
                activeTextBox.SelectionStart = activeTextBox.Text.Length;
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

        private void LoadAutoComplete()
        {
                var names = Service.Book().GetAllBooks().Select(b => b.Name).ToList();
                var authors = Service.Book().GetAllBooks().Select(b => b.Author).ToList();
                var janrs = Service.Book().GetAllBooks().Select(b => b.Janr).ToList();

                AutoCompleteStringCollection collection = new AutoCompleteStringCollection();
                collection.AddRange(names.ToArray());

                AutoCompleteStringCollection authorCollection = new AutoCompleteStringCollection();
                authorCollection.AddRange(authors.ToArray());

                //var autoComplete = new AutoCompleteStringCollection();
                //autoComplete.AddRange(janrs.ToArray());


                textBox1.AutoCompleteCustomSource = collection;
                textBox2.AutoCompleteCustomSource = authorCollection;
                //comboBox1.AutoCompleteCustomSource = autoComplete;
                //comboBox1.Items.AddRange(janrs.ToArray());
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string name = textBox1.Text;
                string author = textBox2.Text;
                string janr = (string)comboBox1.SelectedItem;
                int count = int.Parse(textBox3.Text);
                foreach (var i in new string[] { name, author, janr })
                {
                    if (i == "" || i == null)
                        throw new Exception("Некоторые данные пустые");
                }
                var book = new Book
                {
                    Name = name,
                    Author = author,
                    Janr = janr,
                    Count = count
                };


                DialogResult messageResult = MessageBox.Show("Вы уверены что хотите добавить эти книги?", "quiz", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (messageResult == DialogResult.Yes)
                {
                    var ae = AlreadyExists(service.GetAllBooks(), book);
                    if (ae != null)
                    {
                        ae.Count += book.Count;
                    }
                    else
                        service.AddBook(book);
                    service.SaveChanges();
                    dataGridView1.DataSource = service.GetAllBooks();
                    MessageBox.Show("Книги добавлены");
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string name = textBox1.Text;
                string author = textBox2.Text;
                string janr = comboBox1.Text;
                int count = int.Parse(textBox3.Text);
                foreach (var i in new string[] { name, author, janr })
                {
                    if (i == "" || i == null)
                        throw new Exception("Некоторые данные пустые");
                }
                var book = new Book
                {
                    Name = name,
                    Author = author,
                    Janr = janr,
                    Count = count
                };


                DialogResult messageResult = MessageBox.Show("Вы уверены что хотите выбросить эти книги?", "quiz", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (messageResult == DialogResult.Yes)
                {
                    var ae = AlreadyExists(service.GetAllBooks(), book);
                    if (ae != null)
                    {
                        int x = ae.Count, y = book.Count;
                        if (x >= y)
                            ae.Count -= book.Count;
                        else
                        {
                            DialogResult answerToDeleteAll = MessageBox.Show("У нас нет столько книг\nХотите удалить все книги?", "quiz", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                            if (answerToDeleteAll == DialogResult.Yes)
                            {
                                ae.Count = 0;
                            }

                        }
                    }
                    else
                        MessageBox.Show("Данные книги в нашей библиотеке отсутствуют");
                    service.SaveChanges();
                    dataGridView1.DataSource = service.GetAllBooks();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                //DataGridView row = dataGridView1.Rows[e.RowIndex];
                Book row = (Book)dataGridView1.Rows[e.RowIndex].DataBoundItem;
                if (e.ColumnIndex != 5)
                {
                    string name = row.Name;
                    string author = row.Author;
                    string janr = row.Janr;
                    //string janr = row.Cells["Janr"].Value.ToString();

                    textBox1.Text = name;
                    textBox2.Text = author;
                    comboBox1.Text = janr;
                }
                else
                {
                    Form usersWithBooks = new UsersWithBook(row);
                    usersWithBooks.Show();
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var filtredBooks = service.GetAllBooks();
            if (textBox3.Text != "")
            {
                try
                {
                    int count = int.Parse(textBox3.Text);
                    DialogResult countAlso = MessageBox.Show("Вы хотите учесть количество в поиске?", "quiz", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                    if (countAlso == DialogResult.Yes)
                    {
                        MyMessageBox sravnenie = new MyMessageBox($"Отлично вы ищите книги количество которых ______ {count}", "больше", "равно", "меньше");
                        sravnenie.ShowDialog();
                        filtredBooks = Sravni(service.GetAllBooks(), sravnenie.option, count);
                    }
                }
                catch
                {
                    MessageBox.Show("В поле количество введено не целое число исправьте или опустошите ячейку");
                }
            }
            string name = textBox1.Text;
            string author = textBox2.Text;
            string janr = comboBox1.Text;
            List<Book> answer = new List<Book>();
            foreach (Book book in filtredBooks)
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

        private void button4_Click(object sender, EventArgs e)
        {
            AdminUserForm adminUserForm = new AdminUserForm();
            adminUserForm.Show();
            this.Close();
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // блокируем ввод
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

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

        private void comboBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                textBox3.Focus();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string input = textBox1.Text;
            //if (input.Length < 2) return;

            //using(var context = new LibraryDbContext())
            //{
            //    var suggestions = context.Books
            //        .Where(b => b.Name.ToLower().Contains(input.ToLower()))
            //        .Select(b => b.Name)
            //        .Take(10)
            //        .ToList();

            //    var autoComplete = new AutoCompleteStringCollection();
            //    autoComplete.AddRange(suggestions.ToArray());

            //    textBox1.AutoCompleteCustomSource = autoComplete;
            //    textBox1.AutoCompleteMode = AutoCompleteMode.Suggest;
            //    textBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;
            }
        }
    }

