namespace LibraryApp.UI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnGetBooks = new Button();
            listBox1 = new ListBox();
            txtName = new TextBox();
            txtAuthor = new TextBox();
            btnAddBook = new Button();
            btnDelete = new Button();
            btnBookList = new Button();
            btnAbout = new Button();
            SuspendLayout();
            // 
            // btnGetBooks
            // 
            btnGetBooks.Location = new Point(616, 133);
            btnGetBooks.Name = "btnGetBooks";
            btnGetBooks.Size = new Size(128, 29);
            btnGetBooks.TabIndex = 0;
            btnGetBooks.Text = "Kitapları Getir";
            btnGetBooks.UseVisualStyleBackColor = true;
            btnGetBooks.Click += btnGetBooks_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 20;
            listBox1.Location = new Point(594, 183);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(150, 104);
            listBox1.TabIndex = 1;
            // 
            // txtName
            // 
            txtName.Location = new Point(403, 135);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 2;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(403, 205);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(125, 27);
            txtAuthor.TabIndex = 3;
            // 
            // btnAddBook
            // 
            btnAddBook.Location = new Point(424, 258);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(94, 29);
            btnAddBook.TabIndex = 4;
            btnAddBook.Text = "Ekle";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(424, 309);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Sil";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += button1_Click;
            // 
            // btnBookList
            // 
            btnBookList.Location = new Point(245, 243);
            btnBookList.Name = "btnBookList";
            btnBookList.Size = new Size(112, 44);
            btnBookList.TabIndex = 6;
            btnBookList.Text = "Kitap Listesi";
            btnBookList.UseVisualStyleBackColor = true;
            btnBookList.Click += btnBookList_Click;
            // 
            // btnAbout
            // 
            btnAbout.Location = new Point(263, 309);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(94, 29);
            btnAbout.TabIndex = 7;
            btnAbout.Text = "Hakkında";
            btnAbout.UseVisualStyleBackColor = true;
            btnAbout.Click += btnAbout_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAbout);
            Controls.Add(btnBookList);
            Controls.Add(btnDelete);
            Controls.Add(btnAddBook);
            Controls.Add(txtAuthor);
            Controls.Add(txtName);
            Controls.Add(listBox1);
            Controls.Add(btnGetBooks);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGetBooks;
        private ListBox listBox1;
        private TextBox txtName;
        private TextBox txtAuthor;
        private Button btnAddBook;
        private Button btnDelete;
        private Button btnBookList;
        private Button btnAbout;
    }
}
