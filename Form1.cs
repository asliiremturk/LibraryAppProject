using LibraryApp.Business;
using LibraryApp.Entities;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Xml.Linq;

namespace LibraryApp.UI
{
    public partial class Form1 : Form
    {
        List<Book> books = new List<Book>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnGetBooks_Click(object sender, EventArgs e)
        {
            BookListForm form = new BookListForm();
            form.Show();
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Lütfen kitap adı ve yazar alanlarını doldurun.");
                return;
            }

            Book newBook = new Book
            {
               
                Name = txtName.Text,
                Author = txtAuthor.Text
            };

            BookManager manager = new BookManager();
            manager.Add(newBook);

            books.Add(newBook);

            listBox1.Items.Add($"{newBook.Name} - {newBook.Author}");

            txtName.Clear();
            txtAuthor.Clear();
        }













        private void button1_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen silinecek kitabı seçin!");
                return;
            }

            Book selectedBook = books[listBox1.SelectedIndex];

            BookManager manager = new BookManager();
            manager.Delete(selectedBook);

            books.Remove(selectedBook);
            listBox1.Items.RemoveAt(listBox1.SelectedIndex);
        }

        private void btnBookList_Click(object sender, EventArgs e)
        {
            BookListForm form = new BookListForm();
            form.Show();
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            AboutForm form = new AboutForm();
            form.Show();
        }
    }
}

































































