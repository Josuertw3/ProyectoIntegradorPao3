
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using BusinessLogic;

namespace ProyectoIntegradorPao3
{
    public partial class FormAlertas : Form
    {
        private readonly MedicionBusiness medicionBusiness;

        private DateTimePicker dtpFechaInicio;
        private DateTimePicker dtpFechaFin;

        private ComboBox cmbVariable;
        private ComboBox cmbNivelAlerta;

        private Button btnBuscar;
        private Button btnMostrarTodas;
        private Button btnLimpiar;
        private Button btnVolver;

        private Label lblTotalAlertas;
        private Label lblAdvertencias;
        private Label lblCriticas;
        private Label lblMensaje;

        private DataGridView dgvAlertas;

        private readonly Color azulPrincipal =
            Color.FromArgb(80, 134, 187);

        private readonly Color fondoGeneral =
            Color.FromArgb(242, 242, 242);

        private readonly Color amarilloAdvertencia =
            Color.FromArgb(242, 171, 64);

        private readonly Color rojoAlerta =
            Color.FromArgb(214, 122, 122);

        private readonly Color azulClaro =
            Color.FromArgb(232, 245, 253);

        private List<AlertaAmbiental> alertasCompletas =
            new List<AlertaAmbiental>();

        // ================= RANGOS =================
        private const decimal TemperaturaMinima = 18m;
        private const decimal TemperaturaMaxima = 27m;

        private const decimal HumedadMinima = 30m;
        private const decimal HumedadMaxima = 70m;

        private const int RuidoAlto = 71;
        private const int RuidoExtremo = 86;

        private const int Co2Regular = 600;
        private const int Co2Malo = 1001;

        public FormAlertas()
        {
            InitializeComponent();

            medicionBusiness =
                new MedicionBusiness();

            ConfigurarFormulario();
            CrearInterfaz();
            CargarTodasLasAlertas();
        }

        private void ConfigurarFormulario()
        {
            Text =
                "Alertas ambientales";

            StartPosition =
                FormStartPosition.CenterScreen;

            Size =
                new Size(1200, 760);

            MinimumSize =
                new Size(1100, 700);

            BackColor =
                fondoGeneral;
        }

        private void CrearInterfaz()
        {
            Controls.Clear();

            // ================= ENCABEZADO =================
            Panel panelSuperior = new Panel
            {
                Dock = DockStyle.Top,
                Height = 115,
                BackColor = azulPrincipal
            };

            Label lblTitulo = new Label
            {
                Text =
                    "ALERTAS AMBIENTALES",

                Font = new Font(
                    "Segoe UI",
                    22,
                    FontStyle.Bold
                ),

                ForeColor =
                    Color.White,

                AutoSize = true,

                Location =
                    new Point(35, 22)
            };

            Label lblSubtitulo = new Label
            {
                Text =
                    "Mediciones ambientales que se encuentran fuera de los rangos normales",

                Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Regular
                ),

                ForeColor =
                    Color.WhiteSmoke,

                AutoSize = true,

                Location =
                    new Point(38, 68)
            };

            panelSuperior.Controls.Add(
                lblTitulo
            );

            panelSuperior.Controls.Add(
                lblSubtitulo
            );

            Controls.Add(
                panelSuperior
            );

            // ================= FILTROS =================
            Panel panelFiltros = new Panel
            {
                Left = 25,
                Top = 135,
                Width = 1135,
                Height = 145,

                BackColor =
                    Color.White,

                BorderStyle =
                    BorderStyle.FixedSingle
            };

            Label lblFechaInicio =
                CrearEtiqueta(
                    "Fecha inicial",
                    20,
                    15
                );

            dtpFechaInicio =
                new DateTimePicker
                {
                    Left = 20,
                    Top = 42,
                    Width = 180,

                    Format =
                        DateTimePickerFormat.Short,

                    Font = new Font(
                        "Segoe UI",
                        10,
                        FontStyle.Regular
                    ),

                    Value =
                        DateTime.Today.AddDays(-7)
                };

            Label lblFechaFin =
                CrearEtiqueta(
                    "Fecha final",
                    220,
                    15
                );

            dtpFechaFin =
                new DateTimePicker
                {
                    Left = 220,
                    Top = 42,
                    Width = 180,

                    Format =
                        DateTimePickerFormat.Short,

                    Font = new Font(
                        "Segoe UI",
                        10,
                        FontStyle.Regular
                    ),

                    Value =
                        DateTime.Today
                };

            Label lblVariable =
                CrearEtiqueta(
                    "Variable ambiental",
                    420,
                    15
                );

            cmbVariable =
                new ComboBox
                {
                    Left = 420,
                    Top = 42,
                    Width = 180,

                    DropDownStyle =
                        ComboBoxStyle.DropDownList,

                    Font = new Font(
                        "Segoe UI",
                        10,
                        FontStyle.Regular
                    )
                };

            cmbVariable.Items.Add(
                "Todas"
            );

            cmbVariable.Items.Add(
                "Temperatura"
            );

            cmbVariable.Items.Add(
                "Humedad"
            );

            cmbVariable.Items.Add(
                "Ruido"
            );

            cmbVariable.Items.Add(
                "CO₂"
            );

            cmbVariable.SelectedIndex = 0;

            Label lblNivel =
                CrearEtiqueta(
                    "Nivel de alerta",
                    620,
                    15
                );

            cmbNivelAlerta =
                new ComboBox
                {
                    Left = 620,
                    Top = 42,
                    Width = 180,

                    DropDownStyle =
                        ComboBoxStyle.DropDownList,

                    Font = new Font(
                        "Segoe UI",
                        10,
                        FontStyle.Regular
                    )
                };

            cmbNivelAlerta.Items.Add(
                "Todos"
            );

            cmbNivelAlerta.Items.Add(
                "Advertencia"
            );

            cmbNivelAlerta.Items.Add(
                "Crítica"
            );

            cmbNivelAlerta.SelectedIndex = 0;

            btnBuscar =
                CrearBoton(
                    "Buscar",
                    820,
                    32,
                    125,
                    azulPrincipal
                );

            btnMostrarTodas =
                CrearBoton(
                    "Mostrar todas",
                    960,
                    32,
                    145,
                    Color.FromArgb(
                        99,
                        177,
                        174
                    )
                );

            btnLimpiar =
                CrearBoton(
                    "Limpiar filtros",
                    820,
                    88,
                    125,
                    Color.FromArgb(
                        120,
                        102,
                        173
                    )
                );

            btnVolver =
                CrearBoton(
                    "Volver",
                    960,
                    88,
                    145,
                    rojoAlerta
                );

            btnBuscar.Click +=
                BtnBuscar_Click;

            btnMostrarTodas.Click +=
                BtnMostrarTodas_Click;

            btnLimpiar.Click +=
                BtnLimpiar_Click;

            btnVolver.Click +=
                BtnVolver_Click;

            panelFiltros.Controls.Add(
                lblFechaInicio
            );

            panelFiltros.Controls.Add(
                dtpFechaInicio
            );

            panelFiltros.Controls.Add(
                lblFechaFin
            );

            panelFiltros.Controls.Add(
                dtpFechaFin
            );

            panelFiltros.Controls.Add(
                lblVariable
            );

            panelFiltros.Controls.Add(
                cmbVariable
            );

            panelFiltros.Controls.Add(
                lblNivel
            );

            panelFiltros.Controls.Add(
                cmbNivelAlerta
            );

            panelFiltros.Controls.Add(
                btnBuscar
            );

            panelFiltros.Controls.Add(
                btnMostrarTodas
            );

            panelFiltros.Controls.Add(
                btnLimpiar
            );

            panelFiltros.Controls.Add(
                btnVolver
            );

            Controls.Add(
                panelFiltros
            );

            // ================= TARJETAS =================
            Panel panelTarjetas = new Panel
            {
                Left = 25,
                Top = 300,
                Width = 1135,
                Height = 100,
                BackColor = Color.Transparent
            };

            Panel tarjetaTotal =
                CrearTarjeta(
                    "Total de alertas",
                    azulClaro,
                    0
                );

            lblTotalAlertas =
                (Label)tarjetaTotal.Tag;

            Panel tarjetaAdvertencias =
                CrearTarjeta(
                    "Advertencias",
                    Color.FromArgb(
                        255,
                        248,
                        225
                    ),
                    1
                );

            lblAdvertencias =
                (Label)tarjetaAdvertencias.Tag;

            Panel tarjetaCriticas =
                CrearTarjeta(
                    "Alertas críticas",
                    Color.FromArgb(
                        255,
                        235,
                        238
                    ),
                    2
                );

            lblCriticas =
                (Label)tarjetaCriticas.Tag;

            panelTarjetas.Controls.Add(
                tarjetaTotal
            );

            panelTarjetas.Controls.Add(
                tarjetaAdvertencias
            );

            panelTarjetas.Controls.Add(
                tarjetaCriticas
            );

            Controls.Add(
                panelTarjetas
            );

            // ================= TABLA =================
            Panel panelTabla = new Panel
            {
                Left = 25,
                Top = 420,
                Width = 1135,
                Height = 270,

                BackColor =
                    Color.White,

                BorderStyle =
                    BorderStyle.FixedSingle
            };

            dgvAlertas =
                new DataGridView
                {
                    Left = 15,
                    Top = 15,
                    Width = 1105,
                    Height = 215,

                    ReadOnly = true,

                    AllowUserToAddRows =
                        false,

                    AllowUserToDeleteRows =
                        false,

                    AllowUserToResizeRows =
                        false,

                    RowHeadersVisible =
                        false,

                    BackgroundColor =
                        Color.White,

                    BorderStyle =
                        BorderStyle.None,

                    AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill,

                    SelectionMode =
                        DataGridViewSelectionMode.FullRowSelect,

                    MultiSelect =
                        false
                };

            dgvAlertas.EnableHeadersVisualStyles =
                false;

            dgvAlertas.ColumnHeadersHeight =
                38;

            dgvAlertas
                .ColumnHeadersDefaultCellStyle
                .BackColor =
                azulPrincipal;

            dgvAlertas
                .ColumnHeadersDefaultCellStyle
                .ForeColor =
                Color.White;

            dgvAlertas
                .ColumnHeadersDefaultCellStyle
                .Font =
                new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Regular
                );

            dgvAlertas
                .DefaultCellStyle
                .Font =
                new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Regular
                );

            dgvAlertas
                .DefaultCellStyle
                .SelectionBackColor =
                Color.FromArgb(
                    210,
                    225,
                    240
                );

            dgvAlertas
                .DefaultCellStyle
                .SelectionForeColor =
                Color.Black;

            dgvAlertas
                .AlternatingRowsDefaultCellStyle
                .BackColor =
                Color.FromArgb(
                    247,
                    249,
                    252
                );

            dgvAlertas.CellFormatting +=
                DgvAlertas_CellFormatting;

            lblMensaje = new Label
            {
                Text =
                    "Mostrando las alertas ambientales registradas.",

                Left = 15,
                Top = 235,
                Width = 1105,
                Height = 25,

                Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Regular
                ),

                ForeColor =
                    Color.FromArgb(
                        70,
                        70,
                        70
                    ),

                TextAlign =
                    ContentAlignment.MiddleCenter
            };

            panelTabla.Controls.Add(
                dgvAlertas
            );

            panelTabla.Controls.Add(
                lblMensaje
            );

            Controls.Add(
                panelTabla
            );
        }

        private Label CrearEtiqueta(
            string texto,
            int izquierda,
            int arriba
        )
        {
            return new Label
            {
                Text = texto,
                Left = izquierda,
                Top = arriba,

                AutoSize = true,

                Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Regular
                ),

                ForeColor =
                    Color.Black
            };
        }

        private Button CrearBoton(
            string texto,
            int izquierda,
            int arriba,
            int ancho,
            Color color
        )
        {
            Button boton =
                new Button
                {
                    Text = texto,
                    Left = izquierda,
                    Top = arriba,
                    Width = ancho,
                    Height = 40,

                    BackColor =
                        color,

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

            boton.FlatAppearance.BorderSize =
                0;

            return boton;
        }

        private Panel CrearTarjeta(
            string titulo,
            Color colorFondo,
            int posicion
        )
        {
            int ancho = 350;
            int margen = 25;

            Panel tarjeta =
                new Panel
                {
                    Width = ancho,
                    Height = 90,

                    Left =
                        posicion *
                        (ancho + margen),

                    Top = 5,

                    BackColor =
                        colorFondo,

                    BorderStyle =
                        BorderStyle.FixedSingle
                };

            Label lblTituloTarjeta =
                new Label
                {
                    Text = titulo,

                    Left = 15,
                    Top = 15,

                    AutoSize = true,

                    Font = new Font(
                        "Segoe UI",
                        10,
                        FontStyle.Regular
                    )
                };

            Label lblValor =
                new Label
                {
                    Text = "0",

                    Left = 15,
                    Top = 40,

                    AutoSize = true,

                    Font = new Font(
                        "Segoe UI",
                        20,
                        FontStyle.Regular
                    )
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

        private void BtnBuscar_Click(
            object? sender,
            EventArgs e
        )
        {
            FiltrarAlertas();
        }

        private void BtnMostrarTodas_Click(
            object? sender,
            EventArgs e
        )
        {
            CargarTodasLasAlertas();
        }

        private void BtnLimpiar_Click(
            object? sender,
            EventArgs e
        )
        {
            dtpFechaInicio.Value =
                DateTime.Today.AddDays(-7);

            dtpFechaFin.Value =
                DateTime.Today;

            cmbVariable.SelectedIndex =
                0;

            cmbNivelAlerta.SelectedIndex =
                0;

            CargarTodasLasAlertas();
        }

        private void BtnVolver_Click(
            object? sender,
            EventArgs e
        )
        {
            Close();
        }

        private void CargarTodasLasAlertas()
        {
            try
            {
                List<RegistroMedicion> registros =
                    ObtenerRegistros();

                alertasCompletas =
                    GenerarAlertas(
                        registros
                    );

                MostrarAlertas(
                    alertasCompletas
                        .OrderByDescending(
                            a => a.FechaRegistro
                        )
                        .ToList()
                );

                lblMensaje.Text =
                    "Mostrando todas las alertas ambientales.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar las alertas.\n\n" +
                    ex.Message,

                    "Error",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Error
                );
            }
        }

        private void FiltrarAlertas()
        {
            DateTime fechaInicio =
                dtpFechaInicio.Value.Date;

            DateTime fechaFin =
                dtpFechaFin.Value.Date
                    .AddDays(1)
                    .AddTicks(-1);

            if (fechaInicio > fechaFin)
            {
                MessageBox.Show(
                    "La fecha inicial no puede ser mayor que la fecha final.",

                    "Fechas incorrectas",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Warning
                );

                return;
            }

            string variable =
                cmbVariable.SelectedItem?
                    .ToString()
                ?? "Todas";

            string nivel =
                cmbNivelAlerta.SelectedItem?
                    .ToString()
                ?? "Todos";

            List<AlertaAmbiental> filtradas =
                alertasCompletas
                    .Where(a =>
                        a.FechaRegistro >= fechaInicio &&
                        a.FechaRegistro <= fechaFin
                    )
                    .Where(a =>
                        variable == "Todas" ||
                        a.Variable.Equals(
                            variable,
                            StringComparison.OrdinalIgnoreCase
                        )
                    )
                    .Where(a =>
                        nivel == "Todos" ||
                        a.NivelAlerta.Equals(
                            nivel,
                            StringComparison.OrdinalIgnoreCase
                        )
                    )
                    .OrderByDescending(
                        a => a.FechaRegistro
                    )
                    .ToList();

            MostrarAlertas(
                filtradas
            );

            if (filtradas.Count == 0)
            {
                lblMensaje.Text =
                    "No se encontraron alertas con los filtros seleccionados.";
            }
            else
            {
                lblMensaje.Text =
                    $"Alertas encontradas desde {fechaInicio:dd/MM/yyyy} " +
                    $"hasta {dtpFechaFin.Value.Date:dd/MM/yyyy}.";
            }
        }

        private List<AlertaAmbiental> GenerarAlertas(
            List<RegistroMedicion> registros
        )
        {
            List<AlertaAmbiental> alertas =
                new List<AlertaAmbiental>();

            foreach (
                RegistroMedicion registro
                in registros
            )
            {
                // ================= TEMPERATURA =================
                if (
                    registro.Temperatura <
                    TemperaturaMinima
                )
                {
                    alertas.Add(
                        new AlertaAmbiental
                        {
                            Variable =
                                "Temperatura",

                            Valor =
                                $"{registro.Temperatura:F2} °C",

                            Estado =
                                "Baja",

                            NivelAlerta =
                                "Advertencia",

                            Descripcion =
                                "La temperatura se encuentra por debajo del rango normal.",

                            FechaRegistro =
                                registro.FechaRegistro
                        }
                    );
                }
                else if (
                    registro.Temperatura >
                    TemperaturaMaxima
                )
                {
                    alertas.Add(
                        new AlertaAmbiental
                        {
                            Variable =
                                "Temperatura",

                            Valor =
                                $"{registro.Temperatura:F2} °C",

                            Estado =
                                "Alta",

                            NivelAlerta =
                                "Advertencia",

                            Descripcion =
                                "La temperatura supera el rango recomendado.",

                            FechaRegistro =
                                registro.FechaRegistro
                        }
                    );
                }

                // ================= HUMEDAD =================
                if (
                    registro.Humedad <
                    HumedadMinima
                )
                {
                    alertas.Add(
                        new AlertaAmbiental
                        {
                            Variable =
                                "Humedad",

                            Valor =
                                $"{registro.Humedad:F2} %",

                            Estado =
                                "Baja",

                            NivelAlerta =
                                "Advertencia",

                            Descripcion =
                                "La humedad se encuentra por debajo del rango normal.",

                            FechaRegistro =
                                registro.FechaRegistro
                        }
                    );
                }
                else if (
                    registro.Humedad >
                    HumedadMaxima
                )
                {
                    alertas.Add(
                        new AlertaAmbiental
                        {
                            Variable =
                                "Humedad",

                            Valor =
                                $"{registro.Humedad:F2} %",

                            Estado =
                                "Alta",

                            NivelAlerta =
                                "Advertencia",

                            Descripcion =
                                "La humedad supera el rango recomendado.",

                            FechaRegistro =
                                registro.FechaRegistro
                        }
                    );
                }

                // ================= RUIDO =================
                if (
                    registro.RuidoValor >=
                    RuidoExtremo
                    ||
                    registro.NivelRuido.Equals(
                        "Extremo",
                        StringComparison.OrdinalIgnoreCase
                    )
                )
                {
                    alertas.Add(
                        new AlertaAmbiental
                        {
                            Variable =
                                "Ruido",

                            Valor =
                                $"{registro.RuidoValor} dB",

                            Estado =
                                "Extremo",

                            NivelAlerta =
                                "Crítica",

                            Descripcion =
                                "El nivel de ruido se encuentra en un rango extremo.",

                            FechaRegistro =
                                registro.FechaRegistro
                        }
                    );
                }
                else if (
                    registro.RuidoValor >=
                    RuidoAlto
                    ||
                    registro.NivelRuido.Equals(
                        "Alto",
                        StringComparison.OrdinalIgnoreCase
                    )
                )
                {
                    alertas.Add(
                        new AlertaAmbiental
                        {
                            Variable =
                                "Ruido",

                            Valor =
                                $"{registro.RuidoValor} dB",

                            Estado =
                                "Alto",

                            NivelAlerta =
                                "Advertencia",

                            Descripcion =
                                "El nivel de ruido supera el rango recomendado.",

                            FechaRegistro =
                                registro.FechaRegistro
                        }
                    );
                }

                // ================= CO2 =================
                if (
                    registro.AireValor >=
                    Co2Malo
                    ||
                    registro.EstadoAire.Equals(
                        "Malo",
                        StringComparison.OrdinalIgnoreCase
                    )
                )
                {
                    alertas.Add(
                        new AlertaAmbiental
                        {
                            Variable =
                                "CO₂",

                            Valor =
                                $"{registro.AireValor} ppm",

                            Estado =
                                "Malo",

                            NivelAlerta =
                                "Crítica",

                            Descripcion =
                                "La concentración de CO₂ supera los 1000 ppm.",

                            FechaRegistro =
                                registro.FechaRegistro
                        }
                    );
                }
                else if (
                    registro.AireValor >=
                    Co2Regular
                    ||
                    registro.EstadoAire.Equals(
                        "Regular",
                        StringComparison.OrdinalIgnoreCase
                    )
                )
                {
                    alertas.Add(
                        new AlertaAmbiental
                        {
                            Variable =
                                "CO₂",

                            Valor =
                                $"{registro.AireValor} ppm",

                            Estado =
                                "Regular",

                            NivelAlerta =
                                "Advertencia",

                            Descripcion =
                                "La concentración de CO₂ requiere atención.",

                            FechaRegistro =
                                registro.FechaRegistro
                        }
                    );
                }
            }

            return alertas;
        }

        private void MostrarAlertas(
            List<AlertaAmbiental> alertas
        )
        {
            dgvAlertas.DataSource =
                null;

            dgvAlertas.DataSource =
                alertas;

            ConfigurarColumnas();

            int advertencias =
                alertas.Count(
                    a =>
                        a.NivelAlerta ==
                        "Advertencia"
                );

            int criticas =
                alertas.Count(
                    a =>
                        a.NivelAlerta ==
                        "Crítica"
                );

            lblTotalAlertas.Text =
                alertas.Count.ToString();

            lblAdvertencias.Text =
                advertencias.ToString();

            lblCriticas.Text =
                criticas.ToString();

            dgvAlertas.ClearSelection();
        }

        private void ConfigurarColumnas()
        {
            if (
                dgvAlertas.Columns[
                    "Variable"
                ] != null
            )
            {
                dgvAlertas.Columns[
                    "Variable"
                ].HeaderText =
                    "Variable";
            }

            if (
                dgvAlertas.Columns[
                    "Valor"
                ] != null
            )
            {
                dgvAlertas.Columns[
                    "Valor"
                ].HeaderText =
                    "Valor";
            }

            if (
                dgvAlertas.Columns[
                    "Estado"
                ] != null
            )
            {
                dgvAlertas.Columns[
                    "Estado"
                ].HeaderText =
                    "Estado";
            }

            if (
                dgvAlertas.Columns[
                    "NivelAlerta"
                ] != null
            )
            {
                dgvAlertas.Columns[
                    "NivelAlerta"
                ].HeaderText =
                    "Nivel de alerta";
            }

            if (
                dgvAlertas.Columns[
                    "Descripcion"
                ] != null
            )
            {
                dgvAlertas.Columns[
                    "Descripcion"
                ].HeaderText =
                    "Descripción";
            }

            if (
                dgvAlertas.Columns[
                    "FechaRegistro"
                ] != null
            )
            {
                dgvAlertas.Columns[
                    "FechaRegistro"
                ].HeaderText =
                    "Fecha y hora";

                dgvAlertas.Columns[
                    "FechaRegistro"
                ].DefaultCellStyle.Format =
                    "dd/MM/yyyy HH:mm:ss";
            }
        }

        private void DgvAlertas_CellFormatting(
            object? sender,
            DataGridViewCellFormattingEventArgs e
        )
        {
            if (
                dgvAlertas.Columns[e.ColumnIndex]
                    .Name ==
                "NivelAlerta"
                &&
                e.Value != null
            )
            {
                string nivel =
                    e.Value.ToString() ?? "";

                if (nivel == "Crítica")
                {
                    e.CellStyle.BackColor =
                        Color.FromArgb(
                            255,
                            220,
                            220
                        );

                    e.CellStyle.ForeColor =
                        Color.DarkRed;
                }
                else if (
                    nivel == "Advertencia"
                )
                {
                    e.CellStyle.BackColor =
                        Color.FromArgb(
                            255,
                            245,
                            210
                        );

                    e.CellStyle.ForeColor =
                        Color.FromArgb(
                            130,
                            85,
                            0
                        );
                }
            }
        }

        private List<RegistroMedicion> ObtenerRegistros()
        {
            object origen =
                medicionBusiness
                    .ListarMediciones();

            List<RegistroMedicion> registros =
                new List<RegistroMedicion>();

            if (origen is DataTable tabla)
            {
                foreach (
                    DataRow fila
                    in tabla.Rows
                )
                {
                    registros.Add(
                        CrearRegistroDesdeDataRow(
                            fila
                        )
                    );
                }

                return registros;
            }

            if (origen is IEnumerable coleccion)
            {
                foreach (
                    object? elemento
                    in coleccion
                )
                {
                    if (elemento == null)
                    {
                        continue;
                    }

                    registros.Add(
                        CrearRegistroDesdeObjeto(
                            elemento
                        )
                    );
                }
            }

            return registros;
        }

        private RegistroMedicion CrearRegistroDesdeDataRow(
            DataRow fila
        )
        {
            return new RegistroMedicion
            {
                Temperatura =
                    ConvertirDecimal(
                        ObtenerValorDataRow(
                            fila,
                            "Temperatura"
                        )
                    ),

                Humedad =
                    ConvertirDecimal(
                        ObtenerValorDataRow(
                            fila,
                            "Humedad"
                        )
                    ),

                RuidoValor =
                    ConvertirEntero(
                        ObtenerValorDataRow(
                            fila,
                            "RuidoValor"
                        )
                    ),

                NivelRuido =
                    ConvertirTexto(
                        ObtenerValorDataRow(
                            fila,
                            "NivelRuido"
                        )
                    ),

                AireValor =
                    ConvertirEntero(
                        ObtenerValorDataRow(
                            fila,
                            "AireValor"
                        )
                    ),

                EstadoAire =
                    ConvertirTexto(
                        ObtenerValorDataRow(
                            fila,
                            "EstadoAire"
                        )
                    ),

                FechaRegistro =
                    ConvertirFecha(
                        ObtenerValorDataRow(
                            fila,
                            "FechaRegistro"
                        )
                    )
            };
        }

        private RegistroMedicion CrearRegistroDesdeObjeto(
            object elemento
        )
        {
            Type tipo =
                elemento.GetType();

            return new RegistroMedicion
            {
                Temperatura =
                    ConvertirDecimal(
                        ObtenerPropiedad(
                            tipo,
                            elemento,
                            "Temperatura"
                        )
                    ),

                Humedad =
                    ConvertirDecimal(
                        ObtenerPropiedad(
                            tipo,
                            elemento,
                            "Humedad"
                        )
                    ),

                RuidoValor =
                    ConvertirEntero(
                        ObtenerPropiedad(
                            tipo,
                            elemento,
                            "RuidoValor"
                        )
                    ),

                NivelRuido =
                    ConvertirTexto(
                        ObtenerPropiedad(
                            tipo,
                            elemento,
                            "NivelRuido"
                        )
                    ),

                AireValor =
                    ConvertirEntero(
                        ObtenerPropiedad(
                            tipo,
                            elemento,
                            "AireValor"
                        )
                    ),

                EstadoAire =
                    ConvertirTexto(
                        ObtenerPropiedad(
                            tipo,
                            elemento,
                            "EstadoAire"
                        )
                    ),

                FechaRegistro =
                    ConvertirFecha(
                        ObtenerPropiedad(
                            tipo,
                            elemento,
                            "FechaRegistro"
                        )
                    )
            };
        }

        private object? ObtenerValorDataRow(
            DataRow fila,
            string columna
        )
        {
            if (
                fila.Table.Columns.Contains(
                    columna
                )
            )
            {
                return fila[columna];
            }

            return null;
        }

        private object? ObtenerPropiedad(
            Type tipo,
            object elemento,
            string nombre
        )
        {
            PropertyInfo? propiedad =
                tipo.GetProperty(nombre);

            return propiedad?
                .GetValue(elemento);
        }

        private decimal ConvertirDecimal(
            object? valor
        )
        {
            if (
                valor == null ||
                valor == DBNull.Value
            )
            {
                return 0;
            }

            return Convert.ToDecimal(
                valor,
                CultureInfo.InvariantCulture
            );
        }

        private int ConvertirEntero(
            object? valor
        )
        {
            if (
                valor == null ||
                valor == DBNull.Value
            )
            {
                return 0;
            }

            return Convert.ToInt32(
                valor,
                CultureInfo.InvariantCulture
            );
        }

        private string ConvertirTexto(
            object? valor
        )
        {
            if (
                valor == null ||
                valor == DBNull.Value
            )
            {
                return "";
            }

            return valor.ToString() ?? "";
        }

        private DateTime ConvertirFecha(
            object? valor
        )
        {
            if (
                valor == null ||
                valor == DBNull.Value
            )
            {
                return DateTime.MinValue;
            }

            return Convert.ToDateTime(
                valor,
                CultureInfo.InvariantCulture
            );
        }

        private class RegistroMedicion
        {
            public decimal Temperatura { get; set; }

            public decimal Humedad { get; set; }

            public int RuidoValor { get; set; }

            public string NivelRuido { get; set; } = "";

            public int AireValor { get; set; }

            public string EstadoAire { get; set; } = "";

            public DateTime FechaRegistro { get; set; }
        }

        private class AlertaAmbiental
        {
            public string Variable { get; set; } = "";

            public string Valor { get; set; } = "";

            public string Estado { get; set; } = "";

            public string NivelAlerta { get; set; } = "";

            public string Descripcion { get; set; } = "";

            public DateTime FechaRegistro { get; set; }
        }
    }
}

