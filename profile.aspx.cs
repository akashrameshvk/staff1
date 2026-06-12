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
    public partial class profile : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-DRCQ0NO\\SQLEXPRESS;Initial Catalog=staff;Integrated Security=True");
        protected void Page_Load(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(Session["reg_id"]);
            string qry = "select * from log_tb inner join registration_tb on log_tb.reg_id = registration_tb.reg_id inner join upload_tb on registration_tb.reg_id = upload_tb.reg_id  where log_tb.reg_id=" + id + "";
            SqlCommand cmd = new SqlCommand(qry, con);
            SqlDataAdapter da= new SqlDataAdapter(cmd);
            DataTable dt =new DataTable();
            da.Fill(dt);
            if(dt.Rows.Count > 0)
            {
                Label1.Text = dt.Rows[0][5].ToString();
                Label2.Text=dt.Rows[0][3].ToString();   
                Label3.Text=dt.Rows[0][1].ToString();
                Image1.ImageUrl = "~/upimage/" + dt.Rows[0][11].ToString();
            }

        }
    }
}