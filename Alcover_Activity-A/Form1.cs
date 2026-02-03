namespace Alcover_Activity_A
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Question_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox clicked = sender as CheckBox;
            if (clicked == null || !clicked.Checked)
                return;

            string name = clicked.Name;
            string QuesNUm = name.Substring(2, name.Length - 3);

            foreach (Control ctrl in groupBox1.Controls)
            {
                if (ctrl is CheckBox cb &&
                    cb != clicked &&
                    cb.Name.StartsWith("cb" + QuesNUm))
                {
                    cb.Checked = false;
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (Control ctrl in groupBox1.Controls)
            {
                if (ctrl is CheckBox cb)
                {
                    cb.CheckedChanged += Question_CheckedChanged;
                }
            }
        }


        private bool IsQuestionAnswered(int q)
        {
            foreach (Control ctrl in groupBox1.Controls)
            {
                if (ctrl is CheckBox cb &&
                    cb.Name.StartsWith("cb" + q) &&
                    cb.Checked)
                {
                    return true;
                }
            }
            return false;
        }

        private void Form1toForm2_Next_Click(object sender, EventArgs e)
        {
            for (int q = 1; q <= 10; q++)
            {
                if (!IsQuestionAnswered(q))
                {
                    MessageBox.Show(
                        $"Please answer question {q}.",
                        "Incomplete Survey",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return; // stop here
                }
            }

            // All questions answered ? go to Form2
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();

    }
}
}
