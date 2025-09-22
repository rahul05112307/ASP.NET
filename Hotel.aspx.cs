using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class Hotel : System.Web.UI.Page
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
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select emp_id from emp_info";
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DropDownList1.Items.Add(dr.GetString(0));

            }
            conn.Close();
        }
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        //to save the record
        try
        {
            //Emp id as foreign key
            int empid = 0;//0 means id is not foreign key
            conn.Close();
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select hotel_code from hotel";
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {

                if (dr.GetString(0) == TextBox2.Text)
                {
                    empid = 1; //1 means id is  foreign key
                    break;
                }
            }
            int hotelcode = 0;
            conn.Close();
            conn.Open();
            cmd.CommandText = "select hotel_code from hotel";
             dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (TextBox1.Text == dr.GetString(0))
                {
                    hotelcode = 1;
                    break;
                }
            }
            if (hotelcode == 1)
                Response.Write("<script>alert('Booking id already exist')</script>");
            else if(empid==0)
                Response.Write("<script>alert('emp id must present in emp info table')</script>");
            else
            {
                conn.Close();
                conn.Open();
                cmd.CommandText = "insert into hotel values('" + TextBox1.Text + "','" + TextBox2.Text + "','" + TextBox3.Text + "','" + TextBox4.Text + "','" + TextBox5.Text + "','" + TextBox6.Text + "')";
                cmd.ExecuteNonQuery();
                Response.Write("<script>alert('Record saved')</script>");
            }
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
            cmd.CommandText = "update hotel set emp_id='" + TextBox2.Text + "', location ='" + TextBox3.Text + "', hotel_name='" + TextBox4.Text + "', created_date='" + TextBox5.Text + "', created_by='" + TextBox6.Text + "' where hotel_code= '" + TextBox1.Text + "'";
            cmd.ExecuteNonQuery();
            Response.Write("<script>alert('Record update')</script>");
            SqlDataSource1.SelectCommand = "select*from hotel";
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
            cmd.CommandText = "delete from hotel where hotel_code='" + TextBox1.Text + "'";
            cmd.ExecuteNonQuery();
            Response.Write("<script>alert('Record delete')</script>");
            SqlDataSource1.SelectCommand = "select*from hotel";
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
            SqlDataSource1.SelectCommand = "select * from hotel";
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
            cmd.CommandText = "select * from hotel";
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
                Response.Write("<script>alert('hotel id does not exsit')</script>");

            SqlDataSource1.SelectCommand = "select * from hotel where hotel_code='" + TextBox1.Text + "'";
            GridView1.DataSourceID = "SqlDataSource1";
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        TextBox2.Text = DropDownList1.SelectedValue.ToString();
    }
    protected void Button8_Click(object sender, EventArgs e)
    {
        Response.Redirect("Mymenu.aspx");
    }
    protected void Button7_Click(object sender, EventArgs e)
    {
        Response.Redirect("ReportHotel.aspx");
    }
}