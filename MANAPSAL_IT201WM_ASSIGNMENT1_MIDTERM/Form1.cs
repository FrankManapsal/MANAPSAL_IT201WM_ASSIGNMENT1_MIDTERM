using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace MANAPSAL_IT201WM_ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private double ComputePercent(TextBox txtScore, TextBox txtTotal)
        {
            try
            {
                if (!double.TryParse(txtScore.Text, out double score) ||
                    !double.TryParse(txtTotal.Text, out double total))
                {
                    MessageBox.Show("Please enter valid numbers.");
                    return -1;
                }

                if (score < 0 || total < 0)
                {
                    MessageBox.Show("Values must not be negative.");
                    return -1;
                }

                if (score > total)
                {
                    MessageBox.Show("Score cannot be greater than Total.");
                    return -1;
                }

                if (total == 0)
                {
                    MessageBox.Show("Total cannot be zero.");
                    return -1;
                }

                return (score / total) * 60 + 40;
            }
            catch (Exception)
            {
                MessageBox.Show("Unexpected error occurred.");
                return -1;
            }
        }





        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearTextBoxes(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox)
                    c.Text = "";
                else
                    ClearTextBoxes(c);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            ClearTextBoxes(this);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (ComputePercent(txtas1, txtat1) == -1) return;

            double[] preClassScores =
            {
                ComputePercent(txtas1, txtat1),
                ComputePercent(txtas2, txtat2),
                ComputePercent(txtss1, txtst1),
                ComputePercent(txtss2, txtst2),
                ComputePercent(txtrs1, txtrt1),
                ComputePercent(txtrs2, txtrt2)
            };

            double preClassPerformance = 0;

            for (int i = 0; i < preClassScores.Length; i++)
            {
                preClassPerformance += preClassScores[i];
            }
            preClassPerformance /= preClassScores.Length;

            double preLabExercise =
            (   ComputePercent(txtls1, txtlt1) +
                ComputePercent(txtls2, txtlt2) +
                ComputePercent(txtls3, txtlt3) +
                ComputePercent(txtls4, txtlt4)) / 4;


            double preQuizzes =
            (
                ComputePercent(txtqs1, txtqt1) +
                ComputePercent(txtqs2, txtqt2) +
                ComputePercent(txtqs3, txtqt3)
            ) / 3;


            double preLabExam =
            (
                ComputePercent(txtles1, txtlet1) +
                ComputePercent(txtles2, txtlet2)
            ) / 2;


            double preWritten =
            ComputePercent(txtwes1, txtwet1);

            double prelim =
            (preClassPerformance * 0.10) +
            (preLabExercise * 0.10) +
            (preQuizzes * 0.20) +
            (preLabExam * 0.20) +
            (preWritten * 0.40);


            double midClass =
            (
                ComputePercent(txtas1m, txtat1m) +
                ComputePercent(txtas2m, txtat2m) +
                ComputePercent(txtss1m, txtst1m) +
                ComputePercent(txtss2m, txtst2m) +
                ComputePercent(txtrs1m, txtrt1m) +
                ComputePercent(txtrs2m, txtrt2m)
            ) / 6;

            double midLab =
            (
                ComputePercent(txtls1m, txtlt1m) +
                ComputePercent(txtls2m, txtlt2m) +
                ComputePercent(txtls3m, txtlt3m) +
                ComputePercent(txtls4m, txtlt4m)
            ) / 4;

            double midQuiz =
            (
                ComputePercent(txtqs1m, txtqt1m) +
                ComputePercent(txtqs2m, txtqt2m) +
                ComputePercent(txtqs3m, txtqt3m)
            ) / 3;

            double midLabExam =
            (
                ComputePercent(txtles1m, txtlet1m) +
                ComputePercent(txtles2m, txtlet2m)
            ) / 2;

            double midWritten =
            ComputePercent(txtwes1m, txtwet1m);

            double midterm =
            (midClass * 0.10) +
            (midLab * 0.10) +
            (midQuiz * 0.20) +
            (midLabExam * 0.20) +
            (midWritten * 0.40);


            double finClass =
            (
                ComputePercent(txtas1f, txtat1f) +
                ComputePercent(txtas2f, txtat2f) +
                ComputePercent(txtss1f, txtst1f) +
                ComputePercent(txtss2f, txtst2f) +
                ComputePercent(txtrs1f, txtrt1f) +
                ComputePercent(txtrs2f, txtrt2f)
            ) / 6;

            double finLab =
            (
                ComputePercent(txtls1f, txtlt1f) +
                ComputePercent(txtls2f, txtlt2f) +
                ComputePercent(txtls3f, txtlt3f) +
                ComputePercent(txtls4f, txtlt4f)
            ) / 4;

            double finQuiz =
            (
                ComputePercent(txtqs1f, txtqt1f) +
                ComputePercent(txtqs2f, txtqt2f) +
                ComputePercent(txtqs3f, txtqt3f)
            ) / 3;

            double finalProject =
            (
                ComputePercent(txtps1f, txtpt1f) +
                ComputePercent(txtms1f, txtmt1f)
            ) / 2;

            double finWritten =
            ComputePercent(txtwes1f, txtwet1f);

            double finals =
            (finClass * 0.05) +
            (finLab * 0.10) +
            (finQuiz * 0.20) +
            (finalProject * 0.25) +
            (finWritten * 0.40);

            double finalGrade =
            (prelim * 0.33) +
            (midterm * 0.33) +
            (finals * 0.33);

            txtpeg.Text = prelim.ToString("0.00");
            txtmeg.Text = midterm.ToString("0.00");
            txtfeg.Text = finals.ToString("0.00");
            txtfinalgrade.Text = finalGrade.ToString("0.00");


        }

                

        private void textBox42_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
