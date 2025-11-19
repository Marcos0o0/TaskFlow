using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TaskFlow.User_Controls;

namespace TaskFlow
{
    public partial class Manager : Form
    {
        private int IdUsuario;

        // Lista de todos los botones del navbar
        private List<CuoreUI.Controls.cuiButton> navButtons = new List<CuoreUI.Controls.cuiButton>();

        // Colores para el navbar
        private Color colorActivo = Color.FromArgb(59, 130, 246); // Azul
        private Color colorInactivo = Color.Transparent; // Transparente
        private Color colorHover = Color.FromArgb(243, 244, 246); // Gris muy claro para hover

        private Color textoActivo = Color.White;
        private Color textoInactivo = Color.FromArgb(75, 85, 99); // Gris oscuro
        private Color textoHover = Color.FromArgb(55, 65, 81); // Gris más oscuro para hover

        // Diccionario para guardar los iconos originales de cada botón
        private Dictionary<CuoreUI.Controls.cuiButton, Image> iconosOriginales = new Dictionary<CuoreUI.Controls.cuiButton, Image>();

        public Manager(int Usuario)
        {
            InitializeComponent();

            // ✅ CORRECCIÓN: Guardar el IdUsuario del parámetro
            IdUsuario = Usuario;

            // ✅ OPCIÓN ADICIONAL: También guardarlo en UserSession para uso global
            UserSession.IdUsuario = Usuario;

            // Agregar todos los botones del navbar a la lista
            navButtons.Add(btnDashboard);
            navButtons.Add(btnTask);
            navButtons.Add(btnProjects);
            navButtons.Add(btnReports);

            // Guardar los iconos originales
            GuardarIconosOriginales();

            // Configurar estilo inicial de los botones
            ConfigurarEstiloNavbar();

            // Cargar Dashboard por defecto y marcarlo como activo
            UcDashboard uc = new UcDashboard();
            addUserControl(uc);
            SeleccionarBoton(btnDashboard);
        }

        private void GuardarIconosOriginales()
        {
            foreach (CuoreUI.Controls.cuiButton btn in navButtons)
            {
                if (btn.Image != null)
                {
                    iconosOriginales[btn] = (Image)btn.Image.Clone();
                }
            }
        }

        private void ConfigurarEstiloNavbar()
        {
            foreach (CuoreUI.Controls.cuiButton btn in navButtons)
            {
                // Estilo base de los botones
                btn.BackColor = colorInactivo;
                btn.ForeColor = textoInactivo;
                btn.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
                btn.Cursor = Cursors.Hand;
                btn.Padding = new Padding(20, 0, 0, 0);

                // Efecto hover
                btn.MouseEnter += Btn_MouseEnter;
                btn.MouseLeave += Btn_MouseLeave;
            }
        }

        private void Btn_MouseEnter(object sender, EventArgs e)
        {
            var btn = sender as CuoreUI.Controls.cuiButton;

            // Solo aplicar hover si NO está activo
            if (btn.BackColor != colorActivo)
            {
                btn.BackColor = colorHover;
                btn.ForeColor = textoHover;

                // Cambiar el icono a color hover (gris oscuro)
                if (iconosOriginales.ContainsKey(btn))
                {
                    btn.Image = CambiarColorIcono(iconosOriginales[btn], textoHover);
                }
            }
        }

        private void Btn_MouseLeave(object sender, EventArgs e)
        {
            var btn = sender as CuoreUI.Controls.cuiButton;

            // Solo restaurar si NO está activo
            if (btn.BackColor != colorActivo)
            {
                btn.BackColor = colorInactivo;
                btn.ForeColor = textoInactivo;

                // Restaurar el icono a color inactivo (gris)
                if (iconosOriginales.ContainsKey(btn))
                {
                    btn.Image = CambiarColorIcono(iconosOriginales[btn], textoInactivo);
                }
            }
        }

        private void SeleccionarBoton(CuoreUI.Controls.cuiButton botonSeleccionado)
        {
            // Desactivar todos los botones
            foreach (CuoreUI.Controls.cuiButton btn in navButtons)
            {
                btn.BackColor = colorInactivo;
                btn.ForeColor = textoInactivo;
                btn.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

                // Restaurar icono a color inactivo
                if (iconosOriginales.ContainsKey(btn))
                {
                    btn.Image = CambiarColorIcono(iconosOriginales[btn], textoInactivo);
                }
            }

            // Activar el botón seleccionado
            botonSeleccionado.BackColor = colorActivo;
            botonSeleccionado.ForeColor = textoActivo;
            botonSeleccionado.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // Cambiar icono a color activo (blanco)
            if (iconosOriginales.ContainsKey(botonSeleccionado))
            {
                botonSeleccionado.Image = CambiarColorIcono(iconosOriginales[botonSeleccionado], textoActivo);
            }
        }

        /// <summary>
        /// Cambia el color de un icono/imagen a un color específico
        /// Funciona mejor con iconos monocromáticos o con transparencia
        /// </summary>
        private Image CambiarColorIcono(Image imagenOriginal, Color nuevoColor)
        {
            if (imagenOriginal == null) return null;

            Bitmap bmp = new Bitmap(imagenOriginal.Width, imagenOriginal.Height);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                // Crear una matriz de color para el reemplazo
                ColorMatrix colorMatrix = new ColorMatrix(new float[][]
                {
                    new float[] {0, 0, 0, 0, 0},
                    new float[] {0, 0, 0, 0, 0},
                    new float[] {0, 0, 0, 0, 0},
                    new float[] {0, 0, 0, 1, 0},
                    new float[] {nuevoColor.R / 255f, nuevoColor.G / 255f, nuevoColor.B / 255f, 0, 1}
                });

                ImageAttributes attributes = new ImageAttributes();
                attributes.SetColorMatrix(colorMatrix);

                g.DrawImage(imagenOriginal,
                    new Rectangle(0, 0, bmp.Width, bmp.Height),
                    0, 0, imagenOriginal.Width, imagenOriginal.Height,
                    GraphicsUnit.Pixel, attributes);
            }

            return bmp;
        }

        private void addUserControl(UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            panelContent.Controls.Clear();
            panelContent.Controls.Add(userControl);
            userControl.BringToFront();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            UcDashboard uc = new UcDashboard();
            addUserControl(uc);
            SeleccionarBoton(btnDashboard);
        }

        private void btnTask_Click(object sender, EventArgs e)
        {
            UcTasks uc = new UcTasks();
            addUserControl(uc);
            SeleccionarBoton(btnTask);
        }

        private void btnProjects_Click(object sender, EventArgs e)
        {
            UcProyects uc = new UcProyects();
            addUserControl(uc);
            SeleccionarBoton(btnProjects);
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            UcReports uc = new UcReports();
            addUserControl(uc);
            SeleccionarBoton(btnReports);
        }

        private void lblUsuario_Load(object sender, EventArgs e)
        {
        }

        private void cuiLabel3_Load(object sender, EventArgs e)
        {
        }

        private void cuiLabel1_Load(object sender, EventArgs e)
        {
        }

        // ✅ MÉTODO ADICIONAL: Para obtener el IdUsuario desde otros lugares
        public int ObtenerIdUsuario()
        {
            return IdUsuario;
        }

        // ✅ NUEVO: Funcionalidad de cerrar sesión
        private void BtnCerrarSesion_Click(object sender, EventArgs e)
        {
            // Confirmar que el usuario desea cerrar sesión
            DialogResult resultado = MessageBox.Show(
                "¿Estás seguro de que deseas cerrar sesión?",
                "Cerrar Sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resultado == DialogResult.Yes)
            {
                CerrarSesion();
            }
        }

        /// <summary>
        /// Método para cerrar sesión y volver al login
        /// </summary>
        private void CerrarSesion()
        {
            try
            {
                // 1. Limpiar la sesión del usuario
                UserSession.Logout();

                // 2. Opcional: Mostrar mensaje de despedida
                MessageBox.Show(
                    "Has cerrado sesión correctamente.",
                    "TaskFlow",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // 3. Cerrar el formulario Manager
                this.Hide();

                // 4. Mostrar el formulario de Login
                Login loginForm = new Login();
                loginForm.ShowDialog();

                // 5. Cerrar completamente el formulario Manager después de que se cierre el Login
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al cerrar sesión: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        /// <summary>
        /// ✅ OPCIONAL: Sobrescribir el evento FormClosing para limpiar sesión al cerrar la ventana
        /// </summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Si se cierra la ventana directamente (X), preguntar si desea cerrar sesión
            if (e.CloseReason == CloseReason.UserClosing && UserSession.IsLoggedIn)
            {
                DialogResult resultado = MessageBox.Show(
                    "¿Deseas cerrar la aplicación? Esto cerrará tu sesión.",
                    "Confirmar Salida",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (resultado == DialogResult.No)
                {
                    e.Cancel = true; // Cancelar el cierre
                    return;
                }

                // Si confirma, cerrar sesión
                UserSession.Logout();
            }

            base.OnFormClosing(e);
        }
    }
}