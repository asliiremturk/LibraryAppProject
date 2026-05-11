using LibraryApp.Business;
using LibraryApp.Entities;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
namespace LibraryApp.UI
{
    public partial class BookListForm : Form
    {
        public BookListForm()
        {
            InitializeComponent();
        }

        private void btnLoadBooks_Click(object sender, EventArgs e)
        {
            BookManager manager = new BookManager();

            List<Book> books = manager.GetAll();

            lstBooks.Items.Clear();

            foreach (Book book in books)
            {
                lstBooks.Items.Add($"{book.Name} - {book.Author}");
            }

        }

        private void lstBooks_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
