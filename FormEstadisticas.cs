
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
    public partial class FormEstadisticas : Form
    {
        private readonly MedicionBusiness medicionBusiness;

        private DateTimePicker dtpFechaInicio;
        private DateTimePicker dtpFechaFin;
        private ComboBox cmbVariable;
        private Button btnGenerar;
        private Button btnLimpiar;
        private Button btnVolver;

        private Label lblMinimoValor;
        private Label lblPromedioValor;
        private Label lblMaximoValor;
        private Label lblCantidadRegistros;
        private Label lblMensaje;

        private Panel panelGrafica;

        private List<PuntoGrafica> puntosGrafica =
            new List<PuntoGrafica>();

        private string unidadActual = "";
        private string variableActual = "";

        public FormEstadisticas()
        {
            InitializeComponent();

            medicionBusiness = new MedicionBusiness();

            ConfigurarFormulario();
            CrearInterfaz();
        }

        private void ConfigurarFormulario()
        {
            Text = "Estadísticas ambientales";

            StartPosition =
                FormStartPosition.CenterScreen;

            Size = new Size(1200, 760);

            MinimumSize =
                new Size(1100, 700);

            BackColor =
                Color.FromArgb(242, 242, 242);
        }

        private void CrearInterfaz()
        {
            Controls.Clear();

            // ================= ENCABEZADO =================
            Panel panelSuperior = new Panel
            {
                Dock = DockStyle.Top,
                Height = 115,

                BackColor =
                    Color.FromArgb(80, 134, 187)
            };

            Label lblTitulo = new Label
            {
                Text = "ESTADÍSTICAS AMBIENTALES",

                Font = new Font(
                    "Segoe UI",
                    22,
                    FontStyle.Bold
                ),

                ForeColor = Color.White,
                AutoSize = true,

                Location =
                    new Point(35, 22)
            };

            Label lblSubtitulo = new Label
            {
                Text =
                    "Consulta de valores mínimos, promedios y máximos por fecha",

                Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Regular
                ),

                ForeColor = Color.WhiteSmoke,
                AutoSize = true,

                Location =
                    new Point(38, 68)
            };

            panelSuperior.Controls.Add(lblTitulo);
            panelSuperior.Controls.Add(lblSubtitulo);

            Controls.Add(panelSuperior);

            // ================= FILTROS =================
            Panel panelFiltros = new Panel
            {
                Left = 25,
                Top = 135,
                Width = 1135,
                Height = 100,

                BackColor = Color.White,

                BorderStyle =
                    BorderStyle.FixedSingle
            };

            Label lblFechaInicio = CrearEtiqueta(
                "Fecha inicial",
                20,
                15
            );

            dtpFechaInicio = new DateTimePicker
            {
                Left = 20,
                Top = 42,
                Width = 190,

                Format =
                    DateTimePickerFormat.Short,

                Font = new Font(
                    "Segoe UI",
                    10
                ),

                Value =
                    DateTime.Today.AddDays(-7)
            };

            Label lblFechaFin = CrearEtiqueta(
                "Fecha final",
                235,
                15
            );

            dtpFechaFin = new DateTimePicker
            {
                Left = 235,
                Top = 42,
                Width = 190,

                Format =
                    DateTimePickerFormat.Short,

                Font = new Font(
                    "Segoe UI",
                    10
                ),

                Value =
                    DateTime.Today
            };

            Label lblVariable = CrearEtiqueta(
                "Variable ambiental",
                450,
                15
            );

            cmbVariable = new ComboBox
            {
                Left = 450,
                Top = 42,
                Width = 210,

                DropDownStyle =
                    ComboBoxStyle.DropDownList,

                Font = new Font(
                    "Segoe UI",
                    10
                )
            };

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

            btnGenerar = CrearBoton(
                "GENERAR ESTADÍSTICAS",
                690,
                32,
                190,
                Color.FromArgb(80, 134, 187)
            );

            btnLimpiar = CrearBoton(
                "LIMPIAR",
                895,
                32,
                100,
                Color.FromArgb(99, 177, 174)
            );

            btnVolver = CrearBoton(
                "VOLVER",
                1010,
                32,
                100,
                Color.FromArgb(120, 102, 173)
            );

            btnGenerar.Click +=
                BtnGenerar_Click;

            btnLimpiar.Click +=
                BtnLimpiar_Click;

            btnVolver.Click +=
                BtnVolver_Click;

            panelFiltros.Controls.Add(lblFechaInicio);
            panelFiltros.Controls.Add(dtpFechaInicio);

            panelFiltros.Controls.Add(lblFechaFin);
            panelFiltros.Controls.Add(dtpFechaFin);

            panelFiltros.Controls.Add(lblVariable);
            panelFiltros.Controls.Add(cmbVariable);

            panelFiltros.Controls.Add(btnGenerar);
            panelFiltros.Controls.Add(btnLimpiar);
            panelFiltros.Controls.Add(btnVolver);

            Controls.Add(panelFiltros);

            // ================= TARJETAS =================
            Panel panelTarjetas = new Panel
            {
                Left = 25,
                Top = 255,
                Width = 1135,
                Height = 115,

                BackColor =
                    Color.Transparent
            };

            Panel tarjetaMinimo = CrearTarjeta(
                "VALOR MÍNIMO",
                Color.FromArgb(232, 245, 253),
                0
            );

            lblMinimoValor =
                (Label)tarjetaMinimo.Tag;

            Panel tarjetaPromedio = CrearTarjeta(
                "VALOR PROMEDIO",
                Color.FromArgb(232, 245, 233),
                1
            );

            lblPromedioValor =
                (Label)tarjetaPromedio.Tag;

            Panel tarjetaMaximo = CrearTarjeta(
                "VALOR MÁXIMO",
                Color.FromArgb(255, 235, 238),
                2
            );

            lblMaximoValor =
                (Label)tarjetaMaximo.Tag;

            Panel tarjetaCantidad = CrearTarjeta(
                "REGISTROS ANALIZADOS",
                Color.FromArgb(243, 229, 245),
                3
            );

            lblCantidadRegistros =
                (Label)tarjetaCantidad.Tag;

            panelTarjetas.Controls.Add(tarjetaMinimo);
            panelTarjetas.Controls.Add(tarjetaPromedio);
            panelTarjetas.Controls.Add(tarjetaMaximo);
            panelTarjetas.Controls.Add(tarjetaCantidad);

            Controls.Add(panelTarjetas);

            // ================= GRÁFICA =================
            Panel contenedorGrafica = new Panel
            {
                Left = 25,
                Top = 390,
                Width = 1135,
                Height = 300,

                BackColor = Color.White,

                BorderStyle =
                    BorderStyle.FixedSingle
            };

            Label lblGraficaTitulo = new Label
            {
                Text = "Gráfica de mediciones",

                Font = new Font(
                    "Segoe UI",
                    12,
                    FontStyle.Regular
                ),

                ForeColor = Color.Black,
                AutoSize = true,

                Location =
                    new Point(15, 12)
            };

            panelGrafica = new Panel
            {
                Left = 20,
                Top = 45,
                Width = 1090,
                Height = 220,

                BackColor =
                    Color.FromArgb(250, 250, 250)
            };

            panelGrafica.Paint +=
                PanelGrafica_Paint;

            lblMensaje = new Label
            {
                Text =
                    "Seleccione las fechas y presione Generar estadísticas.",

                Left = 20,
                Top = 270,
                Width = 1090,
                Height = 25,

                Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Regular
                ),

                ForeColor =
                    Color.FromArgb(80, 80, 80),

                TextAlign =
                    ContentAlignment.MiddleCenter
            };

            contenedorGrafica.Controls.Add(
                lblGraficaTitulo
            );

            contenedorGrafica.Controls.Add(
                panelGrafica
            );

            contenedorGrafica.Controls.Add(
                lblMensaje
            );

            Controls.Add(contenedorGrafica);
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

                ForeColor = Color.Black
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
            Button boton = new Button
            {
                Text = texto,
                Left = izquierda,
                Top = arriba,
                Width = ancho,
                Height = 40,

                BackColor = color,
                ForeColor = Color.White,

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

        private Panel CrearTarjeta(
            string titulo,
            Color fondo,
            int posicion
        )
        {
            int ancho = 265;
            int margen = 25;

            Panel tarjeta = new Panel
            {
                Width = ancho,
                Height = 100,

                Left =
                    posicion * (ancho + margen),

                Top = 5,

                BackColor = fondo,

                BorderStyle =
                    BorderStyle.FixedSingle
            };

            Label lblTitulo = new Label
            {
                Text = titulo,
                Left = 15,
                Top = 15,

                AutoSize = true,

                Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Regular
                ),

                ForeColor = Color.Black
            };

            Label lblValor = new Label
            {
                Text = "--",
                Left = 15,
                Top = 43,

                AutoSize = true,

                Font = new Font(
                    "Segoe UI",
                    20,
                    FontStyle.Regular
                ),

                ForeColor = Color.Black
            };

            tarjeta.Controls.Add(lblTitulo);
            tarjeta.Controls.Add(lblValor);

            tarjeta.Tag = lblValor;

            return tarjeta;
        }

        private void BtnGenerar_Click(
            object? sender,
            EventArgs e
        )
        {
            GenerarEstadisticas();
        }

        private void BtnLimpiar_Click(
            object? sender,
            EventArgs e
        )
        {
            LimpiarResultados();
        }

        private void BtnVolver_Click(
            object? sender,
            EventArgs e
        )
        {
            Close();
        }

        private void GenerarEstadisticas()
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

                List<RegistroEstadistico> registros =
                    ObtenerRegistros();

                List<RegistroEstadistico> filtrados =
                    registros
                        .Where(r =>
                            r.FechaRegistro >= fechaInicio &&
                            r.FechaRegistro <= fechaFin
                        )
                        .OrderBy(r =>
                            r.FechaRegistro
                        )
                        .ToList();

                if (filtrados.Count == 0)
                {
                    LimpiarResultados();

                    lblMensaje.Text =
                        "No existen mediciones dentro del rango de fechas seleccionado.";

                    return;
                }

                variableActual =
                    cmbVariable.SelectedItem?.ToString()
                    ?? "Temperatura";

                puntosGrafica =
                    CrearPuntosGrafica(
                        filtrados,
                        variableActual
                    );

                if (puntosGrafica.Count == 0)
                {
                    LimpiarResultados();

                    lblMensaje.Text =
                        "No se encontraron datos válidos para la variable seleccionada.";

                    return;
                }

                double minimo =
                    puntosGrafica.Min(p => p.Valor);

                double promedio =
                    puntosGrafica.Average(p => p.Valor);

                double maximo =
                    puntosGrafica.Max(p => p.Valor);

                lblMinimoValor.Text =
                    $"{minimo:F2} {unidadActual}";

                lblPromedioValor.Text =
                    $"{promedio:F2} {unidadActual}";

                lblMaximoValor.Text =
                    $"{maximo:F2} {unidadActual}";

                lblCantidadRegistros.Text =
                    puntosGrafica.Count.ToString();

                lblMensaje.Text =
                    $"{variableActual}: datos obtenidos desde " +
                    $"{fechaInicio:dd/MM/yyyy} hasta " +
                    $"{dtpFechaFin.Value.Date:dd/MM/yyyy}.";

                panelGrafica.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron generar las estadísticas.\n\n" +
                    ex.Message,

                    "Error",

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private List<PuntoGrafica> CrearPuntosGrafica(
            List<RegistroEstadistico> registros,
            string variable
        )
        {
            List<PuntoGrafica> puntos =
                new List<PuntoGrafica>();

            foreach (
                RegistroEstadistico registro
                in registros
            )
            {
                double valor;

                switch (variable)
                {
                    case "Temperatura":
                        valor = registro.Temperatura;
                        unidadActual = "°C";
                        break;

                    case "Humedad":
                        valor = registro.Humedad;
                        unidadActual = "%";
                        break;

                    case "Ruido":
                        valor = registro.RuidoValor;
                        unidadActual = "dB";
                        break;

                    case "CO₂":
                        valor = registro.AireValor;
                        unidadActual = "ppm";
                        break;

                    default:
                        continue;
                }

                puntos.Add(
                    new PuntoGrafica
                    {
                        Fecha = registro.FechaRegistro,
                        Valor = valor
                    }
                );
            }

            return puntos;
        }

        private List<RegistroEstadistico> ObtenerRegistros()
        {
            object origen =
                medicionBusiness.ListarMediciones();

            List<RegistroEstadistico> registros =
                new List<RegistroEstadistico>();

            if (origen is DataTable tabla)
            {
                foreach (DataRow fila in tabla.Rows)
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
                foreach (object? elemento in coleccion)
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

        private RegistroEstadistico CrearRegistroDesdeDataRow(
            DataRow fila
        )
        {
            return new RegistroEstadistico
            {
                Temperatura =
                    ConvertirDouble(
                        fila["Temperatura"]
                    ),

                Humedad =
                    ConvertirDouble(
                        fila["Humedad"]
                    ),

                RuidoValor =
                    ConvertirDouble(
                        fila["RuidoValor"]
                    ),

                AireValor =
                    ConvertirDouble(
                        fila["AireValor"]
                    ),

                FechaRegistro =
                    ConvertirFecha(
                        fila["FechaRegistro"]
                    )
            };
        }

        private RegistroEstadistico CrearRegistroDesdeObjeto(
            object elemento
        )
        {
            Type tipo =
                elemento.GetType();

            return new RegistroEstadistico
            {
                Temperatura =
                    ObtenerDouble(
                        tipo,
                        elemento,
                        "Temperatura"
                    ),

                Humedad =
                    ObtenerDouble(
                        tipo,
                        elemento,
                        "Humedad"
                    ),

                RuidoValor =
                    ObtenerDouble(
                        tipo,
                        elemento,
                        "RuidoValor"
                    ),

                AireValor =
                    ObtenerDouble(
                        tipo,
                        elemento,
                        "AireValor"
                    ),

                FechaRegistro =
                    ObtenerFecha(
                        tipo,
                        elemento,
                        "FechaRegistro"
                    )
            };
        }

        private double ObtenerDouble(
            Type tipo,
            object elemento,
            string propiedad
        )
        {
            PropertyInfo? informacion =
                tipo.GetProperty(propiedad);

            object? valor =
                informacion?.GetValue(elemento);

            return ConvertirDouble(valor);
        }

        private DateTime ObtenerFecha(
            Type tipo,
            object elemento,
            string propiedad
        )
        {
            PropertyInfo? informacion =
                tipo.GetProperty(propiedad);

            object? valor =
                informacion?.GetValue(elemento);

            return ConvertirFecha(valor);
        }

        private double ConvertirDouble(
            object? valor
        )
        {
            if (valor == null ||
                valor == DBNull.Value)
            {
                return 0;
            }

            return Convert.ToDouble(
                valor,
                CultureInfo.InvariantCulture
            );
        }

        private DateTime ConvertirFecha(
            object? valor
        )
        {
            if (valor == null ||
                valor == DBNull.Value)
            {
                return DateTime.MinValue;
            }

            return Convert.ToDateTime(
                valor,
                CultureInfo.InvariantCulture
            );
        }

        private void LimpiarResultados()
        {
            lblMinimoValor.Text = "--";
            lblPromedioValor.Text = "--";
            lblMaximoValor.Text = "--";
            lblCantidadRegistros.Text = "0";

            puntosGrafica.Clear();

            variableActual = "";
            unidadActual = "";

            lblMensaje.Text =
                "Seleccione las fechas y presione Generar estadísticas.";

            panelGrafica.Invalidate();
        }

        private void PanelGrafica_Paint(
            object? sender,
            PaintEventArgs e
        )
        {
            Graphics g = e.Graphics;

            g.SmoothingMode =
                System.Drawing.Drawing2D
                    .SmoothingMode.AntiAlias;

            int margenIzquierdo = 65;
            int margenDerecho = 25;
            int margenSuperior = 25;
            int margenInferior = 45;

            int anchoGrafica =
                panelGrafica.Width -
                margenIzquierdo -
                margenDerecho;

            int altoGrafica =
                panelGrafica.Height -
                margenSuperior -
                margenInferior;

            using Pen lapizEjes =
                new Pen(Color.Gray, 1);

            g.DrawLine(
                lapizEjes,
                margenIzquierdo,
                margenSuperior,
                margenIzquierdo,
                margenSuperior + altoGrafica
            );

            g.DrawLine(
                lapizEjes,
                margenIzquierdo,
                margenSuperior + altoGrafica,
                margenIzquierdo + anchoGrafica,
                margenSuperior + altoGrafica
            );

            if (puntosGrafica.Count == 0)
            {
                using Font fuenteMensaje =
                    new Font(
                        "Segoe UI",
                        11,
                        FontStyle.Regular
                    );

                g.DrawString(
                    "No hay datos para mostrar",
                    fuenteMensaje,
                    Brushes.Gray,
                    new PointF(
                        panelGrafica.Width / 2f - 90,
                        panelGrafica.Height / 2f - 10
                    )
                );

                return;
            }

            double minimo =
                puntosGrafica.Min(p => p.Valor);

            double maximo =
                puntosGrafica.Max(p => p.Valor);

            if (Math.Abs(maximo - minimo) < 0.0001)
            {
                maximo += 1;
                minimo -= 1;
            }

            // Líneas horizontales y valores del eje Y
            using Font fuenteEjes =
                new Font(
                    "Segoe UI",
                    8,
                    FontStyle.Regular
                );

            for (int i = 0; i <= 5; i++)
            {
                float y =
                    margenSuperior +
                    altoGrafica -
                    (i * altoGrafica / 5f);

                double valorEje =
                    minimo +
                    (maximo - minimo) *
                    i / 5.0;

                using Pen lapizGuia =
                    new Pen(
                        Color.FromArgb(
                            225,
                            225,
                            225
                        ),
                        1
                    );

                g.DrawLine(
                    lapizGuia,
                    margenIzquierdo,
                    y,
                    margenIzquierdo + anchoGrafica,
                    y
                );

                g.DrawString(
                    valorEje.ToString("F1"),
                    fuenteEjes,
                    Brushes.Black,
                    5,
                    y - 8
                );
            }

            PointF[] puntos =
                new PointF[puntosGrafica.Count];

            for (
                int i = 0;
                i < puntosGrafica.Count;
                i++
            )
            {
                float x;

                if (puntosGrafica.Count == 1)
                {
                    x =
                        margenIzquierdo +
                        anchoGrafica / 2f;
                }
                else
                {
                    x =
                        margenIzquierdo +
                        i *
                        anchoGrafica /
                        (puntosGrafica.Count - 1f);
                }

                float porcentaje =
                    (float)(
                        (
                            puntosGrafica[i].Valor -
                            minimo
                        )
                        /
                        (
                            maximo -
                            minimo
                        )
                    );

                float y =
                    margenSuperior +
                    altoGrafica -
                    porcentaje *
                    altoGrafica;

                puntos[i] =
                    new PointF(x, y);
            }

            using Pen lapizLinea =
                new Pen(
                    Color.FromArgb(80, 134, 187),
                    2
                );

            if (puntos.Length > 1)
            {
                g.DrawLines(
                    lapizLinea,
                    puntos
                );
            }

            foreach (PointF punto in puntos)
            {
                g.FillEllipse(
                    Brushes.SteelBlue,
                    punto.X - 3,
                    punto.Y - 3,
                    6,
                    6
                );
            }

            string fechaInicial =
                puntosGrafica.First()
                    .Fecha
                    .ToString("dd/MM HH:mm");

            string fechaFinal =
                puntosGrafica.Last()
                    .Fecha
                    .ToString("dd/MM HH:mm");

            g.DrawString(
                fechaInicial,
                fuenteEjes,
                Brushes.Black,
                margenIzquierdo,
                margenSuperior +
                altoGrafica +
                10
            );

            SizeF tamanoFinal =
                g.MeasureString(
                    fechaFinal,
                    fuenteEjes
                );

            g.DrawString(
                fechaFinal,
                fuenteEjes,
                Brushes.Black,

                margenIzquierdo +
                anchoGrafica -
                tamanoFinal.Width,

                margenSuperior +
                altoGrafica +
                10
            );

            using Font fuenteTitulo =
                new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Regular
                );

            g.DrawString(
                $"{variableActual} ({unidadActual})",
                fuenteTitulo,
                Brushes.Black,
                margenIzquierdo + 10,
                3
            );
        }

        private class RegistroEstadistico
        {
            public double Temperatura { get; set; }
            public double Humedad { get; set; }
            public double RuidoValor { get; set; }
            public double AireValor { get; set; }
            public DateTime FechaRegistro { get; set; }
        }

        private class PuntoGrafica
        {
            public DateTime Fecha { get; set; }
            public double Valor { get; set; }
        }
    }
}

