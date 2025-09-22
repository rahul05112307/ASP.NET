using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class Emp_info : System.Web.UI.Page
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
            cmd.CommandText = "select dept_id from dept_info";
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
            cmd.CommandText = "select job_id from job_info";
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
            //Dept id as foreign key
            int deptid = 0;//0 means id is not foreign key
            conn.Close();
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select dept_id from dept_info";
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {

                if (dr.GetString(0) == TextBox9.Text)
                {
                    deptid = 1; //1 means id is  foreign key
                    break;
                }
            }
            int jobid = 0;
            conn.Close();
            conn.Open();
            cmd.CommandText = "select job_id from job_info";
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (TextBox10.Text == dr.GetString(0))
                {
                    jobid = 1;
                    break;
                }
            }
            int empid = 0;
            conn.Close();
            conn.Open();
            cmd.CommandText = "select emp_id from emp_info";
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (TextBox1.Text == dr.GetString(0))
                {
                    empid = 1;
                    break;
                }
            }
            if (empid == 1)
                Response.Write("<script>alert('Booking id already exist ❌')</script>");
            else if (deptid == 0)
                Response.Write("<script>alert('Dept id must present in emp info table❌')</script>");
            else if (jobid == 0)
                Response.Write("<script>alert('Job id must present in emp info table❌')</script>");
            else
            {
                conn.Close();
                conn.Open();
                cmd.CommandText = "insert into emp_info values('" + TextBox1.Text + "','" + TextBox2.Text + "','" + TextBox3.Text + "','" + TextBox4.Text + "','" + TextBox5.Text + "','" + TextBox6.Text + "','" + TextBox7.Text + "','" + TextBox8.Text + "','" + TextBox9.Text + "','" + TextBox10.Text + "')";
                cmd.ExecuteNonQuery();
                Response.Write("<script>alert('Record saved✅')</script>");
                SqlDataSource1.SelectCommand = "select * from emp_info";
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
            cmd.CommandText = "update emp_info set emp_name='" + TextBox2.Text + "', address='" + TextBox3.Text + "', status='" + TextBox4.Text + "', nationality='" + TextBox5.Text + "', created_date='" + TextBox6.Text + "', created_by='" + TextBox7.Text + "', gender='" + TextBox8.Text + "', dept_id='" + TextBox9.Text + "', job_id ='" + TextBox10.Text + "' where emp_id= '" + TextBox1.Text + "'";
            cmd.ExecuteNonQuery();
            Response.Write("<script>alert('Record update✅')</script>");
            SqlDataSource1.SelectCommand = "select*from emp_info";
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
            cmd.CommandText = "delete from emp_info where emp_id='" + TextBox1.Text + "'";
            cmd.ExecuteNonQuery();
            Response.Write("<script>alert('Record delete✅')</script>");
            SqlDataSource1.SelectCommand = "select*from emp_info";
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
            SqlDataSource1.SelectCommand = "select * from emp_info";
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
            cmd.CommandText = "select * from emp_info";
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
                Response.Write("<script>alert('Emp id does not exsit❌')</script>");

            SqlDataSource1.SelectCommand = "select * from emp_info where emp_id='" + TextBox1.Text + "'";
            GridView1.DataSourceID = "SqlDataSource1";
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }

    protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        TextBox9.Text = DropDownList1.SelectedValue.ToString();
    }
    protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
    {
        TextBox10.Text = DropDownList2.SelectedValue.ToString();
    }
    protected void Button7_Click(object sender, EventArgs e)
    {
        Response.Redirect("ReportEmp_info.aspx");
    }
    protected void Button8_Click(object sender, EventArgs e)
    {
        Response.Redirect("Mymenu.aspx");
    }
}