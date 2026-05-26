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
    public partial class Form2 : Form
    {
        //Variables
        private SqlConnection conn;
        private SqlCommand insert1;
        private string sCn;
        public Form2()
        {
            InitializeComponent();
            Conexion cn = new Conexion();
            cn.conec();
            sCn = cn.cadena;
            conn = new SqlConnection(sCn);
        }

        private void btnIngresarC_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                //Variable insertar
                string insertCliente;
                insertCliente = "INSERT INTO CLIENTES(NombreCliente)";
                insertCliente += " VALUES (@nombreCliente)";
                insert1 = new SqlCommand(insertCliente, conn);
                insert1.Parameters.Add(
                    new SqlParameter("@nombreCliente", SqlDbType.VarChar));
                insert1.Parameters["@nombreCliente"].Value = txtCliente.Text;
                insert1.ExecuteNonQuery();
                txtCliente.Clear();
                MessageBox.Show("Registro ingresado...", "Ingresar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("El registro no fue ingresado porque..." + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }

        private void btnLimpiairC_Click(object sender, EventArgs e)
        {
            txtCliente.Clear();
        }

        private void btnVolverC_Click(object sender, EventArgs e)
        {
            Form1 formu1 = new Form1();
            formu1.Show();
            this.Hide();
        }

        private void btnEliminarC_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                // Eliminamos filtrando por el campo NombreCliente
                string deleteCliente = "DELETE FROM CLIENTES WHERE NombreCliente = @nombreCliente";
                SqlCommand cmdDel = new SqlCommand(deleteCliente, conn);

                // Tomamos el valor de la caja de texto del diseño
                cmdDel.Parameters.Add(new SqlParameter("@nombreCliente", SqlDbType.VarChar));
                cmdDel.Parameters["@nombreCliente"].Value = txtCliente.Text;

                int filas = cmdDel.ExecuteNonQuery();

                if (filas > 0)
                {
                    MessageBox.Show("Cliente eliminado correctamente...", "Eliminar",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtCliente.Clear(); // Limpiamos la caja de texto
                }
                else
                {
                    MessageBox.Show("No se encontró ningún cliente con ese nombre.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar. Verifique que el cliente no tenga pedidos asociados.\nDetalle: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }
    }
}
