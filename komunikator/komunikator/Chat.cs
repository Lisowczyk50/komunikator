using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SimpleTCP;

namespace komunikator
{
    public partial class Chat : Form
    {
        public String ip, login, port;
        public Chat()
        {
            InitializeComponent();
        }
        SimpleTcpServer tcp;
        SimpleTcpClient tcpClient;
        private void Chat_Load(object sender, EventArgs e)
        {
            label2.Text = login;
            tcp = new SimpleTcpServer();
            tcpClient = new SimpleTcpClient();
            tcp.Delimiter = 0;
            tcpClient.StringEncoder = Encoding.UTF8;
            tcp.StringEncoder = Encoding.UTF8;
            tcp.DataReceived += Server_DataRecieved;
            /*try
            {
                IPHostEntry host;
                string local;
                host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (IPAddress ip in host.AddressList)
                {
                    if (ip.AddressFamily.ToString() == "InterNetwork")
                    {

                        local = ip.ToString();
                    }

                }
            }
            catch (Exception ex) { blad(ex); }
            IPAddress ipA = IPAddress.Parse(ip);*/
            try
            {
                tcp.Start(Convert.ToInt32(port), true);
            }
            catch (Exception ex)
            {
                blad(ex);
            }
        }

        private void Server_DataRecieved(object? sender, SimpleTCP.Message e)
        {
            string[] wiado = e.MessageString.Split(' ');
            if (wiado[0] == ip)
            {
                textBox1.Invoke((MethodInvoker)delegate ()
                {
                    textBox1.Text += login + ": ";
                    for (int i = 1; i < wiado.Length; i++)
                    {
                        textBox1.Text += " " + wiado[i];
                    }

                    textBox1.AppendText(Environment.NewLine);
                });
            }
            else MessageBox.Show("Ktoś inny również do ciebie pisze: " + wiado[0] , "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {

                string n = string.Format("Zapis rozmowy-{0:dd-MM-yyyy_hh-mm-ss}.txt", DateTime.Now);
                string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                using (StreamWriter output = new StreamWriter(Path.Combine(path, n), true))
                {
                    output.WriteLine(textBox1.Text);
                    MessageBox.Show("Plik zapisany pod nazwą: " + n, "Zapisz plik", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            } else MessageBox.Show("Nie można zapisać pustego czatu","Błąd",MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string local="";
            try
            {
                IPHostEntry host;
                host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (IPAddress ip in host.AddressList)
                {
                    if (ip.AddressFamily.ToString() == "InterNetwork")
                    {

                        local = ip.ToString();
                    }

                }
                textBox1.Text += "Ty: " + textBox2.Text;
                textBox1.AppendText(Environment.NewLine);
                tcpClient.Connect(ip, Convert.ToInt32(port));
                tcpClient.WriteLineAndGetReply(local+" "+ textBox2.Text, TimeSpan.FromSeconds(3));
                textBox2.Text = "";
            }
            catch (Exception ex) { blad(ex); }
        }
        public void blad(Exception ex)
        {
            MessageBox.Show(ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            kontakty k = new kontakty();
            this.Close();
            k.Show();
            tcp.Stop();
        }
    }
}
