using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class Room : System.Web.UI.Page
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
            cmd.CommandText = "select hotel_code from hotel";
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DropDownList1.Items.Add(dr.GetString(0));

            }
            conn.Close();
        }
        conn = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=|DataDirectory|\Hotel.mdf;Integrated Security=True");
        conn.Close();
        conn.Open(); 
        if (!IsPostBack)
        {
            DropDownList2.Items.Add("Select");
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select room_type_id from room_type";
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DropDownList2.Items.Add(dr.GetString(0));

            }
            conn.Close();
        }
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        //To Save the record
        try
        {
            //Hotel code as foreign key
            int hotelcode = 0;//0 means id is not foreign key
            conn.Close();
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select hotel_code from hotel";
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {

                if (dr.GetString(0) == TextBox2.Text)
                {
                    hotelcode = 1; //1 means id is  foreign key
                    break;
                }
            }
            //Room type id as foreign key
            int roomtypeid = 0;   //0 means id is not foreign key
            conn.Close();
            conn.Open();
            cmd = conn.CreateCommand();
            cmd.CommandText = "select room_type_id from room_type";
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {

                if (dr.GetString(0) == TextBox3.Text)
                {
                    roomtypeid = 1; //1 means id is  foreign key
                    break;
                }
            }

            //Check room id as primary key
            int roomid = 0;////0 means id is primary key
            conn.Close();
            conn.Open();
            cmd = conn.CreateCommand();
            cmd.CommandText = "select room_id from room";
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (dr.GetString(0) == TextBox1.Text)
                {
                    roomid = 1; //1 means id is not primary key
                    break;
                }
            }
            if (roomid == 1)
                Response.Write("<script>alert('Id Already Exist')</script>");
            else if (hotelcode == 0)
                Response.Write("<script>alert('Hotel code must present in hotel table')</script>");
            else if (roomtypeid == 0)
                Response.Write("<script>alert('Room type id must present in room_type table')</script>");
            else
            {
                conn.Close();
                conn.Open();
                cmd.CommandText = "insert into room values('" + TextBox1.Text + "','" + TextBox2.Text + "','" + TextBox3.Text + "','" + TextBox4.Text + "','" + TextBox5.Text + "','" + TextBox6.Text + "','" + TextBox7.Text + "')";
                cmd.ExecuteNonQuery();
                Response.Write("<script>alert('Record saved')</script>");
                SqlDataSource1.SelectCommand = "select*from room";
                GridView1.DataSourceID = "SqlDataSource1";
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
            cmd.CommandText = "update room set hotel_code='" + TextBox2.Text + "', room_type_id ='" + TextBox3.Text + "', total_days='" + TextBox4.Text + "', room_charge='" + TextBox5.Text + "', created_date='" + TextBox6.Text + "', created_by='" + TextBox7.Text + "' where room_id= '" + TextBox1.Text + "'";
            cmd.ExecuteNonQuery();
            Response.Write("<script>alert('Record update')</script>");
            SqlDataSource1.SelectCommand = "select*from room";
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
            cmd.CommandText = "delete from room where room_id='" + TextBox1.Text + "'";
            cmd.ExecuteNonQuery();
            Response.Write("<script>alert('Record delete')</script>");
            SqlDataSource1.SelectCommand = "select*from room";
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
            SqlDataSource1.SelectCommand = "select * from room";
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
            cmd.CommandText = "select * from room";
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
                    TextBox7.Text = dr.GetString(6);
                    f = 1;
                    break;
                }
            }
            if (f == 0)
                Response.Write("<script>alert('room id does not exsit')</script>");

            SqlDataSource1.SelectCommand = "select * from room where room_id='" + TextBox1.Text + "'";
            GridView1.DataSourceID = "SqlDataSource1";
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {

    }
    protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        TextBox2.Text = DropDownList1.SelectedValue.ToString();
    }
    protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
    {
        TextBox3.Text = DropDownList2.SelectedValue.ToString();
    }
    protected void Button7_Click(object sender, EventArgs e)
    {
        Response.Redirect("ReportRoom.aspx");
    }
    protected void Button8_Click(object sender, EventArgs e)
    {
        Response.Redirect("Mymenu.aspx");
    }
}