using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Web;
using System.Net.Mail;
using System.Configuration;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.IO;
using System.IO.Compression;
using System.Drawing;
using System.Collections;
using System.Collections.Generic;  
//using System.Collections.ArrayList;

public partial class Bajaj_Health_History : System.Web.UI.Page
{
    DAL d = new DAL();
    DAL d1 = new DAL();
    string where = " ";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["comp_code"] == null || Session["comp_code"].ToString() == "")
        {
            Response.Redirect("Login_Page.aspx");
        }
        if (!IsPostBack)
        {
           
           zm_list();
          // bind_grid();
        }
      
    }

    protected void gv_Health_History_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
           

        }
    }
    protected void gv_Health_History_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_Health_History.UseAccessibleHeader = false;
            gv_Health_History.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }
    protected void ddl_clust_SelectedIndexChanged(object sender, EventArgs e)
    {
        
            if (where == " ")
            {
                where = "  where pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "'   AND  login_id='" + ddl_zmlist.SelectedValue + "' and pay_unit_master.unit_name='" + ddl_branch.SelectedItem.Text + "' and pay_cluster_details.cluster_name='" + ddl_clust.SelectedItem.Text + "'";
            }
            else
            {
                where = " AND pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "'   AND  login_id='" + ddl_zmlist.SelectedValue + "' and pay_unit_master.unit_name='" + ddl_branch.SelectedItem.Text + "' and pay_cluster_details.cluster_name='" + ddl_clust.SelectedItem.Text + "'";
            }
            bind_grid(where);
            rm_list(where);

        }

private void rm_list(string where)
{
    if (where != "")
    {   //concat(rm_name,'-',emp_code)
        //ddl_Rm.DataSource = null;
        //ddl_Rm.DataBind();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        //  MySqlDataAdapter cmd_item = new MySqlDataAdapter("select distinct rm_name,rm_code,emp_code from pay_rm_emp_details where  cluster_code = '" + ddl_clust.SelectedValue + "' and unit_code ='" + ddl_branch.SelectedValue + "'  and client_code = 'BJH' group by rm_name ORDER BY rm_name  ", d1.con);
        MySqlDataAdapter cmd_item = new MySqlDataAdapter(" SELECT   pay_rm_details.rm_name,pay_rm_details.b_rm_code FROM pay_unit_master INNER JOIN pay_user_master ON pay_user_master.comp_code = pay_unit_master.comp_code     AND pay_user_master.client_zone = pay_unit_master.txt_zone    AND pay_user_master.client_code = pay_unit_master.client_code   INNER JOIN pay_cluster_details ON pay_cluster_details.comp_code = pay_unit_master.comp_code     AND pay_cluster_details.zone_name = pay_user_master.client_zone     LEFT JOIN pay_rm_details ON pay_rm_details.comp_code = pay_cluster_details.comp_code     AND pay_rm_details.cluster_code = pay_cluster_details.cluster_code AND pay_rm_details.unit_code = pay_unit_master.unit_code " + where + " group by pay_rm_details.rm_name  ", d1.con);

    
        d1.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_Rm.DataSource = dt_item;
                ddl_Rm.DataTextField = dt_item.Columns[0].ToString();
                ddl_Rm.DataValueField = dt_item.Columns[1].ToString();
                ddl_Rm.DataBind();
            }
            dt_item.Dispose();
            ddl_Rm.Items.Insert(0, "ALL");
            d1.con.Close();

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();
        }

}

    }

    protected void ddl_zmlist_SelectedIndexChanged(object sender, EventArgs e)
    {
            
            
            if (where == " ")
            {  //WHERE pay_unit_master.comp_code = 'C01'     AND login_id = 'ICZ320'
                where = "  where  pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "'   AND  login_id='" + ddl_zmlist.SelectedValue + "' ";
            }
            else
            {
                where = " AND pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "'  AND  login_id='" + ddl_zmlist.SelectedValue + "'";
            }
            branch_list(where);
            cluster_list(where);
            rm_list(where);

            bind_grid(where);
           
        }

    private void branch_list( string where)
{
    ddl_zmlist.Text = ddl_zmlist.SelectedValue;
    //newpanel.Visible = true;

    if (ddl_zmlist.SelectedIndex > 0)
    {
        //ddl_branch.Items.Clear();
        System.Data.DataTable dt_item1 = new System.Data.DataTable();

        //MySqlCommand cmd2 = new MySqlCommand("SELECT UNIT_CODE,UNIT_NAME, CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master ),'_',UNIT_NAME,'_') AS CUNIT FROM pay_unit_master  WHERE   AND comp_code='" + Session["comp_code"].ToString() + "' AND UNIT_CODE in(SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "'   AND (pay_client_state_role_grade.emp_code IN ('" + Session["LOGIN_ID"].ToString() + "') OR pay_client_state_role_grade.emp_code = '" + Session["LOGIN_ID"].ToString() + "')) AND branch_status = 0  ", d.con);
       // MySqlDataAdapter cmd2 = new MySqlDataAdapter("select pay_unit_master.unit_code,unit_name from pay_user_master inner join pay_unit_master on pay_user_master.comp_code = pay_unit_master.comp_code and pay_user_master.client_code = pay_unit_master.client_code and  pay_user_master.client_zone = pay_unit_master.txt_zone where  pay_user_master.comp_code = 'C01' and pay_user_master.client_code = 'BJH' and login_id ='" + ddl_zmlist.SelectedValue + "' ", d.con);
        MySqlDataAdapter cmd2 = new MySqlDataAdapter(" SELECT  pay_unit_master.unit_code, pay_unit_master.unit_name FROM pay_unit_master INNER JOIN pay_user_master ON pay_user_master.comp_code = pay_unit_master.comp_code     AND pay_user_master.client_zone = pay_unit_master.txt_zone   AND pay_user_master.client_code = pay_unit_master.client_code    INNER JOIN pay_cluster_details ON pay_cluster_details.comp_code = pay_unit_master.comp_code     AND pay_cluster_details.zone_name = pay_user_master.client_zone     LEFT JOIN pay_rm_details ON pay_rm_details.comp_code = pay_cluster_details.comp_code     AND pay_rm_details.cluster_code = pay_cluster_details.cluster_code  AND pay_rm_details.unit_code = pay_unit_master.unit_code " + where + " group by pay_unit_master.unit_name ", d.con);
    
        
       
        d1.con1.Open();
        try
        {
            cmd2.Fill(dt_item1);
            if (dt_item1.Rows.Count > 0)
            {
                ddl_branch.DataSource = dt_item1;
                ddl_branch.DataTextField = dt_item1.Columns[1].ToString();
                ddl_branch.DataValueField = dt_item1.Columns[0].ToString();
                ddl_branch.DataBind();
            }
            dt_item1.Dispose();

            d1.con.Close();
            ddl_branch.Items.Insert(0, "ALL");
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();
        }

}
    }
   
    protected void zm_list()
    
{
        //string client_code = d.getsinglestring("select client_code from pay_user_master where comp_code = '" + Session["comp_code"].ToString() + "' and login_id = '" + Session["LOGIN_ID"].ToString() + "'");
            

        System.Data.DataTable dt_item = new System.Data.DataTable();
        //MySqlDataAdapter cmd_item1 = new MySqlDataAdapter("select login_id,user_name from pay_user_master  where COMP_CODE='" + Session["COMP_CODE"].ToString() + "' and LOGIN_ID = '" + Session["LOGIN_ID"].ToString() + "' and role = 'zone' ", d.con);
        
         //select * from pay_user_master where login_id like 'ICZ%'

       // MySqlDataAdapter cmd_item1 = new MySqlDataAdapter("select Login_id,user_name from pay_user_master where comp_code = '" + Session["comp_code"].ToString() + "' ", d.con);
        MySqlDataAdapter cmd_item1 = new MySqlDataAdapter(" select pu.Login_id,pu.user_name,pu.comp_code from pay_user_master pu  where pu.comp_code = '" + Session["comp_code"].ToString() + "' and pu.client_code = 'BJH' and login_id like '%ICZ%' order by user_name ", d.con);
        
       
        
        d1.con.Open();
        try
        {
            cmd_item1.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_zmlist.DataSource = dt_item;
                ddl_zmlist.DataTextField = dt_item.Columns[1].ToString();
                ddl_zmlist.DataValueField = dt_item.Columns[0].ToString();
                ddl_zmlist.DataBind();
            }
            dt_item.Dispose();

            d1.con.Close();
            ddl_zmlist.Items.Insert(0, "Select");
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();
        }
    }

    protected void ddl_branch_SelectedIndexChanged(object sender, EventArgs e)
    {
     
                if (where == " ")
                {
                    where = "  where pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "'   AND  login_id='" + ddl_zmlist.SelectedValue + "' and pay_unit_master.unit_name='" + ddl_branch.SelectedItem.Text + "'";
                }
                else
                {
                    where = " AND pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "'   AND  login_id='" + ddl_zmlist.SelectedValue + "' and pay_unit_master.unit_name='" + ddl_branch.SelectedItem.Text + "'";
                }
                cluster_list(where);
                rm_list(where);
                bind_grid(where);

    }

private void cluster_list(string where)
{

    //ddl_branch.Text = ddl_branch.SelectedValue;
    ////newpanel.Visible = true;

    if (where!="")
    {
        //ddl_branch.Items.Clear();
        System.Data.DataTable dt_item1 = new System.Data.DataTable();

        //MySqlCommand cmd2 = new MySqlCommand("SELECT UNIT_CODE,UNIT_NAME, CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master ),'_',UNIT_NAME,'_') AS CUNIT FROM pay_unit_master  WHERE   AND comp_code='" + Session["comp_code"].ToString() + "' AND UNIT_CODE in(SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "'   AND (pay_client_state_role_grade.emp_code IN ('" + Session["LOGIN_ID"].ToString() + "') OR pay_client_state_role_grade.emp_code = '" + Session["LOGIN_ID"].ToString() + "')) AND branch_status = 0  ", d.con);
        // MySqlDataAdapter cmd3 = new MySqlDataAdapter("select distinct cluster_name,pay_rm_emp_details.cluster_code from pay_rm_emp_details inner join pay_cluster_details on pay_rm_emp_details.comp_code = pay_cluster_details.comp_code and pay_rm_emp_details.client_code = pay_cluster_details.client_code and pay_rm_emp_details.cluster_code = pay_cluster_details.cluster_code where pay_rm_emp_details.comp_code = 'c01' and pay_rm_emp_details.client_code = 'BJH' and unit_code ='" + ddl_branch.SelectedValue + "'", d.con);
        MySqlDataAdapter cmd3 = new MySqlDataAdapter("SELECT pay_cluster_details.cluster_name,pay_cluster_details.cluster_code FROM pay_unit_master     INNER JOIN pay_user_master ON pay_user_master.comp_code = pay_unit_master.comp_code     AND pay_user_master.client_zone = pay_unit_master.txt_zone  AND pay_user_master.client_code = pay_unit_master.client_code     INNER JOIN pay_cluster_details ON pay_cluster_details.comp_code = pay_unit_master.comp_code     AND pay_cluster_details.zone_name = pay_user_master.client_zone     LEFT JOIN pay_rm_details ON pay_rm_details.comp_code = pay_cluster_details.comp_code     AND pay_rm_details.cluster_code = pay_cluster_details.cluster_code  AND pay_rm_details.unit_code = pay_unit_master.unit_code  " + where + " group by pay_cluster_details.cluster_name", d.con);
        d1.con1.Close();
        d1.con1.Open();
        try
        {
            cmd3.Fill(dt_item1);
            if (dt_item1.Rows.Count > 0)
            {
                ddl_clust.DataSource = dt_item1;
                ddl_clust.DataTextField = dt_item1.Columns[0].ToString();
                ddl_clust.DataValueField = dt_item1.Columns[1].ToString();
                ddl_clust.DataBind();
            }
            dt_item1.Dispose();

            d1.con.Close();
            ddl_clust.Items.Insert(0, "ALL");
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();
        }
}

        
    }
    protected void ddl_Rm_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (ddl_Rm.SelectedIndex>0)
        {

        if (where == "")
        {
            where = "  where pay_unit_master.comp_code = 'C01'   AND  login_id='" + ddl_zmlist.SelectedValue + "' and pay_unit_master.unit_name='" + ddl_branch.SelectedItem.Text + "' and pay_cluster_details.cluster_name='" + ddl_clust.SelectedItem.Text + "' and pay_rm_details.rm_name='" + ddl_Rm.SelectedItem.Text + "'";
        }
        else
        {
            where = " AND pay_unit_master.comp_code = 'C01'   AND  login_id='" + ddl_zmlist.SelectedValue + "' and pay_unit_master.unit_name='" + ddl_branch.SelectedItem.Text + "' and pay_cluster_details.cluster_name='" + ddl_clust.SelectedItem.Text + "' and pay_rm_details.rm_name='" + ddl_Rm.SelectedItem.Text + "'";
        }
                bind_grid(where);
        }
            
    }
  
    
    
    public void bind_grid( string where )
    {

        try
        {
            gv_Health_History.DataSource = null;
            gv_Health_History.DataBind();
            d.con.Open();
            //MySqlDataAdapter adp_grid = new MySqlDataAdapter(" select id, case when status = '0' then 'Waiting For Approval' when status = '1' then 'Self Approved' when status ='2' then 'Approved By HOD' when status ='3' then 'Approved By Authorised Signatory' when status ='4' then 'Paid' when status ='4' then 'Paid' when status ='5' then 'Rejected By HOD' when status='6' then 'Rejected By Authorised Signatory' end as 'status', cash_rs,receiver_name,debited_to,DATE_FORMAT(request_date, '%d/%m/%Y') AS 'request_date',narration,soft_copy_file,Rejection_Reason,status from pay_cash_voucher where comp_code= '" + Session["comp_code"].ToString() + "'" AND status in "(0,1,2,3,4,5,6)", d.con);
            MySqlDataAdapter adp_grid = new MySqlDataAdapter("SELECT  pay_user_master.Login_id,user_name AS 'zm_name', pay_unit_master.unit_code, pay_unit_master.unit_name, pay_cluster_details.cluster_code, pay_cluster_details.cluster_name, pay_rm_details.emp_code, pay_rm_details.rm_name,pay_rm_details.emp_code FROM pay_unit_master     INNER JOIN pay_user_master ON pay_user_master.comp_code = pay_unit_master.comp_code     AND pay_user_master.client_zone = pay_unit_master.txt_zone    AND pay_user_master.client_code = pay_unit_master.client_code    INNER JOIN pay_cluster_details ON pay_cluster_details.comp_code = pay_unit_master.comp_code     AND pay_cluster_details.zone_name = pay_user_master.client_zone     LEFT JOIN pay_rm_details ON pay_rm_details.comp_code = pay_cluster_details.comp_code AND pay_rm_details.cluster_code = pay_cluster_details.cluster_code AND pay_rm_details.unit_code = pay_unit_master.unit_code " + where + " and pay_user_master.Login_id like 'ICZ%' ", d.con);
            DataSet ds = new DataSet();
            adp_grid.Fill(ds);
            gv_Health_History.DataSource = ds;
            gv_Health_History.DataBind();



            // First parameter is Row Collection  
            // Second is Start Column  
            // Third is total number of Columns to make group of Data. 

           // 02-09-2021
            //if (ds.Tables[0].Rows.Count > 0)
            //{
            //    ShowingGroupingDataInGridView(gv_Health_History.Rows, 0, 4);
            //}
          
            d.con.Close();

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            d.con.Close();


        }
    }

    //void ShowingGroupingDataInGridView(GridViewRowCollection gridViewRows, int startIndex, int totalColumns)
    //{
    //    try
    //    {

    //        //System.Collections.ArrayList lst = new ArrayList();

    //    if (totalColumns == 0) return;
    //    int i, count = 1;
    //    System.Collections.ArrayList lst = new System.Collections.ArrayList();

    //    lst.Add(gridViewRows[0]);
    //    var ctrl = gridViewRows[0].Cells[startIndex];
    //    for (i = 1; i < gridViewRows.Count; i++)
    //    {
    //        TableCell nextTbCell = gridViewRows[i].Cells[startIndex];
    //        if (ctrl.Text == nextTbCell.Text)
    //        {
    //            count++;
    //            nextTbCell.Visible = false;
    //            lst.Add(gridViewRows[i]);
    //        }
    //        else
    //        {
    //            if (count > 1)
    //            {
    //                ctrl.RowSpan = count;
    //                ShowingGroupingDataInGridView(new GridViewRowCollection(lst), startIndex + 1, totalColumns - 1);
    //            }
    //            count = 1;
    //            lst.Clear();
    //            ctrl = gridViewRows[i].Cells[startIndex];
    //            lst.Add(gridViewRows[i]);
    //        }
    //    }
    //    if (count > 1)
    //    {
    //        ctrl.RowSpan = count;
    //        ShowingGroupingDataInGridView(new GridViewRowCollection(lst), startIndex + 1, totalColumns - 1);
    //    }
    //    count = 1;
    //    lst.Clear();
    //    }
    //    catch (Exception)
    //    {

    //        throw;
    //    }
    //}

    //protected void btn_tally_report_Click(object sender, EventArgs e)
    //{
    //    //hidtab.Value = "3";
    //    try
    //    {
    //        string where = "";
    //        string query = "";

    //        query = " SELECT   pay_rm_details.rm_name,pay_rm_details.b_rm_code FROM pay_unit_master INNER JOIN pay_user_master ON pay_user_master.comp_code = pay_unit_master.comp_code     AND pay_user_master.client_zone = pay_unit_master.txt_zone    AND pay_user_master.client_code = pay_unit_master.client_code   INNER JOIN pay_cluster_details ON pay_cluster_details.comp_code = pay_unit_master.comp_code     AND pay_cluster_details.zone_name = pay_user_master.client_zone     LEFT JOIN pay_rm_details ON pay_rm_details.comp_code = pay_cluster_details.comp_code     AND pay_rm_details.cluster_code = pay_cluster_details.cluster_code AND pay_rm_details.unit_code = pay_unit_master.unit_code group by pay_rm_details.rm_name  " ;
    //        MySqlDataAdapter dscmd = new MySqlDataAdapter(query, d.con);
    //        DataSet ds = new DataSet();
    //        dscmd.Fill(ds);
    //        if (ds.Tables[0].Rows.Count > 0)
    //        {
    //            Response.Clear();
    //            Response.Buffer = true;

    //            Response.AddHeader("content-disposition", "attachment;filename=Cash_Voucher_Report" + ".xls");
    //            Response.Charset = "";
    //            Response.ContentType = "application/vnd.ms-excel";
    //            Repeater Repeater1 = new Repeater();
    //            Repeater1.DataSource = ds;
    //            Repeater1.HeaderTemplate = new MyTemplate02(ListItemType.Header, ds);
    //            Repeater1.ItemTemplate = new MyTemplate02(ListItemType.Item, ds);
    //            Repeater1.FooterTemplate = new MyTemplate02(ListItemType.Footer, null);
    //            Repeater1.DataBind();

    //            System.IO.StringWriter stringWrite = new System.IO.StringWriter();
    //            System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);
    //            Repeater1.RenderControl(htmlWrite);

    //            string style = @"<style> .textmode { } </style>";
    //            Response.Write(style);
    //            Response.Output.Write(stringWrite.ToString());
    //            Response.Flush();
    //            Response.End();
    //        }
    //        else
    //        {
    //            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Report is only for R&M');", true);
    //        }
    //    }
    //    catch (Exception ex) { throw ex; }
    //    finally
    //    {
    //        d.con.Close();
    //    }
    //}
    //public class MyTemplate02 : ITemplate
    //{
    //    ListItemType type;
    //    LiteralControl lc;
    //    DataSet ds;
    //    static int ctr;
    //    string type1;

    //    public MyTemplate02(ListItemType type, DataSet ds)
    //    {
    //        this.type = type;
    //        this.ds = ds;
    //        ctr = 0;


    //    }

    //    public void InstantiateIn(Control container)
    //    {


    //        switch (type)
    //        {
    //            case ListItemType.Header:

    //                //client
    //                //lc = new LiteralControl("<table border=1><tr ></tr><tr><th>SR NO.</th><td>Journel</td><th bgcolor=DeepSkyBlue>DATE</th><th bgcolor=DeepSkyBlue>STANDARD NARRATION</th><th bgcolor=IndianRed>Receiver Name </th><th bgcolor=IndianRed>AMOUNT-1</th><th bgcolor=DeepSkyBlue>REFERANCE DUE DAYS</th><th bgcolor=IndianRed>LEDGER NAME DR/CR-2</th><th bgcolor=IndianRed>AMOUNT-2</th><th bgcolor=DeepSkyBlue>STOCK ITEM NAME</th><th bgcolor=SkyBlue>STOCK ITEM QTY</th><th bgcolor=DeepSkyBlue>STOCK ITEM RATE</th><th bgcolor=DeepSkyBlue>STOCK ITEM TOTAL AMT</th><th bgcolor=IndianRed>LEDGER NAME DR/CR-3</th><th bgcolor=IndianRed>AMOUNT-3</th><th bgcolor=LightCoral>LEDGER NAME  CR/CR-4</th><th bgcolor=LightCoral>AMOUNT-4</th><th bgcolor=IndianRed>LEDGER NAME  CR/CR-5</th><th bgcolor=IndianRed>AMOUNT-5</th><th bgcolor=LightCoral>LEDGER NAME  CR/CR-6</th><th bgcolor=LightCoral>AMOUNT-6</th><th bgcolor=IndianRed>LEDGER NAME  CR/CR-7</th><th bgcolor=IndianRed>AMOUNT-7</th><th bgcolor=LightCoral>LEDGER NAME  CR/CR-8</th><th bgcolor=LightCoral>AMOUNT-8</th><th bgcolor=IndianRed>LEDGER NAME  CR/CR-9</th><th bgcolor=IndianRed>AMOUNT-9</th><th bgcolor=LightCoral>LEDGER NAME  CR/CR-10</th><th bgcolor=LightCoral>AMOUNT-10</th></tr> ");
    //                lc = new LiteralControl("<table border=1><tr ></tr><tr><th>SR NO.</th><th bgcolor=LightBlue>ZM ID</th><th bgcolor=IndianRed>ZM Name</th><th bgcolor=DeepSkyBlue>Receiver Name</th><th bgcolor=LightBlue>Amount</th><th bgcolor=IndianRed>Debited TO</th><th bgcolor=IndianRed>Status</th><th bgcolor=IndianRed>Rejection Reason</th>");

    //                break;
    //            case ListItemType.Item:
    //                DateTimeFormatInfo mfi = new DateTimeFormatInfo();

    //                lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["ZM_code"] + "</td><td> " + ds.Tables[0].Rows[ctr]["narration"] + "</td><td>" + ds.Tables[0].Rows[ctr]["receiver_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["cash_rs"] + "</td><td>" + ds.Tables[0].Rows[ctr]["debited_to"] + "</td><td>" + ds.Tables[0].Rows[ctr]["status"] + "</td><td>" + ds.Tables[0].Rows[ctr]["Rejection_Reason"] + "</td></tr>");
    //                // lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>'" + ds.Tables[0].Rows[ctr]["request_date"] + "</td><td>" + ds.Tables[0].Rows[ctr][""] + "</td><td>" + ds.Tables[0].Rows[ctr]["gst_no"] + "</td><td>" + ds.Tables[0].Rows[ctr]["party_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["amount"] + "</td><td>'" + ds.Tables[0].Rows[ctr]["vendor_invoice_no"] + "</td><td></td><td>R&M Expenses_Reimbersment</td><td>-" + ds.Tables[0].Rows[ctr]["gross_amount"] + "</td><td></td><td></td><td></td><td></td><td>CGST</td><td>" + ds.Tables[0].Rows[ctr]["vendor_cgst"] + "</td><td>SGST</td><td>" + ds.Tables[0].Rows[ctr]["vendor_sgst"] + "</td><td>IGST</td><td>" + ds.Tables[0].Rows[ctr]["vendor_igst"] + "</td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td></tr>");

    //                ctr++;
    //                break;
    //            case ListItemType.Footer:
    //                lc = new LiteralControl("</table>");
    //                ctr = 0;
    //                break;
    //        }
    //        container.Controls.Add(lc);
    //    }

    //}
}

    

