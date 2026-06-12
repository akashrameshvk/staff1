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
    public partial class upload : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-DRCQ0NO\\SQLEXPRESS;Initial Catalog=staff;Integrated Security=True");
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string qry = "select * from registration_tb";
                SqlCommand cmd = new SqlCommand(qry, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                DropDownList1.DataSource = dt;

                DropDownList1.DataTextField = "name";
                DropDownList1.DataValueField = "reg_id";

                DropDownList1.DataBind();

            }

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if(FileUpload1.HasFile)
                
            {
                FileUpload1.SaveAs(Server.MapPath("~/upimage/" + FileUpload1.FileName));
                Label1.Text = FileUpload1.FileName;
                SqlCommand cmd = new SqlCommand("insert into upload_tb(reg_id,file_name)values ('" + DropDownList1.SelectedValue + "','" + Label1.Text + "')", con);
                    con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                Label1.Text = "uploaded";

            }
            else
            {
                Label1.Text = "please select a file";
            }
        }
    }
}