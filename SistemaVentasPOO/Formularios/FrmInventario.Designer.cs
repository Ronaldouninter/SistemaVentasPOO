namespace SistemaVentasPOO.Formularios
{
    partial class FrmInventario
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
            this.label1 = new System.Windows.Forms.Label();
            this.btnOrdenarNombre = new System.Windows.Forms.Button();
            this.btnOrdenarPrecio = new System.Windows.Forms.Button();
            this.btnStockBajo = new System.Windows.Forms.Button();
            this.btnBuscarId = new System.Windows.Forms.Button();
            this.txtId = new System.Windows.Forms.TextBox();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnTodos = new System.Windows.Forms.Button();
            this.dgvInventario = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventario)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(122, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(481, 44);
            this.label1.TabIndex = 1;
            this.label1.Text = "REGISTROS DE MECÁNICOS";
            // 
            // btnOrdenarNombre
            // 
            this.btnOrdenarNombre.Location = new System.Drawing.Point(197, 213);
            this.btnOrdenarNombre.Name = "btnOrdenarNombre";
            this.btnOrdenarNombre.Size = new System.Drawing.Size(151, 47);
            this.btnOrdenarNombre.TabIndex = 28;
            this.btnOrdenarNombre.Text = "Ordenar Nombre";
            this.btnOrdenarNombre.UseVisualStyleBackColor = true;
            this.btnOrdenarNombre.Click += new System.EventHandler(this.btnOrdenarNombre_Click);
            // 
            // btnOrdenarPrecio
            // 
            this.btnOrdenarPrecio.Location = new System.Drawing.Point(354, 213);
            this.btnOrdenarPrecio.Name = "btnOrdenarPrecio";
            this.btnOrdenarPrecio.Size = new System.Drawing.Size(151, 47);
            this.btnOrdenarPrecio.TabIndex = 27;
            this.btnOrdenarPrecio.Text = "Ordenar Precio";
            this.btnOrdenarPrecio.UseVisualStyleBackColor = true;
            this.btnOrdenarPrecio.Click += new System.EventHandler(this.btnOrdenarPrecio_Click);
            // 
            // btnStockBajo
            // 
            this.btnStockBajo.Location = new System.Drawing.Point(35, 213);
            this.btnStockBajo.Name = "btnStockBajo";
            this.btnStockBajo.Size = new System.Drawing.Size(151, 47);
            this.btnStockBajo.TabIndex = 26;
            this.btnStockBajo.Text = "Stock Bajo";
            this.btnStockBajo.UseVisualStyleBackColor = true;
            this.btnStockBajo.Click += new System.EventHandler(this.btnStockBajo_Click);
            // 
            // btnBuscarId
            // 
            this.btnBuscarId.Location = new System.Drawing.Point(574, 138);
            this.btnBuscarId.Name = "btnBuscarId";
            this.btnBuscarId.Size = new System.Drawing.Size(125, 41);
            this.btnBuscarId.TabIndex = 25;
            this.btnBuscarId.Text = "Buscar Id";
            this.btnBuscarId.UseVisualStyleBackColor = true;
            this.btnBuscarId.Click += new System.EventHandler(this.btnBuscarId_Click);
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(207, 137);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(361, 26);
            this.txtId.TabIndex = 21;
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(207, 91);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(464, 26);
            this.txtBuscar.TabIndex = 20;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(22, 138);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(164, 25);
            this.label3.TabIndex = 16;
            this.label3.Text = "Id del Producto:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(22, 92);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(178, 25);
            this.label2.TabIndex = 15;
            this.label2.Text = "Buscar Producto:";
            // 
            // btnTodos
            // 
            this.btnTodos.Location = new System.Drawing.Point(511, 213);
            this.btnTodos.Name = "btnTodos";
            this.btnTodos.Size = new System.Drawing.Size(151, 47);
            this.btnTodos.TabIndex = 29;
            this.btnTodos.Text = "Mostrar Todos";
            this.btnTodos.UseVisualStyleBackColor = true;
            this.btnTodos.Click += new System.EventHandler(this.btnTodos_Click);
            // 
            // dgvInventario
            // 
            this.dgvInventario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInventario.Location = new System.Drawing.Point(12, 288);
            this.dgvInventario.Name = "dgvInventario";
            this.dgvInventario.RowHeadersWidth = 62;
            this.dgvInventario.RowTemplate.Height = 28;
            this.dgvInventario.Size = new System.Drawing.Size(687, 150);
            this.dgvInventario.TabIndex = 30;
            // 
            // FrmInventario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(711, 450);
            this.Controls.Add(this.dgvInventario);
            this.Controls.Add(this.btnTodos);
            this.Controls.Add(this.btnOrdenarNombre);
            this.Controls.Add(this.btnOrdenarPrecio);
            this.Controls.Add(this.btnStockBajo);
            this.Controls.Add(this.btnBuscarId);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FrmInventario";
            this.Text = "FrmInventario";
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventario)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnOrdenarNombre;
        private System.Windows.Forms.Button btnOrdenarPrecio;
        private System.Windows.Forms.Button btnStockBajo;
        private System.Windows.Forms.Button btnBuscarId;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnTodos;
        private System.Windows.Forms.DataGridView dgvInventario;
    }
}