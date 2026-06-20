
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoIntegradorPao3
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();

            ConfigurarFormulario();
            CrearInterfaz();
        }

        private void ConfigurarFormulario()
        {
            Text = "Menú principal - Monitoreo ambiental";

            StartPosition =
                FormStartPosition.CenterScreen;

            ClientSize =
                new Size(900, 650);

            MinimumSize =
                new Size(916, 689);

            MaximumSize =
                new Size(916, 689);

            FormBorderStyle =
                FormBorderStyle.FixedSingle;

            MaximizeBox = false;

            BackColor =
                Color.FromArgb(242, 242, 242);
        }

        private void CrearInterfaz()
        {
            Controls.Clear();

            // =====================================================
            // PANEL SUPERIOR
            // =====================================================
            Panel panelSuperior = new Panel
            {
                Dock = DockStyle.Top,
                Height = 140,

                BackColor =
                    Color.FromArgb(129, 199, 132)
            };

            Label lblTitulo = new Label
            {
                Text =
                    "SISTEMA DE MONITOREO AMBIENTAL",

                Font = new Font(
                    "Segoe UI",
                    21,
                    FontStyle.Bold
                ),

                ForeColor =
                    Color.Black,

                AutoSize = true
            };

            Label lblSubtitulo = new Label
            {
                Text =
                    "Control, análisis y simulación de variables ambientales",

                Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Regular
                ),

                ForeColor =
                    Color.Black,

                AutoSize = true
            };

            panelSuperior.Controls.Add(lblTitulo);
            panelSuperior.Controls.Add(lblSubtitulo);

            // Centrar el título dentro del encabezado
            lblTitulo.Location = new Point(
                (panelSuperior.Width - lblTitulo.PreferredWidth) / 2,
                30
            );

            lblSubtitulo.Location = new Point(
                (panelSuperior.Width - lblSubtitulo.PreferredWidth) / 2,
                80
            );

            // Recentrar cuando cambie el tamaño del panel
            panelSuperior.Resize += (sender, e) =>
            {
                lblTitulo.Left =
                    (panelSuperior.ClientSize.Width -
                     lblTitulo.Width) / 2;

                lblSubtitulo.Left =
                    (panelSuperior.ClientSize.Width -
                     lblSubtitulo.Width) / 2;
            };

            Controls.Add(panelSuperior);

            // =====================================================
            // PANEL CENTRAL
            // =====================================================
            Panel panelCentral = new Panel
            {
                Size =
                    new Size(620, 400),

                Location = new Point(
                    (ClientSize.Width - 620) / 2,
                    170
                ),

                BackColor =
                    Color.White,

                BorderStyle =
                    BorderStyle.FixedSingle
            };

            Label lblMenu = new Label
            {
                Text =
                    "MENÚ DE OPCIONES",

                Font = new Font(
                    "Segoe UI",
                    13,
                    FontStyle.Regular
                ),

                ForeColor =
                    Color.Black,

                AutoSize = true
            };

            panelCentral.Controls.Add(lblMenu);

            lblMenu.Location = new Point(
                (panelCentral.ClientSize.Width -
                 lblMenu.PreferredWidth) / 2,
                22
            );

            // =====================================================
            // MEDIDAS PARA CENTRAR LOS BOTONES
            // =====================================================
            int anchoBoton = 410;

            int izquierdaBoton =
                (panelCentral.ClientSize.Width -
                 anchoBoton) / 2;

            int altoBoton = 42;
            int separacion = 16;

            int posicionInicialY = 65;

            // =====================================================
            // BOTÓN MONITOREO
            // =====================================================
            Button btnMonitoreo = CrearBotonMenu(
                "MONITOREO EN TIEMPO REAL",
                "Visualización de temperatura, humedad, ruido y CO₂",

                Color.FromArgb(
                    63,
                    145,
                    92
                ),

                new Point(
                    izquierdaBoton,
                    posicionInicialY
                ),

                anchoBoton,
                altoBoton
            );

            btnMonitoreo.Click +=
                BtnMonitoreo_Click;

            // =====================================================
            // BOTÓN ESTADÍSTICAS
            // =====================================================
            Button btnEstadisticas = CrearBotonMenu(
                "ESTADÍSTICAS AMBIENTALES",
                "Valores mínimos, promedios, máximos y gráficas",

                Color.FromArgb(
                    80,
                    134,
                    187
                ),

                new Point(
                    izquierdaBoton,

                    posicionInicialY +
                    (altoBoton + separacion)
                ),

                anchoBoton,
                altoBoton
            );

            btnEstadisticas.Click +=
                BtnEstadisticas_Click;

            // =====================================================
            // BOTÓN HISTORIAL
            // =====================================================
            Button btnHistorial = CrearBotonMenu(
                "HISTORIAL DE MEDICIONES",
                "Consulta y filtrado de mediciones por fechas",

                Color.FromArgb(
                    120,
                    102,
                    173
                ),

                new Point(
                    izquierdaBoton,

                    posicionInicialY +
                    2 * (altoBoton + separacion)
                ),

                anchoBoton,
                altoBoton
            );

            btnHistorial.Click +=
                BtnHistorial_Click;

            // =====================================================
            // BOTÓN ALERTAS
            // =====================================================
            Button btnAlertas = CrearBotonMenu(
                "ALERTAS AMBIENTALES",
                "Temperatura, humedad, ruido o CO₂ fuera de los límites",

                Color.FromArgb(
                    214,
                    122,
                    122
                ),

                new Point(
                    izquierdaBoton,

                    posicionInicialY +
                    3 * (altoBoton + separacion)
                ),

                anchoBoton,
                altoBoton
            );

            btnAlertas.Click +=
                BtnAlertas_Click;

            // =====================================================
            // BOTÓN SIMULACIÓN
            // =====================================================
            Button btnSimulacion = CrearBotonMenu(
                "SIMULACIÓN MATEMÁTICA",
                "Modelado de temperatura, humedad, CO₂ y ruido",

                Color.FromArgb(
                    242,
                    171,
                    64
                ),

                new Point(
                    izquierdaBoton,

                    posicionInicialY +
                    4 * (altoBoton + separacion)
                ),

                anchoBoton,
                altoBoton
            );

            btnSimulacion.Click +=
                BtnSimulacion_Click;

            // =====================================================
            // AGREGAR BOTONES AL PANEL
            // =====================================================
            panelCentral.Controls.Add(
                btnMonitoreo
            );

            panelCentral.Controls.Add(
                btnEstadisticas
            );

            panelCentral.Controls.Add(
                btnHistorial
            );

            panelCentral.Controls.Add(
                btnAlertas
            );

            panelCentral.Controls.Add(
                btnSimulacion
            );

            Controls.Add(panelCentral);
        }

        // =====================================================
        // CREAR BOTÓN DEL MENÚ
        // =====================================================
        private Button CrearBotonMenu(
            string titulo,
            string descripcion,
            Color colorFondo,
            Point ubicacion,
            int ancho,
            int alto
        )
        {
            Button boton = new Button
            {
                Size =
                    new Size(ancho, alto),

                Location =
                    ubicacion,

                BackColor =
                    colorFondo,

                ForeColor =
                    Color.White,

                FlatStyle =
                    FlatStyle.Flat,

                Cursor =
                    Cursors.Hand,

                TextAlign =
                    ContentAlignment.MiddleCenter,

                Font = new Font(
                    "Segoe UI",
                    8.8f,
                    FontStyle.Regular
                ),

                Text =
                    titulo +
                    Environment.NewLine +
                    descripcion
            };

            boton.FlatAppearance.BorderSize = 0;

            boton.FlatAppearance.MouseOverBackColor =
                ControlPaint.Light(
                    colorFondo,
                    0.08f
                );

            boton.FlatAppearance.MouseDownBackColor =
                ControlPaint.Dark(
                    colorFondo,
                    0.08f
                );

            return boton;
        }

        // =====================================================
        // ABRIR MONITOREO EN TIEMPO REAL
        // =====================================================
        private void BtnMonitoreo_Click(
            object? sender,
            EventArgs e
        )
        {
            Hide();

            using Form1 formularioMonitoreo =
                new Form1();

            formularioMonitoreo.ShowDialog();

            Show();
        }

        // =====================================================
        // ABRIR ESTADÍSTICAS
        // =====================================================
        private void BtnEstadisticas_Click(
            object? sender,
            EventArgs e
        )
        {
            Hide();

            using FormEstadisticas formularioEstadisticas =
                new FormEstadisticas();

            formularioEstadisticas.ShowDialog();

            Show();
        }

        // =====================================================
        // ABRIR HISTORIAL
        // =====================================================
        private void BtnHistorial_Click(
            object? sender,
            EventArgs e
        )
        {
            Hide();

            using FormHistorial formularioHistorial =
                new FormHistorial();

            formularioHistorial.ShowDialog();

            Show();
        }

        // =====================================================
        // ABRIR ALERTAS
        // =====================================================
        private void BtnAlertas_Click(
            object? sender,
            EventArgs e
        )
        {
            Hide();

            using FormAlertas formularioAlertas =
                new FormAlertas();

            formularioAlertas.ShowDialog();

            Show();
        }

        // =====================================================
        // ABRIR SIMULACIÓN MATEMÁTICA
        // =====================================================
        private void BtnSimulacion_Click(
            object? sender,
            EventArgs e
        )
        {
            Hide();

            using FormSimulacion formularioSimulacion =
                new FormSimulacion();

            formularioSimulacion.ShowDialog();

            Show();
        }
    }
}

