using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class offer_letter_details : System.Web.UI.Page
{
    DAL d = new DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (!Session["Emp_code"].ToString().Equals(""))
            {
                load_sub_grid(Session["Emp_code"].ToString(), Session["Conuter"].ToString());
            }
        }
    }
    protected void load_sub_grid(string emp_code, string counter)
    {

        d.con.Open();
        try
        {
            MySqlDataAdapter dscmd;
            if (counter == "1")
            {
                dscmd = new MySqlDataAdapter("select link_send_datetime, emp_data_datetime, appo_letter_sent_datetime, IHMS_Approved_datetime, Offer_Letter_Sent_datetime, Offer_Letter_Accepted_datetime, Offer_Letter_Rejected_datetime, BM_Approved_datetime, ZM_Rejected_datetime, IHMS_Rejected_datetime, Joining_Letter_Sent_datetime, Employee_Joined_datetime, appo_letter_accepted_datetime, appo_letter_rejected_datetime, Approved_by_Licensing_Team_datetime, Rejected_by_Licensing_Team_datetime from pay_rm_emp_details where id='" + emp_code + "'", d.con);
                DataSet ds = new DataSet();
                dscmd.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    GridView.DataSource = ds;
                    GridView.DataBind();

                }
                else
                {
                    GridView.DataSource = null;
                    GridView.DataBind();
                }
            }
            else if (counter == "2")
            {
                dscmd = new MySqlDataAdapter("select link_send_datetime, emp_data_datetime, appo_letter_sent_datetime, IHMS_Approved_datetime, Offer_Letter_Sent_datetime, Offer_Letter_Accepted_datetime, Offer_Letter_Rejected_datetime, BM_Approved_datetime, ZM_Rejected_datetime, IHMS_Rejected_datetime, Joining_Letter_Sent_datetime, Employee_Joined_datetime, appo_letter_accepted_datetime, appo_letter_rejected_datetime, Approved_by_Licensing_Team_datetime, Rejected_by_Licensing_Team_datetime from pay_rm_emp_details where id='" + emp_code + "'", d.con);
                DataSet ds = new DataSet();
                dscmd.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    GridView.DataSource = ds;
                    GridView.DataBind();

                }
                else
                {
                    GridView.DataSource = null;
                    GridView.DataBind();
                }
            }
            else if (counter == "3")
            {
                dscmd = new MySqlDataAdapter("select link_send_datetime, emp_data_datetime, appo_letter_sent_datetime, IHMS_Approved_datetime, Offer_Letter_Sent_datetime, Offer_Letter_Accepted_datetime, Offer_Letter_Rejected_datetime, BM_Approved_datetime, ZM_Rejected_datetime, IHMS_Rejected_datetime, Joining_Letter_Sent_datetime, Employee_Joined_datetime, appo_letter_accepted_datetime, appo_letter_rejected_datetime, Approved_by_Licensing_Team_datetime, Rejected_by_Licensing_Team_datetime from pay_rm_emp_details where id='" + emp_code + "'", d.con);
                DataSet ds = new DataSet();
                dscmd.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    GridView.DataSource = ds;
                    GridView.DataBind();

                }
                else
                {
                    GridView.DataSource = null;
                    GridView.DataBind();
                }
            }
            else if (counter == "4")
            {
                dscmd = new MySqlDataAdapter("select link_send_datetime, emp_data_datetime, appo_letter_sent_datetime, IHMS_Approved_datetime, Offer_Letter_Sent_datetime, Offer_Letter_Accepted_datetime, Offer_Letter_Rejected_datetime, BM_Approved_datetime, ZM_Rejected_datetime, IHMS_Rejected_datetime, Joining_Letter_Sent_datetime, Employee_Joined_datetime, appo_letter_accepted_datetime, appo_letter_rejected_datetime, Approved_by_Licensing_Team_datetime, Rejected_by_Licensing_Team_datetime from pay_rm_emp_details where id='" + emp_code + "'", d.con);
                DataSet ds = new DataSet();
                dscmd.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    GridView.DataSource = ds;
                    GridView.DataBind();

                }
                else
                {
                    GridView.DataSource = null;
                    GridView.DataBind();
                }
            }
            d.con.Close();
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }
    protected void GridView_PreRender(object sender, EventArgs e)
    {
        try
        {
            GridView.UseAccessibleHeader = false;
            GridView.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }
    protected void GridView_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
        }
    }
}