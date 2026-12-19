
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Globalization;

namespace WindowsFormsApp5
{
    public partial class Form1 : Form
    {
        TextBox txtEstudiante, txtCodigo;
        TextBox txtTitulo, txtDias;

        DateTimePicker dtpPrestamo, dtpDevolucion;

        Label lblLimite, lblResultado, lblAcumulado;

        Button btnPrestar, btnDevolver, btnSalir;

        ErrorProvider errorProvider;

        const decimal MORA_DIARIA = 25m;

        decimal moraAcumulada = 0m;
        bool prestamoActivo = false;

        DateTime fechaLimite;
        DateTime fechaPrestamo;

        public Form1()
        {
            InitializeComponent();
            CrearInterfaz();
        }

        private T Crear<T>(string nombre, string texto,
            int x, int y, int ancho, int alto)
            where T : Control, new()
        {
            T control = new T();

            control.Name = nombre;
            control.Text = texto;
            control.Location = new Point(x, y);
            control.Size = new Size(ancho, alto);

            this.Controls.Add(control);

            return control;
        }

        private void CrearInterfaz()
        {
            this.Name = "frmPrestamos";
            this.Text = "Biblioteca - Prestamos";
            this.ClientSize = new Size(850, 330);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10);

            Crear<Label>("lblEstudiante", "Estudiante:",
                20, 30, 110, 25);

            txtEstudiante = Crear<TextBox>(
                "txtEstudiante", "",
                135, 30, 290, 25);

            Crear<Label>("lblCodigo", "Codigo:",
                460, 30, 75, 25);

            txtCodigo = Crear<TextBox>(
                "txtCodigo", "",
                540, 30, 160, 25);

            Crear<Label>("lblTitulo", "Titulo:",
                20, 75, 110, 25);

            txtTitulo = Crear<TextBox>(
                "txtTitulo", "",
                135, 75, 290, 25);

            Crear<Label>("lblFecha", "Fecha:",
                460, 75, 75, 25);

            dtpPrestamo = Crear<DateTimePicker>(
                "dtpPrestamo", "",
                540, 75, 160, 25);

            dtpPrestamo.Format =
                DateTimePickerFormat.Custom;

            dtpPrestamo.CustomFormat = "dd/MM/yyyy";

            Crear<Label>("lblDias", "Dias:",
                720, 75, 45, 25);

            txtDias = Crear<TextBox>(
                "txtDias", "",
                765, 75, 55, 25);

            lblLimite = Crear<Label>(
                "lblLimite", "Fecha limite: --",
                20, 125, 450, 30);

            lblLimite.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);

            Crear<Label>("lblDevolucion", "Devuelto el:",
                20, 175, 110, 25);

            dtpDevolucion = Crear<DateTimePicker>(
                "dtpDevolucion", "",
                135, 175, 160, 25);

            dtpDevolucion.Format =
                DateTimePickerFormat.Custom;

            dtpDevolucion.CustomFormat = "dd/MM/yyyy";

            lblResultado = Crear<Label>(
                "lblResultado",
                "Retraso: 0 dias | Mora: RD$ 0.00",
                325, 175, 500, 30);

            lblResultado.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);

            lblAcumulado = Crear<Label>(
                "lblAcumulado",
                "Mora acumulada: RD$ 0.00",
                20, 220, 500, 30);

            lblAcumulado.ForeColor = Color.DarkGreen;

            btnPrestar = Crear<Button>(
                "btnPrestar", "Prestar",
                20, 270, 150, 40);

            btnDevolver = Crear<Button>(
                "btnDevolver", "Devolver",
                185, 270, 150, 40);

            btnSalir = Crear<Button>(
                "btnSalir", "Salir",
                670, 270, 150, 40);

            errorProvider = new ErrorProvider(this);

            errorProvider.BlinkStyle =
                ErrorBlinkStyle.NeverBlink;

            btnPrestar.Click += (s, e) => Prestar();

            btnDevolver.Click += (s, e) => Devolver();

            btnSalir.Click += (s, e) => this.Close();

            this.FormClosing += ConfirmarSalida;

            dtpPrestamo.Value = DateTime.Today;
            dtpDevolucion.Value = DateTime.Today;
        }

        private bool ValidarDatos()
        {
            errorProvider.Clear();

            bool valido = true;
            int dias;

            if (string.IsNullOrWhiteSpace(txtEstudiante.Text)
                || !Regex.IsMatch(
                    txtEstudiante.Text.Trim(),
                    @"^[\p{L} ]+$"))
            {
                errorProvider.SetError(
                    txtEstudiante,
                    "Ingrese un nombre valido.");

                valido = false;
            }

            if (!Regex.IsMatch(
                txtCodigo.Text.Trim(), @"^[0-9]{4}$"))
            {
                errorProvider.SetError(
                    txtCodigo,
                    "El codigo debe tener 4 digitos.");

                valido = false;
            }

            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                errorProvider.SetError(
                    txtTitulo,
                    "Ingrese el titulo del libro.");

                valido = false;
            }

            if (!int.TryParse(txtDias.Text, out dias)
                || dias < 1 || dias > 15)
            {
                errorProvider.SetError(
                    txtDias,
                    "Ingrese un entero entre 1 y 15.");

                valido = false;
            }

            if (!valido)
            {
                MessageBox.Show(
                    "Hay campos invalidos. Verifique los datos.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            return valido;
        }

        private void Prestar()
        {
            if (prestamoActivo)
            {
                MessageBox.Show(
                    "Ya existe un prestamo activo.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!ValidarDatos())
                return;

            int dias = int.Parse(txtDias.Text);

            fechaPrestamo = dtpPrestamo.Value.Date;

            fechaLimite = fechaPrestamo.AddDays(dias);

            lblLimite.Text = "Fecha limite: "
                + fechaLimite.ToString("dd/MM/yyyy");

            lblResultado.Text =
                "Retraso: 0 dias | Mora: RD$ 0.00";

            prestamoActivo = true;

            BloquearCampos(true);
        }

        private void Devolver()
        {
            errorProvider.Clear();

            if (!prestamoActivo)
            {
                MessageBox.Show(
                    "No existe un prestamo registrado.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DateTime devolucion =
                dtpDevolucion.Value.Date;

            if (devolucion < fechaPrestamo)
            {
                errorProvider.SetError(
                    dtpDevolucion,
                    "La devolucion no puede ser anterior al prestamo.");

                MessageBox.Show(
                    "La fecha de devolucion es invalida.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            int retraso = Math.Max(
                0, (devolucion - fechaLimite).Days);

            decimal mora = retraso * MORA_DIARIA;

            if (retraso > 0)
            {
                MessageBox.Show(
                    "El libro presenta " + retraso
                    + " dias de retraso.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            DialogResult respuesta = MessageBox.Show(
                "Desea confirmar la devolucion?",
                "Confirmar devolucion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            moraAcumulada += mora;

            lblResultado.Text =
                "Retraso: " + retraso
                + " dias | Mora: RD$ "
                + FormatoMoneda(mora);

            lblAcumulado.Text =
                "Mora acumulada: RD$ "
                + FormatoMoneda(moraAcumulada);

            MessageBox.Show(
                "Dias de retraso: " + retraso
                + "\nMora a pagar: RD$ "
                + FormatoMoneda(mora),
                "Devolucion registrada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            prestamoActivo = false;

            BloquearCampos(false);
        }

        private void BloquearCampos(bool bloquear)
        {
            txtEstudiante.Enabled = !bloquear;
            txtCodigo.Enabled = !bloquear;
            txtTitulo.Enabled = !bloquear;
            txtDias.Enabled = !bloquear;
            dtpPrestamo.Enabled = !bloquear;
            btnPrestar.Enabled = !bloquear;
        }

        private string FormatoMoneda(decimal valor)
        {
            return valor.ToString(
                "0.00", CultureInfo.InvariantCulture);
        }

        private void ConfirmarSalida(
            object sender, FormClosingEventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "Esta seguro de que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
