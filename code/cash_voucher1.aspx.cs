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


public partial class cash_voucher1 : System.Web.UI.Page
{

    DAL d = new DAL();
    DAL d2 = new DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string username = User.Identity.Name.ToString();


            btn_update.Visible = false;
            cash_gv_code();

        }
    }

    protected void btn_Save_Click(object sender, EventArgs e)
    {

        string fileExt = System.IO.Path.GetExtension(soft_copy_file.FileName);
        string fname = null;

        string abc = txt_cash_voucher_date.Text.Replace("/", "_");

        if (fileExt.ToUpper() == ".JPG" || fileExt.ToUpper() == ".PNG" || fileExt.ToUpper() == ".PDF" || fileExt.ToUpper() == ".JPEG" || fileExt.ToUpper() == ".ZIP")
        {

            string fileName = Path.GetFileName(soft_copy_file.PostedFile.FileName);
            soft_copy_file.PostedFile.SaveAs(Server.MapPath("~/cash_voucher_images/") + fileName);
            fname = ddl_debt.SelectedItem + "_" + txt_narration.Text + "_" + abc + fileExt;
            File.Copy(Server.MapPath("~/cash_voucher_images/") + fileName, Server.MapPath("~/cash_voucher_images/") + fname, true);
            File.Delete(Server.MapPath("~/cash_voucher_images/") + fileName);

        }
        d.con1.Open();
        string reference_code = "";
        string code_series = d.getsinglestring("select `EMP_SERIES_INIT` from pay_company_master where comp_code='" + Session["COMP_CODE"].ToString() + "'");
        //MySqlCommand cmdmax = new MySqlCommand("SELECT MAX(CAST(SUBSTRING(LOGIN_ID,5) AS UNSIGNED))+1 FROM  pay_user_master WHERE comp_code='" + Session["COMP_CODE"].ToString() + "' AND  (client_zone is not null AND zone_region is null)", d.con1);
        MySqlCommand cmdmax = new MySqlCommand("SELECT MAX(CAST(SUBSTRING(reference_code,8,9) AS unsigned)) + 1 FROM  pay_cash_voucher WHERE comp_code='" + Session["COMP_CODE"].ToString() + "'", d.con1);
        MySqlDataReader drmax = cmdmax.ExecuteReader();
        if (drmax.Read())
        {
            string str = drmax.GetValue(0).ToString();
            if (str == "")
            {
                reference_code = code_series + "CASHV00001";
            }
            else
            {
                int max_referencecode = int.Parse(drmax.GetValue(0).ToString());
                if (max_referencecode < 10)
                {
                    reference_code = code_series + "CASHV0000" + max_referencecode;
                }
                else if (max_referencecode > 9 && max_referencecode < 100)
                {
                    reference_code = code_series + "CASHV000" + max_referencecode;
                }
                else if (max_referencecode > 99 && max_referencecode < 1000)
                {
                    reference_code = code_series + "CASHV00" + max_referencecode;
                }
                else if (max_referencecode > 999 && max_referencecode < 10000)
                {
                    reference_code = code_series + "CASHV0" + max_referencecode;
                }
                else if (max_referencecode > 9999 && max_referencecode < 100000)
                {
                    reference_code = code_series + "CASHV0" + max_referencecode;
                }
            }
            //return zone_code;
        }

        if (reference_code != "")
        {
            int cash_v = d.operation("insert into pay_cash_voucher (emp_code,comp_code,client_code,cash_rs,receiver_name,debited_to,request_date,narration,soft_copy_file, status,cash_login_id,reference_code)values('" + Session["emp_code"].ToString() + "','" + Session["comp_code"].ToString() + "','" + Session["client_code"].ToString() + "','" + txtRs.Text + "','" + txt_receiver_name.Text + "','" + ddl_debt.SelectedValue + "', str_to_date('" + txt_cash_voucher_date.Text + "','%d/%m/%Y'),'" + txt_narration.Text + "','" + fname + "',0, '" + Session["LOGIN_ID"].ToString() + "','" + reference_code + "' )");

            if (cash_v > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Record  Added Successfully... !!!');", true);
            }
        }

        cash_gv_code();

        //else
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Please Upload PNG,PDF,JPEG,ZIP File... !!!');", true);

        //}

        text_clear();
        //Response.Redirect("cash_voucher1.aspx");

    }
    public void cash_gv_code()
    {

        try
        {
            gv_cash_voucher.DataSource = null;
            gv_cash_voucher.DataBind();
            d.con.Open();
            //MySqlDataAdapter adp_grid = new MySqlDataAdapter(" select id, case when status = '0' then 'Waiting For Approval' when status = '1' then 'Self Approved' when status ='2' then 'Approved By HOD' when status ='3' then 'Approved By Authorised Signatory' when status ='4' then 'Paid' when status ='4' then 'Paid' when status ='5' then 'Rejected By HOD' when status='6' then 'Rejected By Authorised Signatory' end as 'status', cash_rs,receiver_name,debited_to,DATE_FORMAT(request_date, '%d/%m/%Y') AS 'request_date',narration,soft_copy_file,Rejection_Reason,status from pay_cash_voucher where comp_code= '" + Session["comp_code"].ToString() + "'" AND status in "(0,1,2,3,4,5,6)", d.con);
            MySqlDataAdapter adp_grid = new MySqlDataAdapter("select id, case when status = '0' then 'Waiting For Approval' when status = '1' then 'Record Approved Successfully' when status ='2' then 'Approved By Accounts' when status ='3' then 'Rejected By Accounts' when status ='4' then 'Approved By HOD'  when status ='5' then 'Rejected By HOD' when status ='6' then 'Approved By Authorised Signatory' when status=7 then 'Rejected By Authorised Signatory' when status=8 then 'Paid' end as 'status', cash_rs,receiver_name,debited_to,DATE_FORMAT(request_date, '%d/%m/%Y') AS 'request_date',narration,soft_copy_file, Rejection_Reason ,status from pay_cash_voucher where comp_code= '" + Session["comp_code"].ToString() + "' and cash_login_id = '" + Session["LOGIN_ID"].ToString() + "'  AND status in (0,1,2,3,4,5,6,7,8)", d.con);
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
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            CheckBox chkbox = (CheckBox)e.Row.FindControl("chk_client");
            if (e.Row.Cells[9].Text == "Waiting For Approval")
            {
                chkbox.Enabled = true;
            }
            else
            {
                chkbox.Enabled = false;
            }
        }
        try
        {
            ((LinkButton)e.Row.Cells[12].FindControl("btn_edit")).Visible = false;
            ((LinkButton)e.Row.Cells[0].FindControl("btn_delete")).Visible = false;
            // ((CheckBox)e.Row.Cells[1].FindControl("chk_gv_header")).Visible = false;
        }
        catch { }
        if (e.Row.Cells[9].Text == "Rejected By HOD")
        {
            try
            {
                ((LinkButton)e.Row.Cells[12].FindControl("btn_edit")).Visible = true;
            }
            catch { }
        }
        if (e.Row.Cells[9].Text == "Rejected By Authorised Signatory")
        {
            try
            {
                ((LinkButton)e.Row.Cells[12].FindControl("btn_edit")).Visible = true;
            }
            catch { }
        }
        if (e.Row.Cells[9].Text == "Rejected By Accounts")
        {
            try
            {
                ((LinkButton)e.Row.Cells[12].FindControl("btn_edit")).Visible = true;
            }
            catch { }
        }
        if (e.Row.Cells[9].Text == "Waiting For Approval")
        {
            try
            {
                ((LinkButton)e.Row.Cells[0].FindControl("btn_delete")).Visible = true;
            }
            catch { }
        }
        if (e.Row.Cells[9].Text == "Approved By HOD")
        {
            try
            {
                ((CheckBox)e.Row.Cells[1].FindControl("chk_client")).Visible = true;
            }
            catch { }
        }
        if (e.Row.Cells[9].Text == "Approved By Authorised Signatory")
        {
            try
            {
                ((CheckBox)e.Row.Cells[1].FindControl("chk_client")).Visible = true;
            }
            catch { }
        }
        if (e.Row.Cells[9].Text == "Approved By Accounts")
        {
            try
            {
                ((CheckBox)e.Row.Cells[1].FindControl("chk_client")).Visible = true;
            }
            catch { }
        }
        if (e.Row.Cells[9].Text == "Rejected By HOD")
        {
            try
            {
                ((CheckBox)e.Row.Cells[1].FindControl("chk_client")).Visible = true;
            }
            catch { }
        }
        if (e.Row.Cells[9].Text == "Rejected By Accounts")
        {
            try
            {
                ((CheckBox)e.Row.Cells[1].FindControl("chk_client")).Visible = true;
            }
            catch { }
        }
        if (e.Row.Cells[9].Text == "Rejected By Authorised Signatory")
        {
            try
            {
                ((CheckBox)e.Row.Cells[1].FindControl("chk_client")).Visible = true;
            }
            catch { }
        }
        if (e.Row.Cells[9].Text == "Record Approved Successfully")
        {
            try
            {
                ((CheckBox)e.Row.Cells[1].FindControl("chk_client")).Visible = true;
            }
            catch { }
        }
        if (e.Row.Cells[9].Text == "Paid")
        {
            try
            {
                ((CheckBox)e.Row.Cells[1].FindControl("chk_client")).Visible = true;
            }
            catch { }
        }

        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
            e.Row.Cells[3].Visible = false;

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
        string id = grdrow1.Cells[3].Text;
        string original_photo = d.getsinglestring("select soft_copy_file from pay_cash_voucher where Id = '" + id + "'  ");
        downloadfile(original_photo);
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
    protected void btn_approve_Click(object sender, EventArgs e)
    {




        foreach (GridViewRow row in gv_cash_voucher.Rows)
        {
            var checkbox = row.FindControl("chk_client") as System.Web.UI.WebControls.CheckBox;
            if (checkbox.Checked == true)
            {
                string id = gv_cash_voucher.Rows[row.RowIndex].Cells[3].Text;
                int cash_v = d.operation("Update pay_cash_voucher set status=1 where id='" + id + "'");
                //  ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Approved Successfully... !!!');", true);


                if (cash_v > 0)
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Record Approved Successfully ... !!!');", true);
                }
            }
            //else
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select At Least One Record ... !!!');", true);
            //}

        }
        cash_gv_code();

    }

    protected void btn_delete_Command(object sender, CommandEventArgs e)
    {
        GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = e.CommandArgument.ToString();
        int cash_v = d.operation("delete from pay_cash_voucher  where id=" + id + " ");

        if (cash_v > 0)
        {
            cash_gv_code();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Deleted Successfully... !!!');", true);
        }

        //Response.Redirect("cash_voucher1.aspx");
    }

    protected void btn_edit_Click(object sender, EventArgs e)
    {
        btn_update.Visible = true;

        GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = grdrow.Cells[3].Text;
        MySqlCommand cmd2 = new MySqlCommand("SELECT cash_rs, date_format(request_date,'%d/%m/%Y') as 'request_date',receiver_name,debited_to,narration,id from pay_cash_voucher WHERE  ID='" + id + "'", d2.con);
        d2.con.Open();
        try
        {
            MySqlDataReader dr2 = cmd2.ExecuteReader();
            if (dr2.Read())
            {

                txtRs.Text = dr2.GetValue(0).ToString();
                txt_cash_voucher_date.Text = dr2.GetValue(1).ToString();
                txt_receiver_name.Text = dr2.GetValue(2).ToString();
                //ddl_debt_SelectedIndexChanged(null, null);

                ddl_debt.SelectedValue = dr2.GetValue(3).ToString();


                txt_narration.Text = dr2.GetValue(4).ToString();
                txt_id.Text = dr2.GetValue(5).ToString();


            }

            dr2.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
        }

        catch (Exception ex) { throw ex; }
        finally
        {
            d2.con.Close();

            // final invoice btn changes 13-02-2021
            string status = d.getsinglestring("select status from pay_cash_voucher WHERE  id='" + id + " ' ");

            if (status == "0")
            {
                btn_update.Visible = true;

            }
            else if (status == "5")
            {
                btn_update.Visible = true;
            }
            else if (status == "7")
            {
                btn_update.Visible = true;
            }
            else if (status == "3")
            {
                btn_update.Visible = true;
            }

            btn_Save.Visible = false;
            btn_Save.Visible = false;
            //    btn_excel_clientwise.Visible = true;
            //panel_invoice_date.Visible = true;
            //nel_save.Visible = false;
            // btn_clientwise_other_invoice.Visible = true;
            // btn_final_invoice.Visible = true;
            cash_gv_code();
            //Response.Redirect("cash_voucher1.aspx");
        }


    }




    //protected void btn_update_other_Click(object sender, EventArgs e)
    //{
    //    try
    //    {

    //        if (txt_receiver_name.Text != "")
    //        {
    //            d.con.Open();
    //            int dispatch2 = d.operation("update pay_cash_voucher set  cash_rs='" + txtRs.Text + "', request_date = ' " + txt_cash_voucher_date + " ' , receiver_name='" + txt_receiver_name.Text + "', debited_to = '" + ddl_debt.SelectedValue + "' , narration = '" + txt_narration.Text + "',rejection_reason = '', status=0 where id='" + txt_id.Text + "'");


    //            if (dispatch2 > 0)
    //            {

    //                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Update Successfully !!');", true);
    //            }
    //            //else
    //            //{

    //            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('record Updated UpdatedFailed. !!');", true);
    //            //}

    //            text_clear();
    //            btn_Save.Visible = true;
    //            btn_update.Visible = false;
    //        }
    //        //else
    //        //{
    //        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Description !!');", true);
    //        //}

    //        cash_gv_code();
    //    }
    //    catch (Exception ex) { throw ex; }
    //    finally
    //    {
    //        d.con.Close();
    //        btn_Save.Visible = true;

    //        cash_gv_code();
    //        //  

    //        btn_Save.Visible = true;
    //    }

    //}


    protected void btn_update_Click(object sender, EventArgs e)
    {

        string fileExt = System.IO.Path.GetExtension(soft_copy_file.FileName);
        string fname = null;

        string abc = txt_cash_voucher_date.Text.Replace("/", "_");

        if (fileExt.ToUpper() == ".JPG" || fileExt.ToUpper() == ".PNG" || fileExt.ToUpper() == ".PDF" || fileExt.ToUpper() == ".JPEG" || fileExt.ToUpper() == ".ZIP")
        {

            string fileName = Path.GetFileName(soft_copy_file.PostedFile.FileName);
            soft_copy_file.PostedFile.SaveAs(Server.MapPath("~/cash_voucher_images/") + fileName);
            fname = ddl_debt.SelectedItem + "_" + txt_narration.Text + "_" + abc + fileExt;
            File.Copy(Server.MapPath("~/cash_voucher_images/") + fileName, Server.MapPath("~/cash_voucher_images/") + fname, true);
            File.Delete(Server.MapPath("~/cash_voucher_images/") + fileName);
        }
        try
        {

            //    string imageUrl;

            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    DataRowView dr = (DataRowView)e.Row.DataItem;

            //    if (dr["soft_copy_file"].ToString() != "")
            //    {
            //        imageUrl = "~/cash_voucher_images/" + dr["soft_copy_file"];
            //        (e.Row.FindControl("soft_copy_file") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
            //        if (dr["soft_copy_file"].ToString().ToUpper().Contains(".PDF"))
            //        {
            //            imageUrl = "~/cash_voucher_images/pdf_format.jpg";
            //            (e.Row.FindControl("soft_copy_file") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
            //        }
            //    }
            //}
            ////e.Row.Cells[2].Visible = false;


            //  int dispatch2 = d.operation("update pay_report_gst set  invoice_date='" + txt_invoice_date.Text + "',gst_no='" + txt_gst_no.Text + "',amount='" + txt_amount.Text.ToString() + "',cgst='" + txt_cgst.Text.ToString() + "',sgst='" + txt_sgst.Text.ToString() + "',igst='" + txt_igst.Text.ToString() + "',sac_code='" + txt_sac_code.Text.ToString() + "'  where id = " + ViewState["id"].ToString());
            if (txt_receiver_name.Text != "")
            {

                int dispatch2 = d.operation("update pay_cash_voucher set  cash_rs = ' " + txtRs.Text + "',receiver_name='" + txt_receiver_name.Text + "', debited_to = '" + ddl_debt.SelectedValue + "' , narration = '" + txt_narration.Text + "', soft_copy_file = '" + fname + " ' , status=0 where id='" + txt_id.Text + "'");

                if (dispatch2 > 0)
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Update Successfully !!');", true);
                }
                else
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('record Updated UpdatedFailed. !!');", true);
                }
                btn_Save.Visible = true;
                btn_update.Visible = false;

                cash_gv_code();
                // btn_update.Visible = false;
                text_clear();



            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Update Details. !!');", true);
            }


        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {



        }
    }
    protected void text_clear()
    {
        // ddl_debt.Items.Clear();
        ddl_debt.SelectedValue = "0";
        txt_cash_voucher_date.Text = "";
        txt_receiver_name.Text = "";
        txtRs.Text = "0";
        txt_narration.Text = "";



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

    protected void btn_tally_report_Click(object sender, EventArgs e)
    {
        //hidtab.Value = "3";
        try
        {
            string where = "";
            string query = "";

            query = "SELECT cash_rs,receiver_name, debited_to, date_format(request_date,'%d/%m/%Y') as 'request_date',narration,payment_method,date_format(payment_date,'%d/%m/%Y') as 'payment_date',Rejection_Reason,case when status = '0' then 'Waiting For Approval' when status = '1' then 'Record Approved Successfully' when status ='2' then 'Approved By Accounts_Department' when status ='3' then 'Rejected By Account_Department' when status ='4' then 'Approved By HOD'  when status ='5' then 'Rejected By HOD' when status ='6' then 'Approved By Authorised Signatory' when status=7 then 'Rejected By Authorised Signatory' when status=8 then 'Paid' end as 'status' FROM pay_cash_voucher where status in(0,1,2,3,4,5,6,7,8)  ";
            MySqlDataAdapter dscmd = new MySqlDataAdapter(query, d.con);
            DataSet ds = new DataSet();
            dscmd.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                Response.Clear();
                Response.Buffer = true;

                Response.AddHeader("content-disposition", "attachment;filename=Cash_Voucher_Report" + ".xls");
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
                    lc = new LiteralControl("<table border=1><tr ></tr><tr><th>SR NO.</th><th bgcolor=LightBlue>Request Date</th><th bgcolor=IndianRed>narration</th><th bgcolor=DeepSkyBlue>Receiver Name</th><th bgcolor=LightBlue>Amount</th><th bgcolor=IndianRed>Debited TO</th><th bgcolor=IndianRed>Status</th><th bgcolor=IndianRed>Rejection Reason</th>");

                    break;
                case ListItemType.Item:
                    DateTimeFormatInfo mfi = new DateTimeFormatInfo();

                    lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["request_date"] + "</td><td> " + ds.Tables[0].Rows[ctr]["narration"] + "</td><td>" + ds.Tables[0].Rows[ctr]["receiver_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["cash_rs"] + "</td><td>" + ds.Tables[0].Rows[ctr]["debited_to"] + "</td><td>" + ds.Tables[0].Rows[ctr]["status"] + "</td><td>" + ds.Tables[0].Rows[ctr]["Rejection_Reason"] + "</td></tr>");
                    // lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>'" + ds.Tables[0].Rows[ctr]["request_date"] + "</td><td>" + ds.Tables[0].Rows[ctr][""] + "</td><td>" + ds.Tables[0].Rows[ctr]["gst_no"] + "</td><td>" + ds.Tables[0].Rows[ctr]["party_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["amount"] + "</td><td>'" + ds.Tables[0].Rows[ctr]["vendor_invoice_no"] + "</td><td></td><td>R&M Expenses_Reimbersment</td><td>-" + ds.Tables[0].Rows[ctr]["gross_amount"] + "</td><td></td><td></td><td></td><td></td><td>CGST</td><td>" + ds.Tables[0].Rows[ctr]["vendor_cgst"] + "</td><td>SGST</td><td>" + ds.Tables[0].Rows[ctr]["vendor_sgst"] + "</td><td>IGST</td><td>" + ds.Tables[0].Rows[ctr]["vendor_igst"] + "</td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td></tr>");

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
}


