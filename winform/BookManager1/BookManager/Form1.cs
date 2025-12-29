using BooManager;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookManager {
    public partial class Form1 : Form {
        public Form1() {
            InitializeComponent();
            label5.Text = DataManager.Books.Count.ToString();
            label6.Text = DataManager.Users.Count.ToString();
            label7.Text = DataManager.Books.Where((x) => x.isBorrowed).Count().ToString();
            label8.Text = DataManager.Books.Where((x) => {
                return x.isBorrowed && x.BorrowedAt.AddDays(7) < DateTime.Now;
            }).Count().ToString();

            dataGridView1.DataSource = DataManager.Books;
            dataGridView2.DataSource = DataManager.Users;
        }

        private void DataGridView1_Changed(object sender, EventArgs e) {
            // 안전 검사: CurrentRow 또는 DataBoundItem이 null일 수 있다.
            if (dataGridView1.CurrentRow == null) {
                textBox1.Text = "";
                textBox2.Text = "";
                return;
            }

            var book = dataGridView1.CurrentRow.DataBoundItem as Book;
            if (book == null) {
                textBox1.Text = "";
                textBox2.Text = "";
                return;
            }

            textBox1.Text = book.Isbn ?? ""; // ?? - 삼항식을 간단히 표현하는 연산자
            textBox2.Text = book.Name ?? "";
        }

        private void DataGridView2_Changed(object sender, EventArgs e) {
            // 안전 검사: CurrentRow와 DataBoundItem을 먼저 확인
            if (dataGridView2.CurrentRow == null) {
                textBox3.Text = "";
                return;
            }

            var user = dataGridView2.CurrentRow.DataBoundItem as User;
            if (user == null) {
                textBox3.Text = "";
                return;
            }

            textBox3.Text = user.Id.ToString();
        }

        private void button1_Click(object sender, EventArgs e) {
            if(textBox1.Text.Trim() == "") {
                MessageBox.Show("IDBN을 입력해 주세요!");
            } else if(textBox3.Text.Trim() == "") {
                MessageBox.Show("사용자 ID를 입력해 주세요!");
            } else {
                try {
                    Book book = DataManager.Books.Single((x) => x.Isbn == textBox1.Text.Trim());
                    if(book.isBorrowed) {
                        MessageBox.Show("이미 대여 중인 도서 입니다.");
                    } else {
                        User user = DataManager.Users.Single((x) => x.Id.ToString() == textBox3.Text.Trim());
                        book.UserId = user.Id;
                        book.UserName = user.Name;
                        book.isBorrowed = true;
                        book.BorrowedAt = DateTime.Now;

                        dataGridView1.DataSource = null;
                        dataGridView1.DataSource = DataManager.Books;
                        DataManager.Save();

                        MessageBox.Show("\"" + book.Name + "\"이/가 \"" + user.Name + "\"님께 대여되었습니다.");
                    }
                } catch(Exception exception) {
                    MessageBox.Show("존재하지 않는 도서 또는 사용자 입니다.");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e) {
            if(textBox1.Text.Trim() == "") {
                MessageBox.Show("Isbn을 입력해주세요");
            } else {
                try {
                    Book book = DataManager.Books.Single((x) => x.Isbn == textBox1.Text);
                    if(book.isBorrowed) {
                        User user = DataManager.Users.Single((x) => x.Id.ToString() == book.UserId.ToString());
                        book.UserId = 0;
                        book.UserName = "";
                        book.isBorrowed = false;
                        book.BorrowedAt = new DateTime();

                        dataGridView1.DataSource = null;
                        dataGridView1.DataSource = DataManager.Books;
                        DataManager.Save();

                        if(book.BorrowedAt.AddDays(7) > DateTime.Now) {
                            MessageBox.Show("\"" + book.Name + "\"이/가 연체 상태로 반납되었습니다.");
                        } else {
                            MessageBox.Show("\"" + book.Name + "\"이/가 반납되었습니다.");
                        }
                    } else {
                        MessageBox.Show("대여 상태가 아닙니다.");
                    }
                } catch(Exception exception) {
                    MessageBox.Show("존재하지 않는 도서 또는 사용자입니다.");
                }
            }
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e) {
            new Form2().ShowDialog();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = DataManager.Books;
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e) {
            new Form3().ShowDialog();
            dataGridView2.DataSource = null;
            dataGridView2.DataSource = DataManager.Users;
        }
    }
}
