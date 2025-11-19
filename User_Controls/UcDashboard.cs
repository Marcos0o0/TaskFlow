using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TaskFlow.User_Controls
{
    public partial class UcDashboard : UserControl
    {
        public UcDashboard()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            CargarDatosDashboard();
        }

        private void CargarDatosDashboard()
        {
            CargarTareasPendientes();
            CargarTareasProximas();
            CargarProgresoProyectos();
        }

        private void CargarTareasPendientes()
        {
            panelTareasHoy.Controls.Clear();
            panelTareasHoy.SuspendLayout(); // Mejora el rendimiento

            var tareas = new[]
            {
                new { Titulo = "Completar laboratorio 3", Proyecto = "Programación I", Prioridad = "Alta" },
                new { Titulo = "Diseño UI del cliente", Proyecto = "Trabajo Freelance", Prioridad = "Alta" },
                new { Titulo = "Comprar despensa", Proyecto = "Tareas Domésticas", Prioridad = "Media" }
            };

            foreach (var tarea in tareas)
            {
                panelTareasHoy.Controls.Add(CrearTareaPendiente(
                    tarea.Titulo,
                    tarea.Proyecto,
                    tarea.Prioridad
                ));
            }

            panelTareasHoy.ResumeLayout();
        }

        private void CargarTareasProximas()
        {
            panelProximasVencer.Controls.Clear();
            panelProximasVencer.SuspendLayout();

            var tareas = new[]
            {
                new { Titulo = "Completar laboratorio 3", Fecha = "2024-11-12" },
                new { Titulo = "Diseño UI del cliente", Fecha = "2024-11-15" },
                new { Titulo = "Comprar despensa", Fecha = "2024-11-11" }
            };

            foreach (var tarea in tareas)
            {
                panelProximasVencer.Controls.Add(CrearTareaProxima(
                    tarea.Titulo,
                    tarea.Fecha
                ));
            }

            panelProximasVencer.ResumeLayout();
        }

        private void CargarProgresoProyectos()
        {
            panelProgresoPorProyecto.Controls.Clear();
            panelProgresoPorProyecto.SuspendLayout();

            var proyectos = new[]
            {
                new { Nombre = "Programación I", Completadas = 8, Total = 12, Color = Color.FromArgb(59, 130, 246) },
                new { Nombre = "Trabajo Freelance", Completadas = 3, Total = 8, Color = Color.FromArgb(16, 185, 129) },
                new { Nombre = "Tareas Domésticas", Completadas = 5, Total = 5, Color = Color.FromArgb(245, 158, 11) },
                new { Nombre = "Gimnasio", Completadas = 2, Total = 4, Color = Color.FromArgb(239, 68, 68) }
            };

            foreach (var proyecto in proyectos)
            {
                panelProgresoPorProyecto.Controls.Add(CrearBarraProgreso(
                    proyecto.Nombre,
                    proyecto.Completadas,
                    proyecto.Total,
                    proyecto.Color
                ));
            }

            panelProgresoPorProyecto.ResumeLayout();
        }

        private Panel CrearTareaPendiente(string titulo, string proyecto, string prioridad)
        {
            // Calcula el ancho disponible
            int anchoDisponible = panelTareasHoy.ClientSize.Width - 40;

            Panel panelTarea = new Panel
            {
                Width = anchoDisponible,
                Height = 70,
                BackColor = Color.White,
                Margin = new Padding(5),
                Padding = new Padding(10)
            };

            // Círculo
            Panel circulo = new Panel
            {
                Width = 18,
                Height = 18,
                Location = new Point(10, 26),
                BackColor = Color.FromArgb(209, 213, 219)
            };
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, 18, 18);
            circulo.Region = new Region(path);

            // Título
            Label lblTitulo = new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(40, 15),
                AutoSize = true,
                MaximumSize = new Size(anchoDisponible - 150, 0)
            };

            // Proyecto
            Label lblProyecto = new Label
            {
                Text = proyecto,
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.Gray,
                Location = new Point(40, 36),
                AutoSize = true
            };

            // Prioridad
            Label lblPrioridad = new Label
            {
                Text = prioridad,
                Font = new Font("Segoe UI", 7, FontStyle.Bold),
                AutoSize = true,
                Padding = new Padding(8, 4, 8, 4),
                Anchor = AnchorStyles.Right | AnchorStyles.Top
            };

            switch (prioridad)
            {
                case "Alta":
                    lblPrioridad.BackColor = Color.FromArgb(254, 226, 226);
                    lblPrioridad.ForeColor = Color.FromArgb(220, 38, 38);
                    break;
                case "Media":
                    lblPrioridad.BackColor = Color.FromArgb(254, 243, 199);
                    lblPrioridad.ForeColor = Color.FromArgb(217, 119, 6);
                    break;
                case "Baja":
                    lblPrioridad.BackColor = Color.FromArgb(220, 252, 231);
                    lblPrioridad.ForeColor = Color.FromArgb(22, 163, 74);
                    break;
            }

            lblPrioridad.Location = new Point(anchoDisponible - lblPrioridad.Width - 20, 23);

            panelTarea.Controls.AddRange(new Control[] { circulo, lblTitulo, lblProyecto, lblPrioridad });

            // Hover effect
            panelTarea.MouseEnter += (s, e) => panelTarea.BackColor = Color.FromArgb(249, 250, 251);
            panelTarea.MouseLeave += (s, e) => panelTarea.BackColor = Color.White;
            panelTarea.Cursor = Cursors.Hand;

            return panelTarea;
        }

        private Panel CrearTareaProxima(string titulo, string fecha)
        {
            int anchoDisponible = panelProximasVencer.ClientSize.Width - 40;

            Panel panelTarea = new Panel
            {
                Width = anchoDisponible,
                Height = 60,
                BackColor = Color.White,
                Margin = new Padding(5),
                Padding = new Padding(10)
            };

            // Ícono
            Label lblIcono = new Label
            {
                Text = "📅",
                Font = new Font("Segoe UI", 12),
                Location = new Point(10, 18),
                AutoSize = true
            };

            // Título
            Label lblTitulo = new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(40, 12),
                AutoSize = true,
                MaximumSize = new Size(anchoDisponible - 100, 0)
            };

            // Fecha
            Label lblFecha = new Label
            {
                Text = fecha,
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.Gray,
                Location = new Point(40, 33),
                AutoSize = true
            };

            panelTarea.Controls.AddRange(new Control[] { lblIcono, lblTitulo, lblFecha });

            panelTarea.MouseEnter += (s, e) => panelTarea.BackColor = Color.FromArgb(249, 250, 251);
            panelTarea.MouseLeave += (s, e) => panelTarea.BackColor = Color.White;
            panelTarea.Cursor = Cursors.Hand;

            return panelTarea;
        }

        private Panel CrearBarraProgreso(string nombreProyecto, int completadas, int total, Color colorBarra)
        {
            int anchoDisponible = panelProgresoPorProyecto.ClientSize.Width - 60;

            Panel contenedor = new Panel
            {
                Width = anchoDisponible,
                Height = 60,
                Margin = new Padding(10, 5, 10, 5)
            };

            // Nombre
            Label lblNombre = new Label
            {
                Text = nombreProyecto,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(0, 0),
                AutoSize = true
            };

            // Contador
            Label lblContador = new Label
            {
                Text = $"{completadas}/{total}",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Location = new Point(anchoDisponible - 40, 0),
                AutoSize = true
            };

            // Fondo barra
            Panel panelFondo = new Panel
            {
                Width = anchoDisponible,
                Height = 15,
                Location = new Point(0, 30),
                BackColor = Color.FromArgb(229, 231, 235)
            };

            // Barra
            double porcentaje = total > 0 ? (double)completadas / total : 0;
            Panel panelBarra = new Panel
            {
                Width = Math.Max(1, (int)(anchoDisponible * porcentaje)),
                Height = 15,
                BackColor = colorBarra,
                Dock = DockStyle.Left
            };

            panelFondo.Controls.Add(panelBarra);
            contenedor.Controls.AddRange(new Control[] { lblNombre, lblContador, panelFondo });

            return contenedor;
        }
    }
}