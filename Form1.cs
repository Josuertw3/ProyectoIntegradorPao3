
using System;
using System.Drawing;
using System.Globalization;
using System.IO.Ports;
using System.Windows.Forms;
using BusinessLogic;

namespace ProyectoIntegradorPao3
{
    public partial class Form1 : Form
    {
        private readonly MedicionBusiness medicionBusiness;
        private SerialPort? puertoSerial;

        private Label lblEstado;
        private Label lblTemperaturaValor;
        private Label lblHumedadValor;
        private Label lblRuidoValorTexto;
        private Label lblAireValorTexto;

        private Button btnConectar;
        private Button btnDesconectar;
        private Button btnActualizar;
        private Button btnVolverMenu;

        private DataGridView dgvMediciones;

        private const int IdAula = 1;
        private const string Puerto = "COM4";
        private const int Velocidad = 115200;

        // ================= PALETA DE COLORES =================
        private readonly Color azulPrincipal =
            Color.FromArgb(80, 134, 187);

        private readonly Color azulClaro =
            Color.FromArgb(232, 245, 253);

        private readonly Color verdeClaro =
            Color.FromArgb(232, 245, 233);

        private readonly Color rosadoClaro =
            Color.FromArgb(255, 235, 238);

        private readonly Color moradoClaro =
            Color.FromArgb(243, 229, 245);

        private readonly Color fondoGeneral =
            Color.FromArgb(242, 242, 242);

        private readonly Color verdeBoton =
            Color.FromArgb(99, 177, 174);

        private readonly Color rojoBoton =
            Color.FromArgb(214, 122, 122);

        private readonly Color grisAzuladoBoton =
            Color.FromArgb(105, 126, 145);

        public Form1()
        {
            InitializeComponent();

            medicionBusiness =
                new MedicionBusiness();

            ConfigurarFormulario();
            CrearInterfaz();
            CargarMediciones();
        }

        private void ConfigurarFormulario()
        {
            Text =
                "Sistema de monitoreo ambiental";

            StartPosition =
                FormStartPosition.CenterScreen;

            Size =
                new Size(1200, 720);

            MinimumSize =
                new Size(1100, 650);

            BackColor =
                fondoGeneral;
        }

        private void CrearInterfaz()
        {
            Controls.Clear();

            // ================= PANEL SUPERIOR =================
            Panel panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 110,
                BackColor = azulPrincipal
            };

            Label lblTitulo = new Label
            {
                Text =
                    "MONITOREO AMBIENTAL",

                ForeColor =
                    Color.White,

                Font = new Font(
                    "Segoe UI",
                    22,
                    FontStyle.Bold
                ),

                AutoSize = true,

                Location =
                    new Point(30, 20)
            };

            Label lblSubtitulo = new Label
            {
                Text =
                    "Sistema de adquisición y visualización de datos en tiempo real",

                ForeColor =
                    Color.WhiteSmoke,

                Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Regular
                ),

                AutoSize = true,

                Location =
                    new Point(33, 65)
            };

            lblEstado = new Label
            {
                Text =
                    "Estado: Desconectado",

                ForeColor =
                    Color.White,

                Font = new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Regular
                ),

                AutoSize = true,

                Location =
                    new Point(800, 40)
            };

            panelHeader.Controls.Add(lblTitulo);
            panelHeader.Controls.Add(lblSubtitulo);
            panelHeader.Controls.Add(lblEstado);

            Controls.Add(panelHeader);

            // ================= TARJETAS =================
            Panel panelCards = new Panel
            {
                Left = 20,
                Top = 130,
                Width = 1140,
                Height = 120,
                BackColor = Color.Transparent
            };

            Panel cardTemperatura =
                CrearTarjeta(
                    "Temperatura",
                    "-- °C",
                    rosadoClaro,
                    Color.Black,
                    0
                );

            lblTemperaturaValor =
                (Label)cardTemperatura.Tag;

            Panel cardHumedad =
                CrearTarjeta(
                    "Humedad",
                    "-- %",
                    azulClaro,
                    Color.Black,
                    1
                );

            lblHumedadValor =
                (Label)cardHumedad.Tag;

            Panel cardRuido =
                CrearTarjeta(
                    "Nivel de ruido",
                    "-- dB",
                    moradoClaro,
                    Color.Black,
                    2
                );

            lblRuidoValorTexto =
                (Label)cardRuido.Tag;

            Panel cardAire =
                CrearTarjeta(
                    "CO₂",
                    "-- ppm",
                    verdeClaro,
                    Color.Black,
                    3
                );

            lblAireValorTexto =
                (Label)cardAire.Tag;

            panelCards.Controls.Add(
                cardTemperatura
            );

            panelCards.Controls.Add(
                cardHumedad
            );

            panelCards.Controls.Add(
                cardRuido
            );

            panelCards.Controls.Add(
                cardAire
            );

            Controls.Add(panelCards);

            // ================= BOTONES =================
            Panel panelBotones = new Panel
            {
                Left = 20,
                Top = 270,
                Width = 1140,
                Height = 70,
                BackColor = Color.Transparent
            };

            btnConectar = new Button
            {
                Text = "Conectar ESP32",

                Size =
                    new Size(180, 45),

                Location =
                    new Point(0, 10),

                BackColor =
                    verdeBoton,

                ForeColor =
                    Color.White,

                FlatStyle =
                    FlatStyle.Flat,

                Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Regular
                ),

                Cursor =
                    Cursors.Hand
            };

            btnConectar
                .FlatAppearance
                .BorderSize = 0;

            btnConectar.Click +=
                BtnConectar_Click;

            btnDesconectar = new Button
            {
                Text = "Desconectar",

                Size =
                    new Size(160, 45),

                Location =
                    new Point(200, 10),

                BackColor =
                    rojoBoton,

                ForeColor =
                    Color.White,

                FlatStyle =
                    FlatStyle.Flat,

                Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Regular
                ),

                Cursor =
                    Cursors.Hand,

                Enabled = false
            };

            btnDesconectar
                .FlatAppearance
                .BorderSize = 0;

            btnDesconectar.Click +=
                BtnDesconectar_Click;

            btnActualizar = new Button
            {
                Text = "Actualizar tabla",

                Size =
                    new Size(170, 45),

                Location =
                    new Point(380, 10),

                BackColor =
                    azulPrincipal,

                ForeColor =
                    Color.White,

                FlatStyle =
                    FlatStyle.Flat,

                Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Regular
                ),

                Cursor =
                    Cursors.Hand
            };

            btnActualizar
                .FlatAppearance
                .BorderSize = 0;

            btnActualizar.Click +=
                BtnActualizar_Click;

            // ================= BOTÓN VOLVER AL MENÚ =================
            btnVolverMenu = new Button
            {
                Text = "Volver al menú",

                Size =
                    new Size(170, 45),

                Location =
                    new Point(570, 10),

                BackColor =
                    grisAzuladoBoton,

                ForeColor =
                    Color.White,

                FlatStyle =
                    FlatStyle.Flat,

                Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Regular
                ),

                Cursor =
                    Cursors.Hand
            };

            btnVolverMenu
                .FlatAppearance
                .BorderSize = 0;

            btnVolverMenu.Click +=
                BtnVolverMenu_Click;

            panelBotones.Controls.Add(
                btnConectar
            );

            panelBotones.Controls.Add(
                btnDesconectar
            );

            panelBotones.Controls.Add(
                btnActualizar
            );

            panelBotones.Controls.Add(
                btnVolverMenu
            );

            Controls.Add(panelBotones);

            // ================= TABLA =================
            Panel panelTabla = new Panel
            {
                Left = 20,
                Top = 350,
                Width = 1140,
                Height = 300,

                BackColor =
                    Color.White,

                BorderStyle =
                    BorderStyle.FixedSingle
            };

            Label lblTablaTitulo = new Label
            {
                Text =
                    "Historial de mediciones",

                Font = new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Regular
                ),

                ForeColor =
                    Color.Black,

                AutoSize = true,

                Location =
                    new Point(15, 12)
            };

            dgvMediciones = new DataGridView
            {
                Left = 15,
                Top = 45,
                Width = 1105,
                Height = 230,

                ReadOnly = true,

                AllowUserToAddRows =
                    false,

                AllowUserToDeleteRows =
                    false,

                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,

                BackgroundColor =
                    Color.White,

                BorderStyle =
                    BorderStyle.None,

                RowHeadersVisible =
                    false,

                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect
            };

            dgvMediciones
                .EnableHeadersVisualStyles =
                false;

            dgvMediciones
                .ColumnHeadersHeight =
                35;

            dgvMediciones
                .ColumnHeadersDefaultCellStyle
                .BackColor =
                azulPrincipal;

            dgvMediciones
                .ColumnHeadersDefaultCellStyle
                .ForeColor =
                Color.White;

            dgvMediciones
                .ColumnHeadersDefaultCellStyle
                .Font =
                new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Regular
                );

            dgvMediciones
                .DefaultCellStyle
                .Font =
                new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Regular
                );

            dgvMediciones
                .DefaultCellStyle
                .ForeColor =
                Color.Black;

            dgvMediciones
                .DefaultCellStyle
                .SelectionBackColor =
                Color.FromArgb(
                    210,
                    225,
                    240
                );

            dgvMediciones
                .DefaultCellStyle
                .SelectionForeColor =
                Color.Black;

            dgvMediciones
                .AlternatingRowsDefaultCellStyle
                .BackColor =
                Color.FromArgb(
                    247,
                    249,
                    252
                );

            dgvMediciones
                .AlternatingRowsDefaultCellStyle
                .ForeColor =
                Color.Black;

            panelTabla.Controls.Add(
                lblTablaTitulo
            );

            panelTabla.Controls.Add(
                dgvMediciones
            );

            Controls.Add(panelTabla);

            FormClosing +=
                Form1_FormClosing;
        }

        private Panel CrearTarjeta(
            string titulo,
            string valorInicial,
            Color colorFondo,
            Color colorTexto,
            int posicion
        )
        {
            int ancho = 265;
            int alto = 100;
            int margen = 20;

            Panel tarjeta = new Panel
            {
                Size =
                    new Size(ancho, alto),

                Location = new Point(
                    posicion * (
                        ancho + margen
                    ),
                    0
                ),

                BackColor =
                    colorFondo,

                BorderStyle =
                    BorderStyle.FixedSingle
            };

            Label lblTituloTarjeta =
                new Label
                {
                    Text = titulo,

                    Font = new Font(
                        "Segoe UI",
                        10,
                        FontStyle.Regular
                    ),

                    ForeColor =
                        colorTexto,

                    AutoSize = true,

                    Location =
                        new Point(15, 15)
                };

            Label lblValor =
                new Label
                {
                    Text =
                        valorInicial,

                    Font = new Font(
                        "Segoe UI",
                        18,
                        FontStyle.Regular
                    ),

                    ForeColor =
                        Color.Black,

                    AutoSize = true,

                    Location =
                        new Point(15, 45)
                };

            tarjeta.Controls.Add(
                lblTituloTarjeta
            );

            tarjeta.Controls.Add(
                lblValor
            );

            tarjeta.Tag =
                lblValor;

            return tarjeta;
        }

        private void BtnConectar_Click(
            object? sender,
            EventArgs e
        )
        {
            ConectarESP32();
        }

        private void BtnDesconectar_Click(
            object? sender,
            EventArgs e
        )
        {
            DesconectarESP32();
        }

        private void BtnActualizar_Click(
            object? sender,
            EventArgs e
        )
        {
            CargarMediciones();
        }

        // ================= VOLVER AL MENÚ =================
        private void BtnVolverMenu_Click(
            object? sender,
            EventArgs e
        )
        {
            Close();
        }

        private void ConectarESP32()
        {
            try
            {
                if (
                    puertoSerial != null &&
                    puertoSerial.IsOpen
                )
                {
                    MessageBox.Show(
                        "El ESP32 ya está conectado."
                    );

                    return;
                }

                puertoSerial =
                    new SerialPort
                    {
                        PortName =
                            Puerto,

                        BaudRate =
                            Velocidad,

                        DataBits = 8,

                        Parity =
                            Parity.None,

                        StopBits =
                            StopBits.One,

                        Handshake =
                            Handshake.None,

                        NewLine = "\n",

                        ReadTimeout =
                            10000,

                        WriteTimeout =
                            10000
                    };

                puertoSerial
                    .DataReceived +=
                    PuertoSerial_DataReceived;

                puertoSerial.Open();

                lblEstado.Text =
                    $"Estado: Conectado en {Puerto}. Esperando datos...";

                btnConectar.Enabled =
                    false;

                btnDesconectar.Enabled =
                    true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo conectar con el ESP32.\n\n" +
                    ex.Message,

                    "Error de conexión",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Error
                );
            }
        }

        private void DesconectarESP32()
        {
            try
            {
                if (puertoSerial != null)
                {
                    puertoSerial
                        .DataReceived -=
                        PuertoSerial_DataReceived;

                    if (puertoSerial.IsOpen)
                    {
                        puertoSerial.Close();
                    }

                    puertoSerial.Dispose();

                    puertoSerial =
                        null;
                }

                lblEstado.Text =
                    "Estado: Desconectado";

                btnConectar.Enabled =
                    true;

                btnDesconectar.Enabled =
                    false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al desconectar:\n" +
                    ex.Message
                );
            }
        }

        private void PuertoSerial_DataReceived(
            object sender,
            SerialDataReceivedEventArgs e
        )
        {
            try
            {
                if (
                    puertoSerial == null ||
                    !puertoSerial.IsOpen
                )
                {
                    return;
                }

                string datos =
                    puertoSerial.ReadLine();

                ProcesarDatos(datos);
            }
            catch (TimeoutException)
            {
                // Ignorar si no llegó una línea completa.
            }
            catch (InvalidOperationException)
            {
                // Ignorar si el puerto fue cerrado.
            }
            catch (Exception ex)
            {
                MostrarEstado(
                    "Error al leer datos: " +
                    ex.Message
                );
            }
        }

        private void ProcesarDatos(
            string datos
        )
        {
            if (
                string.IsNullOrWhiteSpace(
                    datos
                )
            )
            {
                return;
            }

            datos =
                datos.Trim(
                    ' ',
                    '\r',
                    '\n',
                    '\t',
                    '\0'
                );

            string[] partes =
                datos.Split(',');

            if (partes.Length != 6)
            {
                return;
            }

            for (
                int i = 0;
                i < partes.Length;
                i++
            )
            {
                partes[i] =
                    partes[i].Trim();
            }

            bool temperaturaCorrecta =
                decimal.TryParse(
                    partes[0],

                    NumberStyles.Float,

                    CultureInfo.InvariantCulture,

                    out decimal temperatura
                );

            bool humedadCorrecta =
                decimal.TryParse(
                    partes[1],

                    NumberStyles.Float,

                    CultureInfo.InvariantCulture,

                    out decimal humedad
                );

            bool ruidoCorrecto =
                int.TryParse(
                    partes[2],

                    NumberStyles.Integer,

                    CultureInfo.InvariantCulture,

                    out int ruidoValor
                );

            string nivelRuido =
                partes[3];

            bool aireCorrecto =
                int.TryParse(
                    partes[4],

                    NumberStyles.Integer,

                    CultureInfo.InvariantCulture,

                    out int aireValor
                );

            string estadoAire =
                partes[5];

            if (
                !temperaturaCorrecta ||
                !humedadCorrecta ||
                !ruidoCorrecto ||
                !aireCorrecto
            )
            {
                return;
            }

            if (
                temperatura < 0 ||
                temperatura > 60 ||
                humedad < 0 ||
                humedad > 100 ||
                ruidoValor < 0 ||
                ruidoValor > 130 ||
                aireValor < 0
            )
            {
                return;
            }

            bool nivelRuidoCorrecto =
                nivelRuido.Equals(
                    "Bajo",
                    StringComparison.OrdinalIgnoreCase
                )
                ||
                nivelRuido.Equals(
                    "Medio",
                    StringComparison.OrdinalIgnoreCase
                )
                ||
                nivelRuido.Equals(
                    "Alto",
                    StringComparison.OrdinalIgnoreCase
                )
                ||
                nivelRuido.Equals(
                    "Extremo",
                    StringComparison.OrdinalIgnoreCase
                );

            bool estadoAireCorrecto =
                estadoAire.Equals(
                    "Bueno",
                    StringComparison.OrdinalIgnoreCase
                )
                ||
                estadoAire.Equals(
                    "Regular",
                    StringComparison.OrdinalIgnoreCase
                )
                ||
                estadoAire.Equals(
                    "Malo",
                    StringComparison.OrdinalIgnoreCase
                );

            if (
                !nivelRuidoCorrecto ||
                !estadoAireCorrecto
            )
            {
                return;
            }

            nivelRuido =
                NormalizarNivelRuido(
                    nivelRuido
                );

            estadoAire =
                NormalizarEstadoAire(
                    estadoAire
                );

            try
            {
                Medicion medicion =
                    new Medicion
                    {
                        IdAula =
                            IdAula,

                        Temperatura =
                            temperatura,

                        Humedad =
                            humedad,

                        RuidoValor =
                            ruidoValor,

                        NivelRuido =
                            nivelRuido,

                        AireValor =
                            aireValor,

                        EstadoAire =
                            estadoAire
                    };

                bool guardado =
                    medicionBusiness
                        .GuardarMedicion(
                            medicion
                        );

                if (!guardado)
                {
                    MostrarEstado(
                        "La medición no pudo guardarse."
                    );

                    return;
                }

                BeginInvoke(
                    new Action(() =>
                    {
                        lblTemperaturaValor.Text =
                            $"{temperatura:F2} °C";

                        lblHumedadValor.Text =
                            $"{humedad:F2} %";

                        lblRuidoValorTexto.Text =
                            $"{ruidoValor} dB - {nivelRuido}";

                        lblAireValorTexto.Text =
                            $"{aireValor} ppm - {estadoAire}";

                        lblEstado.Text =
                            "Estado: Medición guardada correctamente.";

                        CargarMediciones();
                    })
                );
            }
            catch (Exception ex)
            {
                MostrarEstado(
                    "Error al guardar en la base de datos: " +
                    ex.Message
                );
            }
        }

        private string NormalizarNivelRuido(
            string nivelRuido
        )
        {
            if (
                nivelRuido.Equals(
                    "Bajo",
                    StringComparison.OrdinalIgnoreCase
                )
            )
            {
                return "Bajo";
            }

            if (
                nivelRuido.Equals(
                    "Medio",
                    StringComparison.OrdinalIgnoreCase
                )
            )
            {
                return "Medio";
            }

            if (
                nivelRuido.Equals(
                    "Alto",
                    StringComparison.OrdinalIgnoreCase
                )
            )
            {
                return "Alto";
            }

            if (
                nivelRuido.Equals(
                    "Extremo",
                    StringComparison.OrdinalIgnoreCase
                )
            )
            {
                return "Extremo";
            }

            return string.Empty;
        }

        private string NormalizarEstadoAire(
            string estadoAire
        )
        {
            if (
                estadoAire.Equals(
                    "Bueno",
                    StringComparison.OrdinalIgnoreCase
                )
            )
            {
                return "Bueno";
            }

            if (
                estadoAire.Equals(
                    "Regular",
                    StringComparison.OrdinalIgnoreCase
                )
            )
            {
                return "Regular";
            }

            if (
                estadoAire.Equals(
                    "Malo",
                    StringComparison.OrdinalIgnoreCase
                )
            )
            {
                return "Malo";
            }

            return string.Empty;
        }

        private void CargarMediciones()
        {
            try
            {
                dgvMediciones.DataSource =
                    medicionBusiness
                        .ListarMediciones();

                ConfigurarNombresColumnas();

                dgvMediciones
                    .ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar las mediciones.\n\n" +
                    ex.Message,

                    "Error",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Error
                );
            }
        }

        private void ConfigurarNombresColumnas()
        {
            if (
                dgvMediciones.Columns[
                    "Temperatura"
                ] != null
            )
            {
                dgvMediciones.Columns[
                    "Temperatura"
                ].HeaderText =
                    "Temperatura (°C)";
            }

            if (
                dgvMediciones.Columns[
                    "Humedad"
                ] != null
            )
            {
                dgvMediciones.Columns[
                    "Humedad"
                ].HeaderText =
                    "Humedad (%)";
            }

            if (
                dgvMediciones.Columns[
                    "RuidoValor"
                ] != null
            )
            {
                dgvMediciones.Columns[
                    "RuidoValor"
                ].HeaderText =
                    "Ruido (dB)";
            }

            if (
                dgvMediciones.Columns[
                    "NivelRuido"
                ] != null
            )
            {
                dgvMediciones.Columns[
                    "NivelRuido"
                ].HeaderText =
                    "Nivel de ruido";
            }

            if (
                dgvMediciones.Columns[
                    "AireValor"
                ] != null
            )
            {
                dgvMediciones.Columns[
                    "AireValor"
                ].HeaderText =
                    "CO₂ (ppm)";
            }

            if (
                dgvMediciones.Columns[
                    "EstadoAire"
                ] != null
            )
            {
                dgvMediciones.Columns[
                    "EstadoAire"
                ].HeaderText =
                    "Estado del aire";
            }

            if (
                dgvMediciones.Columns[
                    "FechaRegistro"
                ] != null
            )
            {
                dgvMediciones.Columns[
                    "FechaRegistro"
                ].HeaderText =
                    "Fecha de registro";
            }
        }

        private void MostrarEstado(
            string mensaje
        )
        {
            if (InvokeRequired)
            {
                BeginInvoke(
                    new Action(() =>
                    {
                        lblEstado.Text =
                            mensaje;
                    })
                );

                return;
            }

            lblEstado.Text =
                mensaje;
        }

        private void Form1_FormClosing(
            object? sender,
            FormClosingEventArgs e
        )
        {
            DesconectarESP32();
        }
    }
}

