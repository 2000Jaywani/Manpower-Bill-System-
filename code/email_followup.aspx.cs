using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using MySql.Data.MySqlClient;
using System.IO;
using System.Configuration;
using System.Data.OleDb;
using System.Globalization;
using System.Collections.Generic;
using System.Net.Mail;


public partial class email_followup : System.Web.UI.Page
{
    DAL d = new DAL();
    DAL d1 = new DAL();
    DAL d3 = new DAL();
    DAL d4 = new DAL();
    BillingSalary bs = new BillingSalary();
    CrystalDecisions.CrystalReports.Engine.ReportDocument crystalReport = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
    public System.Data.DataTable dt = new System.Data.DataTable();
    public int m_flag = 0;
    protected void Page_Load(object sender, EventArgs e)
    {

       
        if (Session["comp_code"] == null || Session["comp_code"].ToString() == "")
        {
            Response.Redirect("Login_Page.aspx");
        }
        if (!IsPostBack)
        {
            client_code();
        }

    }
    protected void client_code()
    {
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("select CASE WHEN  client_code  = 'BALIK HK' THEN CONCAT( client_name , ' HK') WHEN  client_code  = 'BALIC SG' THEN CONCAT( client_name , ' SG') WHEN  client_code  = 'BAG' THEN CONCAT( client_name , ' HK') WHEN  client_code  = 'BG' THEN CONCAT( client_name , ' SG') ELSE  client_name  END AS 'client_name', client_code  from pay_report_gst  where  comp_code='" + Session["comp_code"] + "' and client_code is not NULL and client_name is not NULL and client_code NOT like 'OM%'  group by client_name order by client_name", d.con);
        d.con.Close();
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

                ddl_upload_client.DataSource = dt_item;
                ddl_upload_client.DataTextField = dt_item.Columns[0].ToString();
                ddl_upload_client.DataValueField = dt_item.Columns[1].ToString();
                ddl_upload_client.DataBind();

                ddl_einvoice_client.DataSource = dt_item;
                ddl_einvoice_client.DataTextField = dt_item.Columns[0].ToString();
                ddl_einvoice_client.DataValueField = dt_item.Columns[1].ToString();
                ddl_einvoice_client.DataBind();



                ddl_manual_email_client.DataSource = dt_item;
                ddl_manual_email_client.DataTextField = dt_item.Columns[0].ToString();
                ddl_manual_email_client.DataValueField = dt_item.Columns[1].ToString();
                ddl_manual_email_client.DataBind();


            }
            dt_item.Dispose();
            d.con.Close();
            ddl_client.Items.Insert(0, "Select");
            ddl_upload_client.Items.Insert(0, "Select");
            ddl_einvoice_client.Items.Insert(0, "Select");
            ddl_manual_email_client.Items.Insert(0, "Select");
            ddl_manual_email_client.Items.Insert(1, "ALL");
            ddl_state_name.Items.Insert(0, "Select");
            ddl_branch_name.Items.Insert(0, "Select");
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }
    protected void mail_query()
    {
        try
        {

            hidtab.Value = "0";
            string query = "";

            string currentMonth = DateTime.Now.Month.ToString();
            string currentYear = DateTime.Now.Year.ToString();
            string client_name = ddl_client.SelectedItem.Text, month_year = currentMonth + "/" + currentYear;
            if (ddl_client.SelectedValue != "Select")
            {
                query = "SELECT '" + client_name + "' as client_name ,  '" + month_year + "' as month, previous_cnt, App_by_fin_cnt, App_by_admin_cnt, App_by_adm_mngr_cnt, ((unit_cnt) - (App_by_fin_cnt + App_by_admin_cnt + App_by_adm_mngr_cnt)) AS pend_cnt FROM (SELECT u.client_code, (SELECT COUNT(u1.unit_code) FROM pay_files_timesheet u1 WHERE u1.client_code = '" + ddl_client.SelectedValue + "' AND u1.MONTH = IF(" + currentMonth + " = 1, 12, " + currentMonth + " - 1) AND u1.year = IF(" + currentMonth + " = 1, " + currentYear + " - 1, " + currentYear + ")) AS previous_cnt, ifnull(SUM(IF(u.Status = 'Approve By Finance', 1, 0)),0) AS App_by_fin_cnt, ifnull((IF(u.Status = 'Approve By Admin', 1, 0)),0) AS App_by_admin_cnt, ifnull(SUM(IF(u.Status = 'Approve By Admin Manager', 1, 0)),0) AS App_by_adm_mngr_cnt, (SELECT COUNT(UNIT_CODE) AS unit_cnt FROM  pay_unit_master  WHERE COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND client_code = '" + ddl_client.SelectedValue + "' AND branch_status=0)  as unit_cnt FROM pay_files_timesheet u WHERE COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND u.client_code = '" + ddl_client.SelectedValue + "'  AND u.month = '" + currentMonth + "' AND u.year ='" + currentYear + "') AS t1";
                MySqlDataAdapter dscmd = new MySqlDataAdapter(query, d.con);
                dscmd.SelectCommand.CommandTimeout = 400;
                dscmd.Fill(dt);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select client name.');", true);
            }

        }
        catch { }
    }
    protected void btn_view_Click(object sender, EventArgs e)
    {
        panel_gv_attendance_fallup.Visible = true;
        hidtab.Value = "0";
        try
        {

            if (ddl_client.SelectedValue != "Select")
            {
                mail_query();
                gv_attendance_fallup.DataSource = dt;
                gv_attendance_fallup.DataBind();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select client name.');", true);
            }
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }
    protected void btn_send_mail_Click(object sender, EventArgs e)
    {
        try
        {
            hidtab.Value = "0";
            string body = "";
            int count = 1;
            string client_name = ddl_client.SelectedItem.Text;
            if (ddl_client.SelectedValue != "Select")
            {
                mail_query();
                int Sr_No = 0;
                body += "<table border=1><tr ><th bgcolor=yellow colspan=8>Attendance Status</th></tr><tr><th>SR NO.</th><th>CLIENT NAME</th><th>MONTH-YEAR</th><th>PREVIOUS MONTH</th><th>APPROVE BY FINANCE</th><th>APPROVE BY ADMIN</th><th>APPROVE BY ADMIN MANAGER</th><th>PENDING</th></tr>";

                foreach (DataRow dr in dt.Rows)
                {
                    Sr_No = Sr_No + 1;
                    body += "<tr><td>" + Sr_No + "</td><td>" + dr["client_name"] + "</td><td>" + dr["month"] + "</td><td> " + dr["previous_cnt"] + "</td><td> " + dr["App_by_fin_cnt"] + "</td><td> " + dr["App_by_admin_cnt"] + "</td><td> " + dr["App_by_adm_mngr_cnt"] + "</td><td> " + dr["pend_cnt"] + "</td></tr>";
                }

                body += "</table>";

                if (dt.Rows.Count > 0)
                {
                    send_zip_mail(body, count, null, null, null, null);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select client name.');", true);
            }

        }
        catch { }
    }
    protected void btn_report_download_Click(object sender, EventArgs e)
    {
        string sql = "";
        int count = 1;
        d.con.Open();
        if (count == 1)
        {
            sql = "select u.Client_branch_code as Location_code,u.Client_branch_code as Branch_code,u.ZONE,u.STATE_NAME,b.state_name,'BRANCH' as Branch_HO,u.UNIT_NAME as Branch_Name, 'Unskilled' as category,'IH&MS' as Vendor_Name,u.Emp_count as Deployment_cnt,count(b.emp_code) as emp_count,concat(b.month,'-',b.year) as month, SUM(IF(b.hdfc_type='ot_bill',0,b.Amount)) as manpower,SUM(b.Service_charge) as Service_charge,SUM(b.ot_hours) as ot_hr,SUM(b.ot_amount) as ot_amount,(select SUM(IF(m.contract_type=2,(m.contract_amount*m.material_area),0)) from pay_billing_material_history m where m.client_code=b.client_code and m.month=b.month and m.year=b.year and m.unit_code=b.unit_code) as consumable_amt, (select  SUM(if(pc_type=2,(pc_rate*pc_area),0)) from pay_billing_material_history m where m.client_code=b.client_code and m.month=b.month and m.year=b.year and m.unit_code=b.unit_code) as pest_control from pay_billing_unit_rate_history b inner join pay_unit_master u on b.comp_code=u.comp_code and b.client_code=u.client_code  and b.unit_code=u.UNIT_CODE where b.comp_code='" + Session["comp_code"].ToString() + "' AND b.month='" + txt_month_year.Text.Substring(0, 2) + "' and b.year='" + txt_month_year.Text.Substring(3) + "' and b.client_code='" + ddl_upload_client.SelectedValue + "' GROUP BY b.unit_code";
        }

        MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, d.con);
        dscmd.SelectCommand.CommandTimeout = 800;
        DataSet ds = new DataSet();
        dscmd.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            Response.Clear();
            Response.Buffer = true;
            if (count == 1)
            {
                Response.AddHeader("content-disposition", "attachment;filename=" + ddl_upload_client.SelectedItem.Text + " " + "UPLOAD BILLING FORMAT.xls");
            }

            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            Repeater Repeater1 = new Repeater();
            Repeater1.DataSource = ds;
            Repeater1.HeaderTemplate = new MyTemplate(ListItemType.Header, ds, count);
            Repeater1.ItemTemplate = new MyTemplate(ListItemType.Item, ds, count);
            Repeater1.FooterTemplate = new MyTemplate(ListItemType.Footer, null, count);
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
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No Matching Records Found.');", true);
        }
    }
    protected void btn_upload_send_mail_Click(object sender, EventArgs e)
    {

    }
    protected void ddl_upload_client_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        if (ddl_upload_client.SelectedValue == "BALI")
        {
            btn_upload_send_mail.Visible = true;
        }
        else
        {
            btn_upload_send_mail.Visible = false;
        }
    }
    protected void send_zip_mail(string query_body, int count, List<string> filenames, string id, List<string> e_inv_date, string to_mail)
    {
        string body = "", from_emailid = "", password = "", to_emailid = "", cc_emailid = "", mail_body = "", e_invoice_date = "";
        string zip_filename = "", e_date = "";
        if (count == 1)
        {
            from_emailid = "supportdesk1@ihmsindia.com";
            password = "SUPP@321";
            to_emailid = txt_to_mail.Text.Trim();
            cc_emailid = txt_cc_mail.Text.Trim();
            mail_body = "This is a friendly reminder that we haven’t received payment for below invoice list. We’re not aware of any outstanding issues or reasons for non-payment, so we would like to respectfully ask you to make payment as soon as possible. Please let us know when we can expect to receive payment for this invoice. If you have any queries, don’t hesitate to let us know. You can find the below attached.";

        }
        else if (count == 2)
        {
            from_emailid = "account1@ihmsindia.com";
            password = "FINANCE1@321";
            to_emailid = txt_e_tomail.Text.Trim();
            cc_emailid = txt_e_cc_mail.Text.Trim();

            for (int i = 0; i < e_inv_date.Count; i++)
            {
                if (e_inv_date.Count > 1)
                {
                    e_invoice_date += e_inv_date[i] + ",";
                }
                else
                {
                    e_invoice_date = e_inv_date[i];
                }
            }

            mail_body = "Please see the attached E Invoices for the Date of " + e_invoice_date + ". Kindly check & confirm. We have already sent you the Invoices Softcopy and required supporting documents.";
        }
        else if (count == 3)
        {
            from_emailid = "supportdesk1@ihmsindia.com";
            password = "SUPP@321";
            to_emailid = to_mail.Trim();
            cc_emailid = txt_cc_mail_id.Text.Trim();
        }
        List<string> temp_list = new List<string>();
        try
        {
            body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"><html xmlns=\"http://www.w3.org/1999/xhtml\"><head><title></title></head><body><P><tr><td><b>Dear Sir / Madam, </b></td></tr></P><P><tr><td><b>Greetings from IH&MS...!!!</b></td></tr></P>";
            string[] main_body = mail_body.Split('.');
            foreach (string new_body in main_body)
            {
                temp_list.Add(new_body);
            }
            for (int i = 0; i < temp_list.Count - 1; i++)
            {
                body += "<tr><td>" + temp_list[i] + "." + "</td></tr>";
            }

            body += query_body;
            if (count == 1)
            {
                body += "<br/><P><tr><td><b>Thanks & Regards </b></td></tr><tr><td><b>Nitish Verma</b></td></tr><tr><td>|| Account Executive ||</td></tr><tr><td>Contact No-9067159872</td></tr><tr><td>IH&MS,</td></tr><tr><td> 304,3rd Floor, Nyati Millennium, Viman Nagar, Pune-411014</td></tr><tr><td>1st Level - Mahesh Galdhar || operation@ihmsindia.com </td></tr><tr><td>2nd Level - Harry Masih  ||  operation@ihmsindia.com</td></tr></P>";
            }
            else if (count == 2)
            {
                body += "<br/><P><tr><td><b>Thanks & Regards </b></td></tr><tr><td><b>Accounts Dept.</b></td></tr><tr><td> Manager Resource </td></tr><tr><td>Contact No - 9518372849 </td></tr><tr><td>IH&MS,</td></tr><tr><td> 304,3rd Floor, Nyati Millennium, Viman Nagar, Pune-411014</td></tr></P>";
            }
            else if (count == 3)
            {
                body += "<br/><P><tr><td><b>Thanks & Regards b></td></tr><tr><td><b>" + TextBox2.Text + "</b></td></tr</P>";
            }
            body = "<font color='0a1b63'>" + body + "</font>";

            using (MailMessage mailMessage = new MailMessage())
            {
                SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com");
                try
                {
                    mailMessage.From = new MailAddress(from_emailid);
                }
                catch { }
                try
                {
                    mailMessage.To.Add(to_emailid);
                }
                catch { }
                try
                {
                    mailMessage.CC.Add(cc_emailid);
                }
                catch { }
                try
                {
                    mailMessage.Bcc.Add("taratevk@gmail.com,sj8879033@gmail.com");
                }
                catch { }
                try
                {
                    for (int i = 0; i < filenames.Count; i++)
                    {
                        zip_filename = filenames[i];
                        if (zip_filename != "")
                        {
                            mailMessage.Attachments.Add(new Attachment(zip_filename));
                        }
                    }


                }
                catch { }
                if (count == 1)
                {
                    mailMessage.Subject = "ATTENDANCE FOLLOW UP " + ddl_client.SelectedItem.Text.ToString().ToUpper() + "  ";
                }
                else if (count == 2)
                {
                    mailMessage.Subject = "E-INVOICES OF " + ddl_einvoice_client.SelectedItem.Text.ToString().ToUpper() + " FOR THE INVOICE DATE " + e_invoice_date + " ";
                }
                else if (count == 3)
                {
                    mailMessage.Subject = TextBox1.Text.Trim();
                }
                mailMessage.Body = body;
                mailMessage.IsBodyHtml = true;
                SmtpServer.Port = 587;
                SmtpServer.Credentials = new System.Net.NetworkCredential(from_emailid, password);
                SmtpServer.EnableSsl = true;
                SmtpServer.Send(mailMessage);
                int j = 0;
                if (count == 2)
                {

                    for (int i = 0; i < filenames.Count; i++)
                    {
                        zip_filename = filenames[i];
                        string filename = Path.GetFileName(zip_filename);
                        string send_mailDetail = "ON-" + DateTime.Now + " To Mail Id-" + txt_e_tomail.Text + " , CC Mail Id- " + txt_e_cc_mail.Text + " , BCC Mail Id- sj8879033@gmail.com";
                        j = d.operation("update pay_einvoice_clientwise set send_status=1,description= concat(IFNULL(description,''),'" + send_mailDetail + " BY-" + Session["USERNAME"].ToString() + "' , '@#$%') where e_invoice_file='" + filename + "'");
                    }
                    if (j > 0)
                    {
                        ddl_einvoice_client_SelectedIndexChanged(null, null);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Mail Sent Successfully...!!!');", true);
                    }
                }
                else if (count == 3)
                {
                    m_flag++;
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter valid email id...!!!');", true);
            throw ex;
        }
        finally
        {
            d.con.Close();
        }
    }
    public class MyTemplate : ITemplate
    {
        ListItemType type;
        LiteralControl lc;
        DataSet ds;
        static int ctr;
        int i;
        public MyTemplate(ListItemType type, DataSet ds, int i)
        {
            this.type = type;
            this.ds = ds;
            this.i = i;
            ctr = 0;
        }
        public void InstantiateIn(Control container)
        {
            switch (type)
            {
                case ListItemType.Header:
                    if (i == 1)
                    {
                        lc = new LiteralControl("<table border=1><tr><th>SR. NO.</th><th>LOCATION CODE</th><th>BRANCH CODE</th><th>ZONE NAME</th><th>STATE NAME</th><th>BRANCH HO</th><th>BRANCH NAME</th><th>CATEGORY</th><th>VENDOR NAME</th><th>DEPLOYEEMENT COUNT</th><th>EMPLOYEE COUNT</th><th>MONTH</th><th>MANPOWER</th><th>SERVICE CHARGE</th><th>OT HOUR</th><th>OT AMOUNT</th><th>CONSUMABLE AMOUNT</th><th>PEST CONTROL</th></tr>");
                    }
                    else if (i == 2)
                    {

                    }
                    break;
                case ListItemType.Item:
                    if (i == 1)
                    {
                        lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["Location_code"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["Branch_code"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["ZONE"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["STATE_NAME"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["Branch_HO"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["Branch_Name"].ToString().ToUpper() + "</td><td>'" + ds.Tables[0].Rows[ctr]["category"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["Vendor_Name"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["Deployment_cnt"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_count"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["month"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["manpower"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["Service_charge"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["ot_hr"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["ot_amount"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["consumable_amt"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["pest_control"].ToString().ToUpper() + "</td></tr>");
                    }
                    else if (i == 2)
                    {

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

    //Sachin Upload E-Invoice and SEND 29-08-2022
    protected void ddl_einvoice_client_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "2";

        string to_mail = "", cc_mail = "";
        try
        {

            to_mail = d.getsinglestring("select group_concat(distinct to_email_id) from  pay_billing_email_details where client_code='" + ddl_einvoice_client.SelectedValue + "' group by client_code");
            cc_mail = d.getsinglestring("select group_concat(distinct cc_mail_id) from  pay_billing_email_details where client_code='" + ddl_einvoice_client.SelectedValue + "' group by client_code");

            txt_e_tomail.Text = to_mail;
            txt_e_cc_mail.Text = cc_mail;

        }
        catch { }

        if (ddl_einvoice_client.SelectedValue != "Select")
        {
            try
            {
                gv_show_invoice.DataSource = null;
                gv_show_invoice.DataBind();
                d.con.Close();
                d.con.Open();
                MySqlDataAdapter adp_grid = new MySqlDataAdapter("select id,comp_code,client_code,client_name,date_format(e_invoice_date,'%d-%m-%Y') as 'e_invoice_date', e_invoice_file,upload_date,send_status,if(send_status=0,'Not Send','Send') as 'status' from pay_einvoice_clientwise where comp_code='" + Session["COMP_CODE"].ToString() + "' and client_code='" + ddl_einvoice_client.SelectedValue + "' order by id desc", d.con);
                DataSet ds = new DataSet();
                adp_grid.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    gv_show_invoice.DataSource = ds;
                    gv_show_invoice.DataBind();
                    d.con.Close();
                    btn_einvoice_send.Visible = true;
                    panel_einvoice_gv.Visible = true;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No Matching Records Found.');", true);
                    btn_einvoice_send.Visible = false;
                    panel_einvoice_gv.Visible = false;
                }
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
    }
    protected void btn_einvoice_submit_Click(object sender, EventArgs e)
    {
        hidtab.Value = "2";

        string ID = "";
        int i = 0;
        Random r = new Random();
        int num = r.Next();
        ID = d.getsinglestring("select max(ID)+1 from pay_einvoice_clientwise");
        if (ID == "")
        {
            ID = "1";
        }

        string fileName = "", einvoice_file = "", date = "";
        date = DateTime.Now.ToString("yyyy-MM-dd hh-mm-ss");

        if (photo_upload.HasFile)
        {
            try
            {

                string fileExt = System.IO.Path.GetExtension(photo_upload.FileName);
                if (fileExt.ToUpper() == ".PDF" || fileExt.ToUpper() == ".RAR" || fileExt.ToUpper() == ".ZIP")
                {
                    fileName = Path.GetFileName(photo_upload.PostedFile.FileName);
                    photo_upload.PostedFile.SaveAs(Server.MapPath("~/upload_einvoice/") + fileName);
                    einvoice_file = "E-Invoice_" + ID + "_" + num + "_" + ddl_einvoice_client.SelectedValue + fileExt;
                    File.Copy(Server.MapPath("~/upload_einvoice/") + fileName, Server.MapPath("~/upload_einvoice/") + einvoice_file, true);
                    File.Delete(Server.MapPath("~/upload_einvoice/") + fileName);

                    i = d.operation("insert into pay_einvoice_clientwise(comp_code,client_code,client_name,e_invoice_date,e_invoice_file,upload_date)values('" + Session["COMP_CODE"].ToString() + "','" + ddl_einvoice_client.SelectedValue + "','" + ddl_einvoice_client.SelectedItem.Text + "', str_to_date('" + txt_einvoice_date.Text + "','%d/%m/%Y') ,'" + einvoice_file + "',now())");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select only ZIP , RAR and PDF  Files  !!');", true);
                    return;
                }

            }
            catch { }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload one file atleast..!!!');", true);
            return;
        }
        if (i > 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('E-Invoices uploaded successfully ...!!!');", true);
            ddl_einvoice_client_SelectedIndexChanged(null, null);
            return;
        }
    }
    protected void btn_einvoice_send_Click(object sender, EventArgs e)
    {
        hidtab.Value = "2";
        string file = "", date = "";
        string id = "";
        List<string> temp_list = new List<string>();
        List<string> inv_date = new List<string>();
        foreach (GridViewRow row in gv_show_invoice.Rows)
        {
            var checkbox = row.FindControl("chk_record_material") as System.Web.UI.WebControls.CheckBox;
            id = row.Cells[1].Text;

            if (checkbox.Checked == true)
            {
                file = d.getsinglestring("select e_invoice_file from pay_einvoice_clientwise where ID='" + id + "' and client_code ='" + ddl_einvoice_client.SelectedValue + "' and send_status=0");
                date = d.getsinglestring("select date_format(e_invoice_date,'%d-%m-%Y') as 'e_invoice_date' from pay_einvoice_clientwise where ID='" + id + "' and client_code ='" + ddl_einvoice_client.SelectedValue + "' and send_status=0");
                string uploaded_file = Path.GetFullPath(Server.MapPath("~/upload_einvoice/") + file);
                temp_list.Add(uploaded_file);
                inv_date.Add(date);
            }
        }
        if (temp_list.Count > 0)
        {
            send_zip_mail(null, 2, temp_list, id, inv_date, null);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('All Mails are already send ....!!');", true);
            return;
        }
    }
    protected void gv_show_invoice_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }
    protected void gv_show_invoice_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_show_invoice.UseAccessibleHeader = false;
            gv_show_invoice.HeaderRow.TableSection = TableRowSection.TableHeader;
            panel_einvoice_gv.Visible = gv_show_invoice.Rows.Count > 0;
        }
        catch { }
    }
    protected void gv_show_invoice_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string servicename = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "e_invoice_file"));
            if (servicename == "" || servicename == null || servicename == "null")
            {
                LinkButton download = e.Row.FindControl("lnk_download_uploaded_einvoice") as LinkButton;
                download.Visible = false;
            }
            else
            {
                LinkButton download = e.Row.FindControl("lnk_download_uploaded_einvoice") as LinkButton;
                download.Visible = true;
            }
        }

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string status = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "send_status"));
            if (status == "1")
            {
                var checkbox = e.Row.FindControl("chk_record_material") as System.Web.UI.WebControls.CheckBox;
                checkbox.Enabled = false;
            }
            else
            {
                var checkbox = e.Row.FindControl("chk_record_material") as System.Web.UI.WebControls.CheckBox;
                checkbox.Enabled = true;
            }
        }
        e.Row.Cells[1].Visible = false;
        e.Row.Cells[5].Visible = false;
        e.Row.Cells[6].Visible = false;
    }
    protected void lnk_download_uploaded_einvoice_Command(object sender, CommandEventArgs e)
    {
        hidtab.Value = "2";
        try
        {
            string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ',' });
            GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;

            string id = grdrow1.Cells[1].Text;

            string filename = d.getsinglestring("select e_invoice_file from pay_einvoice_clientwise where id = '" + id + "'");
            foreach (GridViewRow gvrow in gv_show_invoice.Rows)
            {
                LinkButton download = gvrow.FindControl("lnk_download_uploaded_einvoice") as LinkButton;
                ScriptManager.GetCurrent(this).RegisterPostBackControl(download);
                string path = Server.MapPath("~\\upload_einvoice\\" + filename);
                bool code = File.Exists(path);
                if (code == true)
                {
                    Response.Clear();
                    Response.ContentType = "Application/pdf";
                    Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(path));
                    Response.TransmitFile("~\\upload_einvoice\\" + filename);
                    Response.WriteFile(path);
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                    Response.End();
                    Response.Close();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('File not Found!!.');", true);
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }
    //END

    //start tab4
    protected void ddl_manual_email_client_SelectedIndexChanged2(object sender, EventArgs e)
    {
        hidtab.Value = "3";
        try
        {

            if (ddl_manual_email_client.SelectedValue != "Select")
            {
                ddl_state_name.Items.Clear();
                System.Data.DataTable dt_item = new System.Data.DataTable();
                MySqlDataAdapter cmd_item = new MySqlDataAdapter("select distinct(STATE_NAME) from pay_client_state_role_grade where comp_code='" + Session["COMP_CODE"].ToString() + "' and client_code = '" + ddl_manual_email_client.SelectedValue + "' and EMP_CODE in (" + Session["REPORTING_EMP_SERIES"].ToString() + ") ", d.con);
                d.con.Open();
                try
                {
                    cmd_item.Fill(dt_item);
                    if (dt_item.Rows.Count > 0)
                    {
                        ddl_state_name.DataSource = dt_item;
                        ddl_state_name.DataTextField = dt_item.Columns[0].ToString();
                        ddl_state_name.DataValueField = dt_item.Columns[0].ToString();
                        ddl_state_name.DataBind();
                    }
                    dt_item.Dispose();
                    d.con.Close();
                    ddl_state_name.Items.Insert(0, "Select");
                    ddl_state_name.Items.Insert(1, "ALL");
                    ddl_branch_name.Items.Insert(0, "Select");
                    ddl_branch_name.Items.Insert(1, "ALL");
                }
                catch (Exception ex) { throw ex; }
                finally
                {
                    d.con.Close();

                }
            }

        }
        catch (Exception)
        {

            throw;
        }
    }
    protected void ddl_state_name_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string currentMonth = DateTime.Now.Month.ToString();
            string currentYear = DateTime.Now.Year.ToString();
            if (ddl_state_name.SelectedValue != "Select")
            {
                ddl_branch_name.Items.Clear();
                System.Data.DataTable dt_item = new System.Data.DataTable();
                MySqlDataAdapter cmd_item = null;
                if (ddl_branch_status.SelectedValue == "1")
                {
                    if (ddl_manual_email_client.SelectedValue == "DHFL" || (ddl_manual_email_client.SelectedValue == "BAGIC" && ddl_state_name.SelectedValue == "Maharashtra"))
                    {
                        if (ddl_state_name.SelectedValue != "ALL")
                        {
                            cmd_item = new MySqlDataAdapter("Select UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_manual_email_client.SelectedValue + "' and state_name='" + ddl_state_name.SelectedValue + "' AND pay_unit_master.branch_status = 0  ORDER BY 1", d.con);
                        }
                        else
                        {
                            cmd_item = new MySqlDataAdapter("Select UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_manual_email_client.SelectedValue + "' AND branch_status = 0 ORDER BY 1", d.con);
                        }
                    }
                    else
                    {

                        if (ddl_state_name.SelectedValue != "ALL")
                        {
                            cmd_item = new MySqlDataAdapter("Select UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_manual_email_client.SelectedValue + "' and state_name='" + ddl_state_name.SelectedValue + "' AND pay_unit_master.branch_status = 0  ORDER BY 1", d.con);
                        }
                        else
                        {
                            cmd_item = new MySqlDataAdapter("SELECT UNIT_NAME,  unit_code  FROM  pay_unit_master  WHERE  comp_code  = '" + Session["comp_code"] + "' AND  client_code  = '" + ddl_manual_email_client.SelectedValue + "' ORDER BY 1", d.con);
                        }
                    }
                }
                else
                {
                    if (ddl_manual_email_client.SelectedValue == "DHFL" || (ddl_manual_email_client.SelectedValue == "BAGIC" && ddl_state_name.SelectedValue == "Maharashtra"))
                    {
                        if (ddl_state_name.SelectedValue != "ALL")
                        {
                            cmd_item = new MySqlDataAdapter("Select UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_manual_email_client.SelectedValue + "' and state_name='" + ddl_state_name.SelectedValue + "' AND UNIT_CODE NOT IN (select UNIT_CODE from pay_files_timesheet where comp_code='" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_manual_email_client.SelectedValue + "' and state='" + ddl_state_name.SelectedValue + "' and month='" + currentMonth + "' and year='" + currentYear + "') AND pay_unit_master.branch_status = 0  ORDER BY 1", d.con);
                        }
                        else
                        {
                            cmd_item = new MySqlDataAdapter("Select UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_manual_email_client.SelectedValue + "' AND UNIT_CODE NOT IN (select UNIT_CODE from pay_files_timesheet where comp_code='" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_manual_email_client.SelectedValue + "' and state='" + ddl_state_name.SelectedValue + "' and month='" + currentMonth + "' and year='" + currentYear + "') AND branch_status = 0 ORDER BY 1", d.con);
                        }
                    }
                    else
                    {

                        if (ddl_state_name.SelectedValue != "ALL")
                        {
                            cmd_item = new MySqlDataAdapter("Select UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_manual_email_client.SelectedValue + "' and state_name='" + ddl_state_name.SelectedValue + "' AND UNIT_CODE NOT IN (select UNIT_CODE from pay_files_timesheet where comp_code='" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_manual_email_client.SelectedValue + "' and state='" + ddl_state_name.SelectedValue + "' and month='" + currentMonth + "' and year='" + currentYear + "') AND pay_unit_master.branch_status = 0  ORDER BY 1", d.con);
                        }
                        else
                        {
                            cmd_item = new MySqlDataAdapter("SELECT UNIT_NAME,  unit_code  FROM  pay_unit_master  WHERE  comp_code  = '" + Session["comp_code"] + "' AND AND UNIT_CODE NOT IN (select UNIT_CODE from pay_files_timesheet where comp_code='" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_manual_email_client.SelectedValue + "' and state='" + ddl_state_name.SelectedValue + "' and month='" + currentMonth + "' and year='" + currentYear + "') client_code  = '" + ddl_manual_email_client.SelectedValue + "' ORDER BY 1", d.con);
                        }
                    }
                }
                d.con.Open();
                try
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
                    cmd_item.Fill(dt_item);
                    if (dt_item.Rows.Count > 0)
                    {
                        ddl_branch_name.DataSource = dt_item;
                        ddl_branch_name.DataTextField = dt_item.Columns[0].ToString();
                        ddl_branch_name.DataValueField = dt_item.Columns[1].ToString();
                        ddl_branch_name.DataBind();
                    }
                    dt_item.Dispose();
                    d.con.Close();
                    ddl_branch_name.Items.Insert(0, "Select");
                    ddl_branch_name.Items.Insert(1, "ALL");
                }
                catch (Exception ex) { throw ex; }
                finally
                {
                    d.con.Close();
                }

            }

        }
        catch { }
    }
    protected void ddl_branch_name_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    //END

    protected void btn_mail_send_Click(object sender, EventArgs e)
    {
        hidtab.Value = "3";
        try
        {
            string ID = "";
            int i = 0, count = 3;
            Random r = new Random();
            int num = r.Next();
            string fileName = "", file = "", date = "";
            date = DateTime.Now.ToString("yyyy-MM-dd hh-mm-ss");
            List<string> temp_list = new List<string>();
            if (FileUpload_mail.HasFile)
            {
                try
                {

                    string fileExt = System.IO.Path.GetExtension(FileUpload_mail.FileName);
                    fileName = Path.GetFileName(FileUpload_mail.PostedFile.FileName);
                    FileUpload_mail.PostedFile.SaveAs(Server.MapPath("~/mail_body_attachment/") + fileName);
                    file = num + "_" + ddl_manual_email_client.SelectedValue + fileExt;
                    File.Copy(Server.MapPath("~/mail_body_attachment/") + fileName, Server.MapPath("~/mail_body_attachment/") + file, true);
                    File.Delete(Server.MapPath("~/mail_body_attachment/") + fileName);
                    string uploaded_file = Path.GetFullPath(Server.MapPath("~/mail_body_attachment/") + file);

                    temp_list.Add(uploaded_file);

                    string where = "";
                    if (ddl_manual_email_client.SelectedValue != "ALL" && ddl_manual_email_client.SelectedValue != "Select")
                    {
                        where = "and client_code='" + ddl_manual_email_client.SelectedValue + "'";

                        if (ddl_state_name.SelectedValue != "ALL" && ddl_state_name.SelectedValue != "Select")
                        {
                            where = "and client_code='" + ddl_manual_email_client.SelectedValue + "' and state='" + ddl_state_name.SelectedItem.Text + "'";

                            if (ddl_branch_name.SelectedValue != "ALL" && ddl_branch_name.SelectedValue != "Select")
                            {
                                where = "and client_code='" + ddl_manual_email_client.SelectedValue + "' and state='" + ddl_state_name.SelectedItem.Text + "' and unit_code='" + ddl_branch_name.SelectedValue + "'";
                            }
                        }
                    }
                    MySqlCommand cmd1 = new MySqlCommand("SELECT head_email_id FROM  pay_branch_mail_details where comp_code='" + Session["COMP_CODE"].ToString() + "'" + where + "", d.con);

                    MySqlDataAdapter dscmd1 = new MySqlDataAdapter(cmd1);

                    DataSet ds1 = new DataSet();

                    dscmd1.Fill(ds1);
                    string head_email_id = "";
                    for (int j = 0; j < ds1.Tables[0].Rows.Count; j++)
                    {
                        head_email_id = ds1.Tables[0].Rows[j]["head_email_id"].ToString();

                        send_zip_mail(mail1.Text.Trim(), count, temp_list, null, null, head_email_id);

                    }

                    int k = 0;

                    k = d.operation("insert manual_emails_details( comp_code, client_code, client_name, state_name, branch_name, unit_code, mail_body, attachment, uploaded_by, uploaded_date, cc_mail, contact_no, regards, email_address,subject)values('" + Session["COMP_CODE"].ToString() + "','" + ddl_manual_email_client.SelectedValue + "','" + ddl_manual_email_client.SelectedItem + "','" + ddl_state_name.SelectedItem + "','" + ddl_branch_name.SelectedItem + "','" + ddl_branch_name.SelectedValue + "','" + mail1.Text.Trim() + "','" + file + "','" + Session["LOGIN_ID"].ToString() + "',now(),'" + txt_cc_mail_id.Text.Trim() + "','" + TextBox3.Text + "','" + TextBox2.Text + "','" + TextBox4.Text.Trim() + "','" + TextBox1.Text + "')");
                    if (m_flag > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Manual mail send successfully ...!!!');", true);
                        txt_mail_clr();
                        return;
                    }
                }
                catch { }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload one file atleast..!!!');", true);
                return;
            }
        }
        catch { }
    }
    protected void txt_mail_clr()
    {
        txt_cc_mail_id.Text = "";
        ddl_manual_email_client.SelectedValue = "Select";
        ddl_state_name.SelectedValue = "Select";
        ddl_branch_name.SelectedValue = "Select";
        TextBox1.Text = "";
        mail1.Text = "";
        TextBox2.Text = "";
        TextBox3.Text = "";
        TextBox4.Text = "";
    }
    protected void ddl_branch_status_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}
