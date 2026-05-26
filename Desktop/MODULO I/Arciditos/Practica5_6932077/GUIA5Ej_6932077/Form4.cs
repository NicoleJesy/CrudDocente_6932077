using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace GUIA5Ej_6932077
{
    public partial class Form4 : Form
    {
        //Variables
        private SqlConnection conn;
        private SqlCommand insert1;
        private string sCn;

        public Form4()
        {
            InitializeComponent();

            Conexion cn = new Conexion();
            cn.conec();
            sCn = cn.cadena;
            conn = new SqlConnection(sCn);
        }

        private void btnIngresarL_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                //Variable insertar
                string insertLibro;
                insertLibro = "INSERT INTO LIBROS(NombreLibro)";
                insertLibro += " VALUES (@nombreLibro)";
                insert1 = new SqlCommand(insertLibro, conn);
                insert1.Parameters.Add(
                    new SqlParameter("@nombreLibro", SqlDbType.VarChar));
                insert1.Parameters["@nombreLibro"].Value = txtLibro.Text;
                insert1.ExecuteNonQuery();
                txtLibro.Clear();
                MessageBox.Show("Libro ingresado...", "Ingresar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("El Libro no fue ingresado porque..." + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnLimpiairL_Click(object sender, EventArgs e)
        {
            txtLibro.Clear();
        }

        private void btnVolverL_Click(object sender, EventArgs e)
        {
            Form1 formu1 = new Form1();
            formu1.Show();
            this.Hide();
        }
    }
}
