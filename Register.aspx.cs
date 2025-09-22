using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class Register : System.Web.UI.Page
{
    SqlConnection conn;
    protected void Page_Load(object sender, EventArgs e)
    {
        conn = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=|DataDirectory|\Hotel.mdf;Integrated Security=True");
        conn.Close();
        conn.Open();
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            int logid = 0;
            conn.Close();
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select id from Login";
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (dr.GetString(0) == TextBox1.Text)
                {
                    logid = 1;
                    break;
                }
            }
            if (logid == 1)
                Response.Write("<script>alert('Id Already Exist')</script>");
            else
            {
                conn.Close();
                conn.Open();
                cmd.CommandText = "insert into Login values('" + TextBox1.Text + "','" + TextBox2.Text + "')";
                cmd.ExecuteNonQuery();
                Response.Write("<script>alert('Record saved')</script>");
            }  
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
}