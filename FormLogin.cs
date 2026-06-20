
using System;
using System.Drawing;
using System.Windows.Forms;
using BusinessLogic;

namespace ProyectoIntegradorPao3
{
    public partial class FormLogin : Form
    {
        private readonly UsuarioBusiness usuarioBusiness;

        private TextBox txtUsuario;
        private TextBox txtContrasena;
        private Button btnIngresar;
        private Button btnSalir;
        private Label lblMensaje;

        public FormLogin()
        {
            InitializeComponent();

            usuarioBusiness = new UsuarioBusiness();

            ConfigurarFormulario();
            CrearControles();
        }

        private void ConfigurarFormulario()
        {
            Text = "Inicio de sesión";

            Width = 500;
            Height = 520;

            StartPosition =
                FormStartPosition.CenterScreen;

            FormBorderStyle =
                FormBorderStyle.FixedSingle;

            MaximizeBox = false;

            BackColor = Color.FromArgb(
                235,
                242,
                250
            );
        }

        private void CrearControles()
        {
            Panel panelSuperior = new Panel
            {
                Dock = DockStyle.Top,
                Height = 120,

                BackColor = Color.FromArgb(
                    46,
                    125,
                    50
                )
            };

            Label lblTitulo = new Label
            {
                Text = "MONITOREO AMBIENTAL",
                ForeColor = Color.White,

                Font = new Font(
                    "Segoe UI",
                    18,
                    FontStyle.Bold
                ),

                AutoSize = true,
                Left = 95,
                Top = 35
            };

            Label lblSubtitulo = new Label
            {
                Text = "Inicio de sesión",
                ForeColor = Color.WhiteSmoke,

                Font = new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Bold
                ),

                AutoSize = true,
                Left = 180,
                Top = 75
            };

            panelSuperior.Controls.Add(lblTitulo);
            panelSuperior.Controls.Add(lblSubtitulo);

            Label lblUsuario = new Label
            {
                Text = "Usuario",
                Left = 80,
                Top = 165,
                Width = 320,

                Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold
                )
            };

            txtUsuario = new TextBox
            {
                Left = 80,
                Top = 195,
                Width = 320,
                Height = 35,

                Font = new Font(
                    "Segoe UI",
                    11
                )
            };

            Label lblContrasena = new Label
            {
                Text = "Contraseña",
                Left = 80,
                Top = 250,
                Width = 320,

                Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold
                )
            };

            txtContrasena = new TextBox
            {
                Left = 80,
                Top = 280,
                Width = 320,
                Height = 35,

                Font = new Font(
                    "Segoe UI",
                    11
                ),

                UseSystemPasswordChar = true
            };

            btnIngresar = new Button
            {
                Text = "INGRESAR",
                Left = 80,
                Top = 345,
                Width = 200,
                Height = 45,

                BackColor = Color.FromArgb(
                    56,
                    142,
                    60
                ),

                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,

                Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold
                ),

                Cursor = Cursors.Hand
            };

            btnIngresar.FlatAppearance.BorderSize = 0;

            btnSalir = new Button
            {
                Text = "SALIR",
                Left = 295,
                Top = 345,
                Width = 105,
                Height = 45,

                BackColor = Color.FromArgb(
                    220,
                    53,
                    69
                ),

                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,

                Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold
                ),

                Cursor = Cursors.Hand
            };

            btnSalir.FlatAppearance.BorderSize = 0;

            lblMensaje = new Label
            {
                Text = "",
                Left = 80,
                Top = 410,
                Width = 320,
                Height = 35,
                ForeColor = Color.Red,

                Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold
                ),

                TextAlign =
                    ContentAlignment.MiddleCenter
            };

            btnIngresar.Click +=
                BtnIngresar_Click;

            btnSalir.Click +=
                BtnSalir_Click;

            txtContrasena.KeyDown +=
                TxtContrasena_KeyDown;

            Controls.Add(panelSuperior);
            Controls.Add(lblUsuario);
            Controls.Add(txtUsuario);
            Controls.Add(lblContrasena);
            Controls.Add(txtContrasena);
            Controls.Add(btnIngresar);
            Controls.Add(btnSalir);
            Controls.Add(lblMensaje);

            AcceptButton = btnIngresar;
        }

        private void BtnIngresar_Click(
            object? sender,
            EventArgs e
        )
        {
            IniciarSesion();
        }

        private void TxtContrasena_KeyDown(
            object? sender,
            KeyEventArgs e
        )
        {
            if (e.KeyCode == Keys.Enter)
            {
                IniciarSesion();

                e.SuppressKeyPress = true;
            }
        }

        private void IniciarSesion()
        {
            try
            {
                bool accesoCorrecto =
                    usuarioBusiness.IniciarSesion(
                        txtUsuario.Text,
                        txtContrasena.Text
                    );

                if (accesoCorrecto)
                {
                    lblMensaje.ForeColor =
                        Color.Green;

                    lblMensaje.Text =
                        "Acceso correcto";

                    Hide();

                    using FormMenu menuPrincipal =
                        new FormMenu();

                    menuPrincipal.ShowDialog();

                    Close();
                }
                else
                {
                    lblMensaje.ForeColor =
                        Color.Red;

                    lblMensaje.Text =
                        "Usuario o contraseña incorrectos.";

                    txtContrasena.Clear();
                    txtContrasena.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void BtnSalir_Click(
            object? sender,
            EventArgs e
        )
        {
            Application.Exit();
        }
    }
}
