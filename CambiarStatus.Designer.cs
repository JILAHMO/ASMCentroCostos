namespace ASMCentroCostos
{
    partial class CambiarStatus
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
            ComboBoxStatus = new ComboBox();
            button1 = new Button();
            TextBoxCidalmacen = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 54);
            label1.Name = "label1";
            label1.Size = new Size(99, 20);
            label1.TabIndex = 0;
            label1.Text = "Nuevo Status:";
            // 
            // ComboBoxStatus
            // 
            ComboBoxStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            ComboBoxStatus.FormattingEnabled = true;
            ComboBoxStatus.Location = new Point(117, 51);
            ComboBoxStatus.Name = "ComboBoxStatus";
            ComboBoxStatus.Size = new Size(236, 28);
            ComboBoxStatus.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(167, 85);
            button1.Name = "button1";
            button1.Size = new Size(109, 48);
            button1.TabIndex = 2;
            button1.Text = "Guardar";
            button1.UseVisualStyleBackColor = true;
            // 
            // TextBoxCidalmacen
            // 
            TextBoxCidalmacen.Location = new Point(12, 12);
            TextBoxCidalmacen.Name = "TextBoxCidalmacen";
            TextBoxCidalmacen.Size = new Size(110, 27);
            TextBoxCidalmacen.TabIndex = 3;
            TextBoxCidalmacen.Visible = false;
            // 
            // CambiarStatus
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(387, 156);
            Controls.Add(TextBoxCidalmacen);
            Controls.Add(button1);
            Controls.Add(ComboBoxStatus);
            Controls.Add(label1);
            Name = "CambiarStatus";
            Text = "Cambiar Status";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox ComboBoxStatus;
        private Button button1;
        private TextBox TextBoxCidalmacen;
    }
}