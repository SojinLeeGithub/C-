using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ThirdFormApplication
{
    public partial class NewEquipmentForm : Form
    {
        public NewEquipmentForm()
        {
            InitializeComponent();
            InitComboBox();
            LoadAutoFields();
        }

        private void NewEquipmentForm_Load(object sender, EventArgs e)
        {

        }

        private void InitComboBox()
        {
            comboType.Items.AddRange(new string[]
            {
            "운반장비", "중장비", "가공장비", "지원장비", "안전장비"
            });

            comboStatus.Items.AddRange(new string[]
            {
            "정상", "점검필요", "불량"
            });
        }

        private void LoadAutoFields()
        {
            txtID.Text = EquipmentData.GetNextID().ToString();
            txtLastCheck.Text = DateTime.Now.ToString("yyyy-MM-dd");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Equipment eq = new Equipment()
            {
                ID = EquipmentData.GetNextID(),
                Code = txtCode.Text,
                Name = txtName.Text,
                Type = comboType.SelectedItem?.ToString(),
                Status = comboStatus.SelectedItem?.ToString(),
                LastCheckDate = DateTime.Now
            };

            // 유효성 검사 (코드, 이름 비어 있는지 확인)
            if (string.IsNullOrWhiteSpace(eq.Code) ||
                string.IsNullOrWhiteSpace(eq.Name) ||
                eq.Type == null ||
                eq.Status == null)
            {
                MessageBox.Show("모든 입력값을 입력해주세요.");
                return;
            }

            EquipmentData.Equipments.Add(eq);

            MessageBox.Show("장비가 등록되었습니다!");

            this.Close();
        }
    }
}
