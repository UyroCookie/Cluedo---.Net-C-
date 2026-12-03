using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Cluedo
{
    public partial class Form2 : Form
    {

        public Form2()
        {
            InitializeComponent();
        }

        public async void Bot1Questioning()
        {
            textBox1.Text = label5.Text + ": (Thinking...)";

            await Task.Delay(3000);

            string selected1 = comboBox1.Text;
            string selected2 = comboBox2.Text;
            string selected3 = comboBox3.Text;

            string botEvidence1 = Variables.Evidence[Variables.RndBot1Evidence1];
            string botEvidence2 = Variables.Evidence[Variables.RndBot1Evidence2];
            string botEvidence3 = Variables.Evidence[Variables.RndBot1Evidence3];

            if (selected1 == botEvidence1 ||
                selected2 == botEvidence1 ||
                selected3 == botEvidence1)
            {
                textBox1.Text = label5.Text + ": I have a clue! " + botEvidence1;
            }
            else if (selected1 == botEvidence2 ||
                     selected2 == botEvidence2 ||
                     selected3 == botEvidence2)
            {
                textBox1.Text = label5.Text + ": I have a clue! " + botEvidence2;
            }
            else if (selected1 == botEvidence3 ||
                     selected2 == botEvidence3 ||
                     selected3 == botEvidence3)
            {
                textBox1.Text = label5.Text + ": I have a clue! " + botEvidence3;
            }
            else
            {
                textBox1.Text = label5.Text + ": I have no clue.";
            }
        }

        public void EnableButton()
        {
            button1.Enabled = comboBox1.SelectedIndex != -1 && comboBox2.SelectedIndex != -1 && comboBox3.SelectedIndex != -1;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            EnableButton();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            EnableButton();
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            EnableButton();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            comboBox1.Enabled = false;
            comboBox2.Enabled = false;
            comboBox3.Enabled = false;

            Bot1Questioning();
            Task.Delay(2000).Wait();
            
            

        }
    }
}
