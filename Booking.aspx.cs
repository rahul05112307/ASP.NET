using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class Booking : System.Web.UI.Page
{
    SqlConnection conn;
    static int clicknewchk;
    static string bookingid;
    protected void Page_Load(object sender, EventArgs e)
    {
        conn = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=|DataDirectory|\Hotel.mdf;Integrated Security=True");
        conn.Close();
        conn.Open();
        if (!IsPostBack)
        {
            DropDownList1.Items.Add("Select");
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select room_id from room";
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
            cmd.CommandText = "select customer_id from customer";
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
        //to save the record
        try
        {
            //Room Id as foreign key
            int roomid = 0;//0 means id is not foreign key
            conn.Close();
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select room_id from room";
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {

                if (dr.GetString(0) == TextBox2.Text)
                {
                    roomid = 1; //1 means id is  foreign key
                    break;
                }
            }
            //customer id as foreign key
            int custid = 0;   //0 means id is not foreign key
            conn.Close();
            conn.Open();
            cmd = conn.CreateCommand();
            cmd.CommandText = "select customer_id from customer";
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {

                if (dr.GetString(0) == TextBox3.Text)
                {
                    custid = 1; //1 means id is  foreign key
                    break;
                }
            }

            //Check booking id as primary key
            int bookid = 0;////0 means id is primary key
            conn.Close();
            conn.Open();

            cmd = conn.CreateCommand();
            cmd.CommandText = "select booking_id from booking";
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (dr.GetString(0) == TextBox1.Text)
                {
                    bookid = 1; //1 means id is not primary key
                    break;
                }
            }
            if (bookid == 1)
                Response.Write("<script>alert('Id Already Exist')</script>");
            else if (roomid == 0)
                Response.Write("<script>alert('Room ID must present in hotel table')</script>");
            else if (custid == 0)
                Response.Write("<script>alert('Customer ID must present in room_type table')</script>");
            else
            {
                if (clicknewchk == 1 && bookingid==TextBox1.Text )
                {
                    conn.Close();
                    conn.Open();
                    cmd.CommandText = "insert into booking values('" + TextBox1.Text + "','" + TextBox2.Text + "','" + TextBox3.Text + "','" + TextBox4.Text + "','" + TextBox5.Text + "','" + TextBox6.Text + "','" + TextBox7.Text + "','" + TextBox8.Text + "','" + TextBox9.Text + "')";
                    cmd.ExecuteNonQuery();
                    Response.Write("<script>alert('Record saved')</script>");
                    conn.Close();
                    conn.Open();
                    cmd = conn.CreateCommand();
                    cmd.CommandText = "update keygen set booking_id='" + int.Parse(HiddenField1.Value.ToString()) + "'";
                    cmd.ExecuteNonQuery();

                    SqlDataSource1.SelectCommand = "select*from booking";
                    GridView1.DataSourceID = "SqlDataSource1";
                    clicknewchk = 0;
                }
                else
                {
                    Response.Write("<script>alert('At first click at New Button or Please donot change the value of ID')</script>");
                }
            }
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

           int bokid = 0;
            conn.Close();
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select booking_id from booking";
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {

                if (dr.GetString(0) == TextBox1.Text)
                {
                    bokid = 1;
                    break;
                }
            }
            if (bokid == 1)
            {
                conn.Close();
                conn.Open();
                cmd.CommandText = "delete from booking where booking_id='" + TextBox1.Text + "'";
                cmd.ExecuteNonQuery();
                Response.Write("<script>alert('Record delete')</script>");
                SqlDataSource1.SelectCommand = "select*from booking";
                GridView1.DataSourceID = "SqlDataSource1";
            }
            else
                Response.Write("<script>alert('Please Enter the right value')</script>");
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
            int bokid = 0;
            conn.Close();
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select booking_id from booking";
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {

                if (dr.GetString(0) == TextBox1.Text)
                {
                    bokid = 1;
                    break;
                }
            }
            if (bokid == 1)
            {
                conn.Close();
                conn.Open();
                cmd.CommandText = "update booking set room_id='" + TextBox2.Text + "', customer_id='" + TextBox3.Text + "',check_in='" + TextBox4.Text + "', check_out='" + TextBox5.Text + "', phone_no='" + TextBox6.Text + "', reference='" + TextBox7.Text + "', created_date='" + TextBox8.Text + "', created_by='" + TextBox9.Text + "' where booking_id='" + TextBox1.Text + "'";
                cmd.ExecuteNonQuery();
                Response.Write("<script>alert('Record update')</script>");
                SqlDataSource1.SelectCommand = "select*from booking";
                GridView1.DataSourceID = "SqlDataSource1";
            }
            else
                Response.Write("<script>alert('Please Enter the right value')</script>");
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
            cmd.CommandText = "select * from booking";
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
                    TextBox8.Text = dr.GetString(7);
                    TextBox9.Text = dr.GetString(8);
                    f = 1;
                    break;
                }
            }
            if (f == 0)
                Response.Write("<script>alert('booking id does not exsit')</script>");

            SqlDataSource1.SelectCommand = "select * from booking where booking_id='" + TextBox1.Text + "'";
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
            SqlDataSource1.SelectCommand = "select * from booking";
            GridView1.DataSourceID = "SqlDataSource1";
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        //Generate booking id as primary key
        try
        {
            conn.Close();
            conn.Open();
            int booking_id=0;
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select booking_id from keygen";
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {

                booking_id = dr.GetInt32(0) + 1;
            }
            HiddenField1.Value = booking_id.ToString();
            TextBox1.Text = "B" + booking_id.ToString();
            clicknewchk = 1;
            bookingid = TextBox1.Text;
            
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
    protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
    {
        TextBox3.Text = DropDownList2.SelectedValue.ToString();
    }
    protected void Button7_Click(object sender, EventArgs e)
    {
        Response.Redirect("ReportBooking.aspx");
    }
    protected void Button8_Click(object sender, EventArgs e)
    {
        Response.Redirect("Mymenu.aspx");
    }
}