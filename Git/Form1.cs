namespace Git
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            checkBox1.Checked = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
        }
    }
}
