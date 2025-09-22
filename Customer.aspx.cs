using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class _Default : System.Web.UI.Page
{
        SqlConnection conn;
        static int clicknewchk;
        static string customerid;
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
            if (clicknewchk == 1 && customerid==TextBox1.Text )
            {
            conn.Close();
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "insert into customer values('" + TextBox1.Text + "','" + TextBox2.Text + "','" + TextBox3.Text + "','" + TextBox4.Text + "','" + TextBox5.Text + "','" + TextBox6.Text + "','" + TextBox7.Text + "','" + TextBox8.Text + "','" + TextBox9.Text + "')";
            cmd.ExecuteNonQuery();
            Response.Write("<script>alert('Record saved')</script>");
            conn.Close();
            conn.Open();
            cmd = conn.CreateCommand();
            cmd.CommandText = "update keygen set customer_id='" + int.Parse(HiddenField1.Value.ToString()) + "'";
            cmd.ExecuteNonQuery();

            SqlDataSource1.SelectCommand = "select*from customer";
            GridView1.DataSourceID = "SqlDataSource1";
            clicknewchk = 0;
            }
            else
            {
                Response.Write("<script>alert('At first click at New Button or Please donot change the value of ID')</script>");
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
        { int custid = 0;
            conn.Close();
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select customer_id from customer";
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {

                if (dr.GetString(0) == TextBox1.Text)
                {
                    custid = 1;
                    break;
                }
            }
            if (custid == 1)
            {
                conn.Close();
                conn.Open();
                cmd.CommandText = "update customer set customer_name='" + TextBox2.Text + "', address='" + TextBox3.Text + "', mob_no='" + TextBox4.Text + "', dob='" + TextBox5.Text + "', gender='" + TextBox6.Text + "', marital_status='" + TextBox7.Text + "', created_date='" + TextBox8.Text + "', created_by='" + TextBox9.Text + "' where customer_id= '" + TextBox1.Text + "'";
                cmd.ExecuteNonQuery();
                Response.Write("<script>alert('Record update')</script>");
                SqlDataSource1.SelectCommand = "select*from customer";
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
    protected void Button4_Click(object sender, EventArgs e)
    {
        //to delete the record
        try
        {
            int custid = 0;
            conn.Close();
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select customer_id from customer";
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {

                if (dr.GetString(0) == TextBox1.Text)
                {
                    custid = 1;
                    break;
                }
            }
            if (custid == 1)
            {
                conn.Close();
                conn.Open();
                cmd.CommandText = "delete from customer where customer_id='" + TextBox1.Text + "'";
                cmd.ExecuteNonQuery();
                Response.Write("<script>alert('Record delete')</script>");
                SqlDataSource1.SelectCommand = "select*from customer";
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
    protected void Button5_Click(object sender, EventArgs e)
    {
        //allsearch
        try
        {
            conn.Close();
            conn.Open();
            SqlDataSource1.SelectCommand = "select * from customer";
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
            cmd.CommandText = "select * from customer";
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
                Response.Write("<script>alert('customer id does not exsit')</script>");

            SqlDataSource1.SelectCommand = "select * from customer where customer_id='" + TextBox1.Text + "'";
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
            int customer_id = 0;
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select customer_id from keygen";
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {

                customer_id = dr.GetInt32(0) + 1;
            }
            HiddenField1.Value = customer_id.ToString();
            TextBox1.Text = "C" + customer_id.ToString();
            clicknewchk = 1;
            customerid = TextBox1.Text;

        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    protected void Button7_Click(object sender, EventArgs e)
    {
        Response.Redirect("ReportCustomer.aspx");
    }
    protected void Button8_Click(object sender, EventArgs e)
    {
        Response.Redirect("Mymenu.aspx");
    }
}