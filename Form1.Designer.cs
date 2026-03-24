namespace ASMCentroCostos
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            TextBoxCodigoAlmacen = new TextBox();
            TextBoxCliente = new TextBox();
            TextBoxGenIngresado = new TextBox();
            TextBoxGenFacturado = new TextBox();
            DateTimeFechaAlmacen = new DateTimePicker();
            ComboBoxStatus = new ComboBox();
            dataGridViewCentroCosto = new DataGridView();
            ButtonActualizar = new Button();
            button1 = new Button();
            button2 = new Button();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCentroCosto).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label1.Location = new Point(22, 66);
            label1.Name = "label1";
            label1.Size = new Size(140, 23);
            label1.TabIndex = 0;
            label1.Text = "Codigo Almacen:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label2.Location = new Point(22, 115);
            label2.Name = "label2";
            label2.Size = new Size(67, 23);
            label2.TabIndex = 1;
            label2.Text = "Cliente:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label3.Location = new Point(22, 162);
            label3.Name = "label3";
            label3.Size = new Size(130, 23);
            label3.TabIndex = 2;
            label3.Text = "Fecha Almacen:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label4.Location = new Point(22, 214);
            label4.Name = "label4";
            label4.Size = new Size(61, 23);
            label4.TabIndex = 3;
            label4.Text = "Status:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label5.Location = new Point(779, 72);
            label5.Name = "label5";
            label5.Size = new Size(191, 23);
            label5.TabIndex = 4;
            label5.Text = "Total General Ingresado";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label6.Location = new Point(1031, 72);
            label6.Name = "label6";
            label6.Size = new Size(191, 23);
            label6.TabIndex = 5;
            label6.Text = "Total General Facturado";
            // 
            // TextBoxCodigoAlmacen
            // 
            TextBoxCodigoAlmacen.Location = new Point(168, 65);
            TextBoxCodigoAlmacen.Name = "TextBoxCodigoAlmacen";
            TextBoxCodigoAlmacen.Size = new Size(343, 27);
            TextBoxCodigoAlmacen.TabIndex = 6;
            TextBoxCodigoAlmacen.TextChanged += FiltraCodigoAlmacen;
            // 
            // TextBoxCliente
            // 
            TextBoxCliente.Location = new Point(168, 111);
            TextBoxCliente.Name = "TextBoxCliente";
            TextBoxCliente.Size = new Size(343, 27);
            TextBoxCliente.TabIndex = 7;
            TextBoxCliente.TextChanged += FiltrarCliente;
            // 
            // TextBoxGenIngresado
            // 
            TextBoxGenIngresado.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TextBoxGenIngresado.Location = new Point(779, 111);
            TextBoxGenIngresado.Name = "TextBoxGenIngresado";
            TextBoxGenIngresado.ReadOnly = true;
            TextBoxGenIngresado.Size = new Size(209, 30);
            TextBoxGenIngresado.TabIndex = 8;
            // 
            // TextBoxGenFacturado
            // 
            TextBoxGenFacturado.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TextBoxGenFacturado.Location = new Point(1031, 111);
            TextBoxGenFacturado.Name = "TextBoxGenFacturado";
            TextBoxGenFacturado.ReadOnly = true;
            TextBoxGenFacturado.Size = new Size(234, 30);
            TextBoxGenFacturado.TabIndex = 9;
            // 
            // DateTimeFechaAlmacen
            // 
            DateTimeFechaAlmacen.Location = new Point(168, 158);
            DateTimeFechaAlmacen.Name = "DateTimeFechaAlmacen";
            DateTimeFechaAlmacen.Size = new Size(343, 27);
            DateTimeFechaAlmacen.TabIndex = 10;
            DateTimeFechaAlmacen.ValueChanged += FiltrarXFecha;
            // 
            // ComboBoxStatus
            // 
            ComboBoxStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            ComboBoxStatus.FormattingEnabled = true;
            ComboBoxStatus.Location = new Point(167, 209);
            ComboBoxStatus.Name = "ComboBoxStatus";
            ComboBoxStatus.Size = new Size(344, 28);
            ComboBoxStatus.TabIndex = 11;
            ComboBoxStatus.SelectedIndexChanged += FiltrarCombo;
            // 
            // dataGridViewCentroCosto
            // 
            dataGridViewCentroCosto.AllowUserToAddRows = false;
            dataGridViewCentroCosto.AllowUserToDeleteRows = false;
            dataGridViewCentroCosto.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCentroCosto.Location = new Point(31, 259);
            dataGridViewCentroCosto.Name = "dataGridViewCentroCosto";
            dataGridViewCentroCosto.ReadOnly = true;
            dataGridViewCentroCosto.RowHeadersWidth = 51;
            dataGridViewCentroCosto.Size = new Size(1881, 437);
            dataGridViewCentroCosto.TabIndex = 12;
            dataGridViewCentroCosto.CellDoubleClick += EventosDataGrid;
            // 
            // ButtonActualizar
            // 
            ButtonActualizar.Location = new Point(779, 158);
            ButtonActualizar.Name = "ButtonActualizar";
            ButtonActualizar.Size = new Size(209, 49);
            ButtonActualizar.TabIndex = 13;
            ButtonActualizar.Text = "Actualizar / Borrar Filtros";
            ButtonActualizar.UseVisualStyleBackColor = true;
            ButtonActualizar.Click += ButtonActualizar_Click;
            // 
            // button1
            // 
            button1.Location = new Point(1031, 158);
            button1.Name = "button1";
            button1.Size = new Size(234, 49);
            button1.TabIndex = 14;
            button1.Text = "Exportar Excel";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(517, 66);
            button2.Name = "button2";
            button2.Size = new Size(154, 29);
            button2.TabIndex = 15;
            button2.Text = "Buscar Almacen";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(22, 9);
            label7.Name = "label7";
            label7.Size = new Size(199, 25);
            label7.TabIndex = 16;
            label7.Text = "ASM REFRIGERACION";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 725);
            Controls.Add(label7);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(ButtonActualizar);
            Controls.Add(dataGridViewCentroCosto);
            Controls.Add(ComboBoxStatus);
            Controls.Add(DateTimeFechaAlmacen);
            Controls.Add(TextBoxGenFacturado);
            Controls.Add(TextBoxGenIngresado);
            Controls.Add(TextBoxCliente);
            Controls.Add(TextBoxCodigoAlmacen);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Centro de Costos ASM";
            Load += AjustarForm;
            ((System.ComponentModel.ISupportInitialize)dataGridViewCentroCosto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox TextBoxCodigoAlmacen;
        private TextBox TextBoxCliente;
        private TextBox TextBoxGenIngresado;
        private TextBox TextBoxGenFacturado;
        private DateTimePicker DateTimeFechaAlmacen;
        private ComboBox ComboBoxStatus;
        private DataGridView dataGridViewCentroCosto;
        private Button ButtonActualizar;
        private Button button1;
        private Button button2;
        private Label label7;
    }
}
