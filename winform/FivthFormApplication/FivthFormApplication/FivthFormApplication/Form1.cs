namespace FivthFormApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Button button = new Button();

            button.Text = "버튼";
            button.Width = 100;
            button.Height = 23;
            button.Click += delegate (object? sender, EventArgs args)

            {
                MessageBox.Show("무명 델리게이터를 사용한 이벤트 연결입니다.");
            };

            button.Click += (sender, args) =>
            {
                MessageBox.Show("람다를 사용한 이벤트 연결입니다.");
            };

            Controls.Add(button);

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void saveFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.ShowDialog();
            MessageBox.Show(dialog.FileName);
        }
    }
}
