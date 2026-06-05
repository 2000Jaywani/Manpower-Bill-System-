using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class search_invoice : System.Web.UI.Page
{
    DAL d = new DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        gv_search_client_invoice.DataSource = null;
        gv_search_client_invoice.DataBind();
        gv_search_vendor_invoice.DataSource = null;
        gv_search_vendor_invoice.DataBind();
        vendor.Visible = true;
        client.Visible = true;
    }
    protected void gv_search_invoice_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_search_client_invoice.UseAccessibleHeader = false;
            gv_search_client_invoice.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }
    protected void gv_search_invoice_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes["onmouseover"] = "this.style.cursor='pointer';this.style.textDecoration='underline';";
            e.Row.Attributes["onmouseout"] = "this.style.textDecoration='none';";
            e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gv_search_client_invoice, "Select$" + e.Row.RowIndex);

        }
       // e.Row.Cells[0].Visible = false;
    }

    protected void ddl_party_type_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            d.con.Open();
            if (ddl_party_type.SelectedValue == "Client")
            {
                vendor.Visible = false;
                gv_search_vendor_invoice.DataSource = null;
                gv_search_vendor_invoice.DataBind();
                MySqlCommand cmd1 = new MySqlCommand("SELECT client_name,state_name,month,year,invoice_no,DATE_FORMAT(invoice_date, '%d/%m/%Y') as 'invoice_date',ROUND((amount + cgst + sgst + igst), 2) AS 'Amount',type FROM pay_report_gst WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' AND invoice_date IS NOT NULL AND invoice_no != ''  ORDER BY invoice_no ", d.con);
                DataSet ds1 = new DataSet();
                MySqlDataAdapter adp1 = new MySqlDataAdapter(cmd1);
                adp1.Fill(ds1);
                gv_search_client_invoice.DataSource = ds1.Tables[0];
                gv_search_client_invoice.DataBind();
            }
            else if (ddl_party_type.SelectedValue == "Vendor")
            {
                client.Visible = false;
                gv_search_client_invoice.DataSource = null;
                gv_search_client_invoice.DataBind();
                MySqlCommand cmd1 = new MySqlCommand("SELECT  CUST_NAME, month, year, DOC_NO, booking_date, FINAL_PRICE, 'vendor' as 'type' FROM pay_transactionp WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' AND DOC_NO IS NOT NULL AND DOC_NO != '' and final_invoice_flag !=0 ORDER BY DOC_NO ", d.con);
                DataSet ds1 = new DataSet();
                MySqlDataAdapter adp1 = new MySqlDataAdapter(cmd1);
                adp1.Fill(ds1);
                gv_search_vendor_invoice.DataSource = ds1.Tables[0];
                gv_search_vendor_invoice.DataBind();

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select Party Type !!!');", true);
            }
            d.con.Close();
        }
        catch(Exception ex)
        {
            throw ex;
        }
        finally { d.con.Close(); }
    }
    protected void gv_vendor_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_search_vendor_invoice.UseAccessibleHeader = false;
            gv_search_vendor_invoice.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }
}