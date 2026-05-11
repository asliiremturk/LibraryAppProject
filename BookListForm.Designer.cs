namespace LibraryApp.UI
{
    partial class BookListForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnLoadBooks = new Button();
            lstBooks = new ListBox();
            SuspendLayout();
            // 
            // btnLoadBooks
            // 
            btnLoadBooks.Location = new Point(521, 63);
            btnLoadBooks.Name = "btnLoadBooks";
            btnLoadBooks.Size = new Size(150, 32);
            btnLoadBooks.TabIndex = 0;
            btnLoadBooks.Text = "Kitapları Göster";
            btnLoadBooks.UseVisualStyleBackColor = true;
            btnLoadBooks.Click += btnLoadBooks_Click;
            // 
            // lstBooks
            // 
            lstBooks.FormattingEnabled = true;
            lstBooks.ItemHeight = 20;
            lstBooks.Location = new Point(521, 110);
            lstBooks.Name = "lstBooks";
            lstBooks.Size = new Size(150, 104);
            lstBooks.TabIndex = 1;
            lstBooks.SelectedIndexChanged += lstBooks_SelectedIndexChanged;
            // 
            // BookListForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lstBooks);
            Controls.Add(btnLoadBooks);
            Name = "BookListForm";
            Text = "BookListForm";
            ResumeLayout(false);
        }

        #endregion

        private Button btnLoadBooks;
        private ListBox lstBooks;
    }
}