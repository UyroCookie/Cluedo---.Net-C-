using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Cluedo
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();

           }
        public void EnableButton()
        {
            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    pictureBox1.Image = Variables.EvidenceImage[6];
                    break;

                case 1:
                    pictureBox1.Image = Variables.EvidenceImage[7];
                    break;

                case 2:
                    pictureBox1.Image = Variables.EvidenceImage[8];
                    break;

                case 3:
                    pictureBox1.Image = Variables.EvidenceImage[9];
                    break;

            }

            switch (comboBox2.SelectedIndex)
            {
                case 0:
                    pictureBox2.Image = Variables.EvidenceImage[0];
                    break;

                case 1:
                    pictureBox2.Image = Variables.EvidenceImage[1];
                    break;

                case 2:
                    pictureBox2.Image = Variables.EvidenceImage[2];
                    break;

                case 3:
                    pictureBox2.Image = Variables.EvidenceImage[3];
                    break;

                case 4:
                    pictureBox2.Image = Variables.EvidenceImage[4];
                    break;

                case 5:
                    pictureBox2.Image = Variables.EvidenceImage[5];
                    break;
            }

            switch (comboBox3.SelectedIndex)
            {
                case 0:
                    pictureBox3.Image = Variables.EvidenceImage[10];
                    break;

                case 1:
                    pictureBox3.Image = Variables.EvidenceImage[11];
                    break;

                case 2:
                    pictureBox3.Image = Variables.EvidenceImage[12];
                    break;

                case 3:
                    pictureBox3.Image = Variables.EvidenceImage[13];
                    break;

                case 4:
                    pictureBox3.Image = Variables.EvidenceImage[14];
                    break;

            }

            button1.Enabled = button1.Enabled = comboBox1.SelectedIndex != -1 && comboBox2.SelectedIndex != -1 && comboBox3.SelectedIndex != -1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
           if (comboBox1.SelectedIndex == Variables.RndEvidenceWeapon && comboBox2.SelectedIndex == Variables.RndMainSuspectEvidence && comboBox3.SelectedIndex == Variables.RndEvidenceLocation)
            {
                MessageBox.Show(
                    "You have solved the case! \n" +
                    "The suspect was " + Variables.MainEvidenceSuspect + ", the weapon was " + Variables.MainEvidenceWeapon + ", and the location was " + Variables.MainEvidenceLocation + ".");
            }
            else
            {
                MessageBox.Show("You have failed to solve the case! \n" +
                    "The suspect was " + Variables.MainEvidenceSuspect + ", the weapon was " + Variables.MainEvidenceWeapon + ", and the location was " + Variables.MainEvidenceLocation + ".");
            }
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
    }
}
