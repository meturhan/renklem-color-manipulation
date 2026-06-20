using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Threading;

namespace Renklem_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Thread t; // esas oðlan
        private void button1_Click(object sender, EventArgs e)
        {
            Panel.CheckForIllegalCrossThreadCalls = false;  // kötü bir þekilde thread eriþimine izin verdik
            t = new Thread(new ThreadStart(renkDegistir)); // yeni bir thread oluþturuyoruz
            t.Start(); // oluþturduðumuz thread'i baþlatýyoruz
        }

        private void button2_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();  // sadece bir renk seçme diyaloðu           
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            numericUpDown1.Maximum = Int32.MaxValue; //numeric'e max - min deðerleri
            numericUpDown1.Minimum = Int32.MinValue;
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            //numeric in deðerine göre panel renk alsýn
            Color c = new Color();
            c = Color.FromArgb(Convert.ToInt32(numericUpDown1.Value));

            panel1.BackColor = c;
            panel1.Update();
            panel1.Refresh();

        }

        public void renkDegistir()
        {
            // renleri sýrayla getiren fonksiyon..
            while (true)
            {
                Color c = new Color();
                for (int i = 0; i > Int32.MinValue; i -= 10000)
                {
                    c = Color.FromArgb(i);

                    panel1.BackColor = c;
                    panel1.Update();
                    panel1.Refresh();
                    Thread.Sleep(100);
                }
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            //formu kapatýnca thread te sizlere ömür
            t.Abort();
        }
    }
}