namespace Dientuysinh
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ComboBox comboBoxCOM;
        private System.Windows.Forms.Button buttonRefresh;
        private System.Windows.Forms.Button buttonConnect;
        private System.Windows.Forms.Button buttonMeasure;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.Label labelMeasureStatus;
        private System.Windows.Forms.ComboBox comboBoxType;
        private System.Windows.Forms.Label labelSelectType;

        private System.Windows.Forms.TextBox textBoxBody;
        private System.Windows.Forms.TextBox textBoxAmbient;
        private System.Windows.Forms.TextBox textBoxADC;
        private System.Windows.Forms.TextBox textBoxVoltage;

        private System.Windows.Forms.Label lblBody;
        private System.Windows.Forms.Label lblAmbient;
        private System.Windows.Forms.Label lblADC;
        private System.Windows.Forms.Label lblVoltage;

        private System.Windows.Forms.DataVisualization.Charting.Chart chartTemp;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartADC;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartVolt;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.comboBoxCOM = new System.Windows.Forms.ComboBox();
            this.buttonRefresh = new System.Windows.Forms.Button();
            this.buttonConnect = new System.Windows.Forms.Button();
            this.buttonMeasure = new System.Windows.Forms.Button();
            this.labelStatus = new System.Windows.Forms.Label();
            this.labelMeasureStatus = new System.Windows.Forms.Label();
            this.comboBoxType = new System.Windows.Forms.ComboBox();
            this.labelSelectType = new System.Windows.Forms.Label();
            this.textBoxBody = new System.Windows.Forms.TextBox();
            this.textBoxAmbient = new System.Windows.Forms.TextBox();
            this.textBoxADC = new System.Windows.Forms.TextBox();
            this.textBoxVoltage = new System.Windows.Forms.TextBox();
            this.lblBody = new System.Windows.Forms.Label();
            this.lblAmbient = new System.Windows.Forms.Label();
            this.lblADC = new System.Windows.Forms.Label();
            this.lblVoltage = new System.Windows.Forms.Label();
            this.chartTemp = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartADC = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartVolt = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.chartTemp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartADC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartVolt)).BeginInit();
            this.SuspendLayout();
            // 
            // comboBoxCOM
            // 
            this.comboBoxCOM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxCOM.Location = new System.Drawing.Point(20, 18);
            this.comboBoxCOM.Name = "comboBoxCOM";
            this.comboBoxCOM.Size = new System.Drawing.Size(140, 24);
            this.comboBoxCOM.TabIndex = 0;
            // 
            // buttonRefresh
            // 
            this.buttonRefresh.Location = new System.Drawing.Point(170, 16);
            this.buttonRefresh.Name = "buttonRefresh";
            this.buttonRefresh.Size = new System.Drawing.Size(36, 28);
            this.buttonRefresh.TabIndex = 1;
            this.buttonRefresh.Text = "↻";
            this.buttonRefresh.Click += new System.EventHandler(this.buttonRefresh_Click);
            // 
            // buttonConnect
            // 
            this.buttonConnect.Location = new System.Drawing.Point(220, 16);
            this.buttonConnect.Name = "buttonConnect";
            this.buttonConnect.Size = new System.Drawing.Size(100, 28);
            this.buttonConnect.TabIndex = 2;
            this.buttonConnect.Text = "Kết nối";
            this.buttonConnect.Click += new System.EventHandler(this.buttonConnect_Click);
            // 
            // buttonMeasure
            // 
            this.buttonMeasure.Location = new System.Drawing.Point(330, 16);
            this.buttonMeasure.Name = "buttonMeasure";
            this.buttonMeasure.Size = new System.Drawing.Size(130, 28);
            this.buttonMeasure.TabIndex = 3;
            this.buttonMeasure.Text = "Bật đo";
            this.buttonMeasure.Click += new System.EventHandler(this.buttonMeasure_Click);
            // 
            // labelStatus
            // 
            this.labelStatus.ForeColor = System.Drawing.Color.Gray;
            this.labelStatus.Location = new System.Drawing.Point(480, 18);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(220, 24);
            this.labelStatus.TabIndex = 4;
            this.labelStatus.Text = "Chưa kết nối";
            // 
            // labelMeasureStatus
            // 
            this.labelMeasureStatus.Location = new System.Drawing.Point(720, 18);
            this.labelMeasureStatus.Name = "labelMeasureStatus";
            this.labelMeasureStatus.Size = new System.Drawing.Size(260, 24);
            this.labelMeasureStatus.TabIndex = 5;
            this.labelMeasureStatus.Text = "❌ Đã tắt đo";
            // 
            // comboBoxType
            // 
            this.comboBoxType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxType.Location = new System.Drawing.Point(1130, 16);
            this.comboBoxType.Name = "comboBoxType";
            this.comboBoxType.Size = new System.Drawing.Size(160, 24);
            this.comboBoxType.TabIndex = 7;
            this.comboBoxType.SelectedIndexChanged += new System.EventHandler(this.comboBoxType_SelectedIndexChanged);
            // 
            // labelSelectType
            // 
            this.labelSelectType.Location = new System.Drawing.Point(1000, 18);
            this.labelSelectType.Name = "labelSelectType";
            this.labelSelectType.Size = new System.Drawing.Size(120, 24);
            this.labelSelectType.TabIndex = 6;
            this.labelSelectType.Text = "Chọn loại người đo:";
            // 
            // textBoxBody
            // 
            this.textBoxBody.Location = new System.Drawing.Point(140, 56);
            this.textBoxBody.Name = "textBoxBody";
            this.textBoxBody.ReadOnly = true;
            this.textBoxBody.Size = new System.Drawing.Size(100, 22);
            this.textBoxBody.TabIndex = 9;
            // 
            // textBoxAmbient
            // 
            this.textBoxAmbient.Location = new System.Drawing.Point(420, 56);
            this.textBoxAmbient.Name = "textBoxAmbient";
            this.textBoxAmbient.ReadOnly = true;
            this.textBoxAmbient.Size = new System.Drawing.Size(100, 22);
            this.textBoxAmbient.TabIndex = 11;
            // 
            // textBoxADC
            // 
            this.textBoxADC.Location = new System.Drawing.Point(600, 56);
            this.textBoxADC.Name = "textBoxADC";
            this.textBoxADC.ReadOnly = true;
            this.textBoxADC.Size = new System.Drawing.Size(100, 22);
            this.textBoxADC.TabIndex = 13;
            // 
            // textBoxVoltage
            // 
            this.textBoxVoltage.Location = new System.Drawing.Point(810, 56);
            this.textBoxVoltage.Name = "textBoxVoltage";
            this.textBoxVoltage.ReadOnly = true;
            this.textBoxVoltage.Size = new System.Drawing.Size(100, 22);
            this.textBoxVoltage.TabIndex = 15;
            // 
            // lblBody
            // 
            this.lblBody.Location = new System.Drawing.Point(20, 56);
            this.lblBody.Name = "lblBody";
            this.lblBody.Size = new System.Drawing.Size(120, 22);
            this.lblBody.TabIndex = 8;
            this.lblBody.Text = "Nhiệt độ (°C)";
            // 
            // lblAmbient
            // 
            this.lblAmbient.Location = new System.Drawing.Point(260, 56);
            this.lblAmbient.Name = "lblAmbient";
            this.lblAmbient.Size = new System.Drawing.Size(140, 22);
            this.lblAmbient.TabIndex = 10;
            this.lblAmbient.Text = "Nhiệt độ môi trường (°C)";
            // 
            // lblADC
            // 
            this.lblADC.Location = new System.Drawing.Point(540, 56);
            this.lblADC.Name = "lblADC";
            this.lblADC.Size = new System.Drawing.Size(60, 22);
            this.lblADC.TabIndex = 12;
            this.lblADC.Text = "ADC";
            // 
            // lblVoltage
            // 
            this.lblVoltage.Location = new System.Drawing.Point(720, 56);
            this.lblVoltage.Name = "lblVoltage";
            this.lblVoltage.Size = new System.Drawing.Size(80, 22);
            this.lblVoltage.TabIndex = 14;
            this.lblVoltage.Text = "Voltage (V)";
            // 
            // chartTemp
            // 
            this.chartTemp.Location = new System.Drawing.Point(20, 100);
            this.chartTemp.Name = "chartTemp";
            this.chartTemp.Size = new System.Drawing.Size(1320, 220);
            this.chartTemp.TabIndex = 16;
            // 
            // chartADC
            // 
            this.chartADC.Location = new System.Drawing.Point(20, 340);
            this.chartADC.Name = "chartADC";
            this.chartADC.Size = new System.Drawing.Size(1320, 200);
            this.chartADC.TabIndex = 17;
            // 
            // chartVolt
            // 
            this.chartVolt.Location = new System.Drawing.Point(20, 560);
            this.chartVolt.Name = "chartVolt";
            this.chartVolt.Size = new System.Drawing.Size(1320, 150);
            this.chartVolt.TabIndex = 18;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1366, 768);
            this.Controls.Add(this.comboBoxCOM);
            this.Controls.Add(this.buttonRefresh);
            this.Controls.Add(this.buttonConnect);
            this.Controls.Add(this.buttonMeasure);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.labelMeasureStatus);
            this.Controls.Add(this.labelSelectType);
            this.Controls.Add(this.comboBoxType);
            this.Controls.Add(this.lblBody);
            this.Controls.Add(this.textBoxBody);
            this.Controls.Add(this.lblAmbient);
            this.Controls.Add(this.textBoxAmbient);
            this.Controls.Add(this.lblADC);
            this.Controls.Add(this.textBoxADC);
            this.Controls.Add(this.lblVoltage);
            this.Controls.Add(this.textBoxVoltage);
            this.Controls.Add(this.chartTemp);
            this.Controls.Add(this.chartADC);
            this.Controls.Add(this.chartVolt);
            this.Name = "Form1";
            this.Text = "Thermo IoT Monitor";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartTemp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartADC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartVolt)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion
    }
}
