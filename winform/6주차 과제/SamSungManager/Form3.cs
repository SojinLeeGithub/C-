using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SamSungManager
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();

            dataGridView2.DataSource = DataManager.Users;
            dataGridView2.CurrentCellChanged += DataGridView1_CurrentCellChanged;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (DataManager.Users.Exists((x) => x.Id == int.Parse(textBox1.Text)))
                {
                    MessageBox.Show("대여자 ID가 겹칩니다.");
                }
                else
                {
                    User user = new User()
                    {
                        Id = int.Parse(textBox1.Text),
                        Name = textBox2.Text
                    };
                    DataManager.Users.Add(user);

                    dataGridView2.DataSource = null;
                    dataGridView2.DataSource = DataManager.Users;
                    DataManager.Save();

                    dataGridView2.CurrentCell = null;
                }
            }
            catch (Exception exception)
            {

            }
            ClearInputFields();
            dataGridView2.ClearSelection();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                User user = DataManager.Users.Single((x) => x.Id == int.Parse(textBox1.Text));
                user.Name = textBox2.Text;

                dataGridView2.DataSource = null;
                dataGridView2.DataSource = DataManager.Users;
                DataManager.Save();

                dataGridView2.CurrentCell = null;
            }
            catch (Exception exception)
            {
                MessageBox.Show("존재하지 않는 대여자입니다.");
            }
            ClearInputFields();
            dataGridView2.ClearSelection();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                User user = DataManager.Users.Single((x) => x.Id == int.Parse(textBox1.Text));
                DataManager.Users.Remove(user);

                dataGridView2.DataSource = null;
                dataGridView2.DataSource = DataManager.Users;
                DataManager.Save();

                dataGridView2.CurrentCell = null;
            }
            catch (Exception exception)
            {
                
            }
            ClearInputFields();
            dataGridView2.ClearSelection();
        }

        private void DataGridView1_CurrentCellChanged(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView2.CurrentRow == null) return;

                var user = dataGridView2.CurrentRow.DataBoundItem as User;
                if (user == null) return;

                textBox1.Text = user.Id.ToString();
                textBox2.Text = user.Name;
            }
            catch
            {
                // 필요하면 예외 처리
            }
        }
        private void Form3_Load(object sender, EventArgs e)
        {
            dataGridView2.ClearSelection(); // 사용자 목록 선택 제거
            ClearInputFields();             // 입력칸 초기화
        }

        private void ClearInputFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox1.Focus();
        }
    }
}
