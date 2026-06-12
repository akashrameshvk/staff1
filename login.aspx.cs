using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace staff
{
    public partial class login : System.Web.UI.Page

    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-DRCQ0NO\\SQLEXPRESS;Initial Catalog=staff;Integrated Security=True");
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack) 
                {
                Label1.Visible = false;
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string qry="select * from log_tb where email='"+name.Text+"' and password='"+password.Text+"'";
            SqlCommand cmd=new SqlCommand(qry,con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt=new DataTable();
            da.Fill(dt);
            if(dt.Rows.Count > 0)
            {
                Session["reg_id"] = dt.Rows[0][0].ToString();
                Response.Redirect("adminhome.aspx");

            }
            else
            {
                Label1.Visible = true;
                Label1.Text = "invalid username and password";
            }



        }
    }
}