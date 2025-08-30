using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace komunikator
{
    public partial class dodaj : Form
    {
        public string znaki;
        public dodaj()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "" && textBox2.Text != "")
            {
                try
                {
                    string folder = @"kontakty.txt";
                    //string[] user = {textBox1.Text," ",textBox2.Text};
                    File.AppendAllText(folder, textBox1.Text + " " + textBox2.Text + Environment.NewLine);
                    //File.WriteAllText(folder, textBox1.Text+" "+textBox2.Text+"\n");
                }
                catch (Exception ex) { blad(ex); }
                this.Close();

            }
            else { MessageBox.Show("Oba pola muszą być wypełnione", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error); }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form k = new kontakty(); this.Close();
        }

        private void dodaj_Load(object sender, EventArgs e)
        {
            znaki = "";
            try
            {
                StreamReader sr = new StreamReader(@"kontakty.txt");
                String line = sr.ReadLine();
                while (line != null)
                {
                    line = sr.ReadLine();
                }
                sr.Close();
            }
            catch (Exception ex) { blad(ex); }
        }
        public void blad(Exception ex)
        {
            MessageBox.Show(ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
