namespace DataView
{
    partial class DataGridView
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtcodigo = new TextBox();
            txtprecio = new TextBox();
            txtcantidad = new TextBox();
            txtproducto = new TextBox();
            dvgproductos = new System.Windows.Forms.DataGridView();
            btnagregar = new Button();
            btnlimpiar = new Button();
            btsalir = new Button();
            btneliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)dvgproductos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(21, 20);
            label1.Name = "label1";
            label1.Size = new Size(83, 28);
            label1.TabIndex = 0;
            label1.Text = "Codigo:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(24, 92);
            label2.Name = "label2";
            label2.Size = new Size(76, 28);
            label2.TabIndex = 1;
            label2.Text = "Precio:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(418, 25);
            label3.Name = "label3";
            label3.Size = new Size(103, 28);
            label3.TabIndex = 2;
            label3.Text = "Producto:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(419, 93);
            label4.Name = "label4";
            label4.Size = new Size(101, 28);
            label4.TabIndex = 3;
            label4.Text = "Cantidad:";
            // 
            // txtcodigo
            // 
            txtcodigo.Location = new Point(112, 27);
            txtcodigo.Name = "txtcodigo";
            txtcodigo.Size = new Size(174, 27);
            txtcodigo.TabIndex = 4;
            // 
            // txtprecio
            // 
            txtprecio.Location = new Point(112, 92);
            txtprecio.Name = "txtprecio";
            txtprecio.Size = new Size(174, 27);
            txtprecio.TabIndex = 5;
            // 
            // txtcantidad
            // 
            txtcantidad.Location = new Point(527, 93);
            txtcantidad.Name = "txtcantidad";
            txtcantidad.Size = new Size(174, 27);
            txtcantidad.TabIndex = 6;
            // 
            // txtproducto
            // 
            txtproducto.Location = new Point(527, 25);
            txtproducto.Name = "txtproducto";
            txtproducto.Size = new Size(174, 27);
            txtproducto.TabIndex = 7;
            // 
            // dvgproductos
            // 
            dvgproductos.AllowUserToOrderColumns = true;
            dvgproductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgproductos.Location = new Point(24, 150);
            dvgproductos.Name = "dvgproductos";
            dvgproductos.RowHeadersWidth = 51;
            dvgproductos.Size = new Size(677, 227);
            dvgproductos.TabIndex = 8;
            // 
            // btnagregar
            // 
            btnagregar.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnagregar.Location = new Point(24, 392);
            btnagregar.Name = "btnagregar";
            btnagregar.Size = new Size(133, 81);
            btnagregar.TabIndex = 9;
            btnagregar.Text = "Agregar";
            btnagregar.UseVisualStyleBackColor = true;
            btnagregar.Click += btnagregar_Click_1;
            // 
            // btnlimpiar
            // 
            btnlimpiar.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnlimpiar.Location = new Point(203, 392);
            btnlimpiar.Name = "btnlimpiar";
            btnlimpiar.Size = new Size(133, 81);
            btnlimpiar.TabIndex = 10;
            btnlimpiar.Text = "Limpiar";
            btnlimpiar.UseVisualStyleBackColor = true;
            btnlimpiar.Click += btnlimpiar_Click;
            // 
            // btsalir
            // 
            btsalir.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btsalir.Location = new Point(568, 392);
            btsalir.Name = "btsalir";
            btsalir.Size = new Size(133, 81);
            btsalir.TabIndex = 12;
            btsalir.Text = "Salir";
            btsalir.UseVisualStyleBackColor = true;
            btsalir.Click += btsalir_Click;
            // 
            // btneliminar
            // 
            btneliminar.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btneliminar.Location = new Point(387, 392);
            btneliminar.Name = "btneliminar";
            btneliminar.Size = new Size(133, 81);
            btneliminar.TabIndex = 13;
            btneliminar.Text = "Eliminar";
            btneliminar.UseVisualStyleBackColor = true;
            btneliminar.Click += btneliminar_Click;
            // 
            // DataGridView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 192, 0);
            ClientSize = new Size(726, 496);
            Controls.Add(btneliminar);
            Controls.Add(btsalir);
            Controls.Add(btnlimpiar);
            Controls.Add(btnagregar);
            Controls.Add(dvgproductos);
            Controls.Add(txtproducto);
            Controls.Add(txtcantidad);
            Controls.Add(txtprecio);
            Controls.Add(txtcodigo);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DataGridView";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Uso-de-DataGridView";
            Load += DataGridView_Load;
            ((System.ComponentModel.ISupportInitialize)dvgproductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtcodigo;
        private TextBox txtprecio;
        private TextBox txtcantidad;
        private TextBox txtproducto;
        private System.Windows.Forms.DataGridView dvgproductos;
        private Button btnagregar;
        private Button btnlimpiar;
        private Button btsalir;
        private Button btneliminar;
    }
}