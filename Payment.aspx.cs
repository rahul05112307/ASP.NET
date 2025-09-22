using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class Payment : System.Web.UI.Page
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
            cmd.CommandText = "select invoice_id from invoice";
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
            //Invoice ID as foreign key
            int inid = 0;//0 means id is not foreign key
            conn.Close();
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select invoice_id from invoice";
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {

                if (dr.GetString(0) == TextBox2.Text)
                {
                    inid = 1; //1 means id is  foreign key
                    break;
                }
            }
            //Check payment id as primary key
            int payid = 0;////0 means id is primary key
            conn.Close();
            conn.Open();
            cmd = conn.CreateCommand();
            cmd.CommandText = "select payment_id from payment";
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (dr.GetString(0) == TextBox1.Text)
                {
                    payid = 1; //1 means id is not primary key
                    break;
                }
            }
            if (payid == 1)
                Response.Write("<script>alert('Id Already Exist')</script>");
            else if (inid == 0)
                Response.Write("<script>alert('Invoice ID must present in hotel table')</script>");
            else
            {
                conn.Close();
                conn.Open();
                cmd.CommandText = "insert into payment values('" + TextBox1.Text + "','" + TextBox2.Text + "','" + TextBox3.Text + "','" + TextBox4.Text + "','" + TextBox5.Text + "','" + TextBox6.Text + "','" + TextBox7.Text + "')";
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
            cmd.CommandText = "update payment set invoice_id='" + TextBox2.Text + "', payment_date ='" + TextBox3.Text + "', total_amt='" + TextBox4.Text + "', pain_date='" + TextBox5.Text + "', created_date='" + TextBox6.Text + "', created_by='" + TextBox7.Text + "' where payment_id= '" + TextBox1.Text + "'";
            cmd.ExecuteNonQuery();
            Response.Write("<script>alert('Record update')</script>");
            SqlDataSource1.SelectCommand = "select*from payment";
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
            cmd.CommandText = "delete from payment where payment_id='" + TextBox1.Text + "'";
            cmd.ExecuteNonQuery();
            Response.Write("<script>alert('Record delete')</script>");
            SqlDataSource1.SelectCommand = "select*from payment";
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
            SqlDataSource1.SelectCommand = "select * from payment";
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
            cmd.CommandText = "select * from payment";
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
                Response.Write("<script>alert('payment id does not exsit')</script>");

            SqlDataSource1.SelectCommand = "select * from payment where payment_id='" + TextBox1.Text + "'";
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
    protected void Button7_Click(object sender, EventArgs e)
    {
        Response.Redirect("ReportPayment.aspx");
    }
    protected void Button8_Click(object sender, EventArgs e)
    {
        Response.Redirect("Mymenu.aspx");
    }
}