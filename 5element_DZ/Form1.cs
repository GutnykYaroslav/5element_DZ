namespace _5element_DZ
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGreet_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;

            
            string result = "";

            
            if (cbFormal.Checked == true)
            {
                result = "Доброго дня, шановний(а) " + name + "!";
            }
            else
            {
                result = "Привіт, " + name + "!";
            }

            
            lstHistory.Items.Add(result);
        }
    }
}
