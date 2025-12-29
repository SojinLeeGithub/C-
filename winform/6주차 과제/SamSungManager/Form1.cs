using System;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SamSungManager
{
    public partial class Form1 : Form
    {
        private BindingSource equipmentBindingSource = new BindingSource();
        private static readonly HttpClient httpClient = new HttpClient();

        // ★ placeholder 문구
        private readonly string placeholder = "질문을 입력해주세요";

        public Form1()
        {
            InitializeComponent();

            textBox1.KeyDown += textBox1_KeyDown;

            // ★ Placeholder 이벤트
            textBox1.GotFocus += TextBox1_GotFocus;
            textBox1.LostFocus += TextBox1_LostFocus;

            // ★ Load에서 placeholder 적용 (중요)
            this.Load += (s, e) => ApplyPlaceholder();

            SetupDataGridView1();

            dataGridView1.DataSource = DataManager.Equipments;
            dataGridView2.DataSource = DataManager.Users;

            UpdateLabels();
        }

        // ============================
        //   Placeholder 기능
        // ============================

        private void ApplyPlaceholder()
        {
            // ★ 텍스트박스가 포커스 있을 때는 placeholder 넣지 않음
            if (textBox1.Focused) return;

            textBox1.Text = placeholder;
            textBox1.ForeColor = System.Drawing.Color.Gray;
        }

        private void TextBox1_GotFocus(object sender, EventArgs e)
        {
            if (textBox1.Text == placeholder)
            {
                textBox1.Text = "";
                textBox1.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void TextBox1_LostFocus(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
                ApplyPlaceholder();
        }

        // ============================

        private void SetupDataGridView1()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "equipmentID",
                HeaderText = "장비ID",
                DataPropertyName = "equipmentID",
                ReadOnly = true
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "equipmentName",
                HeaderText = "장비이름",
                DataPropertyName = "equipmentName",
                ReadOnly = true
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "equipmentCategory",
                HeaderText = "장비분류",
                DataPropertyName = "equipmentCategory",
                ReadOnly = true
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "equipmentStatus",
                HeaderText = "장비상태",
                DataPropertyName = "equipmentStatus",
                ReadOnly = true
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "renterId",
                HeaderText = "대여자ID",
                DataPropertyName = "renterId",
                ReadOnly = true
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "renterName",
                HeaderText = "이름",
                DataPropertyName = "renterName",
                ReadOnly = true
            });
            dataGridView1.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "isBorrowed",
                HeaderText = "대여여부",
                DataPropertyName = "isBorrowed",
                ReadOnly = true
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "BorrowedAt",
                HeaderText = "대여일자",
                DataPropertyName = "BorrowedAt",
                ReadOnly = true
            });

            dataGridView1.ClearSelection();
        }

        private void RefreshDataGridView1()
        {
            if (dataGridView1.InvokeRequired)
            {
                dataGridView1.Invoke(new Action(RefreshDataGridView1));
                return;
            }

            if (dataGridView1.DataSource != null)
                dataGridView1.DataSource = null;

            dataGridView1.DataSource = DataManager.Equipments;
            dataGridView1.ClearSelection();
        }

        private void UpdateLabels()
        {
            label5.Text = DataManager.Equipments.Count.ToString();
            label6.Text = DataManager.Users.Count.ToString();
            label7.Text = DataManager.Equipments.Count(x => x.isBorrowed).ToString();
            label8.Text = DataManager.Equipments.Count(x =>
                x.isBorrowed && x.BorrowedAt?.AddDays(7) < DateTime.Now
            ).ToString();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            string question = textBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(question) || question == placeholder)
            {
                MessageBox.Show("질문을 입력해주세요.", "알림",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            button1.Enabled = false;
            richTextBox1.AppendText($"[질문] {question}\n\n[답변 대기 중...]\n\n");

            richTextBox1.SelectionStart = richTextBox1.Text.Length;
            richTextBox1.ScrollToCaret();

            try
            {
                string answer = await AskOllamaAsync(question);
                richTextBox1.AppendText($"[답변] {answer}\n\n");

                richTextBox1.SelectionStart = richTextBox1.Text.Length;
                richTextBox1.ScrollToCaret();
            }
            catch (Exception ex)
            {
                richTextBox1.AppendText($"[오류] {ex.Message}\n\n");

                richTextBox1.SelectionStart = richTextBox1.Text.Length;
                richTextBox1.ScrollToCaret();
            }
            finally
            {
                button1.Enabled = true;
            }

            // ★ 전송 후 placeholder 복원 대신 포커스를 다른 데로 옮김
            this.ActiveControl = label5;
        }

        private async Task<string> AskOllamaAsync(string question)
        {
            var requestObj = new
            {
                model = "gemma3:4b",
                messages = new[]
                {
                    new {role = "user", content = question},
                    new {role = "system", content= "너는 삼성중공업 장비 관리자이다. 관리자로서 전문가스럽게 답변하시오." }
                },
                stream = false
            };

            string url = "http://localhost:11434/api/chat";
            string json = JsonSerializer.Serialize(requestObj);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();

            string responseJson = await response.Content.ReadAsStringAsync();

            var doc = JsonDocument.Parse(responseJson);
            var root = doc.RootElement;

            if (root.TryGetProperty("message", out JsonElement messageElement) &&
               messageElement.TryGetProperty("content", out JsonElement contentElement))
            {
                return contentElement.GetString();
            }
            else
            {
                return "응답 형식이 예상과 다릅니다.\n" + responseJson;
            }
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            new Form2().ShowDialog();

            RefreshDataGridView1();
            UpdateLabels();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            new Form3().ShowDialog();

            if (dataGridView2.DataSource != null)
                dataGridView2.DataSource = null;

            dataGridView2.DataSource = DataManager.Users;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("장비 ID를 입력해주세요");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("사용자 ID를 입력해주세요");
                return;
            }

            try
            {
                Equipments item = DataManager.Equipments.Single(x => x.equipmentID == txtEquipId.Text);

                if (item.isBorrowed)
                {
                    MessageBox.Show("이미 대여 중인 장비입니다.");
                }
                else
                {
                    User user = DataManager.Users.Single(x => x.Id.ToString() == txtUserId.Text);

                    item.renterId = user.Id;
                    item.renterName = user.Name;
                    item.isBorrowed = true;
                    item.BorrowedAt = DateTime.Now;

                    RefreshDataGridView1();
                    DataManager.Save();

                    MessageBox.Show($"\"{item.equipmentName}\" 장비가 \"{user.Name}\"님께 대여되었습니다.");
                }
            }
            catch (Exception)
            {
                MessageBox.Show("존재하지 않는 장비 또는 사용자입니다.");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("장비 ID를 입력해주세요");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("사용자 ID를 입력해주세요");
                return;
            }

            try
            {
                Equipments item = DataManager.Equipments.Single(x => x.equipmentID == txtEquipId.Text);

                if (!item.isBorrowed)
                {
                    MessageBox.Show("대여 상태가 아닙니다.");
                }
                else
                {
                    User user = DataManager.Users.Single(x => x.Id.ToString() == txtUserId.Text);

                    DateTime? borrowedAtBeforeReturn = item.BorrowedAt;

                    item.renterId = 0;
                    item.renterName = "";
                    item.isBorrowed = false;
                    item.BorrowedAt = null;

                    RefreshDataGridView1();
                    DataManager.Save();

                    if (borrowedAtBeforeReturn.HasValue &&
                        borrowedAtBeforeReturn.Value.AddDays(7) < DateTime.Now)
                    {
                        MessageBox.Show("\"" + item.equipmentName + "\"이/가 연체 상태로 반납되었습니다.");
                    }
                    else
                    {
                        MessageBox.Show("\"" + item.equipmentName + "\"이/가 반납되었습니다.");
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("존재하지 않는 장비 또는 사용자입니다.");
            }
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "프로그램을 종료하시겠습니까?",
                "종료",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                Application.Exit();
        }

        // =======================================================
        // ★ 여기만 수정됨: 엔터 누르면 textbox 내용 삭제
        // =======================================================

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                button1.PerformClick();   // 질문 전송

                textBox1.Text = "";       // ★ 엔터 후 입력창 비우기

                this.ActiveControl = label5;  // 포커스 이동 → placeholder 자동 복원
            }
        }
    }
}
