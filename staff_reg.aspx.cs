using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace staff
{
    public partial class staff_reg : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-DRCQ0NO\\SQLEXPRESS;Initial Catalog=staff;Integrated Security=True");
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int i, j, k;
                for(i=1;i<=31;i++)
                {
                    DropDownList1.Items.Add(i.ToString());
                }
                for(j=1;j<=12;j++)
                {
                    DropDownList2.Items.Add(j.ToString());
                }
                for(k=1998;k<2026;k++)
                {
                    DropDownList3.Items.Add(k.ToString());
                }
            }

        }

        protected void RadioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string gen = "", date1 = "";
                if(RadioButton1.Checked==true)
            {
                gen = "Male";
            }
            else
            {
                gen = "Female";
            }
            date1 = DropDownList1.Text + "/" + DropDownList2.Text + "/" + DropDownList3.Text;
            

            string query = "insert into registration_tb values('" + Text_name.Text + "','" + gen + "','" + date1 + "','" + DropDownList4.Text + "')";
                SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            string query1 = "insert into log_tb values('" + Text_mail.Text + "','" + Text_password.Text + "',(select max(reg_id)from registration_tb))";
            SqlCommand cmd1= new SqlCommand(query1, con);
            con.Open();
            cmd1.ExecuteNonQuery();
            con.Close();
        }
    }
}