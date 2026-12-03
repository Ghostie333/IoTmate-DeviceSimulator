namespace IoTmate.DeviceSimulator
{
    partial class MainWindow
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            rootLayout = new TableLayoutPanel();
            headerLayout = new TableLayoutPanel();
            titleLayout = new TableLayoutPanel();
            titleLabel = new Label();
            subtitleLabel = new Label();
            statusLayout = new TableLayoutPanel();
            connectionStatusLabel = new Label();
            tokenStatusLabel = new Label();
            configLayout = new TableLayoutPanel();
            connectionGroup = new GroupBox();
            connectionLayout = new TableLayoutPanel();
            backendUrlLabel = new Label();
            backendUrlTextBox = new TextBox();
            mqttHostLabel = new Label();
            mqttHostTextBox = new TextBox();
            mqttPortLabel = new Label();
            mqttPortNumeric = new NumericUpDown();
            connectionOptionsLayout = new FlowLayoutPanel();
            tlsCheckBox = new CheckBox();
            ignoreCertCheckBox = new CheckBox();
            connectionButtonsLayout = new FlowLayoutPanel();
            connectButton = new Button();
            disconnectButton = new Button();
            deviceGroup = new GroupBox();
            deviceLayout = new TableLayoutPanel();
            savedDevicesLabel = new Label();
            savedDevicesComboBox = new ComboBox();
            macLabel = new Label();
            macTextBox = new TextBox();
            deviceSecretLabel = new Label();
            deviceSecretTextBox = new TextBox();
            deviceTypeLabel = new Label();
            deviceTypeComboBox = new ComboBox();
            deviceButtonsLayout = new FlowLayoutPanel();
            registerButton = new Button();
            clearDeviceButton = new Button();
            tabSwitchLayout = new FlowLayoutPanel();
            sensorTabButton = new Button();
            stripTabButton = new Button();
            contentLayout = new Panel();
            sensorPanel = new Panel();
            sensorLayout = new TableLayoutPanel();
            temperatureLabel = new Label();
            temperatureControlsLayout = new FlowLayoutPanel();
            temperatureTrackBar = new TrackBar();
            temperatureNumeric = new NumericUpDown();
            humidityLabel = new Label();
            humidityControlsLayout = new FlowLayoutPanel();
            humidityTrackBar = new TrackBar();
            humidityNumeric = new NumericUpDown();
            intervalLabel = new Label();
            intervalNumeric = new NumericUpDown();
            autoPublishCheckBox = new CheckBox();
            payloadLabel = new Label();
            payloadPreviewLabel = new Label();
            publishReadingLayout = new FlowLayoutPanel();
            publishReadingButton = new Button();
            stripPanel = new Panel();
            stripLayout = new TableLayoutPanel();
            relaysLayout = new TableLayoutPanel();
            relay1CheckBox = new CheckBox();
            relay2CheckBox = new CheckBox();
            relay3CheckBox = new CheckBox();
            relay4CheckBox = new CheckBox();
            heartbeatLayout = new FlowLayoutPanel();
            heartbeatLabel = new Label();
            heartbeatNumeric = new NumericUpDown();
            lastCommandLabel = new Label();
            publishStateLayout = new FlowLayoutPanel();
            publishStateButton = new Button();
            logGroup = new GroupBox();
            logLayout = new TableLayoutPanel();
            logRichTextBox = new RichTextBox();
            clearLogButton = new Button();
            footerLayout = new TableLayoutPanel();
            footerLeftLabel = new Label();
            footerRightLabel = new Label();
            rootLayout.SuspendLayout();
            headerLayout.SuspendLayout();
            titleLayout.SuspendLayout();
            statusLayout.SuspendLayout();
            configLayout.SuspendLayout();
            connectionGroup.SuspendLayout();
            connectionLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)mqttPortNumeric).BeginInit();
            connectionOptionsLayout.SuspendLayout();
            connectionButtonsLayout.SuspendLayout();
            deviceGroup.SuspendLayout();
            deviceLayout.SuspendLayout();
            deviceButtonsLayout.SuspendLayout();
            tabSwitchLayout.SuspendLayout();
            contentLayout.SuspendLayout();
            sensorPanel.SuspendLayout();
            sensorLayout.SuspendLayout();
            temperatureControlsLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)temperatureTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)temperatureNumeric).BeginInit();
            humidityControlsLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)humidityTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)humidityNumeric).BeginInit();
            ((System.ComponentModel.ISupportInitialize)intervalNumeric).BeginInit();
            publishReadingLayout.SuspendLayout();
            stripPanel.SuspendLayout();
            stripLayout.SuspendLayout();
            relaysLayout.SuspendLayout();
            heartbeatLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)heartbeatNumeric).BeginInit();
            publishStateLayout.SuspendLayout();
            logGroup.SuspendLayout();
            logLayout.SuspendLayout();
            footerLayout.SuspendLayout();
            SuspendLayout();
            // 
            // rootLayout
            // 
            rootLayout.ColumnCount = 1;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(headerLayout, 0, 0);
            rootLayout.Controls.Add(configLayout, 0, 1);
            rootLayout.Controls.Add(tabSwitchLayout, 0, 2);
            rootLayout.Controls.Add(contentLayout, 0, 3);
            rootLayout.Controls.Add(logGroup, 0, 4);
            rootLayout.Controls.Add(footerLayout, 0, 5);
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Location = new Point(0, 0);
            rootLayout.Margin = new Padding(0);
            rootLayout.Name = "rootLayout";
            rootLayout.Padding = new Padding(16);
            rootLayout.RowCount = 6;
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 220F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 180F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            rootLayout.Size = new Size(1180, 880);
            rootLayout.TabIndex = 0;
            // 
            // headerLayout
            // 
            headerLayout.ColumnCount = 2;
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            headerLayout.Controls.Add(titleLayout, 0, 0);
            headerLayout.Controls.Add(statusLayout, 1, 0);
            headerLayout.Dock = DockStyle.Fill;
            headerLayout.Location = new Point(16, 16);
            headerLayout.Margin = new Padding(0);
            headerLayout.Name = "headerLayout";
            headerLayout.RowCount = 1;
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            headerLayout.Size = new Size(1148, 56);
            headerLayout.TabIndex = 0;
            // 
            // titleLayout
            // 
            titleLayout.ColumnCount = 1;
            titleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            titleLayout.Controls.Add(titleLabel, 0, 0);
            titleLayout.Controls.Add(subtitleLabel, 0, 1);
            titleLayout.Dock = DockStyle.Fill;
            titleLayout.Location = new Point(0, 0);
            titleLayout.Margin = new Padding(0);
            titleLayout.Name = "titleLayout";
            titleLayout.RowCount = 2;
            titleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            titleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            titleLayout.Size = new Size(746, 56);
            titleLayout.TabIndex = 0;
            // 
            // titleLabel
            // 
            titleLabel.Dock = DockStyle.Fill;
            titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(248, 250, 252);
            titleLabel.Location = new Point(0, 0);
            titleLabel.Margin = new Padding(0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(746, 32);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "IoTmate Device Simulator";
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // subtitleLabel
            // 
            subtitleLabel.Dock = DockStyle.Fill;
            subtitleLabel.Font = new Font("Segoe UI", 9F);
            subtitleLabel.ForeColor = Color.FromArgb(148, 163, 184);
            subtitleLabel.Location = new Point(0, 32);
            subtitleLabel.Margin = new Padding(0);
            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.Size = new Size(746, 24);
            subtitleLabel.TabIndex = 1;
            subtitleLabel.Text = "Symulator urządzeń IoT";
            subtitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // statusLayout
            // 
            statusLayout.ColumnCount = 1;
            statusLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            statusLayout.Controls.Add(connectionStatusLabel, 0, 0);
            statusLayout.Controls.Add(tokenStatusLabel, 0, 1);
            statusLayout.Dock = DockStyle.Fill;
            statusLayout.Location = new Point(746, 0);
            statusLayout.Margin = new Padding(0);
            statusLayout.Name = "statusLayout";
            statusLayout.RowCount = 2;
            statusLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            statusLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            statusLayout.Size = new Size(402, 56);
            statusLayout.TabIndex = 1;
            // 
            // connectionStatusLabel
            // 
            connectionStatusLabel.Dock = DockStyle.Fill;
            connectionStatusLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            connectionStatusLabel.ForeColor = Color.FromArgb(248, 113, 113);
            connectionStatusLabel.Location = new Point(0, 0);
            connectionStatusLabel.Margin = new Padding(0);
            connectionStatusLabel.Name = "connectionStatusLabel";
            connectionStatusLabel.Size = new Size(402, 28);
            connectionStatusLabel.TabIndex = 0;
            connectionStatusLabel.Text = "MQTT: rozłączono";
            connectionStatusLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tokenStatusLabel
            // 
            tokenStatusLabel.Dock = DockStyle.Fill;
            tokenStatusLabel.Font = new Font("Segoe UI", 9F);
            tokenStatusLabel.ForeColor = Color.FromArgb(148, 163, 184);
            tokenStatusLabel.Location = new Point(0, 28);
            tokenStatusLabel.Margin = new Padding(0);
            tokenStatusLabel.Name = "tokenStatusLabel";
            tokenStatusLabel.Size = new Size(402, 28);
            tokenStatusLabel.TabIndex = 1;
            tokenStatusLabel.Text = "Backend: brak tokenu";
            tokenStatusLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // configLayout
            // 
            configLayout.ColumnCount = 2;
            configLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            configLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            configLayout.Controls.Add(connectionGroup, 0, 0);
            configLayout.Controls.Add(deviceGroup, 1, 0);
            configLayout.Dock = DockStyle.Fill;
            configLayout.Location = new Point(16, 72);
            configLayout.Margin = new Padding(0);
            configLayout.Name = "configLayout";
            configLayout.RowCount = 1;
            configLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            configLayout.Size = new Size(1148, 220);
            configLayout.TabIndex = 1;
            // 
            // connectionGroup
            // 
            connectionGroup.Controls.Add(connectionLayout);
            connectionGroup.Dock = DockStyle.Fill;
            connectionGroup.ForeColor = Color.FromArgb(226, 232, 240);
            connectionGroup.Location = new Point(0, 0);
            connectionGroup.Margin = new Padding(0, 0, 8, 0);
            connectionGroup.Name = "connectionGroup";
            connectionGroup.Padding = new Padding(12);
            connectionGroup.Size = new Size(566, 220);
            connectionGroup.TabIndex = 0;
            connectionGroup.TabStop = false;
            connectionGroup.Text = "Konfiguracja połączenia";
            // 
            // connectionLayout
            // 
            connectionLayout.ColumnCount = 2;
            connectionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            connectionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            connectionLayout.Controls.Add(backendUrlLabel, 0, 0);
            connectionLayout.Controls.Add(backendUrlTextBox, 1, 0);
            connectionLayout.Controls.Add(mqttHostLabel, 0, 1);
            connectionLayout.Controls.Add(mqttHostTextBox, 1, 1);
            connectionLayout.Controls.Add(mqttPortLabel, 0, 2);
            connectionLayout.Controls.Add(mqttPortNumeric, 1, 2);
            connectionLayout.Controls.Add(connectionOptionsLayout, 0, 3);
            connectionLayout.Controls.Add(connectionButtonsLayout, 0, 4);
            connectionLayout.Dock = DockStyle.Fill;
            connectionLayout.Location = new Point(12, 28);
            connectionLayout.Margin = new Padding(0);
            connectionLayout.Name = "connectionLayout";
            connectionLayout.RowCount = 5;
            connectionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            connectionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            connectionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            connectionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            connectionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            connectionLayout.Size = new Size(542, 180);
            connectionLayout.TabIndex = 0;
            // 
            // backendUrlLabel
            // 
            backendUrlLabel.Dock = DockStyle.Fill;
            backendUrlLabel.ForeColor = Color.FromArgb(148, 163, 184);
            backendUrlLabel.Location = new Point(0, 0);
            backendUrlLabel.Margin = new Padding(0);
            backendUrlLabel.Name = "backendUrlLabel";
            backendUrlLabel.Size = new Size(120, 32);
            backendUrlLabel.TabIndex = 0;
            backendUrlLabel.Text = "Backend URL";
            backendUrlLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // backendUrlTextBox
            // 
            backendUrlTextBox.BackColor = Color.FromArgb(15, 23, 42);
            backendUrlTextBox.BorderStyle = BorderStyle.FixedSingle;
            backendUrlTextBox.Dock = DockStyle.Fill;
            backendUrlTextBox.ForeColor = Color.FromArgb(226, 232, 240);
            backendUrlTextBox.Location = new Point(120, 4);
            backendUrlTextBox.Margin = new Padding(0, 4, 0, 4);
            backendUrlTextBox.Name = "backendUrlTextBox";
            backendUrlTextBox.Size = new Size(422, 23);
            backendUrlTextBox.TabIndex = 1;
            backendUrlTextBox.Text = "https://api.iotmate.date";
            // 
            // mqttHostLabel
            // 
            mqttHostLabel.Dock = DockStyle.Fill;
            mqttHostLabel.ForeColor = Color.FromArgb(148, 163, 184);
            mqttHostLabel.Location = new Point(0, 32);
            mqttHostLabel.Margin = new Padding(0);
            mqttHostLabel.Name = "mqttHostLabel";
            mqttHostLabel.Size = new Size(120, 32);
            mqttHostLabel.TabIndex = 2;
            mqttHostLabel.Text = "Host MQTT";
            mqttHostLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // mqttHostTextBox
            // 
            mqttHostTextBox.BackColor = Color.FromArgb(15, 23, 42);
            mqttHostTextBox.BorderStyle = BorderStyle.FixedSingle;
            mqttHostTextBox.Dock = DockStyle.Fill;
            mqttHostTextBox.ForeColor = Color.FromArgb(226, 232, 240);
            mqttHostTextBox.Location = new Point(120, 36);
            mqttHostTextBox.Margin = new Padding(0, 4, 0, 4);
            mqttHostTextBox.Name = "mqttHostTextBox";
            mqttHostTextBox.Size = new Size(422, 23);
            mqttHostTextBox.TabIndex = 3;
            mqttHostTextBox.Text = "mqtt.iotmate.date";
            // 
            // mqttPortLabel
            // 
            mqttPortLabel.Dock = DockStyle.Fill;
            mqttPortLabel.ForeColor = Color.FromArgb(148, 163, 184);
            mqttPortLabel.Location = new Point(0, 64);
            mqttPortLabel.Margin = new Padding(0);
            mqttPortLabel.Name = "mqttPortLabel";
            mqttPortLabel.Size = new Size(120, 32);
            mqttPortLabel.TabIndex = 4;
            mqttPortLabel.Text = "Port MQTT";
            mqttPortLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // mqttPortNumeric
            // 
            mqttPortNumeric.BackColor = Color.FromArgb(15, 23, 42);
            mqttPortNumeric.BorderStyle = BorderStyle.FixedSingle;
            mqttPortNumeric.Dock = DockStyle.Fill;
            mqttPortNumeric.ForeColor = Color.FromArgb(226, 232, 240);
            mqttPortNumeric.Location = new Point(120, 68);
            mqttPortNumeric.Margin = new Padding(0, 4, 0, 4);
            mqttPortNumeric.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            mqttPortNumeric.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            mqttPortNumeric.Name = "mqttPortNumeric";
            mqttPortNumeric.Size = new Size(422, 23);
            mqttPortNumeric.TabIndex = 5;
            mqttPortNumeric.Value = new decimal(new int[] { 8883, 0, 0, 0 });
            // 
            // connectionOptionsLayout
            // 
            connectionLayout.SetColumnSpan(connectionOptionsLayout, 2);
            connectionOptionsLayout.Controls.Add(tlsCheckBox);
            connectionOptionsLayout.Controls.Add(ignoreCertCheckBox);
            connectionOptionsLayout.Dock = DockStyle.Fill;
            connectionOptionsLayout.Location = new Point(0, 96);
            connectionOptionsLayout.Margin = new Padding(0);
            connectionOptionsLayout.Name = "connectionOptionsLayout";
            connectionOptionsLayout.Size = new Size(542, 32);
            connectionOptionsLayout.TabIndex = 6;
            connectionOptionsLayout.WrapContents = false;
            // 
            // tlsCheckBox
            // 
            tlsCheckBox.AutoSize = true;
            tlsCheckBox.Checked = true;
            tlsCheckBox.CheckState = CheckState.Checked;
            tlsCheckBox.ForeColor = Color.FromArgb(203, 213, 225);
            tlsCheckBox.Location = new Point(0, 6);
            tlsCheckBox.Margin = new Padding(0, 6, 24, 0);
            tlsCheckBox.Name = "tlsCheckBox";
            tlsCheckBox.Size = new Size(45, 19);
            tlsCheckBox.TabIndex = 0;
            tlsCheckBox.Text = "TLS";
            tlsCheckBox.UseVisualStyleBackColor = true;
            tlsCheckBox.CheckedChanged += TlsCheckBox_CheckedChanged;
            // 
            // ignoreCertCheckBox
            // 
            ignoreCertCheckBox.AutoSize = true;
            ignoreCertCheckBox.Checked = true;
            ignoreCertCheckBox.CheckState = CheckState.Checked;
            ignoreCertCheckBox.ForeColor = Color.FromArgb(203, 213, 225);
            ignoreCertCheckBox.Location = new Point(69, 6);
            ignoreCertCheckBox.Margin = new Padding(0, 6, 0, 0);
            ignoreCertCheckBox.Name = "ignoreCertCheckBox";
            ignoreCertCheckBox.Size = new Size(185, 19);
            ignoreCertCheckBox.TabIndex = 1;
            ignoreCertCheckBox.Text = "Ignoruj błędy certyfikatu (dev)";
            ignoreCertCheckBox.UseVisualStyleBackColor = true;
            // 
            // connectionButtonsLayout
            // 
            connectionLayout.SetColumnSpan(connectionButtonsLayout, 2);
            connectionButtonsLayout.Controls.Add(connectButton);
            connectionButtonsLayout.Controls.Add(disconnectButton);
            connectionButtonsLayout.Dock = DockStyle.Fill;
            connectionButtonsLayout.Location = new Point(0, 132);
            connectionButtonsLayout.Margin = new Padding(0, 4, 0, 0);
            connectionButtonsLayout.Name = "connectionButtonsLayout";
            connectionButtonsLayout.Size = new Size(542, 48);
            connectionButtonsLayout.TabIndex = 7;
            connectionButtonsLayout.WrapContents = false;
            // 
            // connectButton
            // 
            connectButton.BackColor = Color.FromArgb(37, 99, 235);
            connectButton.Cursor = Cursors.Hand;
            connectButton.FlatAppearance.BorderSize = 0;
            connectButton.FlatStyle = FlatStyle.Flat;
            connectButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            connectButton.ForeColor = Color.White;
            connectButton.Location = new Point(0, 0);
            connectButton.Margin = new Padding(0, 0, 8, 0);
            connectButton.Name = "connectButton";
            connectButton.Size = new Size(120, 32);
            connectButton.TabIndex = 0;
            connectButton.Text = "Połącz";
            connectButton.UseVisualStyleBackColor = false;
            connectButton.Click += ConnectButton_Click;
            // 
            // disconnectButton
            // 
            disconnectButton.BackColor = Color.FromArgb(30, 41, 59);
            disconnectButton.Cursor = Cursors.Hand;
            disconnectButton.FlatAppearance.BorderColor = Color.FromArgb(51, 65, 85);
            disconnectButton.FlatStyle = FlatStyle.Flat;
            disconnectButton.ForeColor = Color.FromArgb(226, 232, 240);
            disconnectButton.Location = new Point(128, 0);
            disconnectButton.Margin = new Padding(0);
            disconnectButton.Name = "disconnectButton";
            disconnectButton.Size = new Size(120, 32);
            disconnectButton.TabIndex = 1;
            disconnectButton.Text = "Rozłącz";
            disconnectButton.UseVisualStyleBackColor = false;
            disconnectButton.Click += DisconnectButton_Click;
            // 
            // deviceGroup
            // 
            deviceGroup.Controls.Add(deviceLayout);
            deviceGroup.Dock = DockStyle.Fill;
            deviceGroup.ForeColor = Color.FromArgb(226, 232, 240);
            deviceGroup.Location = new Point(582, 0);
            deviceGroup.Margin = new Padding(8, 0, 0, 0);
            deviceGroup.Name = "deviceGroup";
            deviceGroup.Padding = new Padding(12);
            deviceGroup.Size = new Size(566, 220);
            deviceGroup.TabIndex = 1;
            deviceGroup.TabStop = false;
            deviceGroup.Text = "Parametry urządzenia i zapisane sesje";
            // 
            // deviceLayout
            // 
            deviceLayout.ColumnCount = 2;
            deviceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            deviceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            deviceLayout.Controls.Add(savedDevicesLabel, 0, 0);
            deviceLayout.Controls.Add(savedDevicesComboBox, 1, 0);
            deviceLayout.Controls.Add(macLabel, 0, 1);
            deviceLayout.Controls.Add(macTextBox, 1, 1);
            deviceLayout.Controls.Add(deviceSecretLabel, 0, 2);
            deviceLayout.Controls.Add(deviceSecretTextBox, 1, 2);
            deviceLayout.Controls.Add(deviceTypeLabel, 0, 3);
            deviceLayout.Controls.Add(deviceTypeComboBox, 1, 3);
            deviceLayout.Controls.Add(deviceButtonsLayout, 0, 4);
            deviceLayout.Dock = DockStyle.Fill;
            deviceLayout.Location = new Point(12, 28);
            deviceLayout.Margin = new Padding(0);
            deviceLayout.Name = "deviceLayout";
            deviceLayout.RowCount = 5;
            deviceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            deviceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            deviceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            deviceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            deviceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            deviceLayout.Size = new Size(542, 180);
            deviceLayout.TabIndex = 0;
            // 
            // savedDevicesLabel
            // 
            savedDevicesLabel.Dock = DockStyle.Fill;
            savedDevicesLabel.ForeColor = Color.FromArgb(148, 163, 184);
            savedDevicesLabel.Location = new Point(0, 0);
            savedDevicesLabel.Margin = new Padding(0);
            savedDevicesLabel.Name = "savedDevicesLabel";
            savedDevicesLabel.Size = new Size(130, 30);
            savedDevicesLabel.TabIndex = 0;
            savedDevicesLabel.Text = "Zapisane urz.";
            savedDevicesLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // savedDevicesComboBox
            // 
            savedDevicesComboBox.BackColor = Color.FromArgb(15, 23, 42);
            savedDevicesComboBox.Dock = DockStyle.Fill;
            savedDevicesComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            savedDevicesComboBox.FlatStyle = FlatStyle.Flat;
            savedDevicesComboBox.ForeColor = Color.FromArgb(226, 232, 240);
            savedDevicesComboBox.Location = new Point(130, 3);
            savedDevicesComboBox.Margin = new Padding(0, 3, 0, 3);
            savedDevicesComboBox.Name = "savedDevicesComboBox";
            savedDevicesComboBox.Size = new Size(412, 23);
            savedDevicesComboBox.TabIndex = 1;
            savedDevicesComboBox.SelectedIndexChanged += SavedDevicesComboBox_SelectedIndexChanged;
            // 
            // macLabel
            // 
            macLabel.Dock = DockStyle.Fill;
            macLabel.ForeColor = Color.FromArgb(148, 163, 184);
            macLabel.Location = new Point(0, 30);
            macLabel.Margin = new Padding(0);
            macLabel.Name = "macLabel";
            macLabel.Size = new Size(130, 28);
            macLabel.TabIndex = 2;
            macLabel.Text = "MAC / Device ID";
            macLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // macTextBox
            // 
            macTextBox.BackColor = Color.FromArgb(15, 23, 42);
            macTextBox.BorderStyle = BorderStyle.FixedSingle;
            macTextBox.Dock = DockStyle.Fill;
            macTextBox.ForeColor = Color.FromArgb(226, 232, 240);
            macTextBox.Location = new Point(130, 33);
            macTextBox.Margin = new Padding(0, 3, 0, 2);
            macTextBox.MaxLength = 12;
            macTextBox.Name = "macTextBox";
            macTextBox.PlaceholderText = "np. A1B2C3D4E5F6";
            macTextBox.Size = new Size(412, 23);
            macTextBox.TabIndex = 3;
            // 
            // deviceSecretLabel
            // 
            deviceSecretLabel.Dock = DockStyle.Fill;
            deviceSecretLabel.ForeColor = Color.FromArgb(148, 163, 184);
            deviceSecretLabel.Location = new Point(0, 58);
            deviceSecretLabel.Margin = new Padding(0);
            deviceSecretLabel.Name = "deviceSecretLabel";
            deviceSecretLabel.Size = new Size(130, 28);
            deviceSecretLabel.TabIndex = 4;
            deviceSecretLabel.Text = "Sekret sprzętowy";
            deviceSecretLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // deviceSecretTextBox
            // 
            deviceSecretTextBox.BackColor = Color.FromArgb(15, 23, 42);
            deviceSecretTextBox.BorderStyle = BorderStyle.FixedSingle;
            deviceSecretTextBox.Dock = DockStyle.Fill;
            deviceSecretTextBox.ForeColor = Color.FromArgb(226, 232, 240);
            deviceSecretTextBox.Location = new Point(130, 61);
            deviceSecretTextBox.Margin = new Padding(0, 3, 0, 2);
            deviceSecretTextBox.Name = "deviceSecretTextBox";
            deviceSecretTextBox.PlaceholderText = "klucz uwierzytelniający";
            deviceSecretTextBox.Size = new Size(412, 23);
            deviceSecretTextBox.TabIndex = 5;
            // 
            // deviceTypeLabel
            // 
            deviceTypeLabel.Dock = DockStyle.Fill;
            deviceTypeLabel.ForeColor = Color.FromArgb(148, 163, 184);
            deviceTypeLabel.Location = new Point(0, 86);
            deviceTypeLabel.Margin = new Padding(0);
            deviceTypeLabel.Name = "deviceTypeLabel";
            deviceTypeLabel.Size = new Size(130, 28);
            deviceTypeLabel.TabIndex = 6;
            deviceTypeLabel.Text = "Typ urządzenia";
            deviceTypeLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // deviceTypeComboBox
            // 
            deviceTypeComboBox.BackColor = Color.FromArgb(15, 23, 42);
            deviceTypeComboBox.Dock = DockStyle.Fill;
            deviceTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            deviceTypeComboBox.FlatStyle = FlatStyle.Flat;
            deviceTypeComboBox.ForeColor = Color.FromArgb(226, 232, 240);
            deviceTypeComboBox.Items.AddRange(new object[] { "Czujnik środowiskowy", "Listwa zasilająca" });
            deviceTypeComboBox.Location = new Point(130, 89);
            deviceTypeComboBox.Margin = new Padding(0, 3, 0, 2);
            deviceTypeComboBox.Name = "deviceTypeComboBox";
            deviceTypeComboBox.Size = new Size(412, 23);
            deviceTypeComboBox.TabIndex = 7;
            deviceTypeComboBox.SelectedIndexChanged += DeviceTypeComboBox_SelectedIndexChanged;
            // 
            // deviceButtonsLayout
            // 
            deviceLayout.SetColumnSpan(deviceButtonsLayout, 2);
            deviceButtonsLayout.Controls.Add(registerButton);
            deviceButtonsLayout.Controls.Add(clearDeviceButton);
            deviceButtonsLayout.Dock = DockStyle.Fill;
            deviceButtonsLayout.Location = new Point(0, 118);
            deviceButtonsLayout.Margin = new Padding(0, 4, 0, 0);
            deviceButtonsLayout.Name = "deviceButtonsLayout";
            deviceButtonsLayout.Size = new Size(542, 62);
            deviceButtonsLayout.TabIndex = 8;
            deviceButtonsLayout.WrapContents = false;
            // 
            // registerButton
            // 
            registerButton.BackColor = Color.FromArgb(37, 99, 235);
            registerButton.Cursor = Cursors.Hand;
            registerButton.FlatAppearance.BorderSize = 0;
            registerButton.FlatStyle = FlatStyle.Flat;
            registerButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            registerButton.ForeColor = Color.White;
            registerButton.Location = new Point(0, 0);
            registerButton.Margin = new Padding(0, 0, 8, 0);
            registerButton.Name = "registerButton";
            registerButton.Size = new Size(130, 32);
            registerButton.TabIndex = 0;
            registerButton.Text = "Zarejestruj";
            registerButton.UseVisualStyleBackColor = false;
            registerButton.Click += RegisterButton_Click;
            // 
            // clearDeviceButton
            // 
            clearDeviceButton.BackColor = Color.FromArgb(30, 41, 59);
            clearDeviceButton.Cursor = Cursors.Hand;
            clearDeviceButton.FlatAppearance.BorderColor = Color.FromArgb(51, 65, 85);
            clearDeviceButton.FlatStyle = FlatStyle.Flat;
            clearDeviceButton.ForeColor = Color.FromArgb(226, 232, 240);
            clearDeviceButton.Location = new Point(138, 0);
            clearDeviceButton.Margin = new Padding(0);
            clearDeviceButton.Name = "clearDeviceButton";
            clearDeviceButton.Size = new Size(130, 32);
            clearDeviceButton.TabIndex = 1;
            clearDeviceButton.Text = "Wyczyść dane";
            clearDeviceButton.UseVisualStyleBackColor = false;
            clearDeviceButton.Click += ClearDeviceButton_Click;
            // 
            // tabSwitchLayout
            // 
            tabSwitchLayout.Controls.Add(sensorTabButton);
            tabSwitchLayout.Controls.Add(stripTabButton);
            tabSwitchLayout.Dock = DockStyle.Fill;
            tabSwitchLayout.Location = new Point(16, 296);
            tabSwitchLayout.Margin = new Padding(0, 4, 0, 0);
            tabSwitchLayout.Name = "tabSwitchLayout";
            tabSwitchLayout.Size = new Size(1148, 44);
            tabSwitchLayout.TabIndex = 2;
            tabSwitchLayout.WrapContents = false;
            // 
            // sensorTabButton
            // 
            sensorTabButton.BackColor = Color.FromArgb(37, 99, 235);
            sensorTabButton.Cursor = Cursors.Hand;
            sensorTabButton.FlatAppearance.BorderSize = 0;
            sensorTabButton.FlatStyle = FlatStyle.Flat;
            sensorTabButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            sensorTabButton.ForeColor = Color.White;
            sensorTabButton.Location = new Point(0, 0);
            sensorTabButton.Margin = new Padding(0, 0, 8, 0);
            sensorTabButton.Name = "sensorTabButton";
            sensorTabButton.Size = new Size(150, 36);
            sensorTabButton.TabIndex = 0;
            sensorTabButton.Text = "Czujnik Środowiskowy";
            sensorTabButton.UseVisualStyleBackColor = false;
            sensorTabButton.Click += SensorTabButton_Click;
            // 
            // stripTabButton
            // 
            stripTabButton.BackColor = Color.FromArgb(30, 41, 59);
            stripTabButton.Cursor = Cursors.Hand;
            stripTabButton.FlatAppearance.BorderColor = Color.FromArgb(51, 65, 85);
            stripTabButton.FlatStyle = FlatStyle.Flat;
            stripTabButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            stripTabButton.ForeColor = Color.FromArgb(226, 232, 240);
            stripTabButton.Location = new Point(158, 0);
            stripTabButton.Margin = new Padding(0);
            stripTabButton.Name = "stripTabButton";
            stripTabButton.Size = new Size(150, 36);
            stripTabButton.TabIndex = 1;
            stripTabButton.Text = "Listwa Zasilająca";
            stripTabButton.UseVisualStyleBackColor = false;
            stripTabButton.Click += StripTabButton_Click;
            // 
            // contentLayout
            // 
            contentLayout.Controls.Add(sensorPanel);
            contentLayout.Controls.Add(stripPanel);
            contentLayout.Dock = DockStyle.Fill;
            contentLayout.Location = new Point(16, 340);
            contentLayout.Margin = new Padding(0);
            contentLayout.Name = "contentLayout";
            contentLayout.Size = new Size(1148, 316);
            contentLayout.TabIndex = 3;
            // 
            // sensorPanel
            // 
            sensorPanel.Controls.Add(sensorLayout);
            sensorPanel.Dock = DockStyle.Fill;
            sensorPanel.Location = new Point(0, 0);
            sensorPanel.Margin = new Padding(0);
            sensorPanel.Name = "sensorPanel";
            sensorPanel.Size = new Size(1148, 316);
            sensorPanel.TabIndex = 0;
            // 
            // sensorLayout
            // 
            sensorLayout.ColumnCount = 2;
            sensorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            sensorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            sensorLayout.Controls.Add(temperatureLabel, 0, 0);
            sensorLayout.Controls.Add(temperatureControlsLayout, 1, 0);
            sensorLayout.Controls.Add(humidityLabel, 0, 1);
            sensorLayout.Controls.Add(humidityControlsLayout, 1, 1);
            sensorLayout.Controls.Add(intervalLabel, 0, 2);
            sensorLayout.Controls.Add(intervalNumeric, 1, 2);
            sensorLayout.Controls.Add(autoPublishCheckBox, 0, 3);
            sensorLayout.Controls.Add(payloadLabel, 0, 4);
            sensorLayout.Controls.Add(payloadPreviewLabel, 1, 4);
            sensorLayout.Controls.Add(publishReadingLayout, 0, 5);
            sensorLayout.Dock = DockStyle.Fill;
            sensorLayout.Location = new Point(0, 0);
            sensorLayout.Margin = new Padding(0);
            sensorLayout.Name = "sensorLayout";
            sensorLayout.RowCount = 6;
            sensorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            sensorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            sensorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            sensorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            sensorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            sensorLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            sensorLayout.Size = new Size(1148, 316);
            sensorLayout.TabIndex = 0;
            // 
            // temperatureLabel
            // 
            temperatureLabel.Dock = DockStyle.Fill;
            temperatureLabel.ForeColor = Color.FromArgb(226, 232, 240);
            temperatureLabel.Location = new Point(0, 0);
            temperatureLabel.Margin = new Padding(0);
            temperatureLabel.Name = "temperatureLabel";
            temperatureLabel.Size = new Size(160, 42);
            temperatureLabel.TabIndex = 0;
            temperatureLabel.Text = "Temperatura (°C)";
            temperatureLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // temperatureControlsLayout
            // 
            temperatureControlsLayout.Controls.Add(temperatureTrackBar);
            temperatureControlsLayout.Controls.Add(temperatureNumeric);
            temperatureControlsLayout.Dock = DockStyle.Fill;
            temperatureControlsLayout.Location = new Point(160, 0);
            temperatureControlsLayout.Margin = new Padding(0);
            temperatureControlsLayout.Name = "temperatureControlsLayout";
            temperatureControlsLayout.Size = new Size(988, 42);
            temperatureControlsLayout.TabIndex = 1;
            temperatureControlsLayout.WrapContents = false;
            // 
            // temperatureTrackBar
            // 
            temperatureTrackBar.Location = new Point(0, 4);
            temperatureTrackBar.Margin = new Padding(0, 4, 12, 0);
            temperatureTrackBar.Maximum = 50;
            temperatureTrackBar.Minimum = -10;
            temperatureTrackBar.Name = "temperatureTrackBar";
            temperatureTrackBar.Size = new Size(350, 45);
            temperatureTrackBar.TabIndex = 0;
            temperatureTrackBar.Value = 22;
            temperatureTrackBar.ValueChanged += TemperatureTrackBar_ValueChanged;
            // 
            // temperatureNumeric
            // 
            temperatureNumeric.BackColor = Color.FromArgb(15, 23, 42);
            temperatureNumeric.DecimalPlaces = 1;
            temperatureNumeric.ForeColor = Color.FromArgb(226, 232, 240);
            temperatureNumeric.Location = new Point(362, 6);
            temperatureNumeric.Margin = new Padding(0, 6, 0, 0);
            temperatureNumeric.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            temperatureNumeric.Minimum = new decimal(new int[] { 10, 0, 0, int.MinValue });
            temperatureNumeric.Name = "temperatureNumeric";
            temperatureNumeric.Size = new Size(100, 23);
            temperatureNumeric.TabIndex = 1;
            temperatureNumeric.Value = new decimal(new int[] { 22, 0, 0, 0 });
            temperatureNumeric.ValueChanged += TemperatureNumeric_ValueChanged;
            // 
            // humidityLabel
            // 
            humidityLabel.Dock = DockStyle.Fill;
            humidityLabel.ForeColor = Color.FromArgb(226, 232, 240);
            humidityLabel.Location = new Point(0, 42);
            humidityLabel.Margin = new Padding(0);
            humidityLabel.Name = "humidityLabel";
            humidityLabel.Size = new Size(160, 42);
            humidityLabel.TabIndex = 2;
            humidityLabel.Text = "Wilgotność (%)";
            humidityLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // humidityControlsLayout
            // 
            humidityControlsLayout.Controls.Add(humidityTrackBar);
            humidityControlsLayout.Controls.Add(humidityNumeric);
            humidityControlsLayout.Dock = DockStyle.Fill;
            humidityControlsLayout.Location = new Point(160, 42);
            humidityControlsLayout.Margin = new Padding(0);
            humidityControlsLayout.Name = "humidityControlsLayout";
            humidityControlsLayout.Size = new Size(988, 42);
            humidityControlsLayout.TabIndex = 3;
            humidityControlsLayout.WrapContents = false;
            // 
            // humidityTrackBar
            // 
            humidityTrackBar.Location = new Point(0, 4);
            humidityTrackBar.Margin = new Padding(0, 4, 12, 0);
            humidityTrackBar.Maximum = 100;
            humidityTrackBar.Name = "humidityTrackBar";
            humidityTrackBar.Size = new Size(350, 45);
            humidityTrackBar.TabIndex = 0;
            humidityTrackBar.Value = 50;
            humidityTrackBar.ValueChanged += HumidityTrackBar_ValueChanged;
            // 
            // humidityNumeric
            // 
            humidityNumeric.BackColor = Color.FromArgb(15, 23, 42);
            humidityNumeric.DecimalPlaces = 1;
            humidityNumeric.ForeColor = Color.FromArgb(226, 232, 240);
            humidityNumeric.Location = new Point(362, 6);
            humidityNumeric.Margin = new Padding(0, 6, 0, 0);
            humidityNumeric.Name = "humidityNumeric";
            humidityNumeric.Size = new Size(100, 23);
            humidityNumeric.TabIndex = 1;
            humidityNumeric.Value = new decimal(new int[] { 50, 0, 0, 0 });
            humidityNumeric.ValueChanged += HumidityNumeric_ValueChanged;
            // 
            // intervalLabel
            // 
            intervalLabel.Dock = DockStyle.Fill;
            intervalLabel.ForeColor = Color.FromArgb(226, 232, 240);
            intervalLabel.Location = new Point(0, 84);
            intervalLabel.Margin = new Padding(0);
            intervalLabel.Name = "intervalLabel";
            intervalLabel.Size = new Size(160, 40);
            intervalLabel.TabIndex = 4;
            intervalLabel.Text = "Interwał pomiarów (ms)";
            intervalLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // intervalNumeric
            // 
            intervalNumeric.BackColor = Color.FromArgb(15, 23, 42);
            intervalNumeric.Dock = DockStyle.Left;
            intervalNumeric.ForeColor = Color.FromArgb(226, 232, 240);
            intervalNumeric.Location = new Point(160, 92);
            intervalNumeric.Margin = new Padding(0, 8, 0, 8);
            intervalNumeric.Maximum = new decimal(new int[] { 600000, 0, 0, 0 });
            intervalNumeric.Minimum = new decimal(new int[] { 500, 0, 0, 0 });
            intervalNumeric.Name = "intervalNumeric";
            intervalNumeric.Size = new Size(150, 23);
            intervalNumeric.TabIndex = 5;
            intervalNumeric.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            intervalNumeric.ValueChanged += IntervalNumeric_ValueChanged;
            // 
            // autoPublishCheckBox
            // 
            autoPublishCheckBox.AutoSize = true;
            sensorLayout.SetColumnSpan(autoPublishCheckBox, 2);
            autoPublishCheckBox.ForeColor = Color.FromArgb(226, 232, 240);
            autoPublishCheckBox.Location = new Point(0, 128);
            autoPublishCheckBox.Margin = new Padding(0, 4, 0, 4);
            autoPublishCheckBox.Name = "autoPublishCheckBox";
            autoPublishCheckBox.Size = new Size(188, 19);
            autoPublishCheckBox.TabIndex = 6;
            autoPublishCheckBox.Text = "Automatyczna publikacja w tle";
            autoPublishCheckBox.UseVisualStyleBackColor = true;
            autoPublishCheckBox.CheckedChanged += AutoPublishCheckBox_CheckedChanged;
            // 
            // payloadLabel
            // 
            payloadLabel.Dock = DockStyle.Fill;
            payloadLabel.ForeColor = Color.FromArgb(148, 163, 184);
            payloadLabel.Location = new Point(0, 160);
            payloadLabel.Margin = new Padding(0);
            payloadLabel.Name = "payloadLabel";
            payloadLabel.Size = new Size(160, 40);
            payloadLabel.TabIndex = 7;
            payloadLabel.Text = "Podgląd Payload JSON:";
            payloadLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // payloadPreviewLabel
            // 
            payloadPreviewLabel.Dock = DockStyle.Fill;
            payloadPreviewLabel.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
            payloadPreviewLabel.ForeColor = Color.FromArgb(74, 222, 128);
            payloadPreviewLabel.Location = new Point(160, 160);
            payloadPreviewLabel.Margin = new Padding(0);
            payloadPreviewLabel.Name = "payloadPreviewLabel";
            payloadPreviewLabel.Size = new Size(988, 40);
            payloadPreviewLabel.TabIndex = 8;
            payloadPreviewLabel.Text = "{\"temperature\":22.0,\"humidity\":50.0}";
            payloadPreviewLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // publishReadingLayout
            // 
            sensorLayout.SetColumnSpan(publishReadingLayout, 2);
            publishReadingLayout.Controls.Add(publishReadingButton);
            publishReadingLayout.Dock = DockStyle.Fill;
            publishReadingLayout.Location = new Point(0, 208);
            publishReadingLayout.Margin = new Padding(0, 8, 0, 0);
            publishReadingLayout.Name = "publishReadingLayout";
            publishReadingLayout.Size = new Size(1148, 108);
            publishReadingLayout.TabIndex = 9;
            // 
            // publishReadingButton
            // 
            publishReadingButton.BackColor = Color.FromArgb(30, 41, 59);
            publishReadingButton.Cursor = Cursors.Hand;
            publishReadingButton.FlatAppearance.BorderColor = Color.FromArgb(51, 65, 85);
            publishReadingButton.FlatStyle = FlatStyle.Flat;
            publishReadingButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            publishReadingButton.ForeColor = Color.FromArgb(226, 232, 240);
            publishReadingButton.Location = new Point(0, 0);
            publishReadingButton.Margin = new Padding(0);
            publishReadingButton.Name = "publishReadingButton";
            publishReadingButton.Size = new Size(160, 36);
            publishReadingButton.TabIndex = 0;
            publishReadingButton.Text = "Wyślij odczyt jednorazowo";
            publishReadingButton.UseVisualStyleBackColor = false;
            publishReadingButton.Click += PublishReadingButton_Click;
            // 
            // stripPanel
            // 
            stripPanel.Controls.Add(stripLayout);
            stripPanel.Dock = DockStyle.Fill;
            stripPanel.Location = new Point(0, 0);
            stripPanel.Margin = new Padding(0);
            stripPanel.Name = "stripPanel";
            stripPanel.Size = new Size(1148, 316);
            stripPanel.TabIndex = 1;
            stripPanel.Visible = false;
            // 
            // stripLayout
            // 
            stripLayout.ColumnCount = 1;
            stripLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            stripLayout.Controls.Add(relaysLayout, 0, 0);
            stripLayout.Controls.Add(heartbeatLayout, 0, 1);
            stripLayout.Controls.Add(lastCommandLabel, 0, 2);
            stripLayout.Controls.Add(publishStateLayout, 0, 3);
            stripLayout.Dock = DockStyle.Fill;
            stripLayout.Location = new Point(0, 0);
            stripLayout.Margin = new Padding(0);
            stripLayout.Name = "stripLayout";
            stripLayout.RowCount = 4;
            stripLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            stripLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            stripLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            stripLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            stripLayout.Size = new Size(1148, 316);
            stripLayout.TabIndex = 0;
            // 
            // relaysLayout
            // 
            relaysLayout.ColumnCount = 4;
            relaysLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            relaysLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            relaysLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            relaysLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            relaysLayout.Controls.Add(relay1CheckBox, 0, 0);
            relaysLayout.Controls.Add(relay2CheckBox, 1, 0);
            relaysLayout.Controls.Add(relay3CheckBox, 2, 0);
            relaysLayout.Controls.Add(relay4CheckBox, 3, 0);
            relaysLayout.Dock = DockStyle.Fill;
            relaysLayout.Location = new Point(0, 0);
            relaysLayout.Margin = new Padding(0);
            relaysLayout.Name = "relaysLayout";
            relaysLayout.RowCount = 1;
            relaysLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            relaysLayout.Size = new Size(1148, 50);
            relaysLayout.TabIndex = 0;
            // 
            // relay1CheckBox
            // 
            relay1CheckBox.AutoSize = true;
            relay1CheckBox.Dock = DockStyle.Fill;
            relay1CheckBox.ForeColor = Color.FromArgb(226, 232, 240);
            relay1CheckBox.Location = new Point(0, 0);
            relay1CheckBox.Margin = new Padding(0, 0, 16, 0);
            relay1CheckBox.Name = "relay1CheckBox";
            relay1CheckBox.Size = new Size(114, 50);
            relay1CheckBox.TabIndex = 0;
            relay1CheckBox.Text = "Gniazdo 1";
            relay1CheckBox.UseVisualStyleBackColor = true;
            // 
            // relay2CheckBox
            // 
            relay2CheckBox.AutoSize = true;
            relay2CheckBox.Dock = DockStyle.Fill;
            relay2CheckBox.ForeColor = Color.FromArgb(226, 232, 240);
            relay2CheckBox.Location = new Point(130, 0);
            relay2CheckBox.Margin = new Padding(0, 0, 16, 0);
            relay2CheckBox.Name = "relay2CheckBox";
            relay2CheckBox.Size = new Size(114, 50);
            relay2CheckBox.TabIndex = 1;
            relay2CheckBox.Text = "Gniazdo 2";
            relay2CheckBox.UseVisualStyleBackColor = true;
            // 
            // relay3CheckBox
            // 
            relay3CheckBox.AutoSize = true;
            relay3CheckBox.Dock = DockStyle.Fill;
            relay3CheckBox.ForeColor = Color.FromArgb(226, 232, 240);
            relay3CheckBox.Location = new Point(260, 0);
            relay3CheckBox.Margin = new Padding(0, 0, 16, 0);
            relay3CheckBox.Name = "relay3CheckBox";
            relay3CheckBox.Size = new Size(114, 50);
            relay3CheckBox.TabIndex = 2;
            relay3CheckBox.Text = "Gniazdo 3";
            relay3CheckBox.UseVisualStyleBackColor = true;
            // 
            // relay4CheckBox
            // 
            relay4CheckBox.AutoSize = true;
            relay4CheckBox.Dock = DockStyle.Fill;
            relay4CheckBox.ForeColor = Color.FromArgb(226, 232, 240);
            relay4CheckBox.Location = new Point(390, 0);
            relay4CheckBox.Margin = new Padding(0);
            relay4CheckBox.Name = "relay4CheckBox";
            relay4CheckBox.Size = new Size(758, 50);
            relay4CheckBox.TabIndex = 3;
            relay4CheckBox.Text = "Gniazdo 4";
            relay4CheckBox.UseVisualStyleBackColor = true;
            // 
            // heartbeatLayout
            // 
            heartbeatLayout.Controls.Add(heartbeatLabel);
            heartbeatLayout.Controls.Add(heartbeatNumeric);
            heartbeatLayout.Dock = DockStyle.Fill;
            heartbeatLayout.Location = new Point(0, 50);
            heartbeatLayout.Margin = new Padding(0);
            heartbeatLayout.Name = "heartbeatLayout";
            heartbeatLayout.Size = new Size(1148, 42);
            heartbeatLayout.TabIndex = 1;
            heartbeatLayout.WrapContents = false;
            // 
            // heartbeatLabel
            // 
            heartbeatLabel.ForeColor = Color.FromArgb(226, 232, 240);
            heartbeatLabel.Location = new Point(0, 6);
            heartbeatLabel.Margin = new Padding(0, 6, 12, 0);
            heartbeatLabel.Name = "heartbeatLabel";
            heartbeatLabel.Size = new Size(150, 24);
            heartbeatLabel.TabIndex = 0;
            heartbeatLabel.Text = "Interwał Heartbeat (ms)";
            heartbeatLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // heartbeatNumeric
            // 
            heartbeatNumeric.BackColor = Color.FromArgb(15, 23, 42);
            heartbeatNumeric.ForeColor = Color.FromArgb(226, 232, 240);
            heartbeatNumeric.Location = new Point(162, 6);
            heartbeatNumeric.Margin = new Padding(0, 6, 0, 0);
            heartbeatNumeric.Maximum = new decimal(new int[] { 600000, 0, 0, 0 });
            heartbeatNumeric.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
            heartbeatNumeric.Name = "heartbeatNumeric";
            heartbeatNumeric.Size = new Size(150, 23);
            heartbeatNumeric.TabIndex = 1;
            heartbeatNumeric.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            heartbeatNumeric.ValueChanged += HeartbeatNumeric_ValueChanged;
            // 
            // lastCommandLabel
            // 
            lastCommandLabel.Dock = DockStyle.Fill;
            lastCommandLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lastCommandLabel.ForeColor = Color.FromArgb(148, 163, 184);
            lastCommandLabel.Location = new Point(0, 92);
            lastCommandLabel.Margin = new Padding(0);
            lastCommandLabel.Name = "lastCommandLabel";
            lastCommandLabel.Size = new Size(1148, 36);
            lastCommandLabel.TabIndex = 2;
            lastCommandLabel.Text = "Ostatnia komenda: brak";
            lastCommandLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // publishStateLayout
            // 
            publishStateLayout.Controls.Add(publishStateButton);
            publishStateLayout.Dock = DockStyle.Fill;
            publishStateLayout.Location = new Point(0, 136);
            publishStateLayout.Margin = new Padding(0, 8, 0, 0);
            publishStateLayout.Name = "publishStateLayout";
            publishStateLayout.Size = new Size(1148, 180);
            publishStateLayout.TabIndex = 3;
            // 
            // publishStateButton
            // 
            publishStateButton.BackColor = Color.FromArgb(30, 41, 59);
            publishStateButton.Cursor = Cursors.Hand;
            publishStateButton.FlatAppearance.BorderColor = Color.FromArgb(51, 65, 85);
            publishStateButton.FlatStyle = FlatStyle.Flat;
            publishStateButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            publishStateButton.ForeColor = Color.FromArgb(226, 232, 240);
            publishStateButton.Location = new Point(0, 0);
            publishStateButton.Margin = new Padding(0);
            publishStateButton.Name = "publishStateButton";
            publishStateButton.Size = new Size(160, 36);
            publishStateButton.TabIndex = 0;
            publishStateButton.Text = "Wyślij stan gniazd";
            publishStateButton.UseVisualStyleBackColor = false;
            publishStateButton.Click += PublishStateButton_Click;
            // 
            // logGroup
            // 
            logGroup.Controls.Add(logLayout);
            logGroup.Dock = DockStyle.Fill;
            logGroup.ForeColor = Color.FromArgb(226, 232, 240);
            logGroup.Location = new Point(16, 656);
            logGroup.Margin = new Padding(0, 0, 0, 8);
            logGroup.Name = "logGroup";
            logGroup.Padding = new Padding(12);
            logGroup.Size = new Size(1148, 172);
            logGroup.TabIndex = 4;
            logGroup.TabStop = false;
            logGroup.Text = "Dziennik zdarzeń i logi diagnostyczne";
            // 
            // logLayout
            // 
            logLayout.ColumnCount = 1;
            logLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            logLayout.Controls.Add(logRichTextBox, 0, 0);
            logLayout.Controls.Add(clearLogButton, 0, 1);
            logLayout.Dock = DockStyle.Fill;
            logLayout.Location = new Point(12, 28);
            logLayout.Margin = new Padding(0);
            logLayout.Name = "logLayout";
            logLayout.RowCount = 2;
            logLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            logLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            logLayout.Size = new Size(1124, 132);
            logLayout.TabIndex = 0;
            // 
            // logRichTextBox
            // 
            logRichTextBox.BackColor = Color.FromArgb(11, 18, 32);
            logRichTextBox.BorderStyle = BorderStyle.FixedSingle;
            logRichTextBox.Dock = DockStyle.Fill;
            logRichTextBox.Font = new Font("Consolas", 9F);
            logRichTextBox.ForeColor = Color.FromArgb(226, 232, 240);
            logRichTextBox.Location = new Point(0, 0);
            logRichTextBox.Margin = new Padding(0, 0, 0, 6);
            logRichTextBox.Name = "logRichTextBox";
            logRichTextBox.ReadOnly = true;
            logRichTextBox.Size = new Size(1124, 90);
            logRichTextBox.TabIndex = 0;
            logRichTextBox.Text = "";
            // 
            // clearLogButton
            // 
            clearLogButton.Anchor = AnchorStyles.Left;
            clearLogButton.BackColor = Color.FromArgb(30, 41, 59);
            clearLogButton.Cursor = Cursors.Hand;
            clearLogButton.FlatAppearance.BorderColor = Color.FromArgb(51, 65, 85);
            clearLogButton.FlatStyle = FlatStyle.Flat;
            clearLogButton.Font = new Font("Segoe UI", 9F);
            clearLogButton.ForeColor = Color.FromArgb(226, 232, 240);
            clearLogButton.Location = new Point(0, 99);
            clearLogButton.Margin = new Padding(0);
            clearLogButton.Name = "clearLogButton";
            clearLogButton.Size = new Size(110, 30);
            clearLogButton.TabIndex = 1;
            clearLogButton.Text = "Wyczyść logi";
            clearLogButton.UseVisualStyleBackColor = false;
            clearLogButton.Click += ClearLogButton_Click;
            // 
            // footerLayout
            // 
            footerLayout.ColumnCount = 2;
            footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            footerLayout.Controls.Add(footerLeftLabel, 0, 0);
            footerLayout.Controls.Add(footerRightLabel, 1, 0);
            footerLayout.Dock = DockStyle.Fill;
            footerLayout.Location = new Point(16, 836);
            footerLayout.Margin = new Padding(0);
            footerLayout.Name = "footerLayout";
            footerLayout.RowCount = 1;
            footerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            footerLayout.Size = new Size(1148, 28);
            footerLayout.TabIndex = 5;
            // 
            // footerLeftLabel
            // 
            footerLeftLabel.Dock = DockStyle.Fill;
            footerLeftLabel.ForeColor = Color.FromArgb(100, 116, 139);
            footerLeftLabel.Location = new Point(0, 0);
            footerLeftLabel.Margin = new Padding(0);
            footerLeftLabel.Name = "footerLeftLabel";
            footerLeftLabel.Size = new Size(574, 28);
            footerLeftLabel.TabIndex = 0;
            footerLeftLabel.Text = "IoTmate Device Simulator Core v1.0";
            footerLeftLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // footerRightLabel
            // 
            footerRightLabel.Dock = DockStyle.Fill;
            footerRightLabel.ForeColor = Color.FromArgb(100, 116, 139);
            footerRightLabel.Location = new Point(574, 0);
            footerRightLabel.Margin = new Padding(0);
            footerRightLabel.Name = "footerRightLabel";
            footerRightLabel.Size = new Size(574, 28);
            footerRightLabel.TabIndex = 1;
            footerRightLabel.Text = "Status: Gotowy do pracy";
            footerRightLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // MainWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 18, 32);
            ClientSize = new Size(1180, 880);
            Controls.Add(rootLayout);
            MinimumSize = new Size(950, 750);
            Name = "MainWindow";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "IoTmate Device Simulator";
            rootLayout.ResumeLayout(false);
            headerLayout.ResumeLayout(false);
            titleLayout.ResumeLayout(false);
            statusLayout.ResumeLayout(false);
            configLayout.ResumeLayout(false);
            connectionGroup.ResumeLayout(false);
            connectionLayout.ResumeLayout(false);
            connectionLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)mqttPortNumeric).EndInit();
            connectionOptionsLayout.ResumeLayout(false);
            connectionOptionsLayout.PerformLayout();
            connectionButtonsLayout.ResumeLayout(false);
            deviceGroup.ResumeLayout(false);
            deviceLayout.ResumeLayout(false);
            deviceLayout.PerformLayout();
            deviceButtonsLayout.ResumeLayout(false);
            tabSwitchLayout.ResumeLayout(false);
            contentLayout.ResumeLayout(false);
            sensorPanel.ResumeLayout(false);
            sensorLayout.ResumeLayout(false);
            sensorLayout.PerformLayout();
            temperatureControlsLayout.ResumeLayout(false);
            temperatureControlsLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)temperatureTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)temperatureNumeric).EndInit();
            humidityControlsLayout.ResumeLayout(false);
            humidityControlsLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)humidityTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)humidityNumeric).EndInit();
            ((System.ComponentModel.ISupportInitialize)intervalNumeric).EndInit();
            publishReadingLayout.ResumeLayout(false);
            stripPanel.ResumeLayout(false);
            stripLayout.ResumeLayout(false);
            relaysLayout.ResumeLayout(false);
            relaysLayout.PerformLayout();
            heartbeatLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)heartbeatNumeric).EndInit();
            publishStateLayout.ResumeLayout(false);
            logGroup.ResumeLayout(false);
            logLayout.ResumeLayout(false);
            footerLayout.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel rootLayout;
        private TableLayoutPanel headerLayout;
        private TableLayoutPanel titleLayout;
        private Label titleLabel;
        private Label subtitleLabel;
        private TableLayoutPanel statusLayout;
        private Label connectionStatusLabel;
        private Label tokenStatusLabel;
        private TableLayoutPanel configLayout;
        private GroupBox connectionGroup;
        private TableLayoutPanel connectionLayout;
        private Label backendUrlLabel;
        private TextBox backendUrlTextBox;
        private Label mqttHostLabel;
        private TextBox mqttHostTextBox;
        private Label mqttPortLabel;
        private NumericUpDown mqttPortNumeric;
        private FlowLayoutPanel connectionOptionsLayout;
        private CheckBox tlsCheckBox;
        private CheckBox ignoreCertCheckBox;
        private FlowLayoutPanel connectionButtonsLayout;
        private Button connectButton;
        private Button disconnectButton;
        private GroupBox deviceGroup;
        private TableLayoutPanel deviceLayout;
        private Label savedDevicesLabel;
        private ComboBox savedDevicesComboBox;
        private Label macLabel;
        private TextBox macTextBox;
        private Label deviceSecretLabel;
        private TextBox deviceSecretTextBox;
        private Label deviceTypeLabel;
        private ComboBox deviceTypeComboBox;
        private FlowLayoutPanel deviceButtonsLayout;
        private Button registerButton;
        private Button clearDeviceButton;
        private FlowLayoutPanel tabSwitchLayout;
        private Button sensorTabButton;
        private Button stripTabButton;
        private Panel contentLayout;
        private Panel sensorPanel;
        private TableLayoutPanel sensorLayout;
        private Label temperatureLabel;
        private FlowLayoutPanel temperatureControlsLayout;
        private TrackBar temperatureTrackBar;
        private NumericUpDown temperatureNumeric;
        private Label humidityLabel;
        private FlowLayoutPanel humidityControlsLayout;
        private TrackBar humidityTrackBar;
        private NumericUpDown humidityNumeric;
        private Label intervalLabel;
        private NumericUpDown intervalNumeric;
        private CheckBox autoPublishCheckBox;
        private Label payloadLabel;
        private Label payloadPreviewLabel;
        private FlowLayoutPanel publishReadingLayout;
        private Button publishReadingButton;
        private Panel stripPanel;
        private TableLayoutPanel stripLayout;
        private TableLayoutPanel relaysLayout;
        private CheckBox relay1CheckBox;
        private CheckBox relay2CheckBox;
        private CheckBox relay3CheckBox;
        private CheckBox relay4CheckBox;
        private FlowLayoutPanel heartbeatLayout;
        private Label heartbeatLabel;
        private NumericUpDown heartbeatNumeric;
        private Label lastCommandLabel;
        private FlowLayoutPanel publishStateLayout;
        private Button publishStateButton;
        private GroupBox logGroup;
        private TableLayoutPanel logLayout;
        private RichTextBox logRichTextBox;
        private Button clearLogButton;
        private TableLayoutPanel footerLayout;
        private Label footerLeftLabel;
        private Label footerRightLabel;
    }
}
