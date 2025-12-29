namespace ThirdFormApplication
{
    partial class MainForm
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
            btnNewEquip = new Button();
            dataGridView1 = new DataGridView();
            btnEditEquip = new Button();
            btnDeleteEquip = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnNewEquip
            // 
            btnNewEquip.Location = new Point(-2, -1);
            btnNewEquip.Name = "btnNewEquip";
            btnNewEquip.Size = new Size(89, 23);
            btnNewEquip.TabIndex = 0;
            btnNewEquip.Text = "새 장비 등록";
            btnNewEquip.UseVisualStyleBackColor = true;
            btnNewEquip.Click += btnNewEquip_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(-2, 100);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(802, 150);
            dataGridView1.TabIndex = 1;
            // 
            // btnEditEquip
            // 
            btnEditEquip.Location = new Point(146, 24);
            btnEditEquip.Name = "btnEditEquip";
            btnEditEquip.Size = new Size(75, 23);
            btnEditEquip.TabIndex = 2;
            btnEditEquip.Text = "장비 수정";
            btnEditEquip.UseVisualStyleBackColor = true;
            btnEditEquip.Click += btnEditEquip_Click;
            // 
            // btnDeleteEquip
            // 
            btnDeleteEquip.Location = new Point(246, 24);
            btnDeleteEquip.Name = "btnDeleteEquip";
            btnDeleteEquip.Size = new Size(75, 23);
            btnDeleteEquip.TabIndex = 3;
            btnDeleteEquip.Text = "장비 삭제";
            btnDeleteEquip.UseVisualStyleBackColor = true;
            btnDeleteEquip.Click += btnDeleteEquip_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDeleteEquip);
            Controls.Add(btnEditEquip);
            Controls.Add(dataGridView1);
            Controls.Add(btnNewEquip);
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnNewEquip;
        private DataGridView dataGridView1;
        private Button btnEditEquip;
        private Button btnDeleteEquip;
    }
}