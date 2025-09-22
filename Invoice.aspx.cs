using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class Invoice : System.Web.UI.Page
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
            cmd.CommandText = "select customer_id from customer";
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
            cmd.CommandText = "select booking_id from booking";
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
            //Customer id as foreign key
            int custid = 0;//0 means id is not foreign key
            conn.Close();
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select customer_id from customer";
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {

                if (dr.GetString(0) == TextBox2.Text)
                {
                    custid = 1; //1 means id is  foreign key
                    break;
                }
            }
            int bookid = 0;
            conn.Close();
            conn.Open();
            cmd.CommandText = "select booking_id from booking";
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (TextBox3.Text == dr.GetString(0))
                {
                    bookid = 1;
                    break;
                }
            }
            int invid = 0;
            conn.Close();
            conn.Open();
            cmd.CommandText = "select invoice_id from invoice";
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (TextBox1.Text == dr.GetString(0))
                {
                    invid = 1;
                    break;
                }
            }
            if (invid == 1)
                Response.Write("<script>alert('invoice id already exist ❌')</script>");
            else if (custid == 0)
                Response.Write("<script>alert('customer id must present in emp info table❌')</script>");
            else if (bookid == 0)
                Response.Write("<script>alert('booking id must present in emp info table❌')</script>");
            else
            {
                conn.Close();
                conn.Open();
                cmd.CommandText = "insert into invoice values('" + TextBox1.Text + "','" + TextBox2.Text + "','" + TextBox3.Text + "','" + TextBox4.Text + "','" + TextBox5.Text + "','" + TextBox6.Text + "','" + TextBox7.Text + "')";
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
            cmd.CommandText = "update invoice set customer_id='" + TextBox2.Text + "', booking_id ='" + TextBox3.Text + "', discount='" + TextBox4.Text + "', gst='" + TextBox5.Text + "', created_date='" + TextBox6.Text + "', created_by='" + TextBox7.Text + "' where invoice_id= '" + TextBox1.Text + "'";
            cmd.ExecuteNonQuery();
            Response.Write("<script>alert('Record update')</script>");
            SqlDataSource1.SelectCommand = "select*from invoice";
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
            cmd.CommandText = "delete from invoice where invoice_id='" + TextBox1.Text + "'";
            cmd.ExecuteNonQuery();
            Response.Write("<script>alert('Record delete')</script>");
            SqlDataSource1.SelectCommand = "select*from invoice";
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
            SqlDataSource1.SelectCommand = "select * from invoice";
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
            cmd.CommandText = "select * from invoice";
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
                Response.Write("<script>alert('invoice id does not exsit')</script>");

            SqlDataSource1.SelectCommand = "select * from invoice where invoice_id='" + TextBox1.Text + "'";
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
    protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
    {
        TextBox3.Text = DropDownList2.SelectedValue.ToString();
    }
    protected void Button7_Click(object sender, EventArgs e)
    {
        Response.Redirect("ReportInvoice.aspx");
    }
    protected void Button8_Click(object sender, EventArgs e)
    {
        Response.Redirect("Mymenu.aspx");
    }
}