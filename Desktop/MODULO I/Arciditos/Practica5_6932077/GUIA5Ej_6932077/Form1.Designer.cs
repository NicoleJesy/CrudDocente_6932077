namespace GUIA5Ej_6932077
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
            btnLibros = new Button();
            btnPedidos = new Button();
            btnClientes = new Button();
            btnGenerar = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnLibros
            // 
            btnLibros.Location = new Point(34, 151);
            btnLibros.Name = "btnLibros";
            btnLibros.Size = new Size(75, 23);
            btnLibros.TabIndex = 14;
            btnLibros.Text = "Libros";
            btnLibros.UseVisualStyleBackColor = true;
            // 
            // btnPedidos
            // 
            btnPedidos.Location = new Point(34, 216);
            btnPedidos.Name = "btnPedidos";
            btnPedidos.Size = new Size(75, 23);
            btnPedidos.TabIndex = 13;
            btnPedidos.Text = "Pedidos";
            btnPedidos.UseVisualStyleBackColor = true;
            // 
            // btnClientes
            // 
            btnClientes.Location = new Point(34, 274);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(75, 23);
            btnClientes.TabIndex = 12;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = true;
            // 
            // btnGenerar
            // 
            btnGenerar.Location = new Point(34, 54);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(75, 23);
            btnGenerar.TabIndex = 11;
            btnGenerar.Text = "Generar";
            btnGenerar.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(138, 31);
            label1.Name = "label1";
            label1.Size = new Size(186, 64);
            label1.TabIndex = 10;
            label1.Text = "Base de datos\r\nGenerada en C#";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(329, 326);
            Controls.Add(btnLibros);
            Controls.Add(btnPedidos);
            Controls.Add(btnClientes);
            Controls.Add(btnGenerar);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLibros;
        private Button btnPedidos;
        private Button btnClientes;
        private Button btnGenerar;
        private Label label1;
    }
}
