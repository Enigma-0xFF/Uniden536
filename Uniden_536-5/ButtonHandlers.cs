using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Uniden_536_5
{
    public static class ButtonHandlers
    {
        public static void button1_Click_1(object sender, EventArgs e, SerialPort serialPort1) // SCAN
        {
            serialPort1.WriteLine("KEY,C,P\r");
        }
        public static void button2_Click_2(object sender, EventArgs e, SerialPort serialPort1) // VFO+
        {
            serialPort1.WriteLine("KEY,>,P\r");
        }
        public static void button3_Click_3(object sender, EventArgs e, SerialPort serialPort1) // VFO-
        {
            serialPort1.WriteLine("KEY,<,P\r");
        }
        public static void button4_Click_4(object sender, EventArgs e, SerialPort serialPort1) // Lockout
        {
            serialPort1.WriteLine("KEY,L,P\r");
        }
        public static void button5_Click_5(object sender, EventArgs e, SerialPort serialPort1) // volume
        {
            serialPort1.WriteLine("VOL,2\r");
        }
        public static void button6_Click_6(object sender, EventArgs e, SerialPort serialPort1) // VFO+
        {
            serialPort1.WriteLine("SQL,2\r");
        }
        public static void button7_Click_7(object sender, EventArgs e, SerialPort serialPort1) // button 1
        {
            serialPort1.WriteLine("KEY,1,P\r");
        }
        public static void button8_Click_8(object sender, EventArgs e, SerialPort serialPort1) // button 2 
        {
            serialPort1.WriteLine("KEY,2,P\r");
        }
        public static void button9_Click_9(object sender, EventArgs e, SerialPort serialPort1) // button 3
        {
            serialPort1.WriteLine("KEY,3,P\r");
        }
        public static void button10_Click_10(object sender, EventArgs e, SerialPort serialPort1) // button 4 
        {
            serialPort1.WriteLine("KEY,4,P\r");
        }
        public static void button11_Click_11(object sender, EventArgs e, SerialPort serialPort1) // button 5
        {
            serialPort1.WriteLine("KEY,5,P\r");
        }
        public static void button12_Click_12(object sender, EventArgs e, SerialPort serialPort1) // button 5
        {
            serialPort1.WriteLine("KEY,6,P\r");
        }
        public static void button13_Click_13(object sender, EventArgs e, SerialPort serialPort1) // button 5
        {
            serialPort1.WriteLine("KEY,7,P\r");
        }
        public static void button14_Click_14(object sender, EventArgs e, SerialPort serialPort1) // button 5
        {
            serialPort1.WriteLine("KEY,8,P\r");
        }
        public static void button15_Click_15(object sender, EventArgs e, SerialPort serialPort1) // button 5
        {
            serialPort1.WriteLine("KEY,9,P\r");
        }
        public static void button16_Click_16(object sender, EventArgs e, SerialPort serialPort1) // button 5
        {
            serialPort1.WriteLine("KEY,0,P\r");
        }
        public static void button17_Click_17(object sender, EventArgs e, SerialPort serialPort1) // button 5
        {
            serialPort1.WriteLine("KEY,.,P\r");
        }
        public static void button18_Click_18(object sender, EventArgs e, SerialPort serialPort1) // button 5
        {
            serialPort1.WriteLine("KEY,E,P\r");
        }
        public static void button19_Click_19(object sender, EventArgs e, SerialPort serialPort1) // button Function
        {
            serialPort1.WriteLine("KEY,F,P\r");
        }
        public static void button20_Click_20(object sender, EventArgs e, SerialPort serialPort1) // button Function
        {
            serialPort1.WriteLine("KEY,M,P\r");
        }
        public static void button21_Click_21(object sender, EventArgs e, SerialPort serialPort1) // button Function
        {
            serialPort1.WriteLine("KEY,C,P\r");
        }
        public static void button22_Click_22(object sender, EventArgs e, SerialPort serialPort1) // button Function
        {
            serialPort1.WriteLine("KEY,A,P\r");
        }
        public static void button23_Click_23(object sender, EventArgs e, SerialPort serialPort1) // button Function
        {
            serialPort1.WriteLine("KEY,B,P\r");
        }
    }
}
