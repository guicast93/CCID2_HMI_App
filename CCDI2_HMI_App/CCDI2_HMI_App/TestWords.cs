using System;
using System.Drawing;
using System.Windows.Forms;
using libplctag;

namespace CCDI2_HMI_App
{
    public partial class TestWords : Form
    {
        private Tag wordsTag;
        private bool plcDisconnectNoticeOpen;

        public TestWords()
        {
            InitializeComponent();
        }

        private void Alarms_Load(object sender, EventArgs e)
        {
            PollTimer.Enabled = true;
        }

        private Tag CreateWordsTag()
        {
            var tag = new Tag()
            {
                Name = "N7:200",
                ElementCount = 13,                 // N7:200 → N7:212
                Gateway = Properties.Settings.Default.IPAddress,
                PlcType = PlcType.MicroLogix,
                Protocol = Protocol.ab_eip,
                Timeout = TimeSpan.FromSeconds(5)
            };
            tag.Initialize();
            return tag;
        }

        private void ClearWordValues()
        {
            N200B0Label.Text = "—";
            N200B0Label.BackColor = Color.Transparent;
            N200B1Label.Text = "—";
            N200B1Label.BackColor = Color.Transparent;
            N200B2Label.Text = "—";
            N200B2Label.BackColor = Color.Transparent;
            N200B3Label.Text = "—";
            N200B3Label.BackColor = Color.Transparent;
            N200B4Label.Text = "—";
            N200B4Label.BackColor = Color.Transparent;
            N200B5Label.Text = "—";
            N200B5Label.BackColor = Color.Transparent;
            N200B6Label.Text = "—";
            N200B6Label.BackColor = Color.Transparent;
            N200B7Label.Text = "—";
            N200B7Label.BackColor = Color.Transparent;
            N200B8Label.Text = "—";
            N200B8Label.BackColor = Color.Transparent;
            N200B9Label.Text = "—";
            N200B9Label.BackColor = Color.Transparent;
            N200B10Label.Text = "—";
            N200B10Label.BackColor = Color.Transparent;
            N200B11Label.Text = "—";
            N200B11Label.BackColor = Color.Transparent;
            N200B12Label.Text = "—";
            N200B12Label.BackColor = Color.Transparent;
            N200B13Label.Text = "—";
            N200B13Label.BackColor = Color.Transparent;
            N200B14Label.Text = "—";
            N200B14Label.BackColor = Color.Transparent;
            N200B15Label.Text = "—";
            N200B15Label.BackColor = Color.Transparent;
            N201B0Label.Text = "—";
            N201B0Label.BackColor = Color.Transparent;
            N201B1Label.Text = "—";
            N201B1Label.BackColor = Color.Transparent;
            N201B2Label.Text = "—";
            N201B2Label.BackColor = Color.Transparent;
            N201B3Label.Text = "—";
            N201B3Label.BackColor = Color.Transparent;
            N201B4Label.Text = "—";
            N201B4Label.BackColor = Color.Transparent;
            N201B5Label.Text = "—";
            N201B5Label.BackColor = Color.Transparent;
            N201B6Label.Text = "—";
            N201B6Label.BackColor = Color.Transparent;
            N201B7Label.Text = "—";
            N201B7Label.BackColor = Color.Transparent;
            N201B8Label.Text = "—";
            N201B8Label.BackColor = Color.Transparent;
            N201B9Label.Text = "—";
            N201B9Label.BackColor = Color.Transparent;
            N201B10Label.Text = "—";
            N201B10Label.BackColor = Color.Transparent;
            N201B11Label.Text = "—";
            N201B11Label.BackColor = Color.Transparent;
            N201B12Label.Text = "—";
            N201B12Label.BackColor = Color.Transparent;
            N201B13Label.Text = "—";
            N201B13Label.BackColor = Color.Transparent;
            N201B14Label.Text = "—";
            N201B14Label.BackColor = Color.Transparent;
            N201B15Label.Text = "—";
            N201B15Label.BackColor = Color.Transparent;
            N202B0Label.Text = "—";
            N202B0Label.BackColor = Color.Transparent;
            N202B1Label.Text = "—";
            N202B1Label.BackColor = Color.Transparent;
            N202B2Label.Text = "—";
            N202B2Label.BackColor = Color.Transparent;
            N202B3Label.Text = "—";
            N202B3Label.BackColor = Color.Transparent;
            N202B4Label.Text = "—";
            N202B4Label.BackColor = Color.Transparent;
            N202B5Label.Text = "—";
            N202B5Label.BackColor = Color.Transparent;
            N202B6Label.Text = "—";
            N202B6Label.BackColor = Color.Transparent;
            N202B7Label.Text = "—";
            N202B7Label.BackColor = Color.Transparent;
            N202B8Label.Text = "—";
            N202B8Label.BackColor = Color.Transparent;
            N202B9Label.Text = "—";
            N202B9Label.BackColor = Color.Transparent;
            N202B10Label.Text = "—";
            N202B10Label.BackColor = Color.Transparent;
            N202B11Label.Text = "—";
            N202B11Label.BackColor = Color.Transparent;
            N202B12Label.Text = "—";
            N202B12Label.BackColor = Color.Transparent;
            N202B13Label.Text = "—";
            N202B13Label.BackColor = Color.Transparent;
            N202B14Label.Text = "—";
            N202B14Label.BackColor = Color.Transparent;
            N202B15Label.Text = "—";
            N202B15Label.BackColor = Color.Transparent;
            N203B0Label.Text = "—";
            N203B0Label.BackColor = Color.Transparent;
            N203B1Label.Text = "—";
            N203B1Label.BackColor = Color.Transparent;
            N203B2Label.Text = "—";
            N203B2Label.BackColor = Color.Transparent;
            N203B3Label.Text = "—";
            N203B3Label.BackColor = Color.Transparent;
            N203B4Label.Text = "—";
            N203B4Label.BackColor = Color.Transparent;
            N203B5Label.Text = "—";
            N203B5Label.BackColor = Color.Transparent;
            N203B6Label.Text = "—";
            N203B6Label.BackColor = Color.Transparent;
            N203B7Label.Text = "—";
            N203B7Label.BackColor = Color.Transparent;
            N203B8Label.Text = "—";
            N203B8Label.BackColor = Color.Transparent;
            N203B9Label.Text = "—";
            N203B9Label.BackColor = Color.Transparent;
            N203B10Label.Text = "—";
            N203B10Label.BackColor = Color.Transparent;
            N203B11Label.Text = "—";
            N203B11Label.BackColor = Color.Transparent;
            N203B12Label.Text = "—";
            N203B12Label.BackColor = Color.Transparent;
            N203B13Label.Text = "—";
            N203B13Label.BackColor = Color.Transparent;
            N203B14Label.Text = "—";
            N203B14Label.BackColor = Color.Transparent;
            N203B15Label.Text = "—";
            N203B15Label.BackColor = Color.Transparent;
            N204B0Label.Text = "—";
            N204B0Label.BackColor = Color.Transparent;
            N204B1Label.Text = "—";
            N204B1Label.BackColor = Color.Transparent;
            N204B2Label.Text = "—";
            N204B2Label.BackColor = Color.Transparent;
            N204B3Label.Text = "—";
            N204B3Label.BackColor = Color.Transparent;
            N204B4Label.Text = "—";
            N204B4Label.BackColor = Color.Transparent;
            N204B5Label.Text = "—";
            N204B5Label.BackColor = Color.Transparent;
            N204B6Label.Text = "—";
            N204B6Label.BackColor = Color.Transparent;
            N204B7Label.Text = "—";
            N204B7Label.BackColor = Color.Transparent;
            N204B8Label.Text = "—";
            N204B8Label.BackColor = Color.Transparent;
            N204B9Label.Text = "—";
            N204B9Label.BackColor = Color.Transparent;
            N204B10Label.Text = "—";
            N204B10Label.BackColor = Color.Transparent;
            N204B11Label.Text = "—";
            N204B11Label.BackColor = Color.Transparent;
            N204B12Label.Text = "—";
            N204B12Label.BackColor = Color.Transparent;
            N204B13Label.Text = "—";
            N204B13Label.BackColor = Color.Transparent;
            N204B14Label.Text = "—";
            N204B14Label.BackColor = Color.Transparent;
            N204B15Label.Text = "—";
            N204B15Label.BackColor = Color.Transparent;
            N205B0Label.Text = "—";
            N205B0Label.BackColor = Color.Transparent;
            N205B1Label.Text = "—";
            N205B1Label.BackColor = Color.Transparent;
            N205B2Label.Text = "—";
            N205B2Label.BackColor = Color.Transparent;
            N205B3Label.Text = "—";
            N205B3Label.BackColor = Color.Transparent;
            N205B4Label.Text = "—";
            N205B4Label.BackColor = Color.Transparent;
            N205B5Label.Text = "—";
            N205B5Label.BackColor = Color.Transparent;
            N205B6Label.Text = "—";
            N205B6Label.BackColor = Color.Transparent;
            N205B7Label.Text = "—";
            N205B7Label.BackColor = Color.Transparent;
            N205B8Label.Text = "—";
            N205B8Label.BackColor = Color.Transparent;
            N205B9Label.Text = "—";
            N205B9Label.BackColor = Color.Transparent;
            N205B10Label.Text = "—";
            N205B10Label.BackColor = Color.Transparent;
            N205B11Label.Text = "—";
            N205B11Label.BackColor = Color.Transparent;
            N205B12Label.Text = "—";
            N205B12Label.BackColor = Color.Transparent;
            N205B13Label.Text = "—";
            N205B13Label.BackColor = Color.Transparent;
            N205B14Label.Text = "—";
            N205B14Label.BackColor = Color.Transparent;
            N205B15Label.Text = "—";
            N205B15Label.BackColor = Color.Transparent;
            N206B0Label.Text = "—";
            N206B0Label.BackColor = Color.Transparent;
            N206B1Label.Text = "—";
            N206B1Label.BackColor = Color.Transparent;
            N206B2Label.Text = "—";
            N206B2Label.BackColor = Color.Transparent;
            N206B3Label.Text = "—";
            N206B3Label.BackColor = Color.Transparent;
            N206B4Label.Text = "—";
            N206B4Label.BackColor = Color.Transparent;
            N206B5Label.Text = "—";
            N206B5Label.BackColor = Color.Transparent;
            N206B6Label.Text = "—";
            N206B6Label.BackColor = Color.Transparent;
            N206B7Label.Text = "—";
            N206B7Label.BackColor = Color.Transparent;
            N206B8Label.Text = "—";
            N206B8Label.BackColor = Color.Transparent;
            N206B9Label.Text = "—";
            N206B9Label.BackColor = Color.Transparent;
            N206B10Label.Text = "—";
            N206B10Label.BackColor = Color.Transparent;
            N206B11Label.Text = "—";
            N206B11Label.BackColor = Color.Transparent;
            N206B12Label.Text = "—";
            N206B12Label.BackColor = Color.Transparent;
            N206B13Label.Text = "—";
            N206B13Label.BackColor = Color.Transparent;
            N206B14Label.Text = "—";
            N206B14Label.BackColor = Color.Transparent;
            N206B15Label.Text = "—";
            N206B15Label.BackColor = Color.Transparent;
            N207B0Label.Text = "—";
            N207B0Label.BackColor = Color.Transparent;
            N207B1Label.Text = "—";
            N207B1Label.BackColor = Color.Transparent;
            N207B2Label.Text = "—";
            N207B2Label.BackColor = Color.Transparent;
            N207B3Label.Text = "—";
            N207B3Label.BackColor = Color.Transparent;
            N207B4Label.Text = "—";
            N207B4Label.BackColor = Color.Transparent;
            N207B5Label.Text = "—";
            N207B5Label.BackColor = Color.Transparent;
            N207B6Label.Text = "—";
            N207B6Label.BackColor = Color.Transparent;
            N207B7Label.Text = "—";
            N207B7Label.BackColor = Color.Transparent;
            N207B8Label.Text = "—";
            N207B8Label.BackColor = Color.Transparent;
            N207B9Label.Text = "—";
            N207B9Label.BackColor = Color.Transparent;
            N207B10Label.Text = "—";
            N207B10Label.BackColor = Color.Transparent;
            N207B11Label.Text = "—";
            N207B11Label.BackColor = Color.Transparent;
            N207B12Label.Text = "—";
            N207B12Label.BackColor = Color.Transparent;
            N207B13Label.Text = "—";
            N207B13Label.BackColor = Color.Transparent;
            N207B14Label.Text = "—";
            N207B14Label.BackColor = Color.Transparent;
            N207B15Label.Text = "—";
            N207B15Label.BackColor = Color.Transparent;
            N208B0Label.Text = "—";
            N208B0Label.BackColor = Color.Transparent;
            N208B1Label.Text = "—";
            N208B1Label.BackColor = Color.Transparent;
            N208B2Label.Text = "—";
            N208B2Label.BackColor = Color.Transparent;
            N208B3Label.Text = "—";
            N208B3Label.BackColor = Color.Transparent;
            N208B4Label.Text = "—";
            N208B4Label.BackColor = Color.Transparent;
            N208B5Label.Text = "—";
            N208B5Label.BackColor = Color.Transparent;
            N208B6Label.Text = "—";
            N208B6Label.BackColor = Color.Transparent;
            N208B7Label.Text = "—";
            N208B7Label.BackColor = Color.Transparent;
            N208B8Label.Text = "—";
            N208B8Label.BackColor = Color.Transparent;
            N208B9Label.Text = "—";
            N208B9Label.BackColor = Color.Transparent;
            N208B10Label.Text = "—";
            N208B10Label.BackColor = Color.Transparent;
            N208B11Label.Text = "—";
            N208B11Label.BackColor = Color.Transparent;
            N208B12Label.Text = "—";
            N208B12Label.BackColor = Color.Transparent;
            N208B13Label.Text = "—";
            N208B13Label.BackColor = Color.Transparent;
            N208B14Label.Text = "—";
            N208B14Label.BackColor = Color.Transparent;
            N208B15Label.Text = "—";
            N208B15Label.BackColor = Color.Transparent;
            N209B0Label.Text = "—";
            N209B0Label.BackColor = Color.Transparent;
            N209B1Label.Text = "—";
            N209B1Label.BackColor = Color.Transparent;
            N209B2Label.Text = "—";
            N209B2Label.BackColor = Color.Transparent;
            N209B3Label.Text = "—";
            N209B3Label.BackColor = Color.Transparent;
            N209B4Label.Text = "—";
            N209B4Label.BackColor = Color.Transparent;
            N209B5Label.Text = "—";
            N209B5Label.BackColor = Color.Transparent;
            N209B6Label.Text = "—";
            N209B6Label.BackColor = Color.Transparent;
            N209B7Label.Text = "—";
            N209B7Label.BackColor = Color.Transparent;
            N209B8Label.Text = "—";
            N209B8Label.BackColor = Color.Transparent;
            N209B9Label.Text = "—";
            N209B9Label.BackColor = Color.Transparent;
            N209B10Label.Text = "—";
            N209B10Label.BackColor = Color.Transparent;
            N209B11Label.Text = "—";
            N209B11Label.BackColor = Color.Transparent;
            N209B12Label.Text = "—";
            N209B12Label.BackColor = Color.Transparent;
            N209B13Label.Text = "—";
            N209B13Label.BackColor = Color.Transparent;
            N209B14Label.Text = "—";
            N209B14Label.BackColor = Color.Transparent;
            N209B15Label.Text = "—";
            N209B15Label.BackColor = Color.Transparent;
            N210B0Label.Text = "—";
            N210B0Label.BackColor = Color.Transparent;
            N210B1Label.Text = "—";
            N210B1Label.BackColor = Color.Transparent;
            N210B2Label.Text = "—";
            N210B2Label.BackColor = Color.Transparent;
            N210B3Label.Text = "—";
            N210B3Label.BackColor = Color.Transparent;
            N210B4Label.Text = "—";
            N210B4Label.BackColor = Color.Transparent;
            N210B5Label.Text = "—";
            N210B5Label.BackColor = Color.Transparent;
            N210B6Label.Text = "—";
            N210B6Label.BackColor = Color.Transparent;
            N210B7Label.Text = "—";
            N210B7Label.BackColor = Color.Transparent;
            N210B8Label.Text = "—";
            N210B8Label.BackColor = Color.Transparent;
            N210B9Label.Text = "—";
            N210B9Label.BackColor = Color.Transparent;
            N210B10Label.Text = "—";
            N210B10Label.BackColor = Color.Transparent;
            N210B11Label.Text = "—";
            N210B11Label.BackColor = Color.Transparent;
            N210B12Label.Text = "—";
            N210B12Label.BackColor = Color.Transparent;
            N210B13Label.Text = "—";
            N210B13Label.BackColor = Color.Transparent;
            N210B14Label.Text = "—";
            N210B14Label.BackColor = Color.Transparent;
            N210B15Label.Text = "—";
            N210B15Label.BackColor = Color.Transparent;
            N211B0Label.Text = "—";
            N211B0Label.BackColor = Color.Transparent;
            N211B1Label.Text = "—";
            N211B1Label.BackColor = Color.Transparent;
            N211B2Label.Text = "—";
            N211B2Label.BackColor = Color.Transparent;
            N211B3Label.Text = "—";
            N211B3Label.BackColor = Color.Transparent;
            N211B4Label.Text = "—";
            N211B4Label.BackColor = Color.Transparent;
            N211B5Label.Text = "—";
            N211B5Label.BackColor = Color.Transparent;
            N211B6Label.Text = "—";
            N211B6Label.BackColor = Color.Transparent;
            N211B7Label.Text = "—";
            N211B7Label.BackColor = Color.Transparent;
            N211B8Label.Text = "—";
            N211B8Label.BackColor = Color.Transparent;
            N211B9Label.Text = "—";
            N211B9Label.BackColor = Color.Transparent;
            N211B10Label.Text = "—";
            N211B10Label.BackColor = Color.Transparent;
            N211B11Label.Text = "—";
            N211B11Label.BackColor = Color.Transparent;
            N211B12Label.Text = "—";
            N211B12Label.BackColor = Color.Transparent;
            N211B13Label.Text = "—";
            N211B13Label.BackColor = Color.Transparent;
            N211B14Label.Text = "—";
            N211B14Label.BackColor = Color.Transparent;
            N211B15Label.Text = "—";
            N211B15Label.BackColor = Color.Transparent;
            N212B0Label.Text = "—";
            N212B0Label.BackColor = Color.Transparent;
            N212B1Label.Text = "—";
            N212B1Label.BackColor = Color.Transparent;
            N212B2Label.Text = "—";
            N212B2Label.BackColor = Color.Transparent;
            N212B3Label.Text = "—";
            N212B3Label.BackColor = Color.Transparent;
            N212B4Label.Text = "—";
            N212B4Label.BackColor = Color.Transparent;
            N212B5Label.Text = "—";
            N212B5Label.BackColor = Color.Transparent;
            N212B6Label.Text = "—";
            N212B6Label.BackColor = Color.Transparent;
            N212B7Label.Text = "—";
            N212B7Label.BackColor = Color.Transparent;
            N212B8Label.Text = "—";
            N212B8Label.BackColor = Color.Transparent;
            N212B9Label.Text = "—";
            N212B9Label.BackColor = Color.Transparent;
            N212B10Label.Text = "—";
            N212B10Label.BackColor = Color.Transparent;
            N212B11Label.Text = "—";
            N212B11Label.BackColor = Color.Transparent;
            N212B12Label.Text = "—";
            N212B12Label.BackColor = Color.Transparent;
            N212B13Label.Text = "—";
            N212B13Label.BackColor = Color.Transparent;
            N212B14Label.Text = "—";
            N212B14Label.BackColor = Color.Transparent;
            N212B15Label.Text = "—";
            N212B15Label.BackColor = Color.Transparent;
        }

        // One popup per disconnect. The timer is already stopped before this runs.
        private void ShowPlcDisconnectedNotice()
        {
            if (plcDisconnectNoticeOpen)
                return;

            plcDisconnectNoticeOpen = true;
            try
            {
                IWin32Window owner = Form.ActiveForm ?? this;
                MessageBox.Show(
                    owner,
                    "Lost connection to the PLC.\r\n\r\nPress OK to acknowledge. Check the network and the IP address, then open this window again.",
                    "No PLC Connection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                plcDisconnectNoticeOpen = false;
            }
        }

        private void PollTimer_Tick(object sender, EventArgs e)
        {
            if (plcDisconnectNoticeOpen)
                return;

            try
            {
                if (wordsTag == null)
                    wordsTag = CreateWordsTag();

                if (wordsTag.GetStatus() != Status.Ok)
                {
                    PLCStatusLabel.Text = "No PLC Connection";
                    PLCStatusLabel.ForeColor = Color.Red;
                    PollTimer.Enabled = false;
                    ClearWordValues();

                    wordsTag.Dispose();
                    wordsTag = null;
                    ShowPlcDisconnectedNotice();
                    return;
                }

                PLCStatusLabel.Text = "PLC Connected";
                PLCStatusLabel.ForeColor = Color.LimeGreen;

                wordsTag.Read();

                // ---------- Words ----------
                short w200 = wordsTag.GetInt16(0);   // N7:200
                short w201 = wordsTag.GetInt16(2);   // N7:201
                short w202 = wordsTag.GetInt16(4);   // N7:202
                short w203 = wordsTag.GetInt16(6);   // N7:203
                short w204 = wordsTag.GetInt16(8);   // N7:204
                short w205 = wordsTag.GetInt16(10);   // N7:205
                short w206 = wordsTag.GetInt16(12);   // N7:206
                short w207 = wordsTag.GetInt16(14);   // N7:207
                short w208 = wordsTag.GetInt16(16);   // N7:208
                short w209 = wordsTag.GetInt16(18);   // N7:209
                short w210 = wordsTag.GetInt16(20);  // N7:210
                short w211 = wordsTag.GetInt16(22);  // N7:211
                short w212 = wordsTag.GetInt16(24);  // N7:212

                // ============================================================
                // N7:200
                // ============================================================

                // N7:200/0
                bool n200Bit0 = (w200 & (1 << 0)) != 0;
                N200B0Label.BackColor = n200Bit0 ? Color.LimeGreen : Color.Gray;
                N200B0Label.Text = n200Bit0 ? "1" : "0";

                // N7:200/1
                bool n200Bit1 = (w200 & (1 << 1)) != 0;
                N200B1Label.BackColor = n200Bit1 ? Color.LimeGreen : Color.Gray;
                N200B1Label.Text = n200Bit1 ? "1" : "0";

                // N7:200/2
                bool n200Bit2 = (w200 & (1 << 2)) != 0;
                N200B2Label.BackColor = n200Bit2 ? Color.LimeGreen : Color.Gray;
                N200B2Label.Text = n200Bit2 ? "1" : "0";

                // N7:200/3
                bool n200Bit3 = (w200 & (1 << 3)) != 0;
                N200B3Label.BackColor = n200Bit3 ? Color.LimeGreen : Color.Gray;
                N200B3Label.Text = n200Bit3 ? "1" : "0";

                // N7:200/4
                bool n200Bit4 = (w200 & (1 << 4)) != 0;
                N200B4Label.BackColor = n200Bit4 ? Color.LimeGreen : Color.Gray;
                N200B4Label.Text = n200Bit4 ? "1" : "0";

                // N7:200/5
                bool n200Bit5 = (w200 & (1 << 5)) != 0;
                N200B5Label.BackColor = n200Bit5 ? Color.LimeGreen : Color.Gray;
                N200B5Label.Text = n200Bit5 ? "1" : "0";

                // N7:200/6
                bool n200Bit6 = (w200 & (1 << 6)) != 0;
                N200B6Label.BackColor = n200Bit6 ? Color.LimeGreen : Color.Gray;
                N200B6Label.Text = n200Bit6 ? "1" : "0";

                // N7:200/7
                bool n200Bit7 = (w200 & (1 << 7)) != 0;
                N200B7Label.BackColor = n200Bit7 ? Color.LimeGreen : Color.Gray;
                N200B7Label.Text = n200Bit7 ? "1" : "0";

                // N7:200/8
                bool n200Bit8 = (w200 & (1 << 8)) != 0;
                N200B8Label.BackColor = n200Bit8 ? Color.LimeGreen : Color.Gray;
                N200B8Label.Text = n200Bit8 ? "1" : "0";

                // N7:200/9
                bool n200Bit9 = (w200 & (1 << 9)) != 0;
                N200B9Label.BackColor = n200Bit9 ? Color.LimeGreen : Color.Gray;
                N200B9Label.Text = n200Bit9 ? "1" : "0";

                // N7:200/10
                bool n200Bit10 = (w200 & (1 << 10)) != 0;
                N200B10Label.BackColor = n200Bit10 ? Color.LimeGreen : Color.Gray;
                N200B10Label.Text = n200Bit10 ? "1" : "0";

                // N7:200/11
                bool n200Bit11 = (w200 & (1 << 11)) != 0;
                N200B11Label.BackColor = n200Bit11 ? Color.LimeGreen : Color.Gray;
                N200B11Label.Text = n200Bit11 ? "1" : "0";

                // N7:200/12
                bool n200Bit12 = (w200 & (1 << 12)) != 0;
                N200B12Label.BackColor = n200Bit12 ? Color.LimeGreen : Color.Gray;
                N200B12Label.Text = n200Bit12 ? "1" : "0";

                // N7:200/13
                bool n200Bit13 = (w200 & (1 << 13)) != 0;
                N200B13Label.BackColor = n200Bit13 ? Color.LimeGreen : Color.Gray;
                N200B13Label.Text = n200Bit13 ? "1" : "0";

                // N7:200/14
                bool n200Bit14 = (w200 & (1 << 14)) != 0;
                N200B14Label.BackColor = n200Bit14 ? Color.LimeGreen : Color.Gray;
                N200B14Label.Text = n200Bit14 ? "1" : "0";

                // N7:200/15
                bool n200Bit15 = (w200 & (1 << 15)) != 0;
                N200B15Label.BackColor = n200Bit15 ? Color.LimeGreen : Color.Gray;
                N200B15Label.Text = n200Bit15 ? "1" : "0";


                // ============================================================
                // N7:201
                // ============================================================

                // N7:201/0
                bool n201Bit0 = (w201 & (1 << 0)) != 0;
                N201B0Label.BackColor = n201Bit0 ? Color.LimeGreen : Color.Gray;
                N201B0Label.Text = n201Bit0 ? "1" : "0";

                // N7:201/1
                bool n201Bit1 = (w201 & (1 << 1)) != 0;
                N201B1Label.BackColor = n201Bit1 ? Color.LimeGreen : Color.Gray;
                N201B1Label.Text = n201Bit1 ? "1" : "0";

                // N7:201/2
                bool n201Bit2 = (w201 & (1 << 2)) != 0;
                N201B2Label.BackColor = n201Bit2 ? Color.LimeGreen : Color.Gray;
                N201B2Label.Text = n201Bit2 ? "1" : "0";

                // N7:201/3
                bool n201Bit3 = (w201 & (1 << 3)) != 0;
                N201B3Label.BackColor = n201Bit3 ? Color.LimeGreen : Color.Gray;
                N201B3Label.Text = n201Bit3 ? "1" : "0";

                // N7:201/4
                bool n201Bit4 = (w201 & (1 << 4)) != 0;
                N201B4Label.BackColor = n201Bit4 ? Color.LimeGreen : Color.Gray;
                N201B4Label.Text = n201Bit4 ? "1" : "0";

                // N7:201/5
                bool n201Bit5 = (w201 & (1 << 5)) != 0;
                N201B5Label.BackColor = n201Bit5 ? Color.LimeGreen : Color.Gray;
                N201B5Label.Text = n201Bit5 ? "1" : "0";

                // N7:201/6
                bool n201Bit6 = (w201 & (1 << 6)) != 0;
                N201B6Label.BackColor = n201Bit6 ? Color.LimeGreen : Color.Gray;
                N201B6Label.Text = n201Bit6 ? "1" : "0";

                // N7:201/7
                bool n201Bit7 = (w201 & (1 << 7)) != 0;
                N201B7Label.BackColor = n201Bit7 ? Color.LimeGreen : Color.Gray;
                N201B7Label.Text = n201Bit7 ? "1" : "0";

                // N7:201/8
                bool n201Bit8 = (w201 & (1 << 8)) != 0;
                N201B8Label.BackColor = n201Bit8 ? Color.LimeGreen : Color.Gray;
                N201B8Label.Text = n201Bit8 ? "1" : "0";

                // N7:201/9
                bool n201Bit9 = (w201 & (1 << 9)) != 0;
                N201B9Label.BackColor = n201Bit9 ? Color.LimeGreen : Color.Gray;
                N201B9Label.Text = n201Bit9 ? "1" : "0";

                // N7:201/10
                bool n201Bit10 = (w201 & (1 << 10)) != 0;
                N201B10Label.BackColor = n201Bit10 ? Color.LimeGreen : Color.Gray;
                N201B10Label.Text = n201Bit10 ? "1" : "0";

                // N7:201/11
                bool n201Bit11 = (w201 & (1 << 11)) != 0;
                N201B11Label.BackColor = n201Bit11 ? Color.LimeGreen : Color.Gray;
                N201B11Label.Text = n201Bit11 ? "1" : "0";

                // N7:201/12
                bool n201Bit12 = (w201 & (1 << 12)) != 0;
                N201B12Label.BackColor = n201Bit12 ? Color.LimeGreen : Color.Gray;
                N201B12Label.Text = n201Bit12 ? "1" : "0";

                // N7:201/13
                bool n201Bit13 = (w201 & (1 << 13)) != 0;
                N201B13Label.BackColor = n201Bit13 ? Color.LimeGreen : Color.Gray;
                N201B13Label.Text = n201Bit13 ? "1" : "0";

                // N7:201/14
                bool n201Bit14 = (w201 & (1 << 14)) != 0;
                N201B14Label.BackColor = n201Bit14 ? Color.LimeGreen : Color.Gray;
                N201B14Label.Text = n201Bit14 ? "1" : "0";

                // N7:201/15
                bool n201Bit15 = (w201 & (1 << 15)) != 0;
                N201B15Label.BackColor = n201Bit15 ? Color.LimeGreen : Color.Gray;
                N201B15Label.Text = n201Bit15 ? "1" : "0";


                // ============================================================
                // N7:202
                // ============================================================

                // N7:202/0
                bool n202Bit0 = (w202 & (1 << 0)) != 0;
                N202B0Label.BackColor = n202Bit0 ? Color.LimeGreen : Color.Gray;
                N202B0Label.Text = n202Bit0 ? "1" : "0";

                // N7:202/1
                bool n202Bit1 = (w202 & (1 << 1)) != 0;
                N202B1Label.BackColor = n202Bit1 ? Color.LimeGreen : Color.Gray;
                N202B1Label.Text = n202Bit1 ? "1" : "0";

                // N7:202/2
                bool n202Bit2 = (w202 & (1 << 2)) != 0;
                N202B2Label.BackColor = n202Bit2 ? Color.LimeGreen : Color.Gray;
                N202B2Label.Text = n202Bit2 ? "1" : "0";

                // N7:202/3
                bool n202Bit3 = (w202 & (1 << 3)) != 0;
                N202B3Label.BackColor = n202Bit3 ? Color.LimeGreen : Color.Gray;
                N202B3Label.Text = n202Bit3 ? "1" : "0";

                // N7:202/4
                bool n202Bit4 = (w202 & (1 << 4)) != 0;
                N202B4Label.BackColor = n202Bit4 ? Color.LimeGreen : Color.Gray;
                N202B4Label.Text = n202Bit4 ? "1" : "0";

                // N7:202/5
                bool n202Bit5 = (w202 & (1 << 5)) != 0;
                N202B5Label.BackColor = n202Bit5 ? Color.LimeGreen : Color.Gray;
                N202B5Label.Text = n202Bit5 ? "1" : "0";

                // N7:202/6
                bool n202Bit6 = (w202 & (1 << 6)) != 0;
                N202B6Label.BackColor = n202Bit6 ? Color.LimeGreen : Color.Gray;
                N202B6Label.Text = n202Bit6 ? "1" : "0";

                // N7:202/7
                bool n202Bit7 = (w202 & (1 << 7)) != 0;
                N202B7Label.BackColor = n202Bit7 ? Color.LimeGreen : Color.Gray;
                N202B7Label.Text = n202Bit7 ? "1" : "0";

                // N7:202/8
                bool n202Bit8 = (w202 & (1 << 8)) != 0;
                N202B8Label.BackColor = n202Bit8 ? Color.LimeGreen : Color.Gray;
                N202B8Label.Text = n202Bit8 ? "1" : "0";

                // N7:202/9
                bool n202Bit9 = (w202 & (1 << 9)) != 0;
                N202B9Label.BackColor = n202Bit9 ? Color.LimeGreen : Color.Gray;
                N202B9Label.Text = n202Bit9 ? "1" : "0";

                // N7:202/10
                bool n202Bit10 = (w202 & (1 << 10)) != 0;
                N202B10Label.BackColor = n202Bit10 ? Color.LimeGreen : Color.Gray;
                N202B10Label.Text = n202Bit10 ? "1" : "0";

                // N7:202/11
                bool n202Bit11 = (w202 & (1 << 11)) != 0;
                N202B11Label.BackColor = n202Bit11 ? Color.LimeGreen : Color.Gray;
                N202B11Label.Text = n202Bit11 ? "1" : "0";

                // N7:202/12
                bool n202Bit12 = (w202 & (1 << 12)) != 0;
                N202B12Label.BackColor = n202Bit12 ? Color.LimeGreen : Color.Gray;
                N202B12Label.Text = n202Bit12 ? "1" : "0";

                // N7:202/13
                bool n202Bit13 = (w202 & (1 << 13)) != 0;
                N202B13Label.BackColor = n202Bit13 ? Color.LimeGreen : Color.Gray;
                N202B13Label.Text = n202Bit13 ? "1" : "0";

                // N7:202/14
                bool n202Bit14 = (w202 & (1 << 14)) != 0;
                N202B14Label.BackColor = n202Bit14 ? Color.LimeGreen : Color.Gray;
                N202B14Label.Text = n202Bit14 ? "1" : "0";

                // N7:202/15
                bool n202Bit15 = (w202 & (1 << 15)) != 0;
                N202B15Label.BackColor = n202Bit15 ? Color.LimeGreen : Color.Gray;
                N202B15Label.Text = n202Bit15 ? "1" : "0";


                // ============================================================
                // N7:203
                // ============================================================

                // N7:203/0
                bool n203Bit0 = (w203 & (1 << 0)) != 0;
                N203B0Label.BackColor = n203Bit0 ? Color.LimeGreen : Color.Gray;
                N203B0Label.Text = n203Bit0 ? "1" : "0";

                // N7:203/1
                bool n203Bit1 = (w203 & (1 << 1)) != 0;
                N203B1Label.BackColor = n203Bit1 ? Color.LimeGreen : Color.Gray;
                N203B1Label.Text = n203Bit1 ? "1" : "0";

                // N7:203/2
                bool n203Bit2 = (w203 & (1 << 2)) != 0;
                N203B2Label.BackColor = n203Bit2 ? Color.LimeGreen : Color.Gray;
                N203B2Label.Text = n203Bit2 ? "1" : "0";

                // N7:203/3
                bool n203Bit3 = (w203 & (1 << 3)) != 0;
                N203B3Label.BackColor = n203Bit3 ? Color.LimeGreen : Color.Gray;
                N203B3Label.Text = n203Bit3 ? "1" : "0";

                // N7:203/4
                bool n203Bit4 = (w203 & (1 << 4)) != 0;
                N203B4Label.BackColor = n203Bit4 ? Color.LimeGreen : Color.Gray;
                N203B4Label.Text = n203Bit4 ? "1" : "0";

                // N7:203/5
                bool n203Bit5 = (w203 & (1 << 5)) != 0;
                N203B5Label.BackColor = n203Bit5 ? Color.LimeGreen : Color.Gray;
                N203B5Label.Text = n203Bit5 ? "1" : "0";

                // N7:203/6
                bool n203Bit6 = (w203 & (1 << 6)) != 0;
                N203B6Label.BackColor = n203Bit6 ? Color.LimeGreen : Color.Gray;
                N203B6Label.Text = n203Bit6 ? "1" : "0";

                // N7:203/7
                bool n203Bit7 = (w203 & (1 << 7)) != 0;
                N203B7Label.BackColor = n203Bit7 ? Color.LimeGreen : Color.Gray;
                N203B7Label.Text = n203Bit7 ? "1" : "0";

                // N7:203/8
                bool n203Bit8 = (w203 & (1 << 8)) != 0;
                N203B8Label.BackColor = n203Bit8 ? Color.LimeGreen : Color.Gray;
                N203B8Label.Text = n203Bit8 ? "1" : "0";

                // N7:203/9
                bool n203Bit9 = (w203 & (1 << 9)) != 0;
                N203B9Label.BackColor = n203Bit9 ? Color.LimeGreen : Color.Gray;
                N203B9Label.Text = n203Bit9 ? "1" : "0";

                // N7:203/10
                bool n203Bit10 = (w203 & (1 << 10)) != 0;
                N203B10Label.BackColor = n203Bit10 ? Color.LimeGreen : Color.Gray;
                N203B10Label.Text = n203Bit10 ? "1" : "0";

                // N7:203/11
                bool n203Bit11 = (w203 & (1 << 11)) != 0;
                N203B11Label.BackColor = n203Bit11 ? Color.LimeGreen : Color.Gray;
                N203B11Label.Text = n203Bit11 ? "1" : "0";

                // N7:203/12
                bool n203Bit12 = (w203 & (1 << 12)) != 0;
                N203B12Label.BackColor = n203Bit12 ? Color.LimeGreen : Color.Gray;
                N203B12Label.Text = n203Bit12 ? "1" : "0";

                // N7:203/13
                bool n203Bit13 = (w203 & (1 << 13)) != 0;
                N203B13Label.BackColor = n203Bit13 ? Color.LimeGreen : Color.Gray;
                N203B13Label.Text = n203Bit13 ? "1" : "0";

                // N7:203/14
                bool n203Bit14 = (w203 & (1 << 14)) != 0;
                N203B14Label.BackColor = n203Bit14 ? Color.LimeGreen : Color.Gray;
                N203B14Label.Text = n203Bit14 ? "1" : "0";

                // N7:203/15
                bool n203Bit15 = (w203 & (1 << 15)) != 0;
                N203B15Label.BackColor = n203Bit15 ? Color.LimeGreen : Color.Gray;
                N203B15Label.Text = n203Bit15 ? "1" : "0";


                // ============================================================
                // N7:204
                // ============================================================

                // N7:204/0
                bool n204Bit0 = (w204 & (1 << 0)) != 0;
                N204B0Label.BackColor = n204Bit0 ? Color.LimeGreen : Color.Gray;
                N204B0Label.Text = n204Bit0 ? "1" : "0";

                // N7:204/1
                bool n204Bit1 = (w204 & (1 << 1)) != 0;
                N204B1Label.BackColor = n204Bit1 ? Color.LimeGreen : Color.Gray;
                N204B1Label.Text = n204Bit1 ? "1" : "0";

                // N7:204/2
                bool n204Bit2 = (w204 & (1 << 2)) != 0;
                N204B2Label.BackColor = n204Bit2 ? Color.LimeGreen : Color.Gray;
                N204B2Label.Text = n204Bit2 ? "1" : "0";

                // N7:204/3
                bool n204Bit3 = (w204 & (1 << 3)) != 0;
                N204B3Label.BackColor = n204Bit3 ? Color.LimeGreen : Color.Gray;
                N204B3Label.Text = n204Bit3 ? "1" : "0";

                // N7:204/4
                bool n204Bit4 = (w204 & (1 << 4)) != 0;
                N204B4Label.BackColor = n204Bit4 ? Color.LimeGreen : Color.Gray;
                N204B4Label.Text = n204Bit4 ? "1" : "0";

                // N7:204/5
                bool n204Bit5 = (w204 & (1 << 5)) != 0;
                N204B5Label.BackColor = n204Bit5 ? Color.LimeGreen : Color.Gray;
                N204B5Label.Text = n204Bit5 ? "1" : "0";

                // N7:204/6
                bool n204Bit6 = (w204 & (1 << 6)) != 0;
                N204B6Label.BackColor = n204Bit6 ? Color.LimeGreen : Color.Gray;
                N204B6Label.Text = n204Bit6 ? "1" : "0";

                // N7:204/7
                bool n204Bit7 = (w204 & (1 << 7)) != 0;
                N204B7Label.BackColor = n204Bit7 ? Color.LimeGreen : Color.Gray;
                N204B7Label.Text = n204Bit7 ? "1" : "0";

                // N7:204/8
                bool n204Bit8 = (w204 & (1 << 8)) != 0;
                N204B8Label.BackColor = n204Bit8 ? Color.LimeGreen : Color.Gray;
                N204B8Label.Text = n204Bit8 ? "1" : "0";

                // N7:204/9
                bool n204Bit9 = (w204 & (1 << 9)) != 0;
                N204B9Label.BackColor = n204Bit9 ? Color.LimeGreen : Color.Gray;
                N204B9Label.Text = n204Bit9 ? "1" : "0";

                // N7:204/10
                bool n204Bit10 = (w204 & (1 << 10)) != 0;
                N204B10Label.BackColor = n204Bit10 ? Color.LimeGreen : Color.Gray;
                N204B10Label.Text = n204Bit10 ? "1" : "0";

                // N7:204/11
                bool n204Bit11 = (w204 & (1 << 11)) != 0;
                N204B11Label.BackColor = n204Bit11 ? Color.LimeGreen : Color.Gray;
                N204B11Label.Text = n204Bit11 ? "1" : "0";

                // N7:204/12
                bool n204Bit12 = (w204 & (1 << 12)) != 0;
                N204B12Label.BackColor = n204Bit12 ? Color.LimeGreen : Color.Gray;
                N204B12Label.Text = n204Bit12 ? "1" : "0";

                // N7:204/13
                bool n204Bit13 = (w204 & (1 << 13)) != 0;
                N204B13Label.BackColor = n204Bit13 ? Color.LimeGreen : Color.Gray;
                N204B13Label.Text = n204Bit13 ? "1" : "0";

                // N7:204/14
                bool n204Bit14 = (w204 & (1 << 14)) != 0;
                N204B14Label.BackColor = n204Bit14 ? Color.LimeGreen : Color.Gray;
                N204B14Label.Text = n204Bit14 ? "1" : "0";

                // N7:204/15
                bool n204Bit15 = (w204 & (1 << 15)) != 0;
                N204B15Label.BackColor = n204Bit15 ? Color.LimeGreen : Color.Gray;
                N204B15Label.Text = n204Bit15 ? "1" : "0";


                // ============================================================
                // N7:205
                // ============================================================

                // N7:205/0
                bool n205Bit0 = (w205 & (1 << 0)) != 0;
                N205B0Label.BackColor = n205Bit0 ? Color.LimeGreen : Color.Gray;
                N205B0Label.Text = n205Bit0 ? "1" : "0";

                // N7:205/1
                bool n205Bit1 = (w205 & (1 << 1)) != 0;
                N205B1Label.BackColor = n205Bit1 ? Color.LimeGreen : Color.Gray;
                N205B1Label.Text = n205Bit1 ? "1" : "0";

                // N7:205/2
                bool n205Bit2 = (w205 & (1 << 2)) != 0;
                N205B2Label.BackColor = n205Bit2 ? Color.LimeGreen : Color.Gray;
                N205B2Label.Text = n205Bit2 ? "1" : "0";

                // N7:205/3
                bool n205Bit3 = (w205 & (1 << 3)) != 0;
                N205B3Label.BackColor = n205Bit3 ? Color.LimeGreen : Color.Gray;
                N205B3Label.Text = n205Bit3 ? "1" : "0";

                // N7:205/4
                bool n205Bit4 = (w205 & (1 << 4)) != 0;
                N205B4Label.BackColor = n205Bit4 ? Color.LimeGreen : Color.Gray;
                N205B4Label.Text = n205Bit4 ? "1" : "0";

                // N7:205/5
                bool n205Bit5 = (w205 & (1 << 5)) != 0;
                N205B5Label.BackColor = n205Bit5 ? Color.LimeGreen : Color.Gray;
                N205B5Label.Text = n205Bit5 ? "1" : "0";

                // N7:205/6
                bool n205Bit6 = (w205 & (1 << 6)) != 0;
                N205B6Label.BackColor = n205Bit6 ? Color.LimeGreen : Color.Gray;
                N205B6Label.Text = n205Bit6 ? "1" : "0";

                // N7:205/7
                bool n205Bit7 = (w205 & (1 << 7)) != 0;
                N205B7Label.BackColor = n205Bit7 ? Color.LimeGreen : Color.Gray;
                N205B7Label.Text = n205Bit7 ? "1" : "0";

                // N7:205/8
                bool n205Bit8 = (w205 & (1 << 8)) != 0;
                N205B8Label.BackColor = n205Bit8 ? Color.LimeGreen : Color.Gray;
                N205B8Label.Text = n205Bit8 ? "1" : "0";

                // N7:205/9
                bool n205Bit9 = (w205 & (1 << 9)) != 0;
                N205B9Label.BackColor = n205Bit9 ? Color.LimeGreen : Color.Gray;
                N205B9Label.Text = n205Bit9 ? "1" : "0";

                // N7:205/10
                bool n205Bit10 = (w205 & (1 << 10)) != 0;
                N205B10Label.BackColor = n205Bit10 ? Color.LimeGreen : Color.Gray;
                N205B10Label.Text = n205Bit10 ? "1" : "0";

                // N7:205/11
                bool n205Bit11 = (w205 & (1 << 11)) != 0;
                N205B11Label.BackColor = n205Bit11 ? Color.LimeGreen : Color.Gray;
                N205B11Label.Text = n205Bit11 ? "1" : "0";

                // N7:205/12
                bool n205Bit12 = (w205 & (1 << 12)) != 0;
                N205B12Label.BackColor = n205Bit12 ? Color.LimeGreen : Color.Gray;
                N205B12Label.Text = n205Bit12 ? "1" : "0";

                // N7:205/13
                bool n205Bit13 = (w205 & (1 << 13)) != 0;
                N205B13Label.BackColor = n205Bit13 ? Color.LimeGreen : Color.Gray;
                N205B13Label.Text = n205Bit13 ? "1" : "0";

                // N7:205/14
                bool n205Bit14 = (w205 & (1 << 14)) != 0;
                N205B14Label.BackColor = n205Bit14 ? Color.LimeGreen : Color.Gray;
                N205B14Label.Text = n205Bit14 ? "1" : "0";

                // N7:205/15
                bool n205Bit15 = (w205 & (1 << 15)) != 0;
                N205B15Label.BackColor = n205Bit15 ? Color.LimeGreen : Color.Gray;
                N205B15Label.Text = n205Bit15 ? "1" : "0";


                // ============================================================
                // N7:206
                // ============================================================

                // N7:206/0
                bool n206Bit0 = (w206 & (1 << 0)) != 0;
                N206B0Label.BackColor = n206Bit0 ? Color.LimeGreen : Color.Gray;
                N206B0Label.Text = n206Bit0 ? "1" : "0";

                // N7:206/1
                bool n206Bit1 = (w206 & (1 << 1)) != 0;
                N206B1Label.BackColor = n206Bit1 ? Color.LimeGreen : Color.Gray;
                N206B1Label.Text = n206Bit1 ? "1" : "0";

                // N7:206/2
                bool n206Bit2 = (w206 & (1 << 2)) != 0;
                N206B2Label.BackColor = n206Bit2 ? Color.LimeGreen : Color.Gray;
                N206B2Label.Text = n206Bit2 ? "1" : "0";

                // N7:206/3
                bool n206Bit3 = (w206 & (1 << 3)) != 0;
                N206B3Label.BackColor = n206Bit3 ? Color.LimeGreen : Color.Gray;
                N206B3Label.Text = n206Bit3 ? "1" : "0";

                // N7:206/4
                bool n206Bit4 = (w206 & (1 << 4)) != 0;
                N206B4Label.BackColor = n206Bit4 ? Color.LimeGreen : Color.Gray;
                N206B4Label.Text = n206Bit4 ? "1" : "0";

                // N7:206/5
                bool n206Bit5 = (w206 & (1 << 5)) != 0;
                N206B5Label.BackColor = n206Bit5 ? Color.LimeGreen : Color.Gray;
                N206B5Label.Text = n206Bit5 ? "1" : "0";

                // N7:206/6
                bool n206Bit6 = (w206 & (1 << 6)) != 0;
                N206B6Label.BackColor = n206Bit6 ? Color.LimeGreen : Color.Gray;
                N206B6Label.Text = n206Bit6 ? "1" : "0";

                // N7:206/7
                bool n206Bit7 = (w206 & (1 << 7)) != 0;
                N206B7Label.BackColor = n206Bit7 ? Color.LimeGreen : Color.Gray;
                N206B7Label.Text = n206Bit7 ? "1" : "0";

                // N7:206/8
                bool n206Bit8 = (w206 & (1 << 8)) != 0;
                N206B8Label.BackColor = n206Bit8 ? Color.LimeGreen : Color.Gray;
                N206B8Label.Text = n206Bit8 ? "1" : "0";

                // N7:206/9
                bool n206Bit9 = (w206 & (1 << 9)) != 0;
                N206B9Label.BackColor = n206Bit9 ? Color.LimeGreen : Color.Gray;
                N206B9Label.Text = n206Bit9 ? "1" : "0";

                // N7:206/10
                bool n206Bit10 = (w206 & (1 << 10)) != 0;
                N206B10Label.BackColor = n206Bit10 ? Color.LimeGreen : Color.Gray;
                N206B10Label.Text = n206Bit10 ? "1" : "0";

                // N7:206/11
                bool n206Bit11 = (w206 & (1 << 11)) != 0;
                N206B11Label.BackColor = n206Bit11 ? Color.LimeGreen : Color.Gray;
                N206B11Label.Text = n206Bit11 ? "1" : "0";

                // N7:206/12
                bool n206Bit12 = (w206 & (1 << 12)) != 0;
                N206B12Label.BackColor = n206Bit12 ? Color.LimeGreen : Color.Gray;
                N206B12Label.Text = n206Bit12 ? "1" : "0";

                // N7:206/13
                bool n206Bit13 = (w206 & (1 << 13)) != 0;
                N206B13Label.BackColor = n206Bit13 ? Color.LimeGreen : Color.Gray;
                N206B13Label.Text = n206Bit13 ? "1" : "0";

                // N7:206/14
                bool n206Bit14 = (w206 & (1 << 14)) != 0;
                N206B14Label.BackColor = n206Bit14 ? Color.LimeGreen : Color.Gray;
                N206B14Label.Text = n206Bit14 ? "1" : "0";

                // N7:206/15
                bool n206Bit15 = (w206 & (1 << 15)) != 0;
                N206B15Label.BackColor = n206Bit15 ? Color.LimeGreen : Color.Gray;
                N206B15Label.Text = n206Bit15 ? "1" : "0";


                // ============================================================
                // N7:207
                // ============================================================

                // N7:207/0
                bool n207Bit0 = (w207 & (1 << 0)) != 0;
                N207B0Label.BackColor = n207Bit0 ? Color.LimeGreen : Color.Gray;
                N207B0Label.Text = n207Bit0 ? "1" : "0";

                // N7:207/1
                bool n207Bit1 = (w207 & (1 << 1)) != 0;
                N207B1Label.BackColor = n207Bit1 ? Color.LimeGreen : Color.Gray;
                N207B1Label.Text = n207Bit1 ? "1" : "0";

                // N7:207/2
                bool n207Bit2 = (w207 & (1 << 2)) != 0;
                N207B2Label.BackColor = n207Bit2 ? Color.LimeGreen : Color.Gray;
                N207B2Label.Text = n207Bit2 ? "1" : "0";

                // N7:207/3
                bool n207Bit3 = (w207 & (1 << 3)) != 0;
                N207B3Label.BackColor = n207Bit3 ? Color.LimeGreen : Color.Gray;
                N207B3Label.Text = n207Bit3 ? "1" : "0";

                // N7:207/4
                bool n207Bit4 = (w207 & (1 << 4)) != 0;
                N207B4Label.BackColor = n207Bit4 ? Color.LimeGreen : Color.Gray;
                N207B4Label.Text = n207Bit4 ? "1" : "0";

                // N7:207/5
                bool n207Bit5 = (w207 & (1 << 5)) != 0;
                N207B5Label.BackColor = n207Bit5 ? Color.LimeGreen : Color.Gray;
                N207B5Label.Text = n207Bit5 ? "1" : "0";

                // N7:207/6
                bool n207Bit6 = (w207 & (1 << 6)) != 0;
                N207B6Label.BackColor = n207Bit6 ? Color.LimeGreen : Color.Gray;
                N207B6Label.Text = n207Bit6 ? "1" : "0";

                // N7:207/7
                bool n207Bit7 = (w207 & (1 << 7)) != 0;
                N207B7Label.BackColor = n207Bit7 ? Color.LimeGreen : Color.Gray;
                N207B7Label.Text = n207Bit7 ? "1" : "0";

                // N7:207/8
                bool n207Bit8 = (w207 & (1 << 8)) != 0;
                N207B8Label.BackColor = n207Bit8 ? Color.LimeGreen : Color.Gray;
                N207B8Label.Text = n207Bit8 ? "1" : "0";

                // N7:207/9
                bool n207Bit9 = (w207 & (1 << 9)) != 0;
                N207B9Label.BackColor = n207Bit9 ? Color.LimeGreen : Color.Gray;
                N207B9Label.Text = n207Bit9 ? "1" : "0";

                // N7:207/10
                bool n207Bit10 = (w207 & (1 << 10)) != 0;
                N207B10Label.BackColor = n207Bit10 ? Color.LimeGreen : Color.Gray;
                N207B10Label.Text = n207Bit10 ? "1" : "0";

                // N7:207/11
                bool n207Bit11 = (w207 & (1 << 11)) != 0;
                N207B11Label.BackColor = n207Bit11 ? Color.LimeGreen : Color.Gray;
                N207B11Label.Text = n207Bit11 ? "1" : "0";

                // N7:207/12
                bool n207Bit12 = (w207 & (1 << 12)) != 0;
                N207B12Label.BackColor = n207Bit12 ? Color.LimeGreen : Color.Gray;
                N207B12Label.Text = n207Bit12 ? "1" : "0";

                // N7:207/13
                bool n207Bit13 = (w207 & (1 << 13)) != 0;
                N207B13Label.BackColor = n207Bit13 ? Color.LimeGreen : Color.Gray;
                N207B13Label.Text = n207Bit13 ? "1" : "0";

                // N7:207/14
                bool n207Bit14 = (w207 & (1 << 14)) != 0;
                N207B14Label.BackColor = n207Bit14 ? Color.LimeGreen : Color.Gray;
                N207B14Label.Text = n207Bit14 ? "1" : "0";

                // N7:207/15
                bool n207Bit15 = (w207 & (1 << 15)) != 0;
                N207B15Label.BackColor = n207Bit15 ? Color.LimeGreen : Color.Gray;
                N207B15Label.Text = n207Bit15 ? "1" : "0";


                // ============================================================
                // N7:208
                // ============================================================

                // N7:208/0
                bool n208Bit0 = (w208 & (1 << 0)) != 0;
                N208B0Label.BackColor = n208Bit0 ? Color.LimeGreen : Color.Gray;
                N208B0Label.Text = n208Bit0 ? "1" : "0";

                // N7:208/1
                bool n208Bit1 = (w208 & (1 << 1)) != 0;
                N208B1Label.BackColor = n208Bit1 ? Color.LimeGreen : Color.Gray;
                N208B1Label.Text = n208Bit1 ? "1" : "0";

                // N7:208/2
                bool n208Bit2 = (w208 & (1 << 2)) != 0;
                N208B2Label.BackColor = n208Bit2 ? Color.LimeGreen : Color.Gray;
                N208B2Label.Text = n208Bit2 ? "1" : "0";

                // N7:208/3
                bool n208Bit3 = (w208 & (1 << 3)) != 0;
                N208B3Label.BackColor = n208Bit3 ? Color.LimeGreen : Color.Gray;
                N208B3Label.Text = n208Bit3 ? "1" : "0";

                // N7:208/4
                bool n208Bit4 = (w208 & (1 << 4)) != 0;
                N208B4Label.BackColor = n208Bit4 ? Color.LimeGreen : Color.Gray;
                N208B4Label.Text = n208Bit4 ? "1" : "0";

                // N7:208/5
                bool n208Bit5 = (w208 & (1 << 5)) != 0;
                N208B5Label.BackColor = n208Bit5 ? Color.LimeGreen : Color.Gray;
                N208B5Label.Text = n208Bit5 ? "1" : "0";

                // N7:208/6
                bool n208Bit6 = (w208 & (1 << 6)) != 0;
                N208B6Label.BackColor = n208Bit6 ? Color.LimeGreen : Color.Gray;
                N208B6Label.Text = n208Bit6 ? "1" : "0";

                // N7:208/7
                bool n208Bit7 = (w208 & (1 << 7)) != 0;
                N208B7Label.BackColor = n208Bit7 ? Color.LimeGreen : Color.Gray;
                N208B7Label.Text = n208Bit7 ? "1" : "0";

                // N7:208/8
                bool n208Bit8 = (w208 & (1 << 8)) != 0;
                N208B8Label.BackColor = n208Bit8 ? Color.LimeGreen : Color.Gray;
                N208B8Label.Text = n208Bit8 ? "1" : "0";

                // N7:208/9
                bool n208Bit9 = (w208 & (1 << 9)) != 0;
                N208B9Label.BackColor = n208Bit9 ? Color.LimeGreen : Color.Gray;
                N208B9Label.Text = n208Bit9 ? "1" : "0";

                // N7:208/10
                bool n208Bit10 = (w208 & (1 << 10)) != 0;
                N208B10Label.BackColor = n208Bit10 ? Color.LimeGreen : Color.Gray;
                N208B10Label.Text = n208Bit10 ? "1" : "0";

                // N7:208/11
                bool n208Bit11 = (w208 & (1 << 11)) != 0;
                N208B11Label.BackColor = n208Bit11 ? Color.LimeGreen : Color.Gray;
                N208B11Label.Text = n208Bit11 ? "1" : "0";

                // N7:208/12
                bool n208Bit12 = (w208 & (1 << 12)) != 0;
                N208B12Label.BackColor = n208Bit12 ? Color.LimeGreen : Color.Gray;
                N208B12Label.Text = n208Bit12 ? "1" : "0";

                // N7:208/13
                bool n208Bit13 = (w208 & (1 << 13)) != 0;
                N208B13Label.BackColor = n208Bit13 ? Color.LimeGreen : Color.Gray;
                N208B13Label.Text = n208Bit13 ? "1" : "0";

                // N7:208/14
                bool n208Bit14 = (w208 & (1 << 14)) != 0;
                N208B14Label.BackColor = n208Bit14 ? Color.LimeGreen : Color.Gray;
                N208B14Label.Text = n208Bit14 ? "1" : "0";

                // N7:208/15
                bool n208Bit15 = (w208 & (1 << 15)) != 0;
                N208B15Label.BackColor = n208Bit15 ? Color.LimeGreen : Color.Gray;
                N208B15Label.Text = n208Bit15 ? "1" : "0";


                // ============================================================
                // N7:209
                // ============================================================

                // N7:209/0
                bool n209Bit0 = (w209 & (1 << 0)) != 0;
                N209B0Label.BackColor = n209Bit0 ? Color.LimeGreen : Color.Gray;
                N209B0Label.Text = n209Bit0 ? "1" : "0";

                // N7:209/1
                bool n209Bit1 = (w209 & (1 << 1)) != 0;
                N209B1Label.BackColor = n209Bit1 ? Color.LimeGreen : Color.Gray;
                N209B1Label.Text = n209Bit1 ? "1" : "0";

                // N7:209/2
                bool n209Bit2 = (w209 & (1 << 2)) != 0;
                N209B2Label.BackColor = n209Bit2 ? Color.LimeGreen : Color.Gray;
                N209B2Label.Text = n209Bit2 ? "1" : "0";

                // N7:209/3
                bool n209Bit3 = (w209 & (1 << 3)) != 0;
                N209B3Label.BackColor = n209Bit3 ? Color.LimeGreen : Color.Gray;
                N209B3Label.Text = n209Bit3 ? "1" : "0";

                // N7:209/4
                bool n209Bit4 = (w209 & (1 << 4)) != 0;
                N209B4Label.BackColor = n209Bit4 ? Color.LimeGreen : Color.Gray;
                N209B4Label.Text = n209Bit4 ? "1" : "0";

                // N7:209/5
                bool n209Bit5 = (w209 & (1 << 5)) != 0;
                N209B5Label.BackColor = n209Bit5 ? Color.LimeGreen : Color.Gray;
                N209B5Label.Text = n209Bit5 ? "1" : "0";

                // N7:209/6
                bool n209Bit6 = (w209 & (1 << 6)) != 0;
                N209B6Label.BackColor = n209Bit6 ? Color.LimeGreen : Color.Gray;
                N209B6Label.Text = n209Bit6 ? "1" : "0";

                // N7:209/7
                bool n209Bit7 = (w209 & (1 << 7)) != 0;
                N209B7Label.BackColor = n209Bit7 ? Color.LimeGreen : Color.Gray;
                N209B7Label.Text = n209Bit7 ? "1" : "0";

                // N7:209/8
                bool n209Bit8 = (w209 & (1 << 8)) != 0;
                N209B8Label.BackColor = n209Bit8 ? Color.LimeGreen : Color.Gray;
                N209B8Label.Text = n209Bit8 ? "1" : "0";

                // N7:209/9
                bool n209Bit9 = (w209 & (1 << 9)) != 0;
                N209B9Label.BackColor = n209Bit9 ? Color.LimeGreen : Color.Gray;
                N209B9Label.Text = n209Bit9 ? "1" : "0";

                // N7:209/10
                bool n209Bit10 = (w209 & (1 << 10)) != 0;
                N209B10Label.BackColor = n209Bit10 ? Color.LimeGreen : Color.Gray;
                N209B10Label.Text = n209Bit10 ? "1" : "0";

                // N7:209/11
                bool n209Bit11 = (w209 & (1 << 11)) != 0;
                N209B11Label.BackColor = n209Bit11 ? Color.LimeGreen : Color.Gray;
                N209B11Label.Text = n209Bit11 ? "1" : "0";

                // N7:209/12
                bool n209Bit12 = (w209 & (1 << 12)) != 0;
                N209B12Label.BackColor = n209Bit12 ? Color.LimeGreen : Color.Gray;
                N209B12Label.Text = n209Bit12 ? "1" : "0";

                // N7:209/13
                bool n209Bit13 = (w209 & (1 << 13)) != 0;
                N209B13Label.BackColor = n209Bit13 ? Color.LimeGreen : Color.Gray;
                N209B13Label.Text = n209Bit13 ? "1" : "0";

                // N7:209/14
                bool n209Bit14 = (w209 & (1 << 14)) != 0;
                N209B14Label.BackColor = n209Bit14 ? Color.LimeGreen : Color.Gray;
                N209B14Label.Text = n209Bit14 ? "1" : "0";

                // N7:209/15
                bool n209Bit15 = (w209 & (1 << 15)) != 0;
                N209B15Label.BackColor = n209Bit15 ? Color.LimeGreen : Color.Gray;
                N209B15Label.Text = n209Bit15 ? "1" : "0";


                // ============================================================
                // N7:210
                // ============================================================

                // N7:210/0
                bool n210Bit0 = (w210 & (1 << 0)) != 0;
                N210B0Label.BackColor = n210Bit0 ? Color.LimeGreen : Color.Gray;
                N210B0Label.Text = n210Bit0 ? "1" : "0";

                // N7:210/1
                bool n210Bit1 = (w210 & (1 << 1)) != 0;
                N210B1Label.BackColor = n210Bit1 ? Color.LimeGreen : Color.Gray;
                N210B1Label.Text = n210Bit1 ? "1" : "0";

                // N7:210/2
                bool n210Bit2 = (w210 & (1 << 2)) != 0;
                N210B2Label.BackColor = n210Bit2 ? Color.LimeGreen : Color.Gray;
                N210B2Label.Text = n210Bit2 ? "1" : "0";

                // N7:210/3
                bool n210Bit3 = (w210 & (1 << 3)) != 0;
                N210B3Label.BackColor = n210Bit3 ? Color.LimeGreen : Color.Gray;
                N210B3Label.Text = n210Bit3 ? "1" : "0";

                // N7:210/4
                bool n210Bit4 = (w210 & (1 << 4)) != 0;
                N210B4Label.BackColor = n210Bit4 ? Color.LimeGreen : Color.Gray;
                N210B4Label.Text = n210Bit4 ? "1" : "0";

                // N7:210/5
                bool n210Bit5 = (w210 & (1 << 5)) != 0;
                N210B5Label.BackColor = n210Bit5 ? Color.LimeGreen : Color.Gray;
                N210B5Label.Text = n210Bit5 ? "1" : "0";

                // N7:210/6
                bool n210Bit6 = (w210 & (1 << 6)) != 0;
                N210B6Label.BackColor = n210Bit6 ? Color.LimeGreen : Color.Gray;
                N210B6Label.Text = n210Bit6 ? "1" : "0";

                // N7:210/7
                bool n210Bit7 = (w210 & (1 << 7)) != 0;
                N210B7Label.BackColor = n210Bit7 ? Color.LimeGreen : Color.Gray;
                N210B7Label.Text = n210Bit7 ? "1" : "0";

                // N7:210/8
                bool n210Bit8 = (w210 & (1 << 8)) != 0;
                N210B8Label.BackColor = n210Bit8 ? Color.LimeGreen : Color.Gray;
                N210B8Label.Text = n210Bit8 ? "1" : "0";

                // N7:210/9
                bool n210Bit9 = (w210 & (1 << 9)) != 0;
                N210B9Label.BackColor = n210Bit9 ? Color.LimeGreen : Color.Gray;
                N210B9Label.Text = n210Bit9 ? "1" : "0";

                // N7:210/10
                bool n210Bit10 = (w210 & (1 << 10)) != 0;
                N210B10Label.BackColor = n210Bit10 ? Color.LimeGreen : Color.Gray;
                N210B10Label.Text = n210Bit10 ? "1" : "0";

                // N7:210/11
                bool n210Bit11 = (w210 & (1 << 11)) != 0;
                N210B11Label.BackColor = n210Bit11 ? Color.LimeGreen : Color.Gray;
                N210B11Label.Text = n210Bit11 ? "1" : "0";

                // N7:210/12
                bool n210Bit12 = (w210 & (1 << 12)) != 0;
                N210B12Label.BackColor = n210Bit12 ? Color.LimeGreen : Color.Gray;
                N210B12Label.Text = n210Bit12 ? "1" : "0";

                // N7:210/13
                bool n210Bit13 = (w210 & (1 << 13)) != 0;
                N210B13Label.BackColor = n210Bit13 ? Color.LimeGreen : Color.Gray;
                N210B13Label.Text = n210Bit13 ? "1" : "0";

                // N7:210/14
                bool n210Bit14 = (w210 & (1 << 14)) != 0;
                N210B14Label.BackColor = n210Bit14 ? Color.LimeGreen : Color.Gray;
                N210B14Label.Text = n210Bit14 ? "1" : "0";

                // N7:210/15
                bool n210Bit15 = (w210 & (1 << 15)) != 0;
                N210B15Label.BackColor = n210Bit15 ? Color.LimeGreen : Color.Gray;
                N210B15Label.Text = n210Bit15 ? "1" : "0";


                // ============================================================
                // N7:211
                // ============================================================

                // N7:211/0
                bool n211Bit0 = (w211 & (1 << 0)) != 0;
                N211B0Label.BackColor = n211Bit0 ? Color.LimeGreen : Color.Gray;
                N211B0Label.Text = n211Bit0 ? "1" : "0";

                // N7:211/1
                bool n211Bit1 = (w211 & (1 << 1)) != 0;
                N211B1Label.BackColor = n211Bit1 ? Color.LimeGreen : Color.Gray;
                N211B1Label.Text = n211Bit1 ? "1" : "0";

                // N7:211/2
                bool n211Bit2 = (w211 & (1 << 2)) != 0;
                N211B2Label.BackColor = n211Bit2 ? Color.LimeGreen : Color.Gray;
                N211B2Label.Text = n211Bit2 ? "1" : "0";

                // N7:211/3
                bool n211Bit3 = (w211 & (1 << 3)) != 0;
                N211B3Label.BackColor = n211Bit3 ? Color.LimeGreen : Color.Gray;
                N211B3Label.Text = n211Bit3 ? "1" : "0";

                // N7:211/4
                bool n211Bit4 = (w211 & (1 << 4)) != 0;
                N211B4Label.BackColor = n211Bit4 ? Color.LimeGreen : Color.Gray;
                N211B4Label.Text = n211Bit4 ? "1" : "0";

                // N7:211/5
                bool n211Bit5 = (w211 & (1 << 5)) != 0;
                N211B5Label.BackColor = n211Bit5 ? Color.LimeGreen : Color.Gray;
                N211B5Label.Text = n211Bit5 ? "1" : "0";

                // N7:211/6
                bool n211Bit6 = (w211 & (1 << 6)) != 0;
                N211B6Label.BackColor = n211Bit6 ? Color.LimeGreen : Color.Gray;
                N211B6Label.Text = n211Bit6 ? "1" : "0";

                // N7:211/7
                bool n211Bit7 = (w211 & (1 << 7)) != 0;
                N211B7Label.BackColor = n211Bit7 ? Color.LimeGreen : Color.Gray;
                N211B7Label.Text = n211Bit7 ? "1" : "0";

                // N7:211/8
                bool n211Bit8 = (w211 & (1 << 8)) != 0;
                N211B8Label.BackColor = n211Bit8 ? Color.LimeGreen : Color.Gray;
                N211B8Label.Text = n211Bit8 ? "1" : "0";

                // N7:211/9
                bool n211Bit9 = (w211 & (1 << 9)) != 0;
                N211B9Label.BackColor = n211Bit9 ? Color.LimeGreen : Color.Gray;
                N211B9Label.Text = n211Bit9 ? "1" : "0";

                // N7:211/10
                bool n211Bit10 = (w211 & (1 << 10)) != 0;
                N211B10Label.BackColor = n211Bit10 ? Color.LimeGreen : Color.Gray;
                N211B10Label.Text = n211Bit10 ? "1" : "0";

                // N7:211/11
                bool n211Bit11 = (w211 & (1 << 11)) != 0;
                N211B11Label.BackColor = n211Bit11 ? Color.LimeGreen : Color.Gray;
                N211B11Label.Text = n211Bit11 ? "1" : "0";

                // N7:211/12
                bool n211Bit12 = (w211 & (1 << 12)) != 0;
                N211B12Label.BackColor = n211Bit12 ? Color.LimeGreen : Color.Gray;
                N211B12Label.Text = n211Bit12 ? "1" : "0";

                // N7:211/13
                bool n211Bit13 = (w211 & (1 << 13)) != 0;
                N211B13Label.BackColor = n211Bit13 ? Color.LimeGreen : Color.Gray;
                N211B13Label.Text = n211Bit13 ? "1" : "0";

                // N7:211/14
                bool n211Bit14 = (w211 & (1 << 14)) != 0;
                N211B14Label.BackColor = n211Bit14 ? Color.LimeGreen : Color.Gray;
                N211B14Label.Text = n211Bit14 ? "1" : "0";

                // N7:211/15
                bool n211Bit15 = (w211 & (1 << 15)) != 0;
                N211B15Label.BackColor = n211Bit15 ? Color.LimeGreen : Color.Gray;
                N211B15Label.Text = n211Bit15 ? "1" : "0";


                // ============================================================
                // N7:212
                // ============================================================

                // N7:212/0
                bool n212Bit0 = (w212 & (1 << 0)) != 0;
                N212B0Label.BackColor = n212Bit0 ? Color.LimeGreen : Color.Gray;
                N212B0Label.Text = n212Bit0 ? "1" : "0";

                // N7:212/1
                bool n212Bit1 = (w212 & (1 << 1)) != 0;
                N212B1Label.BackColor = n212Bit1 ? Color.LimeGreen : Color.Gray;
                N212B1Label.Text = n212Bit1 ? "1" : "0";

                // N7:212/2
                bool n212Bit2 = (w212 & (1 << 2)) != 0;
                N212B2Label.BackColor = n212Bit2 ? Color.LimeGreen : Color.Gray;
                N212B2Label.Text = n212Bit2 ? "1" : "0";

                // N7:212/3
                bool n212Bit3 = (w212 & (1 << 3)) != 0;
                N212B3Label.BackColor = n212Bit3 ? Color.LimeGreen : Color.Gray;
                N212B3Label.Text = n212Bit3 ? "1" : "0";

                // N7:212/4
                bool n212Bit4 = (w212 & (1 << 4)) != 0;
                N212B4Label.BackColor = n212Bit4 ? Color.LimeGreen : Color.Gray;
                N212B4Label.Text = n212Bit4 ? "1" : "0";

                // N7:212/5
                bool n212Bit5 = (w212 & (1 << 5)) != 0;
                N212B5Label.BackColor = n212Bit5 ? Color.LimeGreen : Color.Gray;
                N212B5Label.Text = n212Bit5 ? "1" : "0";

                // N7:212/6
                bool n212Bit6 = (w212 & (1 << 6)) != 0;
                N212B6Label.BackColor = n212Bit6 ? Color.LimeGreen : Color.Gray;
                N212B6Label.Text = n212Bit6 ? "1" : "0";

                // N7:212/7
                bool n212Bit7 = (w212 & (1 << 7)) != 0;
                N212B7Label.BackColor = n212Bit7 ? Color.LimeGreen : Color.Gray;
                N212B7Label.Text = n212Bit7 ? "1" : "0";

                // N7:212/8
                bool n212Bit8 = (w212 & (1 << 8)) != 0;
                N212B8Label.BackColor = n212Bit8 ? Color.LimeGreen : Color.Gray;
                N212B8Label.Text = n212Bit8 ? "1" : "0";

                // N7:212/9
                bool n212Bit9 = (w212 & (1 << 9)) != 0;
                N212B9Label.BackColor = n212Bit9 ? Color.LimeGreen : Color.Gray;
                N212B9Label.Text = n212Bit9 ? "1" : "0";

                // N7:212/10
                bool n212Bit10 = (w212 & (1 << 10)) != 0;
                N212B10Label.BackColor = n212Bit10 ? Color.LimeGreen : Color.Gray;
                N212B10Label.Text = n212Bit10 ? "1" : "0";

                // N7:212/11
                bool n212Bit11 = (w212 & (1 << 11)) != 0;
                N212B11Label.BackColor = n212Bit11 ? Color.LimeGreen : Color.Gray;
                N212B11Label.Text = n212Bit11 ? "1" : "0";

                // N7:212/12
                bool n212Bit12 = (w212 & (1 << 12)) != 0;
                N212B12Label.BackColor = n212Bit12 ? Color.LimeGreen : Color.Gray;
                N212B12Label.Text = n212Bit12 ? "1" : "0";

                // N7:212/13
                bool n212Bit13 = (w212 & (1 << 13)) != 0;
                N212B13Label.BackColor = n212Bit13 ? Color.LimeGreen : Color.Gray;
                N212B13Label.Text = n212Bit13 ? "1" : "0";

                // N7:212/14
                bool n212Bit14 = (w212 & (1 << 14)) != 0;
                N212B14Label.BackColor = n212Bit14 ? Color.LimeGreen : Color.Gray;
                N212B14Label.Text = n212Bit14 ? "1" : "0";

                // N7:212/15
                bool n212Bit15 = (w212 & (1 << 15)) != 0;
                N212B15Label.BackColor = n212Bit15 ? Color.LimeGreen : Color.Gray;
                N212B15Label.Text = n212Bit15 ? "1" : "0";

            }
            catch
            {
                PLCStatusLabel.Text = "No PLC Connection";
                PLCStatusLabel.ForeColor = Color.Red;
                PollTimer.Enabled = false;
                ClearWordValues();

                if (wordsTag != null)
                {
                    wordsTag.Dispose();
                    wordsTag = null;
                }

                ShowPlcDisconnectedNotice();
            }
        }

        private void EnableBitButton_Click(object sender, EventArgs e)
        {
            WriteBit(1);
        }

        private void DisableBitButton_Click(object sender, EventArgs e)
        {
            WriteBit(0);
        }

        // Bit address N7:200/1 writes that one bit.
        // Word address N7:200 writes the whole word: Enable sets all 16 bits, Disable clears them.
        private void WriteBit(byte value)
        {
            string address = BitAddressTextBox.Text.Trim();

            var tag = new Tag()
            {
                Name = address,
                Gateway = Properties.Settings.Default.IPAddress,
                PlcType = PlcType.MicroLogix,
                Protocol = Protocol.ab_eip,
                Timeout = TimeSpan.FromSeconds(5)
            };

            try
            {
                tag.Initialize();

                if (tag.GetStatus() == Status.Ok)
                {
                    if (address.Contains("/"))
                    {
                        tag.SetUInt8(0, value);
                    }
                    else if (value == 1)
                    {
                        tag.SetUInt16(0, 0xFFFF);
                    }
                    else
                    {
                        tag.SetUInt16(0, 0);
                    }

                    tag.Write();
                }
                else
                {
                    MessageBox.Show($"Connection failed: {tag.GetStatus()}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                tag.Dispose();
            }
        }

        // Reads the word typed in BitAddressTextBox, for example N7:200, and shows that word.
        // A bit address such as N7:200/1 is a bool.
        private void ReadStringButton_Click(object sender, EventArgs e)
        {
            string address = BitAddressTextBox.Text.Trim();

            if (address.Contains("/"))
            {
                MessageBox.Show("must enter string!");
                return;
            }

            var tag = new Tag()
            {
                Name = address,
                Gateway = Properties.Settings.Default.IPAddress,
                PlcType = PlcType.MicroLogix,
                Protocol = Protocol.ab_eip,
                Timeout = TimeSpan.FromSeconds(5)
            };

            try
            {
                tag.Initialize();

                if (tag.GetStatus() == Status.Ok)
                {
                    tag.Read();
                    short word = tag.GetInt16(0);
                    StringValueTextBox.Text = word.ToString();
                }
                else
                {
                    MessageBox.Show($"Connection failed: {tag.GetStatus()}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                tag.Dispose();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            PollTimer.Stop();
            if (wordsTag != null)
            {
                wordsTag.Dispose();
                wordsTag = null;
            }
            base.OnFormClosed(e);
        }
    }
}
