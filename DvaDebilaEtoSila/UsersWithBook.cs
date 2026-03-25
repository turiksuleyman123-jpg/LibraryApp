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
    public partial class UsersWithBook : Form
    {
        private Book book;
        public UsersWithBook(Book book)
        {
            InitializeComponent();
            this.book = book;
        }

        private void UsersWithBook_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = book.Users;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.Columns["Password"].Visible = false;
        }
    }
}
