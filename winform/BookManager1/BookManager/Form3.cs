using BookManager;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BooManager {
    public partial class Form3 : Form {
        public Form3() {
            InitializeComponent();
            dataGridView2.DataSource = DataManager.Users;

            // 버튼 설정
            button1.Click += (sender, e) => {
                // 추가 버튼
                try {
                    if(DataManager.Users.Exists((x) => x.Id == int.Parse(textBox1.Text))) {
                        MessageBox.Show("사용자 ID가 겹칩니다");
                    } else {
                        User user = new User() {
                            Id = int.Parse(textBox1.Text),
                            Name = textBox2.Text
                        };
                        DataManager.Users.Add(user);

                        dataGridView2.DataSource = null;
                        dataGridView2.DataSource = DataManager.Users;
                        DataManager.Save();
                    }
                } catch(Exception exception) {

                }
            };
        }

        private void button1_Click(object sender, EventArgs e) {
            // 추가 버튼
            try {
                if(DataManager.Users.Exists((x) => x.Id == int.Parse(textBox1.Text))) {
                    MessageBox.Show("사용자 ID가 겹칩니다");
                } else {
                    User user = new User() {
                        Id = int.Parse(textBox1.Text),
                        Name = textBox2.Text
                    };
                    DataManager.Users.Add(user);

                    dataGridView2.DataSource = null;
                    dataGridView2.DataSource = DataManager.Users;
                    DataManager.Save();
                }
            } catch(Exception exception) {

            }
        }

        private void button2_Click(object sender, EventArgs e) {
            // 수정 버튼
            try {
                User user = DataManager.Users.Single((x) => x.Id == int.Parse(textBox1.Text));
                user.Name = textBox2.Text;

                dataGridView2.DataSource = null;
                dataGridView2.DataSource = DataManager.Users;
            } catch(Exception exception) {
                MessageBox.Show("존재하지 않는 사용자입니다");
            }
        }

        private void button3_Click(object sender, EventArgs e) {
            // 삭제 버튼
            try {
                User user = DataManager.Users.Single((x) => x.Id == int.Parse(textBox1.Text));
                DataManager.Users.Remove(user);

                dataGridView2.DataSource = null;
                dataGridView2.DataSource = DataManager.Users;
                DataManager.Save();
            } catch(Exception exception) {
                MessageBox.Show("존재하지 않는 사용자입니다");
            }
        }

        private void DataGridView1_CurrentCellChanged(object sender, EventArgs e) {
            // 안정성 검사: CurrentRow 또는 DataBoundItem이 null일 수 있음
            if (dataGridView2.CurrentRow == null) {
                textBox1.Text = "";
                textBox2.Text = "";
                return;
            }

            var user = dataGridView2.CurrentRow.DataBoundItem as User;
            if (user == null) {
                textBox1.Text = "";
                textBox2.Text = "";
                return;
            }

            textBox1.Text = user.Id.ToString();
            textBox2.Text = user.Name ?? "";
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
