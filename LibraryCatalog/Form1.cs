using LibraryCatalog.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace LibraryCatalog
{
    public partial class Form1 : Form
    {
        private List<Book> catalog = new List<Book>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string isbn = txtISBN.Text;
                string title = txtTitle.Text;
                string author = txtAuthor.Text;
                int year = int.Parse(txtYear.Text);
                int copies = int.Parse(txtCopies.Text);

                Book newBook = new Book(isbn, title, author, year, copies);
                catalog.Add(newBook);
                lstBooks.Items.Add(newBook);

                ClearFields();
            }
            catch
            {
                MessageBox.Show("Please enter valid values.");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex >= 0)
            {
                catalog.RemoveAt(lstBooks.SelectedIndex);
                lstBooks.Items.RemoveAt(lstBooks.SelectedIndex);
                txtDetails.Clear();
            }
        }

        private void lstBooks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex >= 0)
            {
                Book selectedBook = catalog[lstBooks.SelectedIndex];
                txtDetails.Text = selectedBook.GetDetails();
            }
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex >= 0)
            {
                Book selectedBook = catalog[lstBooks.SelectedIndex];
                selectedBook.BorrowCopy();
                txtDetails.Text = selectedBook.GetDetails();
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex >= 0)
            {
                Book selectedBook = catalog[lstBooks.SelectedIndex];
                selectedBook.ReturnCopy();
                txtDetails.Text = selectedBook.GetDetails();
            }
        }

        private void ClearFields()
        {
            txtISBN.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();
            txtYear.Clear();
            txtCopies.Clear();
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            string isbn = txtISBN.Text;
            string title = txtTitle.Text;
            string author = txtAuthor.Text;

            if (!int.TryParse(txtYear.Text, out int year))
            {
                MessageBox.Show("Year must be a number.");
                return;
            }
            if (!int.TryParse(txtCopies.Text, out int copies))
            {
                MessageBox.Show("Copies must be a number.");
                return;
            }

            Book newBook = new Book(isbn, title, author, year, copies);
            catalog.Add(newBook);
            lstBooks.Items.Add(newBook);

            ClearFields();
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnRemove_Click_1(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex >= 0)
            {
                catalog.RemoveAt(lstBooks.SelectedIndex);
                lstBooks.Items.RemoveAt(lstBooks.SelectedIndex);
                txtDetails.Clear();
            }
            else
            {
                MessageBox.Show("Please select a book to remove.");
            }
        }

        private void btnBorrow_Click_1(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex >= 0)
            {
                Book selectedBook = catalog[lstBooks.SelectedIndex];
                if (selectedBook != null)
                {
                    selectedBook.BorrowCopy();
                    txtDetails.Text = selectedBook.GetDetails();
                }
            }
            else
            {
                MessageBox.Show("Please select a book to borrow.");
            }
        }

        private void btnReturn_Click_1(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex >= 0)
            {
                Book selectedBook = catalog[lstBooks.SelectedIndex];
                if (selectedBook != null)
                {
                    selectedBook.ReturnCopy();
                    txtDetails.Text = selectedBook.GetDetails();
                }
            }
            else
            {
                MessageBox.Show("Please select a book to return.");
            }
        }

        private void txtISBN_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
