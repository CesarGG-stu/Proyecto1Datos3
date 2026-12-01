namespace WindowsFormsApplication1
{
    partial class P1D3
    {
        /// <summary>
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén utilizando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben eliminar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido del método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(P1D3));
            this.txtVistaPrevia = new System.Windows.Forms.TextBox();
            this.Panel_Fase1 = new System.Windows.Forms.Panel();
            this.btnCargarArchivo = new System.Windows.Forms.Button();
            this.BtnAvanzarFase2 = new System.Windows.Forms.Button();
            this.fase1lectordearchivos = new System.Windows.Forms.Label();
            this.vistapreviafase1 = new System.Windows.Forms.Label();
            this.panel_Fase2 = new System.Windows.Forms.Panel();
            this.btnRecorrer = new System.Windows.Forms.Button();
            this.btnAvanzarFase3 = new System.Windows.Forms.Button();
            this.txtcanal1 = new System.Windows.Forms.TextBox();
            this.txtcanal2 = new System.Windows.Forms.TextBox();
            this.txtcanal3 = new System.Windows.Forms.TextBox();
            this.Canal_1 = new System.Windows.Forms.Label();
            this.Canal_2 = new System.Windows.Forms.Label();
            this.Canal_3 = new System.Windows.Forms.Label();
            this.Fase2txt = new System.Windows.Forms.TextBox();
            this.Panel_Fase3 = new System.Windows.Forms.Panel();
            this.EjecutarFase3 = new System.Windows.Forms.Button();
            this.btnAvanzarFase4 = new System.Windows.Forms.Button();
            this.colaGuardadosFase3 = new System.Windows.Forms.TextBox();
            this.colaEliminadosFase3 = new System.Windows.Forms.TextBox();
            this.guardadosfase3 = new System.Windows.Forms.Label();
            this.eliminadosfase3 = new System.Windows.Forms.Label();
            this.txtFase3 = new System.Windows.Forms.TextBox();
            this.panelPortada = new System.Windows.Forms.Panel();
            this.portadatxtnombres = new System.Windows.Forms.TextBox();
            this.BtnAvanzarFase1 = new System.Windows.Forms.Button();
            this.logoudoportada = new System.Windows.Forms.PictureBox();
            this.portadatxt2 = new System.Windows.Forms.TextBox();
            this.portadatxt = new System.Windows.Forms.TextBox();
            this.Panel_Fase4 = new System.Windows.Forms.Panel();
            this.EliminarcolaEliminadosFase4 = new System.Windows.Forms.Button();
            this.btnAvanzarFase5 = new System.Windows.Forms.Button();
            this.McolaEliminadosFase4 = new System.Windows.Forms.TextBox();
            this.colaEliminadosFase4 = new System.Windows.Forms.Label();
            this.txtDestructorFase4 = new System.Windows.Forms.TextBox();
            this.Panel_Fase5 = new System.Windows.Forms.Panel();
            this.MostrarResumenFase5 = new System.Windows.Forms.Button();
            this.btnAvanzarFase6 = new System.Windows.Forms.Button();
            this.txtResumenFase5 = new System.Windows.Forms.TextBox();
            this.Resumencartelfase5 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.Panel_Fase6 = new System.Windows.Forms.Panel();
            this.descripciondepagina = new System.Windows.Forms.TextBox();
            this.botonavanzarfase6 = new System.Windows.Forms.Button();
            this.botonretrocederfase6 = new System.Windows.Forms.Button();
            this.imagenesgtavi = new System.Windows.Forms.PictureBox();
            this.Panel_Fase1.SuspendLayout();
            this.panel_Fase2.SuspendLayout();
            this.Panel_Fase3.SuspendLayout();
            this.panelPortada.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoudoportada)).BeginInit();
            this.Panel_Fase4.SuspendLayout();
            this.Panel_Fase5.SuspendLayout();
            this.Panel_Fase6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imagenesgtavi)).BeginInit();
            this.SuspendLayout();
            // 
            // txtVistaPrevia
            // 
            this.txtVistaPrevia.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtVistaPrevia.BackColor = System.Drawing.Color.SeaGreen;
            this.txtVistaPrevia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVistaPrevia.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.txtVistaPrevia.Font = new System.Drawing.Font("Times New Roman", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVistaPrevia.ForeColor = System.Drawing.SystemColors.MenuText;
            this.txtVistaPrevia.Location = new System.Drawing.Point(12, 113);
            this.txtVistaPrevia.MaxLength = 60;
            this.txtVistaPrevia.Multiline = true;
            this.txtVistaPrevia.Name = "txtVistaPrevia";
            this.txtVistaPrevia.ReadOnly = true;
            this.txtVistaPrevia.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtVistaPrevia.Size = new System.Drawing.Size(1225, 378);
            this.txtVistaPrevia.TabIndex = 0;
            this.txtVistaPrevia.TextChanged += new System.EventHandler(this.txtVistaPrevia_TextChanged);
            // 
            // Panel_Fase1
            // 
            this.Panel_Fase1.BackColor = System.Drawing.Color.SeaGreen;
            this.Panel_Fase1.Controls.Add(this.btnCargarArchivo);
            this.Panel_Fase1.Controls.Add(this.BtnAvanzarFase2);
            this.Panel_Fase1.Controls.Add(this.txtVistaPrevia);
            this.Panel_Fase1.Controls.Add(this.fase1lectordearchivos);
            this.Panel_Fase1.Controls.Add(this.vistapreviafase1);
            this.Panel_Fase1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Panel_Fase1.Location = new System.Drawing.Point(0, 0);
            this.Panel_Fase1.Name = "Panel_Fase1";
            this.Panel_Fase1.Size = new System.Drawing.Size(1249, 595);
            this.Panel_Fase1.TabIndex = 1;
            this.Panel_Fase1.Visible = false;
            this.Panel_Fase1.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel_Fase1_Paint);
            // 
            // btnCargarArchivo
            // 
            this.btnCargarArchivo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCargarArchivo.BackColor = System.Drawing.Color.SeaGreen;
            this.btnCargarArchivo.Font = new System.Drawing.Font("Times New Roman", 15F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCargarArchivo.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnCargarArchivo.Location = new System.Drawing.Point(31, 359);
            this.btnCargarArchivo.Name = "btnCargarArchivo";
            this.btnCargarArchivo.Size = new System.Drawing.Size(607, 224);
            this.btnCargarArchivo.TabIndex = 2;
            this.btnCargarArchivo.Text = "Cargar archivo";
            this.btnCargarArchivo.UseVisualStyleBackColor = false;
            this.btnCargarArchivo.Click += new System.EventHandler(this.btnCargarArchivo_Click_1);
            // 
            // BtnAvanzarFase2
            // 
            this.BtnAvanzarFase2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnAvanzarFase2.BackColor = System.Drawing.Color.SeaGreen;
            this.BtnAvanzarFase2.Font = new System.Drawing.Font("Times New Roman", 15F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnAvanzarFase2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.BtnAvanzarFase2.Location = new System.Drawing.Point(611, 359);
            this.BtnAvanzarFase2.Name = "BtnAvanzarFase2";
            this.BtnAvanzarFase2.Size = new System.Drawing.Size(607, 224);
            this.BtnAvanzarFase2.TabIndex = 3;
            this.BtnAvanzarFase2.Text = "Avanzar a la Fase 2";
            this.BtnAvanzarFase2.UseVisualStyleBackColor = false;
            this.BtnAvanzarFase2.Click += new System.EventHandler(this.BtnAvanzarFase2_Click);
            // 
            // fase1lectordearchivos
            // 
            this.fase1lectordearchivos.Font = new System.Drawing.Font("Times New Roman", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fase1lectordearchivos.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.fase1lectordearchivos.Location = new System.Drawing.Point(278, 12);
            this.fase1lectordearchivos.Name = "fase1lectordearchivos";
            this.fase1lectordearchivos.Size = new System.Drawing.Size(308, 59);
            this.fase1lectordearchivos.TabIndex = 5;
            this.fase1lectordearchivos.Text = "Lector de Archivos";
            this.fase1lectordearchivos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.fase1lectordearchivos.Click += new System.EventHandler(this.fase1lectordearchivos_Click);
            // 
            // vistapreviafase1
            // 
            this.vistapreviafase1.Font = new System.Drawing.Font("Times New Roman", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vistapreviafase1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.vistapreviafase1.Location = new System.Drawing.Point(326, 72);
            this.vistapreviafase1.Name = "vistapreviafase1";
            this.vistapreviafase1.Size = new System.Drawing.Size(200, 31);
            this.vistapreviafase1.TabIndex = 4;
            this.vistapreviafase1.Text = "Vista Previa";
            this.vistapreviafase1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.vistapreviafase1.Click += new System.EventHandler(this.vistapreviafase1_Click);
            // 
            // panel_Fase2
            // 
            this.panel_Fase2.BackColor = System.Drawing.Color.SeaGreen;
            this.panel_Fase2.Controls.Add(this.btnRecorrer);
            this.panel_Fase2.Controls.Add(this.btnAvanzarFase3);
            this.panel_Fase2.Controls.Add(this.txtcanal1);
            this.panel_Fase2.Controls.Add(this.txtcanal2);
            this.panel_Fase2.Controls.Add(this.txtcanal3);
            this.panel_Fase2.Controls.Add(this.Canal_1);
            this.panel_Fase2.Controls.Add(this.Canal_2);
            this.panel_Fase2.Controls.Add(this.Canal_3);
            this.panel_Fase2.Controls.Add(this.Fase2txt);
            this.panel_Fase2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_Fase2.Location = new System.Drawing.Point(0, 0);
            this.panel_Fase2.Name = "panel_Fase2";
            this.panel_Fase2.Size = new System.Drawing.Size(1249, 595);
            this.panel_Fase2.TabIndex = 5;
            this.panel_Fase2.Visible = false;
            this.panel_Fase2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel_Fase2_Paint_1);
            // 
            // btnRecorrer
            // 
            this.btnRecorrer.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRecorrer.BackColor = System.Drawing.Color.SeaGreen;
            this.btnRecorrer.Font = new System.Drawing.Font("Times New Roman", 15F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRecorrer.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnRecorrer.Location = new System.Drawing.Point(50, 503);
            this.btnRecorrer.Name = "btnRecorrer";
            this.btnRecorrer.Size = new System.Drawing.Size(250, 80);
            this.btnRecorrer.TabIndex = 3;
            this.btnRecorrer.Text = "Recorrer";
            this.btnRecorrer.UseVisualStyleBackColor = false;
            this.btnRecorrer.Click += new System.EventHandler(this.btnRecorrer_Click);
            // 
            // btnAvanzarFase3
            // 
            this.btnAvanzarFase3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAvanzarFase3.BackColor = System.Drawing.Color.SeaGreen;
            this.btnAvanzarFase3.Font = new System.Drawing.Font("Times New Roman", 15F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAvanzarFase3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAvanzarFase3.Location = new System.Drawing.Point(951, 503);
            this.btnAvanzarFase3.Name = "btnAvanzarFase3";
            this.btnAvanzarFase3.Size = new System.Drawing.Size(250, 80);
            this.btnAvanzarFase3.TabIndex = 4;
            this.btnAvanzarFase3.Text = "Avanzar a la Fase 3";
            this.btnAvanzarFase3.UseVisualStyleBackColor = false;
            this.btnAvanzarFase3.Click += new System.EventHandler(this.btnAvanzarFase3_Click);
            // 
            // txtcanal1
            // 
            this.txtcanal1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtcanal1.BackColor = System.Drawing.Color.SeaGreen;
            this.txtcanal1.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.txtcanal1.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcanal1.ForeColor = System.Drawing.SystemColors.MenuText;
            this.txtcanal1.Location = new System.Drawing.Point(12, 69);
            this.txtcanal1.MaxLength = 60;
            this.txtcanal1.Multiline = true;
            this.txtcanal1.Name = "txtcanal1";
            this.txtcanal1.ReadOnly = true;
            this.txtcanal1.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtcanal1.Size = new System.Drawing.Size(1220, 110);
            this.txtcanal1.TabIndex = 9;
            this.txtcanal1.TextChanged += new System.EventHandler(this.txtcanal1_TextChanged);
            // 
            // txtcanal2
            // 
            this.txtcanal2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtcanal2.BackColor = System.Drawing.Color.SeaGreen;
            this.txtcanal2.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.txtcanal2.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcanal2.ForeColor = System.Drawing.SystemColors.MenuText;
            this.txtcanal2.Location = new System.Drawing.Point(12, 215);
            this.txtcanal2.MaxLength = 60;
            this.txtcanal2.Multiline = true;
            this.txtcanal2.Name = "txtcanal2";
            this.txtcanal2.ReadOnly = true;
            this.txtcanal2.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtcanal2.Size = new System.Drawing.Size(1220, 110);
            this.txtcanal2.TabIndex = 8;
            this.txtcanal2.TextChanged += new System.EventHandler(this.txtcanal2_TextChanged);
            // 
            // txtcanal3
            // 
            this.txtcanal3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtcanal3.BackColor = System.Drawing.Color.SeaGreen;
            this.txtcanal3.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.txtcanal3.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcanal3.ForeColor = System.Drawing.SystemColors.MenuText;
            this.txtcanal3.Location = new System.Drawing.Point(12, 365);
            this.txtcanal3.MaxLength = 60;
            this.txtcanal3.Multiline = true;
            this.txtcanal3.Name = "txtcanal3";
            this.txtcanal3.ReadOnly = true;
            this.txtcanal3.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtcanal3.Size = new System.Drawing.Size(1220, 110);
            this.txtcanal3.TabIndex = 7;
            this.txtcanal3.TextChanged += new System.EventHandler(this.txtcanal3_TextChanged);
            // 
            // Canal_1
            // 
            this.Canal_1.AutoSize = true;
            this.Canal_1.Font = new System.Drawing.Font("Times New Roman", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Canal_1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Canal_1.Location = new System.Drawing.Point(13, 41);
            this.Canal_1.Name = "Canal_1";
            this.Canal_1.Size = new System.Drawing.Size(75, 22);
            this.Canal_1.TabIndex = 10;
            this.Canal_1.Text = "Canal 1";
            this.Canal_1.Click += new System.EventHandler(this.Canal_1_Click);
            // 
            // Canal_2
            // 
            this.Canal_2.AutoSize = true;
            this.Canal_2.Font = new System.Drawing.Font("Times New Roman", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Canal_2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Canal_2.Location = new System.Drawing.Point(13, 193);
            this.Canal_2.Name = "Canal_2";
            this.Canal_2.Size = new System.Drawing.Size(75, 22);
            this.Canal_2.TabIndex = 11;
            this.Canal_2.Text = "Canal 2";
            this.Canal_2.Click += new System.EventHandler(this.Canal_2_Click);
            // 
            // Canal_3
            // 
            this.Canal_3.AutoSize = true;
            this.Canal_3.Font = new System.Drawing.Font("Times New Roman", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Canal_3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Canal_3.Location = new System.Drawing.Point(13, 340);
            this.Canal_3.Name = "Canal_3";
            this.Canal_3.Size = new System.Drawing.Size(75, 22);
            this.Canal_3.TabIndex = 12;
            this.Canal_3.Text = "Canal 3";
            this.Canal_3.Click += new System.EventHandler(this.Canal_3_Click);
            // 
            // Fase2txt
            // 
            this.Fase2txt.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Fase2txt.BackColor = System.Drawing.Color.SeaGreen;
            this.Fase2txt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Fase2txt.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.Fase2txt.Font = new System.Drawing.Font("Times New Roman", 27.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Fase2txt.ForeColor = System.Drawing.SystemColors.MenuText;
            this.Fase2txt.Location = new System.Drawing.Point(143, 18);
            this.Fase2txt.MaxLength = 60;
            this.Fase2txt.Multiline = true;
            this.Fase2txt.Name = "Fase2txt";
            this.Fase2txt.ReadOnly = true;
            this.Fase2txt.Size = new System.Drawing.Size(924, 51);
            this.Fase2txt.TabIndex = 13;
            this.Fase2txt.Text = "Encolador de Canales\r\n";
            this.Fase2txt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.Fase2txt.TextChanged += new System.EventHandler(this.Fase2txt_TextChanged);
            // 
            // Panel_Fase3
            // 
            this.Panel_Fase3.BackColor = System.Drawing.Color.SeaGreen;
            this.Panel_Fase3.Controls.Add(this.EjecutarFase3);
            this.Panel_Fase3.Controls.Add(this.btnAvanzarFase4);
            this.Panel_Fase3.Controls.Add(this.colaGuardadosFase3);
            this.Panel_Fase3.Controls.Add(this.colaEliminadosFase3);
            this.Panel_Fase3.Controls.Add(this.guardadosfase3);
            this.Panel_Fase3.Controls.Add(this.eliminadosfase3);
            this.Panel_Fase3.Controls.Add(this.txtFase3);
            this.Panel_Fase3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Panel_Fase3.Location = new System.Drawing.Point(0, 0);
            this.Panel_Fase3.Name = "Panel_Fase3";
            this.Panel_Fase3.Size = new System.Drawing.Size(1249, 595);
            this.Panel_Fase3.TabIndex = 6;
            this.Panel_Fase3.Visible = false;
            // 
            // EjecutarFase3
            // 
            this.EjecutarFase3.BackColor = System.Drawing.Color.SeaGreen;
            this.EjecutarFase3.Font = new System.Drawing.Font("Times New Roman", 15F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EjecutarFase3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.EjecutarFase3.Location = new System.Drawing.Point(31, 359);
            this.EjecutarFase3.Name = "EjecutarFase3";
            this.EjecutarFase3.Size = new System.Drawing.Size(250, 70);
            this.EjecutarFase3.TabIndex = 5;
            this.EjecutarFase3.Text = "Vaciar Canales";
            this.EjecutarFase3.UseVisualStyleBackColor = false;
            this.EjecutarFase3.Click += new System.EventHandler(this.EjecutarFase3_Click);
            // 
            // btnAvanzarFase4
            // 
            this.btnAvanzarFase4.BackColor = System.Drawing.Color.SeaGreen;
            this.btnAvanzarFase4.Font = new System.Drawing.Font("Times New Roman", 15F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAvanzarFase4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAvanzarFase4.Location = new System.Drawing.Point(611, 359);
            this.btnAvanzarFase4.Name = "btnAvanzarFase4";
            this.btnAvanzarFase4.Size = new System.Drawing.Size(250, 70);
            this.btnAvanzarFase4.TabIndex = 6;
            this.btnAvanzarFase4.Text = "Avanzar a Fase 4";
            this.btnAvanzarFase4.UseVisualStyleBackColor = false;
            this.btnAvanzarFase4.Click += new System.EventHandler(this.btnAvanzarFase4_Click);
            // 
            // colaGuardadosFase3
            // 
            this.colaGuardadosFase3.BackColor = System.Drawing.Color.SeaGreen;
            this.colaGuardadosFase3.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.colaGuardadosFase3.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colaGuardadosFase3.ForeColor = System.Drawing.SystemColors.MenuText;
            this.colaGuardadosFase3.Location = new System.Drawing.Point(12, 91);
            this.colaGuardadosFase3.Multiline = true;
            this.colaGuardadosFase3.Name = "colaGuardadosFase3";
            this.colaGuardadosFase3.ReadOnly = true;
            this.colaGuardadosFase3.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.colaGuardadosFase3.Size = new System.Drawing.Size(868, 118);
            this.colaGuardadosFase3.TabIndex = 2;
            this.colaGuardadosFase3.TextChanged += new System.EventHandler(this.colaGuardadosFase3_TextChanged);
            // 
            // colaEliminadosFase3
            // 
            this.colaEliminadosFase3.BackColor = System.Drawing.Color.SeaGreen;
            this.colaEliminadosFase3.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.colaEliminadosFase3.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colaEliminadosFase3.ForeColor = System.Drawing.SystemColors.MenuText;
            this.colaEliminadosFase3.Location = new System.Drawing.Point(12, 234);
            this.colaEliminadosFase3.Multiline = true;
            this.colaEliminadosFase3.Name = "colaEliminadosFase3";
            this.colaEliminadosFase3.ReadOnly = true;
            this.colaEliminadosFase3.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.colaEliminadosFase3.Size = new System.Drawing.Size(868, 118);
            this.colaEliminadosFase3.TabIndex = 4;
            this.colaEliminadosFase3.TextChanged += new System.EventHandler(this.colaEliminadosFase3_TextChanged);
            // 
            // guardadosfase3
            // 
            this.guardadosfase3.AutoSize = true;
            this.guardadosfase3.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guardadosfase3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.guardadosfase3.Location = new System.Drawing.Point(12, 72);
            this.guardadosfase3.Name = "guardadosfase3";
            this.guardadosfase3.Size = new System.Drawing.Size(110, 19);
            this.guardadosfase3.TabIndex = 1;
            this.guardadosfase3.Text = "colaGuardados";
            this.guardadosfase3.Click += new System.EventHandler(this.guardadosfase3_Click);
            // 
            // eliminadosfase3
            // 
            this.eliminadosfase3.AutoSize = true;
            this.eliminadosfase3.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.eliminadosfase3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.eliminadosfase3.Location = new System.Drawing.Point(12, 215);
            this.eliminadosfase3.Name = "eliminadosfase3";
            this.eliminadosfase3.Size = new System.Drawing.Size(114, 19);
            this.eliminadosfase3.TabIndex = 3;
            this.eliminadosfase3.Text = "colaEliminados";
            this.eliminadosfase3.Click += new System.EventHandler(this.eliminadosfase3_Click);
            // 
            // txtFase3
            // 
            this.txtFase3.BackColor = System.Drawing.Color.SeaGreen;
            this.txtFase3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFase3.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.txtFase3.Font = new System.Drawing.Font("Times New Roman", 27.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFase3.ForeColor = System.Drawing.SystemColors.MenuText;
            this.txtFase3.Location = new System.Drawing.Point(143, 18);
            this.txtFase3.Multiline = true;
            this.txtFase3.Name = "txtFase3";
            this.txtFase3.ReadOnly = true;
            this.txtFase3.Size = new System.Drawing.Size(567, 51);
            this.txtFase3.TabIndex = 0;
            this.txtFase3.Text = "Simulador Round-Robin\r\n";
            this.txtFase3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtFase3.TextChanged += new System.EventHandler(this.txtFase3_TextChanged);
            // 
            // panelPortada
            // 
            this.panelPortada.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.panelPortada.Controls.Add(this.portadatxtnombres);
            this.panelPortada.Controls.Add(this.BtnAvanzarFase1);
            this.panelPortada.Controls.Add(this.logoudoportada);
            this.panelPortada.Controls.Add(this.portadatxt2);
            this.panelPortada.Controls.Add(this.portadatxt);
            this.panelPortada.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPortada.Location = new System.Drawing.Point(0, 0);
            this.panelPortada.Name = "panelPortada";
            this.panelPortada.Size = new System.Drawing.Size(1249, 595);
            this.panelPortada.TabIndex = 8;
            // 
            // portadatxtnombres
            // 
            this.portadatxtnombres.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.portadatxtnombres.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.portadatxtnombres.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.portadatxtnombres.Font = new System.Drawing.Font("Times New Roman", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.portadatxtnombres.Location = new System.Drawing.Point(16, 452);
            this.portadatxtnombres.Multiline = true;
            this.portadatxtnombres.Name = "portadatxtnombres";
            this.portadatxtnombres.ReadOnly = true;
            this.portadatxtnombres.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.portadatxtnombres.Size = new System.Drawing.Size(148, 116);
            this.portadatxtnombres.TabIndex = 10;
            this.portadatxtnombres.Text = "Sebastian Guerrero\r\n C.I:31.649.517\r\n\r\nCésar Galvis\r\nC.I:31.841.935\r\n\r\n\r\n\r\n";
            this.portadatxtnombres.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // BtnAvanzarFase1
            // 
            this.BtnAvanzarFase1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnAvanzarFase1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.BtnAvanzarFase1.Font = new System.Drawing.Font("Times New Roman", 15F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnAvanzarFase1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.BtnAvanzarFase1.Location = new System.Drawing.Point(938, 503);
            this.BtnAvanzarFase1.Name = "BtnAvanzarFase1";
            this.BtnAvanzarFase1.Size = new System.Drawing.Size(252, 80);
            this.BtnAvanzarFase1.TabIndex = 9;
            this.BtnAvanzarFase1.Text = "Comenzar Fase 1";
            this.BtnAvanzarFase1.UseVisualStyleBackColor = false;
            this.BtnAvanzarFase1.Click += new System.EventHandler(this.BtnAvanzarFase1_Click);
            // 
            // logoudoportada
            // 
            this.logoudoportada.Image = ((System.Drawing.Image)(resources.GetObject("logoudoportada.Image")));
            this.logoudoportada.Location = new System.Drawing.Point(621, 12);
            this.logoudoportada.Name = "logoudoportada";
            this.logoudoportada.Size = new System.Drawing.Size(148, 149);
            this.logoudoportada.TabIndex = 8;
            this.logoudoportada.TabStop = false;
            this.logoudoportada.Click += new System.EventHandler(this.logoudoportada_Click);
            // 
            // portadatxt2
            // 
            this.portadatxt2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.portadatxt2.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.portadatxt2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.portadatxt2.Font = new System.Drawing.Font("Times New Roman", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.portadatxt2.Location = new System.Drawing.Point(226, 196);
            this.portadatxt2.Multiline = true;
            this.portadatxt2.Name = "portadatxt2";
            this.portadatxt2.ReadOnly = true;
            this.portadatxt2.Size = new System.Drawing.Size(702, 217);
            this.portadatxt2.TabIndex = 1;
            this.portadatxt2.Text = "ARCHIVOS LEONIDA\r\n(PILAS, COLAS Y BICOLAS)\r\n";
            this.portadatxt2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // portadatxt
            // 
            this.portadatxt.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.portadatxt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.portadatxt.Font = new System.Drawing.Font("Times New Roman", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.portadatxt.Location = new System.Drawing.Point(79, 32);
            this.portadatxt.Multiline = true;
            this.portadatxt.Name = "portadatxt";
            this.portadatxt.ReadOnly = true;
            this.portadatxt.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.portadatxt.Size = new System.Drawing.Size(470, 116);
            this.portadatxt.TabIndex = 0;
            this.portadatxt.Text = "UNIVERSIDAD DE ORIENTE\r\nNÚCLEO NUEVA ESPARTA\r\n\r\nESCUELA DE INGENIERÍA Y CIENCIAS " +
    "APLICADAS\r\nDEPARTAMENTO DE INFORMÁTICA\r\nALGORITMOS Y ESTRUTURAS DE DATOS III\r\n\r\n" +
    "";
            this.portadatxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.portadatxt.TextChanged += new System.EventHandler(this.portadatxt_TextChanged);
            // 
            // Panel_Fase4
            // 
            this.Panel_Fase4.BackColor = System.Drawing.Color.SeaGreen;
            this.Panel_Fase4.Controls.Add(this.EliminarcolaEliminadosFase4);
            this.Panel_Fase4.Controls.Add(this.btnAvanzarFase5);
            this.Panel_Fase4.Controls.Add(this.McolaEliminadosFase4);
            this.Panel_Fase4.Controls.Add(this.colaEliminadosFase4);
            this.Panel_Fase4.Controls.Add(this.txtDestructorFase4);
            this.Panel_Fase4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Panel_Fase4.Location = new System.Drawing.Point(0, 0);
            this.Panel_Fase4.Name = "Panel_Fase4";
            this.Panel_Fase4.Size = new System.Drawing.Size(1249, 595);
            this.Panel_Fase4.TabIndex = 9;
            this.Panel_Fase4.Visible = false;
            this.Panel_Fase4.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel_Fase4_Paint);
            // 
            // EliminarcolaEliminadosFase4
            // 
            this.EliminarcolaEliminadosFase4.BackColor = System.Drawing.Color.SeaGreen;
            this.EliminarcolaEliminadosFase4.Font = new System.Drawing.Font("Times New Roman", 15F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EliminarcolaEliminadosFase4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.EliminarcolaEliminadosFase4.Location = new System.Drawing.Point(31, 359);
            this.EliminarcolaEliminadosFase4.Name = "EliminarcolaEliminadosFase4";
            this.EliminarcolaEliminadosFase4.Size = new System.Drawing.Size(250, 70);
            this.EliminarcolaEliminadosFase4.TabIndex = 5;
            this.EliminarcolaEliminadosFase4.Text = "Eliminar colaEliminados";
            this.EliminarcolaEliminadosFase4.UseVisualStyleBackColor = false;
            this.EliminarcolaEliminadosFase4.Click += new System.EventHandler(this.EliminarcolaEliminadosFase4_Click);
            // 
            // btnAvanzarFase5
            // 
            this.btnAvanzarFase5.BackColor = System.Drawing.Color.SeaGreen;
            this.btnAvanzarFase5.Font = new System.Drawing.Font("Times New Roman", 15F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAvanzarFase5.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAvanzarFase5.Location = new System.Drawing.Point(611, 359);
            this.btnAvanzarFase5.Name = "btnAvanzarFase5";
            this.btnAvanzarFase5.Size = new System.Drawing.Size(250, 70);
            this.btnAvanzarFase5.TabIndex = 6;
            this.btnAvanzarFase5.Text = "Avanzar a Fase 5";
            this.btnAvanzarFase5.UseVisualStyleBackColor = false;
            this.btnAvanzarFase5.Click += new System.EventHandler(this.btnAvanzarFase5_Click);
            // 
            // McolaEliminadosFase4
            // 
            this.McolaEliminadosFase4.BackColor = System.Drawing.Color.SeaGreen;
            this.McolaEliminadosFase4.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.McolaEliminadosFase4.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.McolaEliminadosFase4.ForeColor = System.Drawing.SystemColors.MenuText;
            this.McolaEliminadosFase4.Location = new System.Drawing.Point(12, 91);
            this.McolaEliminadosFase4.Multiline = true;
            this.McolaEliminadosFase4.Name = "McolaEliminadosFase4";
            this.McolaEliminadosFase4.ReadOnly = true;
            this.McolaEliminadosFase4.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.McolaEliminadosFase4.Size = new System.Drawing.Size(868, 246);
            this.McolaEliminadosFase4.TabIndex = 2;
            this.McolaEliminadosFase4.TextChanged += new System.EventHandler(this.McolaEliminadosFase4_TextChanged);
            // 
            // colaEliminadosFase4
            // 
            this.colaEliminadosFase4.AutoSize = true;
            this.colaEliminadosFase4.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colaEliminadosFase4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.colaEliminadosFase4.Location = new System.Drawing.Point(12, 72);
            this.colaEliminadosFase4.Name = "colaEliminadosFase4";
            this.colaEliminadosFase4.Size = new System.Drawing.Size(114, 19);
            this.colaEliminadosFase4.TabIndex = 1;
            this.colaEliminadosFase4.Text = "colaEliminados";
            this.colaEliminadosFase4.Click += new System.EventHandler(this.colaEliminadosFase4_Click);
            // 
            // txtDestructorFase4
            // 
            this.txtDestructorFase4.BackColor = System.Drawing.Color.SeaGreen;
            this.txtDestructorFase4.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDestructorFase4.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.txtDestructorFase4.Font = new System.Drawing.Font("Times New Roman", 27.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDestructorFase4.ForeColor = System.Drawing.SystemColors.MenuText;
            this.txtDestructorFase4.Location = new System.Drawing.Point(143, 18);
            this.txtDestructorFase4.Multiline = true;
            this.txtDestructorFase4.Name = "txtDestructorFase4";
            this.txtDestructorFase4.ReadOnly = true;
            this.txtDestructorFase4.Size = new System.Drawing.Size(567, 51);
            this.txtDestructorFase4.TabIndex = 0;
            this.txtDestructorFase4.Text = "Destructor";
            this.txtDestructorFase4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDestructorFase4.TextChanged += new System.EventHandler(this.txtDestructorFase4_TextChanged);
            // 
            // Panel_Fase5
            // 
            this.Panel_Fase5.BackColor = System.Drawing.Color.SeaGreen;
            this.Panel_Fase5.Controls.Add(this.MostrarResumenFase5);
            this.Panel_Fase5.Controls.Add(this.btnAvanzarFase6);
            this.Panel_Fase5.Controls.Add(this.txtResumenFase5);
            this.Panel_Fase5.Controls.Add(this.Resumencartelfase5);
            this.Panel_Fase5.Controls.Add(this.textBox2);
            this.Panel_Fase5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Panel_Fase5.Location = new System.Drawing.Point(0, 0);
            this.Panel_Fase5.Name = "Panel_Fase5";
            this.Panel_Fase5.Size = new System.Drawing.Size(1249, 595);
            this.Panel_Fase5.TabIndex = 10;
            this.Panel_Fase5.Visible = false;
            // 
            // MostrarResumenFase5
            // 
            this.MostrarResumenFase5.BackColor = System.Drawing.Color.SeaGreen;
            this.MostrarResumenFase5.Font = new System.Drawing.Font("Times New Roman", 15F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MostrarResumenFase5.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.MostrarResumenFase5.Location = new System.Drawing.Point(31, 359);
            this.MostrarResumenFase5.Name = "MostrarResumenFase5";
            this.MostrarResumenFase5.Size = new System.Drawing.Size(250, 70);
            this.MostrarResumenFase5.TabIndex = 5;
            this.MostrarResumenFase5.Text = "Mostrar Resumen\r\n";
            this.MostrarResumenFase5.UseVisualStyleBackColor = false;
            this.MostrarResumenFase5.Click += new System.EventHandler(this.MostrarResumenFase5_Click);
            // 
            // btnAvanzarFase6
            // 
            this.btnAvanzarFase6.BackColor = System.Drawing.Color.SeaGreen;
            this.btnAvanzarFase6.Font = new System.Drawing.Font("Times New Roman", 15F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAvanzarFase6.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAvanzarFase6.Location = new System.Drawing.Point(611, 359);
            this.btnAvanzarFase6.Name = "btnAvanzarFase6";
            this.btnAvanzarFase6.Size = new System.Drawing.Size(250, 70);
            this.btnAvanzarFase6.TabIndex = 6;
            this.btnAvanzarFase6.Text = "Avanzar a Fase 6";
            this.btnAvanzarFase6.UseVisualStyleBackColor = false;
            this.btnAvanzarFase6.Click += new System.EventHandler(this.btnAvanzarFase6_Click);
            // 
            // txtResumenFase5
            // 
            this.txtResumenFase5.BackColor = System.Drawing.Color.SeaGreen;
            this.txtResumenFase5.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.txtResumenFase5.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtResumenFase5.ForeColor = System.Drawing.SystemColors.MenuText;
            this.txtResumenFase5.Location = new System.Drawing.Point(12, 124);
            this.txtResumenFase5.Multiline = true;
            this.txtResumenFase5.Name = "txtResumenFase5";
            this.txtResumenFase5.ReadOnly = true;
            this.txtResumenFase5.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtResumenFase5.Size = new System.Drawing.Size(868, 213);
            this.txtResumenFase5.TabIndex = 2;
            // 
            // Resumencartelfase5
            // 
            this.Resumencartelfase5.AutoSize = true;
            this.Resumencartelfase5.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Resumencartelfase5.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Resumencartelfase5.Location = new System.Drawing.Point(364, 94);
            this.Resumencartelfase5.Name = "Resumencartelfase5";
            this.Resumencartelfase5.Size = new System.Drawing.Size(70, 19);
            this.Resumencartelfase5.TabIndex = 1;
            this.Resumencartelfase5.Text = "Resumen";
            // 
            // textBox2
            // 
            this.textBox2.BackColor = System.Drawing.Color.SeaGreen;
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox2.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.textBox2.Font = new System.Drawing.Font("Times New Roman", 27.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.ForeColor = System.Drawing.SystemColors.MenuText;
            this.textBox2.Location = new System.Drawing.Point(143, 18);
            this.textBox2.Multiline = true;
            this.textBox2.Name = "textBox2";
            this.textBox2.ReadOnly = true;
            this.textBox2.Size = new System.Drawing.Size(567, 51);
            this.textBox2.TabIndex = 0;
            this.textBox2.Text = "Constructor de Historias\r\n";
            this.textBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Panel_Fase6
            // 
            this.Panel_Fase6.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Panel_Fase6.Controls.Add(this.descripciondepagina);
            this.Panel_Fase6.Controls.Add(this.botonavanzarfase6);
            this.Panel_Fase6.Controls.Add(this.botonretrocederfase6);
            this.Panel_Fase6.Controls.Add(this.imagenesgtavi);
            this.Panel_Fase6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Panel_Fase6.Location = new System.Drawing.Point(0, 0);
            this.Panel_Fase6.Name = "Panel_Fase6";
            this.Panel_Fase6.Size = new System.Drawing.Size(1249, 595);
            this.Panel_Fase6.TabIndex = 11;
            this.Panel_Fase6.Visible = false;
            this.Panel_Fase6.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel_Fase6_Paint);
            // 
            // descripciondepagina
            // 
            this.descripciondepagina.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.descripciondepagina.BackColor = System.Drawing.SystemColors.InfoText;
            this.descripciondepagina.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.descripciondepagina.Font = new System.Drawing.Font("Times New Roman", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.descripciondepagina.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.descripciondepagina.Location = new System.Drawing.Point(170, 305);
            this.descripciondepagina.Multiline = true;
            this.descripciondepagina.Name = "descripciondepagina";
            this.descripciondepagina.ReadOnly = true;
            this.descripciondepagina.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.descripciondepagina.Size = new System.Drawing.Size(883, 275);
            this.descripciondepagina.TabIndex = 12;
            this.descripciondepagina.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // botonavanzarfase6
            // 
            this.botonavanzarfase6.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.botonavanzarfase6.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.botonavanzarfase6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonavanzarfase6.Font = new System.Drawing.Font("Times New Roman", 15F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botonavanzarfase6.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.botonavanzarfase6.Image = global::WindowsFormsApplication1.Properties.Resources.flecha_avanzar;
            this.botonavanzarfase6.Location = new System.Drawing.Point(716, 356);
            this.botonavanzarfase6.Name = "botonavanzarfase6";
            this.botonavanzarfase6.Size = new System.Drawing.Size(474, 224);
            this.botonavanzarfase6.TabIndex = 11;
            this.botonavanzarfase6.UseVisualStyleBackColor = false;
            this.botonavanzarfase6.Click += new System.EventHandler(this.botonavanzarfase6_Click);
            // 
            // botonretrocederfase6
            // 
            this.botonretrocederfase6.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.botonretrocederfase6.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.botonretrocederfase6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonretrocederfase6.Font = new System.Drawing.Font("Times New Roman", 15F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botonretrocederfase6.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.botonretrocederfase6.Image = global::WindowsFormsApplication1.Properties.Resources.flecha_retroceder;
            this.botonretrocederfase6.Location = new System.Drawing.Point(31, 356);
            this.botonretrocederfase6.Name = "botonretrocederfase6";
            this.botonretrocederfase6.Size = new System.Drawing.Size(474, 224);
            this.botonretrocederfase6.TabIndex = 10;
            this.botonretrocederfase6.UseVisualStyleBackColor = false;
            this.botonretrocederfase6.Click += new System.EventHandler(this.botonretrocederfase6_Click);
            // 
            // imagenesgtavi
            // 
            this.imagenesgtavi.Location = new System.Drawing.Point(79, 18);
            this.imagenesgtavi.Name = "imagenesgtavi";
            this.imagenesgtavi.Size = new System.Drawing.Size(716, 281);
            this.imagenesgtavi.TabIndex = 0;
            this.imagenesgtavi.TabStop = false;
            // 
            // P1D3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(1249, 595);
            this.Controls.Add(this.panel_Fase2);
            this.Controls.Add(this.Panel_Fase6);
            this.Controls.Add(this.Panel_Fase5);
            this.Controls.Add(this.Panel_Fase3);
            this.Controls.Add(this.Panel_Fase4);
            this.Controls.Add(this.panelPortada);
            this.Controls.Add(this.Panel_Fase1);
            this.ForeColor = System.Drawing.SystemColors.ActiveBorder;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "P1D3";
            this.Text = "P1D3";
            this.Panel_Fase1.ResumeLayout(false);
            this.Panel_Fase1.PerformLayout();
            this.panel_Fase2.ResumeLayout(false);
            this.panel_Fase2.PerformLayout();
            this.Panel_Fase3.ResumeLayout(false);
            this.Panel_Fase3.PerformLayout();
            this.panelPortada.ResumeLayout(false);
            this.panelPortada.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoudoportada)).EndInit();
            this.Panel_Fase4.ResumeLayout(false);
            this.Panel_Fase4.PerformLayout();
            this.Panel_Fase5.ResumeLayout(false);
            this.Panel_Fase5.PerformLayout();
            this.Panel_Fase6.ResumeLayout(false);
            this.Panel_Fase6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imagenesgtavi)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtVistaPrevia;
        private System.Windows.Forms.Panel Panel_Fase1;
        private System.Windows.Forms.Button btnCargarArchivo;
        private System.Windows.Forms.Button BtnAvanzarFase2;
        private System.Windows.Forms.Panel panel_Fase2;
        private System.Windows.Forms.Panel Panel_Fase3;
        private System.Windows.Forms.Panel panelPortada;
        private System.Windows.Forms.Button BtnAvanzarFase1;
        private System.Windows.Forms.PictureBox logoudoportada;
        private System.Windows.Forms.TextBox portadatxt2;
        private System.Windows.Forms.TextBox portadatxt;
        private System.Windows.Forms.TextBox txtcanal1;
        private System.Windows.Forms.TextBox txtcanal2;
        private System.Windows.Forms.TextBox txtcanal3;
        private System.Windows.Forms.Button btnAvanzarFase3;
        private System.Windows.Forms.Label Canal_1;
        private System.Windows.Forms.Label Canal_3;
        private System.Windows.Forms.Label Canal_2;
        private System.Windows.Forms.TextBox Fase2txt;
        private System.Windows.Forms.Label fase1lectordearchivos;
        private System.Windows.Forms.Label vistapreviafase1;
        private System.Windows.Forms.Button btnRecorrer;
        private System.Windows.Forms.TextBox txtFase3;
        private System.Windows.Forms.Label guardadosfase3;
        private System.Windows.Forms.TextBox colaGuardadosFase3;
        private System.Windows.Forms.Label eliminadosfase3;
        private System.Windows.Forms.TextBox colaEliminadosFase3;
        private System.Windows.Forms.Button EjecutarFase3;
        private System.Windows.Forms.Button btnAvanzarFase4;
        private System.Windows.Forms.Panel Panel_Fase4;
        private System.Windows.Forms.Button EliminarcolaEliminadosFase4;
        private System.Windows.Forms.Button btnAvanzarFase5;
        private System.Windows.Forms.TextBox McolaEliminadosFase4;
        private System.Windows.Forms.Label colaEliminadosFase4;
        private System.Windows.Forms.TextBox txtDestructorFase4;
        private System.Windows.Forms.Panel Panel_Fase5;
        private System.Windows.Forms.Button MostrarResumenFase5;
        private System.Windows.Forms.Button btnAvanzarFase6;
        private System.Windows.Forms.TextBox txtResumenFase5;
        private System.Windows.Forms.Label Resumencartelfase5;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Panel Panel_Fase6;
        private System.Windows.Forms.Button botonretrocederfase6;
        private System.Windows.Forms.PictureBox imagenesgtavi;
        private System.Windows.Forms.Button botonavanzarfase6;
        private System.Windows.Forms.TextBox descripciondepagina;
        private System.Windows.Forms.TextBox portadatxtnombres;
    }
}