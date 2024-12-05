namespace Ejercicio1_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lbl3_Click(object sender, EventArgs e)
        {

        }

        private void bt1_Click(object sender, EventArgs e)
        {
            lbl1.Text = "SI";
            lbl2.Text = "SI";
            lbl3.Text = "SI";
        }

        private void bt2_Click(object sender, EventArgs e)
        {
            bt1.Text = "NO";
            bt2.Text = "NO";
            bt3.Text = "NO";
        }

        private void bt3_Click(object sender, EventArgs e)
        {
            lbl1.Text = "A";
            lbl2.Text = "B";
            lbl3.Text = "C";

            bt1.Text = "1";
            bt2.Text = "2";
            bt3.Text = "3";
        }
    }
}
