using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace TaskFlow
{
    public partial class FormNuevaTarea : Form
    {
        private string connectionString;

        // Controles del formulario
        private TextBox txtTitulo;
        private TextBox txtDescripcion;
        private ComboBox cmbProyecto;
        private ComboBox cmbPrioridad;
        private DateTimePicker dtpFechaLimite;
        private Button btnGuardar;
        private Button btnCancelar;

        public FormNuevaTarea(string connString)
        {
            connectionString = connString;
            InitializeComponent();
            InicializarControles();
            CargarProyectos();
        }

        private void InicializarControles()
        {
            // Configuración del formulario
            this.Size = new Size(520, 500);
            this.Text = "Nueva Tarea";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            // Label y TextBox para Título
            Label lblTitulo = new Label
            {
                Text = "Título:",
                Location = new Point(30, 30),
                Size = new Size(440, 20),
                Font = new Font("Segoe UI Semibold", 9F),
                ForeColor = Color.FromArgb(51, 65, 85)
            };
            this.Controls.Add(lblTitulo);

            txtTitulo = new TextBox
            {
                Location = new Point(30, 55),
                Size = new Size(440, 30),
                Font = new Font("Segoe UI", 10F)
            };
            this.Controls.Add(txtTitulo);

            // Label y TextBox para Descripción
            Label lblDescripcion = new Label
            {
                Text = "Descripción:",
                Location = new Point(30, 100),
                Size = new Size(440, 20),
                Font = new Font("Segoe UI Semibold", 9F),
                ForeColor = Color.FromArgb(51, 65, 85)
            };
            this.Controls.Add(lblDescripcion);

            txtDescripcion = new TextBox
            {
                Location = new Point(30, 125),
                Size = new Size(440, 70),
                Font = new Font("Segoe UI", 10F),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            this.Controls.Add(txtDescripcion);

            // Label y ComboBox para Proyecto
            Label lblProyecto = new Label
            {
                Text = "Proyecto:",
                Location = new Point(30, 210),
                Size = new Size(200, 20),
                Font = new Font("Segoe UI Semibold", 9F),
                ForeColor = Color.FromArgb(51, 65, 85)
            };
            this.Controls.Add(lblProyecto);

            cmbProyecto = new ComboBox
            {
                Location = new Point(30, 235),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 10F),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            this.Controls.Add(cmbProyecto);

            // Label y ComboBox para Prioridad
            Label lblPrioridad = new Label
            {
                Text = "Prioridad:",
                Location = new Point(270, 210),
                Size = new Size(200, 20),
                Font = new Font("Segoe UI Semibold", 9F),
                ForeColor = Color.FromArgb(51, 65, 85)
            };
            this.Controls.Add(lblPrioridad);

            cmbPrioridad = new ComboBox
            {
                Location = new Point(270, 235),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 10F),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbPrioridad.Items.AddRange(new object[] { "Alta", "Media", "Baja" });
            cmbPrioridad.SelectedIndex = 1; // Media por defecto
            this.Controls.Add(cmbPrioridad);

            // Label y DateTimePicker para Fecha Límite
            Label lblFecha = new Label
            {
                Text = "Fecha Límite:",
                Location = new Point(30, 280),
                Size = new Size(440, 20),
                Font = new Font("Segoe UI Semibold", 9F),
                ForeColor = Color.FromArgb(51, 65, 85)
            };
            this.Controls.Add(lblFecha);

            dtpFechaLimite = new DateTimePicker
            {
                Location = new Point(30, 305),
                Size = new Size(440, 30),
                Font = new Font("Segoe UI", 10F),
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today
            };
            this.Controls.Add(dtpFechaLimite);

            // Botón Cancelar
            btnCancelar = new Button
            {
                Text = "Cancelar",
                Location = new Point(270, 370),
                Size = new Size(100, 40),
                Font = new Font("Segoe UI", 10F),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = Color.FromArgb(51, 65, 85),
                Cursor = Cursors.Hand
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += BtnCancelar_Click;
            this.Controls.Add(btnCancelar);

            // Botón Guardar
            btnGuardar = new Button
            {
                Text = "Guardar",
                Location = new Point(380, 370),
                Size = new Size(100, 40),
                Font = new Font("Segoe UI", 10F),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(59, 130, 246),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;
            this.Controls.Add(btnGuardar);
        }

        private void CargarProyectos()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT IdProyecto, Nombre FROM Proyectos WHERE Activo = 1 ORDER BY Nombre";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    cmbProyecto.DisplayMember = "Nombre";
                    cmbProyecto.ValueMember = "IdProyecto";
                    cmbProyecto.DataSource = dt;

                    if (cmbProyecto.Items.Count > 0)
                        cmbProyecto.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar proyectos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                MessageBox.Show("El título es obligatorio", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitulo.Focus();
                return;
            }

            if (cmbProyecto.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar un proyecto", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbProyecto.Focus();
                return;
            }

            // Guardar en la base de datos
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        INSERT INTO Tareas (Titulo, Descripcion, IdProyecto, Prioridad, FechaLimite, Completada)
                        VALUES (@Titulo, @Descripcion, @IdProyecto, @Prioridad, @FechaLimite, 0)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Titulo", txtTitulo.Text.Trim());
                    cmd.Parameters.AddWithValue("@Descripcion", txtDescripcion.Text.Trim());
                    cmd.Parameters.AddWithValue("@IdProyecto", cmbProyecto.SelectedValue);
                    cmd.Parameters.AddWithValue("@Prioridad", cmbPrioridad.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@FechaLimite", dtpFechaLimite.Value.Date);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Tarea creada exitosamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar la tarea: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}