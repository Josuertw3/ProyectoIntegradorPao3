
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace ProyectoIntegradorPao3
{
    public partial class FormSimulacion : Form
    {
        private ComboBox cmbVariable;

        private Label lblValorInicial;
        private Label lblValorExterior;
        private Label lblConstante;
        private Label lblFuente;
        private Label lblPaso;
        private Label lblTiempo;

        private TextBox txtValorInicial;
        private TextBox txtValorExterior;
        private TextBox txtConstante;
        private TextBox txtFuente;
        private TextBox txtPaso;
        private TextBox txtTiempo;

        private Button btnSimular;
        private Button btnLimpiar;
        private Button btnVolver;

        private Label lblModelo;
        private Label lblUnidad;

        private Label lblResultadoInicial;
        private Label lblResultadoMinimo;
        private Label lblResultadoPromedio;
        private Label lblResultadoMaximo;
        private Label lblResultadoFinal;

        private Panel panelGrafica;

        private readonly List<PuntoSimulacion> puntos =
            new List<PuntoSimulacion>();

        private readonly Color azulPrincipal =
            Color.FromArgb(80, 134, 187);

        private readonly Color fondoGeneral =
            Color.FromArgb(242, 242, 242);

        private string unidadActual = "";
        private string variableActual = "";

        public FormSimulacion()
        {
            InitializeComponent();

            ConfigurarFormulario();
            CrearInterfaz();
            ActualizarCamposVariable();
        }

        private void ConfigurarFormulario()
        {
            Text = "Simulación matemática";

            StartPosition =
                FormStartPosition.CenterScreen;

            Size =
                new Size(1200, 780);

            MinimumSize =
                new Size(1100, 720);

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
                Text = "SIMULACIÓN MATEMÁTICA",

                Font = new Font(
                    "Segoe UI",
                    22,
                    FontStyle.Bold
                ),

                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(35, 22)
            };

            Label lblSubtitulo = new Label
            {
                Text =
                    "Modelado de temperatura, humedad, CO₂ y ruido",

                Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Regular
                ),

                ForeColor = Color.WhiteSmoke,
                AutoSize = true,
                Location = new Point(38, 68)
            };

            panelSuperior.Controls.Add(lblTitulo);
            panelSuperior.Controls.Add(lblSubtitulo);

            Controls.Add(panelSuperior);

            // ================= ENTRADA DE DATOS =================
            Panel panelDatos = new Panel
            {
                Left = 25,
                Top = 135,
                Width = 440,
                Height = 485,

                BackColor = Color.White,

                BorderStyle =
                    BorderStyle.FixedSingle
            };

            Label lblSeccion = new Label
            {
                Text = "Datos de la simulación",

                Font = new Font(
                    "Segoe UI",
                    13,
                    FontStyle.Regular
                ),

                AutoSize = true,
                Location = new Point(20, 18)
            };

            Label lblVariable = CrearEtiqueta(
                "Variable ambiental",
                20,
                60
            );

            cmbVariable = new ComboBox
            {
                Left = 20,
                Top = 85,
                Width = 390,

                DropDownStyle =
                    ComboBoxStyle.DropDownList,

                Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Regular
                )
            };

            cmbVariable.Items.Add("Temperatura");
            cmbVariable.Items.Add("Humedad");
            cmbVariable.Items.Add("CO₂");
            cmbVariable.Items.Add("Ruido");

            cmbVariable.SelectedIndex = 0;

            cmbVariable.SelectedIndexChanged +=
                CmbVariable_SelectedIndexChanged;

            lblModelo = new Label
            {
                Text = "",

                Left = 20,
                Top = 125,
                Width = 390,
                Height = 35,

                Font = new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Regular
                ),

                ForeColor =
                    Color.FromArgb(60, 60, 60),

                TextAlign =
                    ContentAlignment.MiddleCenter,

                BorderStyle =
                    BorderStyle.FixedSingle
            };

            lblValorInicial = CrearEtiqueta(
                "Valor inicial",
                20,
                175
            );

            txtValorInicial = CrearCajaTexto(
                220,
                170
            );

            lblValorExterior = CrearEtiqueta(
                "Valor exterior",
                20,
                220
            );

            txtValorExterior = CrearCajaTexto(
                220,
                215
            );

            lblConstante = CrearEtiqueta(
                "Constante",
                20,
                265
            );

            txtConstante = CrearCajaTexto(
                220,
                260
            );

            lblFuente = CrearEtiqueta(
                "Fuente interna",
                20,
                310
            );

            txtFuente = CrearCajaTexto(
                220,
                305
            );

            lblTiempo = CrearEtiqueta(
                "Tiempo total",
                20,
                355
            );

            txtTiempo = CrearCajaTexto(
                220,
                350
            );

            lblPaso = CrearEtiqueta(
                "Paso de tiempo",
                20,
                400
            );

            txtPaso = CrearCajaTexto(
                220,
                395
            );

            lblUnidad = new Label
            {
                Text = "",

                Left = 20,
                Top = 440,
                Width = 390,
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

            panelDatos.Controls.Add(lblSeccion);
            panelDatos.Controls.Add(lblVariable);
            panelDatos.Controls.Add(cmbVariable);
            panelDatos.Controls.Add(lblModelo);

            panelDatos.Controls.Add(lblValorInicial);
            panelDatos.Controls.Add(txtValorInicial);

            panelDatos.Controls.Add(lblValorExterior);
            panelDatos.Controls.Add(txtValorExterior);

            panelDatos.Controls.Add(lblConstante);
            panelDatos.Controls.Add(txtConstante);

            panelDatos.Controls.Add(lblFuente);
            panelDatos.Controls.Add(txtFuente);

            panelDatos.Controls.Add(lblTiempo);
            panelDatos.Controls.Add(txtTiempo);

            panelDatos.Controls.Add(lblPaso);
            panelDatos.Controls.Add(txtPaso);

            panelDatos.Controls.Add(lblUnidad);

            Controls.Add(panelDatos);

            // ================= RESULTADOS =================
            Panel panelResultados = new Panel
            {
                Left = 485,
                Top = 135,
                Width = 675,
                Height = 150,

                BackColor = Color.White,

                BorderStyle =
                    BorderStyle.FixedSingle
            };

            Label lblResultados = new Label
            {
                Text = "Resultados de la simulación",

                Font = new Font(
                    "Segoe UI",
                    13,
                    FontStyle.Regular
                ),

                AutoSize = true,
                Location = new Point(20, 15)
            };

            Panel tarjetaInicial = CrearTarjeta(
                "Inicial",
                15,
                Color.FromArgb(232, 245, 253)
            );

            lblResultadoInicial =
                (Label)tarjetaInicial.Tag;

            Panel tarjetaMinimo = CrearTarjeta(
                "Mínimo",
                145,
                Color.FromArgb(232, 245, 233)
            );

            lblResultadoMinimo =
                (Label)tarjetaMinimo.Tag;

            Panel tarjetaPromedio = CrearTarjeta(
                "Promedio",
                275,
                Color.FromArgb(255, 248, 225)
            );

            lblResultadoPromedio =
                (Label)tarjetaPromedio.Tag;

            Panel tarjetaMaximo = CrearTarjeta(
                "Máximo",
                405,
                Color.FromArgb(255, 235, 238)
            );

            lblResultadoMaximo =
                (Label)tarjetaMaximo.Tag;

            Panel tarjetaFinal = CrearTarjeta(
                "Final",
                535,
                Color.FromArgb(243, 229, 245)
            );

            lblResultadoFinal =
                (Label)tarjetaFinal.Tag;

            panelResultados.Controls.Add(lblResultados);
            panelResultados.Controls.Add(tarjetaInicial);
            panelResultados.Controls.Add(tarjetaMinimo);
            panelResultados.Controls.Add(tarjetaPromedio);
            panelResultados.Controls.Add(tarjetaMaximo);
            panelResultados.Controls.Add(tarjetaFinal);

            Controls.Add(panelResultados);

            // ================= GRÁFICA =================
            Panel contenedorGrafica = new Panel
            {
                Left = 485,
                Top = 305,
                Width = 675,
                Height = 315,

                BackColor = Color.White,

                BorderStyle =
                    BorderStyle.FixedSingle
            };

            Label lblGrafica = new Label
            {
                Text = "Gráfica de simulación",

                Font = new Font(
                    "Segoe UI",
                    12,
                    FontStyle.Regular
                ),

                AutoSize = true,
                Location = new Point(15, 12)
            };

            panelGrafica = new Panel
            {
                Left = 15,
                Top = 45,
                Width = 643,
                Height = 250,

                BackColor =
                    Color.FromArgb(250, 250, 250)
            };

            panelGrafica.Paint +=
                PanelGrafica_Paint;

            contenedorGrafica.Controls.Add(lblGrafica);
            contenedorGrafica.Controls.Add(panelGrafica);

            Controls.Add(contenedorGrafica);

            // ================= BOTONES =================
            Panel panelBotones = new Panel
            {
                Left = 25,
                Top = 640,
                Width = 1135,
                Height = 70,
                BackColor = Color.Transparent
            };

            btnSimular = CrearBoton(
                "Simular",
                0,
                azulPrincipal
            );

            btnLimpiar = CrearBoton(
                "Limpiar",
                170,
                Color.FromArgb(99, 177, 174)
            );

            btnVolver = CrearBoton(
                "Volver",
                340,
                Color.FromArgb(214, 122, 122)
            );

            btnSimular.Click +=
                BtnSimular_Click;

            btnLimpiar.Click +=
                BtnLimpiar_Click;

            btnVolver.Click +=
                BtnVolver_Click;

            panelBotones.Controls.Add(btnSimular);
            panelBotones.Controls.Add(btnLimpiar);
            panelBotones.Controls.Add(btnVolver);

            Controls.Add(panelBotones);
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
                Width = 180,
                Height = 25,

                Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Regular
                )
            };
        }

        private TextBox CrearCajaTexto(
            int izquierda,
            int arriba
        )
        {
            return new TextBox
            {
                Left = izquierda,
                Top = arriba,
                Width = 190,

                Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Regular
                )
            };
        }

        private Button CrearBoton(
            string texto,
            int izquierda,
            Color color
        )
        {
            Button boton = new Button
            {
                Text = texto,
                Left = izquierda,
                Top = 10,
                Width = 150,
                Height = 45,

                BackColor = color,
                ForeColor = Color.White,

                FlatStyle =
                    FlatStyle.Flat,

                Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Regular
                ),

                Cursor = Cursors.Hand
            };

            boton.FlatAppearance.BorderSize = 0;

            return boton;
        }

        private Panel CrearTarjeta(
            string titulo,
            int izquierda,
            Color fondo
        )
        {
            Panel tarjeta = new Panel
            {
                Left = izquierda,
                Top = 50,
                Width = 115,
                Height = 80,

                BackColor = fondo,

                BorderStyle =
                    BorderStyle.FixedSingle
            };

            Label lblTituloTarjeta = new Label
            {
                Text = titulo,
                Left = 10,
                Top = 10,

                AutoSize = true,

                Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Regular
                )
            };

            Label lblValor = new Label
            {
                Text = "--",
                Left = 10,
                Top = 38,
                Width = 95,
                Height = 28,

                Font = new Font(
                    "Segoe UI",
                    12,
                    FontStyle.Regular
                ),

                TextAlign =
                    ContentAlignment.MiddleLeft
            };

            tarjeta.Controls.Add(lblTituloTarjeta);
            tarjeta.Controls.Add(lblValor);

            tarjeta.Tag = lblValor;

            return tarjeta;
        }

        private void CmbVariable_SelectedIndexChanged(
            object? sender,
            EventArgs e
        )
        {
            ActualizarCamposVariable();
            LimpiarResultados();
        }

        private void ActualizarCamposVariable()
        {
            variableActual =
                cmbVariable.SelectedItem?.ToString()
                ?? "Temperatura";

            switch (variableActual)
            {
                case "Temperatura":
                    lblModelo.Text =
                        "dT/dt = -k(T - Text) + Q";

                    lblValorInicial.Text =
                        "Temperatura inicial (°C)";

                    lblValorExterior.Text =
                        "Temperatura exterior (°C)";

                    lblConstante.Text =
                        "Constante k";

                    lblFuente.Text =
                        "Fuente interna Q";

                    unidadActual = "°C";

                    txtValorInicial.Text = "24";
                    txtValorExterior.Text = "20";
                    txtConstante.Text = "0.10";
                    txtFuente.Text = "0.50";
                    break;

                case "Humedad":
                    lblModelo.Text =
                        "dH/dt = -a(H - Hext) + S";

                    lblValorInicial.Text =
                        "Humedad inicial (%)";

                    lblValorExterior.Text =
                        "Humedad exterior (%)";

                    lblConstante.Text =
                        "Constante a";

                    lblFuente.Text =
                        "Fuente interna S";

                    unidadActual = "%";

                    txtValorInicial.Text = "60";
                    txtValorExterior.Text = "55";
                    txtConstante.Text = "0.08";
                    txtFuente.Text = "0.20";
                    break;

                case "CO₂":
                    lblModelo.Text =
                        "dC/dt = G - λ(C - Cext)";

                    lblValorInicial.Text =
                        "CO₂ inicial (ppm)";

                    lblValorExterior.Text =
                        "CO₂ exterior (ppm)";

                    lblConstante.Text =
                        "Constante λ";

                    lblFuente.Text =
                        "Generación G";

                    unidadActual = "ppm";

                    txtValorInicial.Text = "700";
                    txtValorExterior.Text = "420";
                    txtConstante.Text = "0.05";
                    txtFuente.Text = "15";
                    break;

                case "Ruido":
                    lblModelo.Text =
                        "dR/dt = I - bR";

                    lblValorInicial.Text =
                        "Ruido inicial (dB)";

                    lblValorExterior.Text =
                        "No se utiliza";

                    lblConstante.Text =
                        "Constante b";

                    lblFuente.Text =
                        "Fuente sonora I";

                    unidadActual = "dB";

                    txtValorInicial.Text = "45";
                    txtValorExterior.Text = "0";
                    txtConstante.Text = "0.10";
                    txtFuente.Text = "5";
                    break;
            }

            txtTiempo.Text = "60";
            txtPaso.Text = "1";

            lblTiempo.Text =
                "Tiempo total";

            lblPaso.Text =
                "Paso de tiempo";

            lblUnidad.Text =
                $"Resultado expresado en {unidadActual}";
        }

        private void BtnSimular_Click(
            object? sender,
            EventArgs e
        )
        {
            Simular();
        }

        private void BtnLimpiar_Click(
            object? sender,
            EventArgs e
        )
        {
            ActualizarCamposVariable();
            LimpiarResultados();
        }

        private void BtnVolver_Click(
            object? sender,
            EventArgs e
        )
        {
            Close();
        }

        private void Simular()
        {
            if (!LeerNumero(
                    txtValorInicial.Text,
                    out double valorInicial
                )
                ||
                !LeerNumero(
                    txtValorExterior.Text,
                    out double valorExterior
                )
                ||
                !LeerNumero(
                    txtConstante.Text,
                    out double constante
                )
                ||
                !LeerNumero(
                    txtFuente.Text,
                    out double fuente
                )
                ||
                !LeerNumero(
                    txtTiempo.Text,
                    out double tiempoTotal
                )
                ||
                !LeerNumero(
                    txtPaso.Text,
                    out double paso
                ))
            {
                MessageBox.Show(
                    "Ingrese únicamente valores numéricos válidos.",
                    "Datos incorrectos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (tiempoTotal <= 0 || paso <= 0)
            {
                MessageBox.Show(
                    "El tiempo y el paso deben ser mayores que cero.",
                    "Datos incorrectos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (constante < 0)
            {
                MessageBox.Show(
                    "La constante del modelo no puede ser negativa.",
                    "Dato incorrecto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            int cantidadPasos =
                (int)Math.Ceiling(
                    tiempoTotal / paso
                );

            if (cantidadPasos > 10000)
            {
                MessageBox.Show(
                    "La cantidad de pasos es demasiado grande. Aumente el paso de tiempo.",
                    "Simulación demasiado extensa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            puntos.Clear();

            double valorActual =
                valorInicial;

            double tiempoActual = 0;

            puntos.Add(
                new PuntoSimulacion
                {
                    Tiempo = tiempoActual,
                    Valor = valorActual
                }
            );

            for (int i = 0; i < cantidadPasos; i++)
            {
                double derivada =
                    CalcularDerivada(
                        valorActual,
                        valorExterior,
                        constante,
                        fuente
                    );

                valorActual =
                    valorActual +
                    paso * derivada;

                tiempoActual += paso;

                if (variableActual == "Humedad")
                {
                    valorActual =
                        Math.Clamp(
                            valorActual,
                            0,
                            100
                        );
                }

                if (variableActual == "Ruido")
                {
                    valorActual =
                        Math.Clamp(
                            valorActual,
                            0,
                            130
                        );
                }

                if (variableActual == "CO₂")
                {
                    valorActual =
                        Math.Max(
                            0,
                            valorActual
                        );
                }

                puntos.Add(
                    new PuntoSimulacion
                    {
                        Tiempo = tiempoActual,
                        Valor = valorActual
                    }
                );
            }

            double minimo =
                puntos.Min(p => p.Valor);

            double promedio =
                puntos.Average(p => p.Valor);

            double maximo =
                puntos.Max(p => p.Valor);

            double valorFinal =
                puntos.Last().Valor;

            lblResultadoInicial.Text =
                $"{valorInicial:F2} {unidadActual}";

            lblResultadoMinimo.Text =
                $"{minimo:F2} {unidadActual}";

            lblResultadoPromedio.Text =
                $"{promedio:F2} {unidadActual}";

            lblResultadoMaximo.Text =
                $"{maximo:F2} {unidadActual}";

            lblResultadoFinal.Text =
                $"{valorFinal:F2} {unidadActual}";

            panelGrafica.Invalidate();
        }

        private double CalcularDerivada(
            double valorActual,
            double valorExterior,
            double constante,
            double fuente
        )
        {
            switch (variableActual)
            {
                case "Temperatura":
                    return
                        -constante *
                        (
                            valorActual -
                            valorExterior
                        )
                        +
                        fuente;

                case "Humedad":
                    return
                        -constante *
                        (
                            valorActual -
                            valorExterior
                        )
                        +
                        fuente;

                case "CO₂":
                    return
                        fuente
                        -
                        constante *
                        (
                            valorActual -
                            valorExterior
                        );

                case "Ruido":
                    return
                        fuente
                        -
                        constante *
                        valorActual;

                default:
                    return 0;
            }
        }

        private bool LeerNumero(
            string texto,
            out double valor
        )
        {
            texto =
                texto.Trim()
                    .Replace(',', '.');

            return double.TryParse(
                texto,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out valor
            );
        }

        private void LimpiarResultados()
        {
            puntos.Clear();

            lblResultadoInicial.Text = "--";
            lblResultadoMinimo.Text = "--";
            lblResultadoPromedio.Text = "--";
            lblResultadoMaximo.Text = "--";
            lblResultadoFinal.Text = "--";

            panelGrafica?.Invalidate();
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

            if (puntos.Count == 0)
            {
                using Font fuente =
                    new Font(
                        "Segoe UI",
                        10,
                        FontStyle.Regular
                    );

                g.DrawString(
                    "No hay una simulación para mostrar",
                    fuente,
                    Brushes.Gray,
                    new PointF(
                        190,
                        110
                    )
                );

                return;
            }

            double minimo =
                puntos.Min(p => p.Valor);

            double maximo =
                puntos.Max(p => p.Valor);

            double tiempoMaximo =
                puntos.Max(p => p.Tiempo);

            if (Math.Abs(maximo - minimo) < 0.0001)
            {
                minimo -= 1;
                maximo += 1;
            }

            if (tiempoMaximo <= 0)
            {
                tiempoMaximo = 1;
            }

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
                    i * altoGrafica / 5f;

                double valorEje =
                    minimo +
                    (
                        maximo -
                        minimo
                    )
                    *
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

            PointF[] puntosDibujo =
                new PointF[puntos.Count];

            for (int i = 0; i < puntos.Count; i++)
            {
                float x =
                    margenIzquierdo +
                    (float)(
                        puntos[i].Tiempo /
                        tiempoMaximo
                    )
                    *
                    anchoGrafica;

                float porcentaje =
                    (float)(
                        (
                            puntos[i].Valor -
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

                puntosDibujo[i] =
                    new PointF(x, y);
            }

            using Pen lapizLinea =
                new Pen(
                    azulPrincipal,
                    2
                );

            if (puntosDibujo.Length > 1)
            {
                g.DrawLines(
                    lapizLinea,
                    puntosDibujo
                );
            }

            foreach (PointF punto in puntosDibujo)
            {
                g.FillEllipse(
                    Brushes.SteelBlue,
                    punto.X - 2,
                    punto.Y - 2,
                    4,
                    4
                );
            }

            g.DrawString(
                $"Tiempo: 0",
                fuenteEjes,
                Brushes.Black,
                margenIzquierdo,
                margenSuperior +
                altoGrafica +
                10
            );

            string textoFinal =
                $"Tiempo: {tiempoMaximo:F1}";

            SizeF tamano =
                g.MeasureString(
                    textoFinal,
                    fuenteEjes
                );

            g.DrawString(
                textoFinal,
                fuenteEjes,
                Brushes.Black,

                margenIzquierdo +
                anchoGrafica -
                tamano.Width,

                margenSuperior +
                altoGrafica +
                10
            );

            g.DrawString(
                $"{variableActual} ({unidadActual})",
                fuenteEjes,
                Brushes.Black,
                margenIzquierdo + 10,
                4
            );
        }

        private class PuntoSimulacion
        {
            public double Tiempo { get; set; }

            public double Valor { get; set; }
        }
    }
}
