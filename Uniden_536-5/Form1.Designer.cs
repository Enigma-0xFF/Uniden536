namespace Uniden_536_5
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
            this.components = new System.ComponentModel.Container();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.button1 = new System.Windows.Forms.Button();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setupToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.CboBox = new System.Windows.Forms.ToolStripComboBox();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.btnPlus = new System.Windows.Forms.Button();
            this.btnMinus = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button2 = new System.Windows.Forms.Button();
            this.chSQL = new System.Windows.Forms.CheckBox();
            this.btnFC = new System.Windows.Forms.Button();
            this.btnSQL = new System.Windows.Forms.Button();
            this.btnVOL = new System.Windows.Forms.Button();
            this.btnLO = new System.Windows.Forms.Button();
            this.txtDISP = new System.Windows.Forms.TextBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.Display = new System.Windows.Forms.GroupBox();
            this.txtFRQ = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnE = new System.Windows.Forms.Button();
            this.btnBOD = new System.Windows.Forms.Button();
            this.btn0 = new System.Windows.Forms.Button();
            this.btn9 = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.VFO = new System.Windows.Forms.GroupBox();
            this.btnSys = new System.Windows.Forms.Button();
            this.btnDep = new System.Windows.Forms.Button();
            this.btnCh = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.Display.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.VFO.SuspendLayout();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button1.Location = new System.Drawing.Point(47, 19);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(52, 24);
            this.button1.TabIndex = 5;
            this.button1.Text = "SCAN";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // setupToolStripMenuItem
            // 
            this.setupToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.CboBox});
            this.setupToolStripMenuItem.Name = "setupToolStripMenuItem";
            this.setupToolStripMenuItem.Size = new System.Drawing.Size(49, 20);
            this.setupToolStripMenuItem.Text = "Setup";
            // 
            // CboBox
            // 
            this.CboBox.Name = "CboBox";
            this.CboBox.Size = new System.Drawing.Size(75, 23);
            this.CboBox.Click += new System.EventHandler(this.CboBox_Click);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem1});
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(52, 20);
            this.aboutToolStripMenuItem.Text = "About";
            // 
            // aboutToolStripMenuItem1
            // 
            this.aboutToolStripMenuItem1.Name = "aboutToolStripMenuItem1";
            this.aboutToolStripMenuItem1.Size = new System.Drawing.Size(107, 22);
            this.aboutToolStripMenuItem1.Text = "About";
            this.aboutToolStripMenuItem1.Click += new System.EventHandler(this.aboutToolStripMenuItem1_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.None;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.setupToolStripMenuItem,
            this.aboutToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(146, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // btnPlus
            // 
            this.btnPlus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnPlus.Location = new System.Drawing.Point(105, 19);
            this.btnPlus.Name = "btnPlus";
            this.btnPlus.Size = new System.Drawing.Size(35, 24);
            this.btnPlus.TabIndex = 6;
            this.btnPlus.Text = "+";
            this.btnPlus.UseVisualStyleBackColor = true;
            this.btnPlus.Click += new System.EventHandler(this.btnPlus_Click);
            // 
            // btnMinus
            // 
            this.btnMinus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnMinus.Location = new System.Drawing.Point(6, 19);
            this.btnMinus.Name = "btnMinus";
            this.btnMinus.Size = new System.Drawing.Size(35, 24);
            this.btnMinus.TabIndex = 7;
            this.btnMinus.Text = "-";
            this.btnMinus.UseVisualStyleBackColor = true;
            this.btnMinus.Click += new System.EventHandler(this.btnMinus_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.chSQL);
            this.groupBox1.Controls.Add(this.btnFC);
            this.groupBox1.Controls.Add(this.btnSQL);
            this.groupBox1.Controls.Add(this.btnVOL);
            this.groupBox1.Controls.Add(this.btnLO);
            this.groupBox1.Location = new System.Drawing.Point(328, 217);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(459, 81);
            this.groupBox1.TabIndex = 8;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Controls";
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button2.Location = new System.Drawing.Point(4, 35);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(56, 23);
            this.button2.TabIndex = 12;
            this.button2.Text = "Menu";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // chSQL
            // 
            this.chSQL.AutoSize = true;
            this.chSQL.Checked = true;
            this.chSQL.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chSQL.Location = new System.Drawing.Point(351, 34);
            this.chSQL.Name = "chSQL";
            this.chSQL.Size = new System.Drawing.Size(77, 17);
            this.chSQL.TabIndex = 11;
            this.chSQL.Text = "SQUELCH";
            this.chSQL.UseVisualStyleBackColor = true;
            this.chSQL.CheckedChanged += new System.EventHandler(this.chSQL_CheckedChanged);
            // 
            // btnFC
            // 
            this.btnFC.BackColor = System.Drawing.Color.White;
            this.btnFC.Location = new System.Drawing.Point(186, 35);
            this.btnFC.Name = "btnFC";
            this.btnFC.Size = new System.Drawing.Size(54, 23);
            this.btnFC.TabIndex = 11;
            this.btnFC.Text = "Fc";
            this.btnFC.UseVisualStyleBackColor = false;
            this.btnFC.Click += new System.EventHandler(this.btnFC_Click);
            // 
            // btnSQL
            // 
            this.btnSQL.Location = new System.Drawing.Point(126, 34);
            this.btnSQL.Name = "btnSQL";
            this.btnSQL.Size = new System.Drawing.Size(54, 24);
            this.btnSQL.TabIndex = 10;
            this.btnSQL.Text = "SQL";
            this.btnSQL.UseVisualStyleBackColor = true;
            this.btnSQL.Click += new System.EventHandler(this.btnSQL_Click);
            // 
            // btnVOL
            // 
            this.btnVOL.Location = new System.Drawing.Point(66, 35);
            this.btnVOL.Name = "btnVOL";
            this.btnVOL.Size = new System.Drawing.Size(54, 23);
            this.btnVOL.TabIndex = 9;
            this.btnVOL.Text = "VOL.";
            this.btnVOL.UseVisualStyleBackColor = true;
            this.btnVOL.Click += new System.EventHandler(this.btnVOL_Click);
            // 
            // btnLO
            // 
            this.btnLO.BackColor = System.Drawing.Color.White;
            this.btnLO.Location = new System.Drawing.Point(246, 35);
            this.btnLO.Name = "btnLO";
            this.btnLO.Size = new System.Drawing.Size(52, 23);
            this.btnLO.TabIndex = 9;
            this.btnLO.Text = "L/O";
            this.btnLO.UseVisualStyleBackColor = false;
            this.btnLO.Click += new System.EventHandler(this.btnLO_Click);
            // 
            // txtDISP
            // 
            this.txtDISP.BackColor = System.Drawing.Color.Silver;
            this.txtDISP.Location = new System.Drawing.Point(6, 19);
            this.txtDISP.Multiline = true;
            this.txtDISP.Name = "txtDISP";
            this.txtDISP.Size = new System.Drawing.Size(153, 240);
            this.txtDISP.TabIndex = 9;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 250;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Display
            // 
            this.Display.Controls.Add(this.txtDISP);
            this.Display.Location = new System.Drawing.Point(6, 27);
            this.Display.Name = "Display";
            this.Display.Size = new System.Drawing.Size(167, 271);
            this.Display.TabIndex = 10;
            this.Display.TabStop = false;
            this.Display.Text = "Display";
            // 
            // txtFRQ
            // 
            this.txtFRQ.BackColor = System.Drawing.Color.Silver;
            this.txtFRQ.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtFRQ.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.txtFRQ.Location = new System.Drawing.Point(6, 19);
            this.txtFRQ.Multiline = true;
            this.txtFRQ.Name = "txtFRQ";
            this.txtFRQ.Size = new System.Drawing.Size(602, 86);
            this.txtFRQ.TabIndex = 11;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtFRQ);
            this.groupBox2.Location = new System.Drawing.Point(179, 27);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(614, 111);
            this.groupBox2.TabIndex = 12;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Frequency";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnE);
            this.groupBox3.Controls.Add(this.btnBOD);
            this.groupBox3.Controls.Add(this.btn0);
            this.groupBox3.Controls.Add(this.btn9);
            this.groupBox3.Controls.Add(this.btn1);
            this.groupBox3.Controls.Add(this.btn8);
            this.groupBox3.Controls.Add(this.btn2);
            this.groupBox3.Controls.Add(this.btn7);
            this.groupBox3.Controls.Add(this.btn3);
            this.groupBox3.Controls.Add(this.btn6);
            this.groupBox3.Controls.Add(this.btn4);
            this.groupBox3.Controls.Add(this.btn5);
            this.groupBox3.Location = new System.Drawing.Point(179, 156);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(134, 142);
            this.groupBox3.TabIndex = 13;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Dial";
            // 
            // btnE
            // 
            this.btnE.Location = new System.Drawing.Point(86, 107);
            this.btnE.Name = "btnE";
            this.btnE.Size = new System.Drawing.Size(28, 23);
            this.btnE.TabIndex = 25;
            this.btnE.Text = "E";
            this.btnE.UseVisualStyleBackColor = true;
            this.btnE.Click += new System.EventHandler(this.btnE_Click);
            // 
            // btnBOD
            // 
            this.btnBOD.Location = new System.Drawing.Point(18, 107);
            this.btnBOD.Name = "btnBOD";
            this.btnBOD.Size = new System.Drawing.Size(28, 23);
            this.btnBOD.TabIndex = 24;
            this.btnBOD.Text = ".";
            this.btnBOD.UseVisualStyleBackColor = true;
            this.btnBOD.Click += new System.EventHandler(this.btnBOD_Click);
            // 
            // btn0
            // 
            this.btn0.Location = new System.Drawing.Point(52, 107);
            this.btn0.Name = "btn0";
            this.btn0.Size = new System.Drawing.Size(28, 23);
            this.btn0.TabIndex = 23;
            this.btn0.Text = "0";
            this.btn0.UseVisualStyleBackColor = true;
            this.btn0.Click += new System.EventHandler(this.btn0_Click);
            // 
            // btn9
            // 
            this.btn9.Location = new System.Drawing.Point(86, 77);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(28, 23);
            this.btn9.TabIndex = 22;
            this.btn9.Text = "9";
            this.btn9.UseVisualStyleBackColor = true;
            this.btn9.Click += new System.EventHandler(this.btn9_Click);
            // 
            // btn1
            // 
            this.btn1.Location = new System.Drawing.Point(18, 19);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(28, 23);
            this.btn1.TabIndex = 14;
            this.btn1.Text = "1";
            this.btn1.UseVisualStyleBackColor = true;
            this.btn1.Click += new System.EventHandler(this.btn1_Click);
            // 
            // btn8
            // 
            this.btn8.Location = new System.Drawing.Point(52, 77);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(28, 23);
            this.btn8.TabIndex = 21;
            this.btn8.Text = "8";
            this.btn8.UseVisualStyleBackColor = true;
            this.btn8.Click += new System.EventHandler(this.btn8_Click);
            // 
            // btn2
            // 
            this.btn2.Location = new System.Drawing.Point(52, 19);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(28, 23);
            this.btn2.TabIndex = 15;
            this.btn2.Text = "2";
            this.btn2.UseVisualStyleBackColor = true;
            this.btn2.Click += new System.EventHandler(this.btn2_Click);
            // 
            // btn7
            // 
            this.btn7.Location = new System.Drawing.Point(18, 77);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(28, 23);
            this.btn7.TabIndex = 20;
            this.btn7.Text = "7";
            this.btn7.UseVisualStyleBackColor = true;
            this.btn7.Click += new System.EventHandler(this.btn7_Click);
            // 
            // btn3
            // 
            this.btn3.Location = new System.Drawing.Point(86, 19);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(28, 23);
            this.btn3.TabIndex = 16;
            this.btn3.Text = "3";
            this.btn3.UseVisualStyleBackColor = true;
            this.btn3.Click += new System.EventHandler(this.btn3_Click);
            // 
            // btn6
            // 
            this.btn6.Location = new System.Drawing.Point(86, 48);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(28, 23);
            this.btn6.TabIndex = 19;
            this.btn6.Text = "6";
            this.btn6.UseVisualStyleBackColor = true;
            this.btn6.Click += new System.EventHandler(this.btn6_Click);
            // 
            // btn4
            // 
            this.btn4.Location = new System.Drawing.Point(18, 48);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(28, 23);
            this.btn4.TabIndex = 17;
            this.btn4.Text = "4";
            this.btn4.UseVisualStyleBackColor = true;
            this.btn4.Click += new System.EventHandler(this.btn4_Click);
            // 
            // btn5
            // 
            this.btn5.Location = new System.Drawing.Point(52, 48);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(28, 23);
            this.btn5.TabIndex = 18;
            this.btn5.Text = "5";
            this.btn5.UseVisualStyleBackColor = true;
            this.btn5.Click += new System.EventHandler(this.btn5_Click);
            // 
            // VFO
            // 
            this.VFO.Controls.Add(this.btnMinus);
            this.VFO.Controls.Add(this.btnPlus);
            this.VFO.Controls.Add(this.button1);
            this.VFO.Location = new System.Drawing.Point(328, 156);
            this.VFO.Name = "VFO";
            this.VFO.Size = new System.Drawing.Size(149, 55);
            this.VFO.TabIndex = 14;
            this.VFO.TabStop = false;
            this.VFO.Text = "VFO";
            // 
            // btnSys
            // 
            this.btnSys.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnSys.Location = new System.Drawing.Point(509, 167);
            this.btnSys.Name = "btnSys";
            this.btnSys.Size = new System.Drawing.Size(77, 31);
            this.btnSys.TabIndex = 13;
            this.btnSys.Text = "System";
            this.btnSys.UseVisualStyleBackColor = true;
            this.btnSys.Click += new System.EventHandler(this.btnSys_Click);
            // 
            // btnDep
            // 
            this.btnDep.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnDep.Location = new System.Drawing.Point(592, 167);
            this.btnDep.Name = "btnDep";
            this.btnDep.Size = new System.Drawing.Size(77, 31);
            this.btnDep.TabIndex = 14;
            this.btnDep.Text = "Depart.";
            this.btnDep.UseVisualStyleBackColor = true;
            this.btnDep.Click += new System.EventHandler(this.btnDep_Click);
            // 
            // btnCh
            // 
            this.btnCh.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnCh.Location = new System.Drawing.Point(680, 167);
            this.btnCh.Name = "btnCh";
            this.btnCh.Size = new System.Drawing.Size(77, 31);
            this.btnCh.TabIndex = 15;
            this.btnCh.Text = "CH/Mod";
            this.btnCh.UseVisualStyleBackColor = true;
            this.btnCh.Click += new System.EventHandler(this.btnCh_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(803, 319);
            this.Controls.Add(this.btnCh);
            this.Controls.Add(this.VFO);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.btnDep);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.Display);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnSys);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "UNIDEN 536";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.Display.ResumeLayout(false);
            this.Display.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.VFO.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem setupToolStripMenuItem;
        private System.Windows.Forms.ToolStripComboBox CboBox;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.Button btnPlus;
        private System.Windows.Forms.Button btnMinus;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnLO;
        private System.Windows.Forms.Button btnSQL;
        private System.Windows.Forms.Button btnVOL;
        private System.Windows.Forms.CheckBox chSQL;
        private System.Windows.Forms.TextBox txtDISP;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.GroupBox Display;
        private System.Windows.Forms.TextBox txtFRQ;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.Button btnBOD;
        private System.Windows.Forms.Button btn0;
        private System.Windows.Forms.Button btnE;
        private System.Windows.Forms.GroupBox VFO;
        private System.Windows.Forms.Button btnFC;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnSys;
        private System.Windows.Forms.Button btnDep;
        private System.Windows.Forms.Button btnCh;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem1;
    }
}

