using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Uniden_536_5
{
    public static class CboBoxHandlers
    {

        public static void cboBox_SelectedIndexChanged(object sender, EventArgs e, SerialPort serialPort1, ToolStripComboBox CboBox) // trebalo pridat  ToolStripComboB
        {
            if (serialPort1.IsOpen)
                serialPort1.Close();

            serialPort1.PortName = CboBox.SelectedItem.ToString();
            serialPort1.BaudRate = 9600;

            try
            {
                serialPort1.Open();
                serialPort1.NewLine = "\r";
                MessageBox.Show("Pripojené k " + serialPort1.PortName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Chyba: " + ex.Message);
            }
        }

    }
}

