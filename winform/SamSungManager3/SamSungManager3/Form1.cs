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
        private static readonly HttpClient httpClient = new HttpClient();

        public Form1()
        {
            InitializeComponent();

            textBox1.KeyDown += textBox1_KeyDown;

            SetupDataGridView1();

            // 데이터 바인딩
            dataGridView1.DataSource = DataManager.Equipments;
            dataGridView2.DataSource = DataManager.Users;

            UpdateLabels();
        }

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

            // 초기 선택 해제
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
            {
                dataGridView1.DataSource = null;
            }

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

            if (string.IsNullOrWhiteSpace(question))
            {
                MessageBox.Show("질문을 입력해주세요.", "알림",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            button1.Enabled = false;
            richTextBox1.AppendText($"[질문] {question}\n\n[답변 대기 중...]\n\n");

            try
            {
                string answer = await AskOllamaAsync(question);
                richTextBox1.AppendText($"[답변] {answer}\n\n");
            }
            catch (Exception ex)
            {
                richTextBox1.AppendText($"[오류] {ex.Message}\n\n");
            }
            finally
            {
                button1.Enabled = true;
            }
        }

        private async Task<string> AskOllamaAsync(string question)
        {
            var requestObj = new
            {
                model = "gemma3:4b",
                messages = new[]
                {
                    new {
                        role = "user", content = question
                    }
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
            {
                dataGridView2.DataSource = null;
            }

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

                    // 이력 저장 코드 추가
                    HistoryService.AddHistory(
                        item.equipmentID,
                        "대여",
                        user.Id.ToString(),
                        $"{user.Name}님이 {item.equipmentName} 장비를 대여함"
                    );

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

            // ★ 추가: 사용자 ID 비었을 때 예외 방지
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

                    // 반납 전 BorrowedAt 저장
                    DateTime? borrowedAtBeforeReturn = item.BorrowedAt; // ★ 추가

                    item.renterId = 0;
                    item.renterName = "";
                    item.isBorrowed = false;
                    item.BorrowedAt = null; // ★ 추가

                    RefreshDataGridView1();
                    DataManager.Save();

                    HistoryService.AddHistory(
                    item.equipmentID,
                    "반납",
                    user.Id.ToString(),
                    $"{user.Name}님이 {item.equipmentName} 장비를 반납함"
            );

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

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                button1.PerformClick();
                textBox1.Clear();
            }
        }
    }
}
