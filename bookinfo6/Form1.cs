using System;
using System.Windows.Forms;

namespace bookinfo6
{
    public partial class Form1 : Form
    {
        private Book book;

        public Form1()
        {
            InitializeComponent();
            book = new Book();
        }

        private void buttonShowInfo_Click(object sender, EventArgs e)
        {
            book.title = textBoxTitle.Text;
            book.author = textBoxAuthor.Text;
            book.year = (int)numericUpDownYear.Value;

            listBoxBook.Items.Clear();
            listBoxBook.Items.Add(book.DisplayInfo());
            listBoxBook.Items.Add("");
            listBoxBook.Items.Add($"Название: {book.title}");
            listBoxBook.Items.Add($"Автор: {book.author}");
            listBoxBook.Items.Add($"Год: {book.year}");
        }

        public class Book
        {
            public string title = "Неизвестно";
            public string author;
            public int year;

            public string DisplayInfo()
            {
                return $"Название: {title}, Автор: {author}, Год: {year}";
            }
        }
    }
}