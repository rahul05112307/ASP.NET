using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class Room_type : System.Web.UI.Page
{
        SqlConnection conn;
    protected void Page_Load(object sender, EventArgs e)
    {
        conn=new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=|DataDirectory|\Hotel.mdf;Integrated Security=True");
        if (conn.State == ConnectionState.Open)
        {
            conn.Close();
        }
        conn.Open();
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        //to save the record
        try
        {
            conn.Close();
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "insert into room_type values('" + TextBox1.Text + "','" + TextBox2.Text + "','" + TextBox3.Text + "','" + TextBox4.Text + "','" + TextBox5.Text + "','" + TextBox6.Text + "')";
            cmd.ExecuteNonQuery();
            Response.Write("<script>alert('Record saved')</script>");
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    protected void Button3_Click(object sender, EventArgs e)
    {
        //to update the record
        try
        {
            conn.Close();
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "update room_type set no_of_bed='" + TextBox2.Text + "', type_name ='" + TextBox3.Text + "', status='" + TextBox4.Text + "', created_date='" + TextBox5.Text + "', created_by='" + TextBox6.Text + "' where room_type_id= '" + TextBox1.Text + "'";
            cmd.ExecuteNonQuery();
            Response.Write("<script>alert('Record update')</script>");
            SqlDataSource1.SelectCommand = "select*from room_type";
            GridView1.DataSourceID = "SqlDataSource1";
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    protected void Button4_Click(object sender, EventArgs e)
    {
        //to delete the record
        try
        {
            conn.Close();
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "delete from room_type where room_type_id='" + TextBox1.Text + "'";
            cmd.ExecuteNonQuery();
            Response.Write("<script>alert('Record delete')</script>");
            SqlDataSource1.SelectCommand = "select*from room_type";
            GridView1.DataSourceID = "SqlDataSource1";
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    protected void Button5_Click(object sender, EventArgs e)
    {
        //allsearch
        try
        {
            conn.Close();
            conn.Open();
            SqlDataSource1.SelectCommand = "select * from room_type";
            GridView1.DataSourceID = "SqlDataSource1";
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    protected void Button6_Click(object sender, EventArgs e)
    {
        //psearch
        try
        {
            int f = 0;
            conn.Close();
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select * from room_type";
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (TextBox1.Text == dr.GetString(0))
                {
                    TextBox2.Text = dr.GetString(1);
                    TextBox3.Text = dr.GetString(2);
                    TextBox4.Text = dr.GetString(3);
                    TextBox5.Text = dr.GetString(4);
                    TextBox6.Text = dr.GetString(5);
                    f = 1;
                    break;
                }
            }
            if (f == 0)
                Response.Write("<script>alert('room_type id does not exsit')</script>");

            SqlDataSource1.SelectCommand = "select * from room_type where room_type_id='" + TextBox1.Text + "'";
            GridView1.DataSourceID = "SqlDataSource1";
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    protected void Button7_Click(object sender, EventArgs e)
    {
        Response.Redirect("ReportRoom_type.aspx");
    }
    protected void Button8_Click(object sender, EventArgs e)
    {
        Response.Redirect("Mymenu.aspx");
    }
}