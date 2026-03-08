namespace TP_MODUL3_103022400053
{
    public partial class Form1 : Form
    {
        private int total = 0;
        private bool isNew = true;
        public Form1()
        {
            InitializeComponent();
        }

        private void inputAngka(String angka)
        {
            if(isNew)
            {
                textBox1.Text = angka;
                isNew = false;
            }
            else
            {
                textBox1.Text += angka;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.Text = "";
        }

        private void button1_Click(object sender, EventArgs e) { inputAngka("1"); }

        private void button2_Click(object sender, EventArgs e) { inputAngka("2"); }
        private void button3_Click(object sender, EventArgs e) { inputAngka("3"); }
        private void button4_Click(object sender, EventArgs e) { inputAngka("4"); }
        private void button5_Click(object sender, EventArgs e) { inputAngka("5"); }
        private void button6_Click(object sender, EventArgs e) { inputAngka("6"); }
        private void button7_Click(object sender, EventArgs e) { inputAngka("7"); }
        private void button8_Click(object sender, EventArgs e) { inputAngka("8"); }
        private void button9_Click(object sender, EventArgs e) { inputAngka("9"); }
        private void button0_Click(object sender, EventArgs e) { inputAngka("0"); }
        private void buttonPlus_Click(object sender, EventArgs e) 
        { 
            if(!string.IsNullOrEmpty(textBox1.Text))
            {
                total += int.Parse(textBox1.Text);
                isNew = true;
            }
        }
        private void buttonMath_Click(object sender, EventArgs e) 
        { 
            if(!string.IsNullOrEmpty(textBox1.Text))
            {
                total += int.Parse(textBox1.Text);
                textBox1.Text = total.ToString();
                total = 0;
                isNew = true;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
