using System;
using System.Windows.Forms;

namespace ThirdFormApplication
{
    public partial class EditEquipmentForm : Form
    {
        private Equipment currentEquipment;

        public EditEquipmentForm(Equipment eq)
        {
            InitializeComponent();
            currentEquipment = eq;

            InitComboBox();
            LoadEquipmentData();
        }

        private void EditEquipmentForm_Load(object sender, EventArgs e)
        {

        }

        // ------------------------------------
        // 콤보박스 초기화
        // ------------------------------------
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

        // ------------------------------------
        // 기존 장비 데이터 로드
        // ------------------------------------
        private void LoadEquipmentData()
        {
            txtID.Text = currentEquipment.ID.ToString();
            txtCode.Text = currentEquipment.Code;
            txtName.Text = currentEquipment.Name;
            comboType.SelectedItem = currentEquipment.Type;
            comboStatus.SelectedItem = currentEquipment.Status;
            txtLastCheck.Text = currentEquipment.LastCheckDate.ToString("yyyy-MM-dd");
        }

        // ------------------------------------
        // 수정 저장 버튼 클릭
        // ------------------------------------
        private void btnSave_Click(object sender, EventArgs e)
        {
            // 유효성 검사
            if (string.IsNullOrWhiteSpace(txtCode.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text) ||
                comboType.SelectedItem == null ||
                comboStatus.SelectedItem == null)
            {
                MessageBox.Show("모든 입력값을 입력해주세요.");
                return;
            }

            // 기존 장비 정보 수정
            currentEquipment.Code = txtCode.Text;
            currentEquipment.Name = txtName.Text;
            currentEquipment.Type = comboType.SelectedItem.ToString();
            currentEquipment.Status = comboStatus.SelectedItem.ToString();
            currentEquipment.LastCheckDate = DateTime.Now; // 수정 시점으로 갱신

            MessageBox.Show("장비 정보가 수정되었습니다!");
            this.Close();
        }

        // ------------------------------------
        // 취소 버튼 클릭
        // ------------------------------------
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
