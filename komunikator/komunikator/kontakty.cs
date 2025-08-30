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
    public partial class kontakty : Form
    {
        public kontakty()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form form = new Form1();
            this.Close();
            form.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form d = new dodaj();
            d.Show();
            listBox1.Items.Clear();
        }
        public void zaladuj()
        {
            try
            {
                StreamReader sr = new StreamReader(@"kontakty.txt");
                String line = sr.ReadLine();
                while (line != null)
                {
                    if (line != " ")
                    {
                        listBox1.Items.Add(line);
                    }
                    line = sr.ReadLine();
                }
                sr.Close();
            }
            catch (Exception ex) { blad(ex); }
        }

        private void kontakty_Load(object sender, EventArgs e)
        {
            zaladuj();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            zaladuj();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                try
                {
                    string[] dane = listBox1.SelectedItem.ToString().Split(' ');
                    Chat d = new Chat();
                    d.ip = dane[0];
                    d.login = dane[1];
                    d.port = "8910";
                    this.Close();
                    d.Show();

                }
                catch (Exception ex) { blad(ex); };
            }
            else MessageBox.Show("Błąd: Wybierz użytkownika", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                string[] dane = listBox1.SelectedItem.ToString().Split(' ');
                DialogResult result;
                result = MessageBox.Show("Czy na pewno chcesz usunąć użytkownika: " + dane[1] + " z systemu?", "Informacja", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        StreamReader sr = new StreamReader(@"kontakty.txt");
                        String line = sr.ReadLine();
                        while (line != null)
                        {
                            if (line == listBox1.SelectedItem.ToString())
                            {
                                sr.Close();
                                //MessageBox.Show(listBox1.SelectedItem.ToString());
                                string usun = listBox1.SelectedItem.ToString();
                                string file = File.ReadAllText(@"kontakty.txt");
                                File.WriteAllText(@"kontakty.txt", file.Replace(usun, " "));
                                break;
                            }
                            line = sr.ReadLine();
                        }
                        sr.Close();
                    }
                    catch (Exception ex) { blad(ex); }
                    listBox1.Items.Clear();
                    zaladuj();

                }

            }
            else MessageBox.Show("Błąd: Wybierz użytkownika", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        public void blad(Exception ex)
        {
            MessageBox.Show(ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
