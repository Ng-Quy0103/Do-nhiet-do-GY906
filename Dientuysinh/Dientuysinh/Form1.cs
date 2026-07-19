using System;
using System.IO;
using System.IO.Ports;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Dientuysinh
{
    public partial class Form1 : Form
    {
        private SerialPort serialPort;
        private StreamWriter csvWriter;
        private bool isConnected = false;
        private bool isMeasuring = false;

        public Form1()
        {
            InitializeComponent();
            InitializeCharts();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshComList();
            comboBoxType.Items.Clear();
            comboBoxType.Items.Add("Người lớn");
            comboBoxType.Items.Add("Trẻ em");
            comboBoxType.SelectedIndex = 0;

            // Prepare CSV path in Documents
            string csvPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "thermo_data.csv");
            // ensure file exists with header (do not open now)
            if (!File.Exists(csvPath))
            {
                try
                {
                    using (var sw = new StreamWriter(csvPath, true))
                    {
                        sw.WriteLine("Timestamp,Body_C,Ambient_C,ADC,Voltage_V");
                    }
                }
                catch { }
            }
        }

        private void RefreshComList()
        {
            comboBoxCOM.Items.Clear();
            var ports = SerialPort.GetPortNames();
            if (ports.Length > 0)
            {
                comboBoxCOM.Items.AddRange(ports);
                comboBoxCOM.SelectedIndex = 0;
            }
            else
            {
                comboBoxCOM.Items.Add("No COM");
                comboBoxCOM.SelectedIndex = 0;
            }
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            RefreshComList();
        }

        private void buttonConnect_Click(object sender, EventArgs e)
        {
            if (!isConnected)
            {
                if (comboBoxCOM.SelectedItem == null || comboBoxCOM.Text.Contains("No COM"))
                {
                    MessageBox.Show("Vui lòng chọn cổng COM hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    serialPort = new SerialPort(comboBoxCOM.Text, 115200);
                    serialPort.DataReceived += SerialPort_DataReceived;
                    serialPort.NewLine = "\n";
                    serialPort.Open();

                    isConnected = true;
                    buttonConnect.Text = "Ngắt kết nối";
                    labelStatus.Text = "Đã kết nối";
                    labelStatus.ForeColor = System.Drawing.Color.Green;

                    // Open CSV writer (append)
                    string csvPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "thermo_data.csv");
                    csvWriter = new StreamWriter(csvPath, true);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể mở COM: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                try
                {
                    // Stop measuring on device if measuring
                    if (isMeasuring) SendCommandToDevice("STOP");

                    serialPort.DataReceived -= SerialPort_DataReceived;
                    if (serialPort.IsOpen) serialPort.Close();
                    serialPort.Dispose();
                }
                catch { }

                isConnected = false;
                isMeasuring = false;
                buttonConnect.Text = "Kết nối";
                buttonMeasure.Text = "Bật đo";
                labelStatus.Text = "Chưa kết nối";
                labelStatus.ForeColor = System.Drawing.Color.Gray;
                labelMeasureStatus.Text = "Đã tắt đo";

                // Close CSV
                try { csvWriter?.Flush(); csvWriter?.Close(); csvWriter = null; } catch { }
            }
        }

        private void buttonMeasure_Click(object sender, EventArgs e)
        {
            if (!isConnected)
            {
                MessageBox.Show("Hãy kết nối COM trước khi bắt đầu đo.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            isMeasuring = !isMeasuring;
            if (isMeasuring)
            {
                // send START to ESP32
                SendCommandToDevice("START");
                buttonMeasure.Text = "Tắt đo";
                labelMeasureStatus.Text = "🟢 Đang bật đo";
            }
            else
            {
                SendCommandToDevice("STOP");
                buttonMeasure.Text = "Bật đo";
                labelMeasureStatus.Text = "❌ Đã tắt đo";
            }
        }

        private void SendCommandToDevice(string cmd)
        {
            try
            {
                if (serialPort != null && serialPort.IsOpen)
                {
                    // send command + newline
                    serialPort.WriteLine(cmd);
                }
            }
            catch { }
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string line = serialPort.ReadLine();
                if (!string.IsNullOrWhiteSpace(line))
                {
                    // We expect either control messages or data:
                    // Data format: TEMP:36.50,ADC:1234,VOLT:1.23 or TEMP:36.50,AMBIENT:27.12,ADC:1234,VOLT:1.23
                    this.BeginInvoke(new Action(() => ProcessSerialLine(line.Trim())));
                }
            }
            catch
            {
                // ignore read/parsing exceptions
            }
        }

        private void ProcessSerialLine(string line)
        {
            /*
             Expected example lines:
               TEMP:36.50,ADC:1234,VOLT:1.23
               or
               TEMP:36.50,AMBIENT:27.10,ADC:1234,VOLT:1.23
            */

            try
            {
                float temp = float.NaN;
                float ambient = float.NaN;
                float adc = 0;
                float volt = float.NaN;

                var parts = line.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var p in parts)
                {
                    var kv = p.Split(new[] { ':' }, 2);
                    if (kv.Length != 2) continue;
                    var key = kv[0].Trim().ToUpperInvariant();
                    var val = kv[1].Trim();

                    if (key == "TEMP")
                    {
                        if (float.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, out float t)) temp = t;
                    }
                    else if (key == "AMBIENT")
                    {
                        if (float.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, out float a)) ambient = a;
                    }
                    else if (key == "ADC")
                    {
                        if (int.TryParse(val, out int d)) adc = d;
                    }
                    else if (key == "VOLT")
                    {
                        if (float.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, out float v)) volt = v;
                    }
                }

                // Update UI numeric displays
                if (!float.IsNaN(temp)) textBoxBody.Text = temp.ToString("F2");
                if (!float.IsNaN(ambient)) textBoxAmbient.Text = ambient.ToString("F2");
                textBoxADC.Text = adc.ToString();
                if (!float.IsNaN(volt)) textBoxVoltage.Text = volt.ToString("F3");

                // Update charts
                const int maxPoints = 300;

                if (!float.IsNaN(temp))
                {
                    var s = chartTemp.Series["Body"];
                    s.Points.AddY(temp);
                    if (s.Points.Count > maxPoints) s.Points.RemoveAt(0);
                }

                if (!float.IsNaN(ambient))
                {
                    // optional: add ambient to same chart as a second series
                    if (!chartTemp.Series.IsUniqueName("Ambient"))
                    {
                        // do nothing
                    }
                    else
                    {
                        // ensure series exists (we will add at init normally)
                    }
                }

                {
                    var s2 = chartADC.Series["ADC"];
                    s2.Points.AddY(adc);
                    if (s2.Points.Count > maxPoints) s2.Points.RemoveAt(0);
                }

                if (!float.IsNaN(volt))
                {
                    var s3 = chartVolt.Series["Volt"];
                    s3.Points.AddY(volt);
                    if (s3.Points.Count > maxPoints) s3.Points.RemoveAt(0);
                }

                // Keep axes auto-updated
                chartTemp.ResetAutoValues();
                chartADC.ResetAutoValues();
                chartVolt.ResetAutoValues();

                // Save to CSV (Timestamp, Body, Ambient, ADC, Voltage)
                try
                {
                    if (csvWriter != null)
                    {
                        string ts = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                        string bodyStr = float.IsNaN(temp) ? "" : temp.ToString("F2", CultureInfo.InvariantCulture);
                        string ambientStr = float.IsNaN(ambient) ? "" : ambient.ToString("F2", CultureInfo.InvariantCulture);
                        string voltStr = float.IsNaN(volt) ? "" : volt.ToString("F3", CultureInfo.InvariantCulture);
                        csvWriter.WriteLine($"{ts},{bodyStr},{ambientStr},{adc},{voltStr}");
                        csvWriter.Flush();
                    }
                }
                catch { /* ignore csv errors */ }
            }
            catch { /* ignore parsing errors */ }
        }

        private void comboBoxType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // If you want to act on person type (adult/child) add logic here.
            // For now we just store the selection; threshold logic can be added.
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                if (isConnected)
                {
                    SendCommandToDevice("STOP");
                    serialPort.DataReceived -= SerialPort_DataReceived;
                    if (serialPort.IsOpen) serialPort.Close();
                }
            }
            catch { }

            try { csvWriter?.Flush(); csvWriter?.Close(); }
            catch { }

            base.OnFormClosing(e);
        }
        // --------------------------------------------
        // Cấu hình các biểu đồ (gọi trong Form1 constructor)
        // --------------------------------------------
        private void InitializeCharts()
        {
            // ======== Chart TEMP ========
            chartTemp.Series.Clear();
            chartTemp.ChartAreas.Clear();
            chartTemp.ChartAreas.Add("Area1");
            chartTemp.ChartAreas["Area1"].AxisX.Title = "Mẫu";
            chartTemp.ChartAreas["Area1"].AxisY.Title = "Nhiệt độ (°C)";
            chartTemp.ChartAreas["Area1"].AxisY.Minimum = 20;
            chartTemp.ChartAreas["Area1"].AxisY.Maximum = 50;
            chartTemp.ChartAreas["Area1"].AxisY.Interval = 2;

            var sTemp = new System.Windows.Forms.DataVisualization.Charting.Series("Body");
            sTemp.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.FastLine;
            sTemp.Color = System.Drawing.Color.Red;
            sTemp.BorderWidth = 2;
            chartTemp.Series.Add(sTemp);

            // ======== Chart ADC ========
            chartADC.Series.Clear();
            chartADC.ChartAreas.Clear();
            chartADC.ChartAreas.Add("Area1");
            chartADC.ChartAreas["Area1"].AxisX.Title = "Mẫu";
            chartADC.ChartAreas["Area1"].AxisY.Title = "ADC (0-4095)";
            chartADC.ChartAreas["Area1"].AxisY.Minimum = 0;
            chartADC.ChartAreas["Area1"].AxisY.Maximum = 4095;

            var sADC = new System.Windows.Forms.DataVisualization.Charting.Series("ADC");
            sADC.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.FastLine;
            sADC.Color = System.Drawing.Color.Blue;
            sADC.BorderWidth = 2;
            chartADC.Series.Add(sADC);

            // ======== Chart Volt ========
            chartVolt.Series.Clear();
            chartVolt.ChartAreas.Clear();
            chartVolt.ChartAreas.Add("Area1");
            chartVolt.ChartAreas["Area1"].AxisX.Title = "Mẫu";
            chartVolt.ChartAreas["Area1"].AxisY.Title = "Điện áp (V)";
            chartVolt.ChartAreas["Area1"].AxisY.Minimum = 0;
            chartVolt.ChartAreas["Area1"].AxisY.Maximum = 3.3;

            var sVolt = new System.Windows.Forms.DataVisualization.Charting.Series("Volt");
            sVolt.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.FastLine;
            sVolt.Color = System.Drawing.Color.Green;
            sVolt.BorderWidth = 2;
            chartVolt.Series.Add(sVolt);
        }

    }
}
