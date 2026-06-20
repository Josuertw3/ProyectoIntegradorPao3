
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
    public partial class FormHistorial : Form
    {
        private readonly MedicionBusiness medicionBusiness;

        private DateTimePicker dtpFechaInicio;
        private DateTimePicker dtpFechaFin;

        private ComboBox cmbNivelRuido;
        private ComboBox cmbEstadoAire;

        private Button btnBuscar;
        private Button btnMostrarTodos;
        private Button btnLimpiar;
        private Button btnVolver;

        private Label lblCantidad;
        private Label lblMensaje;

        private DataGridView dgvHistorial;

        private readonly Color azulPrincipal =
            Color.FromArgb(80, 134, 187);

        private readonly Color fondoGeneral =
            Color.FromArgb(242, 242, 242);

        private List<RegistroHistorial> registrosCompletos =
            new List<RegistroHistorial>();

        public FormHistorial()
        {
            InitializeComponent();

            medicionBusiness =
                new MedicionBusiness();

            ConfigurarFormulario();
            CrearInterfaz();
            CargarTodosLosRegistros();
        }

        private void ConfigurarFormulario()
        {
            Text =
                "Historial de mediciones";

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
                    "HISTORIAL DE MEDICIONES",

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
                    "Consulta y filtrado de los datos ambientales almacenados",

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

            Label lblNivelRuido =
                CrearEtiqueta(
                    "Nivel de ruido",
                    420,
                    15
                );

            cmbNivelRuido =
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

            cmbNivelRuido.Items.Add(
                "Todos"
            );

            cmbNivelRuido.Items.Add(
                "Bajo"
            );

            cmbNivelRuido.Items.Add(
                "Medio"
            );

            cmbNivelRuido.Items.Add(
                "Alto"
            );

            cmbNivelRuido.Items.Add(
                "Extremo"
            );

            cmbNivelRuido.SelectedIndex = 0;

            Label lblEstadoAire =
                CrearEtiqueta(
                    "Estado del aire",
                    620,
                    15
                );

            cmbEstadoAire =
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

            cmbEstadoAire.Items.Add(
                "Todos"
            );

            cmbEstadoAire.Items.Add(
                "Bueno"
            );

            cmbEstadoAire.Items.Add(
                "Regular"
            );

            cmbEstadoAire.Items.Add(
                "Malo"
            );

            cmbEstadoAire.SelectedIndex = 0;

            btnBuscar =
                CrearBoton(
                    "Buscar",
                    820,
                    32,
                    125,
                    azulPrincipal
                );

            btnMostrarTodos =
                CrearBoton(
                    "Mostrar todos",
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
                    Color.FromArgb(
                        214,
                        122,
                        122
                    )
                );

            btnBuscar.Click +=
                BtnBuscar_Click;

            btnMostrarTodos.Click +=
                BtnMostrarTodos_Click;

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
                lblNivelRuido
            );

            panelFiltros.Controls.Add(
                cmbNivelRuido
            );

            panelFiltros.Controls.Add(
                lblEstadoAire
            );

            panelFiltros.Controls.Add(
                cmbEstadoAire
            );

            panelFiltros.Controls.Add(
                btnBuscar
            );

            panelFiltros.Controls.Add(
                btnMostrarTodos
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

            // ================= INFORMACIÓN =================
            Panel panelInformacion = new Panel
            {
                Left = 25,
                Top = 300,
                Width = 1135,
                Height = 55,

                BackColor =
                    Color.FromArgb(
                        232,
                        245,
                        253
                    ),

                BorderStyle =
                    BorderStyle.FixedSingle
            };

            lblCantidad = new Label
            {
                Text =
                    "Registros encontrados: 0",

                Left = 18,
                Top = 15,

                AutoSize = true,

                Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Regular
                ),

                ForeColor =
                    Color.Black
            };

            lblMensaje = new Label
            {
                Text =
                    "Mostrando todas las mediciones.",

                Left = 350,
                Top = 15,
                Width = 750,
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
                    ContentAlignment.MiddleRight
            };

            panelInformacion.Controls.Add(
                lblCantidad
            );

            panelInformacion.Controls.Add(
                lblMensaje
            );

            Controls.Add(
                panelInformacion
            );

            // ================= TABLA =================
            Panel panelTabla = new Panel
            {
                Left = 25,
                Top = 375,
                Width = 1135,
                Height = 315,

                BackColor =
                    Color.White,

                BorderStyle =
                    BorderStyle.FixedSingle
            };

            dgvHistorial =
                new DataGridView
                {
                    Left = 15,
                    Top = 15,
                    Width = 1105,
                    Height = 280,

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

            dgvHistorial.EnableHeadersVisualStyles =
                false;

            dgvHistorial.ColumnHeadersHeight =
                38;

            dgvHistorial
                .ColumnHeadersDefaultCellStyle
                .BackColor =
                azulPrincipal;

            dgvHistorial
                .ColumnHeadersDefaultCellStyle
                .ForeColor =
                Color.White;

            dgvHistorial
                .ColumnHeadersDefaultCellStyle
                .Font =
                new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Regular
                );

            dgvHistorial
                .DefaultCellStyle
                .Font =
                new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Regular
                );

            dgvHistorial
                .DefaultCellStyle
                .ForeColor =
                Color.Black;

            dgvHistorial
                .DefaultCellStyle
                .SelectionBackColor =
                Color.FromArgb(
                    210,
                    225,
                    240
                );

            dgvHistorial
                .DefaultCellStyle
                .SelectionForeColor =
                Color.Black;

            dgvHistorial
                .AlternatingRowsDefaultCellStyle
                .BackColor =
                Color.FromArgb(
                    247,
                    249,
                    252
                );

            panelTabla.Controls.Add(
                dgvHistorial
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

            boton.FlatAppearance.BorderSize = 0;

            return boton;
        }

        private void BtnBuscar_Click(
            object? sender,
            EventArgs e
        )
        {
            FiltrarRegistros();
        }

        private void BtnMostrarTodos_Click(
            object? sender,
            EventArgs e
        )
        {
            CargarTodosLosRegistros();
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

            cmbNivelRuido.SelectedIndex =
                0;

            cmbEstadoAire.SelectedIndex =
                0;

            CargarTodosLosRegistros();
        }

        private void BtnVolver_Click(
            object? sender,
            EventArgs e
        )
        {
            Close();
        }

        private void CargarTodosLosRegistros()
        {
            try
            {
                registrosCompletos =
                    ObtenerRegistros();

                MostrarRegistros(
                    registrosCompletos
                        .OrderByDescending(
                            r => r.FechaRegistro
                        )
                        .ToList()
                );

                lblMensaje.Text =
                    "Mostrando todas las mediciones almacenadas.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo cargar el historial.\n\n" +
                    ex.Message,

                    "Error",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Error
                );
            }
        }

        private void FiltrarRegistros()
        {
            try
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

                string nivelSeleccionado =
                    cmbNivelRuido.SelectedItem?
                        .ToString()
                    ?? "Todos";

                string aireSeleccionado =
                    cmbEstadoAire.SelectedItem?
                        .ToString()
                    ?? "Todos";

                List<RegistroHistorial> filtrados =
                    registrosCompletos
                        .Where(r =>
                            r.FechaRegistro >= fechaInicio &&
                            r.FechaRegistro <= fechaFin
                        )
                        .Where(r =>
                            nivelSeleccionado == "Todos" ||
                            r.NivelRuido.Equals(
                                nivelSeleccionado,
                                StringComparison.OrdinalIgnoreCase
                            )
                        )
                        .Where(r =>
                            aireSeleccionado == "Todos" ||
                            r.EstadoAire.Equals(
                                aireSeleccionado,
                                StringComparison.OrdinalIgnoreCase
                            )
                        )
                        .OrderByDescending(
                            r => r.FechaRegistro
                        )
                        .ToList();

                MostrarRegistros(
                    filtrados
                );

                if (filtrados.Count == 0)
                {
                    lblMensaje.Text =
                        "No se encontraron mediciones con los filtros seleccionados.";
                }
                else
                {
                    lblMensaje.Text =
                        $"Resultados desde {fechaInicio:dd/MM/yyyy} " +
                        $"hasta {dtpFechaFin.Value.Date:dd/MM/yyyy}.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron filtrar las mediciones.\n\n" +
                    ex.Message,

                    "Error",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Error
                );
            }
        }

        private void MostrarRegistros(
            List<RegistroHistorial> registros
        )
        {
            dgvHistorial.DataSource =
                null;

            dgvHistorial.DataSource =
                registros.Select(r => new
                {
                    r.IdMedicion,

                    Temperatura =
                        r.Temperatura,

                    Humedad =
                        r.Humedad,

                    Ruido =
                        r.RuidoValor,

                    NivelRuido =
                        r.NivelRuido,

                    CO2 =
                        r.AireValor,

                    EstadoAire =
                        r.EstadoAire,

                    FechaRegistro =
                        r.FechaRegistro
                })
                .ToList();

            ConfigurarColumnas();

            lblCantidad.Text =
                $"Registros encontrados: {registros.Count}";

            dgvHistorial.ClearSelection();
        }

        private void ConfigurarColumnas()
        {
            if (
                dgvHistorial.Columns[
                    "IdMedicion"
                ] != null
            )
            {
                dgvHistorial.Columns[
                    "IdMedicion"
                ].HeaderText =
                    "ID";
            }

            if (
                dgvHistorial.Columns[
                    "Temperatura"
                ] != null
            )
            {
                dgvHistorial.Columns[
                    "Temperatura"
                ].HeaderText =
                    "Temperatura (°C)";
            }

            if (
                dgvHistorial.Columns[
                    "Humedad"
                ] != null
            )
            {
                dgvHistorial.Columns[
                    "Humedad"
                ].HeaderText =
                    "Humedad (%)";
            }

            if (
                dgvHistorial.Columns[
                    "Ruido"
                ] != null
            )
            {
                dgvHistorial.Columns[
                    "Ruido"
                ].HeaderText =
                    "Ruido (dB)";
            }

            if (
                dgvHistorial.Columns[
                    "NivelRuido"
                ] != null
            )
            {
                dgvHistorial.Columns[
                    "NivelRuido"
                ].HeaderText =
                    "Nivel de ruido";
            }

            if (
                dgvHistorial.Columns[
                    "CO2"
                ] != null
            )
            {
                dgvHistorial.Columns[
                    "CO2"
                ].HeaderText =
                    "CO₂ (ppm)";
            }

            if (
                dgvHistorial.Columns[
                    "EstadoAire"
                ] != null
            )
            {
                dgvHistorial.Columns[
                    "EstadoAire"
                ].HeaderText =
                    "Estado del aire";
            }

            if (
                dgvHistorial.Columns[
                    "FechaRegistro"
                ] != null
            )
            {
                dgvHistorial.Columns[
                    "FechaRegistro"
                ].HeaderText =
                    "Fecha y hora";

                dgvHistorial.Columns[
                    "FechaRegistro"
                ].DefaultCellStyle.Format =
                    "dd/MM/yyyy HH:mm:ss";
            }
        }

        private List<RegistroHistorial> ObtenerRegistros()
        {
            object origen =
                medicionBusiness
                    .ListarMediciones();

            List<RegistroHistorial> registros =
                new List<RegistroHistorial>();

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

        private RegistroHistorial CrearRegistroDesdeDataRow(
            DataRow fila
        )
        {
            return new RegistroHistorial
            {
                IdMedicion =
                    ConvertirEntero(
                        ObtenerValorDataRow(
                            fila,
                            "IdMedicion"
                        )
                    ),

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

        private RegistroHistorial CrearRegistroDesdeObjeto(
            object elemento
        )
        {
            Type tipo =
                elemento.GetType();

            return new RegistroHistorial
            {
                IdMedicion =
                    ConvertirEntero(
                        ObtenerPropiedad(
                            tipo,
                            elemento,
                            "IdMedicion"
                        )
                    ),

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

        private class RegistroHistorial
        {
            public int IdMedicion { get; set; }

            public decimal Temperatura { get; set; }

            public decimal Humedad { get; set; }

            public int RuidoValor { get; set; }

            public string NivelRuido { get; set; } = "";

            public int AireValor { get; set; }

            public string EstadoAire { get; set; } = "";

            public DateTime FechaRegistro { get; set; }
        }
    }
}

