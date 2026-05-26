using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OleDb;

namespace CRUD_DOCENTE6932077
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        OleDbConnection conn = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\naiky\Escritorio\Indel_6932077.accdb");
        
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            TextBox1.Text = "";
            TextBox2.Text = "";
            RadioButtonList1.ClearSelection();
            TextBox3.Text = "";
            TextBox4.Text = "";
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            OleDbDataAdapter da = new OleDbDataAdapter("Insert into Estudiantes values ('" + TextBox1.Text + "','" + TextBox2.Text + "','" + RadioButtonList1.SelectedItem.Text + "','" + TextBox3.Text + "','" + TextBox4.Text + "')", conn);
            DataSet ds = new DataSet();
            da.Fill(ds);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Registro Guardado')", true);
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            OleDbDataAdapter da = new OleDbDataAdapter("Update Estudiantes set Nombre='" + TextBox2.Text + "', Genero='" + RadioButtonList1.SelectedItem.Text + "', Email='" + TextBox3.Text + "', Ciudad='" + TextBox4.Text + "' where Id='" + TextBox1.Text + "'", conn);
            DataSet ds = new DataSet();
            da.Fill(ds);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Registro Actualizado')", true);
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            OleDbDataAdapter da = new OleDbDataAdapter("Delete from Estudiantes where Id='" + TextBox1.Text + "'", conn);
            DataSet ds = new DataSet();
            da.Fill(ds);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Registro Eliminado')", true);
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            bool temp = false;
            conn.Open();
            OleDbCommand cmd = new OleDbCommand("Select * from Estudiantes where Id='" + TextBox1.Text.Trim() + "'", conn);
            OleDbDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                TextBox2.Text = dr.GetString(1);
                RadioButtonList1.Text = dr.GetString(2);
                TextBox3.Text = dr.GetString(3);
                TextBox4.Text = dr.GetString(4);
                temp = true;
            }
            if (temp == false)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Estudiante no encontrado')", true);
            }
            conn.Close();

        }

        protected void Button5_Click1(object sender, EventArgs e)
        {

            OleDbDataAdapter da = new OleDbDataAdapter("Select * from Estudiantes", conn);
            DataSet ds = new DataSet();
            da.Fill(ds);
            GridView1.DataSource = ds.Tables[0];
            GridView1.DataBind();
        }
    }
}