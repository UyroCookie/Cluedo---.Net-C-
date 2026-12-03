namespace Cluedo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public void EnableButton()
        {
            button1.Enabled = comboBox1.SelectedIndex != -1 && !string.IsNullOrWhiteSpace(textBox1.Text);
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Bot Character Selection
            Random rnd = new Random();
            int BotRndChar1, BotRndChar2, BotRndChar3;
            int[] BotCharacter = Enumerable.Range(0, 6).Where(x => x != comboBox1.SelectedIndex).OrderBy(x => rnd.Next()).ToArray();
            BotRndChar1 = BotCharacter[0];
            BotRndChar2 = BotCharacter[1];
            BotRndChar3 = BotCharacter[2];

            Form3 form3 = new Form3();
            Form2 form2 = new Form2();

            form2.label12.Text = textBox1.Text;
            form2.label13.Text = "(" + comboBox1.SelectedItem.ToString() + ")";

            //Player Character Selection
            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    form2.pictureBox4.Image = Variables.CharacterImage[comboBox1.SelectedIndex];
                    break;

                case 1:
                    form2.pictureBox4.Image = Variables.CharacterImage[comboBox1.SelectedIndex];
                    break;

                case 2:
                    form2.pictureBox4.Image = Variables.CharacterImage[comboBox1.SelectedIndex];
                    break;

                case 3:
                    form2.pictureBox4.Image = Variables.CharacterImage[comboBox1.SelectedIndex];
                    break;

                case 4:
                    form2.pictureBox4.Image = Variables.CharacterImage[comboBox1.SelectedIndex];
                    break;

                case 5:
                    form2.pictureBox4.Image = Variables.CharacterImage[comboBox1.SelectedIndex];
                    break;
            }

            //Bot Character Selection
            form2.pictureBox1.Image = Variables.CharacterImage[BotRndChar1];
            form2.label5.Text = Variables.CharacterName[BotRndChar1];
            form2.pictureBox2.Image = Variables.CharacterImage[BotRndChar2];
            form2.label7.Text = Variables.CharacterName[BotRndChar2];
            form2.pictureBox3.Image = Variables.CharacterImage[BotRndChar3];
            form2.label6.Text = Variables.CharacterName[BotRndChar3];
                        
            //Player Evidence Display
            form2.pictureBox7.Image = Variables.EvidenceImage[Variables.RndPlayerEvidence[0]];
            form2.label14.Text = Variables.PlayerEvidence1;

            form2.pictureBox6.Image = Variables.EvidenceImage[Variables.RndPlayerEvidence[1]];
            form2.label15.Text = Variables.PlayerEvidence2;

            form2.pictureBox5.Image = Variables.EvidenceImage[Variables.RndPlayerEvidence[2]];
            form2.label16.Text = Variables.PlayerEvidence3;
            
            //Player Starting Dialogue
            form2.textBox1.Text = textBox1.Text + ": (Its my first day on the job, I hope I can solve this case!)";

            form2.Show();
            this.Hide();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            EnableButton();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            EnableButton();
        }
    }
}
