using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO.Ports;
using System.Windows.Forms;

namespace Control
{
    public partial class Control1 : Form
    {
        // ============================================================
        //  CONFIGURACIÓN
        // ============================================================
        public const double T_MUESTREO = 0.0001;
        public const int PULSOS_POR_VUELTA = 2000;
        public const int UI_UPDATE_CADA = 20;   // Actualizar UI cada 20 muestras ≈ 55 Hz

        // ============================================================
        //  PUERTO SERIAL
        // ============================================================
        public SerialPort MiPuerto;

        // ============================================================
        //  ESTADO DE CONTROL  (solo escritos desde el hilo serial)
        // ============================================================
        public double anguloActual = 0;
        public double anguloAnterior = 0;
        public double integralError = 0;
        public double tiempoAcumulado = 0;
        public int uiCounter = 0;

        // ============================================================
        //  PARÁMETROS DE CONTROL  (volátiles: escritos desde UI, leídos desde serial)
        // ============================================================
        public double referencia = 0.0;
        public double gananciaKp = 0.0;
        public double gananciaKi = 0.0;
        public double pwmMinimo = 0;
        public double pwmMaximo = 964;
        public bool modoGrados = true;

        // ============================================================
        //  PARÁMETROS DE PERTURBACIÓN  (cacheados, thread-safe)
        // ============================================================
        volatile bool pertActiva = false;
        double pertTInicio = 0;
        double pertTFin = 0;
        volatile int pertMagnitud = 0;  // PWM adicional directo

        // ============================================================
        //  GRABACIÓN DE DATOS
        // ============================================================
        List<string> logDatos = new List<string>(50000); // pre-aloca
        volatile bool grabando = false;

        // ============================================================
        //  CONSTRUCTOR
        // ============================================================
        public Control1()
        {
            InitializeComponent();
            MiPuerto = new SerialPort();
            MiPuerto.DataReceived += DataReceivedHandler;
            this.FormClosing += Form1_FormClosing;
        }

        // ============================================================
        //  RECEPCIÓN SERIAL  — hilo de fondo, debe ser mínima
        // ============================================================
        private void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            while (MiPuerto.BytesToRead >= 3)
            {
                int header = MiPuerto.ReadByte();
                if (header == 0xCA)
                {
                    byte hi = (byte)MiPuerto.ReadByte();
                    byte lo = (byte)MiPuerto.ReadByte();
                    short pulsos = (short)((hi << 8) | lo);
                    CalcularParametros(pulsos);
                }
            }

            // Prevenir desbordamiento de buffer por desfase
            if (MiPuerto.BytesToRead > 30) MiPuerto.DiscardInBuffer();
        }

        // ============================================================
        //  CÁLCULO PRINCIPAL  — sin tocar la UI directamente
        // ============================================================
        private void CalcularParametros(int pulsos)
        {
            // ----------------------------------------------------------
            // 1. Posición angular (usa caché, no accede a control UI)
            // ----------------------------------------------------------
            double factor = modoGrados ? 360.0 : (2.0 * Math.PI);
            string unidad = modoGrados ? "°" : " rad";
            anguloActual = (pulsos * factor) / PULSOS_POR_VUELTA;

            // ----------------------------------------------------------
            // 2. Tiempo (siempre avanza, independiente de grabación)
            // ----------------------------------------------------------
            tiempoAcumulado += T_MUESTREO;

            // ----------------------------------------------------------
            // 3. Error
            // ----------------------------------------------------------
            double error = referencia - anguloActual;

            // ----------------------------------------------------------
            // 4. Integral con anti-windup
            // ----------------------------------------------------------
            integralError += error * T_MUESTREO;

            // ----------------------------------------------------------
            // 5. asignacion PI
            // 
            // ----------------------------------------------------------
            double u = (gananciaKp * error) + (gananciaKi * integralError);

            // Anti-windup: back-calculation
            if (u > 12.0) { u = 12.0; integralError -= error * T_MUESTREO; }
            if (u < -12.0) { u = -12.0; integralError -= error * T_MUESTREO; }

            // ----------------------------------------------------------
            // 6. Sentido de giro
            // ----------------------------------------------------------
            byte cmdGiro = (u > 0) ? (byte)0xBA :
                           (u < 0) ? (byte)0xF0 : (byte)0x00;

            // ----------------------------------------------------------
            // 7. Duty base
            // ----------------------------------------------------------
            double duty = (int)(Math.Abs(u) * 964.0 / 12.0);

            if (duty > 0)
            {
                if (duty < pwmMinimo) duty = pwmMinimo;
                if (duty > pwmMaximo) duty = pwmMaximo;
            }

            // ----------------------------------------------------------
            // 8. Perturbación: suma directa al PWM resultante
            //    Usa solo variables cacheadas — NUNCA accede a controles UI
            // ----------------------------------------------------------
            if (pertActiva &&
                tiempoAcumulado >= pertTInicio &&
                tiempoAcumulado <= pertTFin)
            {
                duty += pertMagnitud;
                if (duty > pwmMaximo) duty = pwmMaximo; // no exceder límite de seguridad
            }

            // ----------------------------------------------------------
            // 9. Enviar al PIC
            // ----------------------------------------------------------
            EnviarComandoPWM(cmdGiro, (short)duty);

            // ----------------------------------------------------------
            // 10. Velocidad
            // ----------------------------------------------------------
           /* double velocidad = (anguloActual - anguloAnterior) / T_MUESTREO;
            anguloAnterior = anguloActual;
           */

            // ----------------------------------------------------------
            // 11. Log de datos (sin formateo pesado en el hot path)
            // ----------------------------------------------------------
            if (grabando)
                logDatos.Add($"{tiempoAcumulado:F6},{anguloActual:F4}");

            // ----------------------------------------------------------
            // 12. UI: BeginInvoke (NO bloqueante) + throttle a ~55 Hz
            // ----------------------------------------------------------
            uiCounter++;
            if (uiCounter >= UI_UPDATE_CADA)
            {
                uiCounter = 0;

                // Capturar valores locales para el closure (evitar race condition)
                double _ang = anguloActual;
                //double _vel = velocidad;
                double _err = error;
                double _duty = duty;
                string _u = unidad;

                // BeginInvoke: el hilo serial NO espera — sigue inmediatamente
                this.BeginInvoke(new MethodInvoker(delegate
                {
                    lblPosicion.Text = $"Posición: {_ang:F2}{_u}";
                    //lblVelocidad.Text = $"Velocidad: {_vel:F2}{_u}/s";
                    lblError.Text = $"Error: {_err:F2}{_u}";
                    lblDuty.Text = $"Duty: {_duty}";
                }));
            }
        }

        // ============================================================
        //  ENVÍO PWM
        // ============================================================
        private void EnviarComandoPWM(byte comando, short duty)
        {
            if (!MiPuerto.IsOpen) return;

            byte[] paquete = {
                0xCA,
                comando,
                (byte)(duty >> 8),
                (byte)(duty & 0xFF)
            };
            MiPuerto.Write(paquete, 0, 4);
        }

        // ============================================================
        //  BOTÓN RESET
        // ============================================================
        private void btnReset_Click(object sender, EventArgs e)
        {
            anguloActual = 0;
            anguloAnterior = 0;
            integralError = 0;
            tiempoAcumulado = 0;
            uiCounter = 0;
            logDatos.Clear();
            grabando = false;

            lblPosicion.Text = "Posición: 0.00";
            lblVelocidad.Text = "Velocidad: 0.00";
            lblError.Text = "Error: 0.00";
            lblDuty.Text = "Duty: 0";

            lblStatus.Text = MiPuerto.IsOpen ? "Estado: Conectado" : "Estado: Desconectado";
            lblStatus.ForeColor = MiPuerto.IsOpen ? Color.Green : Color.Red;
        }

        // ============================================================
        //  CHECKBOX GRADOS / RADIANES
        // ============================================================
        private void ChkUnidades_CheckedChanged(object sender, EventArgs e)
        {
            bool aGrados = ChkUnidades.Checked;

            // Convertir referencia antes de cambiar el modo
            referencia = aGrados
                ? referencia * (180.0 / Math.PI)   // rad → grados
                : referencia * (Math.PI / 180.0);  // grados → rad

            modoGrados = aGrados;
            integralError = 0; // evitar spike transitorio

            // Actualizar NumericUpDown sin re-disparar el evento
            txtReferencia.ValueChanged -= txtReferencia_ValueChanged;
            txtReferencia.Value = (decimal)Math.Round(referencia, 4);
            txtReferencia.ValueChanged += txtReferencia_ValueChanged;
        }

        // ============================================================
        //  CHECKBOX PERTURBACIÓN  — actualiza caché
        // ============================================================
        private void ChkPert_CheckedChanged(object sender, EventArgs e)
        {
            ActualizarCachePerturbacion();
        }

        private void NupdPertLow_ValueChanged(object sender, EventArgs e)
        {
            ActualizarCachePerturbacion();
        }

        private void NupdPertHigh_ValueChanged(object sender, EventArgs e)
        {
            ActualizarCachePerturbacion();
        }

        private void NupdPertMagnitud_ValueChanged(object sender, EventArgs e)
        {
            ActualizarCachePerturbacion();
        }

        // Un solo método que sincroniza todos los valores de perturbación
        private void ActualizarCachePerturbacion()
        {
            pertActiva = ChkPert.Checked;
            pertTInicio = (double)NupdPertLow.Value;
            pertTFin = (double)NupdPertHigh.Value;
            pertMagnitud = (int)NupdPertMagnitud.Value;
        }

        // ============================================================
        //  FORM LOAD
        // ============================================================
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbPorts.Items.AddRange(SerialPort.GetPortNames());
            cmbBaud.Items.AddRange(new string[] { "9600", "115200", "921600", "1000000" });
            btnDisconnect.Enabled = false;
            ChkUnidades.Checked = true;
        }

        // ============================================================
        //  CONEXIÓN
        // ============================================================
        private void btnConnect_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (cmbPorts.SelectedIndex == -1 || cmbBaud.SelectedIndex == -1)
                { MessageBox.Show("Selecciona puerto y velocidad."); return; }

                MiPuerto.PortName = cmbPorts.SelectedItem.ToString();
                MiPuerto.BaudRate = int.Parse(cmbBaud.SelectedItem.ToString());
                MiPuerto.Open();

                btnConnect.Enabled = false;
                btnDisconnect.Enabled = true;
                lblStatus.Text = "Estado: Conectado";
                lblStatus.ForeColor = Color.Green;
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnDisconnect_Click_1(object sender, EventArgs e) => CerrarPuerto();

        private void CerrarPuerto()
        {
            if (!MiPuerto.IsOpen) return;
            MiPuerto.Close();
            btnConnect.Enabled = true;
            btnDisconnect.Enabled = false;
            lblStatus.Text = "Estado: Desconectado";
            lblStatus.ForeColor = Color.Red;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e) => CerrarPuerto();

        // ============================================================
        //  EVENTOS NUMÉRICOS
        // ============================================================
        private void txtKp_ValueChanged(object sender, EventArgs e)
            => gananciaKp = (double)txtKp.Value;

        private void txtKi_ValueChanged(object sender, EventArgs e)
        {
            gananciaKi = (double)txtKi.Value;
            integralError = 0;
        }

        private void txtMinPWM_ValueChanged(object sender, EventArgs e)
            => pwmMinimo = (int)txtMinPWM.Value;

        private void txtMaxPWM_ValueChanged(object sender, EventArgs e)
            => pwmMaximo = (int)txtMaxPWM.Value;

        private void txtReferencia_ValueChanged(object sender, EventArgs e)
        {
            referencia = (double)txtReferencia.Value;

            if (MiPuerto.IsOpen)
            {
                logDatos.Clear();
                tiempoAcumulado = 0;
                integralError = 0;
                grabando = true;
                lblStatus.Text = "Estado: Grabando...";
                lblStatus.ForeColor = Color.Orange;
            }
        }

        // ============================================================
        //  GUARDAR CSV
        // ============================================================
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            grabando = false;
            lblStatus.Text = "Estado: Grabación Detenida";
            lblStatus.ForeColor = Color.Blue;

            if (logDatos.Count == 0) return;

            SaveFileDialog sf = new SaveFileDialog
            {
                Filter = "CSV (*.csv)|*.csv|Texto (*.txt)|*.txt",
                Title = "Guardar datos del Motor",
                FileName = $"Ensayo_{DateTime.Now:HHmm}.csv"
            };

            if (sf.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string unidadCSV = modoGrados ? "deg" : "rad";
                    System.IO.File.WriteAllText(
                        sf.FileName,
                        $"Tiempo(s),Posicion({unidadCSV})\n" + string.Join("\n", logDatos));

                    MessageBox.Show($"Guardadas {logDatos.Count} muestras.");
                }
                catch (Exception ex) { MessageBox.Show("Error al guardar: " + ex.Message); }
            }
        }

       /* private void btnIniciarPrueba_Click(object sender, EventArgs e)
        {
            if (MiPuerto.IsOpen) { contadorPruebas = 0; indicePruebaActual = 0; ejecutandoPruebas = true; }
        }*/

        private void label6_Click(object sender, EventArgs e) { }
        private void txbSerialOUT_TextChanged(object sender, EventArgs e) { }

        private void ChkUnidades_CheckedChanged_1(object sender, EventArgs e)
        {

        }
    }
}