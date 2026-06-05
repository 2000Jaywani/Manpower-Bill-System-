using System;
using System.Web.UI;
using System.Web;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Data;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Threading;
using System.Net.Mail;
using System.Collections.Generic;
using System.Globalization;
//using Microsoft.Reporting.WebForms;

public partial class finance_dept : System.Web.UI.Page
{
    DAL d = new DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            petty_cash_code();
            cash_gv_code();
            available_balance();
            //RDLC_VoucherTest("10");
        }
    }
    protected void btn_pay_Command(object sender, CommandEventArgs e)
    {
        string id = e.CommandArgument.ToString();

        foreach (GridViewRow row in gv_cash_voucher.Rows)
        {
            var checkbox = row.FindControl("chk_client") as System.Web.UI.WebControls.CheckBox;
            if (checkbox.Checked == true)
            {
                GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
                string payment_method = (grdrow.FindControl("ddl_payment_method") as System.Web.UI.WebControls.DropDownList).SelectedValue;
                string payment_date = (grdrow.FindControl("payment_date") as System.Web.UI.WebControls.TextBox).Text;


                TextBox date1 = (TextBox)grdrow.FindControl("payment_date");
                string payment_date1 = (date1.Text);

                if (payment_date1 != "00/00/0000")
                {


                    string cash_rs = d.getsinglestring("select cash_rs from pay_cash_voucher where id = " + id + " ");
                    Double balance = Convert.ToDouble(cash_rs);
                    string av_amount = "" + txt_available_balance.Text + "";
                    Double av_amount1 = Convert.ToDouble(av_amount);
                    if (av_amount1 > balance)
                    {

                        // Double add_amount = 0;
                        Double total_available_balance = 0;


                        total_available_balance = ((av_amount1) - (balance));

                        txt_available_balance.Text = total_available_balance.ToString();
                        txt_available_balance1.Text = total_available_balance.ToString();

                        string aa = d.getsinglestring("SELECT max(available_balance) FROM pay_petty_cash");

                        int res = d.operation("update pay_petty_cash set available_balance = '" + total_available_balance + "' where  available_balance ='" + aa + "'");

                        int cash_v = d.operation("Update pay_cash_voucher set status=8,payment_method='" + payment_method + "',payment_date= str_to_date('" + payment_date + "','%d/%m/%Y') where id=' " + id + " ' ");
                        if (cash_v > 0)
                        {
                            cash_gv_code();
                            petty_cash_code();
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Amount Paid Successfully... !!!');", true);
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('You Do not Have Sufficient Balance... !!!');", true);
                        return;
                    }
                    cash_gv_code();


                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Payment Date ....!!!');", true);
                    return;
                }
            }

        }
    }


    protected void available_balance()
    {
        string max_balance = d.getsinglestring("select distinct max(available_balance) FROM pay_petty_cash");
        txt_available_balance.Text = max_balance.ToString();
        txt_available_balance1.Text = max_balance.ToString();

    }


    public void cash_gv_code()
    {

        try
        {
            gv_cash_voucher.DataSource = null;
            gv_cash_voucher.DataBind();
            d.con.Open();
            MySqlDataAdapter adp_grid = new MySqlDataAdapter(" select id, case when status = '4' then 'Approved By HOD' when status ='6' then 'Approved By Authorised Signatory' when status=8 then 'Paid' end as 'status', cash_rs,receiver_name,debited_to,DATE_FORMAT(request_date, '%d/%m/%Y') AS 'request_date',narration,soft_copy_file, payment_method,DATE_FORMAT(payment_date, '%d/%m/%Y') AS 'payment_date',Rejection_Reason from pay_cash_voucher where comp_code= '" + Session["comp_code"].ToString() + "' AND status in (6,8)", d.con);
            DataSet ds = new DataSet();
            adp_grid.Fill(ds);
            gv_cash_voucher.DataSource = ds;
            gv_cash_voucher.DataBind();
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

    protected void gv_cash_voucher_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            ((LinkButton)e.Row.Cells[8].FindControl("btn_pay")).Visible = true;
            //((LinkButton)e.Row.Cells[9].FindControl("btn_reject")).Visible = true;
                ((CheckBox)e.Row.Cells[0].FindControl("chk_gv_header")).Visible = true;


        }
        catch { }
        if (e.Row.Cells[10].Text == "Paid")
        {
            try
            {
                ((LinkButton)e.Row.Cells[11].FindControl("btn_pay")).Visible = false;
            }
            catch { }
        }
        if (e.Row.Cells[10].Text == "Paid")
        {
            try
            {
                ((CheckBox)e.Row.Cells[1].FindControl("chk_client")).Visible = false;
            }
            catch { }
        }
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
            e.Row.Cells[1].Visible = false;
        }
        string imageUrl;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataRowView dr = (DataRowView)e.Row.DataItem;

            if (dr["soft_copy_file"].ToString() != "")
            {
                imageUrl = "~/cash_voucher_images/" + dr["soft_copy_file"];
                (e.Row.FindControl("soft_copy_file") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                if (dr["soft_copy_file"].ToString().ToUpper().Contains(".PDF"))
                {
                    imageUrl = "~/Images/pdf_format.jpg";
                    (e.Row.FindControl("soft_copy_file") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                }
                if (dr["soft_copy_file"].ToString().ToUpper().Contains(".ZIP"))
                {
                    imageUrl = "~/Images/winzip.png";
                    (e.Row.FindControl("soft_copy_file") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                }
            }
        }
        //e.Row.Cells[2].Visible = false;
    }
    protected void Downlaodfile(object sender, EventArgs e)
    {

        try
        {
            LinkButton lnkbtn = sender as LinkButton;
            GridViewRow gvrow = lnkbtn.NamingContainer as GridViewRow;
            GridViewRow row = lnkbtn.NamingContainer as GridViewRow;
            string FilePath = "~/cash_voucher_images/pdf_format.jpg";
            Response.ContentType = "~/cash_voucher_images";
            Response.AddHeader("Content-Disposition", "attachment;filename=\"" + FilePath + "\"");
            Response.TransmitFile(Server.MapPath(FilePath));
            Response.End();

        }
        catch { }
    }


    protected void link_soft_copy_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = grdrow1.Cells[2].Text;
        string original_photo = d.getsinglestring("select soft_copy_file from pay_cash_voucher where Id = '" + id + "'  ");
        downloadfile(original_photo);
        //showImage(object sender ,E);
    }
    protected void downloadfile(string filename)
    {
        try
        {
            string path2 = Server.MapPath("~\\cash_voucher_images\\" + filename);

            bool code = File.Exists(path2);
            if (code == true)
            {
                Response.Clear();
                Response.ContentType = "Application/pdf";
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(path2));

                Response.TransmitFile("~\\cash_voucher_images\\" + filename);
                Response.WriteFile(path2);
                HttpContext.Current.ApplicationInstance.CompleteRequest();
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
    protected void btn_print_Click(object sender, EventArgs e)
    {
        //string payment_date = "";
        //GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
        //string id = grdrow.Cells[1].Text;


        //TextBox txt_payment_date = (TextBox)grdrow.FindControl("payment_date");
        //payment_date = (txt_payment_date.Text);

        //if (payment_date=="") 
        //{


        //}


        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = grdrow1.Cells[2].Text;

        ReportLoad(id);

        //RDLC_VoucherTest(id);


    }

    //private void RDLC_VoucherTest(string id1)
    //{

        
    //        List<MySql.Data.MySqlClient.MySqlParameter> pl = new List<MySql.Data.MySqlClient.MySqlParameter>();
           
    //        DataTable Dataset = new DataTable();

    //    string login_id1 = d.getsinglestring("select cash_login_id1 from pay_cash_voucher where id = '" + id1 + "' ");
    //    string login_id2 = d.getsinglestring("select cash_login_id2 from pay_cash_voucher where id = '" + id1 + "' ");
    //    string login_name = d.getsinglestring("SELECT USER_NAME FROM pay_user_master where comp_code= '" + Session["comp_code"].ToString() + "' and login_id = '" + Session["login_id"].ToString() + "'");
    //    string login_name1 = d.getsinglestring("SELECT USER_NAME FROM pay_user_master where comp_code= '" + Session["comp_code"].ToString() + "' and login_id = '" + login_id1 + "'");
    //    string login_name2 = d.getsinglestring("SELECT USER_NAME FROM pay_user_master where comp_code= '" + Session["comp_code"].ToString() + "' and login_id = '" + login_id2 + "'");

    //    string headerpath = null;
    //    string footerpath = null;
    //    // string downloadname = downloadfilename;
    //    try
    //    {
    //        string query = "";
    //        //query = "SELECT cash_rs, receiver_name, debited_to,DATE_FORMAT(request_date, '%d/%m/%Y'), narration,DATE_FORMAT(payment_date, '%d/%m/%Y'),Payment_method, 'Approved By Authorised Signatory' as'status1' , case when status = '8' then 'Paid' end as 'status',COMPANY_NAME as 'COMPANY_NAME', reference_code as 'ADDRESS1', '" + login_name + "' as 'ADDRESS2' ,' " + login_name1 + " ' as 'CITY', ' " + login_name2 + " ' as 'STATE', accounts_approval_date as 'PF_REG_NO', hod_approval_date as 'COMPANY_PAN_NO', auth_sign_approval_date as 'COMPANY_TAN_NO' FROM  pay_cash_voucher inner join pay_company_master on pay_cash_voucher.comp_code = pay_company_master.comp_code   where pay_cash_voucher.comp_code ='C01'  and status ='8' and pay_cash_voucher.id = '" + id1 + "' ";
    //        query = "SELECT DATE_FORMAT(request_date, '%d/%m/%Y') as Request_Date,debited_to as Debited_To,receiver_name as Receiver_Name,cash_rs as Cash_Rs,reference_code as 'Reference_No',COMPANY_NAME as 'COMPANY_NAME' FROM  pay_cash_voucher inner join pay_company_master on pay_cash_voucher.comp_code = pay_company_master.comp_code   where pay_cash_voucher.comp_code ='C01'  and status ='8' and pay_cash_voucher.id = '" + id1 + "' "; 
    //        System.Data.DataTable dt = new System.Data.DataTable();
    //        MySqlCommand cmd = new MySqlCommand(query, d.con);
    //        MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
    //        d.con.Open();
    //        sda.Fill(dt);


    //        Dataset = dt;
    //        ReportViewer1.ProcessingMode = ProcessingMode.Local;
    //        string cmpName = dt.Rows[0]["COMPANY_NAME"].ToString();
    //        string ref_code = dt.Rows[0]["Reference_No"].ToString();
    //        string cash_rs = dt.Rows[0]["Cash_Rs"].ToString();
    //        string receiver_name = dt.Rows[0]["Receiver_Name"].ToString();
    //        string debited_to = dt.Rows[0]["Debited_To"].ToString();
    //        string request_date = dt.Rows[0]["Request_Date"].ToString();

    //        //  DataRow drr = data.getBranchDetail();
    //        ReportViewer1.LocalReport.EnableExternalImages = true;
    //        ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/MyReport_test.rdlc");
            
            
    //        try { ReportViewer1.LocalReport.SetParameters(new ReportParameter("COMPANY_NAME", "Company Name")); }
    //        catch { }
    //        try { ReportViewer1.LocalReport.SetParameters(new ReportParameter("ADDRESS1", cmpName)); }
    //        catch { }
    //        try { ReportViewer1.LocalReport.SetParameters(new ReportParameter("Reference_No", ref_code)); }
    //        catch { }
    //        try { ReportViewer1.LocalReport.SetParameters(new ReportParameter("Cash_Rs", cash_rs)); }
    //        catch { }
    //        try { ReportViewer1.LocalReport.SetParameters(new ReportParameter("Receiver_Name", receiver_name)); }
    //        catch { }
    //        try { ReportViewer1.LocalReport.SetParameters(new ReportParameter("Debited_To", debited_to)); }
    //        catch { }
    //        try { ReportViewer1.LocalReport.SetParameters(new ReportParameter("Request_Date", request_date)); }
    //        catch { }

    //        //try { ReportViewer1.LocalReport.SetParameters(new ReportParameter("BranchAddress", drr["branchAddress"].ToString())); }
    //        //catch { }
    //        //string img1 = string.Format(drr["BranchLogo"].ToString());
    //        //string imagePath1 = new Uri(Server.MapPath(img1)).AbsoluteUri;
    //        //try { ReportViewer1.LocalReport.SetParameters(new ReportParameter("BranchImage", imagePath1)); }
    //        //catch { }



    //        ReportDataSource datasource = new ReportDataSource("Dataset1", Dataset);
    //        ReportViewer1.LocalReport.DataSources.Clear();
    //        ReportViewer1.LocalReport.DataSources.Add(datasource);
    //        ReportViewer1.Visible = true;
    //      //  ReportViewer1.Visible = false;


    //        Warning[] warnings;
    //        string[] streamIds;
    //        string mimeType = string.Empty;
    //        string encoding = string.Empty;
    //        string extension = string.Empty;

    //        byte[] bytes = ReportViewer1.LocalReport.Render("PDF", null, out mimeType, out encoding, out extension, out streamIds, out warnings);

    //        Response.Buffer = true;
    //        Response.Clear();
    //        Response.ContentType = mimeType;
    //        Response.AddHeader("content-disposition", "attachment; filename= CashVoucer.pdf");//Response.AddHeader("content-disposition", "attachment; filename= AdvanceVoucher" + row["Bill_no_no"].ToString() + ".pdf");
    //        Response.BinaryWrite(bytes); // create the file    
    //        Response.Flush();


    //    }
    //    catch (Exception ex) {
    //        throw ex;
    //    }


    //}

    private void ReportLoad(string id1)
    {
        string login_id1 = d.getsinglestring("select cash_login_id1 from pay_cash_voucher where id = '" + id1 + "' ");
        string login_id2 = d.getsinglestring("select cash_login_id2 from pay_cash_voucher where id = '" + id1 + "' ");


        string login_name = d.getsinglestring("SELECT USER_NAME FROM pay_user_master where comp_code= '" + Session["comp_code"].ToString() + "' and login_id = '" + Session["login_id"].ToString() + "'");

        string login_name1 = d.getsinglestring("SELECT USER_NAME FROM pay_user_master where comp_code= '" + Session["comp_code"].ToString() + "' and login_id = '" + login_id1 + "'");

        string login_name2 = d.getsinglestring("SELECT USER_NAME FROM pay_user_master where comp_code= '" + Session["comp_code"].ToString() + "' and login_id = '" + login_id2 + "'");

        string headerpath = null;
        string footerpath = null;
        // string downloadname = downloadfilename;
        try
        {

           
            
            string query = "";

            // string id = "";
            ReportDocument crystalReport = new ReportDocument();


            crystalReport.Load(Server.MapPath("~/cash_voucher_invoice.rpt"));

            
                ///string id = gv_cash_voucher.Rows[row.RowIndex].Cells[1].Text;
                query = "SELECT cash_rs as ZONE, receiver_name as UNIT_NAME, debited_to as STATE_NAME,DATE_FORMAT(request_date, '%d/%m/%Y')  as start_end_date, narration as other,DATE_FORMAT(payment_date, '%d/%m/%Y')  as month,Payment_method as type, 'Approved By Authorised Signatory' as'status1' , case when status = '8' then 'Paid' end as 'status',COMPANY_NAME as 'COMPANY_NAME', reference_code as 'ADDRESS1', '" + login_name + "' as 'ADDRESS2' ,' " + login_name1 + " ' as 'CITY', ' " + login_name2 + " ' as 'STATE', accounts_approval_date as 'PF_REG_NO', hod_approval_date as 'COMPANY_PAN_NO', auth_sign_approval_date as 'COMPANY_TAN_NO' FROM  pay_cash_voucher inner join pay_company_master on pay_cash_voucher.comp_code = pay_company_master.comp_code   where pay_cash_voucher.comp_code ='C01'  and status ='8' and pay_cash_voucher.id = '" + id1 + "' ";
            

            //  }
            //  query = "SELECT (`state_name`) AS 'state_name' FROM `pay_report_gst` where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_manual.SelectedValue + "' and invoice_no = '" + txt_invoice_no.Text + "'";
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


            crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, this.Response, false, "cash_voucher_invoice");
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
    protected void btn_print_Click1(object sender, EventArgs e)
    {


    }
    protected void gv_cash_voucher_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_cash_voucher.UseAccessibleHeader = false;
            gv_cash_voucher.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }//vinod dont apply catch
    }


    protected void btn_submit_Click(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        string cash_added_by = txt_cash_added_by.Text;
        float add_amount = 0;

        if (txt_add_amount.Text != "")
        {
            add_amount = Convert.ToSingle(txt_add_amount.Text);
        }

        if (add_amount > 0)
        {

            try
            {
                d.operation("insert into pay_petty_cash (comp_code,client_code,add_amount,available_balance,cash_added_by,cash_added_date)values('" + Session["comp_code"].ToString() + "','" + Session["client_code"].ToString() + "','" + txt_add_amount.Text + "','" + txt_available_balance.Text + "','" + txt_cash_added_by.Text + "', str_to_date('" + txt_cash_added_date.Text + "','%d/%m/%Y'))");
                txt_cash_added_by.Text = "";
                txt_add_amount.Text = "0";
                petty_cash_code();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Saved Successfully !!!')", true);

            }
            catch
            { }

        }

    }

    public void petty_cash_code()
    {

        try
        {
            gv_petty_cash.DataSource = null;
            gv_petty_cash.DataBind();
            d.con.Open();
            //MySqlDataAdapter adp_grid = new MySqlDataAdapter(" select id, case when status = '0' then 'Waiting For Approval' when status = '1' then 'Self Approved' when status ='2' then 'Approved By HOD' when status ='3' then 'Approved By Authorised Signatory' when status ='4' then 'Paid' when status ='4' then 'Paid' when status ='5' then 'Rejected By HOD' when status='6' then 'Rejected By Authorised Signatory' end as 'status', cash_rs,receiver_name,debited_to,DATE_FORMAT(request_date, '%d/%m/%Y') AS 'request_date',narration,soft_copy_file,Rejection_Reason,status from pay_cash_voucher where comp_code= '" + Session["comp_code"].ToString() + "'" AND status in "(0,1,2,3,4,5,6)", d.con);
            MySqlDataAdapter adp_grid = new MySqlDataAdapter("select id,add_amount,available_balance,cash_added_by,DATE_FORMAT(cash_added_date, '%d/%m/%Y') AS 'cash_added_date' from pay_petty_cash where comp_code= '" + Session["comp_code"].ToString() + "'", d.con);

            DataSet ds = new DataSet();
            adp_grid.Fill(ds);
            gv_petty_cash.DataSource = ds;
            gv_petty_cash.DataBind();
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
    protected void gv_petty_cash_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
        }

        // e.Row.Cells[1].Visible = false;
    }
    protected void gv_petty_cash_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_petty_cash.UseAccessibleHeader = false;
            gv_petty_cash.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }//vinod dont apply catch
    }
    protected void btnclose_Click(object sender, EventArgs e)
    {
        Response.Redirect("Home.aspx");
        try
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
        }
        catch { }
    }

    protected void txt_add_amount_TextChanged(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        double available_balance = 0;

        string add_amount = "" + txt_add_amount.Text + "";
        Double amount = Convert.ToDouble(add_amount);
         try
         {
             if (txt_available_balance1.Text!="")
             {
                 available_balance = Convert.ToSingle(txt_available_balance1.Text);
             }
             else
	        {
        available_balance = 0;
	        }
         }
         catch   {}


        Double balance = Convert.ToDouble(available_balance);

        // Double add_amount = 0;
        Double total_available_balance = 0;


        total_available_balance = ((amount) + (balance));

        txt_available_balance1.Text = total_available_balance.ToString();
        txt_available_balance.Text = total_available_balance.ToString();

    }

    //protected void btn_tally_report_Click3(object sender, EventArgs e)
    //{
    //    hidtab.Value = "3";
    //    try
    //    {
    //        string where = "";
    //        string query = "";

    //        query = "SELECT cash_rs,receiver_name, debited_to, date_format(request_date,'%d/%m/%Y') as 'request_date',narration,payment_method,date_format(payment_date,'%d/%m/%Y') as 'payment_date',case when status = '0' then 'Waiting For Approval' when status = '1' then 'Record Approved Successfully' when status ='2' then 'Approved By Accounts_Department' when status ='3' then 'Rejected By Account_Department' when status ='4' then 'Approved By HOD'  when status ='5' then 'Rejected By HOD' when status ='6' then 'Approved By Authorised Signatory' when status=7 then 'Rejected By Authorised Signatory' when status=8 then 'Paid' end as 'status' FROM pay_cash_voucher where status in(6,8) ";
    //        MySqlDataAdapter dscmd = new MySqlDataAdapter(query, d.con);
    //        DataSet ds = new DataSet();
    //        dscmd.Fill(ds);
    //        if (ds.Tables[0].Rows.Count > 0)
    //        {
    //            Response.Clear();
    //            Response.Buffer = true;

    //            Response.AddHeader("content-disposition", "attachment;filename=Final_Report" + ".xls");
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
    protected void btn_tally_report_Click(object sender, EventArgs e)
    {

        //counter = 1;
        //if (ddl_report_type.SelectedValue == "ALL")
        //{
        //    all_gst_report("ALL", 1);
        //}
        //else if (ddl_report_type.SelectedValue == "1")
        //{
        //    all_gst_report("PAID",1);
        //}
        //else if (ddl_report_type.SelectedValue == "2")
        //{
        //    all_gst_report("UNPAID",1);
        //}
        //else if (ddl_report_type.SelectedValue == "3")
        //{
        //    all_gst_report("REJECT",1);
        //}

        hidtab.Value = "3";
        try
        {
            string where = "";
            string query = "";


            if (ddl_report_type.SelectedValue == "1")
            {
                query = "SELECT cash_rs,receiver_name, debited_to, date_format(request_date,'%d/%m/%Y') as 'request_date',narration,payment_method,date_format(payment_date,'%d/%m/%Y') as 'payment_date',case when status = '0' then 'Waiting For Approval' when status = '1' then 'Record Approved Successfully' when status ='2' then 'Approved By Accounts_Department' when status ='3' then 'Rejected By Account_Department' when status ='4' then 'Approved By HOD'  when status ='5' then 'Rejected By HOD' when status ='6' then 'Approved By Authorised Signatory' when status=7 then 'Rejected By Authorised Signatory' when status=8 then 'Paid' end as 'status' FROM pay_cash_voucher where status = '8' ";

            }
            else
                if (ddl_report_type.SelectedValue == "2")
                {
                    query = "SELECT cash_rs,receiver_name, debited_to, date_format(request_date,'%d/%m/%Y') as 'request_date',narration,payment_method,date_format(payment_date,'%d/%m/%Y') as 'payment_date',case when status = '0' then 'Waiting For Approval' when status = '1' then 'Record Approved Successfully' when status ='2' then 'Approved By Accounts_Department' when status ='3' then 'Rejected By Account_Department' when status ='4' then 'Approved By HOD'  when status ='5' then 'Rejected By HOD' when status ='6' then 'Approved By Authorised Signatory' when status=7 then 'Rejected By Authorised Signatory' when status=8 then 'Paid' end as 'status' FROM pay_cash_voucher where status = '6' ";

                }
                else
                {
                    query = "SELECT cash_rs,receiver_name, debited_to, date_format(request_date,'%d/%m/%Y') as 'request_date',narration,payment_method,date_format(payment_date,'%d/%m/%Y') as 'payment_date',case when status = '0' then 'Waiting For Approval' when status = '1' then 'Record Approved Successfully' when status ='2' then 'Approved By Accounts_Department' when status ='3' then 'Rejected By Account_Department' when status ='4' then 'Approved By HOD'  when status ='5' then 'Rejected By HOD' when status ='6' then 'Approved By Authorised Signatory' when status=7 then 'Rejected By Authorised Signatory' when status=8 then 'Paid' end as 'status' FROM pay_cash_voucher where status in(6,8) ";

                }
            MySqlDataAdapter dscmd = new MySqlDataAdapter(query, d.con);
            DataSet ds = new DataSet();
            dscmd.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                Response.Clear();
                Response.Buffer = true;

                Response.AddHeader("content-disposition", "attachment;filename=Report" + ".xls");
                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                Repeater Repeater1 = new Repeater();
                Repeater1.DataSource = ds;
                Repeater1.HeaderTemplate = new MyTemplate02(ListItemType.Header, ds);
                Repeater1.ItemTemplate = new MyTemplate02(ListItemType.Item, ds);
                Repeater1.FooterTemplate = new MyTemplate02(ListItemType.Footer, null);
                Repeater1.DataBind();

                System.IO.StringWriter stringWrite = new System.IO.StringWriter();
                System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);
                Repeater1.RenderControl(htmlWrite);

                string style = @"<style> .textmode { } </style>";
                Response.Write(style);
                Response.Output.Write(stringWrite.ToString());
                Response.Flush();
                Response.End();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Report is only for R&M');", true);
            }
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }
        public class MyTemplate02 : ITemplate
    {
        ListItemType type;
        LiteralControl lc;
        DataSet ds;
        static int ctr;
        string type1;

        public MyTemplate02(ListItemType type, DataSet ds)
        {
            this.type = type;
            this.ds = ds;
            ctr = 0;


        }

        public void InstantiateIn(Control container)
        {


            switch (type)
            {
                case ListItemType.Header:

                    //client
                    //lc = new LiteralControl("<table border=1><tr ></tr><tr><th>SR NO.</th><td>Journel</td><th bgcolor=DeepSkyBlue>DATE</th><th bgcolor=DeepSkyBlue>STANDARD NARRATION</th><th bgcolor=IndianRed>Receiver Name </th><th bgcolor=IndianRed>AMOUNT-1</th><th bgcolor=DeepSkyBlue>REFERANCE DUE DAYS</th><th bgcolor=IndianRed>LEDGER NAME DR/CR-2</th><th bgcolor=IndianRed>AMOUNT-2</th><th bgcolor=DeepSkyBlue>STOCK ITEM NAME</th><th bgcolor=SkyBlue>STOCK ITEM QTY</th><th bgcolor=DeepSkyBlue>STOCK ITEM RATE</th><th bgcolor=DeepSkyBlue>STOCK ITEM TOTAL AMT</th><th bgcolor=IndianRed>LEDGER NAME DR/CR-3</th><th bgcolor=IndianRed>AMOUNT-3</th><th bgcolor=LightCoral>LEDGER NAME  CR/CR-4</th><th bgcolor=LightCoral>AMOUNT-4</th><th bgcolor=IndianRed>LEDGER NAME  CR/CR-5</th><th bgcolor=IndianRed>AMOUNT-5</th><th bgcolor=LightCoral>LEDGER NAME  CR/CR-6</th><th bgcolor=LightCoral>AMOUNT-6</th><th bgcolor=IndianRed>LEDGER NAME  CR/CR-7</th><th bgcolor=IndianRed>AMOUNT-7</th><th bgcolor=LightCoral>LEDGER NAME  CR/CR-8</th><th bgcolor=LightCoral>AMOUNT-8</th><th bgcolor=IndianRed>LEDGER NAME  CR/CR-9</th><th bgcolor=IndianRed>AMOUNT-9</th><th bgcolor=LightCoral>LEDGER NAME  CR/CR-10</th><th bgcolor=LightCoral>AMOUNT-10</th></tr> ");
                    lc = new LiteralControl("<table border=1><tr ></tr><tr><th>SR NO.</th><th bgcolor=LightBlue>Request Date</th><th bgcolor=LightBlue>VOUCHER TYPE</th><th bgcolor=IndianRed>Narration</th><th bgcolor=LightBlue>VOUCHER NO</th><th bgcolor=DeepSkyBlue>Receiver Name</th><th bgcolor=LightBlue>Amount</th><th bgcolor=DeepSkyBlue>REFERANCE NUMBER</th><th bgcolor=DeepSkyBlue>REFERANCE Due Date</th><th bgcolor=DeepSkyBlue>Debited To</th><th bgcolor=IndianRed>Payment Method</th><th bgcolor=DeepSkyBlue>Payment Date</th><th bgcolor=DeepSkyBlue>status</th><th bgcolor=IndianRed>LEDGER NAME DR/CR-2</th><th bgcolor=IndianRed>Amount2</th><th bgcolor=DeepSkyBlue>STOCK ITEM NAME</th><th bgcolor=SkyBlue>STOCK ITEM QTY</th><th bgcolor=DeepSkyBlue>STOCK ITEM RATE</th><th bgcolor=DeepSkyBlue>STOCK ITEM TOTAL AMT</th><th bgcolor=IndianRed>LEDGER NAME DR/CR-3</th><th bgcolor=IndianRed>AMOUNT-3</th><th bgcolor=LightCoral>LEDGER NAME  CR/CR-4</th><th bgcolor=LightCoral>AMOUNT-4</th></tr> ");
                    break;
                case ListItemType.Item:
                    DateTimeFormatInfo mfi = new DateTimeFormatInfo();

                    lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["request_date"] + "</td><td>Journel</td><td>" + ds.Tables[0].Rows[ctr]["narration"] + "</td><td></td><td>" + ds.Tables[0].Rows[ctr]["receiver_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["cash_rs"] + "</td><td></td><td></td><td>" + ds.Tables[0].Rows[ctr]["debited_to"] + "</td><td>" + ds.Tables[0].Rows[ctr]["payment_method"] + "</td><td>" + ds.Tables[0].Rows[ctr]["payment_date"] + "</td><td>" + ds.Tables[0].Rows[ctr]["status"] + "</td><td></td><td></td><td></td><td></td><td></td><td></td><td>CGST<td></td><td>SGST</td><td>0</td></tr>");                    // lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>'" + ds.Tables[0].Rows[ctr]["request_date"] + "</td><td>" + ds.Tables[0].Rows[ctr][""] + "</td><td>" + ds.Tables[0].Rows[ctr]["gst_no"] + "</td><td>" + ds.Tables[0].Rows[ctr]["party_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["amount"] + "</td><td>'" + ds.Tables[0].Rows[ctr]["vendor_invoice_no"] + "</td><td></td><td>R&M Expenses_Reimbersment</td><td>-" + ds.Tables[0].Rows[ctr]["gross_amount"] + "</td><td></td><td></td><td></td><td></td><td>CGST</td><td>" + ds.Tables[0].Rows[ctr]["vendor_cgst"] + "</td><td>SGST</td><td>" + ds.Tables[0].Rows[ctr]["vendor_sgst"] + "</td><td>IGST</td><td>" + ds.Tables[0].Rows[ctr]["vendor_igst"] + "</td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td></tr>");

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
    



    protected void all_gst_report(string type, int counter)
    {


    }


    public LinkButton sender { get; set; }
}
