namespace ThirdFormApplication
{
    partial class EditEquipmentForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblID = new Label();
            txtID = new TextBox();
            lblCode = new Label();
            lblName = new Label();
            lblType = new Label();
            comboType = new ComboBox();
            lblStatus = new Label();
            comboStatus = new ComboBox();
            lblLastCheck = new Label();
            txtLastCheck = new TextBox();
            txtName = new TextBox();
            txtCode = new TextBox();
            SuspendLayout();
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(0, 0);
            lblID.Name = "lblID";
            lblID.Size = new Size(47, 15);
            lblID.TabIndex = 0;
            lblID.Text = "장비 ID";
            // 
            // txtID
            // 
            txtID.Location = new Point(12, 76);
            txtID.Name = "txtID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(100, 23);
            txtID.TabIndex = 1;
            txtID.Text = "ID";
            // 
            // lblCode
            // 
            lblCode.AutoSize = true;
            lblCode.Location = new Point(97, 136);
            lblCode.Name = "lblCode";
            lblCode.Size = new Size(59, 15);
            lblCode.TabIndex = 2;
            lblCode.Text = "장비 코드";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(190, 136);
            lblName.Name = "lblName";
            lblName.Size = new Size(43, 15);
            lblName.TabIndex = 5;
            lblName.Text = "장비명";
            //lblName.Click += label1_Click;
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(292, 266);
            lblType.Name = "lblType";
            lblType.Size = new Size(31, 15);
            lblType.TabIndex = 7;
            lblType.Text = "분류";
            // 
            // comboType
            // 
            comboType.FormattingEnabled = true;
            comboType.Location = new Point(202, 317);
            comboType.Name = "comboType";
            comboType.Size = new Size(121, 23);
            comboType.TabIndex = 8;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(171, 249);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(31, 15);
            lblStatus.TabIndex = 9;
            lblStatus.Text = "상태";
            // 
            // comboStatus
            // 
            comboStatus.FormattingEnabled = true;
            comboStatus.Location = new Point(202, 355);
            comboStatus.Name = "comboStatus";
            comboStatus.Size = new Size(121, 23);
            comboStatus.TabIndex = 10;
            // 
            // lblLastCheck
            // 
            lblLastCheck.AutoSize = true;
            lblLastCheck.Location = new Point(407, 334);
            lblLastCheck.Name = "lblLastCheck";
            lblLastCheck.Size = new Size(71, 15);
            lblLastCheck.TabIndex = 11;
            lblLastCheck.Text = "최종 점검일";
            // 
            // txtLastCheck
            // 
            txtLastCheck.Location = new Point(394, 308);
            txtLastCheck.Name = "txtLastCheck";
            txtLastCheck.Size = new Size(100, 23);
            txtLastCheck.TabIndex = 12;
            // 
            // txtName
            // 
            txtName.Location = new Point(394, 263);
            txtName.Name = "txtName";
            txtName.Size = new Size(100, 23);
            txtName.TabIndex = 13;
            // 
            // txtCode
            // 
            txtCode.Location = new Point(394, 221);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(100, 23);
            txtCode.TabIndex = 14;
            // 
            // EditEquipmentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtCode);
            Controls.Add(txtName);
            Controls.Add(txtLastCheck);
            Controls.Add(lblLastCheck);
            Controls.Add(comboStatus);
            Controls.Add(lblStatus);
            Controls.Add(comboType);
            Controls.Add(lblType);
            Controls.Add(lblName);
            Controls.Add(lblCode);
            Controls.Add(txtID);
            Controls.Add(lblID);
            Name = "EditEquipmentForm";
            Text = "EditEquipmentForm";
            Load += EditEquipmentForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblID;
        private TextBox txtID;
        private Label lblCode;
        private Label lblName;
        private Label lblType;
        private ComboBox comboType;
        private Label lblStatus;
        private ComboBox comboStatus;
        private Label lblLastCheck;
        private TextBox txtLastCheck;
        private TextBox txtName;
        private TextBox txtCode;
    }
}