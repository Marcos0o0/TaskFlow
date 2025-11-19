namespace TaskFlow.User_Controls
{
    partial class UcDashboard
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            cuiPanel1 = new CuoreUI.Controls.cuiPanel();
            lblNumeroPendientes = new CuoreUI.Controls.cuiLabel();
            lblDescripcionPendientes = new CuoreUI.Controls.cuiLabel();
            cuiPanel2 = new CuoreUI.Controls.cuiPanel();
            lblNumeroCompletadas = new CuoreUI.Controls.cuiLabel();
            lblDescripcionCompletadas = new CuoreUI.Controls.cuiLabel();
            cuiPanel3 = new CuoreUI.Controls.cuiPanel();
            lblNumeroVencer = new CuoreUI.Controls.cuiLabel();
            lblDescripcionVencer = new CuoreUI.Controls.cuiLabel();
            cuiPanel4 = new CuoreUI.Controls.cuiPanel();
            lblNumeroProyectos = new CuoreUI.Controls.cuiLabel();
            lblDescripcionProyectos = new CuoreUI.Controls.cuiLabel();
            flowLayoutPanel2 = new FlowLayoutPanel();
            cuiPanel10 = new CuoreUI.Controls.cuiPanel();
            panelTareasHoy = new CuoreUI.Controls.cuiPanel();
            cuiPictureBox1 = new CuoreUI.Controls.cuiPictureBox();
            cuiLabel5 = new CuoreUI.Controls.cuiLabel();
            cuiPanel11 = new CuoreUI.Controls.cuiPanel();
            panelProximasVencer = new CuoreUI.Controls.cuiPanel();
            cuiPictureBox2 = new CuoreUI.Controls.cuiPictureBox();
            cuiLabel6 = new CuoreUI.Controls.cuiLabel();
            flowLayoutPanel3 = new FlowLayoutPanel();
            cuiPanel13 = new CuoreUI.Controls.cuiPanel();
            panelProgresoPorProyecto = new CuoreUI.Controls.cuiPanel();
            cuiLabel7 = new CuoreUI.Controls.cuiLabel();
            tableLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            cuiPanel1.SuspendLayout();
            cuiPanel2.SuspendLayout();
            cuiPanel3.SuspendLayout();
            cuiPanel4.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            cuiPanel10.SuspendLayout();
            cuiPanel11.SuspendLayout();
            flowLayoutPanel3.SuspendLayout();
            cuiPanel13.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 0, 0);
            tableLayoutPanel1.Controls.Add(flowLayoutPanel2, 0, 1);
            tableLayoutPanel1.Controls.Add(flowLayoutPanel3, 0, 2);
            tableLayoutPanel1.Location = new Point(14, 14);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 31.68044F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 68.31956F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 221F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(905, 585);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(cuiPanel1);
            flowLayoutPanel1.Controls.Add(cuiPanel2);
            flowLayoutPanel1.Controls.Add(cuiPanel3);
            flowLayoutPanel1.Controls.Add(cuiPanel4);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(5, 6);
            flowLayoutPanel1.Margin = new Padding(5, 6, 5, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(4, 0, 0, 0);
            flowLayoutPanel1.Size = new Size(895, 106);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // cuiPanel1
            // 
            cuiPanel1.Controls.Add(lblNumeroPendientes);
            cuiPanel1.Controls.Add(lblDescripcionPendientes);
            cuiPanel1.Location = new Point(7, 3);
            cuiPanel1.Name = "cuiPanel1";
            cuiPanel1.OutlineThickness = 1F;
            cuiPanel1.PanelColor = Color.White;
            cuiPanel1.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            cuiPanel1.Rounding = new Padding(12);
            cuiPanel1.Size = new Size(215, 103);
            cuiPanel1.TabIndex = 1;
            // 
            // lblNumeroPendientes
            // 
            lblNumeroPendientes.BackColor = Color.Transparent;
            lblNumeroPendientes.Content = "5";
            lblNumeroPendientes.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblNumeroPendientes.ForeColor = Color.FromArgb(37, 99, 235);
            lblNumeroPendientes.HorizontalAlignment = StringAlignment.Center;
            lblNumeroPendientes.Location = new Point(7, 21);
            lblNumeroPendientes.Margin = new Padding(4, 3, 4, 3);
            lblNumeroPendientes.Name = "lblNumeroPendientes";
            lblNumeroPendientes.Size = new Size(36, 46);
            lblNumeroPendientes.TabIndex = 1;
            lblNumeroPendientes.VerticalAlignment = StringAlignment.Near;
            // 
            // lblDescripcionPendientes
            // 
            lblDescripcionPendientes.BackColor = Color.Transparent;
            lblDescripcionPendientes.Content = "Tareas\\ Pendientes";
            lblDescripcionPendientes.Font = new Font("Segoe UI", 10F);
            lblDescripcionPendientes.HorizontalAlignment = StringAlignment.Center;
            lblDescripcionPendientes.Location = new Point(7, 63);
            lblDescripcionPendientes.Margin = new Padding(4, 3, 4, 3);
            lblDescripcionPendientes.Name = "lblDescripcionPendientes";
            lblDescripcionPendientes.Size = new Size(112, 21);
            lblDescripcionPendientes.TabIndex = 0;
            lblDescripcionPendientes.VerticalAlignment = StringAlignment.Near;
            // 
            // cuiPanel2
            // 
            cuiPanel2.Controls.Add(lblNumeroCompletadas);
            cuiPanel2.Controls.Add(lblDescripcionCompletadas);
            cuiPanel2.Location = new Point(228, 3);
            cuiPanel2.Name = "cuiPanel2";
            cuiPanel2.OutlineThickness = 1F;
            cuiPanel2.PanelColor = Color.White;
            cuiPanel2.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            cuiPanel2.Rounding = new Padding(12);
            cuiPanel2.Size = new Size(215, 103);
            cuiPanel2.TabIndex = 2;
            // 
            // lblNumeroCompletadas
            // 
            lblNumeroCompletadas.BackColor = Color.Transparent;
            lblNumeroCompletadas.Content = "5";
            lblNumeroCompletadas.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblNumeroCompletadas.ForeColor = Color.FromArgb(22, 163, 74);
            lblNumeroCompletadas.HorizontalAlignment = StringAlignment.Center;
            lblNumeroCompletadas.Location = new Point(9, 21);
            lblNumeroCompletadas.Margin = new Padding(4, 3, 4, 3);
            lblNumeroCompletadas.Name = "lblNumeroCompletadas";
            lblNumeroCompletadas.Size = new Size(36, 46);
            lblNumeroCompletadas.TabIndex = 2;
            lblNumeroCompletadas.VerticalAlignment = StringAlignment.Near;
            // 
            // lblDescripcionCompletadas
            // 
            lblDescripcionCompletadas.BackColor = Color.Transparent;
            lblDescripcionCompletadas.Content = "Completadas\\ Hoy";
            lblDescripcionCompletadas.Font = new Font("Segoe UI", 10F);
            lblDescripcionCompletadas.HorizontalAlignment = StringAlignment.Center;
            lblDescripcionCompletadas.Location = new Point(6, 63);
            lblDescripcionCompletadas.Margin = new Padding(4, 3, 4, 3);
            lblDescripcionCompletadas.Name = "lblDescripcionCompletadas";
            lblDescripcionCompletadas.Size = new Size(121, 21);
            lblDescripcionCompletadas.TabIndex = 1;
            lblDescripcionCompletadas.VerticalAlignment = StringAlignment.Near;
            // 
            // cuiPanel3
            // 
            cuiPanel3.Controls.Add(lblNumeroVencer);
            cuiPanel3.Controls.Add(lblDescripcionVencer);
            cuiPanel3.Location = new Point(449, 3);
            cuiPanel3.Name = "cuiPanel3";
            cuiPanel3.OutlineThickness = 1F;
            cuiPanel3.PanelColor = Color.White;
            cuiPanel3.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            cuiPanel3.Rounding = new Padding(12);
            cuiPanel3.Size = new Size(215, 103);
            cuiPanel3.TabIndex = 2;
            // 
            // lblNumeroVencer
            // 
            lblNumeroVencer.BackColor = Color.Transparent;
            lblNumeroVencer.Content = "5";
            lblNumeroVencer.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblNumeroVencer.ForeColor = Color.FromArgb(234, 88, 12);
            lblNumeroVencer.HorizontalAlignment = StringAlignment.Center;
            lblNumeroVencer.Location = new Point(13, 21);
            lblNumeroVencer.Margin = new Padding(4, 3, 4, 3);
            lblNumeroVencer.Name = "lblNumeroVencer";
            lblNumeroVencer.Size = new Size(36, 46);
            lblNumeroVencer.TabIndex = 3;
            lblNumeroVencer.VerticalAlignment = StringAlignment.Near;
            // 
            // lblDescripcionVencer
            // 
            lblDescripcionVencer.BackColor = Color.Transparent;
            lblDescripcionVencer.Content = "Por\\ Vencer";
            lblDescripcionVencer.Font = new Font("Segoe UI", 10F);
            lblDescripcionVencer.HorizontalAlignment = StringAlignment.Center;
            lblDescripcionVencer.Location = new Point(4, 63);
            lblDescripcionVencer.Margin = new Padding(4, 3, 4, 3);
            lblDescripcionVencer.Name = "lblDescripcionVencer";
            lblDescripcionVencer.Size = new Size(82, 21);
            lblDescripcionVencer.TabIndex = 2;
            lblDescripcionVencer.VerticalAlignment = StringAlignment.Near;
            // 
            // cuiPanel4
            // 
            cuiPanel4.Controls.Add(lblNumeroProyectos);
            cuiPanel4.Controls.Add(lblDescripcionProyectos);
            cuiPanel4.Location = new Point(670, 3);
            cuiPanel4.Name = "cuiPanel4";
            cuiPanel4.OutlineThickness = 1F;
            cuiPanel4.PanelColor = Color.White;
            cuiPanel4.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            cuiPanel4.Rounding = new Padding(12);
            cuiPanel4.Size = new Size(215, 103);
            cuiPanel4.TabIndex = 2;
            // 
            // lblNumeroProyectos
            // 
            lblNumeroProyectos.BackColor = Color.Transparent;
            lblNumeroProyectos.Content = "5";
            lblNumeroProyectos.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblNumeroProyectos.ForeColor = Color.FromArgb(147, 51, 234);
            lblNumeroProyectos.HorizontalAlignment = StringAlignment.Center;
            lblNumeroProyectos.Location = new Point(9, 21);
            lblNumeroProyectos.Margin = new Padding(4, 3, 4, 3);
            lblNumeroProyectos.Name = "lblNumeroProyectos";
            lblNumeroProyectos.Size = new Size(36, 46);
            lblNumeroProyectos.TabIndex = 4;
            lblNumeroProyectos.VerticalAlignment = StringAlignment.Near;
            // 
            // lblDescripcionProyectos
            // 
            lblDescripcionProyectos.BackColor = Color.Transparent;
            lblDescripcionProyectos.Content = "Proyectos\\ Activos";
            lblDescripcionProyectos.Font = new Font("Segoe UI", 10F);
            lblDescripcionProyectos.HorizontalAlignment = StringAlignment.Center;
            lblDescripcionProyectos.Location = new Point(10, 63);
            lblDescripcionProyectos.Margin = new Padding(4, 3, 4, 3);
            lblDescripcionProyectos.Name = "lblDescripcionProyectos";
            lblDescripcionProyectos.Size = new Size(115, 21);
            lblDescripcionProyectos.TabIndex = 3;
            lblDescripcionProyectos.VerticalAlignment = StringAlignment.Near;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Controls.Add(cuiPanel10);
            flowLayoutPanel2.Controls.Add(cuiPanel11);
            flowLayoutPanel2.Location = new Point(5, 121);
            flowLayoutPanel2.Margin = new Padding(5, 6, 5, 6);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(895, 236);
            flowLayoutPanel2.TabIndex = 1;
            // 
            // cuiPanel10
            // 
            cuiPanel10.Controls.Add(panelTareasHoy);
            cuiPanel10.Controls.Add(cuiPictureBox1);
            cuiPanel10.Controls.Add(cuiLabel5);
            cuiPanel10.Location = new Point(3, 3);
            cuiPanel10.Name = "cuiPanel10";
            cuiPanel10.OutlineThickness = 1F;
            cuiPanel10.PanelColor = Color.White;
            cuiPanel10.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            cuiPanel10.Rounding = new Padding(8);
            cuiPanel10.Size = new Size(440, 233);
            cuiPanel10.TabIndex = 0;
            // 
            // panelTareasHoy
            // 
            panelTareasHoy.AutoScroll = true;
            panelTareasHoy.Location = new Point(15, 41);
            panelTareasHoy.Name = "panelTareasHoy";
            panelTareasHoy.OutlineThickness = 1F;
            panelTareasHoy.PanelColor = Color.White;
            panelTareasHoy.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            panelTareasHoy.Rounding = new Padding(8);
            panelTareasHoy.Size = new Size(422, 181);
            panelTareasHoy.TabIndex = 3;
            // 
            // cuiPictureBox1
            // 
            cuiPictureBox1.BackColor = Color.Transparent;
            cuiPictureBox1.BackgroundImage = Properties.Resources.calendar__1_;
            cuiPictureBox1.BackgroundImageLayout = ImageLayout.Center;
            cuiPictureBox1.Content = null;
            cuiPictureBox1.ImageTint = Color.White;
            cuiPictureBox1.Location = new Point(15, 10);
            cuiPictureBox1.Margin = new Padding(4, 3, 4, 3);
            cuiPictureBox1.Name = "cuiPictureBox1";
            cuiPictureBox1.OutlineThickness = 1F;
            cuiPictureBox1.PanelOutlineColor = Color.Empty;
            cuiPictureBox1.Rotation = 0;
            cuiPictureBox1.Rounding = new Padding(8);
            cuiPictureBox1.Size = new Size(24, 24);
            cuiPictureBox1.TabIndex = 2;
            // 
            // cuiLabel5
            // 
            cuiLabel5.BackColor = Color.Transparent;
            cuiLabel5.Content = "Tareas\\ Pendientes";
            cuiLabel5.Font = new Font("Segoe UI", 13F);
            cuiLabel5.HorizontalAlignment = StringAlignment.Center;
            cuiLabel5.Location = new Point(39, 10);
            cuiLabel5.Margin = new Padding(4, 3, 4, 3);
            cuiLabel5.Name = "cuiLabel5";
            cuiLabel5.Size = new Size(153, 21);
            cuiLabel5.TabIndex = 1;
            cuiLabel5.VerticalAlignment = StringAlignment.Near;
            // 
            // cuiPanel11
            // 
            cuiPanel11.Controls.Add(panelProximasVencer);
            cuiPanel11.Controls.Add(cuiPictureBox2);
            cuiPanel11.Controls.Add(cuiLabel6);
            cuiPanel11.Location = new Point(449, 3);
            cuiPanel11.Name = "cuiPanel11";
            cuiPanel11.OutlineThickness = 1F;
            cuiPanel11.PanelColor = Color.White;
            cuiPanel11.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            cuiPanel11.Rounding = new Padding(8);
            cuiPanel11.Size = new Size(440, 233);
            cuiPanel11.TabIndex = 1;
            // 
            // panelProximasVencer
            // 
            panelProximasVencer.AutoScroll = true;
            panelProximasVencer.Location = new Point(14, 41);
            panelProximasVencer.Name = "panelProximasVencer";
            panelProximasVencer.OutlineThickness = 1F;
            panelProximasVencer.PanelColor = Color.White;
            panelProximasVencer.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            panelProximasVencer.Rounding = new Padding(8);
            panelProximasVencer.Size = new Size(422, 181);
            panelProximasVencer.TabIndex = 4;
            // 
            // cuiPictureBox2
            // 
            cuiPictureBox2.BackColor = Color.Transparent;
            cuiPictureBox2.BackgroundImage = Properties.Resources.circle_alert;
            cuiPictureBox2.BackgroundImageLayout = ImageLayout.Center;
            cuiPictureBox2.Content = null;
            cuiPictureBox2.ImageTint = Color.White;
            cuiPictureBox2.Location = new Point(18, 10);
            cuiPictureBox2.Margin = new Padding(4, 3, 4, 3);
            cuiPictureBox2.Name = "cuiPictureBox2";
            cuiPictureBox2.OutlineThickness = 1F;
            cuiPictureBox2.PanelOutlineColor = Color.Empty;
            cuiPictureBox2.Rotation = 0;
            cuiPictureBox2.Rounding = new Padding(8);
            cuiPictureBox2.Size = new Size(24, 24);
            cuiPictureBox2.TabIndex = 3;
            // 
            // cuiLabel6
            // 
            cuiLabel6.BackColor = Color.Transparent;
            cuiLabel6.Content = "Tareas\\ Pendientes";
            cuiLabel6.Font = new Font("Segoe UI", 13F);
            cuiLabel6.HorizontalAlignment = StringAlignment.Center;
            cuiLabel6.Location = new Point(43, 10);
            cuiLabel6.Margin = new Padding(4, 3, 4, 3);
            cuiLabel6.Name = "cuiLabel6";
            cuiLabel6.Size = new Size(153, 21);
            cuiLabel6.TabIndex = 3;
            cuiLabel6.VerticalAlignment = StringAlignment.Near;
            // 
            // flowLayoutPanel3
            // 
            flowLayoutPanel3.Controls.Add(cuiPanel13);
            flowLayoutPanel3.Location = new Point(5, 369);
            flowLayoutPanel3.Margin = new Padding(5, 6, 5, 6);
            flowLayoutPanel3.Name = "flowLayoutPanel3";
            flowLayoutPanel3.Size = new Size(895, 210);
            flowLayoutPanel3.TabIndex = 2;
            // 
            // cuiPanel13
            // 
            cuiPanel13.Controls.Add(panelProgresoPorProyecto);
            cuiPanel13.Controls.Add(cuiLabel7);
            cuiPanel13.Location = new Point(3, 3);
            cuiPanel13.Name = "cuiPanel13";
            cuiPanel13.OutlineThickness = 1F;
            cuiPanel13.PanelColor = Color.White;
            cuiPanel13.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            cuiPanel13.Rounding = new Padding(8);
            cuiPanel13.Size = new Size(886, 207);
            cuiPanel13.TabIndex = 0;
            // 
            // panelProgresoPorProyecto
            // 
            panelProgresoPorProyecto.AutoScroll = true;
            panelProgresoPorProyecto.Location = new Point(15, 32);
            panelProgresoPorProyecto.Name = "panelProgresoPorProyecto";
            panelProgresoPorProyecto.OutlineThickness = 1F;
            panelProgresoPorProyecto.PanelColor = Color.White;
            panelProgresoPorProyecto.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            panelProgresoPorProyecto.Rounding = new Padding(8);
            panelProgresoPorProyecto.Size = new Size(867, 164);
            panelProgresoPorProyecto.TabIndex = 4;
            // 
            // cuiLabel7
            // 
            cuiLabel7.BackColor = Color.Transparent;
            cuiLabel7.Content = "Progreso\\ por\\ Proyecto";
            cuiLabel7.Font = new Font("Segoe UI", 13F);
            cuiLabel7.HorizontalAlignment = StringAlignment.Center;
            cuiLabel7.Location = new Point(4, 4);
            cuiLabel7.Margin = new Padding(4, 3, 4, 3);
            cuiLabel7.Name = "cuiLabel7";
            cuiLabel7.Size = new Size(196, 26);
            cuiLabel7.TabIndex = 4;
            cuiLabel7.VerticalAlignment = StringAlignment.Near;
            // 
            // UcDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "UcDashboard";
            Size = new Size(934, 611);
            tableLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            cuiPanel1.ResumeLayout(false);
            cuiPanel2.ResumeLayout(false);
            cuiPanel3.ResumeLayout(false);
            cuiPanel4.ResumeLayout(false);
            flowLayoutPanel2.ResumeLayout(false);
            cuiPanel10.ResumeLayout(false);
            cuiPanel11.ResumeLayout(false);
            flowLayoutPanel3.ResumeLayout(false);
            cuiPanel13.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel1;
        private CuoreUI.Controls.cuiPanel cuiPanel1;
        private CuoreUI.Controls.cuiPanel cuiPanel2;
        private CuoreUI.Controls.cuiPanel cuiPanel3;
        private CuoreUI.Controls.cuiPanel cuiPanel4;
        private FlowLayoutPanel flowLayoutPanel2;
        private CuoreUI.Controls.cuiLabel lblDescripcionPendientes;
        private CuoreUI.Controls.cuiPanel cuiPanel11;
        private CuoreUI.Controls.cuiLabel lblDescripcionCompletadas;
        private CuoreUI.Controls.cuiLabel lblDescripcionVencer;
        private CuoreUI.Controls.cuiLabel lblDescripcionProyectos;
        private CuoreUI.Controls.cuiPictureBox cuiPictureBox2;
        private CuoreUI.Controls.cuiLabel cuiLabel6;
        private CuoreUI.Controls.cuiLabel lblNumeroPendientes;
        private CuoreUI.Controls.cuiLabel lblNumeroCompletadas;
        private CuoreUI.Controls.cuiLabel lblNumeroVencer;
        private CuoreUI.Controls.cuiLabel lblNumeroProyectos;
        private CuoreUI.Controls.cuiPanel cuiPanel10;
        private CuoreUI.Controls.cuiPictureBox cuiPictureBox1;
        private CuoreUI.Controls.cuiLabel cuiLabel5;
        private CuoreUI.Controls.cuiPanel panelTareasHoy;
        private FlowLayoutPanel flowLayoutPanel3;
        private CuoreUI.Controls.cuiPanel cuiPanel13;
        private CuoreUI.Controls.cuiLabel cuiLabel7;
        private CuoreUI.Controls.cuiPanel panelProximasVencer;
        private CuoreUI.Controls.cuiPanel panelProgresoPorProyecto;
    }
}
