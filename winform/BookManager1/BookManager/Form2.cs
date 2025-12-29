using BookManager;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BooManager {
    public partial class Form2 : Form {
        public Form2() {
            InitializeComponent();
            dataGridView1.DataSource = DataManager.Books;
        }

        private void button1_Click(object sender, EventArgs e) {
            try {
                if(DataManager.Books.Exists((x) => x.Isbn == textBox1.Text)) {
                    MessageBox.Show("이미 존재하는 도서 입니다.");
                } else {
                    Book book = new Book() {
                        Isbn = textBox1.Text,
                        Name = textBox2.Text,
                        Publisher = textBox3.Text,
                        Page = int.Parse(textBox4.Text)
                    };
                    DataManager.Books.Add(book);

                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = DataManager.Books;
                    DataManager.Save();
                }
            } catch { 
                
            }
        }

        private void button2_Click(object sender, EventArgs e) {
            try {
                Book book = DataManager.Books.Single((x) => x.Isbn == textBox1.Text);
                book.Name = textBox2.Text;
                book.Publisher = textBox3.Text;
                book.Page = int.Parse(textBox4.Text);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = DataManager.Books;
                DataManager.Save();

            } catch(Exception ex) {
                MessageBox.Show("존재하지 않는 도서 입니다.");
            }
        }

        private void button3_Click(object sender, EventArgs e) {
            try {
                Book book = DataManager.Books.Single((x) => x.Isbn != textBox1.Text);
                DataManager.Books.Remove(book);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = DataManager.Books;
                DataManager.Save();
            } catch(Exception exception) {
                MessageBox.Show("존재하지 않는 도서 입니다.");
            }
        }

        private void DataGridView1_CurrentCellChanged(object sender, EventArgs e) {
            // 빈 catch 제거, 안전하게 검사
            var row = dataGridView1.CurrentRow;
            if (row == null) return;
            if (row.IsNewRow) return; // AllowUserToAddRows=true인 경우 보호
            var book = row.DataBoundItem as Book;
            if (book == null) return;

            textBox1.Text = book.Isbn ?? "";
            textBox2.Text = book.Name ?? "";
            textBox3.Text = book.Publisher ?? "";
            textBox4.Text = book.Page.ToString();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
