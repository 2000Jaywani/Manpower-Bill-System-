using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Net.Mail;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class SO_JSO_employee_details : System.Web.UI.Page
{
    DAL d = new DAL();
    DAL d1 = new DAL();

    public string link_send = "0", emp_details_uploaded = "0", offer_letter_send = "0", offer_letter_accepted = "0", offer_letter_rejected = "0", remaining = "0", total_Joining = "0", kyc_rejected = "0";
    public string Message = "0";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["COMP_CODE"] == null || Session["COMP_CODE"].ToString() == "")
        {
            Response.Redirect("Login_Page.aspx");
        }
        getGrideview();

        if (!IsPostBack)
        {
            ViewState["link_send"] = 0;
            ViewState["emp_details_uploaded"] = 0;
            ViewState["offer_letter_send"] = 0;
            ViewState["offer_letter_accepted"] = 0;
            ViewState["offer_letter_rejected"] = 0;

            ViewState["remaining"] = 0;
            ViewState["total_Joining"] = 0;
            ViewState["kyc_rejected"] = 0;



            link_send = ViewState["link_send"].ToString();
            emp_details_uploaded = ViewState["emp_details_uploaded"].ToString();
            offer_letter_send = ViewState["offer_letter_send"].ToString();
            offer_letter_accepted = ViewState["offer_letter_accepted"].ToString();
            offer_letter_rejected = ViewState["offer_letter_rejected"].ToString();
            remaining = ViewState["remaining"].ToString();
            total_Joining = ViewState["total_Joining"].ToString();
            kyc_rejected = ViewState["kyc_rejected"].ToString();

            // offer letter link code 02-04-2021 komal
            offer_letter_link();
          

        }


        link_send = ViewState["link_send"].ToString();
        emp_details_uploaded = ViewState["emp_details_uploaded"].ToString();
        offer_letter_send = ViewState["offer_letter_send"].ToString();
        offer_letter_accepted = ViewState["offer_letter_accepted"].ToString();
        offer_letter_rejected = ViewState["offer_letter_rejected"].ToString();
    }

    protected void btnclose_Click(object sender, EventArgs e)
    {
        txt_eename.Text = "";
        txt_email.Text = "";
        txt_mobile.Text = "";
        ddl_designation.SelectedIndex = 0;
        //ddl_level.SelectedIndex = 0;
    }
    
    public void SendHtmlFormattedEmail(string id, string empName, string empEmailId, string empDesignation, string link_expire_date)
    {
        string from_emailid = "", email_password = "";
        try
        {
            d.con.Open();
            MySqlCommand cmd = new MySqlCommand("select email_id,password from pay_client_master where comp_code='" + Session["comp_code"].ToString() + "' and client_code='" + Session["client_code"].ToString() + "' ", d.con);
            MySqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                from_emailid = dr.GetValue(0).ToString();
                email_password = dr.GetValue(1).ToString();
            }
            d.con.Close();
            if (from_emailid == "" || email_password == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Mail Id and Password in Client Master.');", true);
                return;
            }
        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
        

        try
        {
            // string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
            string body = "";

            if (empDesignation == "")
            {
                body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"> <html xmlns=\"http://www.w3.org/1999/xhtml\"> <body> <h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\">Hello <b>{empName}</b>,<br /><br /> <h2 style = \"font-family:Arial;font-size:9pt; text-align:left;\">Request you to complete your joining formalities by using the below link. </h2><h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">{accept_url}   <h2 />   <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">We would like to have your response with in 7 (Seven) working Days.</h2> <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">Please feel free to contact us in case of any query/clarification.</h2 > <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >We are looking forward to have you in our team.</h2> <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >~Best regards,<br />Ms. Deepali Kakade<br /> +91 7276246202<br /> <b>Email ID:</b> supportdesk@ihmsindia.com<br /> <b>Immediate Reporting :</b> Ms. Rakshanda<br /> <b>Email ID :</b> account1@ihmsindia.com<br />   </body> </html>";

                body = body.Replace("{accept_url}", d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id);//Change aspx file name here
                body = body.Replace("{empName}", empName); // Employee Name here
            }
            else
            {
                body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"> <html xmlns=\"http://www.w3.org/1999/xhtml\"> <body> <h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\">Hello <b>{empName}</b>,<br /><br /> <h2 style = \"font-family:Arial;font-size:9pt; text-align:left;\">Request you to complete your joining formalities by using the below link. </h2><h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">{accept_url}   <h2 />   <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">We would like to have your response with in 7 (Seven) working Days.</h2> <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">Please feel free to contact us in case of any query/clarification.</h2 > <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >We are looking forward to have you in our team.</h2> <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >~Best regards,<br />Ms. Deepali Kakade<br /> +91 7276246202<br /> <b>Email ID:</b> supportdesk@ihmsindia.com<br /> <b>Immediate Reporting :</b> Ms. Rakshanda<br /> <b>Email ID :</b> account1@ihmsindia.com<br />  </body> </html>";

                //body = body.Replace("{accept_url}", d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id);//Change aspx file name here
                body = body.Replace("{empName}", empName); // Employee Name here

            }
            using (MailMessage mailMessage = new MailMessage())
            {
                mailMessage.From = new MailAddress(ConfigurationManager.AppSettings["UserName"]);//from email id
                //mailMessage.From = new MailAddress("adminservices.pune@ihms.co.in");//from email id
                mailMessage.Subject = "IH&MS - Link in email to update your KYC Information";
                mailMessage.Body = body;
                mailMessage.IsBodyHtml = true;
                //mailMessage.To.Add(new MailAddress("vinod@celtsoft.com"));//Change To email id here
                mailMessage.To.Add(new MailAddress(empEmailId.ToString()));//Change To email id here
                SmtpClient smtp = new SmtpClient("smtp.gmail.com");
                // smtp.Host = ConfigurationManager.AppSettings["Host"];
                smtp.EnableSsl = true;
                System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
                NetworkCred.UserName = from_emailid;//from email id
                NetworkCred.Password = email_password;//from email id password
                //NetworkCred.UserName = "adminservices.pune@ihms.co.in";//from email id
                //NetworkCred.Password = "pune@321";//from email id password
                smtp.UseDefaultCredentials = true;
                smtp.Credentials = NetworkCred;
                smtp.Port = 587;
                smtp.Send(mailMessage);
                d.operation("update pay_rm_emp_details set send_email_flag ='1', last_updated = now()  where comp_code='" + Session["COMP_CODE"].ToString() + "' and emp_code='" + id.ToString() + "' and email_id='" + empEmailId.ToString() + "'");
            }
        }
        catch (Exception ee)
        {
            throw ee;
        }
        finally
        {
        }
    }

    public void getGrideview()
    {

        MySqlDataAdapter dr = new MySqlDataAdapter("select pay_rm_emp_details.id,pay_rm_emp_details.emp_code,pay_rm_emp_details.emp_name, father_name,date_format(pay_rm_emp_details.joining_date,'%d/%m/%Y') as joining_date,designation,pay_rm_emp_details.gender,email_id,mob_no2,salary_amount,send_email_flag, date_format(last_updated,'%d/%m/%Y %h:%i:%s %p') as last_updated,rm_name,rejected_reason,cluster_name,so_jso_name from pay_rm_emp_details   LEFT OUTER JOIN pay_employee_master ON pay_rm_emp_details.so_jso_code = pay_employee_master.emp_code  LEFT OUTER JOIN pay_cluster_details ON pay_rm_emp_details.cluster_code = pay_cluster_details.cluster_code where so_jso_code = '" + Session["LOGIN_ID"].ToString() + "'", d.con);
        d.con.Open();
        DataTable dt = new DataTable();
        //DataSet DS1 = new DataSet();
        dr.Fill(dt);

        gv_RMEmployee_Details.DataSource = dt;
        gv_RMEmployee_Details.DataBind();
        d.con.Close();


    }

    protected void gv_RMEmployeeExcel_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            RM_Email_Format rm_email = new RM_Email_Format();
            e.Row.Cells[9].Text = rm_email.status_text(e.Row.Cells[9].Text);
        }
        e.Row.Cells[11].Visible = false;

    }

    public void SendHtmlOfferletterEmail(string id, string empName, string empEmailId, string empDesignation, string link_expire_date, string URL)
    {
        string from_emailid = "", email_password = "";
        try
        {
            d.con.Open();
            MySqlCommand cmd = new MySqlCommand("select email_id,password from pay_client_master where comp_code='" + Session["comp_code"].ToString() + "' and client_code='" + Session["client_code"].ToString() + "' ", d.con);
            MySqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                from_emailid = dr.GetValue(0).ToString();
                email_password = dr.GetValue(1).ToString();
            }
            d.con.Close();
            if (from_emailid == "" || email_password == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Mail Id and Password in Client Master.');", true);
                return;
            }
        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
        
        try
        {
            // string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
            string body = "";


            body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"><html xmlns=\"http://www.w3.org/1999/xhtml\"><head><title></title><style>.accept{padding:10px;text-align:center;width:100%;background-color:#090;color:#fff;font-size: 15px;font-weight: bold;}.accept:hover{background-color:#0c0;}button a{color: #fff;}.reject{padding:10px;text-align:center;width:100%;background-color:#f00;color:#fff;font-size: 15px;font-weight: bold;}.reject:hover{background-color:#900;}.table1 th td{border:1px solid #000;}</style></head><body><br/><br/><h2 style = \"font-family:Arial;font-size:10pt; text-align:center;\"><b>Hello {UserName}, Please find the attached Offer Letter.<br/><br/> Please click the below approve button for confirmation.</b></h2>    <br>    <table  align=\"center\" cellspacing=\"5\" cellpadding=\"10\" style = \"font-family:Arial;font-size:10pt;\"><tr><td align=\"center\" style=\"background-color:#090;\"><button class=\"accept\" ><a href=\"{accept_url}\" ><span>Approve Offer</span></a></button></td><td align=\"center\" style=\"background-color:#f00;\"><button class=\"reject\" ><a href=\"{reject_url}\" ><span>Reject Offer</span></a></button></td></tr></table></body></html>";

            body = body.Replace("{accept_url}", d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id + "&B=Accept");//Change aspx file name here
            body = body.Replace("{reject_url}", d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id + "&B=Reject");//Change aspx file name here
            body = body.Replace("{UserName}", empName); // Employee Name here


            using (MailMessage mailMessage = new MailMessage())
            {
                mailMessage.From = new MailAddress(ConfigurationManager.AppSettings["UserName"]);//from email id
                //mailMessage.From = new MailAddress("adminservices.pune@ihms.co.in");//from email id
                mailMessage.Subject = "IH&MS - Please find the attached Offer Letter";
                mailMessage.Body = body;
                mailMessage.Attachments.Add(new Attachment(URL));

                mailMessage.IsBodyHtml = true;
                //mailMessage.To.Add(new MailAddress("vinod@celtsoft.com"));//Change To email id here
                mailMessage.To.Add(new MailAddress(empEmailId.ToString()));//Change To email id here
                SmtpClient smtp = new SmtpClient("smtp.gmail.com");
                // smtp.Host = ConfigurationManager.AppSettings["Host"];
                smtp.EnableSsl = true;
                System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
                NetworkCred.UserName = from_emailid;//from email id
                NetworkCred.Password = email_password;//from email id password
                //NetworkCred.UserName = "adminservices.pune@ihms.co.in";//from email id
                //NetworkCred.Password = "pune@321";//from email id password
                smtp.UseDefaultCredentials = true;
                smtp.Credentials = NetworkCred;
                smtp.Port = 587;
                smtp.Send(mailMessage);
                d.operation("update pay_rm_emp_details set send_email_flag ='1', last_updated = now() where emp_code='" + id.ToString() + "'");
            }
        }
        catch (Exception ee)
        {
            throw ee;
        }
        finally
        {
        }
    }

    protected void btn_open_ess_Click(object sender, EventArgs e)
    {
       // string empCode = Id_As_Per_DOB();
        string id = d.getsinglestring("insert into pay_rm_emp_details (comp_code,client_code,emp_name,mob_no2,email_id,designation,send_email_flag,rm_code,unit_code,so_jso_code,last_updated,cluster_code,zonal_code,send_link_by,state_name) values ('" + Session["COMP_CODE"].ToString() + "','" + Session["CLIENT_CODE"].ToString() + "','" + txt_eename.Text + "'," + txt_mobile.Text + ",'" + txt_email.Text + "','" + ddl_designation.SelectedValue + "',0,'" + Session["rm_code"].ToString() + "',(select unit_code from pay_employee_master where emp_code ='" + Session["login_id"].ToString() + "'),'" + Session["login_id"].ToString() + "',now(),'" + Session["cluster_code"].ToString() + "','" + Session["zone"].ToString() + "','SO','" + Session["state_name"].ToString() + "');select max(id) from pay_rm_emp_details");
       // SendHtmlFormattedEmail(id, txt_eename.Text, txt_email.Text, "", "");
        string targetURL = d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id;
        //System.Diagnostics.Process.Start(targetURL);
        Response.Write("<script>window.open('" + targetURL + "');</script>");
    }
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        //string empCode = Id_As_Per_DOB();
        string id = d.getsinglestring("insert into pay_rm_emp_details (comp_code,client_code,emp_name,mob_no2,email_id,designation,send_email_flag,rm_code,unit_code,so_jso_code,last_updated,cluster_code,zonal_code,send_link_by, state_name) values ('" + Session["COMP_CODE"].ToString() + "','" + Session["CLIENT_CODE"].ToString() + "','" + txt_eename.Text + "'," + txt_mobile.Text + ",'" + txt_email.Text + "','" + ddl_designation.SelectedValue + "',1,'" + Session["rm_code"].ToString() + "',(select unit_code from pay_employee_master where emp_code ='" + Session["login_id"].ToString() + "'),'" + Session["login_id"].ToString() + "',now(),'" + Session["cluster_code"].ToString() + "','" + Session["zone"].ToString() + "','SO','" + Session["state_name"].ToString() + "');select max(id) from pay_rm_emp_details");
        //d.operation("insert into pay_rm_emp_details (comp_code,emp_code,client_code,emp_name,mob_no2,email_id) values ('" + Session["COMP_CODE"].ToString() + "','" + empCode + "','" + Session["CLIENT_CODE"].ToString() + "','" + r[0].ToString() + "','" + r[1].ToString() + "','" + r[2].ToString() + "')");
        SendHtmlFormattedEmail(id, txt_eename.Text, txt_email.Text, "", "");
        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Link Sent Successfully');", true);
        getGrideview();
    }
    protected void gv_RMEmployee_Details_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_RMEmployee_Details.UseAccessibleHeader = false;
            gv_RMEmployee_Details.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }

    // offer letter link show code 02-04-2021 komal

    protected void offer_letter_link()
    {
        d.con.Open();
        try
        {
            ViewState["link_send"] = 0;

            ViewState["emp_details_uploaded"] = 0;
            ViewState["offer_letter_send"] = 0;
            ViewState["offer_letter_accepted"] = 0;
            ViewState["offer_letter_rejected"] = 0;

            ViewState["remaining"] = 0;
            ViewState["total_Joining"] = 0;
            ViewState["kyc_rejected"] = 0;

            // link send code
            System.Data.DataTable dt_item = new System.Data.DataTable();

            gv_link_send.DataSource = null;
            gv_link_send.DataBind();

            MySqlDataAdapter cmd_item = null;

            cmd_item = new MySqlDataAdapter("SELECT emp_name,mob_no2, case when send_email_flag = '1' then 'Link Send' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and so_jso_code='" + Session["login_id"].ToString() + "' and send_email_flag = '1' and rejected_reason is null ", d.con);

            link_send = "0";
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ViewState["link_send"] = dt_item.Rows.Count.ToString();
                link_send = ViewState["link_send"].ToString();

                gv_link_send.DataSource = dt_item;
                gv_link_send.DataBind();

            }
            dt_item.Dispose();


            // employee data uploaded

            System.Data.DataTable dt_item1 = new System.Data.DataTable();

            gv_emp_details_uploaded.DataSource = null;
            gv_emp_details_uploaded.DataBind();

            MySqlDataAdapter cmd_item1 = null;

            cmd_item1 = new MySqlDataAdapter("SELECT emp_name,mob_no2, case when send_email_flag = '2' then 'Employee Data Uploaded'  end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and so_jso_code='" + Session["login_id"].ToString() + "' and send_email_flag = '2' ", d.con);



            emp_details_uploaded = "0";
            cmd_item1.Fill(dt_item1);
            if (dt_item1.Rows.Count > 0)
            {
                ViewState["emp_details_uploaded"] = dt_item1.Rows.Count.ToString();
                emp_details_uploaded = ViewState["emp_details_uploaded"].ToString();

                gv_emp_details_uploaded.DataSource = dt_item1;
                gv_emp_details_uploaded.DataBind();

            }
            dt_item1.Dispose();


            // offer letter send

            System.Data.DataTable dt_item2 = new System.Data.DataTable();

            gv_offer_letter_send.DataSource = null;
            gv_offer_letter_send.DataBind();

            MySqlDataAdapter cmd_item2 = null;

            cmd_item2 = new MySqlDataAdapter("SELECT emp_name,mob_no2, case when send_email_flag = '4' then 'Offer Letter Send' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and so_jso_code='" + Session["login_id"].ToString() + "' and send_email_flag = '4' ", d.con);

            offer_letter_send = "0";
            cmd_item2.Fill(dt_item2);
            if (dt_item2.Rows.Count > 0)
            {
                ViewState["offer_letter_send"] = dt_item2.Rows.Count.ToString();
                offer_letter_send = ViewState["offer_letter_send"].ToString();

                gv_offer_letter_send.DataSource = dt_item2;
                gv_offer_letter_send.DataBind();

            }
            dt_item2.Dispose();


            // offer letter Accepted

            System.Data.DataTable dt_item3 = new System.Data.DataTable();

            gv_offer_letter_accepted.DataSource = null;
            gv_offer_letter_accepted.DataBind();

            MySqlDataAdapter cmd_item3 = null;

            cmd_item3 = new MySqlDataAdapter("SELECT emp_name,mob_no2, case when send_email_flag = '3' then 'Offer Letter Accepted' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and so_jso_code='" + Session["login_id"].ToString() + "' and send_email_flag = '3' ", d.con);

            offer_letter_send = "0";
            cmd_item3.Fill(dt_item3);
            if (dt_item3.Rows.Count > 0)
            {
                ViewState["offer_letter_accepted"] = dt_item3.Rows.Count.ToString();
                offer_letter_accepted = ViewState["offer_letter_accepted"].ToString();

                gv_offer_letter_accepted.DataSource = dt_item3;
                gv_offer_letter_accepted.DataBind();

            }
            dt_item3.Dispose();




            // offer letter Rejected

            System.Data.DataTable dt_item4 = new System.Data.DataTable();

            gv_offer_letter_rejected.DataSource = null;
            gv_offer_letter_rejected.DataBind();

            MySqlDataAdapter cmd_item4 = null;

            cmd_item4 = new MySqlDataAdapter("SELECT emp_name,mob_no2, case when send_email_flag = '1' then 'Offer Letter Rejected' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and so_jso_code='" + Session["login_id"].ToString() + "' and send_email_flag = '1' and rejected_reason is not null ", d.con);

            offer_letter_rejected = "0";
            cmd_item4.Fill(dt_item4);
            if (dt_item4.Rows.Count > 0)
            {
                ViewState["offer_letter_rejected"] = dt_item4.Rows.Count.ToString();
                offer_letter_rejected = ViewState["offer_letter_rejected"].ToString();

                gv_offer_letter_rejected.DataSource = dt_item4;
                gv_offer_letter_rejected.DataBind();

            }
            dt_item4.Dispose();



            // Joining Pending

            System.Data.DataTable dt_item5 = new System.Data.DataTable();

            gv_remaining.DataSource = null;
            gv_remaining.DataBind();

            MySqlDataAdapter cmd_item5 = null;

            cmd_item5 = new MySqlDataAdapter("SELECT emp_name,mob_no2, case when send_email_flag != '1' then 'Joining Pending' when send_email_flag != '3' then 'Joining Pending'   end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and so_jso_code='" + Session["login_id"].ToString() + "' and (send_email_flag != '1' && send_email_flag != '3')  ", d.con);

            remaining = "0";
            cmd_item5.Fill(dt_item5);
            if (dt_item5.Rows.Count > 0)
            {
                ViewState["remaining"] = dt_item5.Rows.Count.ToString();
                remaining = ViewState["remaining"].ToString();

                gv_remaining.DataSource = dt_item5;
                gv_remaining.DataBind();

            }
            dt_item5.Dispose();



            //  Joining Completed

            System.Data.DataTable dt_item6 = new System.Data.DataTable();

            gv_total_Joining.DataSource = null;
            gv_total_Joining.DataBind();

            MySqlDataAdapter cmd_item6 = null;

            cmd_item6 = new MySqlDataAdapter("SELECT emp_name,mob_no2, case when send_email_flag = '3' then 'Joining Completed' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and so_jso_code='" + Session["login_id"].ToString() + "' and send_email_flag = '3' ", d.con);

            total_Joining = "0";
            cmd_item6.Fill(dt_item6);
            if (dt_item6.Rows.Count > 0)
            {
                ViewState["total_Joining"] = dt_item6.Rows.Count.ToString();
                total_Joining = ViewState["total_Joining"].ToString();

                gv_total_Joining.DataSource = dt_item6;
                gv_total_Joining.DataBind();

            }
            dt_item6.Dispose();



            // kyc rejected

            System.Data.DataTable dt_item7 = new System.Data.DataTable();
            MySqlDataAdapter cmd_item7 = null;


            gv_kyc_rejected.DataSource = null;
            gv_kyc_rejected.DataBind();

            cmd_item7 = new MySqlDataAdapter("SELECT emp_name,mob_no2, rejected_by, case when send_email_flag = '1' then 'KYC Rejected' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and so_jso_code='" + Session["login_id"].ToString() + "' and send_email_flag = '1' and rejected_reason is not null ", d.con);

            kyc_rejected = "0";
            cmd_item7.Fill(dt_item7);
            if (dt_item7.Rows.Count > 0)
            {
                ViewState["kyc_rejected"] = dt_item7.Rows.Count.ToString();
                kyc_rejected = ViewState["kyc_rejected"].ToString();

                gv_kyc_rejected.DataSource = dt_item7;
                gv_kyc_rejected.DataBind();

            }
            dt_item7.Dispose();




            link_send = ViewState["link_send"].ToString();
            emp_details_uploaded = ViewState["emp_details_uploaded"].ToString();
            offer_letter_send = ViewState["offer_letter_send"].ToString();
            offer_letter_accepted = ViewState["offer_letter_accepted"].ToString();
            offer_letter_rejected = ViewState["offer_letter_rejected"].ToString();
            remaining = ViewState["remaining"].ToString();
            total_Joining = ViewState["total_Joining"].ToString();
            kyc_rejected = ViewState["kyc_rejected"].ToString();



        }
        catch (Exception ex) { throw ex; }
        finally { }


    }
    //komal end code
   
}