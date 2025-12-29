namespace FirstFormApplication
{
    public partial class Form1 : Form
    {

        class CustomForm : Form
        {
            public CustomForm()
            {
                Text = "제목 글자";
            }
        }

        public Form1()
        {
            InitializeComponent();
            //button1.Click += Button1_Click;


        }

        private void Button1_Click(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            //timer1.Enabled = true;
            CustomForm form = new CustomForm();
            form.ShowDialog();

        }

        private int elapsedTime = 0;

        private void Form1_Load(object sender, EventArgs e)
        {
            elapsedTime++;

            timer1.Interval = 1000;// 1초
            timer1.Enabled = false; // 시작 시 멈춤
            textBox1.Text = "0초";
            label1.Text = "0초";
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {


        }

        private void timer1_Tick(object? sender, EventArgs e)
        {
            elapsedTime++;
            textBox1.Text = elapsedTime + "초 경과";
            label1.Text = elapsedTime + "초 경과";


        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("내용");
            MessageBox.Show("내용", "제목");

            DialogResult result;
            do
            {

                result = MessageBox.Show("내용", "제목", MessageBoxButtons.RetryCancel);

            } while (result == DialogResult.Retry);
          
        }
    }
}
