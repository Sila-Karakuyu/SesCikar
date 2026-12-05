using Proje.SesCikar;
using System.ComponentModel.Design;
using System.Net;

namespace SesCikar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox2.Items.Clear();
            if (comboBox1.SelectedItem.ToString() == "Köpek")
            {
                comboBox2.Items.Add("Golden");
                comboBox2.Items.Add("Sibirya Kurdu");
                comboBox2.Items.Add("Pitbull");
                comboBox2.Items.Add("Rottweiler");
                comboBox2.Items.Add("Kangal");
            }

            else if (comboBox1.SelectedItem.ToString() == "Ördek")
            {
                comboBox2.Items.Add("Pekin ördeði");
                comboBox2.Items.Add("Mandarin ördeði");
                comboBox2.Items.Add("Yeþilbaþ ördek");
                comboBox2.Items.Add("Roen ördeði");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem.ToString() == "Köpek")
            {
                Proje.SesCikar.Kopek kopek = new Proje.SesCikar.Kopek();
                kopek.ad = textBox1.Text;
                kopek.cins = comboBox2.SelectedItem.ToString();
                comboBox3.Items.Add(kopek);
            }

            else if (comboBox1.SelectedItem.ToString() == "Ördek")
            {
                Proje.SesCikar.Ordek ordek = new Proje.SesCikar.Ordek();
                ordek.ad = textBox1.Text;
                ordek.cins = comboBox2.SelectedItem.ToString();
                comboBox3.Items.Add(ordek);
            }
            comboBox1.SelectedIndex = -1;
            textBox1.Text = "";
            comboBox2.SelectedIndex = -1;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Hayvanlar hayvan = (Hayvanlar)comboBox3.SelectedItem;
            string Ses = hayvan.SesCikar();
            label5.Text = Ses;
        }
    }
}
