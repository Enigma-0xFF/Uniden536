using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Uniden_536_5
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
            string[] ports = SerialPort.GetPortNames();
            foreach (string port in ports)
            {
                CboBox.Items.Add(port);
            }
            CboBox.SelectedIndexChanged += (sender, e) => CboBoxHandlers.cboBox_SelectedIndexChanged(sender, e, serialPort1, CboBox);
        }



        private void CboBox_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            ButtonHandlers.button1_Click_1(sender, e, serialPort1);  
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            ButtonHandlers.button2_Click_2(sender, e, serialPort1);
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            ButtonHandlers.button3_Click_3(sender, e, serialPort1);
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLO_Click(object sender, EventArgs e)
        {
            ButtonHandlers.button4_Click_4(sender, e, serialPort1);
        }

        private void btnVOL_Click(object sender, EventArgs e)
        {
            ButtonHandlers.button5_Click_5(sender, e, serialPort1);
        }

        private void btnSQL_Click(object sender, EventArgs e)
        {
            ButtonHandlers.button6_Click_6(sender, e, serialPort1);
        }

        private void chSQL_CheckedChanged(object sender, EventArgs e)
        {
            if (chSQL.Checked)
            {
                serialPort1.WriteLine("SQL,2\r");
            }
            else
            { 
                serialPort1.WriteLine("SQL,0\r");
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen)
            {

                serialPort1.WriteLine("STS\r");
                string s = serialPort1.ReadExisting();
                string[] ss = s.Split(',');
                string zobraz = string.Join("\r\n", ss);
                string zobraz1 = zobraz.Replace("STS", "");
                string zobraz2 = zobraz1.Trim();
                txtDISP.Text = zobraz2;


                if (s.Length > 10) 
                {
                    if (s.Contains("Quick Search"))  //ss.Length > 17 &&
                    {
                        txtFRQ.Text = ss[8].ToString();   // 12 a 18 
                    }
                    else if (s.Contains("MHz"))  ///ss.Length > 18 && 
                    {
                        txtFRQ.Text = ss[14].ToString();
                    }
                }
            }
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            ButtonHandlers.button7_Click_7(sender, e, serialPort1);
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            ButtonHandlers.button8_Click_8(sender, e, serialPort1);
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            ButtonHandlers.button9_Click_9(sender, e, serialPort1);
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            ButtonHandlers.button10_Click_10(sender, e, serialPort1);
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            ButtonHandlers.button11_Click_11(sender, e, serialPort1);
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            ButtonHandlers.button12_Click_12(sender, e, serialPort1);
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            ButtonHandlers.button13_Click_13(sender, e, serialPort1);
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            ButtonHandlers.button14_Click_14(sender, e, serialPort1);
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            ButtonHandlers.button15_Click_15(sender, e, serialPort1);
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            ButtonHandlers.button16_Click_16(sender, e, serialPort1);
        }

        private void btnBOD_Click(object sender, EventArgs e)
        {
            ButtonHandlers.button17_Click_17(sender, e, serialPort1);
        }

        private void btnE_Click(object sender, EventArgs e)
        {
            ButtonHandlers.button18_Click_18(sender, e, serialPort1);
        }

        private void btnFC_Click(object sender, EventArgs e)
        {
            ButtonHandlers.button19_Click_19(sender, e, serialPort1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ButtonHandlers.button20_Click_20(sender, e, serialPort1);
        }

        private void btnSys_Click(object sender, EventArgs e)
        {
            ButtonHandlers.button22_Click_22(sender, e, serialPort1);
        }

        private void btnCh_Click(object sender, EventArgs e)
        {
            ButtonHandlers.button21_Click_21(sender, e, serialPort1);  // button CHAN/MOD
        }

        private void btnDep_Click(object sender, EventArgs e)
        {
            ButtonHandlers.button23_Click_23(sender, e, serialPort1);  // button DEPARTMENT
        }

        private void aboutToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            About okno = new About();
            okno.ShowDialog();
        }
    }
}
