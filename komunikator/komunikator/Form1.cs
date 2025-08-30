namespace komunikator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form f = new kontakty();
            this.Hide();
            f.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result;
            result = MessageBox.Show("Czy na pewno chcesz opuœciæ system?", "Informacja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes) { this.Close(); }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("WERSJA 1.0\n---------------\n Tutaj pojawi¹ siê\nnowoœci dotycz¹ce\nkolejnych iteracji programu,\nktóre bêd¹ wa¿ne dla u¿ytkowników.\nTreœæ tej wiadomoœci\nprzygotowuje administracja systemu", "Lista zmian");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
