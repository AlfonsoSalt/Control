namespace Control
{
    partial class Control1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Control1));
            this.label1 = new System.Windows.Forms.Label();
            this.cmbPorts = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbBaud = new System.Windows.Forms.ComboBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnDisconnect = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblPosicion = new System.Windows.Forms.Label();
            this.txtKp = new System.Windows.Forms.NumericUpDown();
            this.txtMinPWM = new System.Windows.Forms.NumericUpDown();
            this.txtMaxPWM = new System.Windows.Forms.NumericUpDown();
            this.txtReferencia = new System.Windows.Forms.NumericUpDown();
            this.lblKp = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblSp = new System.Windows.Forms.Label();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.lblDuty = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.lblVelocidad = new System.Windows.Forms.Label();
            this.lblKi = new System.Windows.Forms.Label();
            this.txtKi = new System.Windows.Forms.NumericUpDown();
            this.ChkPert = new System.Windows.Forms.CheckBox();
            this.NupdPertLow = new System.Windows.Forms.NumericUpDown();
            this.NupdPertHigh = new System.Windows.Forms.NumericUpDown();
            this.lblPertIni = new System.Windows.Forms.Label();
            this.lblPertFin = new System.Windows.Forms.Label();
            this.ChkUnidades = new System.Windows.Forms.CheckBox();
            this.NupdPertMagnitud = new System.Windows.Forms.NumericUpDown();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblPertMagn = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.txtKp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMinPWM)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaxPWM)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtReferencia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NupdPertLow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NupdPertHigh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NupdPertMagnitud)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(252, 18);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(2);
            this.label1.Size = new System.Drawing.Size(65, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Puerto: ";
            // 
            // cmbPorts
            // 
            this.cmbPorts.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPorts.FormattingEnabled = true;
            this.cmbPorts.Location = new System.Drawing.Point(321, 18);
            this.cmbPorts.Margin = new System.Windows.Forms.Padding(2);
            this.cmbPorts.Name = "cmbPorts";
            this.cmbPorts.Size = new System.Drawing.Size(60, 24);
            this.cmbPorts.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label2.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(232, 57);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(2);
            this.label2.Size = new System.Drawing.Size(85, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Baud Rate:";
            // 
            // cmbBaud
            // 
            this.cmbBaud.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbBaud.FormattingEnabled = true;
            this.cmbBaud.Location = new System.Drawing.Point(321, 57);
            this.cmbBaud.Margin = new System.Windows.Forms.Padding(2);
            this.cmbBaud.Name = "cmbBaud";
            this.cmbBaud.Size = new System.Drawing.Size(60, 24);
            this.cmbBaud.TabIndex = 3;
            this.cmbBaud.Text = "1000000";
            // 
            // btnConnect
            // 
            this.btnConnect.Font = new System.Drawing.Font("MS UI Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConnect.Location = new System.Drawing.Point(385, 18);
            this.btnConnect.Margin = new System.Windows.Forms.Padding(2);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(79, 24);
            this.btnConnect.TabIndex = 4;
            this.btnConnect.Text = "Conectar";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click_1);
            // 
            // btnDisconnect
            // 
            this.btnDisconnect.Font = new System.Drawing.Font("MS UI Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDisconnect.Location = new System.Drawing.Point(385, 57);
            this.btnDisconnect.Margin = new System.Windows.Forms.Padding(2);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new System.Drawing.Size(79, 24);
            this.btnDisconnect.TabIndex = 5;
            this.btnDisconnect.Text = "Desconectar";
            this.btnDisconnect.UseVisualStyleBackColor = true;
            this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click_1);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblStatus.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblStatus.Location = new System.Drawing.Point(192, 308);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(194, 16);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "presiona enter para mandar";
            // 
            // lblPosicion
            // 
            this.lblPosicion.AutoSize = true;
            this.lblPosicion.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblPosicion.Font = new System.Drawing.Font("MS UI Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPosicion.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblPosicion.Location = new System.Drawing.Point(209, 271);
            this.lblPosicion.Margin = new System.Windows.Forms.Padding(5);
            this.lblPosicion.Name = "lblPosicion";
            this.lblPosicion.Padding = new System.Windows.Forms.Padding(5);
            this.lblPosicion.Size = new System.Drawing.Size(80, 23);
            this.lblPosicion.TabIndex = 7;
            this.lblPosicion.Text = "Pos Ang °";
            // 
            // txtKp
            // 
            this.txtKp.DecimalPlaces = 3;
            this.txtKp.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtKp.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.txtKp.Location = new System.Drawing.Point(64, 110);
            this.txtKp.Margin = new System.Windows.Forms.Padding(2);
            this.txtKp.Name = "txtKp";
            this.txtKp.Size = new System.Drawing.Size(80, 23);
            this.txtKp.TabIndex = 10;
            this.txtKp.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtKp.ValueChanged += new System.EventHandler(this.txtKp_ValueChanged);
            // 
            // txtMinPWM
            // 
            this.txtMinPWM.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMinPWM.Location = new System.Drawing.Point(117, 228);
            this.txtMinPWM.Margin = new System.Windows.Forms.Padding(2);
            this.txtMinPWM.Maximum = new decimal(new int[] {
            960,
            0,
            0,
            0});
            this.txtMinPWM.Name = "txtMinPWM";
            this.txtMinPWM.Size = new System.Drawing.Size(80, 23);
            this.txtMinPWM.TabIndex = 11;
            this.txtMinPWM.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMinPWM.ValueChanged += new System.EventHandler(this.txtMinPWM_ValueChanged);
            // 
            // txtMaxPWM
            // 
            this.txtMaxPWM.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaxPWM.Location = new System.Drawing.Point(117, 248);
            this.txtMaxPWM.Margin = new System.Windows.Forms.Padding(2);
            this.txtMaxPWM.Maximum = new decimal(new int[] {
            960,
            0,
            0,
            0});
            this.txtMaxPWM.Name = "txtMaxPWM";
            this.txtMaxPWM.Size = new System.Drawing.Size(80, 23);
            this.txtMaxPWM.TabIndex = 12;
            this.txtMaxPWM.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMaxPWM.ValueChanged += new System.EventHandler(this.txtMaxPWM_ValueChanged);
            // 
            // txtReferencia
            // 
            this.txtReferencia.DecimalPlaces = 1;
            this.txtReferencia.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReferencia.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.txtReferencia.Location = new System.Drawing.Point(117, 269);
            this.txtReferencia.Margin = new System.Windows.Forms.Padding(2);
            this.txtReferencia.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.txtReferencia.Name = "txtReferencia";
            this.txtReferencia.Size = new System.Drawing.Size(80, 23);
            this.txtReferencia.TabIndex = 13;
            this.txtReferencia.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtReferencia.ValueChanged += new System.EventHandler(this.txtReferencia_ValueChanged);
            // 
            // lblKp
            // 
            this.lblKp.AutoSize = true;
            this.lblKp.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblKp.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKp.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblKp.Location = new System.Drawing.Point(22, 110);
            this.lblKp.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblKp.Name = "lblKp";
            this.lblKp.Padding = new System.Windows.Forms.Padding(2);
            this.lblKp.Size = new System.Drawing.Size(29, 20);
            this.lblKp.TabIndex = 14;
            this.lblKp.Text = "Kp";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label4.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Location = new System.Drawing.Point(14, 228);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(2);
            this.label4.Size = new System.Drawing.Size(73, 20);
            this.label4.TabIndex = 15;
            this.label4.Text = "Min PWM";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label5.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label5.Location = new System.Drawing.Point(14, 251);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(2);
            this.label5.Size = new System.Drawing.Size(77, 20);
            this.label5.TabIndex = 16;
            this.label5.Text = "Max PWM";
            // 
            // lblSp
            // 
            this.lblSp.AutoSize = true;
            this.lblSp.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblSp.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSp.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblSp.Location = new System.Drawing.Point(14, 274);
            this.lblSp.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSp.Name = "lblSp";
            this.lblSp.Padding = new System.Windows.Forms.Padding(2);
            this.lblSp.Size = new System.Drawing.Size(70, 20);
            this.lblSp.TabIndex = 17;
            this.lblSp.Text = "SetPoint";
            this.lblSp.Click += new System.EventHandler(this.label6_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.Location = new System.Drawing.Point(390, 297);
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(2);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(74, 27);
            this.btnGuardar.TabIndex = 20;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // lblDuty
            // 
            this.lblDuty.AutoSize = true;
            this.lblDuty.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblDuty.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDuty.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblDuty.Location = new System.Drawing.Point(22, 21);
            this.lblDuty.Name = "lblDuty";
            this.lblDuty.Size = new System.Drawing.Size(53, 16);
            this.lblDuty.TabIndex = 21;
            this.lblDuty.Text = "lblDuty";
            // 
            // lblError
            // 
            this.lblError.AutoSize = true;
            this.lblError.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblError.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblError.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblError.Location = new System.Drawing.Point(22, 49);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(56, 16);
            this.lblError.TabIndex = 22;
            this.lblError.Text = "lblError";
            // 
            // lblVelocidad
            // 
            this.lblVelocidad.AutoSize = true;
            this.lblVelocidad.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblVelocidad.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVelocidad.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblVelocidad.Location = new System.Drawing.Point(22, 81);
            this.lblVelocidad.Name = "lblVelocidad";
            this.lblVelocidad.Size = new System.Drawing.Size(42, 16);
            this.lblVelocidad.TabIndex = 23;
            this.lblVelocidad.Text = "lblVel";
            // 
            // lblKi
            // 
            this.lblKi.AutoSize = true;
            this.lblKi.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblKi.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKi.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblKi.Location = new System.Drawing.Point(22, 137);
            this.lblKi.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblKi.Name = "lblKi";
            this.lblKi.Padding = new System.Windows.Forms.Padding(2);
            this.lblKi.Size = new System.Drawing.Size(24, 20);
            this.lblKi.TabIndex = 25;
            this.lblKi.Text = "Ki";
            // 
            // txtKi
            // 
            this.txtKi.DecimalPlaces = 3;
            this.txtKi.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtKi.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.txtKi.Location = new System.Drawing.Point(64, 137);
            this.txtKi.Margin = new System.Windows.Forms.Padding(2);
            this.txtKi.Name = "txtKi";
            this.txtKi.Size = new System.Drawing.Size(80, 23);
            this.txtKi.TabIndex = 24;
            this.txtKi.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // ChkPert
            // 
            this.ChkPert.AutoSize = true;
            this.ChkPert.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ChkPert.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ChkPert.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.ChkPert.Location = new System.Drawing.Point(321, 155);
            this.ChkPert.Name = "ChkPert";
            this.ChkPert.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ChkPert.Size = new System.Drawing.Size(121, 20);
            this.ChkPert.TabIndex = 27;
            this.ChkPert.Text = ": Perturbación";
            this.ChkPert.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ChkPert.UseVisualStyleBackColor = false;
            // 
            // NupdPertLow
            // 
            this.NupdPertLow.DecimalPlaces = 2;
            this.NupdPertLow.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NupdPertLow.Location = new System.Drawing.Point(321, 237);
            this.NupdPertLow.Margin = new System.Windows.Forms.Padding(2);
            this.NupdPertLow.Maximum = new decimal(new int[] {
            960,
            0,
            0,
            0});
            this.NupdPertLow.Name = "NupdPertLow";
            this.NupdPertLow.Size = new System.Drawing.Size(54, 23);
            this.NupdPertLow.TabIndex = 28;
            this.NupdPertLow.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // NupdPertHigh
            // 
            this.NupdPertHigh.DecimalPlaces = 2;
            this.NupdPertHigh.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NupdPertHigh.Location = new System.Drawing.Point(392, 237);
            this.NupdPertHigh.Margin = new System.Windows.Forms.Padding(2);
            this.NupdPertHigh.Maximum = new decimal(new int[] {
            960,
            0,
            0,
            0});
            this.NupdPertHigh.Name = "NupdPertHigh";
            this.NupdPertHigh.Size = new System.Drawing.Size(54, 23);
            this.NupdPertHigh.TabIndex = 29;
            this.NupdPertHigh.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblPertIni
            // 
            this.lblPertIni.AutoSize = true;
            this.lblPertIni.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblPertIni.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPertIni.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblPertIni.Location = new System.Drawing.Point(318, 210);
            this.lblPertIni.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPertIni.Name = "lblPertIni";
            this.lblPertIni.Padding = new System.Windows.Forms.Padding(2);
            this.lblPertIni.Size = new System.Drawing.Size(45, 20);
            this.lblPertIni.TabIndex = 30;
            this.lblPertIni.Text = "Inicio";
            // 
            // lblPertFin
            // 
            this.lblPertFin.AutoSize = true;
            this.lblPertFin.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblPertFin.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPertFin.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblPertFin.Location = new System.Drawing.Point(389, 210);
            this.lblPertFin.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPertFin.Name = "lblPertFin";
            this.lblPertFin.Padding = new System.Windows.Forms.Padding(2);
            this.lblPertFin.Size = new System.Drawing.Size(31, 20);
            this.lblPertFin.TabIndex = 31;
            this.lblPertFin.Text = "Fin";
            // 
            // ChkUnidades
            // 
            this.ChkUnidades.AutoCheck = false;
            this.ChkUnidades.AutoSize = true;
            this.ChkUnidades.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ChkUnidades.Font = new System.Drawing.Font("MS UI Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ChkUnidades.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.ChkUnidades.Location = new System.Drawing.Point(17, 297);
            this.ChkUnidades.Name = "ChkUnidades";
            this.ChkUnidades.Padding = new System.Windows.Forms.Padding(2);
            this.ChkUnidades.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ChkUnidades.Size = new System.Drawing.Size(65, 19);
            this.ChkUnidades.TabIndex = 32;
            this.ChkUnidades.Text = ": Grados";
            this.ChkUnidades.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ChkUnidades.UseVisualStyleBackColor = false;
            this.ChkUnidades.CheckedChanged += new System.EventHandler(this.ChkUnidades_CheckedChanged_1);
            // 
            // NupdPertMagnitud
            // 
            this.NupdPertMagnitud.DecimalPlaces = 2;
            this.NupdPertMagnitud.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NupdPertMagnitud.Location = new System.Drawing.Point(392, 185);
            this.NupdPertMagnitud.Margin = new System.Windows.Forms.Padding(2);
            this.NupdPertMagnitud.Maximum = new decimal(new int[] {
            960,
            0,
            0,
            0});
            this.NupdPertMagnitud.Name = "NupdPertMagnitud";
            this.NupdPertMagnitud.Size = new System.Drawing.Size(54, 23);
            this.NupdPertMagnitud.TabIndex = 33;
            this.NupdPertMagnitud.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.Location = new System.Drawing.Point(385, 85);
            this.btnReset.Margin = new System.Windows.Forms.Padding(2);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(74, 27);
            this.btnReset.TabIndex = 34;
            this.btnReset.Text = "RESET";
            this.btnReset.UseVisualStyleBackColor = true;
            // 
            // lblPertMagn
            // 
            this.lblPertMagn.AutoSize = true;
            this.lblPertMagn.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblPertMagn.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPertMagn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblPertMagn.Location = new System.Drawing.Point(266, 184);
            this.lblPertMagn.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPertMagn.Name = "lblPertMagn";
            this.lblPertMagn.Padding = new System.Windows.Forms.Padding(2);
            this.lblPertMagn.Size = new System.Drawing.Size(120, 20);
            this.lblPertMagn.TabIndex = 35;
            this.lblPertMagn.Text = "Magnitud (PWM)";
            // 
            // Control1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(471, 337);
            this.Controls.Add(this.lblPertMagn);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.NupdPertMagnitud);
            this.Controls.Add(this.ChkUnidades);
            this.Controls.Add(this.lblPertFin);
            this.Controls.Add(this.lblPertIni);
            this.Controls.Add(this.NupdPertHigh);
            this.Controls.Add(this.NupdPertLow);
            this.Controls.Add(this.ChkPert);
            this.Controls.Add(this.lblKi);
            this.Controls.Add(this.txtKi);
            this.Controls.Add(this.lblVelocidad);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.lblDuty);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.lblSp);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblKp);
            this.Controls.Add(this.txtReferencia);
            this.Controls.Add(this.txtMaxPWM);
            this.Controls.Add(this.txtMinPWM);
            this.Controls.Add(this.txtKp);
            this.Controls.Add(this.lblPosicion);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnDisconnect);
            this.Controls.Add(this.btnConnect);
            this.Controls.Add(this.cmbBaud);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbPorts);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.Name = "Control1";
            this.Padding = new System.Windows.Forms.Padding(5);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.TransparencyKey = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.txtKp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMinPWM)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaxPWM)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtReferencia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NupdPertLow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NupdPertHigh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NupdPertMagnitud)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbPorts;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbBaud;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblPosicion;
        private System.Windows.Forms.NumericUpDown txtKp;
        private System.Windows.Forms.NumericUpDown txtMinPWM;
        private System.Windows.Forms.NumericUpDown txtMaxPWM;
        private System.Windows.Forms.NumericUpDown txtReferencia;
        private System.Windows.Forms.Label lblKp;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblSp;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Label lblDuty;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label lblVelocidad;
        private System.Windows.Forms.Label lblKi;
        private System.Windows.Forms.NumericUpDown txtKi;
        private System.Windows.Forms.CheckBox ChkPert;
        private System.Windows.Forms.NumericUpDown NupdPertLow;
        private System.Windows.Forms.NumericUpDown NupdPertHigh;
        private System.Windows.Forms.Label lblPertIni;
        private System.Windows.Forms.Label lblPertFin;
        public System.Windows.Forms.CheckBox ChkUnidades;
        private System.Windows.Forms.NumericUpDown NupdPertMagnitud;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblPertMagn;
    }
}

