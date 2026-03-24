namespace ASMCentroCostos
{
    partial class ListadoClientes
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
            dataGridViewClientes = new DataGridView();
            label1 = new Label();
            TextBoxCodigoAlmacen = new TextBox();
            label2 = new Label();
            TextBoxAlmacen = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridViewClientes).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewClientes
            // 
            dataGridViewClientes.AllowUserToAddRows = false;
            dataGridViewClientes.AllowUserToDeleteRows = false;
            dataGridViewClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewClientes.Location = new Point(12, 92);
            dataGridViewClientes.Name = "dataGridViewClientes";
            dataGridViewClientes.ReadOnly = true;
            dataGridViewClientes.RowHeadersWidth = 51;
            dataGridViewClientes.Size = new Size(1031, 346);
            dataGridViewClientes.TabIndex = 0;
            dataGridViewClientes.CellDoubleClick += MandarValorForm;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 17);
            label1.Name = "label1";
            label1.Size = new Size(127, 20);
            label1.TabIndex = 1;
            label1.Text = "Codigo Almacen:";
            // 
            // TextBoxCodigoAlmacen
            // 
            TextBoxCodigoAlmacen.Location = new Point(177, 12);
            TextBoxCodigoAlmacen.Name = "TextBoxCodigoAlmacen";
            TextBoxCodigoAlmacen.Size = new Size(243, 27);
            TextBoxCodigoAlmacen.TabIndex = 2;
            TextBoxCodigoAlmacen.TextChanged += FiltrarCodigoAlmacen;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 48);
            label2.Name = "label2";
            label2.Size = new Size(159, 20);
            label2.TabIndex = 1;
            label2.Text = "Descripcion Almacen:";
            // 
            // TextBoxAlmacen
            // 
            TextBoxAlmacen.Location = new Point(177, 45);
            TextBoxAlmacen.Name = "TextBoxAlmacen";
            TextBoxAlmacen.Size = new Size(519, 27);
            TextBoxAlmacen.TabIndex = 2;
            // 
            // ListadoClientes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1078, 450);
            Controls.Add(TextBoxAlmacen);
            Controls.Add(TextBoxCodigoAlmacen);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridViewClientes);
            Name = "ListadoClientes";
            Text = "Almacenes ASM";
            ((System.ComponentModel.ISupportInitialize)dataGridViewClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewClientes;
        private Label label1;
        private TextBox TextBoxCodigoAlmacen;
        private Label label2;
        private TextBox TextBoxAlmacen;
    }
}