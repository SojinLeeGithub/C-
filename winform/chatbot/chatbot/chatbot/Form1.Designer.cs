namespace chatbot
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            rtbAnswer = new RichTextBox();
            txtQuestion = new TextBox();
            btnAsk = new Button();
            SuspendLayout();
            // 
            // rtbAnswer
            // 
            rtbAnswer.Location = new Point(0, 0);
            rtbAnswer.Name = "rtbAnswer";
            rtbAnswer.ReadOnly = true;
            rtbAnswer.Size = new Size(298, 316);
            rtbAnswer.TabIndex = 0;
            rtbAnswer.Text = "";
            rtbAnswer.TextChanged += rtbAnswer_TextChanged;
            // 
            // txtQuestion
            // 
            txtQuestion.Location = new Point(0, 322);
            txtQuestion.Multiline = true;
            txtQuestion.Name = "txtQuestion";
            txtQuestion.ScrollBars = ScrollBars.Vertical;
            txtQuestion.Size = new Size(298, 71);
            txtQuestion.TabIndex = 1;
            // 
            // btnAsk
            // 
            btnAsk.Location = new Point(0, 399);
            btnAsk.Name = "btnAsk";
            btnAsk.Size = new Size(298, 39);
            btnAsk.TabIndex = 2;
            btnAsk.Text = "전송";
            btnAsk.UseVisualStyleBackColor = true;
            btnAsk.Click += btnAsk_ClickAsync;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(304, 450);
            Controls.Add(btnAsk);
            Controls.Add(txtQuestion);
            Controls.Add(rtbAnswer);
            Name = "Form1";
            Text = "chatbot";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox rtbAnswer;
        private TextBox txtQuestion;
        private Button btnAsk;
    }
}
