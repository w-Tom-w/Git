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
            CheckCheckBox(checkBox1, label1);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
            CheckCheckBox(checkBox1, label1);
            label2.Text = "Welcome to the club";
        }

        void CheckCheckBox(CheckBox checkBox, Label label)
        {
            label.Text = checkBox.Checked ? "True" : "False";
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            CheckCheckBox(checkBox1, label1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            checkBox2.Checked = checkBox2.Checked ? false : true;
            label2.Text = checkBox2.Checked ? "True" : "False";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            checkBox3.Checked = checkBox3.Checked ? false : true;
        }
    }



}
