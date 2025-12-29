using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.IO;
using System.Text;

namespace Yard_equipment_management_program
{
    public partial class Form1 : Form
    {

        public BindingList<ToolData> toolDatas { get; private set; }

        public class ToolData
        {
            public int Id { get; set; }
            public string CodeName { get; set; }
            public string ToolName { get; set; }
            public string CategoryName { get; set; }
            public string Status { get; set; }
            public DateTime CheckDate { get; set; }
        }


        public Form1()
        {
            InitializeComponent();

            toolDatas = new BindingList<ToolData>();
            dataGridView1.DataSource = toolDatas;
            // 헤더 제목 변경
            dataGridView1.Columns["Id"].HeaderText = "ID";
            dataGridView1.Columns["CodeName"].HeaderText = "코드";
            dataGridView1.Columns["ToolName"].HeaderText = "장비명";
            dataGridView1.Columns["CategoryName"].HeaderText = "분류";
            dataGridView1.Columns["Status"].HeaderText = "상태";
            dataGridView1.Columns["CheckDate"].HeaderText = "최종점검";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }


// CSV 저장 메서드
private void SaveToCsv(string filePath)
        {
            StringBuilder sb = new StringBuilder();

            // 1) 헤더 라인 만들기
            var headers = dataGridView1.Columns
                .Cast<DataGridViewColumn>()
                .Select(c => c.HeaderText);

            sb.AppendLine(string.Join(",", headers));

            // 2) 데이터 라인 만들기
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // 새 행(*) 제외
                if (row.IsNewRow) continue;

                var cells = row.Cells
                    .Cast<DataGridViewCell>()
                    .Select(c => c.Value != null ? c.Value.ToString() : "");

                sb.AppendLine(string.Join(",", cells));
            }

            // 3) CSV 파일 저장 (한글깨짐 방지 UTF-8 BOM)
            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
        }



        private void menuSaveButton(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV 파일 (*.csv)|*.csv";
                sfd.Title = "장비 목록 저장";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    SaveToCsv(sfd.FileName);
                    MessageBox.Show("CSV 저장 완료!", "완료", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                }
            }
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {

        }
    }
}
