using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using REMI;

namespace REMI
{
    public partial class Form1 : Form
    {
       public Jucator jucator = new Jucator();
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {

            var rummyForm = new RemiForm(jucator);
            rummyForm.StartPosition = FormStartPosition.CenterScreen;
            rummyForm.FormClosed += (s, args) =>
            {
                this.Show();
                
            };

            this.Hide();
            rummyForm.Show();
        }

        private void Iesire_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            this.Show();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            jucator.SetNume(textBox1.Text);
            if (textBox1.Text == null)
            {
         jucator.SetNume("Jucător 1");
            }
           
        }
    }
}
