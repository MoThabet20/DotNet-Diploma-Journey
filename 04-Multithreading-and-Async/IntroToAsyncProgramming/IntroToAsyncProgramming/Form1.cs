using System.Threading.Tasks;

namespace IntroToAsyncProgramming
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Thread.Sleep(5000);
            MessageBox.Show("File Loaded in background thread");
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            await Task.Delay(5000);
            MessageBox.Show("File loaded");
            label1.Text = "File loaded";
            textBox1.Text = "data.json";
        }
    }
}
