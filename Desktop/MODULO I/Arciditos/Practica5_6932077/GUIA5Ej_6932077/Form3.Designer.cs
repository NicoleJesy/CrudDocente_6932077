namespace GUIA5Ej_6932077
{
    partial class Form3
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
            btnVolverP = new Button();
            btnLimpiarP = new Button();
            lbNombreC = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            btnIngresarP = new Button();
            dTime1 = new DateTimePicker();
            nUDcant = new NumericUpDown();
            cbCliente = new ComboBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)nUDcant).BeginInit();
            SuspendLayout();
            // 
            // btnVolverP
            // 
            btnVolverP.Location = new Point(513, 299);
            btnVolverP.Name = "btnVolverP";
            btnVolverP.Size = new Size(75, 23);
            btnVolverP.TabIndex = 23;
            btnVolverP.Text = "Volver";
            btnVolverP.UseVisualStyleBackColor = true;
            // 
            // btnLimpiarP
            // 
            btnLimpiarP.Location = new Point(132, 299);
            btnLimpiarP.Name = "btnLimpiarP";
            btnLimpiarP.Size = new Size(75, 23);
            btnLimpiarP.TabIndex = 22;
            btnLimpiarP.Text = "Limpiar";
            btnLimpiarP.UseVisualStyleBackColor = true;
            // 
            // lbNombreC
            // 
            lbNombreC.AutoSize = true;
            lbNombreC.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbNombreC.Location = new Point(399, 129);
            lbNombreC.Name = "lbNombreC";
            lbNombreC.Size = new Size(43, 17);
            lbNombreC.TabIndex = 21;
            lbNombreC.Text = "label6";
            lbNombreC.Visible = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(344, 98);
            label5.Name = "label5";
            label5.Size = new Size(60, 17);
            label5.TabIndex = 20;
            label5.Text = "Nombre:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(24, 227);
            label4.Name = "label4";
            label4.Size = new Size(41, 17);
            label4.TabIndex = 19;
            label4.Text = "Fecha";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(24, 165);
            label3.Name = "label3";
            label3.Size = new Size(119, 17);
            label3.TabIndex = 18;
            label3.Text = "Cantidad de libros:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(24, 98);
            label2.Name = "label2";
            label2.Size = new Size(66, 17);
            label2.TabIndex = 17;
            label2.Text = "ID Cliente:";
            // 
            // btnIngresarP
            // 
            btnIngresarP.Location = new Point(13, 299);
            btnIngresarP.Name = "btnIngresarP";
            btnIngresarP.Size = new Size(75, 23);
            btnIngresarP.TabIndex = 16;
            btnIngresarP.Text = "Ingresar";
            btnIngresarP.UseVisualStyleBackColor = true;
            // 
            // dTime1
            // 
            dTime1.Location = new Point(132, 221);
            dTime1.Name = "dTime1";
            dTime1.Size = new Size(229, 23);
            dTime1.TabIndex = 15;
            // 
            // nUDcant
            // 
            nUDcant.Location = new Point(149, 165);
            nUDcant.Name = "nUDcant";
            nUDcant.Size = new Size(70, 23);
            nUDcant.TabIndex = 14;
            // 
            // cbCliente
            // 
            cbCliente.FormattingEnabled = true;
            cbCliente.Location = new Point(132, 97);
            cbCliente.Name = "cbCliente";
            cbCliente.Size = new Size(70, 23);
            cbCliente.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(224, 9);
            label1.Name = "label1";
            label1.Size = new Size(104, 32);
            label1.TabIndex = 12;
            label1.Text = "Pedidos";
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(607, 347);
            Controls.Add(btnVolverP);
            Controls.Add(btnLimpiarP);
            Controls.Add(lbNombreC);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnIngresarP);
            Controls.Add(dTime1);
            Controls.Add(nUDcant);
            Controls.Add(cbCliente);
            Controls.Add(label1);
            Name = "Form3";
            Text = "Form3";
            ((System.ComponentModel.ISupportInitialize)nUDcant).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVolverP;
        private Button btnLimpiarP;
        private Label lbNombreC;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button btnIngresarP;
        private DateTimePicker dTime1;
        private NumericUpDown nUDcant;
        private ComboBox cbCliente;
        private Label label1;
    }
}