using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Runtime.CompilerServices.RuntimeHelpers;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Adding Engineering programs under the College of Science
            cboPrograms.Items.Add("BS in Civil Engineering");
            cboPrograms.Items.Add("BS in Electrical Engineering");
            cboPrograms.Items.Add("BS in Mechanical Engineering");
            cboPrograms.Items.Add("BS in Computer Engineering");
            cboPrograms.Items.Add("BS in Chemical Engineering");

            //number of columns
            dataGridView1.ColumnCount = 8;

    //headers fro worksheet
    dataGridView1.Columns[0].Name = "#";
    dataGridView1.Columns[1].Name = "Course Code";
    dataGridView1.Columns[2].Name = "Course Desc.";
    dataGridView1.Columns[3].Name = "Unit Lec";
    dataGridView1.Columns[4].Name = "Unit Lab";
    dataGridView1.Columns[5].Name = "Credit Units";
    dataGridView1.Columns[6].Name = "Time";
    dataGridView1.Columns[7].Name = "Day";
    
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            // Open File Dialog
            OpenFileDialog open = new OpenFileDialog();

            // Set the file filter to only show image formats
            open.Filter = "Image Files(*.jpg; *.jpeg; *.png; *.bmp)|*.jpg; *.jpeg; *.png; *.bmp";

            // Check if the user selected a file and clicked OK
            if (open.ShowDialog() == DialogResult.OK)
            {
                // Load the selected image file into the PictureBox
                pictureBox1.Image = new Bitmap(open.FileName);

                // Optional: Ensure the image fits the PictureBox dimensions
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Clearing TextBoxes
            txtName.Text = "";
            txtStudentNumber.Text = "";
            txtYearLevel.Text = "";
            txtScholar.Text = "";
            txtCourseCode.Text = "";
            textBox5.Text = "";
            txtCourseDesc.Text = "";
            txtUnitLec.Text = "";
            txtUnitLab.Text = "";
            txtTime.Text = "";
            txtDay.Text = "";
            txtCreditUnits.Text = "";
            txtUnitsInput.Text = "";
            txtCompLabInput.Text = "";
            txtTuitionInput.Text = "";
            txtMiscFeeInput.Text = "";
            txtCiscoInput.Text = "";
            txtBookletInput.Text = "";
            txtGrandTotalInput.Text = "";
            txtTotalTuition.Text = "";
            txtTotalMiscFee.Text = "";
            txtComputerLabFeeDisplay.Text = "";
            txtCiscoLabFeeDisplay.Text = "";
            txtExamBookletDisplay.Text = "";
            txtTotalOtherFees.Text = "";
            txtTotalUnits.Text = "";
            txtGrandTotalBottom.Text = "";

            // Resetting ComboBox
            cboPrograms.SelectedIndex = -1;

            // Clearing PictureBox
            pictureBox1.Image = null;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Declare variables to hold the numeric values
            double tuition = 0, misc = 0, cisco = 0, booklet = 0, compLab = 0;

            // 2. Parse the input strings into numbers (handling empty boxes as 0)
            double.TryParse(txtTuitionInput.Text, out tuition);
            double.TryParse(txtMiscFeeInput.Text, out misc);
            double.TryParse(txtCiscoInput.Text, out cisco);
            double.TryParse(txtBookletInput.Text, out booklet);
            double.TryParse(txtCompLabInput.Text, out compLab);

            // 3. Perform Calculations
            double totalOtherFees = cisco + booklet + compLab;
            double grandTotal = tuition + misc + totalOtherFees;

            // 4. Transfer calculated values to the bottom display boxes
            txtTotalTuition.Text = tuition.ToString("N2"); //adds commas and 2 decimals
            txtTotalMiscFee.Text = misc.ToString("N2");

            // Specific "Other Fees" display
            txtCiscoLabFeeDisplay.Text = cisco.ToString("N2");
            txtExamBookletDisplay.Text = booklet.ToString("N2");
            txtComputerLabFeeDisplay.Text = compLab.ToString("N2");

            // Summed totals
            txtTotalOtherFees.Text = totalOtherFees.ToString("N2");
            txtGrandTotalBottom.Text = grandTotal.ToString("N2");

            // Transfer Unit count
            txtTotalUnits.Text = txtUnitsInput.Text;

            // 5. Add course data to the DataGridView
            int rowNum = dataGridView1.Rows.Count + 1;
            dataGridView1.Rows.Add(
                rowNum,
                txtCourseCode.Text,
                txtCourseDesc.Text,
                txtUnitLec.Text,
                txtUnitLab.Text,
                txtCreditUnits.Text,
                txtTime.Text,
                txtDay.Text
            );

            MessageBox.Show("Record Submitted Successfully!");
        }

        private void textBox14_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
