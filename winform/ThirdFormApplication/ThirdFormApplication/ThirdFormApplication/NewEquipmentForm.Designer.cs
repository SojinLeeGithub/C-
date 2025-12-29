namespace ThirdFormApplication
{
    partial class NewEquipmentForm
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
            txtID = new TextBox();
            txtCode = new TextBox();
            txtName = new TextBox();
            comboType = new ComboBox();
            comboStatus = new ComboBox();
            txtLastCheck = new TextBox();
            btnSave = new Button();
            SuspendLayout();
            // 
            // txtID
            // 
            txtID.Location = new Point(0, 0);
            txtID.Name = "txtID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(100, 23);
            txtID.TabIndex = 0;
            // 
            // txtCode
            // 
            txtCode.Location = new Point(96, 0);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(100, 23);
            txtCode.TabIndex = 1;
            // 
            // txtName
            // 
            txtName.Location = new Point(0, 58);
            txtName.Name = "txtName";
            txtName.Size = new Size(100, 23);
            txtName.TabIndex = 2;
            // 
            // comboType
            // 
            comboType.FormattingEnabled = true;
            comboType.Location = new Point(0, 97);
            comboType.Name = "comboType";
            comboType.Size = new Size(121, 23);
            comboType.TabIndex = 3;
            // 
            // comboStatus
            // 
            comboStatus.FormattingEnabled = true;
            comboStatus.Location = new Point(0, 139);
            comboStatus.Name = "comboStatus";
            comboStatus.Size = new Size(121, 23);
            comboStatus.TabIndex = 4;
            // 
            // txtLastCheck
            // 
            txtLastCheck.Location = new Point(0, 168);
            txtLastCheck.Name = "txtLastCheck";
            txtLastCheck.ReadOnly = true;
            txtLastCheck.Size = new Size(100, 23);
            txtLastCheck.TabIndex = 5;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(25, 260);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 6;
            btnSave.Text = "등록";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // NewEquipmentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSave);
            Controls.Add(txtLastCheck);
            Controls.Add(comboStatus);
            Controls.Add(comboType);
            Controls.Add(txtName);
            Controls.Add(txtCode);
            Controls.Add(txtID);
            Name = "NewEquipmentForm";
            Text = "NewEquipmentForm";
            Load += NewEquipmentForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtID;
        private TextBox txtCode;
        private TextBox txtName;
        private ComboBox comboType;
        private ComboBox comboStatus;
        private TextBox txtLastCheck;
        private Button btnSave;


    }
}