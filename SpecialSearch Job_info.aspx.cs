using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class SpecialSearch_Job_info : System.Web.UI.Page
{
    SqlConnection conn;
    protected void Page_Load(object sender, EventArgs e)
    {
        conn = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=|DataDirectory|\Hotel.mdf;Integrated Security=True");
        conn.Close();
        conn.Open();
        if (!IsPostBack)
        {
            DropDownList1.Items.Add("Select");
            DropDownList1.Items.Add("SelectAll");
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'JOB_INFO'";
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DropDownList1.Items.Add(dr.GetString(0));

            }
            conn.Close();
        }
    }
    
    protected void Button1_Click(object sender, EventArgs e)
    {
        //Spsearch
        try
        {
            conn.Close();
            conn.Open();
            if (DropDownList1.SelectedIndex == 1)
            {

                SqlDataSource1.SelectCommand = "select * from Job_info";
                GridView1.DataSourceID = "SqlDataSource1";
            }
            else
            {
                SqlDataSource1.SelectCommand = "select * from Job_info where " + DropDownList1.SelectedValue.ToString() + "='" + TextBox1.Text + "'";
                GridView1.DataSourceID = "SqlDataSource1";
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
}