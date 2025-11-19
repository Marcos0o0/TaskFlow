using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TaskFlow.User_Controls
{
    public partial class UcProyects : UserControl
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["TaskFlowDB"].ConnectionString;

        public UcProyects()
        {
            InitializeComponent();
            ConfigurarFlowLayout();
            CargarProyectos();
        }

        private void ConfigurarFlowLayout()
        {
            // Configurar el FlowLayoutPanel para 2 columnas con scroll
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.WrapContents = true;
            flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutPanel1.Padding = new Padding(20);

            // Si el FlowLayoutPanel no está anclado correctamente
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnCrearProyecto_Click(object sender, EventArgs e)
        {
            try
            {
                FormProyecto form = new FormProyecto();
                if (form.ShowDialog() == DialogResult.OK)
                {
                    CargarProyectos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarProyectos()
        {
            flowLayoutPanel1.Controls.Clear();

            // ✅ VALIDACIÓN: Verificar que haya usuario autenticado
            if (!UserSession.IsLoggedIn)
            {
                MessageBox.Show("No hay sesión activa. Por favor, inicia sesión nuevamente.",
                    "Error de Sesión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // ✅ MODIFICADO: Agregado filtro WHERE p.IdUsuario = @idUsuario
                    string query = @"
                        SELECT 
                            p.IdProyecto,
                            p.Nombre,
                            p.Color,
                            p.FechaCreacion,
                            COUNT(t.IdTarea) as TotalTareas,
                            SUM(CASE WHEN t.Completada = 1 THEN 1 ELSE 0 END) as TareasCompletadas
                        FROM Proyectos p
                        LEFT JOIN Tareas t ON p.IdProyecto = t.IdProyecto
                        WHERE p.Activo = 1 AND p.IdUsuario = @idUsuario
                        GROUP BY p.IdProyecto, p.Nombre, p.Color, p.FechaCreacion
                        ORDER BY p.FechaCreacion DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // ✅ AGREGADO: Parámetro del usuario autenticado
                        cmd.Parameters.AddWithValue("@idUsuario", UserSession.IdUsuario);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            bool hayProyectos = false;

                            while (reader.Read())
                            {
                                hayProyectos = true;

                                int idProyecto = Convert.ToInt32(reader["IdProyecto"]);
                                string nombre = reader["Nombre"].ToString();
                                string colorHex = reader["Color"].ToString();
                                int totalTareas = Convert.ToInt32(reader["TotalTareas"]);
                                int completadas = reader["TareasCompletadas"] != DBNull.Value ?
                                    Convert.ToInt32(reader["TareasCompletadas"]) : 0;
                                int pendientes = totalTareas - completadas;
                                int progreso = totalTareas > 0 ? (int)((completadas / (double)totalTareas) * 100) : 0;

                                Color colorBarra = ObtenerColorDesdeHex(colorHex);
                                Color colorFondo = AclararColor(colorBarra, 0.85f);

                                var tarjeta = CrearTarjetaProyecto(
                                    idProyecto,
                                    nombre,
                                    totalTareas,
                                    completadas,
                                    pendientes,
                                    progreso,
                                    colorBarra,
                                    colorFondo
                                );

                                flowLayoutPanel1.Controls.Add(tarjeta);
                            }

                            if (!hayProyectos)
                            {
                                MostrarMensajeVacio();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar proyectos: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarMensajeVacio()
        {
            Label lblMensaje = new Label
            {
                Text = "No hay proyectos aún\nHaz clic en '+ Nuevo Proyecto' para crear uno",
                Font = new Font("Segoe UI", 14F, FontStyle.Regular),
                ForeColor = Color.FromArgb(156, 163, 175),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Width = flowLayoutPanel1.Width - 40,
                Height = 100,
                Dock = DockStyle.Top
            };

            flowLayoutPanel1.Controls.Add(lblMensaje);
        }

        private Panel CrearTarjetaProyecto(int idProyecto, string nombre, int totalTareas,
                                           int completadas, int pendientes, int progreso,
                                           Color colorBarra, Color colorFondo)
        {
            Panel tarjeta = new Panel
            {
                Width = 450,
                Height = 140,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 20, 20),
                Cursor = Cursors.Hand,
                Tag = idProyecto
            };

            tarjeta.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, tarjeta.ClientRectangle,
                    Color.FromArgb(229, 231, 235), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(229, 231, 235), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(229, 231, 235), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(229, 231, 235), 1, ButtonBorderStyle.Solid);
            };

            Panel iconoPanel = new Panel
            {
                Width = 50,
                Height = 50,
                BackColor = colorFondo,
                Location = new Point(20, 20)
            };
            iconoPanel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (Pen pen = new Pen(colorBarra, 2))
                {
                    e.Graphics.DrawRectangle(pen, 12, 18, 26, 18);
                    e.Graphics.DrawLine(pen, 12, 18, 12, 15);
                    e.Graphics.DrawLine(pen, 12, 15, 20, 15);
                    e.Graphics.DrawLine(pen, 20, 15, 22, 18);
                }
            };

            Label lblNombre = new Label
            {
                Text = nombre,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39),
                Location = new Point(85, 20),
                AutoSize = true,
                MaximumSize = new Size(280, 0)
            };

            Label lblTareas = new Label
            {
                Text = $"{totalTareas} tareas",
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(107, 114, 128),
                Location = new Point(85, 45),
                AutoSize = true
            };

            Button btnEditar = new Button
            {
                Width = 30,
                Height = 30,
                Location = new Point(370, 20),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
                Text = "✏️",
                Font = new Font("Segoe UI", 10F),
                Tag = idProyecto
            };
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnEditar.Click += BtnEditar_Click;

            Button btnEliminar = new Button
            {
                Width = 30,
                Height = 30,
                Location = new Point(405, 20),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
                Text = "🗑️",
                Font = new Font("Segoe UI", 10F),
                Tag = idProyecto
            };
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226);
            btnEliminar.Click += BtnEliminar_Click;

            Label lblProgreso = new Label
            {
                Text = "Progreso",
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(107, 114, 128),
                Location = new Point(20, 80),
                AutoSize = true
            };

            Label lblPorcentaje = new Label
            {
                Text = $"{progreso}%",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39),
                Location = new Point(405, 80),
                AutoSize = true
            };

            Panel barraFondo = new Panel
            {
                Width = 410,
                Height = 8,
                BackColor = Color.FromArgb(229, 231, 235),
                Location = new Point(20, 105)
            };

            Panel barraProgreso = new Panel
            {
                Width = (int)(410 * progreso / 100.0),
                Height = 8,
                BackColor = colorBarra,
                Location = new Point(0, 0)
            };
            barraFondo.Controls.Add(barraProgreso);

            Label lblCompletadas = new Label
            {
                Text = $"{completadas} completadas",
                Font = new Font("Segoe UI", 8F, FontStyle.Regular),
                ForeColor = Color.FromArgb(107, 114, 128),
                Location = new Point(20, 118),
                AutoSize = true
            };

            Label lblPendientes = new Label
            {
                Text = $"{pendientes} pendientes",
                Font = new Font("Segoe UI", 8F, FontStyle.Regular),
                ForeColor = Color.FromArgb(107, 114, 128),
                Location = new Point(345, 118),
                AutoSize = true
            };

            tarjeta.Controls.Add(iconoPanel);
            tarjeta.Controls.Add(lblNombre);
            tarjeta.Controls.Add(lblTareas);
            tarjeta.Controls.Add(btnEditar);
            tarjeta.Controls.Add(btnEliminar);
            tarjeta.Controls.Add(lblProgreso);
            tarjeta.Controls.Add(lblPorcentaje);
            tarjeta.Controls.Add(barraFondo);
            tarjeta.Controls.Add(lblCompletadas);
            tarjeta.Controls.Add(lblPendientes);

            tarjeta.MouseEnter += (s, e) => { tarjeta.BackColor = Color.FromArgb(249, 250, 251); };
            tarjeta.MouseLeave += (s, e) => { tarjeta.BackColor = Color.White; };

            return tarjeta;
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            int idProyecto = (int)btn.Tag;

            FormProyecto form = new FormProyecto(idProyecto);
            if (form.ShowDialog() == DialogResult.OK)
            {
                CargarProyectos();
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            int idProyecto = (int)btn.Tag;

            DialogResult result = MessageBox.Show(
                "¿Estás seguro de que deseas eliminar este proyecto?",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                EliminarProyecto(idProyecto);
            }
        }

        private void EliminarProyecto(int idProyecto)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // ✅ SEGURIDAD ADICIONAL: Verificar que el proyecto pertenece al usuario
                    string queryVerificar = "SELECT COUNT(*) FROM Proyectos WHERE IdProyecto = @IdProyecto AND IdUsuario = @IdUsuario";
                    using (SqlCommand cmdVerificar = new SqlCommand(queryVerificar, conn))
                    {
                        cmdVerificar.Parameters.AddWithValue("@IdProyecto", idProyecto);
                        cmdVerificar.Parameters.AddWithValue("@IdUsuario", UserSession.IdUsuario);

                        int count = (int)cmdVerificar.ExecuteScalar();
                        if (count == 0)
                        {
                            MessageBox.Show("No tienes permisos para eliminar este proyecto.",
                                "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Proceder con la eliminación
                    string query = "UPDATE Proyectos SET Activo = 0 WHERE IdProyecto = @IdProyecto";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdProyecto", idProyecto);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Proyecto eliminado exitosamente", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarProyectos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar proyecto: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Color ObtenerColorDesdeHex(string hex)
        {
            try
            {
                hex = hex.Replace("#", "");
                int r = Convert.ToInt32(hex.Substring(0, 2), 16);
                int g = Convert.ToInt32(hex.Substring(2, 2), 16);
                int b = Convert.ToInt32(hex.Substring(4, 2), 16);
                return Color.FromArgb(r, g, b);
            }
            catch
            {
                return Color.FromArgb(59, 130, 246);
            }
        }

        private Color AclararColor(Color color, float factor)
        {
            int r = (int)(color.R + (255 - color.R) * factor);
            int g = (int)(color.G + (255 - color.G) * factor);
            int b = (int)(color.B + (255 - color.B) * factor);
            return Color.FromArgb(r, g, b);
        }
    }
}