using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Data.OleDb;

namespace CRUD_ASP
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\User\Documents\INDEL PRÁCTICA 5.accdb");
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            TextBox1.Text = "";
            TextBox2.Text = "";
            RadioButtonList1.ClearSelection();  //Revisar
            TextBox3.Text = "";
            TextBox4.Text = "";

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            OleDbDataAdapter da = new OleDbDataAdapter("insert into ESTUDIANTES values ('" + TextBox1.Text + "','" + TextBox2.Text + "','" + RadioButtonList1.SelectedItem.Text + "','" + TextBox3.Text + "','" + TextBox4.Text + "')", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Registro Guardado')", true);
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(TextBox1.Text, out int id))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Id inválido')", true);
                return;
            }

            using (var cmd = new OleDbCommand("DELETE FROM ESTUDIANTES WHERE Id = ?", con))
            {
                cmd.Parameters.Add(new OleDbParameter { OleDbType = OleDbType.Integer, Value = id });

                try
                {
                    con.Open();
                    int affected = cmd.ExecuteNonQuery();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage",
                        affected > 0 ? "alert('Registro Eliminado')" : "alert('Registro no encontrado')", true);
                }
                finally
                {
                    con.Close();
                }
            }
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            OleDbDataAdapter da = new OleDbDataAdapter("select * from ESTUDIANTES", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            GridView1.DataSource = ds.Tables[0];
            GridView1.DataBind();   
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(TextBox1.Text.Trim(), out int id))
            {
                Label1.Text = "Id inválido";
                return;
            }

            using (var cmd = new OleDbCommand("SELECT * FROM ESTUDIANTES WHERE Id = ?", con))
            {
                cmd.Parameters.Add(new OleDbParameter { OleDbType = OleDbType.Integer, Value = id });
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        TextBox2.Text = dr.IsDBNull(1) ? "" : dr.GetString(1);
                        RadioButtonList1.ClearSelection();
                        var gender = dr.IsDBNull(2) ? "" : dr.GetString(2);
                        if (!string.IsNullOrEmpty(gender))
                        {
                            var item = RadioButtonList1.Items.FindByText(gender);
                            if (item != null)
                                item.Selected = true;
                        }
                        TextBox3.Text = dr.IsDBNull(3) ? "" : dr.GetString(3);
                        TextBox4.Text = dr.IsDBNull(4) ? "" : dr.GetString(4);
                    }
                    else
                    {
                        Label1.Text = "Estudiante no encontrado";
                    }
                }
                con.Close();
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(TextBox1.Text.Trim(), out int id))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Id inválido')", true);
                return;
            }

            using (var cmd = new OleDbCommand(
                "UPDATE ESTUDIANTES SET Nombre = ?, Genero = ?, Email = ?, Ciudad = ? WHERE Id = ?", con))
            {
                cmd.Parameters.Add(new OleDbParameter { OleDbType = OleDbType.VarChar, Value = TextBox2.Text ?? string.Empty });
                cmd.Parameters.Add(new OleDbParameter { OleDbType = OleDbType.VarChar, Value = (RadioButtonList1.SelectedItem?.Text) ?? string.Empty });
                cmd.Parameters.Add(new OleDbParameter { OleDbType = OleDbType.VarChar, Value = TextBox3.Text ?? string.Empty });
                cmd.Parameters.Add(new OleDbParameter { OleDbType = OleDbType.VarChar, Value = TextBox4.Text ?? string.Empty });
                cmd.Parameters.Add(new OleDbParameter { OleDbType = OleDbType.Integer, Value = id });

                try
                {
                    con.Open();
                    int affected = cmd.ExecuteNonQuery();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage",
                        affected > 0 ? "alert('Registro actualizado')" : "alert('Registro no encontrado')", true);
                }
                finally
                {
                    con.Close();
                }
            }
        }
    }
}