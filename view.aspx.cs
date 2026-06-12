using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace staff
{
    public partial class view : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-DRCQ0NO\\SQLEXPRESS;Initial Catalog=staff;Integrated Security=True");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                grid();

                int i, j, k;
                for (i = 1; i <= 31; i++)
                {
                    DropDownList1.Items.Add(i.ToString());
                }
                for (j = 1; j <= 12; j++)
                {
                    DropDownList2.Items.Add(j.ToString());
                }
                for (k = 1998; k < 2026; k++)
                {
                    DropDownList3.Items.Add(k.ToString());
                }
            }
        }

      public void grid()
        {
              string query = "select * from registration_tb inner join log_tb on registration_tb.reg_id=log_tb.reg_id";
        SqlCommand cmd = new SqlCommand(query, con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {

        }

        protected void LinkButton1_Click1(object sender, EventArgs e)
        {
            string gen = "";
            int r_id = Convert.ToInt32((sender as LinkButton).CommandArgument);

            string qry = "select * from registration_tb inner join log_tb on registration_tb.reg_id=log_tb.reg_id where registration_tb.reg_id=" + r_id + "";
            SqlCommand cmd = new SqlCommand(qry, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                id.Text = dt.Rows[0][0].ToString();
                
                Text_name.Text = dt.Rows[0][1].ToString();
                Text_mail.Text = dt.Rows[0][6].ToString();
                Text_password.Text = dt.Rows[0][7].ToString();

                gen = dt.Rows[0][2].ToString();
                if (gen == "male")
                {
                    RadioButton1.Checked = true;
                }
                else
                {
                    RadioButton2.Checked = true;
                }
                string stringtosplit = dt.Rows[0][3].ToString();
                string[] arryofstring = stringtosplit.Split('/');
                DropDownList1.Text = arryofstring[0];
                DropDownList2.Text = arryofstring[1];
                DropDownList3.Text = arryofstring[2];
                DropDownList4.Text = dt.Rows[0][4].ToString();


            }
        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            int r_id = Convert.ToInt32((sender as LinkButton).CommandArgument);
            con.Open();
            string qry = "delete from log_tb where reg_id=" + r_id + "";
            SqlCommand cmd = new SqlCommand(qry, con);
            cmd.ExecuteNonQuery();



            string qry2 = "delete from registration_tb where reg_id=" + r_id + "";
            SqlCommand cmd2= new SqlCommand(qry2, con);
            cmd2.ExecuteNonQuery();
            con.Close();

            grid();



        }
    }
}