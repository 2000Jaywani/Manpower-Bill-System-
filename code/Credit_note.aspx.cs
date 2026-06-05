﻿using System.Drawing;
using System.IO.Compression;
using System.Data.OleDb;
using System.Collections;
using System.Configuration;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using org.bouncycastle.crypto;
using org.bouncycastle.pkcs;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.xml.xmp;



public partial class Credit_note : System.Web.UI.Page
{
    DAL d = new DAL();
    DAL d1 = new DAL();
    DAL d2 = new DAL();
    DAL d3 = new DAL();
    DAL d4 = new DAL();
    DAL d5 = new DAL();
    string fname = "";

    public int ds_ac = 0;

    //komal
    //CrystalDecisions.CrystalReports.Engine.ReportDocument crystalReport = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
    ReportDocument crystalReport = new ReportDocument();
    protected static Queue reportQueue = new Queue();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["comp_code"] == null || Session["comp_code"].ToString() == "")
        {
            Response.Redirect("Login_Page.aspx");
        }

        if (!IsPostBack)
        {

            btn_excel_clientwise_other.Visible = false;
            btn_clientwise_other_invoice_manual.Visible = false;
            //komal start
            gv_other_invoice.DataSource = null;
            gv_other_invoice.DataBind();

            billing_type1();
            other_state_name();
            // sac_code();
            //btn_excel_clientwise.Visible = false;
            //btn_final_invoice.Visible = false;
            panel_other.Visible = false;
            panel4.Visible = false;
            //  panel_invoice_date.Visible = false;
            //btn_clientwise_other_invoice.Visible = false;
            btn_update_other.Visible = false;
            btn_update_other_invoice.Visible = false;
            //komal end
            client_name();
            client_name_for_history();
            txt_date.Text = d.getCurrentMonthYear();
            txt_history_date.Text = d.getCurrentMonthYear();
            ddl_client_manual.Items.Clear();
            ddl_client_manual_other.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select client_name, client_code from pay_client_master where comp_code='" + Session["comp_code"] + "'  AND  client_code in(select distinct(client_code) from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE in (" + Session["REPORTING_EMP_SERIES"].ToString() + ")) ORDER BY client_code", d.con);
            d.con.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_client_manual.DataSource = dt_item;
                    ddl_client_manual.DataTextField = dt_item.Columns[0].ToString();
                    ddl_client_manual.DataValueField = dt_item.Columns[1].ToString();
                    ddl_client_manual.DataBind();

                    ddl_client_manual_other.DataSource = dt_item;
                    ddl_client_manual_other.DataTextField = dt_item.Columns[0].ToString();
                    ddl_client_manual_other.DataValueField = dt_item.Columns[1].ToString();
                    ddl_client_manual_other.DataBind();
                }
                dt_item.Dispose();
                d.con.Close();
                ddl_client_manual.Items.Insert(0, "ALL");
                ddl_client_manual_other.Items.Insert(0, "ALL");
                ddl_state.Items.Insert(0, "Select");
                ddl_state_other.Items.Insert(0, "Select");
                ddl_unit_name.Items.Insert(0, "Select");

            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();
            }
        }
        status_gv();
        // manual_invoice_details();
        btn_submit.Visible = false;
        button.Visible = false;
        gv_show.Visible = false;
        show_history_gv.Visible = false;
        check_invoice.Visible = false;
    }
    protected void client_name()
    {
        hidtab.Value = "0";
        ddl_client.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CASE WHEN  client_code  = 'BALIK HK' THEN CONCAT( client_name , ' HK') WHEN  client_code  = 'BALIC SG' THEN CONCAT( client_name , ' SG') WHEN  client_code  = 'BAG' THEN CONCAT( client_name , ' HK') WHEN  client_code  = 'BG' THEN CONCAT( client_name , ' SG') ELSE  client_name  END AS 'client_name', client_code from pay_client_master where comp_code='" + Session["comp_code"] + "' and client_active_close='0' ORDER BY client_code", d.con);
        d.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_client.DataSource = dt_item;
                ddl_client.DataTextField = dt_item.Columns[0].ToString();
                ddl_client.DataValueField = dt_item.Columns[1].ToString();
                ddl_client.DataBind();
            }
            dt_item.Dispose();
            d.con.Close();
            ddl_client.Items.Insert(0, "Select");
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }

    }
    protected void ddl_client_SelectedIndexChanged(object sender, EventArgs e)
    {
        status_gv();
    }
    protected void btn_process_Click(object sender, EventArgs e)
    {
        hidtab.Value = "0";
        gv_check_invoice.Visible = true;
        btn_submit.Visible = true;
        check_invoice.Visible = true;
        load_gv();
    }

    protected void load_gv()
    {
        d.con.Open();
        try
        {
            DataSet ds = new DataSet();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("SELECT DISTINCT invoice_no as 'Invoice_no',state_name,pay_report_gst.type FROM pay_report_gst LEFT JOIN credit_debit_note ON pay_report_gst.client_code = credit_debit_note.client_code AND pay_report_gst.invoice_no = credit_debit_note.original_bill_no WHERE pay_report_gst.`client_code` = '" + ddl_client.SelectedValue + "' AND pay_report_gst.`COMP_CODE` = '" + Session["comp_code"].ToString() + "' AND pay_report_gst.`month` = '" + txt_date.Text.Substring(0, 2) + "' AND pay_report_gst.`year` = '" + txt_date.Text.Substring(3) + "'  and pay_report_gst.type !='credit' AND (Final_invoice_flag !=1 ||  Final_invoice_flag is null)", d.con);
            cmd_item.Fill(ds);
            gv_check_invoice.DataSource = ds.Tables[0];
            gv_check_invoice.DataBind();
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        hidtab.Value = "0";
        btn_submit.Visible = true;
        button.Visible = true;
        gv_show.Visible = true;
        string invoice_list = "";
        MySqlDataAdapter ads1 = null;
        foreach (GridViewRow gvrow in gv_check_invoice.Rows)
        {
            string Invoice_no = (string)gv_check_invoice.DataKeys[gvrow.RowIndex].Value;
            var checkbox = gvrow.FindControl("chk_invoice") as CheckBox;

            if (checkbox.Checked == true)
            {
                invoice_list = invoice_list + "'" + Invoice_no + "',";

                //invoice_list = invoice_list.Replace("'", "  ");

                // b_amt = b_amt + "'" + Balanced_amount + "'";

            }
            //string No_invoice=""+Invoice_no+"";
            //string show_date = d.getsinglestring("select date_for mat(credit_note_date,'%d/%m/%Y') from credit_debit_note where `client_name` = '" + ddl_client.SelectedValue + "' and `original_bill_no` IN ('" + Invoice_no + "') ");
            //if (show_date != "")
            //{
            //    //string txt_credit_not_date = ((TextBox)gvrow.FindControl("txt_credit_not_date")).Text;
            //    //TextBox txt_credit_not_date = (TextBox)gvrow.FindControl("txt_credit_not_date");
            //    //txt_credit_not_date.Text = show_date.ToString();
            //}
            //ads1 = new MySqlDataAdapter("select credit_note_date,original_bill_no,bill_date,client_name,gst_no,taxable_amt,cgst,sgst,Igst,Total credit_debit_note where original_bill_no in(" + No_invoice + ")",d.con);
        }


        if (invoice_list == "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please Select atlest one Invoice !!!')", true);
        }
        load_gv();
        if (invoice_list.Length > 0)
        {
            invoice_list = invoice_list.Substring(0, invoice_list.Length - 1);
        }
        else { invoice_list = "''"; }

        string[] abc = invoice_list.Split(',');

        d.con.Open();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        //string check_record_db = "SELECT original_bill_no , DATE_FORMAT( bill_date , '%d/%m/%Y') AS 'invoice_date',client_name as 'cl', gst_no ,ROUND( taxable_amt , 2) 'amount',ROUND( cgst , 2) 'cgst',ROUND( sgst , 2) 'sgst', ROUND( igst , 2) 'igst',( taxable_amt +  cgst  +  sgst  +  igst ) AS 'Total' FROM credit_debit_note  WHERE client_name  = '" + ddl_client.SelectedItem + "' AND  comp_code  = '" + Session["COMP_CODE"].ToString() + "' AND  original_bill_no  IN ('"+invoice_list+"')";
        //string check_date = d.getsinglestring("select group_concat(credit_note_date) from credit_debit_note where client_name='" + ddl_client.SelectedItem + "' and type='" + ddl_note_type.SelectedValue + "' and original_bill_no in(" + invoice_list + ")");
        //if (check_date != "")
        //{
        //    ads1 = new MySqlDataAdapter("SELECT original_bill_no as 'Invoice_no',DATE_FORMAT(credit_note_date, '%d/%m/%Y') as 'CREDIT NOTE DATE',DATE_FORMAT( bill_date , '%d/%m/%Y') AS 'invoice_date',client_name as 'client_code' ,gst_no , ROUND( taxable_amt , 2) 'amount',ROUND( cgst , 2) 'cgst',ROUND( sgst , 2) 'sgst', ROUND( igst , 2) 'igst', ( taxable_amt  +  cgst  +  sgst  +  igst ) AS 'Total' FROM credit_debit_note WHERE client_name  = '" + ddl_client.SelectedItem + "' AND  comp_code  = '" + Session["COMP_CODE"].ToString() + "' AND  month  = '" + txt_date.Text.Substring(0, 2) + "' AND  year  = '" + txt_date.Text.Substring(3) + "' and original_bill_no in(" + invoice_list + ")   ", d.con);
        //}
        //else
        //{
        //union query
        // ads1 = new MySqlDataAdapter("SELECT DATE_FORMAT(credit_note_date, '%d/%m/%Y') as 'CREDIT NOTE DATE',original_bill_no as 'Invoice_no',DATE_FORMAT( bill_date , '%d/%m/%Y') AS 'invoice_date',client_name as 'client_code' ,gst_no , ROUND( taxable_amt , 2) 'amount',ROUND( cgst , 2) 'cgst',ROUND( sgst , 2) 'sgst', ROUND( igst , 2) 'igst', ( taxable_amt  +  cgst  +  sgst  +  igst ) AS 'Total' FROM credit_debit_note WHERE client_name  = '" + ddl_client.SelectedItem + "' AND  comp_code  = '" + Session["COMP_CODE"].ToString() + "' and original_bill_no in(" + invoice_list + ") UNION SELECT  '' as  'CREDIT NOTE DATE',invoice_no,DATE_FORMAT(`invoice_date`, '%d/%m/%Y') as 'invoice_date',client_name as 'client_code', gst_no,ROUND(`amount`, 2)'amount',ROUND(`cgst`, 2) 'cgst', ROUND(`sgst`, 2)'sgst', ROUND(`igst`, 2)'igst',(amount+cgst+sgst+igst) as 'Total' FROM  pay_report_gst  WHERE client_code  = '" + ddl_client.SelectedValue + "' AND  comp_code  = '" + Session["COMP_CODE"].ToString() + "' AND  month  = '" + txt_date.Text.Substring(0, 2) + "' AND  year  = '" + txt_date.Text.Substring(3) + "' and invoice_no in(" + invoice_list + ")", d.con);
        //}

        string type = d.getsinglestring(" select type from credit_debit_note where `original_bill_no` IN (" + invoice_list + ") and client_name='" + ddl_client.SelectedItem + "' and comp_code  = '" + Session["COMP_CODE"].ToString() + "' and type='" + ddl_note_type.SelectedValue + "'");

        if (type == "1" || type == "2")
        {
            ads1 = new MySqlDataAdapter("SELECT invoice_no , DATE_FORMAT( invoice_date , '%d/%m/%Y') AS 'invoice_date', if(credit_debit_note.type='" + ddl_note_type.SelectedValue + "',DATE_FORMAT(`credit_note_date`, '%d/%m/%Y'),'') as 'CREDIT NOTE DATE', pay_report_gst.`client_name`,pay_report_gst.`state_name`, `pay_report_gst`.`type`,pay_report_gst . gst_no ,ROUND( pay_report_gst . amount , 2) 'amount',  ROUND( pay_report_gst . cgst , 2) 'cgst',ROUND( pay_report_gst . sgst , 2) 'sgst',ROUND( pay_report_gst . igst , 2) 'igst',( amount +  pay_report_gst . cgst +  pay_report_gst . sgst +  pay_report_gst . igst ) AS 'Total',`description_cr` FROM pay_report_gst  LEFT OUTER JOIN  credit_debit_note  ON  pay_report_gst . comp_code  =  credit_debit_note . comp_code  AND  pay_report_gst . invoice_no  =  credit_debit_note . original_bill_no WHERE credit_debit_note.client_code  = '" + ddl_client.SelectedValue + "' AND  pay_report_gst . comp_code  = '" + Session["COMP_CODE"].ToString() + "' AND  pay_report_gst . month  = '" + txt_date.Text.Substring(0, 2) + "' AND  pay_report_gst . year  = '" + txt_date.Text.Substring(3) + "' AND  pay_report_gst . invoice_no  IN (" + invoice_list + ")  group by invoice_no", d.con);
        }
        else
        {
            ads1 = new MySqlDataAdapter("SELECT invoice_no , DATE_FORMAT( invoice_date , '%d/%m/%Y') AS 'invoice_date',''  AS 'CREDIT NOTE DATE', pay_report_gst.`client_name`,pay_report_gst.`state_name`, `pay_report_gst`.`type`,pay_report_gst . gst_no ,ROUND( pay_report_gst . amount , 2) 'amount',  ROUND( pay_report_gst . cgst , 2) 'cgst',ROUND( pay_report_gst . sgst , 2) 'sgst',ROUND( pay_report_gst . igst , 2) 'igst',( amount +  pay_report_gst . cgst +  pay_report_gst . sgst +  pay_report_gst . igst ) AS 'Total',`description_cr` FROM pay_report_gst  LEFT  JOIN  credit_debit_note  ON  pay_report_gst . comp_code  =  credit_debit_note . comp_code  AND  pay_report_gst . invoice_no  =  credit_debit_note . original_bill_no WHERE pay_report_gst.client_code  = '" + ddl_client.SelectedValue + "' AND  pay_report_gst . comp_code  = '" + Session["COMP_CODE"].ToString() + "' AND  pay_report_gst . month  = '" + txt_date.Text.Substring(0, 2) + "' AND  pay_report_gst . year  = '" + txt_date.Text.Substring(3) + "' AND  pay_report_gst . invoice_no  IN (" + invoice_list + ")  ", d.con);
        }
        ads1.Fill(dt_item);
        if (dt_item.Rows.Count > 0)
        {
            gv_invoice_details.DataSource = dt_item;
            gv_invoice_details.DataBind();
            btn_submit.Visible = false;
            gv_check_invoice.Visible = false;
            check_invoice.Visible = false;
        }
        else
        {
            button.Visible = false;
            gv_show.Visible = false;
        }
        d.con.Close();
    }


    protected void gv_check_invoice_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_check_invoice.UseAccessibleHeader = false;
            gv_check_invoice.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }
    protected void gv_check_invoice_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.Cells[2].Text == "1")
            {
                //Find the TextBox control.
                CheckBox txtName = (e.Row.FindControl("chk_invoice") as CheckBox);
                txtName.Checked = true;
                txtName.Enabled = false;
            }
        }
    }
    protected void gv_invoice_details_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_invoice_details.UseAccessibleHeader = false;
            gv_invoice_details.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }
    protected void gv_invoice_details_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.Cells[2].Text == "1")
            {
                //Find the TextBox control.
                CheckBox txtName = (e.Row.FindControl("chk_invoice1") as CheckBox);
                txtName.Checked = true;
                txtName.Enabled = false;
            }
        }
    }
    protected void gv_status_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_status.UseAccessibleHeader = false;
            gv_status.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }
    protected void gv_status_RowDataBound(object sender, GridViewRowEventArgs e)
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
            DataRowView dr = (DataRowView)e.Row.DataItem;
            if (dr["aa"].ToString() != "0")
            {
                //LinkButton lb1 = e.Row.FindControl("unit_name") as LinkButton;
                //lb1.Visible = false;


                //  e.Row.Cells[14].Visible = false;
                // e.Row.Cells[15].Visible = false;

                LinkButton lb1 = e.Row.FindControl("lnk_remove_credit_debit") as LinkButton;
                lb1.Visible = false;




            }
        }

        e.Row.Cells[18].Visible = false;

    }
    protected void txt_amount_TextChanged(object sender, EventArgs e)
    {
        try
        {
            d.con.Open();

            GridViewRow row = (GridViewRow)(((TextBox)sender)).NamingContainer;
            double txt_amount = double.Parse(((TextBox)row.FindControl("txt_amount")).Text);


            string txt_taxable_amt = (row.FindControl("txt_amount") as System.Web.UI.WebControls.TextBox).Text;
            Double txt_taxable_amt1 = Convert.ToDouble(txt_taxable_amt);


            string txt_cgst_txt = (row.FindControl("txt_cgst") as System.Web.UI.WebControls.TextBox).Text;
            Double txt_cgst_txt1 = Convert.ToDouble(txt_cgst_txt);

            string txt_sgst_txt = (row.FindControl("txt_sgst") as System.Web.UI.WebControls.TextBox).Text;
            Double txt_sgst_txt1 = Convert.ToDouble(txt_sgst_txt);

            string txt_igst_txt = (row.FindControl("txt_igst") as System.Web.UI.WebControls.TextBox).Text;
            Double txt_igst_txt1 = Convert.ToDouble(txt_igst_txt);

            Double cgst = 0;
            Double sgst = 0;
            Double igst = 0;
            if (txt_cgst_txt1 == 0)
            {
                cgst = 0;
            }
            else
            {
                cgst = ((txt_taxable_amt1) * (0.09));
            }
            if (txt_sgst_txt1 == 0)
            {
                sgst = 0;
            }
            else
            { sgst = ((txt_taxable_amt1) * (0.09)); }
            if (txt_igst_txt1 == 0)
            {
                igst = 0;
            }
            else
            { igst = ((txt_taxable_amt1) * (0.18)); }


            Double All_total = (cgst + sgst + igst + txt_amount);

            TextBox txt_cgst = (TextBox)row.FindControl("txt_cgst");
            txt_cgst.Text = cgst.ToString();

            TextBox txt_sgst = (TextBox)row.FindControl("txt_sgst");
            txt_sgst.Text = sgst.ToString();

            TextBox txt_igst = (TextBox)row.FindControl("txt_igst");
            txt_igst.Text = igst.ToString();

            TextBox txt_total = (TextBox)row.FindControl("txt_total");
            txt_total.Text = All_total.ToString();

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            gv_show.Visible = true;
            button.Visible = true;
            d.con.Close();
        }
    }
    protected void btn_save_Click(object sender, EventArgs e)
    {
        try
        {
            hidtab.Value = "0";
            int res = 0;
            string invoice_list = "";
            foreach (GridViewRow row in gv_invoice_details.Rows)
            {
                string Invoice_no = (string)gv_invoice_details.DataKeys[row.RowIndex].Value;
                var checkbox = row.FindControl("chk_invoice1") as CheckBox;

                if (checkbox.Checked == true)
                {
                    invoice_list = invoice_list + "" + Invoice_no + "";

                }
                else
                {
                    Invoice_no = "";
                }
                string check_final_flag = "";
                string txt_credit_not_date = ((TextBox)row.FindControl("txt_credit_not_date")).Text;
                if (txt_credit_not_date != "")
                {
                    check_final_flag = d.getsinglestring("select Final_invoice_flag from credit_debit_note where client_name = '" + ddl_client.SelectedItem + "' AND `month` = '" + txt_credit_not_date.Substring(3, 2) + "' AND `year` = '" + txt_credit_not_date.Substring(6) + "' AND `original_bill_no` IN ('" + Invoice_no + "') and type='" + ddl_note_type.SelectedValue + "'");
                }
                if (check_final_flag == "1")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('This Invoice Number Already Final !!!')", true);
                    gv_show.Visible = true;
                    button.Visible = true;
                    return;
                }
                string bill_date = row.Cells[4].Text;
                string client_name = row.Cells[5].Text;
                string state_name = row.Cells[6].Text;
                string TYPE = row.Cells[7].Text;
                string gst_no = row.Cells[8].Text;

                TextBox txt_description = (TextBox)row.FindControl("txt_description_cr");
                string txt_description_cr = (txt_description.Text);



                string txt_amount1 = String.Format("{0:0.00}", ((TextBox)row.FindControl("txt_amount")).Text).Replace(",", "");
                string txt_cgst = String.Format("{0:0.00}", ((TextBox)row.FindControl("txt_cgst")).Text).Replace(",", "");
                string txt_sgst = String.Format("{0:0.00}", ((TextBox)row.FindControl("txt_sgst")).Text).Replace(",", "");
                string txt_igst = String.Format("{0:0.00}", ((TextBox)row.FindControl("txt_igst")).Text).Replace(",", "");
                string txt_total = String.Format("{0:0.00}", ((TextBox)row.FindControl("txt_total")).Text).Replace(",", "");
                if (invoice_list != "")
                {
                    if (txt_credit_not_date == "")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select Date... !!!');", true);
                        button.Visible = true;
                        gv_show.Visible = true;
                        return;
                    }
                    string check_invoice_entry = "";
                    check_invoice_entry = d.getsinglestring("select original_bill_no from credit_debit_note where client_name='" + client_name + "' and type='" + ddl_note_type.SelectedValue + "' and month='" + txt_credit_not_date.Substring(3, 2) + "' and year='" + txt_credit_not_date.Substring(6) + "'and original_bill_no='" + invoice_list + "'");
                    if (check_invoice_entry != "")
                    {
                        d.operation("delete from credit_debit_note where client_name='" + client_name + "' and type='" + ddl_note_type.SelectedValue + "' and month='" + txt_credit_not_date.Substring(3, 2) + "' and year='" + txt_credit_not_date.Substring(6) + "'and original_bill_no='" + invoice_list + "'");

                    }
                    string number = null;
                    MySqlCommand cmdmax = new MySqlCommand();
                    string initcode = "";
                    if (ddl_note_type.SelectedValue == "1")
                    {
                        cmdmax = new MySqlCommand("SELECT MAX(CAST(SUBSTRING(credit_note_no, 4, length(credit_note_no)-3) AS UNSIGNED)) FROM credit_debit_note WHERE comp_code='" + Session["comp_code"].ToString() + "' and Type='1'", d.con);
                        initcode = "CRN";
                    }
                    else if (ddl_note_type.SelectedValue == "2")
                    {
                        cmdmax = new MySqlCommand("SELECT MAX(CAST(SUBSTRING(credit_note_no, 4, length(credit_note_no)-3) AS UNSIGNED)) FROM credit_debit_note WHERE comp_code='" + Session["comp_code"].ToString() + "' and Type='2'", d.con);
                        initcode = "DRN";
                    }
                    d.con.Open();
                    MySqlDataReader drmax = cmdmax.ExecuteReader();



                    if (drmax.Read())
                    {

                        string str = drmax.GetValue(0).ToString();
                        if (str == "")
                        {
                            number = initcode.ToString() + "0001";
                        }
                        else
                        {
                            //number = (drmax.GetValue(0).ToString()) + 1;
                            int max_empcode = int.Parse(drmax.GetValue(0).ToString()) + 1;
                            if (max_empcode < 10)
                            {
                                number = initcode.ToString() + "000" + max_empcode;
                            }
                            else if (max_empcode >= 10 && max_empcode < 100)
                            {
                                number = initcode.ToString() + "00" + max_empcode;
                            }
                            else if (max_empcode >= 100 && max_empcode < 1000)
                            {
                                number = initcode.ToString() + "0" + max_empcode;
                            }
                            else if (max_empcode >= 1000 && max_empcode < 10000)
                            {
                                number = initcode.ToString() + "0" + max_empcode;
                            }
                            else if (max_empcode == 10000)
                            {
                                number = initcode.ToString() + "" + max_empcode;
                            }

                        }
                    }
                    string sql = "";
                    string set_field = "";
                    if (TYPE == "manpower")
                    {
                        sql = "SELECT COMPANY_NAME,COMP_ADDRESS1,COMP_ADDRESS2, COMP_CITY,COMP_STATE,PF_REG_NO,COMPANY_PAN_NO, COMPANY_TAN_NO,COMPANY_CIN_NO,SERVICE_TAX_REG_NO,UNIT_full_ADD1,unit_city,unit_gst_no,grade_desc,fromtodate,sum(tot_days_present) as 'tot_days_present',month_days ,housekeeiing_sac_code,Security_sac_code,grade_code,Field1 FROM pay_billing_unit_rate_history inner join pay_zone_master on pay_billing_unit_rate_history.comp_code=pay_zone_master.comp_code  and pay_billing_unit_rate_history.client_code=pay_zone_master.client_code  and  pay_billing_unit_rate_history.state_name=pay_zone_master.REGION  WHERE auto_invoice_no = '" + invoice_list + "'  and pay_billing_unit_rate_history.client_code='" + ddl_client.SelectedValue + "'   and type='GST' ";
                        set_field = " credit_debit_note. COMPANY_NAME = t1.COMPANY_NAME,credit_debit_note.COMP_ADDRESS1=t1.COMP_ADDRESS1, credit_debit_note.COMP_ADDRESS2=t1.COMP_ADDRESS2, credit_debit_note.COMP_CITY=t1.COMP_CITY, credit_debit_note.COMP_STATE=t1.COMP_STATE, credit_debit_note.PF_REG_NO=t1.PF_REG_NO,  credit_debit_note.COMPANY_PAN_NO=t1.COMPANY_PAN_NO,  credit_debit_note.COMPANY_TAN_NO=t1.COMPANY_TAN_NO,credit_debit_note.COMPANY_CIN_NO=t1.COMPANY_CIN_NO,credit_debit_note.SERVICE_TAX_REG_NO=t1.SERVICE_TAX_REG_NO,  credit_debit_note.UNIT_full_ADD1=t1.UNIT_full_ADD1, credit_debit_note.unit_city=t1.unit_city, credit_debit_note.unit_gst_no=t1.unit_gst_no, credit_debit_note.grade_desc=t1.grade_desc, credit_debit_note.fromtodate=t1.fromtodate,credit_debit_note.tot_days_present=t1.tot_days_present,credit_debit_note.month_days=t1.month_days,credit_debit_note.housekeeiing_sac_code=t1.housekeeiing_sac_code,credit_debit_note.Security_sac_code=t1.Security_sac_code,  credit_debit_note.grade_code=t1.grade_code,  credit_debit_note.gst_address = t1.Field1";
                    }
                    else if (TYPE != "manpower")
                    {
                        if (TYPE == "conveyance")
                        {
                            sql = "SELECT COMPANY_NAME,COMP_ADDRESS1,COMP_ADDRESS2, COMP_CITY,COMP_STATE,PF_REG_NO,COMPANY_PAN_NO, COMPANY_TAN_NO,COMPANY_CIN_NO,SERVICE_TAX_REG_NO,UNIT_full_ADD1,unit_city,unit_gst_no,grade_desc,fromtodate, count(`emp_code`) AS 'tot_days_present',month_days ,housekeeiing_sac_code,Security_sac_code,grade_code,Field1 FROM pay_billing_material_history  inner join pay_zone_master on pay_billing_material_history.comp_code=pay_zone_master.comp_code and pay_billing_material_history.client_code=pay_zone_master.client_code  WHERE auto_invoice_no = '" + invoice_list + "'  and pay_billing_material_history.client_code='" + ddl_client.SelectedValue + "' and  pay_zone_master.type='GST'";
                        }
                        else if (TYPE == "machine_rental")
                        {
                            sql = "SELECT distinct COMPANY_NAME,COMP_ADDRESS1,COMP_ADDRESS2, COMP_CITY,COMP_STATE,PF_REG_NO,COMPANY_PAN_NO, COMPANY_TAN_NO,COMPANY_CIN_NO,SERVICE_TAX_REG_NO,UNIT_full_ADD1,unit_city,unit_gst_no,'' as grade_desc,'' as fromtodate,'' as 'tot_days_present','' as month_days ,'' as housekeeiing_sac_code,'' as Security_sac_code,'' as grade_code,Field1 FROM pay_billing_rental_machine  inner join pay_zone_master on pay_billing_rental_machine.comp_code=pay_zone_master.comp_code and pay_billing_rental_machine.client_code=pay_zone_master.client_code  WHERE auto_invoice_no = '" + invoice_list + "'  and pay_billing_rental_machine.client_code='" + ddl_client.SelectedValue + "' and pay_zone_master.type='GST'";
                        }
                        else if (TYPE == "material")
                        {
                            sql = "SELECT COMPANY_NAME,COMP_ADDRESS1,COMP_ADDRESS2, COMP_CITY,COMP_STATE,PF_REG_NO,COMPANY_PAN_NO, COMPANY_TAN_NO,COMPANY_CIN_NO,SERVICE_TAX_REG_NO,UNIT_full_ADD1,unit_city,unit_gst_no,grade_desc,fromtodate,sum(tot_days_present) as 'tot_days_present',month_days ,housekeeiing_sac_code,Security_sac_code,grade_code,Field1 FROM pay_billing_material_history  inner join pay_zone_master on pay_billing_material_history.comp_code=pay_zone_master.comp_code and pay_billing_material_history.client_code=pay_zone_master.client_code  WHERE auto_invoice_no = '" + invoice_list + "'  and pay_billing_material_history.client_code='" + ddl_client.SelectedValue + "' and pay_zone_master.type='GST'";
                        }
                        else if (TYPE == "deepclean")
                        {
                            sql = "SELECT COMPANY_NAME,COMP_ADDRESS1,COMP_ADDRESS2, COMP_CITY,COMP_STATE,PF_REG_NO,COMPANY_PAN_NO, COMPANY_TAN_NO,COMPANY_CIN_NO,SERVICE_TAX_REG_NO,UNIT_full_ADD1,unit_city,unit_gst_no,grade_desc,fromtodate,sum(tot_days_present) as 'tot_days_present',month_days ,housekeeiing_sac_code,Security_sac_code,grade_code,Field1 FROM pay_billing_material_history  inner join pay_zone_master on pay_billing_material_history.comp_code=pay_zone_master.comp_code and pay_billing_material_history.client_code=pay_zone_master.client_code  WHERE auto_invoice_no = '" + invoice_list + "'  and pay_billing_material_history.client_code='" + ddl_client.SelectedValue + "' and pay_zone_master.type='GST'";
                        }
                        set_field = " credit_debit_note. COMPANY_NAME = t1.COMPANY_NAME,credit_debit_note.COMP_ADDRESS1=t1.COMP_ADDRESS1, credit_debit_note.COMP_ADDRESS2=t1.COMP_ADDRESS2, credit_debit_note.COMP_CITY=t1.COMP_CITY, credit_debit_note.COMP_STATE=t1.COMP_STATE, credit_debit_note.PF_REG_NO=t1.PF_REG_NO,  credit_debit_note.COMPANY_PAN_NO=t1.COMPANY_PAN_NO,  credit_debit_note.COMPANY_TAN_NO=t1.COMPANY_TAN_NO,credit_debit_note.COMPANY_CIN_NO=t1.COMPANY_CIN_NO,credit_debit_note.SERVICE_TAX_REG_NO=t1.SERVICE_TAX_REG_NO,  credit_debit_note.UNIT_full_ADD1=t1.UNIT_full_ADD1, credit_debit_note.unit_city=t1.unit_city, credit_debit_note.unit_gst_no=t1.unit_gst_no, credit_debit_note.grade_desc=t1.grade_desc, credit_debit_note.fromtodate=t1.fromtodate,credit_debit_note.tot_days_present=t1.tot_days_present,credit_debit_note.month_days=t1.month_days,credit_debit_note.housekeeiing_sac_code=t1.housekeeiing_sac_code,credit_debit_note.Security_sac_code=t1.Security_sac_code,  credit_debit_note.grade_code=t1.grade_code,  credit_debit_note.gst_address = t1.Field1";
                    }
                    res = d.operation("insert into credit_debit_note (comp_code,credit_note_no,credit_note_date,original_bill_no,bill_date,client_name,gst_no,taxable_amt,cgst,sgst,Igst,Total,Type,month,year,description_cr,client_code) values('" + Session["comp_code"].ToString() + "','" + number + "',str_to_date('" + txt_credit_not_date + "','%d/%m/%Y'),'" + invoice_list + "',str_to_date('" + bill_date + "','%d/%m/%Y'),'" + client_name + "','" + gst_no + "','" + txt_amount1 + "','" + txt_cgst + "','" + txt_sgst + "','" + txt_igst + "','" + txt_total + "','" + ddl_note_type.SelectedValue + "','" + txt_credit_not_date.Substring(3, 2) + "','" + txt_credit_not_date.Substring(6) + "','" + txt_description_cr + "','" + ddl_client.SelectedValue + "')");
                    string crn_no = d.getsinglestring("select credit_note_no from credit_debit_note where original_bill_no='" + invoice_list + "' and type='" + ddl_note_type.SelectedValue + "'");
                    d.operation("update credit_debit_note INNER JOIN (" + sql + " ) t1 SET " + set_field + " where credit_note_no='" + crn_no + "' and original_bill_no='" + invoice_list + "' ");
                    invoice_list = "";
                }
                if (res > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Save Successfully... !!!');", true);
                    button.Visible = true;
                    gv_show.Visible = true;
                    status_gv();

                }
                //else
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select Atleast One Record... !!!');", true);
                //    button.Visible = true;
                //    gv_show.Visible = true;
                //}
            }
            if (invoice_list == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select Atleast One Record... !!!');", true);
                button.Visible = true;
                gv_show.Visible = true;
            }

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            //button.Visible = false;
            d.con.Close();
        }
    }

    protected void btn_cr_exl_Click(object sender, EventArgs e)
    {
        try
        {
            hidtab.Value = "0";
            string sql = "";

            string status = "" + ddl_note_type.SelectedValue + "";
            string invoice_list = "";
            foreach (GridViewRow gvrow in gv_invoice_details.Rows)
            {
                string Invoice_no = (string)gv_invoice_details.DataKeys[gvrow.RowIndex].Value;
                var checkbox = gvrow.FindControl("chk_invoice1") as CheckBox;

                if (checkbox.Checked == true)
                {
                    invoice_list = invoice_list + "'" + Invoice_no + "',";

                    //invoice_list = invoice_list.Replace("'", "  ");

                    // b_amt = b_amt + "'" + Balanced_amount + "'";
                }
            }
            if (invoice_list == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please Select Invoice !!!')", true);
                gv_show.Visible = true;
                button.Visible = true;
                return;
            }
            if (invoice_list.Length > 0)
            {
                invoice_list = invoice_list.Substring(0, invoice_list.Length - 1);
            }
            else { invoice_list = "''"; }

            string[] invoice_no = invoice_list.Split(',');
            string manual_invoice_type = "";
            sql = "SELECT credit_debit_note . comp_code ,pay_report_gst . type ,credit_note_no ,DATE_FORMAT( credit_note_date , '%d/%m/%Y') AS 'credit_note_date',credit_debit_note.month,credit_debit_note.year,original_bill_no , DATE_FORMAT( bill_date , '%d/%m/%Y') AS 'bill_date', credit_debit_note . client_name ,credit_debit_note . gst_no ,pay_report_gst . state_name ,taxable_amt ,credit_debit_note . cgst ,credit_debit_note . sgst ,credit_debit_note . Igst , Total  from credit_debit_note INNER JOIN  pay_report_gst  ON  credit_debit_note . comp_code  =  pay_report_gst . comp_code AND  credit_debit_note . original_bill_no  =  pay_report_gst . invoice_no  where credit_debit_note.Type='" + status + "' and `original_bill_no` in(" + invoice_list + ")";

            MySqlDataAdapter adp1 = new MySqlDataAdapter(sql, d.con);
            DataSet ds = new DataSet();
            adp1.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {
                Response.Clear();
                Response.Buffer = true;
                if (ddl_note_type.SelectedValue == "1")
                {
                    Response.AddHeader("content-disposition", "attachment;filename=CREDIT_NOTE_REPORT_" + ddl_client.SelectedItem.Text.Replace(" ", "_") + ".xls");
                }
                else if (ddl_note_type.SelectedValue == "2")
                {
                    Response.AddHeader("content-disposition", "attachment;filename=DEBIT_NOTE_REPORT_" + ddl_client.SelectedItem.Text.Replace(" ", "_") + ".xls");
                }
                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                Repeater Repeater1 = new Repeater();
                Repeater1.DataSource = ds;
                Repeater1.HeaderTemplate = new MyTemplate1(ListItemType.Header, ds, status, manual_invoice_type);
                Repeater1.ItemTemplate = new MyTemplate1(ListItemType.Item, ds, status, manual_invoice_type);
                Repeater1.FooterTemplate = new MyTemplate1(ListItemType.Footer, null, status, manual_invoice_type);
                Repeater1.DataBind();

                System.IO.StringWriter stringWrite = new System.IO.StringWriter();
                System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);
                Repeater1.RenderControl(htmlWrite);

                string style = @"<style> .textmode { } </style>";
                Response.Write(style);
                Response.Output.Write(stringWrite.ToString());
                Response.Flush();
                Response.End();
                d.con1.Close();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No Matching Records Found.');", true);
                gv_show.Visible = true;
                button.Visible = true;
                return;
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            d.con1.Close();
        }

    }

    // for clientwise excel 01-06-2020 komal

    protected void btn_excel_clientwise_Click(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        try
        {
            //string invoice_date = "" + txt_invoice_date.Text + "";

            //if (invoice_date == "")
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select Invoice Date !!');", true);
            //    btn_final_invoice.Focus();
            //    return;
            //}



            string sql = null;
            string status = " ", unit_code = "";
            if (ddl_unit_name.SelectedValue != "ALL" && ddl_unit_name.SelectedValue != "Select")
            {
                unit_code = "AND pay_report_gst.unit_code='" + ddl_unit_name.SelectedValue + "'";
            }
            string manual_invoice_type = "" + ddl_manual_invoice_type.SelectedValue + "";
            if (ddl_manual_invoice_type.SelectedValue == "0")
            {

                if (ddl_client_manual.SelectedValue == "DHFL")
                {

                    sql = " select client_name,state_name, invoice_no,DATE_FORMAT(invoice_date, '%d/%m/%Y') AS 'invoice_date',amount,cgst,sgst,igst,manual_grand_total,gst_no,manual_invoice_bill_type  from pay_report_gst where comp_code = '" + Session["comp_code"].ToString() + "' and manual_invoice_type = '" + ddl_manual_invoice_type.SelectedValue + "' and type = 'manual' and `client_code` = '" + ddl_client_manual.SelectedValue + "' and `state_name` = '" + ddl_state.SelectedValue + "' " + unit_code + " and `manual_month` = '" + txt_manual_date.Text + "' and manual_region = '" + ddlregion_manual.SelectedValue + "'";

                }
                else
                {

                    //sql = " select client_name,state_name, invoice_no,invoice_date,amount,cgst,sgst,igst,(cgst+sgst+igst) as 'total',gst_no from pay_report_gst where comp_code = '"+Session["comp_code"].ToString()+"' and manual_invoice_type = '" + ddl_manual_invoice_type.SelectedValue + "' and type = 'manual'";
                    sql = " select client_name,state_name, invoice_no,DATE_FORMAT(invoice_date, '%d/%m/%Y') AS 'invoice_date',amount,cgst,sgst,igst,manual_grand_total,gst_no,manual_invoice_bill_type from pay_report_gst where comp_code = '" + Session["comp_code"].ToString() + "' and manual_invoice_type = '" + ddl_manual_invoice_type.SelectedValue + "' and type = 'manual' and `client_code` = '" + ddl_client_manual.SelectedValue + "' and `state_name` = '" + ddl_state.SelectedValue + "' " + unit_code + " and `manual_month` = '" + txt_manual_date.Text + "'";
                }
            }

            else if (ddl_manual_invoice_type.SelectedValue == "1")
            {
                sql = " select state_name,invoice_no,DATE_FORMAT(invoice_date, '%d/%m/%Y') AS 'invoice_date', invoice_category,bill_shipping_add,amount,cgst,sgst,igst,manual_grand_total,gst_no,gst_address,client_name,manual_invoice_bill_type from pay_report_gst where comp_code = '" + Session["comp_code"].ToString() + "' and manual_invoice_type = '" + ddl_manual_invoice_type.SelectedValue + "' and type = 'manual' and state_name = '" + ddl_state_name_other.SelectedValue + "' " + unit_code + "  and `manual_month` = '" + txt_manual_date.Text + "' ";

            }
            MySqlDataAdapter adp1 = new MySqlDataAdapter(sql, d.con);
            DataSet ds = new DataSet();
            adp1.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {
                Response.Clear();
                Response.Buffer = true;
                if (ddl_manual_invoice_type.SelectedValue == "0")
                {
                    Response.AddHeader("content-disposition", "attachment;filename=CLIENTWISE_MANUAL_EXCEL_" + ddl_client.SelectedItem.Text.Replace(" ", "_") + ".xls");
                }
                else if (ddl_manual_invoice_type.SelectedValue == "1")
                {
                    Response.AddHeader("content-disposition", "attachment;filename=OTHER_MANUAL_EXCEL_" + ddl_state_name_other.SelectedItem.Text.Replace(" ", "_") + ".xls");
                }

                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                Repeater Repeater1 = new Repeater();
                Repeater1.DataSource = ds;
                Repeater1.HeaderTemplate = new MyTemplate1(ListItemType.Header, ds, status, manual_invoice_type);
                Repeater1.ItemTemplate = new MyTemplate1(ListItemType.Item, ds, status, manual_invoice_type);
                Repeater1.FooterTemplate = new MyTemplate1(ListItemType.Footer, null, status, manual_invoice_type);
                Repeater1.DataBind();

                System.IO.StringWriter stringWrite = new System.IO.StringWriter();
                System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);
                Repeater1.RenderControl(htmlWrite);

                string style = @"<style> .textmode { } </style>";
                Response.Write(style);
                Response.Output.Write(stringWrite.ToString());
                Response.Flush();
                Response.End();
                d.con1.Close();

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No Matching Records Found.');", true);
            }

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con1.Close();
        }

    }


    protected void btn_excel_clientwise_other_Click(object sender, EventArgs e)
    {
        hidtab.Value = "3";
        try
        {
            string sql = null;
            string status = " ";

            string manual_invoice_type = "0";

            if (ddl_client_manual_other.SelectedValue == "DHFL")
            {

                sql = " select client_name,state_name, invoice_no,DATE_FORMAT(invoice_date, '%d/%m/%Y') AS 'invoice_date',amount,cgst,sgst,igst,manual_grand_total,gst_no,manual_invoice_bill_type from pay_report_gst where comp_code = '" + Session["comp_code"].ToString() + "' and type = 'manual_other' and `client_code` = '" + ddl_client_manual_other.SelectedValue + "' and `state_name` = '" + ddl_state_other.SelectedItem.Text + "' and `manual_month` = '" + txt_manual_date_other.Text + "' and manual_region = '" + ddlregion_manual_other.SelectedValue + "' and invoice_no = '" + txt_invoice_no_other.Text + "'";

            }
            else
            {
                sql = " select client_name,state_name, invoice_no,DATE_FORMAT(invoice_date, '%d/%m/%Y') AS 'invoice_date',amount,cgst,sgst,igst,manual_grand_total,gst_no,manual_invoice_bill_type from pay_report_gst where comp_code = '" + Session["comp_code"].ToString() + "' and type = 'manual_other' and `client_code` = '" + ddl_client_manual_other.SelectedValue + "' and `state_name` = '" + ddl_state_other.SelectedItem.Text + "' and `manual_month` = '" + txt_manual_date_other.Text + "' and invoice_no = '" + txt_invoice_no_other.Text + "'";
            }
            MySqlDataAdapter adp1 = new MySqlDataAdapter(sql, d.con);
            DataSet ds = new DataSet();
            adp1.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {
                Response.Clear();
                Response.Buffer = true;

                Response.AddHeader("content-disposition", "attachment;filename=CLIENTWISE_MANUAL_EXCEL_" + ddl_client_manual_other.SelectedItem.Text.Replace(" ", "_") + ".xls");

                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                Repeater Repeater1 = new Repeater();
                Repeater1.DataSource = ds;
                Repeater1.HeaderTemplate = new MyTemplate1(ListItemType.Header, ds, status, manual_invoice_type);
                Repeater1.ItemTemplate = new MyTemplate1(ListItemType.Item, ds, status, manual_invoice_type);
                Repeater1.FooterTemplate = new MyTemplate1(ListItemType.Footer, null, status, manual_invoice_type);
                Repeater1.DataBind();

                System.IO.StringWriter stringWrite = new System.IO.StringWriter();
                System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);
                Repeater1.RenderControl(htmlWrite);

                string style = @"<style> .textmode { } </style>";
                Response.Write(style);
                Response.Output.Write(stringWrite.ToString());
                Response.Flush();
                Response.End();
                d.con1.Close();

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No Matching Records Found.');", true);
            }

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con1.Close();
        }

    }

    //end

    public class MyTemplate1 : ITemplate
    {

        ListItemType type;
        LiteralControl lc;
        DataSet ds;
        string status;
        string manual_invoice_type;
        int i = 0;
        double txt_amt = 0, cgst = 0, sgst = 0, igst = 0, manual_grand_total = 0, Total = 0;
        static int ctr;
        public MyTemplate1(ListItemType type, DataSet ds, string status, string manual_invoice_type)
        {
            this.type = type;
            this.ds = ds;
            this.status = status;
            this.manual_invoice_type = manual_invoice_type;
            ctr = 0;
        }
        public void InstantiateIn(Control container)
        {

            switch (type)
            {
                case ListItemType.Header:

                    // manual clientwise and other excel 01-06-2020 komal

                    if (manual_invoice_type != "")
                    {
                        if (manual_invoice_type == "0")
                        {

                            lc = new LiteralControl("<table border=1><table border=1><th bgcolor=yellow colspan=12 align=center> Clientwise Manual Invoice </th><tr><th>SR. NO.</th><th>CLIENT NAME</th><th>STATE NAME</th><th>INVOICE NO</th><th>INVOICE DATE</th><th>GST NO</th><th>AMOUNT</th><th>CGST</th><th>SGST</th><th>IGST</th><th>TOTAL</th><th>BILLING TYPE</th></tr>");

                        }
                        else if (manual_invoice_type == "1")
                        {

                            lc = new LiteralControl("<table border=1><table border=1><th bgcolor=yellow colspan=13 align=center> Other Manual Invoice </th><tr><th>SR. NO.</th><th>INVOICE NO</th><th>INVOICE DATE</th><th>BILL TO PARTY</th><th>STATE NAME</th><th>GST ADDRESS</th><th>GST NO</th><th>AMOUNT</th><th>CGST</th><th>SGST</th><th>IGST</th><th>TOTAL</th><th>BILLING TYPE</th></tr>");

                        }


                    }

                         /// end 01-06-2020 komal

                    else if (manual_invoice_type == "")
                    {

                        if (status == "1")
                        {
                            lc = new LiteralControl("<table border=1><th bgcolor=yellow colspan=16 align=center>" + ds.Tables[0].Rows[ctr]["client_name"] + "</th><table border=1><th bgcolor=yellow colspan=16 align=center> CREDIT NOTE </th><tr><th>SR. NO.</th><th>BILLING TYPE</th><th>CREDIT NOTE NO</th><th>CREDIT NOTE DATE</th><th>CREDIT NOTE MONTH</th><th>CREDIT NOTE YEAR</th><th>ORIGINAL BILL NO</th><th>ORIGINAL BILL DATE</th><th>CLIENT NAME</th><th>GST NO</th><th>STATE NAME</th><th>TAXABLE AMOUNT</th><th>CGST 9%</th><th>SGST 9%</th><th>IGST 18%</th><th>TOTAL</th></tr>");
                        }
                        else
                        {
                            lc = new LiteralControl("<table border=1><th bgcolor=yellow colspan=16 align=center>" + ds.Tables[0].Rows[ctr]["client_name"] + "</th><table border=1><th bgcolor=yellow colspan=16 align=center> DEBIT NOTE </th><tr><th>SR. NO.</th><th>BILLING TYPE</th><th>DEBIT NOTE NO</th><th>DEBIT NOTE DATE</th><th>DEBIT NOTE YEAR</th><th>DEBIT NOTE YEAR</th><th>ORIGINAL BILL NO</th><th>ORIGINAL BILL DATE</th><th>CLIENT NAME</th><th>GST NO</th><th>STATE NAME</th><th>TAXABLE AMOUNT</th><th>CGST 9%</th><th>SGST 9%</th><th>IGST 18%</th><th>TOTAL</th></tr>");
                        }


                    }
                    break;
                case ListItemType.Item:

                    // manual clientwise and other excel 01-06-2020 komal

                    if (manual_invoice_type != "")
                    {
                        if (manual_invoice_type == "0")
                        {

                            lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["client_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["state_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["invoice_no"] + "</td><td>" + ds.Tables[0].Rows[ctr]["invoice_date"] + "</td><td>" + ds.Tables[0].Rows[ctr]["gst_no"] + "</td><td>" + ds.Tables[0].Rows[ctr]["amount"] + "</td><td>" + ds.Tables[0].Rows[ctr]["cgst"] + "</td><td>" + ds.Tables[0].Rows[ctr]["sgst"] + "</td><td>" + ds.Tables[0].Rows[ctr]["igst"] + "</td><td>" + ds.Tables[0].Rows[ctr]["manual_grand_total"] + "</td><td>" + ds.Tables[0].Rows[ctr]["manual_invoice_bill_type"] + "</td></tr>");

                        }
                        else if (manual_invoice_type == "1")
                        {
                            lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["invoice_no"] + "</td><td>" + ds.Tables[0].Rows[ctr]["invoice_date"] + "</td><td>" + ds.Tables[0].Rows[ctr]["client_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["state_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["gst_address"] + "</td><td>" + ds.Tables[0].Rows[ctr]["gst_no"] + "</td><td>" + ds.Tables[0].Rows[ctr]["amount"] + "</td><td>" + ds.Tables[0].Rows[ctr]["cgst"] + "</td><td>" + ds.Tables[0].Rows[ctr]["sgst"] + "</td><td>" + ds.Tables[0].Rows[ctr]["igst"] + "</td><td>" + ds.Tables[0].Rows[ctr]["manual_grand_total"] + "</td><td>" + ds.Tables[0].Rows[ctr]["manual_invoice_bill_type"] + "</td></tr>");
                        }
                    }

                    /// end 01-06-2020 komal
                    /// 
                    if (manual_invoice_type == "")
                    {
                        lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["type"] + "</td><td>" + ds.Tables[0].Rows[ctr]["credit_note_no"] + "</td><td>'" + ds.Tables[0].Rows[ctr]["credit_note_date"] + "</td><td>'" + ds.Tables[0].Rows[ctr]["month"] + "</td><td>" + ds.Tables[0].Rows[ctr]["year"] + "</td><td>'" + ds.Tables[0].Rows[ctr]["original_bill_no"] + "</td><td>" + ds.Tables[0].Rows[ctr]["bill_date"] + "</td><td>" + ds.Tables[0].Rows[ctr]["client_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["gst_no"] + "</td><td>" + ds.Tables[0].Rows[ctr]["state_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["taxable_amt"] + "</td><td>" + ds.Tables[0].Rows[ctr]["cgst"] + "</td><td>" + ds.Tables[0].Rows[ctr]["sgst"] + "</td><td>" + ds.Tables[0].Rows[ctr]["igst"] + "</td><td>" + ds.Tables[0].Rows[ctr]["Total"] + "</td></tr>");

                        txt_amt = txt_amt + double.Parse(ds.Tables[0].Rows[ctr]["taxable_amt"].ToString());
                        cgst = cgst + double.Parse(ds.Tables[0].Rows[ctr]["cgst"].ToString());
                        sgst = sgst + double.Parse(ds.Tables[0].Rows[ctr]["sgst"].ToString());
                        igst = igst + double.Parse(ds.Tables[0].Rows[ctr]["igst"].ToString());
                        Total = Total + double.Parse(ds.Tables[0].Rows[ctr]["Total"].ToString());
                        if (ds.Tables[0].Rows.Count == ctr + 1)
                        {
                            lc.Text = lc.Text + "<tr><b><td align=center colspan = 11>Total</td></b><td>" + Math.Round((txt_amt), 2) + "</td><td>" + Math.Round((cgst), 2) + "</td><td>" + Math.Round((sgst), 2) + "</td><td>" + Math.Round((igst), 2) + "</td><td>" + Math.Round((Total), 2) + "</td></tr>";
                        }

                    }

                    ctr++;
                    break;
                case ListItemType.Footer:
                    lc = new LiteralControl("</table>");
                    ctr = 0;
                    break;
            }
            container.Controls.Add(lc);
        }
    }
    protected void status_gv()
    {
        MySqlCommand cmd1 = null;
        if (ddl_client.SelectedValue != "Select")
        {
            cmd1 = new MySqlCommand("SELECT  case when credit_debit_note . type=1 then 'Credit' when credit_debit_note.type='2' then 'Debit' end as 'Type'  ,credit_note_no ,credit_debit_note.`client_name`,credit_debit_note . month ,credit_debit_note . year ,original_bill_no , DATE_FORMAT( bill_date , '%d/%m/%Y') AS 'bill_date',credit_debit_note . gst_no , pay_report_gst . state_name ,taxable_amt ,credit_debit_note . cgst ,credit_debit_note . sgst , credit_debit_note . Igst , Total,case when Final_invoice_flag = '0' then 'Pending' when Final_invoice_flag= '1' then 'Final' end as 'Final_invoice_flag',Final_invoice_flag as 'aa',description_cr FROM credit_debit_note INNER JOIN  pay_report_gst  ON  credit_debit_note . comp_code  =  pay_report_gst . comp_code  AND  credit_debit_note . original_bill_no  =  pay_report_gst . invoice_no  where credit_debit_note.client_name='" + ddl_client.SelectedItem + "' and credit_debit_note.comp_code='" + Session["COMP_CODE"].ToString() + "' ", d1.con);
        }
        else
        {
            cmd1 = new MySqlCommand("SELECT  case when credit_debit_note . type=1 then 'Credit' when credit_debit_note.type='2' then 'Debit' end as 'Type'  ,credit_note_no ,credit_debit_note.`client_name`,credit_debit_note . month ,credit_debit_note . year ,original_bill_no , DATE_FORMAT( bill_date , '%d/%m/%Y') AS 'bill_date',credit_debit_note . gst_no , pay_report_gst . state_name ,taxable_amt ,credit_debit_note . cgst ,credit_debit_note . sgst , credit_debit_note . Igst , Total,case when  Final_invoice_flag = '0' then 'Pending' when Final_invoice_flag= '1' then 'Final' end as 'Final_invoice_flag', Final_invoice_flag as 'aa',description_cr  FROM credit_debit_note INNER JOIN  pay_report_gst  ON  credit_debit_note . comp_code  =  pay_report_gst . comp_code  AND  credit_debit_note . original_bill_no  =  pay_report_gst . invoice_no  where credit_debit_note.comp_code='" + Session["COMP_CODE"].ToString() + "'  ", d1.con);
        }
        d1.con.Open();
        try
        {
            MySqlDataReader dr1 = cmd1.ExecuteReader();
            if (dr1.HasRows)
            {

                DataTable dt = new DataTable();
                dt.Load(dr1);
                gv_status.DataSource = dt;
                gv_status.DataBind();
                gv_status.Visible = true;
            }
            else
            {
                DataTable dt = new DataTable();
                dt.Load(dr1);
                gv_status.DataSource = dt;
                gv_status.DataBind();
            }
            dr1.Close();
        }
        catch (Exception ex) { throw ex; }
        finally { d1.con.Close(); }

    }
    protected void btn_cr_invoice_Click(object sender, EventArgs e)
    {
        try
        {
            hidtab.Value = "0";
            read_the_rpt_data(1);
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
            d.con1.Close();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            // File.Delete(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "client_bill_invoice_club_bajaj.pdf");
        }
    }

    protected void btn_cr_final_invoice_Click(object sender, EventArgs e)
    {
        try
        {
            hidtab.Value = "0";
            read_the_rpt_data(2);
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
            d.con1.Close();

            GC.Collect();
            GC.WaitForPendingFinalizers();
            // File.Delete(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "client_bill_invoice_club_bajaj.pdf");
        }
    }

    protected void read_the_rpt_data(int counter)
    {
        try
        {
            string headerpath = null;
            string footerpath = null;


            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
            MySqlDataAdapter cmd_item = null;

            //d.con.Open();
            string invoice_list = "";
            string Invoice_no = "";
            string check_final_flag = "";
            string txt_credit_not_date = "";
            string credit_note_no = "";
            string note_no = "";
            string downloadname = "Invoice";
            int result = 0;
            string query = null;
            string billing_type = "";
            ReportDocument crystalReport = new ReportDocument();

            reportQueue.Enqueue(crystalReport);
            if (reportQueue.Count > 5) ((ReportDocument)reportQueue.Dequeue()).Dispose();

            if (counter == 3)
            {
                foreach (GridViewRow gvrow in credit_history_gv.Rows)
                {
                    Invoice_no = (string)credit_history_gv.DataKeys[gvrow.RowIndex].Value;
                    var checkbox = gvrow.FindControl("chk_history_invoice") as CheckBox;

                    if (checkbox.Checked == true)
                    {
                        invoice_list = invoice_list + "'" + Invoice_no + "',";
                        credit_note_no = gvrow.Cells[3].Text;
                        note_no = note_no + "'" + credit_note_no + "',";
                    }
                    else
                    {
                        Invoice_no = "";
                    }
                }
                if (invoice_list == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please Select Invoice !!!')", true);
                    return;
                }
                if (invoice_list.Length > 0)
                {
                    invoice_list = invoice_list.Substring(0, invoice_list.Length - 1);
                }
                else { invoice_list = "''"; }
                if (note_no.Length > 0)
                {
                    note_no = note_no.Substring(0, note_no.Length - 1);
                }
                else { note_no = "''"; }

                string[] invoice_no = invoice_list.Split(',');
                if (counter == 3)
                {
                    query = "(SELECT credit_debit_note . comp_code ,credit_debit_note . client_name as 'client_code' ,credit_debit_note . original_bill_no  AS 'Expr1', DATE_FORMAT( credit_debit_note . bill_date , '%d/%m/%Y') AS 'unit_city',credit_debit_note . credit_note_no  AS 'zone',DATE_FORMAT( credit_debit_note . credit_note_date , '%d/%m/%Y') AS 'type', COMPANY_NAME ,COMP_ADDRESS1  AS 'ADDRESS1',COMP_ADDRESS2  AS 'ADDRESS2',COMP_CITY  AS 'CITY',COMP_STATE  AS 'STATE',PF_REG_NO ,COMPANY_PAN_NO ,COMPANY_TAN_NO ,COMPANY_CIN_NO ,SERVICE_TAX_REG_NO , `state_name` AS 'STATE_NAME',UNIT_full_ADD1  AS 'UNIT_ADD1','' AS 'UNIT_ADD2',unit_city  AS 'UNIT_CITY',unit_gst_no ,grade_desc  AS 'Expr1',fromtodate  AS 'start_end_date', tot_days_present AS 'TOT_DAYS_PRESENT',month_days ,(ROUND( credit_debit_note . CGST , 2)) AS 'month',(ROUND( credit_debit_note . SGST , 2)) AS 'year', (ROUND(`credit_debit_note`.`IGST`, 2)) AS 'ESIC_REG_NO',(ROUND(`credit_debit_note`.`taxable_amt`,2)) AS 'grand_total',(ROUND(`credit_debit_note`.`total`,2)) AS 'total', CONCAT('January', ' ', '2020') AS 'month',housekeeiing_sac_code ,Security_sac_code  ,if(pay_report_gst.type='conveyance','No Of Manpower','No Of Paid Days') as 'designation',credit_debit_note.gst_address as 'other' FROM credit_debit_note     INNER JOIN  pay_report_gst ON credit_debit_note.original_bill_no = pay_report_gst.invoice_no  WHERE credit_debit_note . original_bill_no  in (" + invoice_list + ") and credit_debit_note.credit_note_no in (" + note_no + ") group by original_bill_no)";
                }
                if (ddl_type_history_credit.SelectedValue == "1")
                {
                    crystalReport.Load(Server.MapPath("~/credit_note.rpt"));
                }
                else if (ddl_type_history_credit.SelectedValue == "2")
                {
                    crystalReport.Load(Server.MapPath("~/debit_note.rpt"));
                }
            }
            else
            {
                foreach (GridViewRow gvrow in gv_invoice_details.Rows)
                {
                    Invoice_no = (string)gv_invoice_details.DataKeys[gvrow.RowIndex].Value;
                    var checkbox = gvrow.FindControl("chk_invoice1") as CheckBox;

                    if (checkbox.Checked == true)
                    {
                        invoice_list = invoice_list + "'" + Invoice_no + "',";
                        billing_type = gvrow.Cells[7].Text;
                        //invoice_list = invoice_list.Replace("'", "  ");

                        // b_amt = b_amt + "'" + Balanced_amount + "'";
                    }
                    else
                    {
                        Invoice_no = "";
                    }
                    // string check_final_flag = "";

                    if (Invoice_no != "")
                    {
                        txt_credit_not_date = ((TextBox)gvrow.FindControl("txt_credit_not_date")).Text;
                        if (counter == 2)
                        {
                            if (txt_credit_not_date != "")
                            {
                                check_final_flag = d.getsinglestring("select Final_invoice_flag from credit_debit_note where client_name = '" + ddl_client.SelectedValue + "' AND `month` = '" + txt_credit_not_date.Substring(3, 2) + "' AND `year` = '" + txt_credit_not_date.Substring(6) + "' AND `original_bill_no` IN ('" + Invoice_no + "') and type='" + ddl_note_type.SelectedValue + "'");
                            }
                            if (check_final_flag != "1")
                            {
                                d.operation(" UPDATE credit_debit_note SET Final_invoice_flag = '1' WHERE client_name = '" + ddl_client.SelectedItem + "' AND month = '" + txt_credit_not_date.Substring(3, 2) + "' AND year = '" + txt_credit_not_date.Substring(6) + "' AND original_bill_no in ('" + Invoice_no + "') and type='" + ddl_note_type.SelectedValue + "'");

                            }

                        }

                    }
                }
                if (invoice_list == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please Select Invoice !!!')", true);
                    gv_show.Visible = true;
                    button.Visible = true;
                    return;
                }
                if (invoice_list.Length > 0)
                {
                    invoice_list = invoice_list.Substring(0, invoice_list.Length - 1);
                }
                else { invoice_list = "''"; }

                string[] invoice_no = invoice_list.Split(',');
                string[] type_billing = billing_type.Split(',');
                d.con1.Open();
                string check_no_db = d.getsinglestring("SELECT original_bill_no FROM  credit_debit_note  WHERE  client_name  = '" + ddl_client.SelectedItem + "'  and original_bill_no in(" + invoice_list + ")");
                if (check_no_db == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No Record Found... !!!');", true);
                    gv_show.Visible = true;
                    button.Visible = true;
                    return;
                }


                if (counter == 1)
                {
                    // query = "(SELECT credit_debit_note . comp_code ,credit_debit_note . client_name ,credit_debit_note . original_bill_no  AS 'Expr1', DATE_FORMAT( credit_debit_note . bill_date , '%d/%m/%Y') AS 'unit_city', COMPANY_NAME ,COMP_ADDRESS1  AS 'ADDRESS1',COMP_ADDRESS2  AS 'ADDRESS2',COMP_CITY  AS 'CITY',COMP_STATE  AS 'STATE',PF_REG_NO ,COMPANY_PAN_NO ,COMPANY_TAN_NO ,COMPANY_CIN_NO ,SERVICE_TAX_REG_NO ,ESIC_REG_NO , `pay_report_gst`.`state_name` AS 'STATE_NAME',UNIT_full_ADD1  AS 'UNIT_ADD1','' AS 'UNIT_ADD2',unit_city  AS 'UNIT_CITY',unit_gst_no ,grade_desc  AS 'Expr1',fromtodate  AS 'start_end_date',SUM( tot_days_present ) AS 'TOT_DAYS_PRESENT',month_days ,(ROUND( credit_debit_note . CGST , 2)) AS 'CGST',(ROUND( credit_debit_note . SGST , 2)) AS 'SGST',(ROUND( credit_debit_note . IGST , 2)) AS 'IGST',((ROUND(( credit_debit_note . taxable_amt )+ ( credit_debit_note . CGST ) + ( credit_debit_note . SGST )+ ( credit_debit_note . igst )))) AS 'total', CONCAT('January', ' ', '2020') AS 'month',housekeeiing_sac_code ,Security_sac_code ,pay_billing_unit_rate_history . grade_code  AS 'designation'FROM credit_debit_note  INNER JOIN  pay_billing_unit_rate_history  ON  credit_debit_note . comp_code  =  pay_billing_unit_rate_history . comp_code   INNER JOIN `pay_report_gst` ON `credit_debit_note`.`original_bill_no` = `pay_report_gst`.`invoice_no`  WHERE credit_debit_note . original_bill_no  in (" + invoice_list + ") and credit_debit_note.type='" + ddl_note_type.SelectedValue + "'   group by original_bill_no)";
                    query = "(SELECT credit_debit_note . comp_code ,credit_debit_note . client_name as 'client_code' ,credit_debit_note . original_bill_no  AS 'Expr1', DATE_FORMAT( credit_debit_note . bill_date , '%d/%m/%Y') AS 'unit_city', COMPANY_NAME ,COMP_ADDRESS1  AS 'ADDRESS1',COMP_ADDRESS2  AS 'ADDRESS2',COMP_CITY  AS 'CITY',COMP_STATE  AS 'STATE',PF_REG_NO ,COMPANY_PAN_NO  ,COMPANY_CIN_NO ,SERVICE_TAX_REG_NO , `state_name` AS 'STATE_NAME',UNIT_full_ADD1  AS 'UNIT_ADD1','' AS 'UNIT_ADD2',unit_city  AS 'UNIT_CITY',unit_gst_no ,grade_desc  AS 'Expr1',fromtodate  AS 'start_end_date', tot_days_present  AS 'TOT_DAYS_PRESENT',month_days ,(ROUND( credit_debit_note . CGST , 2)) AS 'month',(ROUND( credit_debit_note . SGST , 2)) AS 'year', (ROUND(`credit_debit_note`.`IGST`, 2)) AS 'ESIC_REG_NO',(ROUND(`credit_debit_note`.`taxable_amt`,2)) AS 'grand_total',(ROUND(`credit_debit_note`.`total`,2)) AS 'total',housekeeiing_sac_code ,Security_sac_code ,if(pay_report_gst.type='conveyance','No Of Manpower','No Of Paid Days') as 'designation',if(credit_debit_note.comp_code = 'C02','Ranchi','Pune') as 'COMPANY_TAN_NO',credit_debit_note.gst_address as 'other' FROM credit_debit_note  INNER JOIN `pay_report_gst` ON `credit_debit_note`.`original_bill_no` = `pay_report_gst`.`invoice_no`  WHERE credit_debit_note . original_bill_no  in (" + invoice_list + ") and credit_debit_note.type='" + ddl_note_type.SelectedValue + "'   group by original_bill_no)";
                }
                else if (counter == 2)
                {
                    query = "(SELECT credit_debit_note . comp_code ,credit_debit_note . client_name as 'client_code' ,credit_debit_note . original_bill_no  AS 'Expr1', DATE_FORMAT( credit_debit_note . bill_date , '%d/%m/%Y') AS 'unit_city',credit_debit_note . credit_note_no  AS 'zone',DATE_FORMAT( credit_debit_note . credit_note_date , '%d/%m/%Y') AS 'type', COMPANY_NAME ,COMP_ADDRESS1  AS 'ADDRESS1',COMP_ADDRESS2  AS 'ADDRESS2',COMP_CITY  AS 'CITY',COMP_STATE  AS 'STATE',PF_REG_NO ,COMPANY_PAN_NO ,COMPANY_TAN_NO ,COMPANY_CIN_NO ,SERVICE_TAX_REG_NO , `state_name` AS 'STATE_NAME',UNIT_full_ADD1  AS 'UNIT_ADD1','' AS 'UNIT_ADD2',unit_city  AS 'UNIT_CITY',unit_gst_no ,grade_desc  AS 'Expr1',fromtodate  AS 'start_end_date', tot_days_present AS 'TOT_DAYS_PRESENT',month_days ,(ROUND( credit_debit_note . CGST , 2)) AS 'month',(ROUND( credit_debit_note . SGST , 2)) AS 'year', (ROUND(`credit_debit_note`.`IGST`, 2)) AS 'ESIC_REG_NO',(ROUND(`credit_debit_note`.`taxable_amt`,2)) AS 'grand_total',(ROUND(`credit_debit_note`.`total`,2)) AS 'total', CONCAT('January', ' ', '2020') AS 'month',housekeeiing_sac_code ,Security_sac_code  ,if(pay_report_gst.type='conveyance','No Of Manpower','No Of Paid Days') as 'designation',credit_debit_note.gst_address as 'other' FROM credit_debit_note     INNER JOIN `pay_report_gst` ON `credit_debit_note`.`original_bill_no` = `pay_report_gst`.`invoice_no`  WHERE credit_debit_note . original_bill_no  in (" + invoice_list + ") and credit_debit_note.type='" + ddl_note_type.SelectedValue + "' group by original_bill_no)";

                    check_final_flag = d.getsinglestring("select Final_invoice_flag from credit_debit_note where client_code = '" + ddl_client.SelectedValue + "' AND `month` = '" + txt_credit_not_date.Substring(3, 2) + "' AND `year` = '" + txt_credit_not_date.Substring(6) + "' AND `original_bill_no` IN ('" + Invoice_no + "') and type='" + ddl_note_type.SelectedValue + "'");
                    if (check_final_flag == "1")
                    {


                        foreach (object obj in invoice_no)
                        {
                            string sql = "SELECT credit_debit_note.comp_code,credit_note_no,  credit_note_date,credit_debit_note.month,credit_debit_note.year,credit_debit_note.client_name,credit_debit_note.gst_no,taxable_amt,credit_debit_note.cgst,credit_debit_note.sgst,credit_debit_note.Igst,if( credit_debit_note.type=1,'credit',null ) as 'type',Security_sac_code,original_bill_no,state_name,unit_code,credit_debit_note.grade_code,pay_report_gst.client_code FROM credit_debit_note inner join  pay_report_gst ON credit_debit_note.original_bill_no = pay_report_gst.invoice_no and credit_debit_note.comp_code = pay_report_gst.comp_code WHERE credit_debit_note.client_name = '" + ddl_client.SelectedItem + "' AND credit_debit_note.month = '" + txt_credit_not_date.Substring(3, 2) + "' AND credit_debit_note.year = '" + txt_credit_not_date.Substring(6) + "' AND original_bill_no in (" + obj + ") and credit_debit_note.type='" + ddl_note_type.SelectedValue + "'";
                            d.operation("delete from pay_report_gst where client_name = '" + ddl_client.SelectedItem + "' AND month = '" + txt_credit_not_date.Substring(3, 2) + "' AND year = '" + txt_credit_not_date.Substring(6) + "' AND creditnote_against_invoice_no in (" + obj + ") and type = 'credit'");
                            d.operation("INSERT INTO pay_report_gst (comp_code,invoice_no,invoice_date,month,year,client_name,gst_no,amount,cgst,sgst,Igst,type,sac_code,creditnote_against_invoice_no,state_name,unit_code,grade_code,client_code)" + sql);

                        }

                    }
                    foreach (string obj2 in type_billing)
                    {
                        if (obj2 == "manpower")
                        {
                            string unit_code = d.get_group_concat("select distinct(unit_code) as 'unit_code' from pay_billing_unit_rate_history where  comp_code = '" + Session["comp_code"].ToString() + "' AND client_code = '" + ddl_client.SelectedValue + "' AND month = '" + txt_date.Text.Substring(0, 2) + "' AND year = '" + txt_date.Text.Substring(3) + "'");
                            string emp_code = d.get_group_concat("select distinct(emp_code) as 'emp_code' from pay_billing_unit_rate_history where  comp_code = '" + Session["comp_code"].ToString() + "'  AND client_code = '" + ddl_client.SelectedValue + "' AND month = '" + txt_date.Text.Substring(0, 2) + "' AND year = '" + txt_date.Text.Substring(3) + "'");


                            unit_code = unit_code.Replace(",", "','");
                            emp_code = emp_code.Replace(",", "','");

                            result = d.operation("update pay_files_timesheet set flag = '1' , status ='Reject By MD',invoice_flag = '0'  where unit_code in ('" + unit_code + "') and comp_code = '" + Session["comp_code"].ToString() + "'  AND client_code = '" + ddl_client.SelectedValue + "' AND month = '" + txt_date.Text.Substring(0, 2) + "' AND year = '" + txt_date.Text.Substring(3) + "' and flag = '2'");

                            result = d.operation("update pay_attendance_muster set flag = '1',invoice_flag = '0' where  emp_code in ('" + emp_code + "') and  comp_code = '" + Session["comp_code"].ToString() + "'  AND month = '" + txt_date.Text.Substring(0, 2) + "' AND year = '" + txt_date.Text.Substring(3) + "'");

                            result = d.operation("update pay_billing_unit_rate_history set flag = '1',invoice_flag = '0',status_flag = '2' where invoice_no in (" + invoice_list + ") and client_code='" + ddl_client.SelectedValue + "'");
                        }
                    }

                }
                if (ddl_note_type.SelectedValue == "1")
                {
                    crystalReport.Load(Server.MapPath("~/credit_note.rpt"));
                }
                else if (ddl_note_type.SelectedValue == "2")
                {
                    crystalReport.Load(Server.MapPath("~/debit_note.rpt"));
                }
            }


            string path1 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\");

            //query = "(SELECT credit_debit_note . comp_code ,credit_debit_note . client_name ,credit_debit_note . credit_note_no  AS 'zone',DATE_FORMAT( credit_debit_note . credit_note_date , '%d/%m/%Y') AS 'type',credit_debit_note . original_bill_no  AS 'Expr1', DATE_FORMAT( credit_debit_note . bill_date , '%d/%m/%Y') AS 'unit_city', COMPANY_NAME ,COMP_ADDRESS1  AS 'ADDRESS1',COMP_ADDRESS2  AS 'ADDRESS2',COMP_CITY  AS 'CITY',COMP_STATE  AS 'STATE',PF_REG_NO ,COMPANY_PAN_NO ,COMPANY_TAN_NO ,COMPANY_CIN_NO ,SERVICE_TAX_REG_NO ,ESIC_REG_NO , UNIT_full_ADD1  AS 'UNIT_ADD1','' AS 'UNIT_ADD2',unit_city  AS 'UNIT_CITY',unit_gst_no ,grade_desc  AS 'Expr1',fromtodate  AS 'start_end_date',SUM( tot_days_present ) AS 'TOT_DAYS_PRESENT',month_days ,(ROUND( credit_debit_note . CGST , 2)) AS 'CGST',(ROUND( credit_debit_note . SGST , 2)) AS 'SGST',(ROUND( credit_debit_note . IGST , 2)) AS 'IGST',((ROUND(( credit_debit_note . taxable_amt )+ ( credit_debit_note . CGST ) + ( credit_debit_note . SGST )+ ( credit_debit_note . igst )))) AS 'total', CONCAT('January', ' ', '2020') AS 'month',housekeeiing_sac_code ,Security_sac_code ,pay_billing_unit_rate_history . grade_code  AS 'designation'FROM credit_debit_note  INNER JOIN  pay_billing_unit_rate_history  ON  credit_debit_note . comp_code  =  pay_billing_unit_rate_history . comp_code    WHERE credit_debit_note . original_bill_no  in (" + invoice_list + ") and credit_debit_note.type='" + ddl_note_type.SelectedValue + "'   group by original_bill_no)";
            DataTable dt = new DataTable();
            MySqlCommand cmd = new MySqlCommand(query);
            MySqlDataReader sda = null;
            cmd.Connection = d.con;
            d.con.Open();
            sda = cmd.ExecuteReader();
            dt.Load(sda);


            // Vishal Einvoice code start
            string irn_no = "", qr_img = "", ack_no = "", ack_time = "";
            try
            {
                string e_invoice_status = d1.getsinglestring("select e_invoice_status from pay_report_gst where  invoice_no='" + credit_note_no + "'");
                if (e_invoice_status == "1")
                {
                    System.Data.DataTable dt1 = new System.Data.DataTable();
                    MySqlCommand cmd1 = new MySqlCommand("Select client_code, client_name, invoice_no,invoice_date,  irnno, irn_gstin, ack_no,DATE_FORMAT(ack_date,'%d/%m/%Y %H:%m:%s') as  ack_date, qr_code_image from pay_einvoice_detail where status=1 and invoice_no='" + credit_note_no + "'", d.con);
                    MySqlDataAdapter sda1 = new MySqlDataAdapter(cmd1);
                    d.con.Close();
                    d.con.Open();
                    sda1.Fill(dt1);
                    d.con.Close();

                    if (dt1.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt1.Rows)
                        {
                            crystalReport.DataDefinition.FormulaFields["irn_no"].Text = @"'" + "IRN.: " + dr["irnno"] + "'";
                            crystalReport.DataDefinition.FormulaFields["ack_no"].Text = @"'" + "Ack No : " + dr["ack_no"] + "'";
                            crystalReport.DataDefinition.FormulaFields["ack_time"].Text = @"'" + "Ack Date : " + dr["ack_date"] + "'";

                            qr_img = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "E_Invoice_code\\" + dr["qr_code_image"].ToString() + "");
                            crystalReport.DataDefinition.FormulaFields["qr_code"].Text = @"'" + qr_img + "'";


                        }
                    }


                }
            }
            catch { }
            //Vishal  Einvoice code end

            if (Session["COMP_CODE"].ToString() == "C02")
            {
                headerpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_header.png");
                footerpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_footer.png");
                crystalReport.DataDefinition.FormulaFields["headerimagepath"].Text = @"'" + headerpath + "'";
                crystalReport.DataDefinition.FormulaFields["footerimagepath"].Text = @"'" + footerpath + "'";
            }
            else
            {
                headerpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_header.png");
                footerpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer.png");
                crystalReport.DataDefinition.FormulaFields["headerimagepath"].Text = @"'" + headerpath + "'";
                crystalReport.DataDefinition.FormulaFields["footerimagepath"].Text = @"'" + footerpath + "'";
            }



            PageMargins margins;
            if (dt.Rows.Count > 0)
            {

                // Get the PageMargins structure and set the 
                // margins for the report.
                margins = crystalReport.PrintOptions.PageMargins;
                margins.bottomMargin = 0;
                margins.leftMargin = 350;
                margins.rightMargin = 0;
                margins.topMargin = 0;
                // Apply the page margins.
                crystalReport.PrintOptions.ApplyPageMargins(margins);
                crystalReport.SetDataSource(dt);
                crystalReport.Refresh();
                string file_name = credit_note_no + ".pdf";

                string filepath = Server.MapPath("~/Invoice_copy\\" + file_name);
                string Invpath = Server.MapPath("~/Invoice_copy\\");

                if (Session["COMP_CODE"].ToString() == "C01")
                {
                    if (credit_note_no != "")
                    {
                        if (File.Exists(filepath))
                        {
                            File.Delete(filepath);
                        }
                        crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, filepath);
                        DigitalSign_invoice_print(filepath, file_name, Invpath);
                    }
                    else
                    {
                        crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, true, downloadname);
                    }
                }
                else
                {

                    if (Session["COMP_CODE"].ToString() == "C02")
                    {

                        if (credit_note_no != "")
                        {
                            if (File.Exists(filepath))
                            {
                                File.Delete(filepath);
                            }
                            crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, filepath);
                            string stamp_pdf = "DG" + "_" + file_name;
                            add_stamp_on_invoice(filepath, Invpath, stamp_pdf);
                            if (File.Exists(filepath))
                            {
                                File.Delete(filepath);
                            }
                            Response.ContentType = ContentType;
                            Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(Invpath + stamp_pdf));
                            Response.WriteFile(Invpath + stamp_pdf);
                            Response.End();
                        }
                        else
                        {
                            crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, true, downloadname);
                        }
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No Matching Records Found.');", true);
                gv_show.Visible = true;
                button.Visible = true;
                return;
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            //Sachin Changes for maximum report error 06-07-2022
            reportQueue.Enqueue(crystalReport);
            if (reportQueue.Count > 5) ((ReportDocument)reportQueue.Dequeue()).Dispose();
            if (crystalReport != null)
            {
                crystalReport.Close();
                crystalReport.Clone();
                crystalReport.Dispose();
                d.con.Close();
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
            d.con.Close();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            //END
        }

    }

    //manual invoice code by jyosna
    protected void ddl_client_manual_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        d.con.Open();
        try
        {

            MySqlDataAdapter grd_client = null;
            if (ddl_client_manual.SelectedValue == "DHFL")
            {
                grd_client = new MySqlDataAdapter("SELECT DISTINCT( STATE_NAME ) FROM  pay_unit_master  INNER JOIN  pay_zone_master  ON  pay_unit_master . comp_code  =  pay_zone_master . comp_code  AND  pay_unit_master . client_code  =  pay_zone_master . client_code  WHERE pay_zone_master. comp_code  = '" + Session["comp_code"].ToString() + "' AND pay_zone_master. client_code  = '" + Session["client_code"].ToString() + "' AND pay_zone_master. type  = 'region' ORDER BY 1", d.con);
            }

            else
            {
                grd_client = new MySqlDataAdapter("SELECT distinct state FROM pay_designation_count where CLIENT_CODE = '" + ddl_client_manual.SelectedValue + "' and state in (select state_name from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE in(" + Session["REPORTING_EMP_SERIES"].ToString() + ") AND client_code='" + ddl_client_manual.SelectedValue + "')  ORDER BY STATE", d.con);

            }
            DataTable dt_client = new DataTable();
            grd_client.Fill(dt_client);
            if (dt_client.Rows.Count > 0)
            {

                ddl_state.DataSource = dt_client;
                ddl_state.DataTextField = dt_client.Columns[0].ToString();
                ddl_state.DataValueField = dt_client.Columns[0].ToString();
                ddl_state.DataBind();
            }

            region();
        }
        catch (Exception ex)
        { throw ex; }
        finally
        {
            ddl_state.Items.Insert(0, "Select");
            d.con.Close();
        }
    }

    protected void ddl_client_manual_other_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "3";

        manual_invoice_details1();
        //panel_clientwise_other.Visible = true;
        d.con.Open();
        try
        {
            ddl_state_other.Items.Clear();
            MySqlDataAdapter grd_client = null;
            if (ddl_client_manual_other.SelectedValue == "DHFL")
            {
                grd_client = new MySqlDataAdapter("SELECT DISTINCT( STATE_NAME ) FROM  pay_unit_master  INNER JOIN  pay_zone_master  ON  pay_unit_master . comp_code  =  pay_zone_master . comp_code  AND  pay_unit_master . client_code  =  pay_zone_master . client_code  WHERE pay_zone_master. comp_code  = '" + Session["comp_code"].ToString() + "' AND pay_zone_master. client_code  = '" + Session["client_code"].ToString() + "' AND pay_zone_master. type  = 'region' ORDER BY 1", d.con);
            }

            else
            {
                grd_client = new MySqlDataAdapter("SELECT distinct state FROM pay_designation_count where CLIENT_CODE = '" + ddl_client_manual_other.SelectedValue + "' and state in (select state_name from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE in(" + Session["REPORTING_EMP_SERIES"].ToString() + ") AND client_code='" + ddl_client_manual_other.SelectedValue + "')  ORDER BY STATE", d.con);

            }
            DataTable dt_client = new DataTable();
            grd_client.Fill(dt_client);
            if (dt_client.Rows.Count > 0)
            {

                ddl_state_other.DataSource = dt_client;
                ddl_state_other.DataTextField = dt_client.Columns[0].ToString();
                ddl_state_other.DataValueField = dt_client.Columns[0].ToString();
                ddl_state_other.DataBind();
            }

            region_other();
        }

        catch (Exception ex) { throw ex; }
        finally
        {
            ddl_state_other.Items.Insert(0, "Select");
            d.con.Close();
        }
    }

    // region for dhfl komal changes 28-07-2020

    protected void region()
    {
        if (ddl_client_manual.SelectedValue != "Select")
        {
            ddlregion_manual.Items.Clear();
            System.Data.DataTable dt_item2 = new System.Data.DataTable();

            MySqlDataAdapter cmd_item2 = new MySqlDataAdapter("SELECT DISTINCT  pay_zone_master.region FROM pay_client_billing_details INNER JOIN pay_zone_master  ON  pay_client_billing_details . comp_code  =  pay_zone_master . comp_code  AND  pay_client_billing_details . client_code  =  pay_zone_master . client_code  WHERE  pay_client_billing_details . client_code  = '" + ddl_client_manual.SelectedValue + "' and type = 'Region' ", d5.con);
            //MySqlDataAdapter cmd_item1 = new MySqlDataAdapter(" Select DISTINCT region from pay_zone_master where comp_code ='" + Session["comp_code"].ToString() + "' and client_code='" + ddl_client.SelectedValue + "' ", d.con);

            d5.con.Open();
            try
            {
                cmd_item2.Fill(dt_item2);
                if (dt_item2.Rows.Count > 0)
                {
                    ddlregion_manual.DataSource = dt_item2;
                    ddlregion_manual.DataTextField = dt_item2.Columns[0].ToString();
                    ddlregion_manual.DataValueField = dt_item2.Columns[0].ToString();
                    ddlregion_manual.DataBind();
                }
                dt_item2.Dispose();
                d.con.Close();
                ddlregion_manual.Items.Insert(0, "Select");
                ddlregion_manual.Items.Insert(1, "ALL");
                //  ddl_state_SelectedIndexChanged(null, null);
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d5.con.Close();
            }

        }
    }

    protected void region_other()
    {
        if (ddl_client_manual_other.SelectedValue != "Select")
        {
            ddlregion_manual_other.Items.Clear();
            System.Data.DataTable dt_item2 = new System.Data.DataTable();

            MySqlDataAdapter cmd_item2 = new MySqlDataAdapter("SELECT DISTINCT  pay_zone_master.region FROM pay_client_billing_details INNER JOIN pay_zone_master  ON  pay_client_billing_details . comp_code  =  pay_zone_master . comp_code  AND  pay_client_billing_details . client_code  =  pay_zone_master . client_code  WHERE  pay_client_billing_details . client_code  = '" + ddl_client_manual_other.SelectedValue + "' and type = 'Region' ", d5.con);
            //MySqlDataAdapter cmd_item1 = new MySqlDataAdapter(" Select DISTINCT region from pay_zone_master where comp_code ='" + Session["comp_code"].ToString() + "' and client_code='" + ddl_client.SelectedValue + "' ", d.con);

            d5.con.Open();
            try
            {
                cmd_item2.Fill(dt_item2);
                if (dt_item2.Rows.Count > 0)
                {
                    ddlregion_manual_other.DataSource = dt_item2;
                    ddlregion_manual_other.DataTextField = dt_item2.Columns[0].ToString();
                    ddlregion_manual_other.DataValueField = dt_item2.Columns[0].ToString();
                    ddlregion_manual_other.DataBind();
                }
                dt_item2.Dispose();
                d.con.Close();
                ddlregion_manual_other.Items.Insert(0, "Select");
                ddlregion_manual_other.Items.Insert(1, "ALL");
                //  ddl_state_SelectedIndexChanged(null, null);
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d5.con.Close();
            }

        }
    }

    // end 
    protected void ddl_state_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "1";

        try
        {
            ddl_state_unit_bind();
            d.con.Open();
            txt_gst_no.Text = "";
            MySqlCommand cmd_item = new MySqlCommand("Select Field2 from pay_zone_master where comp_code='" + Session["comp_code"].ToString() + "' and type ='GST' and client_code = '" + ddl_client_manual.SelectedValue + "' and `REGION` = '" + ddl_state.SelectedValue + "'", d.con);
            MySqlDataReader dr = cmd_item.ExecuteReader();
            if (dr.Read())
            {
                txt_gst_no.Text = dr.GetValue(0).ToString();
            }


        }
        catch (Exception ex) { }
        finally { d.con.Close(); }
    }
    //-------------------------------------------created method file upload in fileupload_11-----------------------------------------------
    protected void ddl_unit_name_SelectedIndexChanged(object sender, EventArgs e)
    {

    }


    protected void file_upload_format()
    {

        int i = 0;
        string fileExt = System.IO.Path.GetExtension(fileupload_11.PostedFile.FileName);
        // String savePath = @"E:\$JAY_CODERS$\live_code_11_07_2022\code\manual_invoicefile";

        string abc = txt_manual_date_other.Text.Replace("/", "_");

        DateTime now = DateTime.Now;
        string date = now.GetDateTimeFormats('d')[0].Replace("/", "_");
        string time = now.GetDateTimeFormats('t')[0].Replace(":", "_");

        try
        {
            string id = d.getsinglestring("select MAX(id)+1 from pay_report_gst");

            if (fileExt.ToUpper() == ".JPG" || fileExt.ToUpper() == ".PNG" || fileExt.ToUpper() == ".PDF" || fileExt.ToUpper() == ".JPEG" || fileExt.ToUpper() == ".ZIP")
            {
                string fileName = Path.GetFileName(fileupload_11.PostedFile.FileName).ToString();
                int fileSize = fileupload_11.PostedFile.ContentLength;
                manual_invoice_copy_file.PostedFile.SaveAs(Server.MapPath("~/manual_invoicefile/") + fileName);
                fname = ddl_client_manual.SelectedValue + "_" + id + "_" + date + "_" + time + fileExt;
                fileupload_11.PostedFile.SaveAs(Server.MapPath("~/manual_invoicefile/" + fileName));
                File.Copy(Server.MapPath("~/manual_invoicefile/") + fileName, Server.MapPath("~/manual_invoicefile/") + fname, true);
                File.Delete(Server.MapPath("~/manual_invoicefile/") + fileName);

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select only ZIP , RAR and PDF  Files  !!');", true);
                return;
            }

        }
        catch
        { }
    }
    //================================creatd method for manual_invoicefile Gridview manual_files=========================
    //protected void image_name2_Click(object sender, EventArgs e)
    //{
    //    GridViewRow growd2 = (GridViewRow)((LinkButton)sender).NamingContainer;
    //    string id = growd2.Cells[0].Text;
    //    string original_photo = d.getsinglestring("select manual_invoicefile from pay_report_gst where id='" + id + "'");
    //    downloadfile2(original_photo);
    //}


    //================================creatd method for manual_invoicefile download manual_files=========================

    protected void downloadfile2(string filename1)
    {
        try
        {
            var path3 = Server.MapPath("~\\manual_invoicefile\\" + filename1);
            bool code = File.Exists(path3);
            if (code == true)
            {

                Response.Clear();
                Response.ContentType = "Application/pdf/jpg/jpeg/png/zip";
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + filename1);

                Response.TransmitFile("~\\manual_invoicefile\\" + filename1);
                Response.WriteFile(path3);
                HttpContext.Current.ApplicationInstance.CompleteRequest();
                Response.End();
                Response.Close();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('File Can Not Found!!!!.');", true);
            }
        }
        catch (Exception ex) { }
    }
    protected void ddl_state_unit_bind()
    {
        try
        {
            ddl_unit_name.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = null;
            if (ddl_state.SelectedValue != "ALL")
            {
                cmd_item = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client_manual.SelectedValue + "' and state_name='" + ddl_state.SelectedValue + "' AND pay_unit_master.branch_status = 0  ORDER BY 1", d.con);
            }

            d.con.Open();

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_unit_name.DataSource = dt_item;
                ddl_unit_name.DataTextField = dt_item.Columns[0].ToString();
                ddl_unit_name.DataValueField = dt_item.Columns[1].ToString();
                ddl_unit_name.DataBind();
            }
            dt_item.Dispose();
            d.con.Close();
            ddl_unit_name.Items.Insert(0, "Select");
            ddl_unit_name.Items.Insert(1, "ALL");
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }
    protected void downloadfile1(string filename)
    {
        try
        {
            string path2 = Server.MapPath("~\\Manual_invoice\\" + filename);

            bool code = File.Exists(path2);
            if (code == true)
            {
                Response.Clear();
                Response.ContentType = "Application/pdf";
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(path2));

                Response.TransmitFile("~\\Manual_invoice\\" + filename);
                Response.WriteFile(path2);
                System.Web.HttpContext.Current.ApplicationInstance.CompleteRequest();
                Response.End();
                Response.Close();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('File Can not Found!!.');", true);
            }

        }
        catch (Exception ex) { throw ex; }


    }
    protected void ddl_state_other_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "3";

        try
        {
            d.con.Open();
            txt_gst_no_other_invoice.Text = "";
            MySqlCommand cmd_item = new MySqlCommand("Select Field2 from pay_zone_master where comp_code='" + Session["comp_code"].ToString() + "' and type ='GST' and client_code = '" + ddl_client_manual_other.SelectedValue + "' and `REGION` = '" + ddl_state_other.SelectedValue + "'", d.con);
            MySqlDataReader dr = cmd_item.ExecuteReader();
            if (dr.Read())
            {
                txt_gst_no_other_invoice.Text = dr.GetValue(0).ToString();
            }


        }
        catch (Exception ex) { }
        finally { d.con.Close(); }
    }

    protected void btn_save1_Click(object sender, EventArgs e)
    {
        hidtab.Value = "1";


        try { ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true); }
        catch { }

        try
        {
            if (fileupload_11.HasFile)
            {
                string same_record = null;

                string unit_code = "", unit = "";
                if (ddl_unit_name.SelectedValue != "ALL" && ddl_unit_name.SelectedValue != "Select")
                {
                    unit_code = "AND unit_code='" + ddl_unit_name.SelectedValue + "'";
                }

                string bill_type = "";
                bill_type = ddl_billing_type.SelectedItem.Text;

                //if (ddl_billing_type.SelectedValue == "3")
                //{
                //    bill_type = ddl_conveyance_type.SelectedItem.Text;
                //}
                //else
                //{
                //    bill_type = ddl_billing_type.SelectedItem.Text;
                //}

                if (txt_description.Text != "")
                {

                    if (ddl_manual_invoice_type.SelectedValue == "0")
                    {
                        if (ddl_client_manual.SelectedValue == "DHFL")
                        {

                            same_record = d.getsinglestring("select client_code, state_name,`manual_invoice_type`,manual_month from pay_report_gst where  comp_code = '" + Session["comp_code"].ToString() + "' and manual_invoice_type = '" + ddl_manual_invoice_type.SelectedValue + "' and type = 'manual' and `client_code` = '" + ddl_client_manual.SelectedValue + "' and `state_name` = '" + ddl_state.SelectedValue + "' " + unit_code + " and `manual_month` = '" + txt_manual_date.Text + "'  and manual_region = '" + ddlregion_manual.SelectedValue + "' ");
                        }
                        else
                        {

                            same_record = d.getsinglestring("select client_code, state_name,`manual_invoice_type`,manual_month from pay_report_gst where  comp_code = '" + Session["comp_code"].ToString() + "' and manual_invoice_type = '" + ddl_manual_invoice_type.SelectedValue + "' and type = 'manual' and `client_code` = '" + ddl_client_manual.SelectedValue + "' and `state_name` = '" + ddl_state.SelectedValue + "' " + unit_code + " and `manual_month` = '" + txt_manual_date.Text + "' ");
                        }
                        if (same_record != "")
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Record already Added.. !!!');", true);
                            return;
                        }

                    }
                    else if (ddl_manual_invoice_type.SelectedValue == "1")
                    {
                        same_record = d.getsinglestring("select client_code, state_name,`manual_invoice_type`,manual_month from pay_report_gst where comp_code = '" + Session["comp_code"].ToString() + "' and manual_invoice_type = '" + ddl_manual_invoice_type.SelectedValue + "' and type = 'manual' and state_name = '" + ddl_state_name_other.SelectedValue + "' " + unit_code + " and `manual_month` = '" + txt_manual_date.Text + "' ");

                        if (same_record != "")
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Record already Added.. !!!');", true);
                            return;
                        }


                    }
                    file_upload_format();
                    if (ddl_unit_name.SelectedValue != "ALL" && ddl_unit_name.SelectedValue != "Select")
                    {
                        unit_code = ",unit_code";
                        unit = ",'" + ddl_unit_name.SelectedValue + "'";
                    }
                    if (ddl_manual_invoice_type.SelectedValue == "0")
                    {

                        //int result = d.operation("insert into pay_report_gst (comp_code,client_code,client_name,state_name,invoice_no,invoice_date,gst_no,amount,cgst,sgst,igst,sac_code,type,manual_invoice_type,gst_to_be,manual_grand_total,month,year)values('" + Session["comp_code"].ToString() + "','" + ddl_client_manual.SelectedValue + "','" + ddl_client_manual.SelectedItem + "','" + ddl_state.SelectedValue + "' ,'" + txt_invoice_no.Text + "',str_to_date('" + txt_invoice_date.Text + "','%d/%m/%Y') ,'" + txt_gst_no.Text + "','" + txt_amount.Text + "','" + txt_cgst.Text + "','" + txt_sgst.Text + "','" + txt_igst.Text + "','" + txt_sac_code.Text + "','manual','" + ddl_manual_invoice_type.SelectedValue + "','" + ddl_gst_payed.SelectedValue + "','" + txt_grand_total.Text + "','" + txt_manual_date.Text.Substring(0, 2) + "', '" + txt_manual_date.Text.Substring(3) + "')");
                        int result = d.operation("insert into pay_report_gst (comp_code,client_code,client_name,state_name,invoice_no,gst_no,amount,cgst,sgst,igst,sac_code,type,manual_invoice_type,gst_to_be,manual_grand_total,month,year,manual_month,manual_region,description" + unit_code + ",manual_invoicefile,manual_invoice_bill_type,po_no_gst)values('" + Session["comp_code"].ToString() + "','" + ddl_client_manual.SelectedValue + "','" + ddl_client_manual.SelectedItem + "','" + ddl_state.SelectedValue + "' ,'" + txt_invoice_no.Text + "','" + txt_gst_no.Text + "','" + txt_amount.Text + "','" + txt_cgst.Text + "','" + txt_sgst.Text + "','" + txt_igst.Text + "','" + txt_sac_code.Text + "','manual','" + ddl_manual_invoice_type.SelectedValue + "','" + ddl_gst_payed.SelectedValue + "','" + txt_grand_total.Text + "','" + txt_manual_date.Text.Substring(0, 2) + "', '" + txt_manual_date.Text.Substring(3) + "','" + txt_manual_date.Text + "','" + ddlregion_manual.SelectedValue + "','" + txt_description.Text + "'" + unit + ",'" + fname + "','" + bill_type + "','" + txt_po_no.Text.Trim() + "')");

                        if (result > 0)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Manual Invoice Clientwise Details Successfully Added... !!!');", true);

                            //tb_clear();
                            text_clear();
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Manual Invoice Clientwise Details Addition Failed... !!!');", true);
                        }
                    }
                    else if (ddl_manual_invoice_type.SelectedValue == "1")
                    {
                        //int result = d.operation("insert into pay_report_gst (comp_code,client_code,client_name,state_name,invoice_no,invoice_date,gst_no,amount,cgst,sgst,igst,sac_code,type)values('" + Session["comp_code"].ToString() + "','" + ddl_client.SelectedValue + "','" + ddl_client.SelectedItem + "','" + ddl_state.SelectedValue + "','" + txt_invoice_no.Text + "', date_format('" + txt_invoice_date.Text + "','%d-%m-%Y') ,'" + txt_gst_no.Text + "','" + txt_amount.Text + "','" + txt_cgst.Text + "','" + txt_sgst.Text + "','" + txt_igst.Text + "','" + txt_sac_code.Text + "','manual')");
                        int result = d.operation("insert into pay_report_gst (comp_code,state_name,gst_no,amount,cgst,sgst,igst,sac_code,type,invoice_category,gst_address,bill_shipping_add,client_name,manual_invoice_type,`invoice_no`,gst_to_be,manual_grand_total,month,year,manual_month,description" + unit_code + ",manual_invoicefile,manual_invoice_bill_type,po_no_gst)values('" + Session["comp_code"].ToString() + "','" + ddl_state_name_other.SelectedValue + "','" + txt_gst_no_other.Text + "' ,'" + txt_amount.Text + "','" + txt_cgst.Text + "','" + txt_sgst.Text + "','" + txt_igst.Text + "','" + txt_sac_code.Text + "','manual','" + txt_invoice_category.Text + "','" + txt_gst_add.Text + "','" + txt_bill_add.Text + "','" + txt_bill_party.Text + "','" + ddl_manual_invoice_type.SelectedValue + "','" + txt_invoice_no.Text + "','" + ddl_gst_payed.SelectedValue + "','" + txt_grand_total.Text + "','" + txt_manual_date.Text.Substring(0, 2) + "', '" + txt_manual_date.Text.Substring(3) + "','" + txt_manual_date.Text + "','" + txt_description.Text + "'" + unit + ",'" + fname + "','" + bill_type + "','" + txt_po_no.Text.Trim() + "')");

                        if (result > 0)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Manual Invoice Other Details Successfully Added... !!!');", true);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Manual Invoice Other Details Addition Failed... !!!');", true);
                        }

                        other_client_code();
                        text_clear();
                    }

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Description... !!!');", true);
                }

                // text_clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload attachment..!!!');", true);
                return;
            }
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            if (ddl_manual_invoice_type.SelectedValue == "0")
            {
                manual_invoice_details();
            }
            else
                if (ddl_manual_invoice_type.SelectedValue == "1")
                {
                    other_invoice_details();
                }

        }


    }

    protected void btn_save_other_Click(object sender, EventArgs e)
    {
        hidtab.Value = "3";
        string fileExt = System.IO.Path.GetExtension(manual_invoice_copy_file.FileName);
        string fname = null;

        string abc = txt_manual_date_other.Text.Replace("/", "_");

        if (fileExt.ToUpper() == ".JPG" || fileExt.ToUpper() == ".PNG" || fileExt.ToUpper() == ".PDF" || fileExt.ToUpper() == ".JPEG" || fileExt.ToUpper() == ".ZIP")
        {

            string fileName = Path.GetFileName(manual_invoice_copy_file.PostedFile.FileName);
            manual_invoice_copy_file.PostedFile.SaveAs(Server.MapPath("~/Manual_invoice/") + fileName);
            fname = ddl_client_manual_other.SelectedItem + "_" + txt_invoice_no_other.Text + "_" + abc + fileExt;
            File.Copy(Server.MapPath("~/Manual_invoice/") + fileName, Server.MapPath("~/Manual_invoice/") + fname, true);
            File.Delete(Server.MapPath("~/Manual_invoice/") + fileName);

        }
        d.con1.Open();
        string reference_code = "";
        string code_series = d.getsinglestring("select `EMP_SERIES_INIT` from pay_company_master where comp_code='" + Session["COMP_CODE"].ToString() + "'");
        //MySqlCommand cmdmax = new MySqlCommand("SELECT MAX(CAST(SUBSTRING(LOGIN_ID,5) AS UNSIGNED))+1 FROM  pay_user_master WHERE comp_code='" + Session["COMP_CODE"].ToString() + "' AND  (client_zone is not null AND zone_region is null)", d.con1);
        MySqlCommand cmdmax = new MySqlCommand("SELECT MAX(CAST(SUBSTRING(reference_code,8,9) AS unsigned)) + 1 FROM  pay_billing_manual_invoice_history WHERE comp_code='" + Session["COMP_CODE"].ToString() + "'", d.con1);
        MySqlDataReader drmax = cmdmax.ExecuteReader();
        if (drmax.Read())
        {
            string str = drmax.GetValue(0).ToString();
            if (str == "")
            {
                reference_code = code_series + "MANUALINV00001";
            }
            else
            {
                int max_referencecode = int.Parse(drmax.GetValue(0).ToString());
                if (max_referencecode < 10)
                {
                    reference_code = code_series + "MANUALINV0000" + max_referencecode;
                }
                else if (max_referencecode > 9 && max_referencecode < 100)
                {
                    reference_code = code_series + "MANUALINV000" + max_referencecode;
                }
                else if (max_referencecode > 99 && max_referencecode < 1000)
                {
                    reference_code = code_series + "MANUALINV00" + max_referencecode;
                }
                else if (max_referencecode > 999 && max_referencecode < 10000)
                {
                    reference_code = code_series + "MANUALINV0" + max_referencecode;
                }
                else if (max_referencecode > 9999 && max_referencecode < 100000)
                {
                    reference_code = code_series + "MANUALINV0" + max_referencecode;
                }
            }
            //return zone_code;
        }

        hidtab.Value = "3";
        //try { ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true); }
        //catch { }
        //try
        //{
        //    //for (int i = 0; i < gv_manual_invoice_other.Rows.Count; i++)
        //    //{
        //    //    GridViewRow row = gv_manual_invoice_other.Rows[i];
        //    //    if (row.Cells[6].Text == txt_invoice_no_other.Text)
        //    //    {
        //    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Add Different Invoice No.. !!!');", true);
        //    //        return;
        //    //    }
        //    //}
        string credit_invno = "", credit_against_inv_no = "", cr_inv_col = "";

        if (ddl_bill_type.SelectedValue == "credit")
        {
            credit_invno = txt_credit_inv_no.Text;
            credit_against_inv_no = "," + "'" + txt_invoice_no_other.Text + "'";
            cr_inv_col = ",creditnote_against_invoice_no";

            double invoice_amt = 0, credit_inv_amt = 0, round_credit_inv_amt = 0;
            string credit_invoice_no = "";
            try
            {
                invoice_amt = double.Parse(d.getsinglestring("select round(amount,2) as amount from pay_report_gst where invoice_no='" + txt_invoice_no_other.Text + "'"));
            }
            catch { }

            try
            {

                credit_inv_amt = double.Parse(d.getsinglestring("select (sum(amount)+ " + txt_amount_other.Text + ") as amount from pay_report_gst where creditnote_against_invoice_no='" + txt_invoice_no_other.Text + "' and type='credit'"));
            }
            catch
            {
                if (credit_inv_amt == 0)
                {
                    credit_inv_amt = double.Parse(txt_amount_other.Text);
                }
            }

            try
            {
                round_credit_inv_amt = Math.Round(credit_inv_amt, 2);
            }
            catch { }

            if (round_credit_inv_amt > invoice_amt)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Credit note amount is exceeded for this invoice number ... !!!');", true);
                return;
            }

            credit_invoice_no = d.getsinglestring("select creditnote_against_invoice_no from pay_report_gst where invoice_no='" + txt_credit_inv_no.Text + "'");

            if (credit_invoice_no != "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Same Credit note invoice number is already exists... !!!');", true);
                return;
            }
        }
        else
        {
            credit_invno = txt_invoice_no_other.Text;
            credit_against_inv_no = "";
            cr_inv_col = "";
        }
        if (reference_code != "")
        {
            int result = 0;

            result = d.operation("insert into pay_billing_manual_invoice_history (comp_code,client_code,client_name,state_name,invoice_no,invoice_date,gst_no,amount,cgst,sgst,igst,sac_code,type,gst_to_be,manual_grand_total,month,year,manual_month,manual_region,description,concern_person,manual_invoice_attachment,reference_code " + cr_inv_col + ") select '" + Session["comp_code"].ToString() + "','" + ddl_client_manual_other.SelectedValue + "','" + ddl_client_manual_other.SelectedItem + "','" + ddl_state_other.SelectedValue + "' ,'" + credit_invno + "',str_to_date('" + txt_invoice_date_other.Text + "','%d/%m/%Y'),'" + txt_gst_no_other_invoice.Text + "','" + txt_amount_other.Text + "','" + txt_cgst_other.Text + "','" + txt_sgst_other.Text + "','" + txt_igst_other.Text + "','" + txt_sac_code_other.Text + "','" + ddl_bill_type.SelectedValue + "','" + ddl_gst_payed_other.SelectedValue + "','" + txt_grand_total_other.Text + "','" + txt_manual_date_other.Text.Substring(0, 2) + "', '" + txt_manual_date_other.Text.Substring(3) + "','" + txt_manual_date_other.Text + "','" + ddlregion_manual_other.SelectedValue + "','" + txt_description_other.Text + "','" + txt_concern_person.Text + "','" + fname + "','" + reference_code + "' " + credit_against_inv_no + "");

            result = d.operation("insert into pay_report_gst (comp_code,client_code,client_name,state_name,invoice_no,invoice_date,gst_no,amount,cgst,sgst,igst,sac_code,type,manual_invoice_type,gst_to_be,manual_grand_total,month,year,manual_month,manual_region,description,final_invoice,flag_invoice " + cr_inv_col + ") select '" + Session["comp_code"].ToString() + "','" + ddl_client_manual_other.SelectedValue + "','" + ddl_client_manual_other.SelectedItem + "','" + ddl_state_other.SelectedValue + "' ,'" + credit_invno + "',str_to_date('" + txt_invoice_date_other.Text + "','%d/%m/%Y'),'" + txt_gst_no_other_invoice.Text + "','" + txt_amount_other.Text + "','" + txt_cgst_other.Text + "','" + txt_sgst_other.Text + "','" + txt_igst_other.Text + "','" + txt_sac_code_other.Text + "','" + ddl_bill_type.SelectedValue + "','0','" + ddl_gst_payed_other.SelectedValue + "','" + txt_grand_total_other.Text + "','" + txt_manual_date_other.Text.Substring(0, 2) + "', '" + txt_manual_date_other.Text.Substring(3) + "','" + txt_manual_date_other.Text + "','" + ddlregion_manual_other.SelectedValue + "','" + txt_description_other.Text + "','2','2' " + credit_against_inv_no + "");

            if (result > 0)
            {
                if (ddl_bill_type.SelectedValue == "credit")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Credit Invoice Details Successfully Added... !!!');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Manual Invoice Details Successfully Added... !!!');", true);
                }
            }
            manual_invoice_details1();
            text_clear();
            text_clear_other();
        }

        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Manual Invoice Details Addition Failed. Please Add Different Invoice No... !!!');", true);
        }

        text_clear_other();
    }
    //catch (Exception ee) { throw ee; }
    //finally
    //{
    //    manual_invoice_details1();
    //}

    protected void image_name1_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = grdrow1.Cells[0].Text;
        string original_photo = d.getsinglestring("select manual_invoice_attachment from pay_billing_manual_invoice_history where id = '" + id + "'  ");
        downloadfile(original_photo);
    }

    protected void downloadfile(string filename)
    {
        try
        {
            string path2 = Server.MapPath("~\\Manual_invoice\\" + filename);

            bool code = File.Exists(path2);
            if (code == true)
            {
                Response.Clear();
                Response.ContentType = "Application/pdf";
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(path2));

                Response.TransmitFile("~\\Manual_invoice\\" + filename);
                Response.WriteFile(path2);
                System.Web.HttpContext.Current.ApplicationInstance.CompleteRequest();
                Response.End();
                Response.Close();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('File Can not Found!!.');", true);
            }

        }
        catch (Exception ex) { throw ex; }


    }

    protected void manual_invoice_details()
    {
        gv_other_invoice.DataSource = null;
        gv_other_invoice.DataBind();

        gv_manual_invoice.DataSource = null;
        gv_manual_invoice.DataBind();

        // for clientwise invoice type
        if (ddl_manual_invoice_type.SelectedValue == "0")
        {
            //  MySqlCommand cmd1 = new MySqlCommand("select id,client_name,state_name,invoice_no,invoice_date,amount from pay_report_gst where comp_code='" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "' and state_name ='" + ddl_state.SelectedValue + "' and gst_no = '" + txt_gst_no.Text + "' and invoice_no = '" + txt_invoice_no.Text + "'  ", d1.con);
            MySqlCommand cmd1 = new MySqlCommand("select id,client_name,state_name,invoice_no,date_format(invoice_date,'%d-%m-%Y') as 'invoice_date',amount,manual_grand_total,igst,cgst,sgst,manual_month, case when final_invoice = '0' then 'Pending' when final_invoice = '1' then 'Final Invoice' when final_invoice ='2' then 'Approve By MD' end as 'final_invoice_check' ,final_invoice,CASE WHEN `manual_invoice_type` = '0' THEN 'Clientwise' WHEN `manual_invoice_type` = '1' THEN 'Other' END AS 'manual_invoice_type', CASE WHEN `gst_to_be` = 'R' THEN 'Regular' WHEN `gst_to_be` = 'SEWP' THEN 'SEZ supplies with payment'  WHEN `gst_to_be` = 'SEWOP' THEN 'SEZ supplies without payment'  WHEN `gst_to_be` = 'DE' THEN 'Deemed Exp' WHEN `gst_to_be` = 'SCU' THEN 'Supplies covered under section 7 of IGST Acts' END AS 'gst_to_be', manual_region,description,manual_invoicefile, manual_invoice_bill_type  from pay_report_gst where comp_code='" + Session["comp_code"].ToString() + "' and type='manual' and manual_invoice_type = '0' and manual_month = '" + txt_manual_date.Text + "' order by id desc ", d1.con);


            d1.con.Open();
            try
            {
                MySqlDataReader dr1 = cmd1.ExecuteReader();
                if (dr1.HasRows)
                {

                    DataTable dt = new DataTable();
                    dt.Load(dr1);
                    gv_manual_invoice.DataSource = dt;
                    gv_manual_invoice.DataBind();
                    gv_manual_invoice.Visible = true;
                }
                else
                {
                    DataTable dt = new DataTable();
                    dt.Load(dr1);
                    gv_manual_invoice.DataSource = dt;
                    gv_manual_invoice.DataBind();
                }
                dr1.Close();
            }
            catch (Exception ex) { throw ex; }
            finally { d1.con.Close(); }
        }

    }

    protected void manual_invoice_details1()
    {
        gv_manual_invoice_other.DataSource = null;
        gv_manual_invoice_other.DataBind();

        string type = "";

        if (ddl_bill_type.SelectedValue == "credit")
        {
            type = "credit";
        }
        else
        {
            type = "manual_other";
        }

        MySqlCommand cmd1 = new MySqlCommand("select id,client_name,state_name,invoice_no,date_format(invoice_date,'%d-%m-%Y') as 'invoice_date',amount,manual_grand_total,igst,cgst,sgst,manual_month,final_invoice,CASE WHEN `gst_to_be` = 'R' THEN 'Regular' WHEN `gst_to_be` = 'SEWP' THEN 'SEZ supplies with payment'  WHEN `gst_to_be` = 'SEWOP' THEN 'SEZ supplies without payment'  WHEN `gst_to_be` = 'DE' THEN 'Deemed Exp' WHEN `gst_to_be` = 'SCU' THEN 'Supplies covered under section 7 of IGST Acts' END AS 'gst_to_be', manual_region,description,concern_person,manual_invoice_attachment  from pay_billing_manual_invoice_history where comp_code='" + Session["comp_code"].ToString() + "' and type='" + type + "' and manual_month = '" + txt_manual_date_other.Text + "' order by id desc ", d1.con);
        //MySqlCommand cmd1 = new MySqlCommand("select id,client_name,state_name,invoice_no,date_format(invoice_date,'%d-%m-%Y') as 'invoice_date',amount,manual_grand_total,igst,cgst,sgst,manual_month,case when final_invoice = '0' then 'Pending' when final_invoice = '1' then 'Final Invoice' when final_invoice ='2' then 'Approve By MD' end as 'final_invoice_check' ,final_invoice,CASE WHEN `gst_to_be` = 'R' THEN 'Regular' WHEN `gst_to_be` = 'SEWP' THEN 'SEZ supplies with payment'  WHEN `gst_to_be` = 'SEWOP' THEN 'SEZ supplies without payment'  WHEN `gst_to_be` = 'DE' THEN 'Deemed Exp' WHEN `gst_to_be` = 'SCU' THEN 'Supplies covered under section 7 of IGST Acts' END AS 'gst_to_be', manual_region,description  from pay_billing_manual_invoice_history where comp_code='" + Session["comp_code"].ToString() + "' and type='manual_other' and manual_month = '" + txt_manual_date_other.Text + "' order by id desc ", d1.con);
        d1.con.Open();
        try
        {
            MySqlDataReader dr1 = cmd1.ExecuteReader();
            if (dr1.HasRows)
            {
                DataTable dt = new DataTable();
                dt.Load(dr1);
                gv_manual_invoice_other.DataSource = dt;
                gv_manual_invoice_other.DataBind();
                gv_manual_invoice_other.Visible = true;
            }
            else
            {
                DataTable dt = new DataTable();
                dt.Load(dr1);
                gv_manual_invoice_other.DataSource = dt;
                gv_manual_invoice_other.DataBind();
            }
            dr1.Close();
        }
        catch (Exception ex) { throw ex; }
        finally { d1.con.Close(); }
    }

    protected void other_invoice_details()
    {
        gv_manual_invoice.DataSource = null;
        gv_manual_invoice.DataBind();


        //  MySqlCommand cmd1 = new MySqlCommand("select id,client_name,state_name,invoice_no,invoice_date,amount from pay_report_gst where comp_code='" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "' and state_name ='" + ddl_state.SelectedValue + "' and gst_no = '" + txt_gst_no.Text + "' and invoice_no = '" + txt_invoice_no.Text + "'  ", d1.con);
        MySqlCommand cmd1 = new MySqlCommand("select id,state_name,invoice_category,gst_address,bill_shipping_add,client_name,gst_no,gst_address,amount,manual_grand_total,invoice_no,date_format(invoice_date,'%d-%m-%Y') as 'invoice_date',igst,cgst,sgst,manual_month , case when final_invoice = '0' then 'Pending' when final_invoice = '1' then 'Final Invoice' when final_invoice ='2' then 'Approve By MD' end as 'final_invoice_check' ,final_invoice ,CASE WHEN `manual_invoice_type` = '0' THEN 'Clientwise' WHEN `manual_invoice_type` = '1' THEN 'Other' END AS 'manual_invoice_type', CASE WHEN `gst_to_be` = 'R' THEN 'Regular' WHEN `gst_to_be` = 'SEWP' THEN 'SEZ supplies with payment'  WHEN `gst_to_be` = 'SEWOP' THEN 'SEZ supplies without payment'  WHEN `gst_to_be` = 'DE' THEN 'Deemed Exp' WHEN `gst_to_be` = 'SCU' THEN 'Supplies covered under section 7 of IGST Acts' END AS 'gst_to_be',description,manual_invoice_bill_type from pay_report_gst where comp_code='" + Session["comp_code"].ToString() + "' and type='manual' and manual_invoice_type = '1' and manual_month = '" + txt_manual_date.Text + "' order by id desc ", d1.con);

        d1.con.Open();
        try
        {
            MySqlDataReader dr1 = cmd1.ExecuteReader();
            if (dr1.HasRows)
            {

                DataTable dt = new DataTable();
                dt.Load(dr1);
                gv_other_invoice.DataSource = dt;
                gv_other_invoice.DataBind();
                gv_other_invoice.Visible = true;
            }
            else
            {
                DataTable dt = new DataTable();
                dt.Load(dr1);
                gv_other_invoice.DataSource = dt;
                gv_other_invoice.DataBind();
            }
            dr1.Close();



        }

        catch (Exception ex) { throw ex; }
        finally { d1.con.Close(); }


    }
    protected void gv_manual_invoice_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string invoice_no = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "invoice_no"));
            if (invoice_no == "" || invoice_no == null)
            {
                LinkButton btn_edit = e.Row.FindControl("btn_edit") as LinkButton;
                btn_edit.Visible = true;
            }
            else
            {
                LinkButton btn_edit = e.Row.FindControl("btn_edit") as LinkButton;
                btn_edit.Visible = false;
            }
        }

        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }


        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataRowView dr = (DataRowView)e.Row.DataItem;
            if (dr["final_invoice"].ToString() != "0")
            {
                //LinkButton lb1 = e.Row.FindControl("unit_name") as LinkButton;
                //lb1.Visible = false;

                LinkButton lb2 = e.Row.FindControl("lnk_remove_manual_invoice") as LinkButton;
                lb2.Visible = false;




            }
        }


        e.Row.Cells[0].Visible = false;
        e.Row.Cells[16].Visible = false;
        e.Row.Cells[20].Visible = false;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string manual_invoicefile = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "manual_invoicefile"));
            if (manual_invoicefile != "" || manual_invoicefile != null)
            //DataRowView dr = (DataRowView)e.Row.DataItem;
            {
                //LinkButton lb1 = e.Row.FindControl("unit_name") as LinkButton;
                //lb1.Visible = false;

                LinkButton btn_manual_invoicefile = e.Row.FindControl("btn_manual_invoicefile") as LinkButton;
                btn_manual_invoicefile.Visible = true;

                // LinkButton lb3 = e.Row.FindControl("btn_manual_invoicefile") as LinkButton;
                //lb3.Visible = true;
            }
        }
    }
    protected void gv_manual_invoice_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_manual_invoice.UseAccessibleHeader = false;
            gv_manual_invoice.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }

    protected void gv_manual_invoice_other_RowDataBound(object sender, GridViewRowEventArgs e)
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
            //e.Row.Attributes["onmouseover"] = "this.style.cursor='pointer';this.style.textDecoration='underline';";
            //e.Row.Attributes["onmouseout"] = "this.style.textDecoration='none';";
            //e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gv_manual_invoice_other, "Select$" + e.Row.RowIndex);

        }
        e.Row.Cells[0].Visible = false;
        e.Row.Cells[1].Visible = false;
        e.Row.Cells[15].Visible = false;
        // e.Row.Cells[16].Visible = false;
        string imageUrl;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataRowView dr = (DataRowView)e.Row.DataItem;

            if (dr["manual_invoice_attachment"].ToString() != "")
            {
                imageUrl = "~/Manual_invoice/" + dr["manual_invoice_attachment"];
                (e.Row.FindControl("manual_invoice_attachment") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                if (dr["manual_invoice_attachment"].ToString().ToUpper().Contains(".PDF"))
                {
                    imageUrl = "~/Images/pdf_format.jpg";
                    (e.Row.FindControl("manual_invoice_attachment") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                }
                if (dr["manual_invoice_attachment"].ToString().ToUpper().Contains(".ZIP"))
                {
                    imageUrl = "~/Images/winzip.png";
                    (e.Row.FindControl("manual_invoice_attachment") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                }
            }
        }
        //e.Row.Cells[2].Visible = false;
    }


    //if (e.Row.RowType == DataControlRowType.DataRow)
    //{
    //    DataRowView dr = (DataRowView)e.Row.DataItem;
    //    if (dr["final_invoice"].ToString() != "0")
    //    {
    //        LinkButton lb2 = e.Row.FindControl("lnk_remove_manual_invoice_other") as LinkButton;
    //        lb2.Visible = false;
    //    }
    //}


    protected void gv_manual_invoice_other_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_manual_invoice_other.UseAccessibleHeader = false;
            gv_manual_invoice_other.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }
    protected void gv_manual_invoice_SelectedIndexChanged(object sender, EventArgs e)
    {

        // MySqlCommand cmd2 = new MySqlCommand("SELECT id,client_code,client_name,invoice_no,invoice_date,amount from pay_report_gst WHERE  ID='" + gv_manual_invoice.SelectedRow.Cells[0].Text+"'", d.con);
        //d.con.Open();
        // try
        // {
        //     MySqlDataReader dr2 = cmd2.ExecuteReader();
        //   if (dr2.Read())
        //     {
        //         ViewState["ID"] = dr2[0].ToString();
        //         ddl_client.SelectedValue = dr2[1].ToString();
        //         ddl_client.SelectedValue = dr2[2].ToString();
        //         ddl_state.SelectedValue = dr2[3].ToString();
        //         txt_invoice_no.Text = dr2[4].ToString();
        //         txt_invoice_date.Text = dr2[5].ToString();
        //         txt_amount.Text = dr2[6].ToString();

        //     }
        //     dr2.Close();
        //     ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
        // }
        // catch (Exception ex) { throw ex; }
        // finally
        // {
        //     d.con.Close();
        //     btn_update.Visible = true;

        // }
    }
    protected void btn_update_Click(object sender, EventArgs e)
    {
        //  int res = 0;
        try
        {
            string bill_type = "";

            // int dispatch2 = d.operation("update pay_report_gst set  invoice_date='" + txt_invoice_date.Text + "',gst_no='" + txt_gst_no.Text + "',amount='" + txt_amount.Text.ToString() + "',cgst='" + txt_cgst.Text.ToString() + "',sgst='" + txt_sgst.Text.ToString() + "',igst='" + txt_igst.Text.ToString() + "',sac_code='" + txt_sac_code.Text.ToString() + "'  where id = " + ViewState["id"].ToString());
            if (txt_description.Text != "")
            {

                int dispatch2 = d.operation("update pay_report_gst set gst_no='" + txt_gst_no.Text + "',amount='" + txt_amount.Text + "',cgst='" + txt_cgst.Text + "',sgst='" + txt_sgst.Text + "',igst='" + txt_igst.Text + "',manual_grand_total = '" + txt_grand_total.Text + "',sac_code='" + txt_sac_code.Text + "',manual_region = '" + ddlregion_manual.SelectedValue + "' ,description = '" + txt_description.Text + "',manual_invoice_bill_type = '" + bill_type + "' where id = '" + txt_id.Text + "'");

                if (dispatch2 > 0)
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Update Successfully !!');", true);
                }
                else
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('record Updated UpdatedFailed. !!');", true);
                }
                btn_save1.Visible = true;
                btn_update.Visible = false;
                text_clear();
            }
            else { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Update Description. !!');", true); }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {

            btn_save1.Visible = false;
            btn_update.Visible = true;
            manual_invoice_details();
            // text_clear();

        }

    }
    protected void lnk_remove_manual_invoice_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;

        d.operation("delete from pay_report_gst where id = '" + grdrow.Cells[0].Text + "'");

        manual_invoice_details();
    }
    protected void btn_edit_Click(object sender, EventArgs e)
    {

        GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = grdrow.Cells[0].Text;
        //MySqlCommand cmd2 = new MySqlCommand("SELECT client_code,invoice_no,date_format(invoice_date,'%d-%m-%Y') as 'invoice_date',state_name, amount,cgst,sgst,igst,sac_code,id,gst_to_be,manual_grand_total from pay_report_gst WHERE  ID='" + id + "'", d3.con);
        MySqlCommand cmd2 = new MySqlCommand("SELECT client_code,invoice_no,state_name, amount,cgst,sgst,igst,sac_code,id,gst_to_be,manual_grand_total,manual_month,manual_invoice_type,manual_region,description, manual_invoice_bill_type,unit_code from pay_report_gst WHERE  ID='" + id + "'", d3.con);

        d3.con.Open();
        try
        {
            MySqlDataReader dr2 = cmd2.ExecuteReader();
            if (dr2.Read())
            {
                //  id = dr2.GetValue(0).ToString();

                ddl_client_manual.SelectedValue = dr2.GetValue(0).ToString();
                ddl_client_manual_SelectedIndexChanged(null, null);

                ddlregion_manual.SelectedValue = dr2.GetValue(13).ToString();
                ddlregion_manual_SelectedIndexChanged(null, null);

                ddl_state.SelectedValue = dr2.GetValue(2).ToString();
                ddl_state_SelectedIndexChanged(null, null);

                txt_invoice_no.Text = dr2.GetValue(1).ToString();
                // txt_invoice_date.Text = dr2.GetValue(2).ToString();


                txt_amount.Text = dr2.GetValue(3).ToString();
                txt_cgst.Text = dr2.GetValue(4).ToString();
                txt_sgst.Text = dr2.GetValue(5).ToString();
                txt_igst.Text = dr2.GetValue(6).ToString();
                txt_sac_code.Text = dr2.GetValue(7).ToString();
                txt_id.Text = dr2.GetValue(8).ToString();
                ddl_gst_payed.SelectedValue = dr2.GetValue(9).ToString();
                txt_grand_total.Text = dr2.GetValue(10).ToString();
                txt_manual_date.Text = dr2.GetValue(11).ToString();
                ddl_manual_invoice_type.SelectedValue = dr2.GetValue(12).ToString();
                txt_description.Text = dr2.GetValue(14).ToString();
                try
                {
                    ddl_unit_name.SelectedValue = dr2["unit_code"].ToString();
                    ddl_unit_name_SelectedIndexChanged(null, null);
                }
                catch { }
                string type_text = "";
                try
                {
                    type_text = dr2["manual_invoice_bill_type"].ToString();
                    bill_type_values(type_text);
                }
                catch { }
                //if (ddl_billing_type.SelectedItem.Text == "Conveyance Billing")
                //{
                //    ddl_billing_type.SelectedItem.Text = "Conveyance Billing";
                //    ddl_conveyance_type.SelectedValue="1";
                //}
                //else
                //{
                //    ddl_billing_type.SelectedItem.Text = "Conveyance Billing";
                //    ddl_conveyance_type.SelectedValue = "2";
                //}

            }
            dr2.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d3.con.Close();

            // final invoice btn changes 13-02-2021
            string manual_inv_flag_check = d.getsinglestring("select final_invoice  from pay_report_gst WHERE  ID='" + id + "'");

            if (manual_inv_flag_check == "1")
            {
                btn_update.Visible = false;

            }
            else if (manual_inv_flag_check == "0")
            {
                btn_update.Visible = true;
            }

            btn_save.Visible = false;
            btn_save1.Visible = false;
            //    btn_excel_clientwise.Visible = true;
            //panel_invoice_date.Visible = true;
            //nel_save.Visible = false;
            // btn_clientwise_other_invoice.Visible = true;
            // btn_final_invoice.Visible = true;

        }

    }

    protected void gv_manual_invoice_other_SelectedIndexChanged(object sender, EventArgs e)
    {
        d1.con1.Open();
        try
        {
            MySqlCommand cmd2 = new MySqlCommand("select client_code,invoice_no,date_format(invoice_date,'%d/%m/%Y') as 'invoice_date',state_name, amount,cgst,sgst,igst,sac_code,id,gst_to_be,manual_grand_total,manual_month,manual_region,description,gst_no,concern_person from pay_billing_manual_invoice_history where id = " + gv_manual_invoice_other.SelectedRow.Cells[0].Text, d1.con1);
            MySqlDataReader dr2 = cmd2.ExecuteReader();
            if (dr2.Read())
            {
                ddl_client_manual_other.SelectedValue = dr2.GetValue(0).ToString();
                txt_invoice_no_other.Text = dr2.GetValue(1).ToString();
                txt_invoice_date_other.Text = dr2.GetValue(2).ToString();
                ddl_state_other.SelectedItem.Text = dr2.GetValue(3).ToString();
                txt_amount_other.Text = dr2.GetValue(4).ToString();
                txt_cgst_other.Text = dr2.GetValue(5).ToString();
                txt_sgst_other.Text = dr2.GetValue(6).ToString();
                txt_igst_other.Text = dr2.GetValue(7).ToString();
                txt_sac_code_other.Text = dr2.GetValue(8).ToString();
                txt_id_other.Text = dr2.GetValue(9).ToString();
                ddl_gst_payed_other.SelectedValue = dr2.GetValue(10).ToString();
                txt_grand_total_other.Text = dr2.GetValue(11).ToString();
                txt_manual_date_other.Text = dr2.GetValue(12).ToString();
                ddlregion_manual_other.SelectedValue = dr2.GetValue(13).ToString();
                txt_description_other.Text = dr2.GetValue(14).ToString();
                txt_gst_no_other_invoice.Text = dr2.GetValue(15).ToString();
                txt_concern_person.Text = dr2.GetValue(16).ToString();
            }
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con1.Close();
            txt_invoice_no_other.ReadOnly = true;
            btn_excel_clientwise_other.Visible = true;
            btn_clientwise_other_invoice_manual.Visible = true;
            btn_update_invoice.Visible = false;
            btn_save_other.Visible = false;
        }
    }

    protected void btn_update_invoice_Click(object sender, EventArgs e)
    {
        hidtab.Value = "3";
        //  int res = 0;
        string where = "";
        if (ddl_client_manual_other.SelectedValue == "DHFL")
        {
            where = "comp_code = '" + Session["comp_code"].ToString() + "' and type = 'manual_other' and `client_code` = '" + ddl_client_manual_other.SelectedValue + "' and `state_name` = '" + ddl_state_other.SelectedItem.Text + "' and `manual_month` = '" + txt_manual_date_other.Text + "' and month = '" + txt_manual_date_other.Text.Substring(0, 2) + "' and year = '" + txt_manual_date_other.Text.Substring(3) + "' and manual_region = '" + ddlregion_manual_other.SelectedValue + "' and invoice_no='" + txt_invoice_no_other.Text + "'";
        }
        else
        {
            where = "comp_code = '" + Session["comp_code"].ToString() + "' and type = 'manual_other' and `client_code` = '" + ddl_client_manual_other.SelectedValue + "' and `state_name` = '" + ddl_state_other.SelectedItem.Text + "' and `manual_month` = '" + txt_manual_date_other.Text + "' and month = '" + txt_manual_date_other.Text.Substring(0, 2) + "' and year = '" + txt_manual_date_other.Text.Substring(3) + "'  AND  invoice_no='" + txt_invoice_no_other.Text + "'";
        }
        try
        {
            //  int dispatch2 = d.operation("update pay_report_gst set  invoice_date='" + txt_invoice_date.Text + "',gst_no='" + txt_gst_no.Text + "',amount='" + txt_amount.Text.ToString() + "',cgst='" + txt_cgst.Text.ToString() + "',sgst='" + txt_sgst.Text.ToString() + "',igst='" + txt_igst.Text.ToString() + "',sac_code='" + txt_sac_code.Text.ToString() + "'  where id = " + ViewState["id"].ToString());
            if (txt_description_other.Text != "")
            {

                int dispatch2 = d.operation("update pay_billing_manual_invoice_history set  gst_no='" + txt_gst_no_other_invoice.Text + "',amount='" + txt_amount_other.Text + "',cgst='" + txt_cgst_other.Text + "',sgst='" + txt_sgst_other.Text + "',igst='" + txt_igst_other.Text + "',manual_grand_total = '" + txt_grand_total_other.Text + "',sac_code='" + txt_sac_code_other.Text + "',manual_region = '" + ddlregion_manual_other.SelectedValue + "' ,description = '" + txt_description_other.Text + "',concern_person = '" + txt_concern_person.Text + "', invoice_date = str_to_date('" + txt_invoice_date_other.Text + "','%d/%m/%Y') where id = '" + txt_id_other.Text + "'");
                d.operation("Update pay_report_gst set  gst_no='" + txt_gst_no_other_invoice.Text + "',amount='" + txt_amount_other.Text + "',cgst='" + txt_cgst_other.Text + "',sgst='" + txt_sgst_other.Text + "',igst='" + txt_igst_other.Text + "',manual_grand_total = '" + txt_grand_total_other.Text + "',sac_code='" + txt_sac_code_other.Text + "',manual_region = '" + ddlregion_manual_other.SelectedValue + "', invoice_date = str_to_date('" + txt_invoice_date_other.Text + "','%d/%m/%Y') WHERE " + where);
                if (dispatch2 > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Update Successfully !!');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('record Updated UpdatedFailed. !!');", true);
                }
                //btn_save1.Visible = true;
                // btn_update.Visible = false;
                //text_clear();
            }
            else { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Update Description. !!');", true); }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {

            btn_save_other.Visible = false;
            btn_update_invoice.Visible = true;
            manual_invoice_details1();
            // text_clear();

        }

    }

    /// komal code for manual invoice 04-06-2020


    protected void text_clear()
    {
        //convence.Visible = false;
        //ddl_client_manual.SelectedValue = "ALL";
        //ddl_state.SelectedValue = "Select";

        //if (ddl_billing_type.SelectedValue == "Conveyance Billing")
        //{
        //    ddl_conveyance_type.SelectedValue = "Select";
        //}

        //ddl_billing_type.SelectedValue = "Select";

        //ddl_conveyance_type.SelectedValue = "Select";
        //txt_invoice_no.Text = "";
        //txt_invoice_date.Text = "";
        // txt_gst_no.Text = "";
        txt_po_no.Text = "";
        txt_amount.Text = "0";
        txt_cgst.Text = "0";
        txt_sgst.Text = "0";
        txt_igst.Text = "0";
        //  txt_sac_code.Text = "";
        txt_description.Text = "";
        //ddl_unit_name.SelectedValue = "Select";
        //ddl_state_name_other.SelectedValue = "Select";
        //ddl_manual_invoice_type.SelectedValue = "2";
        //ddl_gst_payed.SelectedValue = "Select";
        txt_bill_add.Text = "";
        txt_gst_add.Text = "";
        txt_gst_no_other.Text = "";
        txt_invoice_category.Text = "";
        txt_bill_party.Text = "";
        txt_grand_total.Text = "";
        //txt_manual_date.Text = "";
        // ddl_gst_payed.SelectedValue = "SEL";
    }

    protected void text_clear_other()
    {
        ddl_client_manual_other.SelectedValue = "ALL";
        ddl_state_other.SelectedValue = "Select";
        txt_invoice_no_other.Text = "";
        txt_invoice_date_other.Text = "";
        txt_gst_no_other_invoice.Text = "";
        txt_amount_other.Text = "0";
        txt_cgst_other.Text = "0";
        txt_sgst_other.Text = "0";
        txt_igst_other.Text = "0";
        txt_sac_code_other.Text = "";
        txt_description_other.Text = "";
        txt_credit_inv_no.Text = "";
        ddl_bill_type.SelectedValue = "manual_other";
        //ddl_state_name_other_invoice.SelectedValue = "Select";
        //ddl_manual_invoice_type_other.SelectedValue = "2";
        ddl_gst_payed_other.SelectedValue = "SEL";
        //txt_bill_add_other.Text = "";
        //txt_gst_add_other.Text = "";
        //txt_gst_no_other_manual.Text = "";
        //txt_invoice_category_other.Text = "";
        //txt_bill_party_other.Text = "";
        txt_grand_total_other.Text = "";
        txt_manual_date_other.Text = "";

        txt_concern_person.Text = "";
    }
    protected void ddl_manual_invoice_type_SelectedIndexChanged(object sender, EventArgs e)
    {

        hidtab.Value = "1";

        if (ddl_manual_invoice_type.SelectedValue == "0")
        {

            manual_invoice_details();
            panel_clientwise.Visible = true;
            //   panel_clientwise1.Visible = true;

            panel_other.Visible = false;

        }
        else
            if (ddl_manual_invoice_type.SelectedValue == "1")
            {


                panel_clientwise.Visible = false;
                // panel_clientwise1.Visible = false;

                other_invoice_details();
                panel_other.Visible = true;

            }
    }

    //protected void gv_other_invoice_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    for (int i = 0; i < e.Row.Cells.Count; i++)
    //    {
    //        if (e.Row.Cells[i].Text == "&nbsp;")
    //        {
    //            e.Row.Cells[i].Text = "";
    //        }
    //    }



    //}
    protected void lnk_remove_manual_other_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;

        d.operation("delete from pay_report_gst where id = '" + grdrow.Cells[0].Text + "'");

        other_invoice_details();
    }


    protected void lnk_remove_manual_other1_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;

        d.operation("delete from pay_billing_manual_invoice_history where id = '" + grdrow.Cells[0].Text + "'");

        //other_invoice_details1();
    }
    protected void other_state_name()
    {
        hidtab.Value = "1";
        d.con.Open();
        try
        {
            MySqlDataAdapter grd_client = new MySqlDataAdapter("SELECT distinct state_name FROM pay_client_state_role_grade WHERE COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' ORDER BY state_name", d.con);
            DataTable dt_client = new DataTable();
            grd_client.Fill(dt_client);
            if (dt_client.Rows.Count > 0)
            {

                ddl_state_name_other.DataSource = dt_client;
                ddl_state_name_other.DataTextField = dt_client.Columns[0].ToString();
                ddl_state_name_other.DataValueField = dt_client.Columns[0].ToString();
                ddl_state_name_other.DataBind();

            }


        }
        catch (Exception ex) { throw ex; }
        finally
        {
            ddl_state_name_other.Items.Insert(0, "Select");
            d.con.Close();
        }


    }


    protected void btn_edit_other1_Click(object sender, EventArgs e)
    {
        hidtab.Value = "1";

        GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = grdrow.Cells[0].Text;
        MySqlCommand cmd2 = new MySqlCommand("SELECT state_name,`gst_address`,`bill_shipping_add`,`client_name`,`gst_no`, `invoice_category`,amount,cgst,sgst,igst,sac_code,invoice_no,id,gst_to_be,manual_grand_total,manual_month,`manual_invoice_type`,description from pay_report_gst WHERE  ID='" + id + "'", d3.con);
        d3.con.Open();
        try
        {
            MySqlDataReader dr2 = cmd2.ExecuteReader();
            if (dr2.Read())
            {
                //  id = dr2.GetValue(0).ToString();


                ddl_state_name_other.SelectedValue = dr2.GetValue(0).ToString();
                //ddl_state_SelectedIndexChanged(null, null);

                txt_gst_add.Text = dr2.GetValue(1).ToString();
                txt_bill_add.Text = dr2.GetValue(2).ToString();
                txt_bill_party.Text = dr2.GetValue(3).ToString();
                txt_gst_no_other.Text = dr2.GetValue(4).ToString();
                txt_invoice_category.Text = dr2.GetValue(5).ToString();

                txt_amount.Text = dr2.GetValue(6).ToString();
                txt_cgst.Text = dr2.GetValue(7).ToString();
                txt_sgst.Text = dr2.GetValue(8).ToString();
                txt_igst.Text = dr2.GetValue(9).ToString();
                txt_sac_code.Text = dr2.GetValue(10).ToString();

                txt_invoice_no.Text = dr2.GetValue(11).ToString();
                // txt_invoice_date.Text = dr2.GetValue(12).ToString();
                txt_id.Text = dr2.GetValue(12).ToString();
                ddl_gst_payed.SelectedValue = dr2.GetValue(13).ToString();
                txt_grand_total.Text = dr2.GetValue(14).ToString();
                txt_manual_date.Text = dr2.GetValue(15).ToString();
                ddl_manual_invoice_type.SelectedValue = dr2.GetValue(16).ToString();
                txt_description.Text = dr2.GetValue(17).ToString();



                //  txt_id.Text = dr2.GetValue(9).ToString();
            }
            dr2.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d3.con.Close();


            // final invoice btn changes 13-02-2021
            string manual_inv_flag_check = d.getsinglestring("select final_invoice  from pay_report_gst WHERE  ID='" + id + "'");

            if (manual_inv_flag_check == "1")
            {
                btn_update_other.Visible = false;

            }
            else if (manual_inv_flag_check == "0")
            {
                btn_update_other.Visible = true;
            }

            btn_save1.Visible = false;
            btn_save.Visible = false;
            // panel_invoice_date.Visible = true;
            // btn_final_invoice.Visible = true;

        }
    }


    protected void btn_clientwise_other_invoice_Click(object sender, EventArgs e)
    {
        hidtab.Value = "1";

        //string invoice_date = "" + txt_invoice_date.Text + "";

        //if (invoice_date == "")
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select Invoice Date !!');", true);
        //    btn_final_invoice.Focus();
        //    return;
        //}



        string bill_date = "" + txt_invoice_date + "";

        // string id = "" + txt_id.Text + "";

        ReportLoad(bill_date);
    }

    protected void btn_clientwise_other_invoice_manual_Click(object sender, EventArgs e)
    {
        hidtab.Value = "3";

        string bill_date = "" + txt_invoice_date_other + "";

        ReportLoad1(bill_date);
    }

    private void ReportLoad(string bill_date)
    {
        ReportDocument crystalReport = new ReportDocument();

        reportQueue.Enqueue(crystalReport);
        if (reportQueue.Count > 5) ((ReportDocument)reportQueue.Dequeue()).Dispose();

        string headerpath = null;
        string footerpath = null;
        string unit_code = "";
        string invoice_no_dnl = "", where1 = "";

        try
        {
            invoice_no_dnl = txt_dwl_inv_no.Text;
        }
        catch { }

        if (ds_ac == 0)
        {
            ViewState["DS_FLAG"] = "0";
        }
        else
        {
            ViewState["DS_FLAG"] = "1";
        }

        // string downloadname = downloadfilename;
        try
        {

            string query = "";

            if (ddl_manual_invoice_type.SelectedValue == "0")
            {
                crystalReport.Load(Server.MapPath("~/clientwise_manual_invoice.rpt"));
            }
            else if (ddl_manual_invoice_type.SelectedValue == "1")
            {
                crystalReport.Load(Server.MapPath("~/other_manual_invoice.rpt"));
            }

            string month = ""; string year = "";

            month = "" + txt_manual_date.Text + "";
            month = month.Substring(0, 2);

            year = "" + txt_manual_date.Text + "";
            year = year.Substring(3);

            DateTimeFormatInfo mfi = new DateTimeFormatInfo();
            string month_name = mfi.GetMonthName(int.Parse(month)).ToString();

            string invoice_month_name = "concat('" + month_name + "',' ' ,'" + year + "')";

            if (ddl_unit_name.SelectedValue != "ALL" && ddl_unit_name.SelectedValue != "Select")
            {
                unit_code = "AND pay_report_gst.unit_code='" + ddl_unit_name.SelectedValue + "'";
            }

            if (invoice_no_dnl != "")
            {
                where1 = " where invoice_no='" + invoice_no_dnl + "'";
            }
            else
            {
                if (ddl_manual_invoice_type.SelectedValue == "0")
                {
                    if (ddl_client_manual.SelectedValue == "DHFL")
                    {
                        where1 = "where pay_report_gst.comp_code = '" + Session["comp_code"].ToString() + "' and type = 'manual' and pay_report_gst.`client_code` = '" + ddl_client_manual.SelectedValue + "' and pay_report_gst.`state_name` = '" + ddl_state.SelectedValue + "' " + unit_code + " and `manual_month` = '" + txt_manual_date.Text + "' and `manual_invoice_type` = '" + ddl_manual_invoice_type.SelectedValue + "' and manual_region = '" + ddlregion_manual.SelectedValue + "' and manual_invoice_bill_type='" + ddl_billing_type.SelectedItem.Text + "'";
                    }
                    else
                    {
                        where1 = "where pay_report_gst.comp_code = '" + Session["comp_code"].ToString() + "' and type = 'manual' and pay_report_gst.`client_code` = '" + ddl_client_manual.SelectedValue + "' and pay_report_gst.`state_name` = '" + ddl_state.SelectedValue + "' " + unit_code + " and `manual_month` = '" + txt_manual_date.Text + "' and `manual_invoice_type` = '" + ddl_manual_invoice_type.SelectedValue + "' and manual_invoice_bill_type='" + ddl_billing_type.SelectedItem.Text + "'";
                    }
                }
                else
                {
                    where1 = "where pay_report_gst.comp_code = '" + Session["comp_code"].ToString() + "' and manual_month = '" + txt_manual_date.Text + "' and pay_report_gst.state_name = '" + ddl_state_name_other.SelectedValue + "' " + unit_code + " and type = 'manual' and `manual_invoice_type` = '" + ddl_manual_invoice_type.SelectedValue + "' and manual_invoice_bill_type='" + ddl_billing_type.SelectedItem.Text + "'";
                }
            }

            if (ddl_manual_invoice_type.SelectedValue == "0") // clientwise
            {
                if (ddl_client_manual.SelectedValue == "DHFL")
                {
                    query = "SELECT distinct (pay_report_gst.client_name) AS 'UNIT_ADD2', IF(pay_report_gst.unit_code is not null,CONCAT(pay_report_gst.state_name,'  -  ',unit_name),pay_report_gst.state_name) as 'state_name', (`invoice_no`) AS 'zone',  DATE_FORMAT( invoice_date , '%d/%m/%Y')  AS 'Expr1', (`gst_no`) AS 'type', (`sac_code`) AS 'Security_sac_code' , (amount) as 'CITY',  (manual_grand_total) AS 'grand_total', (cgst) as 'ADDRESS2', (sgst) as 'STATE',(igst) as 'client_code',PF_REG_NO,COMPANY_PAN_NO, SERVICE_TAX_REG_NO," + invoice_month_name + "  AS 'UNIT_ADD1',`COMPANY_NAME`,(SELECT `Field1`FROM `pay_zone_master` WHERE `client_code` = pay_report_gst.`client_code` AND `pay_zone_master`.`region` = pay_report_gst.`state_name` AND `comp_code` = '" + Session["comp_code"].ToString() + "' AND `type` = 'GST') as 'ADDRESS1',if(pay_report_gst.comp_code = 'C02','Ranchi','Pune') as 'aerosol_unit',manual_invoice_bill_type,pay_report_gst.po_no_gst as tool_unit FROM `pay_report_gst` INNER JOIN `pay_company_master` ON `pay_report_gst`.`comp_code` = `pay_company_master`.`comp_code` LEFT JOIN pay_unit_master ON pay_report_gst.client_code = pay_unit_master.client_code  and pay_report_gst.state_name = pay_unit_master.state_name  and pay_report_gst.unit_code = pay_unit_master.unit_code  and pay_unit_master.branch_status = '0' " + where1 + " ";
                }
                else
                {
                    //    query = "SELECT (`client_name`) AS 'other', '' AS 'ADDRESS1', '' AS 'ADDRESS2', '' AS 'CITY', '' AS 'STATE',  `PF_REG_NO`, `COMPANY_PAN_NO`, `COMPANY_TAN_NO`, `COMPANY_CIN_NO`, `SERVICE_TAX_REG_NO`, `ESIC_REG_NO`, `state_name` AS 'STATE_NAME',  '' AS 'UNIT_ADD1', '' AS 'UNIT_ADD2', '' AS 'UNIT_CITY', (`gst_no`) AS 'unit_gst_no',  '' AS 'Expr1', '' AS 'start_end_date', '' AS 'TOT_DAYS_PRESENT',  '' AS 'month_days', (`amount` + `igst` + `cgst` + `sgst`) AS 'grand_total', (`sgst` + `cgst` + `igst`) AS 'total', (`cgst`) AS 'CGST', (`igst`) AS 'SGST', (`sgst`) AS 'IGST', (`month`) AS 'month','' AS 'housekeeiing_sac_code', (`sac_code`) AS 'Security_sac_codess', `grade_code` AS 'designation','' AS 'hrs_12_ot' FROM `pay_report_gst`  INNER JOIN `pay_company_master` ON `pay_report_gst`.`comp_code` = `pay_company_master`.`comp_code` where pay_report_gst.comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_manual.SelectedValue + "' and invoice_no = '" + txt_invoice_no.Text + "'";
                    query = "SELECT  distinct (pay_report_gst.client_name) AS 'UNIT_ADD2',IF(pay_report_gst.unit_code is not null,CONCAT(pay_report_gst.state_name,'  -  ',unit_name),pay_report_gst.state_name) as 'state_name', (`invoice_no`) AS 'zone',  DATE_FORMAT( invoice_date , '%d/%m/%Y')  AS 'Expr1', (`gst_no`) AS 'type', (`sac_code`) AS 'Security_sac_code' , (amount) as 'CITY',  (manual_grand_total) AS 'grand_total', (cgst) as 'ADDRESS2', (sgst) as 'STATE',(igst) as 'client_code',PF_REG_NO,COMPANY_PAN_NO, SERVICE_TAX_REG_NO," + invoice_month_name + "  AS 'UNIT_ADD1',`COMPANY_NAME`,(SELECT `Field1`FROM `pay_zone_master` WHERE `client_code` = pay_report_gst.`client_code` AND `pay_zone_master`.`region` = pay_report_gst.`state_name` AND `comp_code` = '" + Session["comp_code"].ToString() + "' AND `type` = 'GST') as 'ADDRESS1',if(pay_report_gst.comp_code = 'C02','Ranchi','Pune') as 'aerosol_unit',manual_invoice_bill_type,pay_report_gst.po_no_gst as tool_unit FROM `pay_report_gst` INNER JOIN `pay_company_master` ON `pay_report_gst`.`comp_code` = `pay_company_master`.`comp_code` LEFT JOIN pay_unit_master ON pay_report_gst.client_code = pay_unit_master.client_code  and pay_report_gst.state_name = pay_unit_master.state_name  and pay_report_gst.unit_code = pay_unit_master.unit_code  and pay_unit_master.branch_status = '0' " + where1 + " ";
                }
            }
            else
                if (ddl_manual_invoice_type.SelectedValue == "1")
                {
                    query = "SELECT distinct IF(pay_report_gst.unit_code is not null,CONCAT(pay_report_gst.state_name,'  -  ',unit_name),pay_report_gst.state_name) as 'state_name', (`invoice_no`) AS 'zone',  DATE_FORMAT( invoice_date , '%d/%m/%Y')  AS 'Expr1', (`gst_no`) AS 'type', (`sac_code`) AS 'Security_sac_code' , (amount) as 'CITY' ,(manual_grand_total) as 'grand_total',PF_REG_NO,COMPANY_PAN_NO, SERVICE_TAX_REG_NO, " + invoice_month_name + " AS 'COMPANY_TAN_NO',`COMPANY_NAME`,(gst_address) as 'ADDRESS2', (`client_name`) as 'COMP_CODE',(`invoice_category`) AS 'client_code', (`bill_shipping_add`) as 'STATE' ,(`sgst`) AS 'UNIT_ADD1', (`cgst`) AS 'UNIT_ADD2', (`igst`) AS 'UNIT_CITY',manual_invoice_bill_type,pay_report_gst.po_no_gst as tool_unit  FROM `pay_report_gst`INNER JOIN `pay_company_master` ON `pay_report_gst`.`comp_code` = `pay_company_master`.`comp_code` LEFT JOIN pay_unit_master ON pay_report_gst.client_code = pay_unit_master.client_code  and pay_report_gst.state_name = pay_unit_master.state_name  and pay_report_gst.unit_code = pay_unit_master.unit_code  and pay_unit_master.branch_status = '0' " + where1 + " ";

                }

            //  query = "SELECT (`state_name`) AS 'state_name' FROM `pay_report_gst` where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_manual.SelectedValue + "' and invoice_no = '" + txt_invoice_no.Text + "'";


            System.Data.DataTable dt = new System.Data.DataTable();
            MySqlCommand cmd = new MySqlCommand(query, d.con);
            MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
            d.con.Open();
            sda.Fill(dt);

            string invoice = "";

            try
            {
                invoice = dt.Rows[0]["zone"].ToString();
            }
            catch { }

            // Vishal Einvoice code start
            string irn_no = "", qr_img = "", ack_no = "", ack_time = "";
            try
            {
                string e_invoice_status = d1.getsinglestring("select e_invoice_status from pay_report_gst where  invoice_no='" + invoice + "'");
                if (e_invoice_status == "1")
                {
                    System.Data.DataTable dt1 = new System.Data.DataTable();
                    MySqlCommand cmd1 = new MySqlCommand("Select   client_code, client_name, invoice_no,invoice_date,  irnno, irn_gstin, ack_no,DATE_FORMAT(ack_date,'%d/%m/%Y %H:%m:%s') as  ack_date, qr_code_image from pay_einvoice_detail where status=1 and invoice_no='" + invoice + "'", d.con);
                    MySqlDataAdapter sda1 = new MySqlDataAdapter(cmd1);

                    d.con.Open();
                    sda1.Fill(dt1);
                    d.con.Close();

                    if (dt1.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt1.Rows)
                        {
                            crystalReport.DataDefinition.FormulaFields["irn_no"].Text = @"'" + "IRN.: " + dr["irnno"] + "'";
                            crystalReport.DataDefinition.FormulaFields["ack_no"].Text = @"'" + "Ack No : " + dr["ack_no"] + "'";
                            crystalReport.DataDefinition.FormulaFields["ack_time"].Text = @"'" + "Ack Date : " + dr["ack_date"] + "'";

                            qr_img = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "E_Invoice_code\\" + dr["qr_code_image"].ToString() + "");
                            crystalReport.DataDefinition.FormulaFields["qr_code"].Text = @"'" + qr_img + "'";


                        }
                    }
                }
            }
            catch { }
            //Vishal  Einvoice code end

            //Rohini invoice bill type prameter added 03-11-2022
            string bill_type = "";
            try
            {
                bill_type = dt.Rows[0]["manual_invoice_bill_type"].ToString();
                crystalReport.DataDefinition.FormulaFields["manual_bill_type"].Text = @"'" + bill_type + "'";
            }
            catch { }

            //END

            if (Session["COMP_CODE"].ToString() == "C02")
            {
                headerpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_header.png");
                footerpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_footer.png");
                crystalReport.DataDefinition.FormulaFields["headerimagepath"].Text = @"'" + headerpath + "'";
                crystalReport.DataDefinition.FormulaFields["footerimagepath"].Text = @"'" + footerpath + "'";
            }
            else
            {
                headerpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_header.png");
                footerpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer.png");
                crystalReport.DataDefinition.FormulaFields["headerimagepath"].Text = @"'" + headerpath + "'";
                crystalReport.DataDefinition.FormulaFields["footerimagepath"].Text = @"'" + footerpath + "'";
            }


            PageMargins margins;
            // Get the PageMargins structure and set the 
            // margins for the report.
            margins = crystalReport.PrintOptions.PageMargins;
            margins.bottomMargin = 0;
            margins.leftMargin = 350;
            margins.rightMargin = 0;
            margins.topMargin = 0;
            // Apply the page margins.
            crystalReport.PrintOptions.ApplyPageMargins(margins);
            crystalReport.SetDataSource(dt);
            crystalReport.Refresh();

            string file_name = invoice + "_" + ddl_state.SelectedValue + ".pdf";
            string filepath = Server.MapPath("~/Invoice_copy\\" + file_name);
            string Invpath = Server.MapPath("~/Invoice_copy\\");

            if (bill_date != "" && ViewState["DS_FLAG"].Equals("1"))
            {
                if (Session["COMP_CODE"].ToString() == "C01")
                {

                    if (File.Exists(filepath))
                    {
                        File.Delete(filepath);
                    }
                    crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, filepath);
                    DigitalSign_invoice_print(filepath, file_name, Invpath);
                }
                else
                {
                    if (File.Exists(filepath))
                    {
                        File.Delete(filepath);
                    }
                    crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, filepath);
                    string stamp_pdf = "DG" + "_" + file_name;
                    add_stamp_on_invoice(filepath, Invpath, stamp_pdf);
                    if (File.Exists(filepath))
                    {
                        File.Delete(filepath);
                    }
                    Response.ContentType = ContentType;
                    Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(Invpath + stamp_pdf));
                    Response.WriteFile(Invpath + stamp_pdf);
                    Response.End();
                }
            }
            else
            {
                crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, this.Response, false, "invoice_manual_copy");
                crystalReport.Close();
                crystalReport.Clone();
                crystalReport.Dispose();
                Response.End();
            }
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            //Sachin Changes for maximum report error 06-07-2022
            reportQueue.Enqueue(crystalReport);
            if (reportQueue.Count > 5) ((ReportDocument)reportQueue.Dequeue()).Dispose();
            if (crystalReport != null)
            {
                crystalReport.Close();
                crystalReport.Clone();
                crystalReport.Dispose();
                d.con.Close();
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
            //END
        }

    }

    private void add_stamp_on_invoice(string pdfFile, string path, string stamp)
    {
        PdfReader pdfReader = null;
        PdfStamper pdfStamper = null;

        // Open the PDF file to be signed
        pdfReader = new PdfReader(pdfFile);

        // Output stream to write the stamped PDF to
        using (FileStream outStream = new FileStream(path + stamp, FileMode.Create))
        {
            try
            {
                // Stamper to stamp the PDF with a signature
                pdfStamper = new PdfStamper(pdfReader, outStream);

                // Load signature image
                string stamp_image = "";// System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_stamp.jpg");
                if (Session["comp_code"].ToString() == "C02")
                {
                    stamp_image = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_stamp_softcopy.png");
                }

                iTextSharp.text.Image sigImg = iTextSharp.text.Image.GetInstance(stamp_image);

                // Scale image to fit
                sigImg.ScaleToFit(95f, 95f);

                // Set signature position on page
                sigImg.SetAbsolutePosition(60, 90);

                // Add signatures to desired page
                PdfReader pdfReader1 = new PdfReader(pdfFile);
                int numberOfPages = pdfReader1.NumberOfPages;

                PdfContentByte over = pdfStamper.GetOverContent(numberOfPages);
                over.AddImage(sigImg);
            }
            finally
            {
                // Clean up
                if (pdfStamper != null)
                    pdfStamper.Close();

                if (pdfReader != null)
                    pdfReader.Close();
            }
        }

    }

    private void ReportLoad_digital_sign(string bill_date)
    {
        string headerpath = null;
        string footerpath = null, unit_code = "";
        // string downloadname = downloadfilename;
        try
        {
            string query = "";

            ReportDocument crystalReport = new ReportDocument();

            if (ddl_manual_invoice_type.SelectedValue == "0")
            {
                crystalReport.Load(Server.MapPath("~/clientwise_manual_invoice.rpt"));
            }

            else if (ddl_manual_invoice_type.SelectedValue == "1")
            {
                crystalReport.Load(Server.MapPath("~/other_manual_invoice.rpt"));
            }

            string month = ""; string year = "";

            month = "" + txt_manual_date.Text + "";
            month = month.Substring(0, 2);

            year = "" + txt_manual_date.Text + "";
            year = year.Substring(3);

            DateTimeFormatInfo mfi = new DateTimeFormatInfo();
            string month_name = mfi.GetMonthName(int.Parse(month)).ToString();

            string invoice_month_name = "concat('" + month_name + "',' ' ,'" + year + "')";

            if (ddl_unit_name.SelectedValue != "ALL" && ddl_unit_name.SelectedValue != "Select")
            {
                unit_code = "AND pay_report_gst.unit_code='" + ddl_unit_name.SelectedValue + "'";
            }

            if (ddl_manual_invoice_type.SelectedValue == "0") // clientwise
            {
                if (ddl_client_manual.SelectedValue == "DHFL")
                {
                    query = "SELECT  distinct (pay_report_gst.client_name) AS 'UNIT_ADD2', IF(pay_report_gst.unit_code is not null,CONCAT(pay_report_gst.state_name,'  -  ',unit_name),pay_report_gst.state_name) as 'state_name', (`invoice_no`) AS 'zone',  DATE_FORMAT( invoice_date , '%d/%m/%Y')  AS 'Expr1', (`gst_no`) AS 'type', (`sac_code`) AS 'Security_sac_code' , (amount) as 'CITY',  (manual_grand_total) AS 'grand_total', (cgst) as 'ADDRESS2', (sgst) as 'STATE',(igst) as 'client_code',PF_REG_NO,COMPANY_PAN_NO, SERVICE_TAX_REG_NO," + invoice_month_name + "  AS 'UNIT_ADD1',`COMPANY_NAME`,(SELECT `Field1`FROM `pay_zone_master` WHERE `client_code` = '" + ddl_client_manual.SelectedValue + "' AND `pay_zone_master`.`region` = '" + ddl_state.SelectedValue + "' AND `comp_code` = '" + Session["comp_code"].ToString() + "' AND `type` = 'GST') as 'ADDRESS1',if(pay_report_gst.comp_code = 'C02','Ranchi','Pune') as 'aerosol_unit' ,manual_invoice_bill_type FROM `pay_report_gst` INNER JOIN `pay_company_master` ON `pay_report_gst`.`comp_code` = `pay_company_master`.`comp_code` LEFT JOIN pay_unit_master ON pay_report_gst.client_code = pay_unit_master.client_code  and pay_report_gst.state_name = pay_unit_master.state_name  and pay_report_gst.unit_code = pay_unit_master.unit_code  and pay_unit_master.branch_status = '0' where pay_report_gst.comp_code = '" + Session["comp_code"].ToString() + "' and type = 'manual' and pay_report_gst.`client_code` = '" + ddl_client_manual.SelectedValue + "' and pay_report_gst.`state_name` = '" + ddl_state.SelectedValue + "' and " + unit_code + " `manual_month` = '" + txt_manual_date.Text + "' and `manual_invoice_type` = '" + ddl_manual_invoice_type.SelectedValue + "' and manual_region = '" + ddlregion_manual.SelectedValue + "' and manual_invoice_bill_type='" + ddl_billing_type.SelectedItem.Text + "' ";
                }
                else
                {
                    query = "SELECT  distinct (pay_report_gst.client_name) AS 'UNIT_ADD2', IF(pay_report_gst.unit_code is not null,CONCAT(pay_report_gst.state_name,'  -  ',unit_name),pay_report_gst.state_name) as 'state_name', (`invoice_no`) AS 'zone',  DATE_FORMAT( invoice_date , '%d/%m/%Y')  AS 'Expr1', (`gst_no`) AS 'type', (`sac_code`) AS 'Security_sac_code' , (amount) as 'CITY',  (manual_grand_total) AS 'grand_total', (cgst) as 'ADDRESS2', (sgst) as 'STATE',(igst) as 'client_code',PF_REG_NO,COMPANY_PAN_NO, SERVICE_TAX_REG_NO," + invoice_month_name + "  AS 'UNIT_ADD1',`COMPANY_NAME`,(SELECT `Field1`FROM `pay_zone_master` WHERE `client_code` = '" + ddl_client_manual.SelectedValue + "' AND `pay_zone_master`.`region` = '" + ddl_state.SelectedValue + "' AND `comp_code` = '" + Session["comp_code"].ToString() + "' AND `type` = 'GST') as 'ADDRESS1',if(pay_report_gst.comp_code = 'C02','Ranchi','Pune') as 'aerosol_unit' ,manual_invoice_bill_type FROM `pay_report_gst` INNER JOIN `pay_company_master` ON `pay_report_gst`.`comp_code` = `pay_company_master`.`comp_code` LEFT JOIN pay_unit_master ON pay_report_gst.client_code = pay_unit_master.client_code  and pay_report_gst.state_name = pay_unit_master.state_name  and pay_report_gst.unit_code = pay_unit_master.unit_code  and pay_unit_master.branch_status = '0' where pay_report_gst.comp_code = '" + Session["comp_code"].ToString() + "' and type = 'manual' and pay_report_gst.`client_code` = '" + ddl_client_manual.SelectedValue + "' and pay_report_gst.`state_name` = '" + ddl_state.SelectedValue + "' " + unit_code + " and `manual_month` = '" + txt_manual_date.Text + "' and `manual_invoice_type` = '" + ddl_manual_invoice_type.SelectedValue + "' and manual_invoice_bill_type='" + ddl_billing_type.SelectedItem.Text + "' ";
                }
            }

            else
                if (ddl_manual_invoice_type.SelectedValue == "1")
                {
                    query = "SELECT  distinct IF(pay_report_gst.unit_code is not null,CONCAT(pay_report_gst.state_name,'  -  ',unit_name),pay_report_gst.state_name) as 'state_name', (`invoice_no`) AS 'zone',  DATE_FORMAT( invoice_date , '%d/%m/%Y')  AS 'Expr1', (`gst_no`) AS 'type', (`sac_code`) AS 'Security_sac_code' , (amount) as 'CITY' ,(manual_grand_total) as 'grand_total',PF_REG_NO,COMPANY_PAN_NO, SERVICE_TAX_REG_NO, " + invoice_month_name + " AS 'COMPANY_TAN_NO',`COMPANY_NAME`,(gst_address) as 'ADDRESS2', (`client_name`) as 'COMP_CODE',(`invoice_category`) AS 'client_code', (`bill_shipping_add`) as 'STATE' ,(`sgst`) AS 'UNIT_ADD1', (`cgst`) AS 'UNIT_ADD2', (`igst`) AS 'UNIT_CITY' ,manual_invoice_bill_type FROM `pay_report_gst`INNER JOIN `pay_company_master` ON `pay_report_gst`.`comp_code` = `pay_company_master`.`comp_code` LEFT JOIN pay_unit_master ON pay_report_gst.client_code = pay_unit_master.client_code  and pay_report_gst.state_name = pay_unit_master.state_name  and pay_report_gst.unit_code = pay_unit_master.unit_code  and pay_unit_master.branch_status = '0' where pay_report_gst.comp_code = '" + Session["comp_code"].ToString() + "' and manual_month = '" + txt_manual_date.Text + "' and pay_report_gst.state_name = '" + ddl_state_name_other.SelectedValue + "' " + unit_code + "  and type = 'manual' and `manual_invoice_type` = '" + ddl_manual_invoice_type.SelectedValue + "' and manual_invoice_bill_type='" + ddl_billing_type.SelectedItem.Text + "' ";
                }

            //  query = "SELECT (`state_name`) AS 'state_name' FROM `pay_report_gst` where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_manual.SelectedValue + "' and invoice_no = '" + txt_invoice_no.Text + "'";
            System.Data.DataTable dt = new System.Data.DataTable();

            MySqlCommand cmd = new MySqlCommand(query, d.con);
            MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
            d.con.Open();
            sda.Fill(dt);

            string invoice = dt.Rows[0]["zone"].ToString();
            //Rohini invoice bill type prameter added 03-11-2022
            string bill_type = "";
            try
            {
                bill_type = dt.Rows[0]["manual_invoice_bill_type"].ToString();
                crystalReport.DataDefinition.FormulaFields["manual_bill_type"].Text = @"'" + bill_type + "'";
            }
            catch { }
            //END

            if (Session["COMP_CODE"].ToString() == "C02")
            {
                headerpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_header.png");
                footerpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_footer.png");
                crystalReport.DataDefinition.FormulaFields["headerimagepath"].Text = @"'" + headerpath + "'";
                crystalReport.DataDefinition.FormulaFields["footerimagepath"].Text = @"'" + footerpath + "'";
            }
            else
            {
                headerpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_header.png");
                footerpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer.png");
                crystalReport.DataDefinition.FormulaFields["headerimagepath"].Text = @"'" + headerpath + "'";
                crystalReport.DataDefinition.FormulaFields["footerimagepath"].Text = @"'" + footerpath + "'";
            }

            PageMargins margins;
            // Get the PageMargins structure and set the 
            // margins for the report.
            margins = crystalReport.PrintOptions.PageMargins;
            margins.bottomMargin = 0;
            margins.leftMargin = 350;
            margins.rightMargin = 0;
            margins.topMargin = 0;
            // Apply the page margins.
            crystalReport.PrintOptions.ApplyPageMargins(margins);
            crystalReport.SetDataSource(dt);
            crystalReport.Refresh();
            //crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, this.Response, false, "invoice_manual_copy");
            //crystalReport.Close();
            //crystalReport.Clone();
            //crystalReport.Dispose();
            //Response.End();
            string file_name = invoice + "_" + ddl_state.SelectedValue + ".pdf";
            string filepath = Server.MapPath("~/Invoice_copy\\" + file_name);
            string Invpath = Server.MapPath("~/Invoice_copy\\");
            if (Session["COMP_CODE"].ToString() == "C01")
            {
                if (bill_date != "")
                {
                    if (File.Exists(filepath))
                    {
                        File.Delete(filepath);
                    }
                    crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, filepath);
                    DigitalSign_invoice_print(filepath, file_name, Invpath);
                }
            }
        }
        catch { }
        finally
        {

            d.con.Close();

            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

    }
    string Source, Target, Certificate, Password, Author, Title, Subject, Keywords, Creator, Producer, Reason, Contact, Location;
    public void DigitalSign_invoice_print(string downloadname, string filename, string Invpath)
    {
        Certificate = @"" + Server.MapPath("~/Logs/IHMS DSC.pfx") + "";
        Password = "12345678";
        Source = downloadname;
        // string pdf_path = Server.MapPath("~/Invoice_copy/Digital_invoice/" + filename + "");
        string pdf_path = Invpath + "Invoice_" + filename;

        if (File.Exists(pdf_path))
        {
            File.Delete(pdf_path);
        }
        // Target = Server.MapPath("~/Invoice_copy/Digital_invoice/" + filename + "");
        Target = pdf_path;
        Reason = "To AuthenticateDocument";
        Contact = "International Housekeeping And Maintenance Services";
        Location = "Pune";
        Cert myCert = null;
        try
        {
            myCert = new Cert(Certificate, Password);
            //debug("Certificate OK");
        }
        catch (Exception ex)
        {
            //    debug("Error : please make sure you entered a valid certificate file and password");
            //    debug("Exception : "+ex.ToString());
            return;
        }
        //debug("Creating new MetaData ... ");

        //Adding Meta Datas
        MetaData MyMD = new MetaData();
        MyMD.Author = "Mr. Arun Kumar Singh";
        MyMD.Title = "Authorised Signatory";
        MyMD.Subject = "Digital Signing  Document";
        MyMD.Keywords = "International Housekeeping And Maintenance Services";
        MyMD.Creator = "Rave (http://www.nevrona.com/rave)";
        MyMD.Producer = "Nevrona Designs";


        //debug("Signing document ... ");
        PDFSigner pdfs = new PDFSigner(Source, Target, myCert, MyMD);
        string pdf_path1 = Source;

        PdfReader pdfReader = new PdfReader(pdf_path1);
        int numberOfPages = pdfReader.NumberOfPages;

        bool chk_sign = true;//not in use
        pdfs.Sign(Reason, Contact, Location, chk_sign, numberOfPages);
        // Open the result for demonstration purposes.
        //System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(Target)
        //{
        //    UseShellExecute = true
        //}
        //);
        Response.ContentType = ContentType;
        Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(Target));
        Response.WriteFile(Target);
        Response.End();
        if (File.Exists(Source))
        {
            File.Delete(Source);
        }
    }

    class Cert
    {
        #region Attributes

        private string path = "";
        private string password = "";
        private AsymmetricKeyParameter akp;
        private org.bouncycastle.x509.X509Certificate[] chain;

        #endregion

        #region Accessors
        public org.bouncycastle.x509.X509Certificate[] Chain
        {
            get { return chain; }
        }
        public AsymmetricKeyParameter Akp
        {
            get { return akp; }
        }

        public string Path
        {
            get { return path; }
        }

        public string Password
        {
            get { return password; }
            set { password = value; }
        }
        #endregion

        #region Helpers

        private void processCert()
        {
            string alias = null;
            PKCS12Store pk12;

            //First we'll read the certificate file
            pk12 = new PKCS12Store(new FileStream(this.Path, FileMode.Open, FileAccess.Read), this.password.ToCharArray());

            //then Iterate throught certificate entries to find the private key entry
            IEnumerator i = pk12.aliases();
            while (i.MoveNext())
            {
                alias = ((string)i.Current);
                if (pk12.isKeyEntry(alias))
                    break;
            }

            this.akp = pk12.getKey(alias).getKey();
            X509CertificateEntry[] ce = pk12.getCertificateChain(alias);
            this.chain = new org.bouncycastle.x509.X509Certificate[ce.Length];
            for (int k = 0; k < ce.Length; ++k)
                chain[k] = ce[k].getCertificate();

        }
        #endregion

        #region Constructors
        public Cert()
        { }
        public Cert(string cpath)
        {
            this.path = cpath;
            this.processCert();
        }
        public Cert(string cpath, string cpassword)
        {
            this.path = cpath;
            this.Password = cpassword;
            this.processCert();
        }
        #endregion

    }

    class MetaData
    {
        private Hashtable info = new Hashtable();

        public Hashtable Info
        {
            get { return info; }
            set { info = value; }
        }

        public string Author
        {
            get
            {
                return (string)info["Author"];
            }
            set
            {
                info.Add("Author", value);
            }
        }
        public string Title
        {
            get { return (string)info["Title"]; }
            set { info.Add("Title", value); }
        }
        public string Subject
        {
            get { return (string)info["Subject"]; }
            set { info.Add("Subject", value); }
        }
        public string Keywords
        {
            get { return (string)info["Keywords"]; }
            set { info.Add("Keywords", value); }
        }
        public string Producer
        {
            get { return (string)info["Producer"]; }
            set { info.Add("Producer", value); }
        }
        public string Creator
        {
            get { return (string)info["Creator"]; }
            set { info.Add("Creator", value); }
        }
        public Hashtable getMetaData()
        {
            return this.info;
        }
        public byte[] getStreamedMetaData()
        {
            MemoryStream os = new System.IO.MemoryStream();
            XmpWriter xmp = new XmpWriter(os, this.info);
            xmp.Close();
            return os.ToArray();
        }

    }

    class PDFSigner
    {
        private string inputPDF = "";
        private string outputPDF = "";
        private Cert myCert;
        private MetaData metadata;

        public PDFSigner(string input, string output)
        {
            this.inputPDF = input;
            this.outputPDF = output;
        }

        public PDFSigner(string input, string output, Cert cert)
        {
            this.inputPDF = input;
            this.outputPDF = output;
            this.myCert = cert;
        }
        public PDFSigner(string input, string output, MetaData md)
        {
            this.inputPDF = input;
            this.outputPDF = output;
            this.metadata = md;
        }
        public PDFSigner(string input, string output, Cert cert, MetaData md)
        {
            this.inputPDF = input;
            this.outputPDF = output;
            this.myCert = cert;
            this.metadata = md;
        }

        public void Verify()
        {

        }
        public void Sign(string SigReason, string SigContact, string SigLocation, bool visible, int numberOfPages)
        {
            PdfReader reader = new PdfReader(this.inputPDF);
            //Activate MultiSignatures
            PdfStamper st = PdfStamper.CreateSignature(reader, new FileStream(this.outputPDF, FileMode.Create, FileAccess.Write), '\0', null, true);
            //To disable Multi signatures uncomment this line : every new signature will invalidate older ones !
            //PdfStamper st = PdfStamper.CreateSignature(reader, new FileStream(this.outputPDF, FileMode.Create, FileAccess.Write), '\0'); 

            st.MoreInfo = this.metadata.getMetaData();
            st.XmpMetadata = this.metadata.getStreamedMetaData();
            PdfSignatureAppearance sap = st.SignatureAppearance;

            sap.SetCrypto(this.myCert.Akp, this.myCert.Chain, null, PdfSignatureAppearance.WINCER_SIGNED);
            sap.Reason = SigReason;
            sap.Contact = SigContact;
            sap.Location = SigLocation;
            //if (visible)
            //sap.SetVisibleSignature(new iTextSharp.text.Rectangle(100, 100, 250, 150), 1, null);
            sap.SetVisibleSignature(new iTextSharp.text.Rectangle(80, 60, 250, 120), numberOfPages, null);
            //sap.SetAbsolutePosition(new iTextSharp.text.Rectangle(1000F,1000F));
            //  Document document = new Document(PageSize.A4, 188f, 88f, 5f, 10f);

            st.Close();
        }

    }

    private void ReportLoad1(string bill_date)
    {
        string headerpath = null;
        string footerpath = null;
        // string downloadname = downloadfilename;
        try
        {

            string query = "";


            ReportDocument crystalReport = new ReportDocument();

            crystalReport.Load(Server.MapPath("~/clientwise_manual_invoice.rpt"));

            string month = ""; string year = "";

            month = "" + txt_manual_date_other.Text + "";
            month = month.Substring(0, 2);

            year = "" + txt_manual_date_other.Text + "";
            year = year.Substring(3);

            DateTimeFormatInfo mfi = new DateTimeFormatInfo();
            string month_name = mfi.GetMonthName(int.Parse(month)).ToString();

            string invoice_month_name = "concat('" + month_name + "',' ' ,'" + year + "')";

            if (ddl_client_manual_other.SelectedValue == "DHFL")
            {
                query = "SELECT  distinct (client_name) as 'UNIT_ADD2' ,(`state_name`) AS 'state_name', (`invoice_no`) AS 'zone',  DATE_FORMAT( invoice_date , '%d/%m/%Y')  AS 'Expr1', (`gst_no`) AS 'type', (`sac_code`) AS 'Security_sac_code' , (amount) as 'CITY',  (manual_grand_total) AS 'grand_total', (cgst) as 'ADDRESS2', (sgst) as 'STATE',(igst) as 'client_code',PF_REG_NO,COMPANY_PAN_NO, SERVICE_TAX_REG_NO," + invoice_month_name + "  AS 'UNIT_ADD1',`COMPANY_NAME`,(SELECT `Field1`FROM `pay_zone_master` WHERE `client_code` = '" + ddl_client_manual_other.SelectedValue + "' AND `pay_zone_master`.`region` = '" + ddl_state_other.SelectedValue + "' AND `comp_code` = '" + Session["comp_code"].ToString() + "' AND `type` = 'GST') as 'ADDRESS1',if(pay_report_gst.comp_code = 'C02','Ranchi','Pune') as 'aerosol_unit' FROM `pay_report_gst` INNER JOIN `pay_company_master` ON `pay_report_gst`.`comp_code` = `pay_company_master`.`comp_code` where pay_report_gst.comp_code = '" + Session["comp_code"].ToString() + "' and type = 'manual_other' and `client_code` = '" + ddl_client_manual_other.SelectedValue + "' and `state_name` = '" + ddl_state_other.SelectedItem.Text + "' and `manual_month` = '" + txt_manual_date_other.Text + "' and manual_region = '" + ddlregion_manual_other.SelectedValue + "' and invoice_no = '" + txt_invoice_no_other.Text + "' ";
            }
            else
            {
                query = "SELECT  distinct (client_name) as 'UNIT_ADD2' ,(`state_name`) AS 'state_name', (`invoice_no`) AS 'zone',  DATE_FORMAT( invoice_date , '%d/%m/%Y')  AS 'Expr1', (`gst_no`) AS 'type', (`sac_code`) AS 'Security_sac_code' , (amount) as 'CITY',  (manual_grand_total) AS 'grand_total', (cgst) as 'ADDRESS2', (sgst) as 'STATE',(igst) as 'client_code',PF_REG_NO,COMPANY_PAN_NO, SERVICE_TAX_REG_NO," + invoice_month_name + "  AS 'UNIT_ADD1',`COMPANY_NAME`,(SELECT `Field1`FROM `pay_zone_master` WHERE `client_code` = '" + ddl_client_manual_other.SelectedValue + "' AND `pay_zone_master`.`region` = '" + ddl_state_other.SelectedValue + "' AND `comp_code` = '" + Session["comp_code"].ToString() + "' AND `type` = 'GST') as 'ADDRESS1',if(pay_report_gst.comp_code = 'C02','Ranchi','Pune') as 'aerosol_unit' FROM `pay_report_gst` INNER JOIN `pay_company_master` ON `pay_report_gst`.`comp_code` = `pay_company_master`.`comp_code` where pay_report_gst.comp_code = '" + Session["comp_code"].ToString() + "' and type = 'manual_other' and `client_code` = '" + ddl_client_manual_other.SelectedValue + "' and `state_name` = '" + ddl_state_other.SelectedItem.Text + "' and `manual_month` = '" + txt_manual_date_other.Text + "' and invoice_no = '" + txt_invoice_no_other.Text + "' ";
            }
            System.Data.DataTable dt = new System.Data.DataTable();
            MySqlCommand cmd = new MySqlCommand(query, d.con);
            MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
            d.con.Open();
            sda.Fill(dt);

            if (Session["COMP_CODE"].ToString() == "C02")
            {
                headerpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_header.png");
                footerpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_footer.png");
                crystalReport.DataDefinition.FormulaFields["headerimagepath"].Text = @"'" + headerpath + "'";
                crystalReport.DataDefinition.FormulaFields["footerimagepath"].Text = @"'" + footerpath + "'";
            }
            else
            {
                headerpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_header.png");
                footerpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer.png");
                crystalReport.DataDefinition.FormulaFields["headerimagepath"].Text = @"'" + headerpath + "'";
                crystalReport.DataDefinition.FormulaFields["footerimagepath"].Text = @"'" + footerpath + "'";
            }


            PageMargins margins;
            // Get the PageMargins structure and set the 
            // margins for the report.
            margins = crystalReport.PrintOptions.PageMargins;
            margins.bottomMargin = 0;
            margins.leftMargin = 350;
            margins.rightMargin = 0;
            margins.topMargin = 0;
            // Apply the page margins.
            crystalReport.PrintOptions.ApplyPageMargins(margins);
            crystalReport.SetDataSource(dt);
            crystalReport.Refresh();


            crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, this.Response, false, "invoice_manual_copy");
            crystalReport.Close();
            crystalReport.Clone();
            crystalReport.Dispose();
            Response.End();

        }
        catch (Exception ex) { throw ex; }
        finally
        {

            d.con.Close();

            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

    }
    protected void gv_other_invoice_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_other_invoice.UseAccessibleHeader = false;
            gv_other_invoice.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }

    protected void gv_other_invoice_RowDataBound(object sender, GridViewRowEventArgs e)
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
            DataRowView dr = (DataRowView)e.Row.DataItem;
            if (dr["final_invoice"].ToString() != "0")
            {
                //LinkButton lb1 = e.Row.FindControl("unit_name") as LinkButton;
                //lb1.Visible = false;

                LinkButton lb2 = e.Row.FindControl("lnk_remove_manual_other") as LinkButton;
                lb2.Visible = false;




            }
        }




        e.Row.Cells[0].Visible = false;
        e.Row.Cells[21].Visible = false;
    }
    protected void gv_other_invoice_manual_RowDataBound(object sender, GridViewRowEventArgs e)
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
            DataRowView dr = (DataRowView)e.Row.DataItem;
            if (dr["final_invoice"].ToString() != "0")
            {
                //LinkButton lb1 = e.Row.FindControl("unit_name") as LinkButton;
                //lb1.Visible = false;

                LinkButton lb2 = e.Row.FindControl("lnk_remove_manual_other") as LinkButton;
                lb2.Visible = false;




            }
        }




        e.Row.Cells[0].Visible = false;
        e.Row.Cells[21].Visible = false;
    }

    protected void btn_update_other_Click(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        try
        {

            if (txt_description.Text != "")
            {
                d.con.Open();
                int dispatch2 = d.operation("update pay_report_gst set  gst_no='" + txt_gst_no.Text + "',amount='" + txt_amount.Text + "',cgst='" + txt_cgst.Text + "',sgst='" + txt_sgst.Text + "',igst='" + txt_igst.Text + "',sac_code='" + txt_sac_code.Text + "',`client_name` ='" + txt_bill_party.Text + "',`invoice_category` = '" + txt_invoice_category.Text + "',gst_address ='" + txt_gst_add.Text + "',`bill_shipping_add` = '" + txt_bill_add.Text + "', gst_to_be = '" + ddl_gst_payed.SelectedValue + "' , description = '" + txt_description.Text + "' where id = '" + txt_id.Text + "' ");


                if (dispatch2 > 0)
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Update Successfully !!');", true);
                }
                else
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('record Updated UpdatedFailed. !!');", true);
                }

                text_clear();
                btn_save.Visible = true;
                btn_update.Visible = false;
                btn_clientwise_other_invoice.Visible = false;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Description !!');", true);
            }


        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
            btn_save.Visible = true;

            other_invoice_details();
            //  

            btn_save1.Visible = true;
        }

    }

    protected void btn_update_other_invoice_Click(object sender, EventArgs e)
    {
        hidtab.Value = "3";
        try
        {

            if (txt_description_other.Text != "")
            {
                d.con.Open();
                int dispatch2 = d.operation("update pay_billing_manual_invoice_history set  gst_no='" + txt_gst_no_other_invoice.Text + "',amount='" + txt_amount_other.Text + "',cgst='" + txt_cgst_other.Text + "',sgst='" + txt_sgst_other.Text + "',igst='" + txt_igst_other.Text + "',sac_code='" + txt_sac_code_other.Text + "', gst_to_be = '" + ddl_gst_payed_other.SelectedValue + "' , description = '" + txt_description_other.Text + "' where id = '" + txt_id_other.Text + "' ");


                if (dispatch2 > 0)
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Update Successfully !!');", true);
                }
                else
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('record Updated UpdatedFailed. !!');", true);
                }

                text_clear_other();
                btn_save.Visible = true;
                btn_update_invoice.Visible = false;
                btn_clientwise_other_invoice_manual.Visible = false;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Description !!');", true);
            }


        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
            btn_save.Visible = true;

            //other_invoice_details1();

            btn_save_other.Visible = true;
        }

    }
    protected void txt_amount_TextChanged1(object sender, EventArgs e)
    {

        try
        {
            d.con.Open();

            string clientwise_amount = "" + txt_amount.Text + "";
            Double amount = Convert.ToDouble(clientwise_amount);

            Double cgst = 0;
            Double sgst = 0;
            Double igst = 0;
            Double total = 0;

            string state_name = "";
            if (ddl_manual_invoice_type.SelectedValue == "0")
            {
                state_name = "" + ddl_state.SelectedValue + "";
            }
            else
                if (ddl_manual_invoice_type.SelectedValue == "1")
                {
                    state_name = "" + ddl_state_name_other.SelectedValue + "";

                }

            string company_name = "" + Session["comp_code"].ToString() + "";


            if (company_name == "C01")
            {

                if (state_name == "Maharashtra" || state_name == "Maharashtra-Mumbai")
                {
                    cgst = ((amount) * (0.09));
                    sgst = ((amount) * (0.09));

                    txt_cgst.Text = cgst.ToString();
                    txt_sgst.Text = sgst.ToString();
                    txt_igst.Text = igst.ToString();

                    total = (cgst + sgst + igst + amount);
                    txt_grand_total.Text = total.ToString();
                }
                else
                {
                    igst = ((amount) * (0.18));
                    txt_igst.Text = igst.ToString();

                    txt_cgst.Text = cgst.ToString();
                    txt_sgst.Text = sgst.ToString();

                    total = (cgst + sgst + igst + amount);
                    txt_grand_total.Text = total.ToString();
                }


            }
            else
                if (company_name == "C02")
                {

                    if (ddl_state.SelectedValue == "Jharkhand")
                    {
                        cgst = ((amount) * (0.09));
                        sgst = ((amount) * (0.09));

                        txt_cgst.Text = cgst.ToString();
                        txt_sgst.Text = sgst.ToString();
                        txt_igst.Text = igst.ToString();

                        total = (cgst + sgst + igst + amount);
                        txt_grand_total.Text = total.ToString();
                    }


                    else
                    {
                        igst = ((amount) * (0.18));
                        txt_igst.Text = igst.ToString();

                        txt_cgst.Text = cgst.ToString();
                        txt_sgst.Text = sgst.ToString();

                        total = (cgst + sgst + igst + amount);
                        txt_grand_total.Text = total.ToString();
                    }

                }



        }
        catch (Exception ex) { throw ex; }
        finally
        {

            d.con.Close();
        }



    }

    protected void txt_amount_TextChanged2(object sender, EventArgs e)
    {

        try
        {
            d.con.Open();

            string clientwise_amount = "" + txt_amount_other.Text + "";
            Double amount = Convert.ToDouble(clientwise_amount);

            Double cgst = 0;
            Double sgst = 0;
            Double igst = 0;
            Double total = 0;

            string state_name = "";
            //if (ddl_manual_invoice_type_other.SelectedValue == "0")
            //{
            state_name = "" + ddl_state_other.SelectedValue + "";
            //}
            //else
            //    if (ddl_manual_invoice_type_other.SelectedValue == "1")
            //{
            //    state_name = "" + ddl_state_name_other_invoice.SelectedValue + "";

            //}

            string company_name = "" + Session["comp_code"].ToString() + "";


            if (company_name == "C01")
            {

                if (state_name == "Maharashtra" || state_name == "Maharashtra-Mumbai")
                {
                    cgst = ((amount) * (0.09));
                    sgst = ((amount) * (0.09));

                    txt_cgst_other.Text = cgst.ToString();
                    txt_sgst_other.Text = sgst.ToString();
                    txt_igst_other.Text = igst.ToString();

                    total = (cgst + sgst + igst + amount);
                    txt_grand_total_other.Text = total.ToString();
                }
                else
                {
                    igst = ((amount) * (0.18));
                    txt_igst_other.Text = igst.ToString();

                    txt_cgst_other.Text = cgst.ToString();
                    txt_sgst_other.Text = sgst.ToString();

                    total = (cgst + sgst + igst + amount);
                    txt_grand_total_other.Text = total.ToString();
                }


            }
            else
                if (company_name == "C02")
                {

                    if (ddl_state_other.SelectedValue == "Jharkhand")
                    {
                        cgst = ((amount) * (0.09));
                        sgst = ((amount) * (0.09));

                        txt_cgst_other.Text = cgst.ToString();
                        txt_sgst_other.Text = sgst.ToString();
                        txt_igst_other.Text = igst.ToString();

                        total = (cgst + sgst + igst + amount);
                        txt_grand_total_other.Text = total.ToString();
                    }


                    else
                    {
                        igst = ((amount) * (0.18));
                        txt_igst_other.Text = igst.ToString();

                        txt_cgst_other.Text = cgst.ToString();
                        txt_sgst_other.Text = sgst.ToString();

                        total = (cgst + sgst + igst + amount);
                        txt_grand_total_other.Text = total.ToString();
                    }

                }



        }
        catch (Exception ex) { throw ex; }
        finally
        {

            d.con.Close();
        }



    }

    protected void sac_code()
    {

        try
        {

            string sac_code = d.getsinglestring("select `Security_sac_code` from pay_company_master where comp_code = '" + Session["comp_code"].ToString() + "'");

            txt_sac_code.Text = "" + sac_code + "";


        }
        catch (Exception ex) { throw ex; }
        finally { }

    }

    protected void btn_final_invoice_Click(object sender, EventArgs e)
    {
        try
        {
            string unit_code = "";

            ds_ac = 1;
            ViewState["DS_FLAG"] = "1";

            if (ddl_unit_name.SelectedValue != "ALL" && ddl_unit_name.SelectedValue != "Select")
            {
                unit_code = " and UNIT_CODE='" + ddl_unit_name.SelectedValue + "'";
            }

            string manual_inv_flag_check = d.getsinglestring("select final_invoice  from pay_report_gst WHERE  ID='" + txt_id.Text + "'");

            if (manual_inv_flag_check != "1")
            {
                string invoice_date = "" + txt_invoice_date.Text + "";

                if (invoice_date == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select Invoice Date !!');", true);
                    btn_final_invoice.Focus();
                    return;
                }

            }


            string number = null;
            MySqlCommand cmdmax = new MySqlCommand();
            string init_manual = "";

            string id = "" + txt_id.Text + "";

            string invoice_flag_check = "";
            if (ddl_manual_invoice_type.SelectedValue == "0")
            {

                if (ddl_client_manual.SelectedValue == "DHFL")
                {

                    invoice_flag_check = d.getsinglestring("select `final_invoice` from pay_report_gst where comp_code = '" + Session["comp_code"].ToString() + "' and manual_invoice_type = '" + ddl_manual_invoice_type.SelectedValue + "' and type = 'manual' and `client_code` = '" + ddl_client_manual.SelectedValue + "' and `state_name` = '" + ddl_state.SelectedValue + "' " + unit_code + " and `manual_month` = '" + txt_manual_date.Text + "' and manual_region = '" + ddlregion_manual.SelectedValue + "' ");
                }
                else
                {

                    invoice_flag_check = d.getsinglestring("select `final_invoice` from pay_report_gst where comp_code = '" + Session["comp_code"].ToString() + "' and manual_invoice_type = '" + ddl_manual_invoice_type.SelectedValue + "' and type = 'manual' and `client_code` = '" + ddl_client_manual.SelectedValue + "' and `state_name` = '" + ddl_state.SelectedValue + "' " + unit_code + " and `manual_month` = '" + txt_manual_date.Text + "' ");
                }

            }

            else if (ddl_manual_invoice_type.SelectedValue == "1")
            {
                invoice_flag_check = d.getsinglestring("select `final_invoice` from pay_report_gst where comp_code = '" + Session["comp_code"].ToString() + "' and manual_invoice_type = '" + ddl_manual_invoice_type.SelectedValue + "' and type = 'manual' and state_name = '" + ddl_state_name_other.SelectedValue + "' " + unit_code + "  and `manual_month` = '" + txt_manual_date.Text + "' ");

            }
            if (invoice_flag_check == "0")
            {

                // cmdmax = new MySqlCommand("SELECT MAX(CAST(SUBSTRING(credit_note_no, 4, length(credit_note_no)-3) AS UNSIGNED)) FROM credit_debit_note WHERE comp_code='" + Session["comp_code"].ToString() + "'", d.con);
                cmdmax = new MySqlCommand(" SELECT MAX(CAST(SUBSTRING(`invoice_no`,8, LENGTH(`invoice_no`) - 1) AS unsigned)) FROM `pay_report_gst`WHERE comp_code='" + Session["comp_code"].ToString() + "' and type ='manual'", d.con);


                init_manual = "M";

                // for month
                init_manual = init_manual + txt_manual_date.Text.Substring(0, 2);

                // for year
                init_manual = init_manual + txt_manual_date.Text.Substring(3);


                d.con.Open();
                MySqlDataReader drmax = cmdmax.ExecuteReader();



                if (drmax.Read())
                {

                    string str = drmax.GetValue(0).ToString();
                    if (str == "")
                    {
                        number = init_manual.ToString() + "0001";
                    }
                    else
                    {
                        //number = (drmax.GetValue(0).ToString()) + 1;
                        int max_empcode = int.Parse(drmax.GetValue(0).ToString()) + 1;

                        if (max_empcode < 10)
                        {
                            number = init_manual.ToString() + "000" + max_empcode;
                        }
                        else if (max_empcode >= 10 && max_empcode < 100)
                        {
                            number = init_manual.ToString() + "00" + max_empcode;
                        }
                        else if (max_empcode >= 100 && max_empcode < 1000)
                        {
                            number = init_manual.ToString() + "0" + max_empcode;
                        }
                        else if (max_empcode >= 1000 && max_empcode < 10000)
                        {
                            number = init_manual.ToString() + "0" + max_empcode;
                        }
                        else if (max_empcode == 10000)
                        {
                            number = init_manual.ToString() + "" + max_empcode;
                        }

                    }
                }



                int dispatch2 = 0;
                if (ddl_manual_invoice_type.SelectedValue == "0")
                {
                    if (ddl_client_manual.SelectedValue == "DHFL")
                    {
                        dispatch2 = d.operation("update pay_report_gst set  final_invoice = '1', invoice_no = '" + number + "' , invoice_date = str_to_date('" + txt_invoice_date.Text + "','%d/%m/%Y') where comp_code = '" + Session["comp_code"].ToString() + "' and manual_invoice_type = '" + ddl_manual_invoice_type.SelectedValue + "' and type = 'manual' and `client_code` = '" + ddl_client_manual.SelectedValue + "' and `state_name` = '" + ddl_state.SelectedValue + "' " + unit_code + " and `manual_month` = '" + txt_manual_date.Text + "' AND manual_region = '" + ddlregion_manual.SelectedValue + "'");
                    }
                    else
                    {

                        dispatch2 = d.operation("update pay_report_gst set  final_invoice = '1', invoice_no = '" + number + "' , invoice_date = str_to_date('" + txt_invoice_date.Text + "','%d/%m/%Y') where comp_code = '" + Session["comp_code"].ToString() + "' and manual_invoice_type = '" + ddl_manual_invoice_type.SelectedValue + "' and type = 'manual' and `client_code` = '" + ddl_client_manual.SelectedValue + "' and `state_name` = '" + ddl_state.SelectedValue + "' " + unit_code + " and `manual_month` = '" + txt_manual_date.Text + "'");
                    }
                }
                else
                    if (ddl_manual_invoice_type.SelectedValue == "1") // other
                    {
                        dispatch2 = d.operation("update pay_report_gst set  final_invoice = '1', invoice_no = '" + number + "' , invoice_date = str_to_date('" + txt_invoice_date.Text + "','%d/%m/%Y') where comp_code = '" + Session["comp_code"].ToString() + "' and manual_invoice_type = '" + ddl_manual_invoice_type.SelectedValue + "' and type = 'manual' and state_name = '" + ddl_state_name_other.SelectedValue + "' " + unit_code + " and `manual_month` = '" + txt_manual_date.Text + "'");

                    }


                if (dispatch2 > 0)
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Final Invoice Genrated Successfully !!');", true);
                }
                else
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Final Invoice Genrated Failed. !!');", true);
                }

            }
            else if (invoice_flag_check == "1")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Final Invoice Genrated Successfully !!');", true);

            }


            btn_update_other.Visible = false;
            btn_update.Visible = false;

            if (ddl_manual_invoice_type.SelectedValue == "0")
            {
                manual_invoice_details();

            }
            else
                if (ddl_manual_invoice_type.SelectedValue == "1")
                {
                    other_invoice_details();
                }


            string bill_date = "" + txt_invoice_date + "";

            // string id = "" + txt_id.Text + "";

            ReportLoad(bill_date);

            //    btn_final_invoice.Visible = false;

        }
        catch (Exception ex) { throw ex; }
        finally { }

    }

    protected void btn_digital_invoice_Click(object sender, EventArgs e)
    {
        try
        {
            string manual_inv_flag_check = d.getsinglestring("select final_invoice  from pay_report_gst WHERE  ID='" + txt_id.Text + "'");

            if (manual_inv_flag_check != "1")
            {
                string invoice_date = "" + txt_invoice_date.Text + "";

                if (invoice_date == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select Invoice Date !!');", true);
                    btn_final_invoice.Focus();
                    return;
                }
            }
            MySqlCommand cmdmax = new MySqlCommand();
            string id = "" + txt_id.Text + "";
            string invoice_flag_check = "";
            if (ddl_manual_invoice_type.SelectedValue == "0")
            {
                if (ddl_client_manual.SelectedValue == "DHFL")
                {
                    invoice_flag_check = d.getsinglestring("select `final_invoice` from pay_report_gst where comp_code = '" + Session["comp_code"].ToString() + "' and manual_invoice_type = '" + ddl_manual_invoice_type.SelectedValue + "' and type = 'manual' and `client_code` = '" + ddl_client_manual.SelectedValue + "' and `state_name` = '" + ddl_state.SelectedValue + "' and `manual_month` = '" + txt_manual_date.Text + "' and manual_region = '" + ddlregion_manual.SelectedValue + "' ");
                }
                else
                {
                    invoice_flag_check = d.getsinglestring("select `final_invoice` from pay_report_gst where comp_code = '" + Session["comp_code"].ToString() + "' and manual_invoice_type = '" + ddl_manual_invoice_type.SelectedValue + "' and type = 'manual' and `client_code` = '" + ddl_client_manual.SelectedValue + "' and `state_name` = '" + ddl_state.SelectedValue + "' and `manual_month` = '" + txt_manual_date.Text + "' ");
                }
            }
            else if (ddl_manual_invoice_type.SelectedValue == "1")
            {
                invoice_flag_check = d.getsinglestring("select `final_invoice` from pay_report_gst where comp_code = '" + Session["comp_code"].ToString() + "' and manual_invoice_type = '" + ddl_manual_invoice_type.SelectedValue + "' and type = 'manual' and state_name = '" + ddl_state_name_other.SelectedValue + "'  and `manual_month` = '" + txt_manual_date.Text + "' ");
            }
            if (invoice_flag_check == "0")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Final The Invoice !!');", true);
                return;
            }
            string bill_date = "" + txt_invoice_date.Text + "";
            ReportLoad_digital_sign(bill_date);
        }
        catch { }
    }

    protected void other_client_code()
    {

        try
        {

            //   d4.con.Open();

            string number = null;
            MySqlCommand cmdmax = new MySqlCommand();
            string init_manual = "";

            cmdmax = new MySqlCommand(" SELECT MAX(CAST(SUBSTRING(`client_code`,3, LENGTH(`client_code`) - 2) AS unsigned)) FROM `pay_report_gst`WHERE comp_code='" + Session["comp_code"].ToString() + "' and type ='manual' AND `manual_invoice_type` = '1' ", d4.con);


            init_manual = "OM";


            d4.con.Open();
            MySqlDataReader drmax = cmdmax.ExecuteReader();



            if (drmax.Read())
            {

                string str = drmax.GetValue(0).ToString();
                if (str == "")
                {
                    number = init_manual.ToString() + "001";
                }
                else
                {
                    //number = (drmax.GetValue(0).ToString()) + 1;
                    int max_empcode = int.Parse(drmax.GetValue(0).ToString()) + 1;

                    if (max_empcode < 10)
                    {
                        number = init_manual.ToString() + "00" + max_empcode;
                    }
                    else if (max_empcode >= 10 && max_empcode < 100)
                    {
                        number = init_manual.ToString() + "00" + max_empcode;
                    }
                    else if (max_empcode >= 100 && max_empcode < 1000)
                    {
                        number = init_manual.ToString() + "0" + max_empcode;
                    }
                    else if (max_empcode >= 1000 && max_empcode < 10000)
                    {
                        number = init_manual.ToString() + "0" + max_empcode;
                    }
                    else if (max_empcode == 10000)
                    {
                        number = init_manual.ToString() + "" + max_empcode;
                    }

                }
            }



            int dispatch2 = 0;
            //if (ddl_manual_invoice_type.SelectedValue == "0")
            //{
            //    dispatch2 = d.operation("update pay_report_gst set  final_invoice = '1', invoice_no = '" + number + "' , invoice_date = str_to_date('" + txt_invoice_date.Text + "','%d/%m/%Y') where comp_code = '" + Session["comp_code"].ToString() + "' and manual_invoice_type = '" + ddl_manual_invoice_type.SelectedValue + "' and type = 'manual' and `client_code` = '" + ddl_client_manual.SelectedValue + "' and `state_name` = '" + ddl_state.SelectedValue + "' and `manual_month` = '" + txt_manual_date.Text + "'");

            //}
            //else
            if (ddl_manual_invoice_type.SelectedValue == "1")
            {
                dispatch2 = d.operation("update pay_report_gst set   client_code = '" + number + "'  where comp_code = '" + Session["comp_code"].ToString() + "' and manual_invoice_type = '1' and type = 'manual' and state_name = '" + ddl_state_name_other.SelectedValue + "' and client_name = '" + txt_bill_party.Text + "' and `manual_month` = '" + txt_manual_date.Text + "'");

            }


            if (dispatch2 > 0)
            {

                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' other client code updated !!');", true);
            }
            else
            {

                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('other client code not updated. !!');", true);
            }

        }


        catch (Exception ex) { throw ex; }
        finally { d4.con.Close(); }



    }

    protected void other_client_code1()
    {

        try
        {

            //   d4.con.Open();

            string number = null;
            MySqlCommand cmdmax = new MySqlCommand();
            string init_manual = "";

            cmdmax = new MySqlCommand(" SELECT MAX(CAST(SUBSTRING(`client_code`,3, LENGTH(`client_code`) - 2) AS unsigned)) FROM `pay_billing_manual_invoice_history`WHERE comp_code='" + Session["comp_code"].ToString() + "' and type ='manual' AND `manual_invoice_type` = '1' ", d4.con);


            init_manual = "OM";


            d4.con.Open();
            MySqlDataReader drmax = cmdmax.ExecuteReader();



            if (drmax.Read())
            {

                string str = drmax.GetValue(0).ToString();
                if (str == "")
                {
                    number = init_manual.ToString() + "001";
                }
                else
                {
                    //number = (drmax.GetValue(0).ToString()) + 1;
                    int max_empcode = int.Parse(drmax.GetValue(0).ToString()) + 1;

                    if (max_empcode < 10)
                    {
                        number = init_manual.ToString() + "00" + max_empcode;
                    }
                    else if (max_empcode >= 10 && max_empcode < 100)
                    {
                        number = init_manual.ToString() + "00" + max_empcode;
                    }
                    else if (max_empcode >= 100 && max_empcode < 1000)
                    {
                        number = init_manual.ToString() + "0" + max_empcode;
                    }
                    else if (max_empcode >= 1000 && max_empcode < 10000)
                    {
                        number = init_manual.ToString() + "0" + max_empcode;
                    }
                    else if (max_empcode == 10000)
                    {
                        number = init_manual.ToString() + "" + max_empcode;
                    }

                }
            }



            int dispatch2 = 0;
            //if (ddl_manual_invoice_type.SelectedValue == "0")
            //{
            //    dispatch2 = d.operation("update pay_report_gst set  final_invoice = '1', invoice_no = '" + number + "' , invoice_date = str_to_date('" + txt_invoice_date.Text + "','%d/%m/%Y') where comp_code = '" + Session["comp_code"].ToString() + "' and manual_invoice_type = '" + ddl_manual_invoice_type.SelectedValue + "' and type = 'manual' and `client_code` = '" + ddl_client_manual.SelectedValue + "' and `state_name` = '" + ddl_state.SelectedValue + "' and `manual_month` = '" + txt_manual_date.Text + "'");

            //}
            //else
            if (ddl_manual_invoice_type.SelectedValue == "1")
            {
                dispatch2 = d.operation("update pay_billing_manual_invoice_history set   client_code = '" + number + "'  where comp_code = '" + Session["comp_code"].ToString() + "' and manual_invoice_type = '1' and type = 'manual' and `manual_month` = '" + txt_manual_date_other.Text + "'");

            }


            if (dispatch2 > 0)
            {

                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' other client code updated !!');", true);
            }
            else
            {

                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('other client code not updated. !!');", true);
            }

        }




        //////////

        catch (Exception ex) { throw ex; }
        finally { d4.con.Close(); }



    }
    protected void ddlregion_manual_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (ddlregion_manual.SelectedValue != "Select")
        {
            ddl_state.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = null;
            if (ddlregion_manual.SelectedValue != "ALL")
            {
                cmd_item = new MySqlDataAdapter("SELECT DISTINCT (STATE_NAME) FROM pay_unit_master WHERE comp_code = '" + Session["comp_code"] + "' AND client_code = '" + ddl_client_manual.SelectedValue + "' AND ZONE = '" + ddlregion_manual.SelectedValue + "' ORDER BY 1", d.con);
            }
            else
            {
                cmd_item = new MySqlDataAdapter("SELECT DISTINCT (STATE_NAME) FROM pay_unit_master WHERE comp_code = '" + Session["comp_code"] + "' AND client_code = '" + ddl_client_manual.SelectedValue + "' ORDER BY 1", d.con);
            }
            d.con.Open();
            try
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_state.DataSource = dt_item;
                    ddl_state.DataTextField = dt_item.Columns[0].ToString();
                    ddl_state.DataValueField = dt_item.Columns[0].ToString();
                    ddl_state.DataBind();
                }
                dt_item.Dispose();
                d.con.Close();
                ddl_state.Items.Insert(0, "Select");
                ddl_state.Items.Insert(1, "ALL");
                //ddl_unitcode.Items.Clear();
            }
            catch (Exception ex)
            {

            }
            finally
            {
                d.con.Close();
            }

        }
    }

    protected void ddlregion_manual_other_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (ddlregion_manual_other.SelectedValue != "Select")
        {
            ddl_state_other.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = null;
            if (ddlregion_manual_other.SelectedValue != "ALL")
            {
                cmd_item = new MySqlDataAdapter("SELECT DISTINCT (STATE_NAME) FROM pay_unit_master WHERE comp_code = '" + Session["comp_code"] + "' AND client_code = '" + ddl_client_manual_other.SelectedValue + "' AND ZONE = '" + ddlregion_manual_other.SelectedValue + "' ORDER BY 1", d.con);
            }
            else
            {
                cmd_item = new MySqlDataAdapter("SELECT DISTINCT (STATE_NAME) FROM pay_unit_master WHERE comp_code = '" + Session["comp_code"] + "' AND client_code = '" + ddl_client_manual_other.SelectedValue + "' ORDER BY 1", d.con);
            }
            d.con.Open();
            try
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_state_other.DataSource = dt_item;
                    ddl_state_other.DataTextField = dt_item.Columns[0].ToString();
                    ddl_state_other.DataValueField = dt_item.Columns[0].ToString();
                    ddl_state_other.DataBind();
                }
                dt_item.Dispose();
                d.con.Close();
                ddl_state_other.Items.Insert(0, "Select");
                ddl_state_other.Items.Insert(1, "ALL");
                //ddl_unitcode.Items.Clear();
            }
            catch (Exception ex)
            {

            }
            finally
            {
                d.con.Close();
            }

        }
    }

    protected void lnk_remove_credit_debit_Click(object sender, EventArgs e)
    {
        hidtab.Value = "0";
        GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
        int result = 0;
        result = d.operation("delete from credit_debit_note where `credit_note_no` = '" + grdrow.Cells[3].Text + "'");

        ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Record Deleted Succsefully !!!')", true);

        status_gv();
    }
    protected void client_name_for_history()
    {

        ddl_client_history.Items.Clear();
        System.Data.DataTable dt_item1 = new System.Data.DataTable();
        MySqlDataAdapter cmd_item1 = new MySqlDataAdapter("Select CASE WHEN  client_code  = 'BALIK HK' THEN CONCAT( client_name , ' HK') WHEN  client_code  = 'BALIC SG' THEN CONCAT( client_name , ' SG') WHEN  client_code  = 'BAG' THEN CONCAT( client_name , ' HK') WHEN  client_code  = 'BG' THEN CONCAT( client_name , ' SG') ELSE  client_name  END AS 'client_name', client_code from pay_client_master where comp_code='" + Session["comp_code"].ToString() + "' and client_active_close='0' ORDER BY client_code", d.con);
        d.con.Open();
        try
        {
            cmd_item1.Fill(dt_item1);
            if (dt_item1.Rows.Count > 0)
            {
                ddl_client_history.DataSource = dt_item1;
                ddl_client_history.DataTextField = dt_item1.Columns[0].ToString();
                ddl_client_history.DataValueField = dt_item1.Columns[1].ToString();
                ddl_client_history.DataBind();
            }
            dt_item1.Dispose();
            d.con.Close();
            ddl_client_history.Items.Insert(0, "Select");
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }

    }
    protected void btn_history_process_Click(object sender, EventArgs e)
    {
        hidtab.Value = "2";
        history_credit_note_gv();
    }
    protected void history_credit_note_gv()
    {
        MySqlCommand cmd1 = null;
        show_history_gv.Visible = false;
        cmd1 = new MySqlCommand("SELECT  case when credit_debit_note . type=1 then 'Credit' when credit_debit_note.type='2' then 'Debit' end as 'Type'  ,credit_note_no ,credit_debit_note.`client_name`,credit_debit_note . month ,credit_debit_note . year ,original_bill_no , DATE_FORMAT( bill_date , '%d/%m/%Y') AS 'bill_date',credit_debit_note . gst_no , taxable_amt ,credit_debit_note . cgst ,credit_debit_note . sgst , credit_debit_note . Igst , Total,description_cr FROM credit_debit_note   where credit_debit_note.client_name='" + ddl_client_history.SelectedItem + "' and credit_debit_note.comp_code='" + Session["COMP_CODE"].ToString() + "' and month='" + txt_history_date.Text.Substring(0, 2) + "' and year='" + txt_history_date.Text.Substring(3) + "' and type='" + ddl_type_history_credit.SelectedValue + "'  and final_invoice_flag=1 ", d1.con);
        d1.con.Open();
        try
        {
            MySqlDataReader dr1 = cmd1.ExecuteReader();
            if (dr1.HasRows)
            {

                DataTable dt = new DataTable();
                dt.Load(dr1);
                credit_history_gv.DataSource = dt;
                credit_history_gv.DataBind();
                show_history_gv.Visible = true;

            }
            else
            {
                DataTable dt = new DataTable();
                dt.Load(dr1);
                credit_history_gv.DataSource = dt;
                credit_history_gv.DataBind();
            }
            dr1.Close();
        }
        catch (Exception ex) { throw ex; }
        finally { d1.con.Close(); }

    }
    protected void btn_credit_exl_Click(object sender, EventArgs e)
    {
        try
        {
            hidtab.Value = "2";
            string sql = "";

            string status = "" + ddl_type_history_credit.SelectedValue + "";
            string invoice_list = "";
            foreach (GridViewRow gvrow in credit_history_gv.Rows)
            {
                string Invoice_no = (string)credit_history_gv.DataKeys[gvrow.RowIndex].Value;
                var checkbox = gvrow.FindControl("chk_history_invoice") as CheckBox;

                if (checkbox.Checked == true)
                {
                    invoice_list = invoice_list + "'" + Invoice_no + "',";
                }
            }
            if (invoice_list == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please Select Invoice !!!')", true);
                return;
            }
            if (invoice_list.Length > 0)
            {
                invoice_list = invoice_list.Substring(0, invoice_list.Length - 1);
            }
            else { invoice_list = "''"; }

            string[] invoice_no = invoice_list.Split(',');
            sql = "SELECT credit_debit_note . comp_code ,pay_report_gst . type ,credit_note_no ,DATE_FORMAT( credit_note_date , '%d/%m/%Y') AS 'credit_note_date',credit_debit_note.month,credit_debit_note.year,original_bill_no , DATE_FORMAT( bill_date , '%d/%m/%Y') AS 'bill_date', credit_debit_note . client_name ,credit_debit_note . gst_no ,pay_report_gst . state_name ,taxable_amt ,credit_debit_note . cgst ,credit_debit_note . sgst ,credit_debit_note . Igst , Total  from credit_debit_note INNER JOIN  pay_report_gst  ON  credit_debit_note . comp_code  =  pay_report_gst . comp_code AND  credit_debit_note . original_bill_no  =  pay_report_gst . invoice_no  where credit_debit_note.Type='" + status + "' and `original_bill_no` in(" + invoice_list + ")";

            MySqlDataAdapter adp1 = new MySqlDataAdapter(sql, d.con);
            DataSet ds = new DataSet();
            adp1.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {
                Response.Clear();
                Response.Buffer = true;
                if (ddl_type_history_credit.SelectedValue == "1")
                {
                    Response.AddHeader("content-disposition", "attachment;filename=CREDIT_NOTE_REPORT_" + ddl_client_history.SelectedItem.Text.Replace(" ", "_") + ".xls");
                }
                else if (ddl_type_history_credit.SelectedValue == "2")
                {
                    Response.AddHeader("content-disposition", "attachment;filename=DEBIT_NOTE_REPORT_" + ddl_client_history.SelectedItem.Text.Replace(" ", "_") + ".xls");
                }
                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                Repeater Repeater1 = new Repeater();
                Repeater1.DataSource = ds;
                Repeater1.HeaderTemplate = new MyTemplate2(ListItemType.Header, ds, status);
                Repeater1.ItemTemplate = new MyTemplate2(ListItemType.Item, ds, status);
                Repeater1.FooterTemplate = new MyTemplate2(ListItemType.Footer, null, status);
                Repeater1.DataBind();

                System.IO.StringWriter stringWrite = new System.IO.StringWriter();
                System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);
                Repeater1.RenderControl(htmlWrite);

                string style = @"<style> .textmode { } </style>";
                Response.Write(style);
                Response.Output.Write(stringWrite.ToString());
                Response.Flush();
                Response.End();
                d.con1.Close();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No Matching Records Found.');", true);
                return;
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            d.con1.Close();
        }

    }
    protected void btn_credit_invoice_Click(object sender, EventArgs e)
    {
        hidtab.Value = "2";
        read_the_rpt_data(3);
    }
    protected void credit_history_gv_PreRender(object sender, EventArgs e)
    {

    }
    protected void credit_history_gv_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.Cells[2].Text == "1")
            {
                //Find the TextBox control.
                CheckBox txtName = (e.Row.FindControl("chk_history_invoice") as CheckBox);
            }
        }
    }
    public class MyTemplate2 : ITemplate
    {

        ListItemType type;
        LiteralControl lc;
        DataSet ds;
        string status;
        string manual_invoice_type;
        int i = 0;
        double txt_amt = 0, cgst = 0, sgst = 0, igst = 0, Total = 0;
        static int ctr;
        public MyTemplate2(ListItemType type, DataSet ds, string status)
        {
            this.type = type;
            this.ds = ds;
            this.status = status;
            ctr = 0;
        }
        public void InstantiateIn(Control container)
        {

            switch (type)
            {
                case ListItemType.Header:
                    if (status == "1")
                    {
                        lc = new LiteralControl("<table border=1><th bgcolor=yellow colspan=16 align=center>" + ds.Tables[0].Rows[ctr]["client_name"] + "</th><table border=1><th bgcolor=yellow colspan=16 align=center> CREDIT NOTE </th><tr><th>SR. NO.</th><th>BILLING TYPE</th><th>CREDIT NOTE NO</th><th>CREDIT NOTE DATE</th><th>CREDIT NOTE MONTH</th><th>CREDIT NOTE YEAR</th><th>ORIGINAL BILL NO</th><th>ORIGINAL BILL DATE</th><th>CLIENT NAME</th><th>GST NO</th><th>STATE NAME</th><th>TAXABLE AMOUNT</th><th>CGST 9%</th><th>SGST 9%</th><th>IGST 18%</th><th>TOTAL</th></tr>");
                    }
                    else
                    {
                        lc = new LiteralControl("<table border=1><th bgcolor=yellow colspan=16 align=center>" + ds.Tables[0].Rows[ctr]["client_name"] + "</th><table border=1><th bgcolor=yellow colspan=16 align=center> DEBIT NOTE </th><tr><th>SR. NO.</th><th>BILLING TYPE</th><th>DEBIT NOTE NO</th><th>DEBIT NOTE DATE</th><th>DEBIT NOTE YEAR</th><th>DEBIT NOTE YEAR</th><th>ORIGINAL BILL NO</th><th>ORIGINAL BILL DATE</th><th>CLIENT NAME</th><th>GST NO</th><th>STATE NAME</th><th>TAXABLE AMOUNT</th><th>CGST 9%</th><th>SGST 9%</th><th>IGST 18%</th><th>TOTAL</th></tr>");
                    }
                    break;
                case ListItemType.Item:
                    lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["type"] + "</td><td>" + ds.Tables[0].Rows[ctr]["credit_note_no"] + "</td><td>'" + ds.Tables[0].Rows[ctr]["credit_note_date"] + "</td><td>'" + ds.Tables[0].Rows[ctr]["month"] + "</td><td>" + ds.Tables[0].Rows[ctr]["year"] + "</td><td>'" + ds.Tables[0].Rows[ctr]["original_bill_no"] + "</td><td>" + ds.Tables[0].Rows[ctr]["bill_date"] + "</td><td>" + ds.Tables[0].Rows[ctr]["client_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["gst_no"] + "</td><td>" + ds.Tables[0].Rows[ctr]["state_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["taxable_amt"] + "</td><td>" + ds.Tables[0].Rows[ctr]["cgst"] + "</td><td>" + ds.Tables[0].Rows[ctr]["sgst"] + "</td><td>" + ds.Tables[0].Rows[ctr]["igst"] + "</td><td>" + ds.Tables[0].Rows[ctr]["Total"] + "</td></tr>");

                    txt_amt = txt_amt + double.Parse(ds.Tables[0].Rows[ctr]["taxable_amt"].ToString());
                    cgst = cgst + double.Parse(ds.Tables[0].Rows[ctr]["cgst"].ToString());
                    sgst = sgst + double.Parse(ds.Tables[0].Rows[ctr]["sgst"].ToString());
                    igst = igst + double.Parse(ds.Tables[0].Rows[ctr]["igst"].ToString());
                    Total = Total + double.Parse(ds.Tables[0].Rows[ctr]["Total"].ToString());
                    if (ds.Tables[0].Rows.Count == ctr + 1)
                    {
                        lc.Text = lc.Text + "<tr><b><td align=center colspan = 11>Total</td></b><td>" + Math.Round((txt_amt), 2) + "</td><td>" + Math.Round((cgst), 2) + "</td><td>" + Math.Round((sgst), 2) + "</td><td>" + Math.Round((igst), 2) + "</td><td>" + Math.Round((Total), 2) + "</td></tr>";
                    }
                    ctr++;
                    break;
                case ListItemType.Footer:
                    lc = new LiteralControl("</table>");
                    ctr = 0;
                    break;
            }
            container.Controls.Add(lc);
        }
    }
    protected void billing_type1()
    {
        d.con.Close();
        ddl_billing_type.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("select distinct billing_id,billing_name from pay_client_billing_details  where pay_client_billing_details.comp_code='" + Session["comp_code"].ToString() + "'", d.con);
        d.con.Open();
        try
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_billing_type.DataSource = dt_item;

                ddl_billing_type.DataValueField = dt_item.Columns[0].ToString();
                ddl_billing_type.DataTextField = dt_item.Columns[1].ToString();
                ddl_billing_type.DataBind();
            }
            dt_item.Dispose();
            d.con.Close();
            ddl_billing_type.Items.Insert(0, "Select");

        }
        catch { }

    }

    protected void bill_type_values(string bill_type)
    {
        string value = "";
        if (bill_type == "Manpower Billing")
        {
            value = "1";
        }

        if (bill_type == "Material Billing")
        {
            value = "2";
        }
        else if (bill_type == "")
        { }
        if (bill_type == "Conveyance Billing")
        {
            value = "3";
        }
        else if (bill_type == "")
        { }
        if (bill_type == "Deep Clean Billing")
        {
            value = "4";
        }
        else if (bill_type == "")
        { }
        if (bill_type == "Machine Rental")
        {
            value = "7";
        }
        else if (bill_type == "")
        { }
        if (bill_type == "R And M Service")
        {
            value = "8";
        }
        else if (bill_type == "")
        { }
        if (bill_type == "Administrative Expenses")
        {
            value = "9";
        }
        else if (bill_type == "")
        { }
        if (bill_type == "OT Billing")
        {
            value = "10";
        }
        else if (bill_type == "")
        { }
        if (bill_type == "Shiftwise Billing")
        {
            value = "11";
        }
        else if (bill_type == "")
        { }
        if (bill_type == "Office Rent Billing")
        {
            value = "13";
        }
    }


    protected void btn_manual_invoicefile_Click(object sender, EventArgs e)
    {
        GridViewRow growd2 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = growd2.Cells[0].Text;
        string original_photo = d.getsinglestring("select manual_invoicefile from pay_report_gst where id='" + id + "'");
        downloadfile2(original_photo);
    }




    protected void ddl_bill_type_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "3";

        if (ddl_bill_type.SelectedValue == "credit")
        {
            div_credit.Visible = true;
        }
        else
        {
            div_credit.Visible = false;
        }
    }
}