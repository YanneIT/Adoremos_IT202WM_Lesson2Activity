namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtStudentNumber = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtScholar = new System.Windows.Forms.TextBox();
            this.txtYearLevel = new System.Windows.Forms.TextBox();
            this.cboPrograms = new System.Windows.Forms.ComboBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txtCourseCode = new System.Windows.Forms.TextBox();
            this.txtCourseDesc = new System.Windows.Forms.TextBox();
            this.txtUnitLec = new System.Windows.Forms.TextBox();
            this.txtUnitLab = new System.Windows.Forms.TextBox();
            this.txtTime = new System.Windows.Forms.TextBox();
            this.txtDay = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.txtCreditUnits = new System.Windows.Forms.TextBox();
            this.txtUnitsInput = new System.Windows.Forms.TextBox();
            this.txtCompLabInput = new System.Windows.Forms.TextBox();
            this.txtTuitionInput = new System.Windows.Forms.TextBox();
            this.txtMiscFeeInput = new System.Windows.Forms.TextBox();
            this.txtCiscoInput = new System.Windows.Forms.TextBox();
            this.txtBookletInput = new System.Windows.Forms.TextBox();
            this.txtGrandTotalInput = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label30 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.txtTotalTuition = new System.Windows.Forms.TextBox();
            this.txtTotalMiscFee = new System.Windows.Forms.TextBox();
            this.txtComputerLabFeeDisplay = new System.Windows.Forms.TextBox();
            this.txtCiscoLabFeeDisplay = new System.Windows.Forms.TextBox();
            this.txtExamBookletDisplay = new System.Windows.Forms.TextBox();
            this.txtTotalOtherFees = new System.Windows.Forms.TextBox();
            this.label37 = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.txtTotalUnits = new System.Windows.Forms.TextBox();
            this.txtGrandTotalBottom = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(195, 162);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(337, 18);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(347, 22);
            this.txtName.TabIndex = 1;
            this.txtName.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(225, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Student Name:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(225, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Programs:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(225, 142);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(92, 16);
            this.label4.TabIndex = 5;
            this.label4.Text = "Date Enrolled:";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(225, 176);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 16);
            this.label5.TabIndex = 6;
            this.label5.Text = "Scholar:";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // txtStudentNumber
            // 
            this.txtStudentNumber.Location = new System.Drawing.Point(337, 81);
            this.txtStudentNumber.Name = "txtStudentNumber";
            this.txtStudentNumber.Size = new System.Drawing.Size(347, 22);
            this.txtStudentNumber.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(225, 81);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(106, 16);
            this.label3.TabIndex = 8;
            this.label3.Text = "Student Number:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(225, 112);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(75, 16);
            this.label6.TabIndex = 9;
            this.label6.Text = "Year Level:";
            // 
            // txtScholar
            // 
            this.txtScholar.Location = new System.Drawing.Point(337, 176);
            this.txtScholar.Name = "txtScholar";
            this.txtScholar.Size = new System.Drawing.Size(347, 22);
            this.txtScholar.TabIndex = 10;
            // 
            // txtYearLevel
            // 
            this.txtYearLevel.Location = new System.Drawing.Point(337, 112);
            this.txtYearLevel.Name = "txtYearLevel";
            this.txtYearLevel.Size = new System.Drawing.Size(194, 22);
            this.txtYearLevel.TabIndex = 11;
            // 
            // cboPrograms
            // 
            this.cboPrograms.FormattingEnabled = true;
            this.cboPrograms.Location = new System.Drawing.Point(337, 51);
            this.cboPrograms.Name = "cboPrograms";
            this.cboPrograms.Size = new System.Drawing.Size(347, 24);
            this.cboPrograms.TabIndex = 12;
            this.cboPrograms.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(337, 142);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(347, 22);
            this.dateTimePicker1.TabIndex = 13;
            this.dateTimePicker1.Value = new System.DateTime(2025, 4, 4, 13, 44, 0, 0);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.Desktop;
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.Location = new System.Drawing.Point(713, 23);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(208, 43);
            this.button1.TabIndex = 14;
            this.button1.Text = "Submit";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.button2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button2.Location = new System.Drawing.Point(713, 72);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(208, 43);
            this.button2.TabIndex = 15;
            this.button2.Text = "New / Cancel";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.button3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.button3.Location = new System.Drawing.Point(62, 192);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(93, 35);
            this.button3.TabIndex = 16;
            this.button3.Text = "Browse";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click_1);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(9, 257);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(104, 16);
            this.label7.TabIndex = 17;
            this.label7.Text = "Course Number:";
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(119, 254);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(347, 22);
            this.textBox5.TabIndex = 18;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(9, 289);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(89, 16);
            this.label8.TabIndex = 19;
            this.label8.Text = "Course Code:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(9, 319);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(91, 16);
            this.label9.TabIndex = 20;
            this.label9.Text = "Course Desc.:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(9, 350);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(80, 16);
            this.label10.TabIndex = 21;
            this.label10.Text = "Unit Lecture:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(9, 380);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(101, 16);
            this.label11.TabIndex = 22;
            this.label11.Text = "Unit Laboratory:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(9, 411);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(41, 16);
            this.label12.TabIndex = 23;
            this.label12.Text = "Time:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(9, 442);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(35, 16);
            this.label13.TabIndex = 24;
            this.label13.Text = "Day:";
            // 
            // txtCourseCode
            // 
            this.txtCourseCode.Location = new System.Drawing.Point(119, 286);
            this.txtCourseCode.Name = "txtCourseCode";
            this.txtCourseCode.Size = new System.Drawing.Size(347, 22);
            this.txtCourseCode.TabIndex = 25;
            // 
            // txtCourseDesc
            // 
            this.txtCourseDesc.Location = new System.Drawing.Point(119, 316);
            this.txtCourseDesc.Name = "txtCourseDesc";
            this.txtCourseDesc.Size = new System.Drawing.Size(347, 22);
            this.txtCourseDesc.TabIndex = 26;
            // 
            // txtUnitLec
            // 
            this.txtUnitLec.Location = new System.Drawing.Point(119, 347);
            this.txtUnitLec.Name = "txtUnitLec";
            this.txtUnitLec.Size = new System.Drawing.Size(347, 22);
            this.txtUnitLec.TabIndex = 27;
            // 
            // txtUnitLab
            // 
            this.txtUnitLab.Location = new System.Drawing.Point(119, 380);
            this.txtUnitLab.Name = "txtUnitLab";
            this.txtUnitLab.Size = new System.Drawing.Size(347, 22);
            this.txtUnitLab.TabIndex = 28;
            // 
            // txtTime
            // 
            this.txtTime.Location = new System.Drawing.Point(119, 411);
            this.txtTime.Name = "txtTime";
            this.txtTime.Size = new System.Drawing.Size(347, 22);
            this.txtTime.TabIndex = 29;
            // 
            // txtDay
            // 
            this.txtDay.Location = new System.Drawing.Point(119, 442);
            this.txtDay.Name = "txtDay";
            this.txtDay.Size = new System.Drawing.Size(347, 22);
            this.txtDay.TabIndex = 30;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(500, 232);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(78, 16);
            this.label14.TabIndex = 31;
            this.label14.Text = "Credit Units:";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(500, 260);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(139, 16);
            this.label15.TabIndex = 32;
            this.label15.Text = "Total Number of Units:";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(500, 292);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(102, 16);
            this.label16.TabIndex = 33;
            this.label16.Text = "Laboratory Fee:";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(500, 322);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(111, 16);
            this.label17.TabIndex = 34;
            this.label17.Text = "Total Tuition Fee:";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(500, 353);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(150, 16);
            this.label18.TabIndex = 35;
            this.label18.Text = "Total Miscellanous Fee:";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(500, 386);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(100, 16);
            this.label19.TabIndex = 36;
            this.label19.Text = "Cisco Lab. Fee:";
            this.label19.Click += new System.EventHandler(this.label19_Click);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(500, 417);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(120, 16);
            this.label20.TabIndex = 37;
            this.label20.Text = "Exam Booklet Fee:";
            this.label20.Click += new System.EventHandler(this.label20_Click);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(500, 448);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(144, 16);
            this.label21.TabIndex = 38;
            this.label21.Text = "Total Tuition and Fees:";
            // 
            // txtCreditUnits
            // 
            this.txtCreditUnits.Location = new System.Drawing.Point(656, 232);
            this.txtCreditUnits.Name = "txtCreditUnits";
            this.txtCreditUnits.Size = new System.Drawing.Size(265, 22);
            this.txtCreditUnits.TabIndex = 39;
            // 
            // txtUnitsInput
            // 
            this.txtUnitsInput.Location = new System.Drawing.Point(656, 260);
            this.txtUnitsInput.Name = "txtUnitsInput";
            this.txtUnitsInput.Size = new System.Drawing.Size(265, 22);
            this.txtUnitsInput.TabIndex = 40;
            // 
            // txtCompLabInput
            // 
            this.txtCompLabInput.Location = new System.Drawing.Point(656, 289);
            this.txtCompLabInput.Name = "txtCompLabInput";
            this.txtCompLabInput.Size = new System.Drawing.Size(265, 22);
            this.txtCompLabInput.TabIndex = 41;
            this.txtCompLabInput.TextChanged += new System.EventHandler(this.textBox14_TextChanged);
            // 
            // txtTuitionInput
            // 
            this.txtTuitionInput.Location = new System.Drawing.Point(656, 317);
            this.txtTuitionInput.Name = "txtTuitionInput";
            this.txtTuitionInput.Size = new System.Drawing.Size(265, 22);
            this.txtTuitionInput.TabIndex = 42;
            // 
            // txtMiscFeeInput
            // 
            this.txtMiscFeeInput.Location = new System.Drawing.Point(656, 347);
            this.txtMiscFeeInput.Name = "txtMiscFeeInput";
            this.txtMiscFeeInput.Size = new System.Drawing.Size(265, 22);
            this.txtMiscFeeInput.TabIndex = 43;
            // 
            // txtCiscoInput
            // 
            this.txtCiscoInput.Location = new System.Drawing.Point(656, 380);
            this.txtCiscoInput.Name = "txtCiscoInput";
            this.txtCiscoInput.Size = new System.Drawing.Size(265, 22);
            this.txtCiscoInput.TabIndex = 44;
            // 
            // txtBookletInput
            // 
            this.txtBookletInput.Location = new System.Drawing.Point(656, 411);
            this.txtBookletInput.Name = "txtBookletInput";
            this.txtBookletInput.Size = new System.Drawing.Size(265, 22);
            this.txtBookletInput.TabIndex = 45;
            // 
            // txtGrandTotalInput
            // 
            this.txtGrandTotalInput.Location = new System.Drawing.Point(656, 442);
            this.txtGrandTotalInput.Name = "txtGrandTotalInput";
            this.txtGrandTotalInput.Size = new System.Drawing.Size(265, 22);
            this.txtGrandTotalInput.TabIndex = 46;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 490);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(909, 212);
            this.dataGridView1.TabIndex = 55;
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Location = new System.Drawing.Point(9, 735);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(111, 16);
            this.label30.TabIndex = 63;
            this.label30.Text = "Total Tuition Fee:";
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(9, 769);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(150, 16);
            this.label31.TabIndex = 64;
            this.label31.Text = "Total Miscellanous Fee:";
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(9, 799);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(121, 16);
            this.label32.TabIndex = 65;
            this.label32.Text = "Other School Fees:";
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Location = new System.Drawing.Point(52, 831);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(155, 16);
            this.label33.TabIndex = 66;
            this.label33.Text = "Comuter Laboratory Fee:";
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Location = new System.Drawing.Point(52, 862);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(106, 16);
            this.label34.TabIndex = 67;
            this.label34.Text = "CISCO Lab. Fee:";
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Location = new System.Drawing.Point(52, 895);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(120, 16);
            this.label35.TabIndex = 68;
            this.label35.Text = "Exam Booklet Fee:";
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Location = new System.Drawing.Point(9, 926);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(155, 16);
            this.label36.TabIndex = 69;
            this.label36.Text = "Total Other School Fees:";
            // 
            // txtTotalTuition
            // 
            this.txtTotalTuition.Location = new System.Drawing.Point(133, 732);
            this.txtTotalTuition.Name = "txtTotalTuition";
            this.txtTotalTuition.Size = new System.Drawing.Size(270, 22);
            this.txtTotalTuition.TabIndex = 70;
            // 
            // txtTotalMiscFee
            // 
            this.txtTotalMiscFee.Location = new System.Drawing.Point(165, 766);
            this.txtTotalMiscFee.Name = "txtTotalMiscFee";
            this.txtTotalMiscFee.Size = new System.Drawing.Size(238, 22);
            this.txtTotalMiscFee.TabIndex = 71;
            // 
            // txtComputerLabFeeDisplay
            // 
            this.txtComputerLabFeeDisplay.Location = new System.Drawing.Point(213, 825);
            this.txtComputerLabFeeDisplay.Name = "txtComputerLabFeeDisplay";
            this.txtComputerLabFeeDisplay.Size = new System.Drawing.Size(190, 22);
            this.txtComputerLabFeeDisplay.TabIndex = 72;
            // 
            // txtCiscoLabFeeDisplay
            // 
            this.txtCiscoLabFeeDisplay.Location = new System.Drawing.Point(213, 859);
            this.txtCiscoLabFeeDisplay.Name = "txtCiscoLabFeeDisplay";
            this.txtCiscoLabFeeDisplay.Size = new System.Drawing.Size(190, 22);
            this.txtCiscoLabFeeDisplay.TabIndex = 73;
            // 
            // txtExamBookletDisplay
            // 
            this.txtExamBookletDisplay.Location = new System.Drawing.Point(213, 895);
            this.txtExamBookletDisplay.Name = "txtExamBookletDisplay";
            this.txtExamBookletDisplay.Size = new System.Drawing.Size(190, 22);
            this.txtExamBookletDisplay.TabIndex = 74;
            // 
            // txtTotalOtherFees
            // 
            this.txtTotalOtherFees.Location = new System.Drawing.Point(213, 926);
            this.txtTotalOtherFees.Name = "txtTotalOtherFees";
            this.txtTotalOtherFees.Size = new System.Drawing.Size(190, 22);
            this.txtTotalOtherFees.TabIndex = 75;
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Location = new System.Drawing.Point(456, 732);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(139, 16);
            this.label37.TabIndex = 76;
            this.label37.Text = "Total Number of Units:";
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.Location = new System.Drawing.Point(456, 769);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(144, 16);
            this.label38.TabIndex = 77;
            this.label38.Text = "Total Tuition and Fees:";
            // 
            // txtTotalUnits
            // 
            this.txtTotalUnits.Location = new System.Drawing.Point(601, 732);
            this.txtTotalUnits.Name = "txtTotalUnits";
            this.txtTotalUnits.Size = new System.Drawing.Size(320, 22);
            this.txtTotalUnits.TabIndex = 78;
            // 
            // txtGrandTotalBottom
            // 
            this.txtGrandTotalBottom.Location = new System.Drawing.Point(601, 763);
            this.txtGrandTotalBottom.Name = "txtGrandTotalBottom";
            this.txtGrandTotalBottom.Size = new System.Drawing.Size(320, 22);
            this.txtGrandTotalBottom.TabIndex = 79;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.ClientSize = new System.Drawing.Size(939, 957);
            this.Controls.Add(this.txtGrandTotalBottom);
            this.Controls.Add(this.txtTotalUnits);
            this.Controls.Add(this.label38);
            this.Controls.Add(this.label37);
            this.Controls.Add(this.txtTotalOtherFees);
            this.Controls.Add(this.txtExamBookletDisplay);
            this.Controls.Add(this.txtCiscoLabFeeDisplay);
            this.Controls.Add(this.txtComputerLabFeeDisplay);
            this.Controls.Add(this.txtTotalMiscFee);
            this.Controls.Add(this.txtTotalTuition);
            this.Controls.Add(this.label36);
            this.Controls.Add(this.label35);
            this.Controls.Add(this.label34);
            this.Controls.Add(this.label33);
            this.Controls.Add(this.label32);
            this.Controls.Add(this.label31);
            this.Controls.Add(this.label30);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.txtGrandTotalInput);
            this.Controls.Add(this.txtBookletInput);
            this.Controls.Add(this.txtCiscoInput);
            this.Controls.Add(this.txtMiscFeeInput);
            this.Controls.Add(this.txtTuitionInput);
            this.Controls.Add(this.txtCompLabInput);
            this.Controls.Add(this.txtUnitsInput);
            this.Controls.Add(this.txtCreditUnits);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.txtDay);
            this.Controls.Add(this.txtTime);
            this.Controls.Add(this.txtUnitLab);
            this.Controls.Add(this.txtUnitLec);
            this.Controls.Add(this.txtCourseDesc);
            this.Controls.Add(this.txtCourseCode);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.cboPrograms);
            this.Controls.Add(this.txtYearLevel);
            this.Controls.Add(this.txtScholar);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtStudentNumber);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtStudentNumber;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtScholar;
        private System.Windows.Forms.TextBox txtYearLevel;
        private System.Windows.Forms.ComboBox cboPrograms;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtCourseCode;
        private System.Windows.Forms.TextBox txtCourseDesc;
        private System.Windows.Forms.TextBox txtUnitLec;
        private System.Windows.Forms.TextBox txtUnitLab;
        private System.Windows.Forms.TextBox txtTime;
        private System.Windows.Forms.TextBox txtDay;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txtCreditUnits;
        private System.Windows.Forms.TextBox txtUnitsInput;
        private System.Windows.Forms.TextBox txtCompLabInput;
        private System.Windows.Forms.TextBox txtTuitionInput;
        private System.Windows.Forms.TextBox txtMiscFeeInput;
        private System.Windows.Forms.TextBox txtCiscoInput;
        private System.Windows.Forms.TextBox txtBookletInput;
        private System.Windows.Forms.TextBox txtGrandTotalInput;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.TextBox txtTotalTuition;
        private System.Windows.Forms.TextBox txtTotalMiscFee;
        private System.Windows.Forms.TextBox txtComputerLabFeeDisplay;
        private System.Windows.Forms.TextBox txtCiscoLabFeeDisplay;
        private System.Windows.Forms.TextBox txtExamBookletDisplay;
        private System.Windows.Forms.TextBox txtTotalOtherFees;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.TextBox txtTotalUnits;
        private System.Windows.Forms.TextBox txtGrandTotalBottom;
    }
}

