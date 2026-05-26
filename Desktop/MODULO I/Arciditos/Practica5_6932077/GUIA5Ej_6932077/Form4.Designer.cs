namespace GUIA5Ej_6932077
{
    partial class Form4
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
            btnVolverL = new Button();
            btnLimpiairL = new Button();
            label2 = new Label();
            btnIngresarL = new Button();
            txtLibro = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnVolverL
            // 
            btnVolverL.Location = new Point(349, 230);
            btnVolverL.Name = "btnVolverL";
            btnVolverL.Size = new Size(75, 23);
            btnVolverL.TabIndex = 17;
            btnVolverL.Text = "Volver";
            btnVolverL.UseVisualStyleBackColor = true;
            // 
            // btnLimpiairL
            // 
            btnLimpiairL.Location = new Point(136, 230);
            btnLimpiairL.Name = "btnLimpiairL";
            btnLimpiairL.Size = new Size(75, 23);
            btnLimpiairL.TabIndex = 16;
            btnLimpiairL.Text = "Limpiar";
            btnLimpiairL.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(20, 123);
            label2.Name = "label2";
            label2.Size = new Size(132, 21);
            label2.TabIndex = 15;
            label2.Text = "Nombre del libro:";
            // 
            // btnIngresarL
            // 
            btnIngresarL.Location = new Point(20, 230);
            btnIngresarL.Name = "btnIngresarL";
            btnIngresarL.Size = new Size(75, 23);
            btnIngresarL.TabIndex = 14;
            btnIngresarL.Text = "Ingresar";
            btnIngresarL.UseVisualStyleBackColor = true;
            // 
            // txtLibro
            // 
            txtLibro.Location = new Point(166, 125);
            txtLibro.Name = "txtLibro";
            txtLibro.Size = new Size(258, 23);
            txtLibro.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(136, 9);
            label1.Name = "label1";
            label1.Size = new Size(73, 30);
            label1.TabIndex = 12;
            label1.Text = "Libros";
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 267);
            Controls.Add(btnVolverL);
            Controls.Add(btnLimpiairL);
            Controls.Add(label2);
            Controls.Add(btnIngresarL);
            Controls.Add(txtLibro);
            Controls.Add(label1);
            Name = "Form4";
            Text = "Form4";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVolverL;
        private Button btnLimpiairL;
        private Label label2;
        private Button btnIngresarL;
        private TextBox txtLibro;
        private Label label1;
    }
}