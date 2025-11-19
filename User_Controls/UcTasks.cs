using System;
using System.Windows.Forms;
using TaskFlow.App_Code;
using System.Configuration;

namespace TaskFlow.User_Controls
{
    public partial class UcTasks : UserControl
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["TaskFlowDB"].ConnectionString;

        public UcTasks()
        {
            InitializeComponent();
            ConfigurarDataGridView();
        }

        private void ConfigurarDataGridView()
        {
            // Aplicar estilo moderno mejorado
            ModernDataGridView.AplicarEstiloModerno(dataGridViewTareas);

            // Configurar columnas
            ModernDataGridView.ConfigurarColumnasConEstilo(dataGridViewTareas);

            // Eventos para efectos visuales
            dataGridViewTareas.CellPainting += ModernDataGridView.OnCellPainting;
            dataGridViewTareas.CellMouseEnter += ModernDataGridView.OnCellMouseEnter;
            dataGridViewTareas.CellMouseLeave += ModernDataGridView.OnCellMouseLeave;

            // Evento para manejar clicks en acciones
            dataGridViewTareas.CellClick += DataGridViewTareas_CellClick;

            // Evento para manejar cambios en checkbox de estado
            dataGridViewTareas.CellContentClick += DataGridViewTareas_CellContentClick;

            // Cuando quieras cargar desde la BD, descomenta:
            CargarTareas();
        }

        public void CargarTareas()
        {
            ModernDataGridView.CargarTareasDesdeDB(dataGridViewTareas, connectionString);
        }

        private void DataGridViewTareas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Click en columna de acciones
            if (dataGridViewTareas.Columns[e.ColumnIndex].Name == "Acciones")
            {
                int idTarea = (int)dataGridViewTareas.Rows[e.RowIndex].Tag;

                // Determinar si es editar o eliminar según la posición del click
                Rectangle cellRect = dataGridViewTareas.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                Point clickPoint = dataGridViewTareas.PointToClient(Cursor.Position);
                int relativeX = clickPoint.X - cellRect.X;

                if (relativeX < cellRect.Width / 2)
                {
                    // Click en la mitad izquierda - EDITAR
                    EditarTarea(idTarea);
                }
                else
                {
                    // Click en la mitad derecha - ELIMINAR
                    ModernDataGridView.EliminarTarea(idTarea, connectionString);
                    CargarTareas(); // Recargar después de eliminar
                }
            }
        }

        private void EditarTarea(int idTarea)
        {
            MessageBox.Show($"Editar tarea ID: {idTarea}\n\nAquí abrirías tu formulario de edición",
                "Editar Tarea", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DataGridViewTareas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Verificar que es la columna de estado (checkbox)
            if (dataGridViewTareas.Columns[e.ColumnIndex].Name == "Estado")
            {
                // Commit el cambio del checkbox
                dataGridViewTareas.CommitEdit(DataGridViewDataErrorContexts.Commit);

                int idTarea = (int)dataGridViewTareas.Rows[e.RowIndex].Tag;
                bool completada = Convert.ToBoolean(dataGridViewTareas.Rows[e.RowIndex].Cells["Estado"].Value);

                // Actualizar en la base de datos
                ModernDataGridView.ActualizarEstadoTarea(idTarea, completada, connectionString);
            }
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnCrearTarea_Click(object sender, EventArgs e)
        {
            
        }

        private void btnCrearTarea_Click_1(object sender, EventArgs e)
        {
            FormNuevaTarea formNueva = new FormNuevaTarea(connectionString);

            if (formNueva.ShowDialog() == DialogResult.OK)
            {
                // Recargar las tareas después de agregar una nueva
                CargarTareas();
                MessageBox.Show("¡Tarea agregada con éxito!", "TaskFlow",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}