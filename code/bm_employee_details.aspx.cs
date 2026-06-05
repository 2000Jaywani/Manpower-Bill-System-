using MySql.Data.MySqlClient;
using System;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class bm_employee_details : System.Web.UI.Page
{
    DAL d = new DAL();
    DAL d1 = new DAL();
    DAL d2 = new DAL();
    public int file_uploaded = 0, ot_flag1 = 0;
    public string link_send = "0", emp_details_uploaded = "0", offer_letter_send = "0", offer_letter_accepted = "0", offer_letter_rejected = "0", remaining = "0", total_Joining = "0", kyc_rejected = "0";
    public string approve_by_rm = "0", approve_by_bm = "0", rejected_by_bm = "0", atte_not_approve_rm = "0", by_rm = "0", by_bm = "0", by_bm_reject = "0", not_approve_rm = "0";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["COMP_CODE"] == null || Session["COMP_CODE"].ToString() == "")
        {
            Response.Redirect("Login_Page.aspx");
        }

        if (!IsPostBack)
        {
            txttodate.Text = d.getCurrentMonthYear();
            ViewState["link_send"] = 0;
            ViewState["emp_details_uploaded"] = 0;
            ViewState["offer_letter_send"] = 0;
            ViewState["offer_letter_accepted"] = 0;
            ViewState["offer_letter_rejected"] = 0;

            ViewState["remaining"] = 0;
            ViewState["total_Joining"] = 0;
            ViewState["kyc_rejected"] = 0;
            //chaitali
            ViewState["approve_by_rm"] = 0;
            ViewState["approve_by_bm"] = 0;
            ViewState["rejected_by_bm"] = 0;
            ViewState["atte_not_approve_rm"] = 0;
            ViewState["by_rm"] = 0;
            ViewState["by_bm"] = 0;
            ViewState["by_bm_reject"] = 0;
            ViewState["not_approve_rm"] = 0;
            //chaitali
            approve_by_rm = ViewState["approve_by_rm"].ToString();
            approve_by_bm = ViewState["approve_by_bm"].ToString();
            rejected_by_bm = ViewState["rejected_by_bm"].ToString();
            atte_not_approve_rm = ViewState["atte_not_approve_rm"].ToString();
            by_rm = ViewState["by_rm"].ToString();
            by_bm = ViewState["by_bm"].ToString();
            by_bm_reject = ViewState["by_bm_reject"].ToString();
            not_approve_rm = ViewState["not_approve_rm"].ToString();


            link_send = ViewState["link_send"].ToString();
            emp_details_uploaded = ViewState["emp_details_uploaded"].ToString();
            offer_letter_send = ViewState["offer_letter_send"].ToString();
            offer_letter_accepted = ViewState["offer_letter_accepted"].ToString();
            offer_letter_rejected = ViewState["offer_letter_rejected"].ToString();
            remaining = ViewState["remaining"].ToString();
            total_Joining = ViewState["total_Joining"].ToString();
            kyc_rejected = ViewState["kyc_rejected"].ToString();

            fill_rm_name();
            offer_letter_link();
            hidtab.Value = "0";
            fill_branch_name();
            //getGrideview();
            //attendance tab
            //Notification_panel.Visible = false;
            //btn_reports.Visible = false;
            Panel1.Visible = false;
            // pnl_branch.Visible = false;
            btn_attendance.Visible = false;
            // approval_panel.Visible = false;
            //reject_panel.Visible = false;
            // panel_deployment.Visible = false;
            // approval_finance_panel.Visible = false;
            Panel6.Visible = false;
            Panel10.Visible = false;

            Panel10.Visible = false;
            Panel21.Visible = false;
            gv_reject_panel.Visible = false;
            att_upload_panel.Visible = false;
            gv_approve_panel.Visible = false;
            gv_deployment_panel.Visible = false;
            btn_save.Visible = false;
            btn_approve.Visible = false;
            //chaitali code end
        }
        link_send = ViewState["link_send"].ToString();
        emp_details_uploaded = ViewState["emp_details_uploaded"].ToString();
        offer_letter_send = ViewState["offer_letter_send"].ToString();
        offer_letter_accepted = ViewState["offer_letter_accepted"].ToString();
        offer_letter_rejected = ViewState["offer_letter_rejected"].ToString();


        //chaitali code start
        approve_by_rm = ViewState["approve_by_rm"].ToString();
        approve_by_bm = ViewState["approve_by_bm"].ToString();
        rejected_by_bm = ViewState["rejected_by_bm"].ToString();
        atte_not_approve_rm = ViewState["atte_not_approve_rm"].ToString();
        by_rm = ViewState["by_rm"].ToString();
        by_bm = ViewState["by_bm"].ToString();
        by_bm_reject = ViewState["by_bm_reject"].ToString();
        not_approve_rm = ViewState["not_approve_rm"].ToString();


        Panel_1.Visible = false;
        Panel_2.Visible = false;
        rm_ddl.Visible = false;
        gv_reject_panel.Visible = false;
        gv_approve_panel.Visible = false;
        gv_deployment_panel.Visible = false;
        //chaitali code end
    }
    protected void fill_branch_name()
    {
        try
        {
            d1.con.Open();

            MySqlCommand cmd_1 = new MySqlCommand("SELECT  unit_name,unit_code  FROM pay_unit_master INNER JOIN pay_cluster_details ON pay_cluster_details.comp_code = pay_unit_master.comp_code AND pay_cluster_details.client_code = pay_unit_master.client_code AND zone_name = txt_zone WHERE pay_unit_master.comp_code='" + Session["comp_code"].ToString() + "' and pay_unit_master.client_code='" + Session["client_code"].ToString() + "' and cluster_code='" + Session["cluster_code"].ToString() + "' and branch_status = 0", d1.con);
            MySqlDataAdapter cad1 = new MySqlDataAdapter(cmd_1);
            DataTable ds1 = new DataTable();
            cad1.Fill(ds1);
            if (ds1.Rows.Count > 0)
            {
                ddl_unit.DataSource = ds1;
                ddl_unit.DataTextField = ds1.Columns[0].ToString();
                ddl_unit.DataValueField = ds1.Columns[1].ToString();
                ddl_unit.DataBind();

            }
            d1.con.Close();
            ddl_unit.Items.Insert(0, "Select");
           
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            d1.con.Close();
        }

    }
    protected void fill_rm_name()
    {
        try
        {
            d1.con.Open();
            //unit wise
            // MySqlCommand cmd_1 = new MySqlCommand("select rm_name,emp_code from pay_rm_details  WHERE comp_code='" + Session["comp_code"].ToString() + "' and unit_code='" + Session["CODE_UNIT"].ToString() + "'", d1.con);

            //cluster wise
            MySqlCommand cmd_1 = new MySqlCommand("select rm_name,emp_code from pay_rm_details  WHERE comp_code='" + Session["comp_code"].ToString() + "' and cluster_code='" + Session["cluster_code"].ToString() + "'", d1.con);
            MySqlDataAdapter cad1 = new MySqlDataAdapter(cmd_1);
            DataTable ds1 = new DataTable();
            cad1.Fill(ds1);
            if (ds1.Rows.Count > 0)
            {
                ddl_rm.DataSource = ds1;
                ddl_rm.DataTextField = ds1.Columns[0].ToString();
                ddl_rm.DataValueField = ds1.Columns[1].ToString();
                ddl_rm.DataBind();



                ddl_rm_summary.DataSource = ds1;
                ddl_rm_summary.DataTextField = ds1.Columns[0].ToString();
                ddl_rm_summary.DataValueField = ds1.Columns[1].ToString();
                ddl_rm_summary.DataBind();
            }
            d1.con.Close();
            ddl_rm.Items.Insert(0, "Select");
            ddl_rm_summary.Items.Insert(0, "ALL");
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            d1.con.Close();
        }

    }
    public void getGrideview()
    {
        MySqlDataAdapter dr = null;
        if (ddl_rm_offer_letter.SelectedValue != "ALL")
        {
            dr = new MySqlDataAdapter("select pay_rm_emp_details.id,rm_name,pay_rm_emp_details.emp_code,CONCAT(COALESCE(pay_rm_emp_details.`emp_name`,''),' ',COALESCE(`middle_name`,''),' ',COALESCE(`last_name`,'')) as 'emp_name', father_name,date_of_birth,designation,pay_rm_emp_details.gender,email_id,mob_no2,salary_amount,send_email_flag, date_format(last_updated,'%d/%m/%Y %h:%i:%s %p') as last_updated, CASE WHEN send_email_flag = '0' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '1' THEN 'In Bucket of Employee' WHEN send_email_flag = '2' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '3' THEN 'In Bucket of Licesing Team' WHEN send_email_flag = '4' THEN 'In Bucket of Employee' WHEN send_email_flag = '5' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '6' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '7' THEN 'In Bucket of ZM' WHEN send_email_flag = '8' THEN 'In Bucket of BM' WHEN send_email_flag = '9' THEN 'In Bucket of Employee' WHEN send_email_flag = '10' THEN 'In Bucket of Employee' WHEN send_email_flag = '11' THEN 'Employee Joined' WHEN send_email_flag = '12' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '13' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '14' THEN 'In Bucket of Employee' WHEN send_email_flag = '15' THEN 'In Bucket of ZM' WHEN send_email_flag = '16' THEN 'In Bucket of IHMS Admin' END AS 'In_Bucket',rejected_reason,cluster_name, pay_employee_master.emp_name AS so_jso_name from pay_rm_emp_details LEFT OUTER JOIN pay_employee_master ON pay_rm_emp_details.so_jso_code = pay_employee_master.emp_code LEFT OUTER JOIN pay_cluster_details ON pay_rm_emp_details.cluster_code = pay_cluster_details.cluster_code where pay_rm_emp_details.cluster_code='" + Session["cluster_code"].ToString() + "' and pay_rm_emp_details.rm_code='" + ddl_rm_offer_letter.SelectedValue + "'  order by last_updated desc", d.con);
            //dr = new MySqlDataAdapter("select id,rm_name,emp_code,emp_name, father_name,date_of_birth,designation,gender,email_id,mob_no2,salary_amount,send_email_flag, date_format(last_updated,'%d/%m/%Y %h:%i:%s %p') as last_updated from pay_rm_emp_details where unit_code='" + Session["CODE_UNIT"].ToString() + "' and rm_code='" + ddl_rm_offer_letter.SelectedValue + "'  order by last_updated desc", d.con);
        }
        else
        {
            dr = new MySqlDataAdapter("select pay_rm_emp_details.id,rm_name,pay_rm_emp_details.emp_code,CONCAT(COALESCE(pay_rm_emp_details.`emp_name`,''),' ',COALESCE(`middle_name`,''),' ',COALESCE(`last_name`,'')) as 'emp_name', father_name,date_of_birth,designation,pay_rm_emp_details.gender,email_id,mob_no2,salary_amount,send_email_flag, date_format(last_updated,'%d/%m/%Y %h:%i:%s %p') as last_updated, CASE WHEN send_email_flag = '0' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '1' THEN 'In Bucket of Employee' WHEN send_email_flag = '2' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '3' THEN 'In Bucket of Licesing Team' WHEN send_email_flag = '4' THEN 'In Bucket of Employee' WHEN send_email_flag = '5' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '6' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '7' THEN 'In Bucket of ZM' WHEN send_email_flag = '8' THEN 'In Bucket of BM' WHEN send_email_flag = '9' THEN 'In Bucket of Employee' WHEN send_email_flag = '10' THEN 'In Bucket of Employee' WHEN send_email_flag = '11' THEN 'Employee Joined' WHEN send_email_flag = '12' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '13' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '14' THEN 'In Bucket of Employee' WHEN send_email_flag = '15' THEN 'In Bucket of ZM' WHEN send_email_flag = '16' THEN 'In Bucket of IHMS Admin' END AS 'In_Bucket',rejected_reason,cluster_name, pay_employee_master.emp_name AS so_jso_name from pay_rm_emp_details LEFT OUTER JOIN pay_employee_master ON pay_rm_emp_details.so_jso_code = pay_employee_master.emp_code LEFT OUTER JOIN pay_cluster_details ON pay_rm_emp_details.cluster_code = pay_cluster_details.cluster_code where pay_rm_emp_details.cluster_code='" + Session["cluster_code"].ToString() + "'  order by last_updated desc", d.con);
           // dr = new MySqlDataAdapter("select id,rm_name,emp_code,emp_name, father_name,date_of_birth,designation,gender,email_id,mob_no2,salary_amount,send_email_flag, date_format(last_updated,'%d/%m/%Y %h:%i:%s %p') as last_updated from pay_rm_emp_details where unit_code='" + Session["CODE_UNIT"].ToString() + "'  order by last_updated desc", d.con);
        }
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
            e.Row.Cells[11].Text = rm_email.status_text(e.Row.Cells[11].Text);
        }
       
        //e.Row.Cells[1].Visible = false;
        e.Row.Cells[10].Visible = false;
    }
    protected void ddl_designation_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_designation.SelectedValue == "JSO")
        {
            level_ddl.Visible = true;
        }
        else
        {
            level_ddl.Visible = false;
        }
    }
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        //string empCode = Id_As_Per_DOB();
        //as per cluster
        string unit_code = "", state_name="";
        if (ddl_unit.SelectedValue != "Select")
        {
            unit_code = "" + ddl_unit.SelectedValue + "";
            state_name = d.getsinglestring("select state_name from pay_unit_master  WHERE comp_code='" + Session["comp_code"] + "' and unit_code = '" + ddl_unit.SelectedValue + "' ");
        }
        if (ddl_rm.SelectedValue != "Select")
        {
            unit_code = d.getsinglestring("select unit_code from pay_rm_details  WHERE comp_code='" + Session["comp_code"] + "' and cluster_code='" + Session["cluster_code"].ToString() + "' and emp_code='" + ddl_rm.SelectedValue + "'");
            state_name = d.getsinglestring("select state from pay_rm_details  WHERE comp_code='" + Session["comp_code"] + "' and cluster_code='" + Session["cluster_code"].ToString() + "' and emp_code='" + ddl_rm.SelectedValue + "'");
        }
         string id = d.getsinglestring("insert into pay_rm_emp_details (comp_code,client_code,emp_name,mob_no2,email_id,designation,level,rm_code,rm_name,unit_code,branch_manager,state_name,send_link_by,cluster_code,last_updated,zonal_code) values ('" + Session["COMP_CODE"].ToString() + "','" + Session["CLIENT_CODE"].ToString() + "','" + txt_eename.Text + "'," + txt_mobile.Text + ",'" + txt_email.Text + "','" + ddl_designation.SelectedValue + "','" + (ddl_designation.SelectedValue == "JSO" ? ddl_level.SelectedValue : "") + "','" + ddl_rm.SelectedValue + "','" + ddl_rm.SelectedItem + "','" + unit_code + "','" + Session["head_name"].ToString() + "','" + state_name + "','BM','" + Session["cluster_code"].ToString() + "',now(),'" + Session["zone"].ToString() + "');select max(id) from pay_rm_emp_details");
        //d.operation("insert into pay_rm_emp_details (comp_code,emp_code,client_code,emp_name,mob_no2,email_id) values ('" + Session["COMP_CODE"].ToString() + "','" + empCode + "','" + Session["CLIENT_CODE"].ToString() + "','" + r[0].ToString() + "','" + r[1].ToString() + "','" + r[2].ToString() + "')");
        SendHtmlFormattedEmail(id, txt_eename.Text, txt_email.Text, "", "");
        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Link Sent Successfully');", true);
        getGrideview();
    }
    protected void btn_open_ess_Click(object sender, EventArgs e)
    {
        // string empCode = Id_As_Per_DOB();
        //as per cluster
        string unit_code = "", state_name = "";
        if (ddl_unit.SelectedValue != "Select")
        {
            unit_code = "" + ddl_unit.SelectedValue + "";
            state_name = d.getsinglestring("select state_name from pay_unit_master  WHERE comp_code='" + Session["comp_code"] + "' and unit_code = '" + ddl_unit.SelectedValue + "' ");
        }
        if (ddl_rm.SelectedValue != "Select")
        {
            unit_code = d.getsinglestring("select unit_code from pay_rm_details  WHERE comp_code='" + Session["comp_code"] + "' and cluster_code='" + Session["cluster_code"].ToString() + "' and emp_code='" + ddl_rm.SelectedValue + "'");
            state_name = d.getsinglestring("select state from pay_rm_details  WHERE comp_code='" + Session["comp_code"] + "' and cluster_code='" + Session["cluster_code"].ToString() + "' and emp_code='" + ddl_rm.SelectedValue + "'");
        }
        string id = d.getsinglestring("insert into pay_rm_emp_details (comp_code,client_code,emp_name,mob_no2,email_id,designation,level,send_email_flag,rm_code,rm_name,unit_code,branch_manager,state_name,send_link_by,cluster_code,last_updated,zonal_code) values ('" + Session["COMP_CODE"].ToString() + "','" + Session["CLIENT_CODE"].ToString() + "','" + txt_eename.Text + "'," + txt_mobile.Text + ",'" + txt_email.Text + "','" + ddl_designation.SelectedValue + "','" + (ddl_designation.SelectedValue == "JSO" ? ddl_level.SelectedValue : "") + "',0,'" + ddl_rm.SelectedValue + "','" + ddl_rm.SelectedItem + "','" + unit_code + "','" + Session["head_name"].ToString() + "','" + state_name + "','BM','" + Session["cluster_code"].ToString() + "',now(),'" + Session["zone"].ToString() + "');select max(id) from pay_rm_emp_details");
        //SendHtmlFormattedEmail(id, txt_eename.Text, txt_email.Text, "", "");
        string targetURL = d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id;
        //System.Diagnostics.Process.Start(targetURL);
        Response.Write("<script>window.open('" + targetURL + "');</script>");
    }
    protected void btnclose_Click(object sender, EventArgs e)
    {
        txt_eename.Text = "";
        txt_email.Text = "";
        txt_mobile.Text = "";
        ddl_designation.SelectedIndex = 0;
        ddl_level.SelectedValue = "";

    }
    protected string Id_As_Per_DOB()
    {
        MySqlCommand cmdmax = new MySqlCommand();
        string initcode = "";
        string returnEmployeeid = "";
        //
        try
        {
            cmdmax = new MySqlCommand("SELECT MAX(CAST(SUBSTRING(emp_code, 4, length(emp_code)-3)+1 AS UNSIGNED)) FROM pay_rm_emp_details WHERE comp_code='" + Session["comp_code"].ToString() + "'", d1.con1);
            initcode = "RM";
            d1.con1.Open();
            MySqlDataReader drmax = cmdmax.ExecuteReader();
            if (drmax.Read())
            {
                int max_empcode = int.Parse(drmax.GetValue(0).ToString());
                if (max_empcode >= 0 && max_empcode < 99)
                {
                    returnEmployeeid = initcode.ToString() + "000" + max_empcode;
                }
                else if (max_empcode >= 100 && max_empcode < 1000)
                {
                    returnEmployeeid = initcode.ToString() + "00" + max_empcode;
                }
                else if (max_empcode >= 1000 && max_empcode < 10000)
                {
                    returnEmployeeid = initcode.ToString() + "0" + max_empcode;
                }
                else if (max_empcode == 10000)
                {
                    returnEmployeeid = initcode.ToString() + "" + max_empcode;
                }
            }
            else
            {
                returnEmployeeid = "RM01";
            }
            drmax.Close();
            d1.con1.Close();
            return returnEmployeeid;
        }
        catch (Exception er)
        {
            throw er;
        }
        finally
        {

            d1.con1.Close();

        }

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
                body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"> <html xmlns=\"http://www.w3.org/1999/xhtml\"> <body> <h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\">Hello <b>{empName}</b>,<br /><br /> <h2 style = \"font-family:Arial;font-size:9pt; text-align:left;\">Request you to complete your joining formalities by using the below link. </h2><h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">{accept_url}   <h2 />   <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">We would like to have your response with in 7 (Seven) working Days.</h2> <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">Please feel free to contact us in case of any query/clarification.</h2 > <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >We are looking forward to have you in our team.</h2> <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >~Best regards,<br />Ms. Deepali Kakade<br /> +91 7276246202<br /> <b>Email ID:</b> supportdesk@ihmsindia.com<br /> <b>Immediate Reporting :</b> Ms. Rakshanda<br /> <b>Email ID :</b> account1@ihmsindia.com<br />  </h2>  </body> </html>";

                body = body.Replace("{accept_url}", d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id);//Change aspx file name here
                body = body.Replace("{empName}", empName); // Employee Name here
            }
            else
            {
                body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"> <html xmlns=\"http://www.w3.org/1999/xhtml\"> <body> <h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\">Hello <b>{empName}</b>,<br /><br /> <h2 style = \"font-family:Arial;font-size:9pt; text-align:left;\">Request you to complete your joining formalities by using the below link. </h2><h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">{accept_url}   <h2 />   <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">We would like to have your response with in 7 (Seven) working Days.</h2> <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">Please feel free to contact us in case of any query/clarification.</h2 > <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >We are looking forward to have you in our team.</h2> <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >~Best regards,<br />Ms. Deepali Kakade<br /> +91 7276246202<br /> <b>Email ID:</b> supportdesk@ihmsindia.com<br /> <b>Immediate Reporting :</b> Ms. Rakshanda<br /> <b>Email ID :</b> account1@ihmsindia.com<br />  </h2>  </body> </html>";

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
                d.operation("update pay_rm_emp_details set send_email_flag ='1', last_updated = now(),link_send_datetime=NOW() where id=" + id.ToString());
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
    protected void lnk_reject_Command(object sender, CommandEventArgs e)
    {

        string emp_code = e.CommandArgument.ToString();
        //string employee_email_id = gv_RMEmployee_Details.SelectedRow.Cells[1].Text;
        string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ',' });
        string empCode = commandArgs[0];
        //string empMailId = commandArgs[1];
        //string empName = commandArgs[2];
        //string url = OfferletterPdfSend(empCode, empName);
        //SendHtmlOfferletterEmail(empCode, empName, empMailId, "Software", "", url);
        d.operation("update pay_rm_emp_details set send_email_flag =7, last_updated = now(),BM_Approved_datetime=now() where id='" + empCode + "'");
        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Approved Successfully');", true);
        Panel_1.Visible = true;
        getGrideview();
    }
    //public string OfferletterPdfSend(string empCode, string empName)
    //{

    //    //string thisMonth = SELECT_DATE.Substring(0, 2).ToString();
    //    //string thisYear = SELECT_DATE.Substring(3);
    //    //string getmonthtotalDays = thisYear + "-" + thisMonth + "-" + "18";
    //    //string getModifiedMonth = getMonth(thisMonth);
    //    bool auth = false;
    //    DateTimeFormatInfo mfi = new DateTimeFormatInfo();
    //    //string month_name = mfi.GetMonthName(int.Parse(thisMonth.ToString()));
    //    string headerpath = null;
    //    string footerpath = null;
    //    try
    //    {
    //        DAL d = new DAL();
    //        ReportDocument crystalReport = new ReportDocument();
    //        string query = "";

    //        string path1 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\");
    //        string ot_applicable = d.getsinglestring("SELECT comp_logo from pay_company_master where comp_code = '" + Session["COMP_CODE"].ToString() + "'");
    //        string companyimagepath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\" + ot_applicable);

    //        // string folderPath1 = FolderDetails.site_auditpath;
    //        string folderPath1 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/site_audit/"));

    //        string folderPath2 = folderPath1.Replace("/", @"\");
    //        string folderPath = folderPath2.Replace("\\", "\\\\");

    //        // crystalReport.Load(HttpContext.Current.Server.MapPath("~/offer_letter.rpt"));
    //        crystalReport.Load(HttpContext.Current.Server.MapPath("~/Feed_Back_Send.rpt"));
    //        //string month_year = month_name + " " + thisYear;
    //        // string month_year = thisMonth + " " + thisYear;
    //        //crystalReport.DataDefinition.FormulaFields["salary_monthyear"].Text = @"'" + month_year + "'";
    //        //crystalReport.DataDefinition.FormulaFields["company_image_path"].Text = @"'" + companyimagepath + "'";

    //        if (Session["COMP_CODE"].ToString() == "C02")
    //        {
    //            headerpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_header.png");
    //            footerpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_footer.png");
    //            crystalReport.DataDefinition.FormulaFields["headerimagepath1"].Text = @"'" + headerpath + "'";
    //            crystalReport.DataDefinition.FormulaFields["footerimagepath"].Text = @"'" + footerpath + "'";
    //        }
    //        else
    //        {
    //            headerpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_header.png");
    //            footerpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer.png");
    //            crystalReport.DataDefinition.FormulaFields["headerimagepath1"].Text = @"'" + headerpath + "'";
    //            crystalReport.DataDefinition.FormulaFields["footerimagepath"].Text = @"'" + footerpath + "'";
    //        }

    //        // query = "SELECT concat('THIS IS TO BE INFORM YOU THAT WE ARE ',pay_company_master.company_name,', @@@@@@@@EMPLOYEE NAME - ',pay_employee_master.emp_name,'  @@@@@@@@EMPLOYEE ID - ',pay_employee_master.id_as_per_dob,' @@@@@@@@DESIGNATION - ',pay_grade_master.grade_desc,' @@@@@@@@DEPLOYED CLIENT & ADDRESS - ',pay_client_master.client_name,' ',pay_unit_master.unit_add2,'. @@@@@@@@JOINING DATE -  ',upper(DATE_FORMAT(pay_employee_master.joining_date, '%D %b %Y'))) as 'rightfooterpath', pay_employee_master.emp_name,pay_grade_master.grade_desc, pay_client_master.client_name, pay_unit_master.UNIT_CITY as 'unit_name', pay_unit_master.unit_add2, pay_employee_master.id_as_per_dob AS 'ihmscode', DATE_FORMAT(pay_employee_master.offer_letter_send_date, '%d-%m-%Y') AS 'joining_date',DATE_FORMAT(pay_employee_master.joining_date, '%d-%m-%Y') AS 'company_contact_no', upper(pay_company_master.company_name) as company_name, upper(pay_company_master.address1) as address1, pay_company_master.city,  pay_company_master.state, pay_unit_master.state_name, pay_company_master.company_contact_no, pay_company_master . address1  as  address1 ,'" + leftfooterpath + "' as 'leftfooterpath' ,'" + stamppath + "' as 'stappath',CONCAT(UPPER( pay_company_master . company_name ), ',',  pay_company_master . address1 , ',',  pay_company_master . city , ',',  pay_company_master . state ) AS 'emp_name',offer_letter_amount as 'emp_code' FROM pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_company_master ON pay_employee_master.comp_code = pay_company_master.comp_code INNER JOIN pay_grade_master ON pay_employee_master.comp_code = pay_grade_master.comp_code AND pay_employee_master.grade_code = pay_grade_master.grade_code where  pay_unit_master.unit_code in(" + obj + ") and pay_employee_master.comp_code='" + dr.GetValue(0).ToString() + "' and emp_code in(" + offer_letter_list + ")  and offer_letter_email = 0 and left_date is null  and pay_employee_master.client_code = '" + where_client_code + "'";


    //        query = "SELECT pay_site_audit.id, pay_unit_master.STATE_NAME AS 'state_name', CONCAT((SELECT DISTINCT (STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME), '_', UNIT_CITY, '_', UNIT_ADD1, '_', UNIT_NAME) AS 'unit_name', DATE_FORMAT(cur_date, '%d/%m/%Y %H:%i') AS 'visit_date', (SELECT CASE Employee_type WHEN 'Reliever' THEN CONCAT(emp_name, '-', 'Reliever') ELSE emp_name END AS 'EMP_NAME' FROM pay_employee_master WHERE emp_code = pay_site_audit.emp_code) AS 'emp_code', grade_name, (CASE grade_name WHEN 'HOUSEKEEPING' THEN CONCAT('Meet to concern person ? :- ', que_1_ans) WHEN 'SECURITY GUARD' THEN CONCAT('Meet to concern person ? :- ', que_1_ans) WHEN 'R&M' THEN CONCAT('Meet to concern person ? :- ', que_1_ans) ELSE CONCAT('Meet to concern person ? :- ', que_1_ans) END) AS 'que_1_ans', CONCAT('" + folderPath + "', que_1_path) as que_1_path, (CASE grade_name WHEN 'HOUSEKEEPING' THEN CONCAT('Meet to housekeeping employee ? :- ', que_2_ans) WHEN 'SECURITY GUARD' THEN CONCAT('Meet to security guard employee ? :- ', que_2_ans) WHEN 'R&M' THEN CONCAT('Check wiring  ? :- ', que_2_ans) ELSE CONCAT('Meet to housekeeping employee ? :- ', que_2_ans) END) AS 'que_2_ans', CONCAT('" + folderPath + "', que_2_path) AS 'que_2_path', (CASE grade_name WHEN 'HOUSEKEEPING' THEN CONCAT('Check dressup & grooming? :- ', que_3_ans) WHEN 'SECURITY GUARD' THEN CONCAT('Check dressup & grooming ? :- ', que_3_ans) WHEN 'R&M' THEN CONCAT('Check electrical / electronics items? :- ', que_3_ans) ELSE CONCAT('Check dressup & grooming? :- ', que_3_ans) END) AS 'que_3_ans', CONCAT('" + folderPath + "', que_3_path) AS que_3_path, (CASE grade_name WHEN 'HOUSEKEEPING' THEN CONCAT('Check I-card & shooes ? :- ', que_4_ans) WHEN 'SECURITY GUARD' THEN CONCAT('Check I-card & shooes ? :- ', que_4_ans) WHEN 'R&M' THEN CONCAT('Check furniture ? :- ', que_4_ans) ELSE CONCAT('Check I-card & shooes ? :- ', que_4_ans) END) AS 'que_4_ans', CONCAT('" + folderPath + "', que_4_path) AS que_4_path, (CASE grade_name WHEN 'HOUSEKEEPING' THEN CONCAT('Check office cleaning  ? :- ', que_5_ans) WHEN 'SECURITY GUARD' THEN CONCAT('Guard maintain register proparly ? :- ', que_5_ans) WHEN 'R&M' THEN CONCAT('Check plumbing work? :- ', que_5_ans) ELSE CONCAT('Check office cleaning  ? :- ', que_5_ans) END) AS 'que_5_ans', CONCAT('" + folderPath + "', que_5_path) AS que_5_path, (CASE grade_name WHEN 'HOUSEKEEPING' THEN CONCAT('Check washroom cleaning ? :- ', que_6_ans) WHEN 'SECURITY GUARD' THEN CONCAT('Guard is present on place  ? :- ', que_6_ans) WHEN 'R&M' THEN CONCAT('Is there any query or concerns ? :- ', que_6_ans) ELSE CONCAT('Check washroom cleaning ? :- ', que_6_ans) END) AS 'que_6_ans', CONCAT('" + folderPath + "', que_6_path) AS que_6_path, location, comment, remark, (CASE android_flag WHEN 0 THEN 'Pending' WHEN 2 THEN 'Reject' WHEN 1 THEN 'Approved' WHEN 4 THEN 'Mail Send' WHEN 3 THEN 'Completed' ELSE '' END) AS 'Status' ,client_name as 'client_code' FROM pay_site_audit INNER JOIN pay_unit_master ON pay_site_audit.comp_code = pay_unit_master.comp_code AND pay_site_audit.unit_code = pay_unit_master.unit_code inner join pay_client_master on pay_site_audit.comp_code = pay_client_master.comp_code AND pay_site_audit.client_code = pay_client_master.client_code WHERE pay_site_audit.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_site_audit.client_code = '4' ORDER BY pay_site_audit.id DESC  ";


    //        DataTable dt = new DataTable();
    //        MySqlCommand cmd = new MySqlCommand(query);
    //        MySqlDataReader sda = null;
    //        cmd.Connection = d.con;
    //        d.con.Open();
    //        sda = cmd.ExecuteReader();
    //        dt.Load(sda);
    //        d.con.Close();
    //        if (dt.Rows.Count > 0)
    //        {
    //            crystalReport.Refresh();
    //        }
    //        crystalReport.Refresh();
    //        crystalReport.SetDataSource(dt);
    //        CrystalDecisions.Shared.ExportOptions CrExportOptions;
    //        DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
    //        PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
    //        string path = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Logs\\");
    //        path = path.Replace("\\", "\\\\");
    //        string EMP_CODE = "";
    //        CrDiskFileDestinationOptions.DiskFileName = path + EMP_CODE + "_" + ".pdf";
    //        CrExportOptions = crystalReport.ExportOptions;
    //        {
    //            CrExportOptions.ExportDestinationType = ExportDestinationType.DiskFile;
    //            CrExportOptions.ExportFormatType = ExportFormatType.PortableDocFormat;
    //            CrExportOptions.DestinationOptions = CrDiskFileDestinationOptions;
    //            CrExportOptions.FormatOptions = CrFormatTypeOptions;
    //        }
    //        crystalReport.Export();
    //        //crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, this.Response, false, "Feed_Back_Send.pdf");
    //        crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Offer_Letter_" + empName + ".pdf");

    //        CrDiskFileDestinationOptions = null;
    //        CrExportOptions = null;
    //        CrFormatTypeOptions = null;
    //        crystalReport.Dispose();
    //        string url = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Offer_Letter_" + empName + ".pdf";
    //        return url;

    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    finally
    //    {
    //        d.con.Close();
    //        //log.Error("Android - finally GetSalaryData....");
    //        //Working_details wd = new Working_details();
    //        //int res = wd.WorkingInsert(Session["COMP_CODE"].ToString(), Session["UNIT_NAME"].ToString(), Session["LOGIN_ID"].ToString(), "Salary Slip", ddl_client.SelectedValue.ToString(), ddl_client.SelectedItem.ToString(), ddl_unit.SelectedValue.ToString(), ddl_unit.SelectedItem.ToString(), "Staff Salary Slip Download");//insert agrs

    //    }
    //}
    //public void SendHtmlOfferletterEmail(string id, string empName, string empEmailId, string empDesignation, string link_expire_date, string URL)
    //{
    //    try
    //    {
    //        // string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
    //        string body = "";


    //        body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"><html xmlns=\"http://www.w3.org/1999/xhtml\"><head><title></title><style>.accept{padding:10px;text-align:center;width:100%;background-color:#090;color:#fff;font-size: 15px;font-weight: bold;}.accept:hover{background-color:#0c0;}button a{color: #fff;}.reject{padding:10px;text-align:center;width:100%;background-color:#f00;color:#fff;font-size: 15px;font-weight: bold;}.reject:hover{background-color:#900;}.table1 th td{border:1px solid #000;}</style></head><body><br/><br/><h2 style = \"font-family:Arial;font-size:10pt; text-align:center;\"><b>Hello {UserName}, Please find the attached Offer Letter.<br/><br/> Please click the below approve button for confirmation.</b></h2>    <br>    <table  align=\"center\" cellspacing=\"5\" cellpadding=\"10\" style = \"font-family:Arial;font-size:10pt;\"><tr><td align=\"center\" style=\"background-color:#090;\"><button class=\"accept\" ><a href=\"{accept_url}\" ><span>Approve Offer</span></a></button></td><td align=\"center\" style=\"background-color:#f00;\"><button class=\"reject\" ><a href=\"{reject_url}\" ><span>Reject Offer</span></a></button></td></tr></table></body></html>";

    //        body = body.Replace("{accept_url}", d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id + "&B=Accept");//Change aspx file name here
    //        body = body.Replace("{reject_url}", d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id + "&B=Reject");//Change aspx file name here
    //        body = body.Replace("{UserName}", empName); // Employee Name here


    //        using (MailMessage mailMessage = new MailMessage())
    //        {
    //            mailMessage.From = new MailAddress(ConfigurationManager.AppSettings["UserName"]);//from email id
    //            //mailMessage.From = new MailAddress("adminservices.pune@ihms.co.in");//from email id
    //            mailMessage.Subject = "IH&MS - Please find the attached Offer Letter";
    //            mailMessage.Body = body;
    //            mailMessage.Attachments.Add(new Attachment(URL));

    //            mailMessage.IsBodyHtml = true;
    //            //mailMessage.To.Add(new MailAddress("vinod@celtsoft.com"));//Change To email id here
    //            mailMessage.To.Add(new MailAddress(empEmailId.ToString()));//Change To email id here
    //            SmtpClient smtp = new SmtpClient();
    //            smtp.Host = ConfigurationManager.AppSettings["Host"];
    //            smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableSsl"]);
    //            System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
    //            NetworkCred.UserName = ConfigurationManager.AppSettings["UserName"];//from email id
    //            NetworkCred.Password = ConfigurationManager.AppSettings["Password"];//from email id password
    //            //NetworkCred.UserName = "adminservices.pune@ihms.co.in";//from email id
    //            //NetworkCred.Password = "pune@321";//from email id password
    //            smtp.UseDefaultCredentials = true;
    //            smtp.Credentials = NetworkCred;
    //            smtp.Port = int.Parse(ConfigurationManager.AppSettings["Port"]);
    //            smtp.Send(mailMessage);
    //            d.operation("update pay_rm_emp_details set send_email_flag ='1' where emp_code='" + id.ToString() + "'");
    //        }
    //    }
    //    catch (Exception ee)
    //    {
    //        throw ee;
    //    }
    //    finally
    //    {
    //    }
    //}
    protected void gv_RMEmployee_Details_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_RMEmployee_Details.UseAccessibleHeader = false;
            gv_RMEmployee_Details.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }
    protected void ddl_approval_type_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        Panel_1.Visible = false;
        Panel_2.Visible = false;
        rm_ddl.Visible = false;
        if (ddl_approval_type.SelectedValue == "1")
        {
            Panel_1.Visible = true;
            rm_ddl.Visible = true;
            //chaitali code
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("select distinct(rm_name),rm_code from pay_rm_emp_details where comp_code='" + Session["comp_code"].ToString() + "'  and cluster_code='" + Session["cluster_code"].ToString() + "' GROUP BY rm_code order by 1", d1.con);
            d1.con.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_rm_offer_letter.DataSource = dt_item;
                    ddl_rm_offer_letter.DataTextField = dt_item.Columns[0].ToString();
                    ddl_rm_offer_letter.DataValueField = dt_item.Columns[1].ToString();
                    ddl_rm_offer_letter.DataBind();
                }
                dt_item.Dispose();

                d1.con.Close();
                ddl_rm_offer_letter.Items.Insert(0, "ALL");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con.Close();
            }
            getGrideview();
        }
        else if (ddl_approval_type.SelectedValue == "2")
        {
            Panel_2.Visible = true;
            show_attedance_link();
            //chaitali code 04-04-2021
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select distinct unit_name,pay_rm_emp_details.unit_code from pay_rm_emp_details  inner join pay_unit_master on pay_rm_emp_details.comp_code=pay_unit_master.comp_code and pay_rm_emp_details.unit_code=pay_unit_master.unit_code where pay_rm_emp_details.comp_code='" + Session["comp_code"].ToString() + "' and cluster_code='" + Session["cluster_code"].ToString() + "'", d2.con);
            d2.con.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_branch_name.DataSource = dt_item;
                    ddl_branch_name.DataTextField = dt_item.Columns[0].ToString();
                    ddl_branch_name.DataValueField = dt_item.Columns[1].ToString();
                    ddl_branch_name.DataBind();
                }
                dt_item.Dispose();

                d2.con.Close();
                ddl_branch_name.Items.Insert(0, "Select");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con.Close();
                Panel_2.Visible = true;
            }
        }
    }
    //chaitali code for attendance tab
    //protected void ddl_client_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    hidtab.Value = "1";
    //    Panel_2.Visible = true;
    //    if (ddl_client.SelectedValue != "Select")
    //    {

    //        //State
    //        ddl_state.Items.Clear();
    //        ddl_unitcode.Items.Clear();
    //        System.Data.DataTable dt_item = new System.Data.DataTable();
    //        //  MySqlDataAdapter cmd_item = new MySqlDataAdapter("select distinct(STATE_NAME) from pay_client_state_role_grade where comp_code='" + Session["COMP_CODE"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "' ", d.con);
    //        MySqlDataAdapter cmd_item = new MySqlDataAdapter("select distinct(STATE_NAME) from pay_client_state_role_grade where comp_code='" + Session["COMP_CODE"].ToString() + "' and client_code = '" + Session["client_code"].ToString() + "' and unit_code in(select unit_code from pay_unit_master where comp_code='" + Session["COMP_CODE"].ToString() + "' and client_code = '" + Session["client_code"].ToString() + "' AND unit_code = '"+Session["CODE_UNIT"].ToString()+"' AND (branch_close_date is null || branch_close_date = '' ||branch_close_date  >= STR_TO_DATE('01/" + txttodate.Text + "', '%d/%m/%Y'))) order by state_name ", d.con);
    //        d.con.Open();
    //        try
    //        {
    //            cmd_item.Fill(dt_item);
    //            if (dt_item.Rows.Count > 0)
    //            {
    //                ddl_state.DataSource = dt_item;
    //                ddl_state.DataTextField = dt_item.Columns[0].ToString();
    //                ddl_state.DataValueField = dt_item.Columns[0].ToString();
    //                ddl_state.DataBind();
    //            }
    //            dt_item.Dispose();
    //            d.con.Close();
    //            ddl_state.Items.Insert(0, "Select");
    //        }
    //        catch (Exception ex) { throw ex; }
    //        finally
    //        {
    //            d.con.Close();
    //            ddl_unitcode.Items.Clear();
    //        }
    //    }

    //    // ddl_state_SelectedIndexChanged(null, null);
    //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
    //}
    //protected void ddl_state_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    // txttodate.Text = "";
    //    hidtab.Value = "1";
    //    Panel_2.Visible = true;
    //    ddl_unitcode.Items.Clear();
    //    System.Data.DataTable dt_item = new System.Data.DataTable();
    //    //comment 30/09 branch_closing  MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CONCAT((SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_NAME,'_',UNIT_ADD1) as UNIT_NAME, unit_code,flag from pay_unit_master where state_name = '" + ddl_state.SelectedValue + "' and comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client.SelectedValue + "' AND UNIT_CODE in(select UNIT_CODE from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE in (" + Session["REPORTING_EMP_SERIES"].ToString() + ") AND client_code='" + ddl_client.SelectedValue + "') AND branch_status = 0  ORDER BY 1", d.con);
    //    // MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CONCAT((SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_NAME,'_',UNIT_ADD1) as UNIT_NAME, unit_code,flag from pay_unit_master where state_name = '" + ddl_state.SelectedValue + "' and comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client.SelectedValue + "' AND UNIT_CODE in(select UNIT_CODE from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE in (" + Session["REPORTING_EMP_SERIES"].ToString() + ") AND client_code='" + ddl_client.SelectedValue + "') AND (branch_close_date is null || branch_close_date = '' ||branch_close_date  >= STR_TO_DATE('01/" + txttodate.Text + "', '%d/%m/%Y'))  ORDER BY 1", d.con);
    //    MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CONCAT((SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_NAME,'_',UNIT_ADD1) as UNIT_NAME, unit_code,flag from pay_unit_master where state_name = '" + ddl_state.SelectedValue + "' and comp_code='" + Session["comp_code"] + "' and client_code = '" + Session["client_code"].ToString() + "' AND UNIT_CODE in(select UNIT_CODE from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND client_code='" + Session["client_code"].ToString() + "' AND unit_code = '" + Session["CODE_UNIT"].ToString() + "') AND (branch_close_date is null || branch_close_date = '' ||branch_close_date  >= STR_TO_DATE('01/" + txttodate.Text + "', '%d/%m/%Y'))  ORDER BY 1", d.con);
    //    d.con.Open();
    //    try
    //    {
    //        cmd_item.Fill(dt_item);
    //        if (dt_item.Rows.Count > 0)
    //        {
    //            ddl_unitcode.DataSource = dt_item;
    //            ddl_unitcode.DataTextField = dt_item.Columns[0].ToString();
    //            ddl_unitcode.DataValueField = dt_item.Columns[1].ToString();
    //            ddl_unitcode.DataBind();
    //            ddl_unitcode.Items.Insert(0, "Select");
    //        }
    //        dt_item.Dispose();
    //        d.con.Close();
    //        //vikas
    //        if (txttodate.Text.Length > 0)
    //        {
    //            // hidden_month.Value = txttodate.Text.Substring(0, 2);
    //            //hidden_year.Value = txttodate.Text.Substring(3);
    //            // gridcalender_update(int.Parse(hidden_month.Value), int.Parse(hidden_year.Value), 0);
    //        }

    //        else
    //        {
    //            Panel1.Visible = false;
    //            // pnl_branch.Visible = false;
    //            // btn_attendance.Visible = false;
    //        }
    //    }
    //    catch (Exception ex) { throw ex; }
    //    finally
    //    {
    //        Session["state_new_emp"] = ddl_state.SelectedValue;
    //        d.con.Close();
    //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
    //    }
    //}
    protected void emp_btn_process_Click(object sender, EventArgs e)
    {
        //MD change
        //  attendance_status();
        hidtab.Value = "1";
        show_attedance_link();
        Panel_2.Visible = true;
        Panel21.Visible = false;
        d.con1.Open();
        string unit_code = "";
        string rm_code = "";
        string function = where_function();
        try
        {
            //for cluster
            string where = "";
            if (ddl_rm_bm.SelectedValue == "ALL")
            {
                where = "";
                unit_code = "select unit_code from pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + Session["client_code"].ToString() + "' and unit_code ='" + ddl_branch_name.SelectedValue + "' and cluster_code='" + Session["cluster_code"].ToString() + "'";
            }
            else
            {
                where = "'" + ddl_rm_bm.SelectedValue + "'";
                unit_code = "select unit_code from pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + Session["client_code"].ToString() + "' and cluster_code='" + Session["cluster_code"].ToString() + "' and unit_code ='" + ddl_branch_name.SelectedValue + "' and rm_code in (" + where + ") ";
            }



            Session["rm_CODE"] = ddl_rm_bm.SelectedValue;
            rm_code = "'" + Session["rm_CODE"].ToString() + "'";




            //chaitali code for approval rm validation
            string emp_code = "";
            if (ddl_rm_bm.SelectedValue != "ALL")
            {
                emp_code = "and rm_code in (" + rm_code + ")";
            }
            else
            {
                emp_code = "";
            }
            string check_rm_approval = d.getsinglestring("select rm_bm_approval_flag from pay_attendance_muster INNER JOIN pay_employee_master ON pay_attendance_muster.COMP_CODE = pay_employee_master.COMP_CODE AND pay_attendance_muster.unit_CODE = pay_employee_master.unit_CODE AND pay_attendance_muster.EMP_CODE = pay_employee_master.EMP_CODE where pay_attendance_muster.comp_code='" + Session["comp_code"].ToString() + "' and  pay_attendance_muster.unit_code in (" + unit_code + ") and pay_attendance_muster.month='" + txttodate.Text.Substring(0, 2) + "' and pay_attendance_muster.year='" + txttodate.Text.Substring(3) + "'" + emp_code + "  ");
            if (check_rm_approval == "0" || check_rm_approval == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attendance Not Approved By RM !!');", true);
                return;
            }
            //chaitali end code

            string grade_name = "";
            //old query
            // MySqlCommand cmd = new MySqlCommand("SELECT (SELECT group_concat( grade_code) FROM pay_grade_master WHERE COMP_CODE = pay_designation_count.comp_code AND GRADE_DESC = pay_designation_count.designation) AS 'grade' FROM pay_designation_count WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' AND unit_code IN ("+unit_code+")", d.con1);
            MySqlCommand cmd = new MySqlCommand("select cast(GROUP_CONCAT(DISTINCT ( grade_code )) as char) as grade FROM  pay_designation_count  inner join pay_grade_master on pay_grade_master. COMP_CODE  =  pay_designation_count . comp_code  AND pay_grade_master. GRADE_DESC  =  pay_designation_count . designation  inner join pay_unit_master on pay_unit_master. COMP_CODE  =  pay_designation_count . comp_code  AND pay_unit_master. unit_code  =  pay_designation_count . unit_code  WHERE pay_unit_master. comp_code  = '" + Session["comp_code"].ToString() + "' AND pay_unit_master. client_code  = '" + Session["CLIENT_CODE"].ToString() + "'  and pay_unit_master.unit_code IN (" + unit_code + ")", d.con1);

            MySqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                string grade = "";
                //if (ddl_client.SelectedValue.Equals("Staff") || ddl_client.SelectedValue.Equals("IHMS")) { }

                //else
                //{
                string designation = "";
                designation = "'" + dr.GetValue(0).ToString() + "'";
                designation = designation.Replace(",", "','");

                //    grade = d.getsinglestring("select designation from pay_billing_master where billing_unit_code IN (" +unit_code+ ") and designation='" + dr.GetValue(0).ToString() + "' and comp_code='" + Session["COMP_CODE"].ToString() + "'");
                grade = d.getsinglestring("select GROUP_CONCAT(distinct pay_billing_master.designation) from pay_billing_master inner join pay_unit_master on pay_billing_master.comp_code = pay_unit_master.comp_code and pay_billing_master.billing_unit_code = pay_unit_master.unit_code  where pay_billing_master.billing_unit_code IN (" + unit_code + ") and pay_billing_master.designation IN (" + designation + ") and pay_billing_master.comp_code='" + Session["COMP_CODE"].ToString() + "'");
                grade = "'" + grade + "'";
                grade = grade.Replace(",", "','");

                if (grade.Equals(""))
                {
                    grade_name = grade_name + "," + dr.GetValue(0).ToString();
                }
            }

            //}

            grade_name = grade_name.Equals("") ? "" : grade_name.Substring(1);
            //if (!grade_name.Equals(""))
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please create  Policy for this :" + grade_name + " designation ..!!');", true);
            //    Panel6.Visible = false;
            //    //dr.Dispose();
            //    // d.con1.Close();
            //    return;
            //}

            dr.Dispose();
            d.con1.Close();

        }
        catch (Exception ex) { throw ex; }
        finally { d.con1.Close(); }
        if (d.getsinglestring("select distinct pay_billing_master.billing_unit_code from pay_billing_master where pay_billing_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' and pay_billing_master.billing_client_code = '" + Session["CLIENT_CODE"].ToString() + "' and pay_billing_master.billing_unit_code IN (" + unit_code + ")") == "")
        {
            //btn_save.Visible = false;
            // btn_approve.Visible = false;

            // Panel1.Visible = false;

            //btn_attendance.Visible = false;
            //Panel6.Visible = false;
            //Panel10.Visible = false;
            // ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Branch Having No Policy!!!');", true); return;
        }
        hidden_month.Value = txttodate.Text.Substring(0, 2);
        hidden_year.Value = txttodate.Text.Substring(3);
        //gv_attendace_load(function);
        //gv_approve_attendace_load(function);
        att_upload_panel.Visible = false;
        btn_process.Visible = true;
        //  btn_add_emp.Visible = true;//vikas30/10
        gv_fullmonthot.DataSource = null;
        gv_fullmonthot.DataBind();
        gv_attendance.DataSource = null;
        gv_attendance.DataBind();

        //if (d1.getsinglestring("select arrears_flag from pay_attendance_muster where comp_code = '" + Session["COMP_CODE"].ToString() + "' and MONTH = '" + hidden_month.Value + "' AND YEAR='" + hidden_year.Value + "' AND unit_code IN (" + unit_code + ")").Equals("0"))
        //{
        string temp = d1.getsinglestring("SELECT distinct(month_end) FROM pay_billing_master_history where month_end =1 and comp_code = '" + Session["COMP_CODE"].ToString() + "' and MONTH = '" + hidden_month.Value + "' AND YEAR='" + hidden_year.Value + "' AND billing_unit_code IN(" + unit_code + ")");
        string emp_code_bm = "";
        if (ddl_rm_bm.SelectedValue != "ALL")
        {
            emp_code_bm = "and rm_code in (" + rm_code + ")";
        }
        else
        {
            emp_code_bm = "";
        }
        string temp1 = d1.getsinglestring("select rm_bm_approval_flag from pay_attendance_muster INNER JOIN pay_employee_master ON pay_attendance_muster.COMP_CODE = pay_employee_master.COMP_CODE AND pay_attendance_muster.unit_CODE = pay_employee_master.unit_CODE AND pay_attendance_muster.EMP_CODE = pay_employee_master.EMP_CODE where pay_attendance_muster.comp_code = '" + Session["COMP_CODE"].ToString() + "' and pay_attendance_muster.unit_code IN(" + unit_code + ") and pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.year = '" + hidden_year.Value + "'" + emp_code_bm + "");
        if (temp1 == "2" || temp1 == "3")
        {
            if (temp == "1" || temp != "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertMessage", "alert('Month End Process completed, You cannot make changes !!')", true);
                return;
            }
            else if (temp1 == "2" || temp1 != "" || temp1 != "1" || temp1 == "3")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertMessage", "alert('Timesheet already approved, You cannot make changes !!')", true);
                return;
            }
            btn_save.Visible = false;
            btn_approve.Visible = false;

            Panel1.Visible = false;

            btn_attendance.Visible = false;
            Panel6.Visible = false;
            Panel10.Visible = false;
            return;
        }

        //  }


        btn_save.Visible = false;
        btn_approve.Visible = false;

        d.con1.Open();
        DataSet ds1 = new DataSet();
        try
        {
            string where = "";
            string start_date_common = get_start_date();
            string end_date_common = get_end_date();
            int month = int.Parse(hidden_month.Value);
            int year = int.Parse(hidden_year.Value);
            if (start_date_common != "" && start_date_common != "1")
            {
                month = --month;
                if (month == 0) { month = 12; year = --year; }
                where = " and (left_date >= str_to_date('" + start_date_common + "/" + month + "/" + year + "','%d/%m/%Y') || left_date is null) and joining_date <=  str_to_date('" + (int.Parse(start_date_common) - 1) + "/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y')";
            }
            else
            {
                start_date_common = "1";
                where = " and (left_date >= str_to_date('1/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') || left_date is null) and joining_date <=  str_to_date('" + DateTime.DaysInMonth(int.Parse(hidden_year.Value), int.Parse(hidden_month.Value)) + "/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y')";
            }

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);

            // MySqlDataAdapter adp1 = new MySqlDataAdapter("select * from (select pay_employee_master.emp_code, (SELECT CASE Employee_type WHEN 'Reliever' THEN CONCAT(emp_name, '-', 'Reliever') ELSE emp_name END) AS 'EMP_NAME' ,(SELECT  GRADE_DESC from pay_grade_master where pay_grade_master.comp_code = pay_employee_master.comp_code and GRADE_CODE = pay_employee_master.grade_code) as 'designation', Employee_type,LEFT_REASON,date_format(LEFT_DATE,'%d/%m/%Y') as left_date, pay_attendance_muster.emp_code as emp_code1 from pay_employee_master Left JOIN pay_attendance_muster ON pay_employee_master.emp_code = pay_attendance_muster.emp_code AND pay_attendance_muster.month = " + hidden_month.Value + " AND pay_attendance_muster.year = " + hidden_year.Value + " AND pay_attendance_muster.unit_code IN ("+unit_code +") where pay_employee_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' and pay_employee_master.unit_code = '" + ddl_unitcode.SelectedValue + "' " + where + " union select pay_employee_master.emp_code, pay_employee_master.emp_name ,  (SELECT  GRADE_DESC from pay_grade_master where pay_grade_master.comp_code = pay_employee_master.comp_code and GRADE_CODE = pay_employee_master.grade_code) as 'designation', pay_employee_master.Employee_type,pay_employee_master.LEFT_REASON, date_format(pay_employee_master.LEFT_DATE,'%d/%m/%Y') as left_date, '' as emp_code1 from pay_employee_master inner join pay_attendance_muster on pay_employee_master.emp_code = pay_attendance_muster.emp_code where pay_employee_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' and pay_employee_master.unit_code = '" + ddl_unitcode.SelectedValue + "' and pay_attendance_muster.month = " + hidden_month.Value + " and pay_attendance_muster.year = " + hidden_year.Value + ") t group by emp_code order by emp_name", d.con1);
            MySqlDataAdapter adp1 = new MySqlDataAdapter("select * from (select   pay_unit_master . unit_code , pay_unit_master . unit_name ,pay_employee_master.emp_code, (SELECT CASE Employee_type WHEN 'Reliever' THEN CONCAT(emp_name, '-', 'Reliever') ELSE emp_name END) AS 'EMP_NAME' ,(SELECT  GRADE_DESC from pay_grade_master where pay_grade_master.comp_code = pay_employee_master.comp_code and GRADE_CODE = pay_employee_master.grade_code) as 'designation', Employee_type,LEFT_REASON,date_format(LEFT_DATE,'%d/%m/%Y') as left_date, pay_attendance_muster.emp_code as emp_code1,rm_bm_reject_reason from pay_employee_master INNER JOIN  pay_unit_master  ON  pay_employee_master . unit_code  =  pay_unit_master . unit_code  AND  pay_employee_master . client_code  =  pay_unit_master . client_code  Left JOIN pay_attendance_muster ON pay_employee_master.emp_code = pay_attendance_muster.emp_code AND pay_attendance_muster.month = " + hidden_month.Value + " AND pay_attendance_muster.year = " + hidden_year.Value + " AND pay_attendance_muster.unit_code IN (" + unit_code + ") where pay_employee_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' " + emp_code_bm + " and pay_employee_master.unit_code IN ( " + unit_code + ")  " + where + " union select  pay_unit_master . unit_code ,  pay_unit_master . unit_name , pay_employee_master.emp_code, pay_employee_master.emp_name ,  (SELECT  GRADE_DESC from pay_grade_master where pay_grade_master.comp_code = pay_employee_master.comp_code and GRADE_CODE = pay_employee_master.grade_code) as 'designation', pay_employee_master.Employee_type,pay_employee_master.LEFT_REASON, date_format(pay_employee_master.LEFT_DATE,'%d/%m/%Y') as left_date, '' as emp_code1,rm_bm_reject_reason from pay_employee_master inner join pay_attendance_muster on pay_employee_master.emp_code = pay_attendance_muster.emp_code INNER JOIN  pay_unit_master  ON  pay_employee_master . unit_code  =  pay_unit_master . unit_code  AND  pay_employee_master . client_code  =  pay_unit_master . client_code  where pay_employee_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' " + emp_code_bm + " and pay_employee_master.unit_code IN (" + unit_code + ") and pay_attendance_muster.month = " + hidden_month.Value + " and pay_attendance_muster.year = " + hidden_year.Value + " ) t group by emp_code order by unit_name", d.con1);


            adp1.Fill(ds1);
            gv_fullmonthot.DataSource = ds1.Tables[0];
            gv_fullmonthot.DataBind();

            if (ds1.Tables[0].Rows.Count <= 0)
            {

                btn_save.Visible = false;
                btn_process.Visible = false;
                btn_approve.Visible = false;
                gv_load_deployment();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertMessage", "alert('No Employee for This Location !!')", true);

            }
            d.con1.Close();
            Panel6.Visible = true;
            Panel10.Visible = true;
            Panel1.Visible = false;
            btn_attendance.Visible = false;
            System.Data.DataTable dt_item = new System.Data.DataTable();


            d.con1.Close();
            if (d.con.State == ConnectionState.Open) { d.con.Close(); }
            if (d.con1.State == ConnectionState.Open) { d.con1.Close(); }


        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con1.Close();
            // Session["client_code"] = ddl_client.SelectedValue;//vikas30/10
            // Session["unit_code_addemp"] = ddl_unitcode.SelectedValue;//vikas0/10
            // Session["state_new_emp"] = ddl_state.SelectedValue;
        }
    }
    protected void gv_approve_attendace_load(string where_function)
    {
        hidtab.Value = "1";
        try
        {
            System.Data.DataTable dt = new System.Data.DataTable();

            //apporve_attendace gridview
            grid_approve_attendace.DataSource = null;
            grid_approve_attendace.DataBind();
            d.con.Open();
            // string function = where_function();
            string function = where_function;
            string unit_code = "";

            unit_code = "'" + ddl_branch_name.SelectedValue + "'";

            // MySqlCommand cmd = new MySqlCommand("SELECT DISTINCT pay_attendance_reject_master.unit_code, (SELECT client_name FROM pay_client_master WHERE pay_client_master.client_code = pay_attendance_reject_master.client_code) AS 'client_name', pay_files_timesheet_history.state AS 'state_name', (SELECT unit_name FROM pay_unit_master WHERE pay_unit_master.COMP_CODE = pay_attendance_reject_master.COMP_CODE AND pay_unit_master.unit_code = pay_attendance_reject_master.unit_code) AS 'branch_name', CONCAT(pay_attendance_reject_master.month, '/', pay_attendance_reject_master.year) AS 'month_year', file_name FROM pay_files_timesheet_history INNER JOIN pay_attendance_reject_master ON pay_files_timesheet_history.comp_code = pay_attendance_reject_master.comp_code AND pay_files_timesheet_history.client_code = pay_attendance_reject_master.client_code and pay_files_timesheet_history.unit_code = pay_attendance_reject_master.unit_code WHERE pay_attendance_reject_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_attendance_reject_master.client_code = '" + ddl_client.SelectedValue + "' AND pay_attendance_reject_master.month = '" + txttodate.Text.Substring(0, 2).ToString() + "' AND pay_attendance_reject_master.year = '" + txttodate.Text.Substring(3).ToString() + "' AND pay_attendance_reject_master.flag = '2'     AND pay_files_timesheet_history.flag = '2' ", d.con);

            MySqlCommand cmd = new MySqlCommand("SELECT DISTINCT pay_files_timesheet.unit_code, (SELECT client_name FROM pay_client_master WHERE pay_client_master.client_code = pay_files_timesheet.client_code) AS 'client_name', pay_files_timesheet.state AS 'state_name', (SELECT unit_name FROM pay_unit_master WHERE pay_unit_master.COMP_CODE = pay_files_timesheet.COMP_CODE AND pay_unit_master.unit_code = pay_files_timesheet.unit_code) AS 'branch_name', CONCAT(pay_files_timesheet.month, '/', pay_files_timesheet.year) AS 'month_year', file_name FROM pay_files_timesheet INNER JOIN pay_attendance_muster ON pay_files_timesheet.comp_code = pay_attendance_muster.comp_code  AND pay_files_timesheet.unit_code = pay_attendance_muster.unit_code WHERE pay_files_timesheet.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_files_timesheet.client_code = '" + Session["CLIENT_CODE"].ToString() + "' AND pay_files_timesheet.unit_code IN (" + unit_code + ") AND pay_files_timesheet.month = '" + txttodate.Text.Substring(0, 2).ToString() + "' AND pay_files_timesheet.year = '" + txttodate.Text.Substring(3).ToString() + "' AND (pay_files_timesheet.flag = '2' || pay_files_timesheet.flag = '1' ) AND ( pay_attendance_muster.flag = '2' ||  pay_attendance_muster.flag = '1') ", d.con);
            MySqlDataAdapter dt_item = new MySqlDataAdapter(cmd);
            dt_item.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                //grid_approve_attendace.DataSource = dt;
                //grid_approve_attendace.DataBind();
                // gv_approve_panel.Visible = true;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally { d.con.Close(); }

    }
    protected void gv_attendace_load(string where_function)
    {
        hidtab.Value = "1";
        try
        {
            System.Data.DataTable dt = new System.Data.DataTable();

            //apporve_attendace gridview
            grid_reject_attendace.DataSource = null;
            grid_reject_attendace.DataBind();
            d.con.Open();

            //string function = where_function();
            string function = where_function;
            string unit_code = "";
            string rm_code = "";

            unit_code = "'" + ddl_branch_name.SelectedValue + "'";
            //for rm dropdown all
            if (ddl_rm_bm.SelectedValue == "ALL")
            {
                rm_code = "select distinct rm_code from pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + Session["CLIENT_CODE"].ToString() + "' and  STATE_NAME  = '" + Session["state_name"].ToString() + "' and unit_code = '" + ddl_branch_name.SelectedValue + "'";
            }
            else
            {
                Session["rm_CODE"] = ddl_rm_bm.SelectedValue;
                rm_code = "'" + Session["rm_CODE"].ToString() + "'";
            }


            MySqlCommand cmd = new MySqlCommand("SELECT DISTINCT pay_attendance_reject_master.unit_code, (SELECT client_name FROM pay_client_master WHERE pay_client_master.client_code = pay_attendance_reject_master.client_code) AS 'client_name', pay_files_timesheet_history.state AS 'state_name', (SELECT unit_name FROM pay_unit_master WHERE pay_unit_master.COMP_CODE = pay_attendance_reject_master.COMP_CODE AND pay_unit_master.unit_code = pay_attendance_reject_master.unit_code) AS 'branch_name', CONCAT(pay_attendance_reject_master.month, '/', pay_attendance_reject_master.year) AS 'month_year', file_name , rejected_reason FROM pay_files_timesheet_history INNER JOIN pay_attendance_reject_master ON pay_files_timesheet_history.comp_code = pay_attendance_reject_master.comp_code AND pay_files_timesheet_history.client_code = pay_attendance_reject_master.client_code AND pay_files_timesheet_history.unit_code = pay_attendance_reject_master.unit_code AND pay_files_timesheet_history.month = pay_attendance_reject_master.month AND pay_files_timesheet_history.year = pay_attendance_reject_master.year WHERE pay_attendance_reject_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_attendance_reject_master.client_code = '" + Session["CLIENT_CODE"].ToString() + "' and  pay_attendance_reject_master.unit_code IN(" + unit_code + ")  AND pay_attendance_reject_master.month = '" + txttodate.Text.Substring(0, 2).ToString() + "' AND pay_attendance_reject_master.year = '" + txttodate.Text.Substring(3).ToString() + "' AND pay_attendance_reject_master.flag = '0'     AND pay_files_timesheet_history.flag = '0' ", d.con);
            MySqlDataAdapter dt_item = new MySqlDataAdapter(cmd);
            dt_item.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                grid_reject_attendace.DataSource = dt;
                grid_reject_attendace.DataBind();
                gv_reject_panel.Visible = true;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally { d.con.Close(); }

    }
    protected void gv_load_deployment()
    {
        try
        {
            hidtab.Value = "1";
            DataSet ds = new DataSet();
            string where = "", where1 = "";
            where = "comp_code  = '" + Session["COMP_CODE"].ToString() + "' AND  client_code  = '" + Session["CLIENT_CODE"].ToString() + "' and unit_code = '" + ddl_branch_name.SelectedValue + "'";
            //  where1 = "comp_code  = '" + Session["COMP_CODE"].ToString() + "' AND  client_code  = '" + ddl_client.SelectedValue + "'";

            ds = d.select_data("SELECT (select client_name from pay_client_master where client_code= '" + Session["CLIENT_CODE"].ToString() + "') as 'client_name', pay_unit_master . STATE_NAME ,  UNIT_NAME,unit_code   FROM  pay_unit_master  WHERE   " + where + " AND  unit_code  NOT IN (SELECT DISTINCT  unit_code  FROM  pay_employee_master  WHERE  " + where + " AND (LEFT_DATE >= '" + d.get_start_date(Session["COMP_CODE"].ToString(), Session["CLIENT_CODE"].ToString(), txttodate.Text) + "' || left_date IS NULL) AND joining_date <= '" + d.get_end_date(Session["COMP_CODE"].ToString(), Session["CLIENT_CODE"].ToString(), txttodate.Text) + "') and deployment_flag = 0");

            gv_deployment.DataSource = null;
            gv_deployment.DataBind();
            if (ds.Tables[0].Rows.Count > 0)
            {
                gv_deployment.DataSource = ds.Tables[0];
                gv_deployment.DataBind();
                gv_deployment_panel.Visible = true;
            }
            ds.Dispose();
        }
        catch (Exception ex) { throw ex; }
        finally { }
    }
    protected string where_function()
    {
        hidtab.Value = "1";
        string where = "";
        hidden_month.Value = txttodate.Text.Substring(0, 2);
        hidden_year.Value = txttodate.Text.Substring(3);
        string start_date_common = get_start_date();
        string end_date_common = get_end_date();

        int month = int.Parse(hidden_month.Value);
        int year = int.Parse(hidden_year.Value);
        if (start_date_common != "" && start_date_common != "1")
        {
            month = --month;
            if (month == 0) { month = 12; year = --year; }
            where = " and (left_date >= str_to_date('" + start_date_common + "/" + month + "/" + year + "','%d/%m/%Y') || left_date is null) and joining_date <=  str_to_date('" + (int.Parse(start_date_common) - 1) + "/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y')";
        }
        else
        {
            start_date_common = "1";
            where = " and (left_date >= str_to_date('1/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') || left_date is null) and joining_date <=  str_to_date('" + DateTime.DaysInMonth(int.Parse(hidden_year.Value), int.Parse(hidden_month.Value)) + "/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y')";
        }

        return where;




    }
    protected string get_start_date()
    {

        //  string function = where_function();
        string unit_code = "";


        unit_code = "'" + ddl_branch_name.SelectedValue + "'";



        //return d.getsinglestring("SELECT IFNULL((SELECT start_date_common FROM pay_billing_master_history INNER JOIN pay_unit_master ON pay_billing_master_history.billing_unit_code = pay_unit_master.unit_code AND pay_billing_master_history.comp_code = pay_unit_master.comp_code WHERE pay_unit_master.client_code = '" + ddl_client.SelectedValue + "' AND pay_unit_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND unit_code = '" + ddl_unitcode.SelectedValue + "' AND month = '" + hidden_month.Value + "' AND year = '" + hidden_year.Value + "' limit 1),(SELECT start_date_common  FROM pay_billing_master  INNER JOIN  pay_unit_master  ON  pay_billing_master.billing_unit_code  =  pay_unit_master.unit_code  AND  pay_billing_master.comp_code  =  pay_unit_master.comp_code  WHERE pay_unit_master.client_code  = '" + ddl_client.SelectedValue + "' AND  pay_unit_master.comp_code  = '" + Session["COMP_CODE"].ToString() + "' AND  unit_code  = '" + ddl_unitcode.SelectedValue + "' limit 1))");

        // return d.getsinglestring("SELECT IFNULL((SELECT start_date_common FROM pay_billing_master_history INNER JOIN pay_unit_master ON pay_billing_master_history.billing_unit_code = pay_unit_master.unit_code AND pay_billing_master_history.comp_code = pay_unit_master.comp_code WHERE pay_unit_master.client_code = '" + ddl_client.SelectedValue + "' AND pay_unit_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND unit_code IN(" + unit_code + ") AND month = '" + hidden_month.Value + "' AND year = '" + hidden_year.Value + "' limit 1),(SELECT start_date_common  FROM pay_billing_master  INNER JOIN  pay_unit_master  ON  pay_billing_master.billing_unit_code  =  pay_unit_master.unit_code  AND  pay_billing_master.comp_code  =  pay_unit_master.comp_code  WHERE pay_unit_master.client_code  = '" + ddl_client.SelectedValue + "' AND  pay_unit_master.comp_code  = '" + Session["COMP_CODE"].ToString() + "' AND  unit_code  IN (" + unit_code + ") limit 1))");
        //rahul changes query 08-11-2019
        return d.getsinglestring("SELECT IFNULL((SELECT start_date_common FROM pay_unit_master INNER JOIN pay_billing_master_history ON  pay_unit_master.unit_code = pay_billing_master_history.billing_unit_code AND  pay_unit_master.comp_code = pay_billing_master_history.comp_code WHERE pay_unit_master.client_code = '" + Session["CLIENT_CODE"].ToString() + "' AND pay_unit_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND unit_code IN (" + unit_code + ") AND month = '" + hidden_month.Value + "' AND year = '" + hidden_year.Value + "' limit 1),(SELECT start_date_common  FROM pay_unit_master  INNER JOIN  pay_billing_master  ON    pay_unit_master.unit_code = pay_billing_master.billing_unit_code  AND   pay_unit_master.comp_code = pay_billing_master.comp_code   WHERE pay_unit_master.client_code  = '" + Session["CLIENT_CODE"].ToString() + "' AND  pay_unit_master.comp_code  = '" + Session["COMP_CODE"].ToString() + "' AND  unit_code  IN (" + unit_code + ") limit 1))");
    }
    protected string get_end_date()
    {
        // string function = where_function();
        string unit_code = "";

        unit_code = "'" + ddl_branch_name.SelectedValue + "'";

        //  return d1.getsinglestring("SELECT IFNULL((SELECT end_date_common FROM pay_billing_master_history INNER JOIN pay_unit_master ON pay_billing_master_history.billing_unit_code = pay_unit_master.unit_code AND pay_billing_master_history.comp_code = pay_unit_master.comp_code WHERE pay_unit_master.client_code = '" + ddl_client.SelectedValue + "' AND pay_unit_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND unit_code = '" + ddl_unitcode.SelectedValue + "' AND month = '" + hidden_month.Value + "' AND year = '" + hidden_year.Value + "' limit 1),(SELECT start_date_common  FROM pay_billing_master  INNER JOIN  pay_unit_master  ON  pay_billing_master.billing_unit_code  =  pay_unit_master.unit_code  AND  pay_billing_master.comp_code  =  pay_unit_master.comp_code  WHERE pay_unit_master.client_code  = '" + ddl_client.SelectedValue + "' AND  pay_unit_master.comp_code  = '" + Session["COMP_CODE"].ToString() + "' AND  unit_code  = '" + ddl_unitcode.SelectedValue + "' limit 1))");

        // return d1.getsinglestring("SELECT IFNULL((SELECT end_date_common FROM pay_billing_master_history INNER JOIN pay_unit_master ON pay_billing_master_history.billing_unit_code = pay_unit_master.unit_code AND pay_billing_master_history.comp_code = pay_unit_master.comp_code WHERE pay_unit_master.client_code = '" + ddl_client.SelectedValue + "' AND pay_unit_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND unit_code IN (" + unit_code + ") AND month = '" + hidden_month.Value + "' AND year = '" + hidden_year.Value + "' limit 1),(SELECT start_date_common  FROM pay_billing_master  INNER JOIN  pay_unit_master  ON  pay_billing_master.billing_unit_code  =  pay_unit_master.unit_code  AND  pay_billing_master.comp_code  =  pay_unit_master.comp_code  WHERE pay_unit_master.client_code  = '" + ddl_client.SelectedValue + "' AND  pay_unit_master.comp_code  = '" + Session["COMP_CODE"].ToString() + "' AND  unit_code  IN(" + unit_code + ") limit 1))");

        // rahul change query
        return d1.getsinglestring("SELECT IFNULL((SELECT end_date_common FROM pay_unit_master INNER JOIN pay_billing_master_history ON  pay_unit_master.unit_code = pay_billing_master_history.billing_unit_code  AND  pay_unit_master.comp_code = pay_billing_master_history.comp_code WHERE pay_unit_master.client_code = '" + Session["CLIENT_CODE"].ToString() + "' AND pay_unit_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND unit_code IN (" + unit_code + ") AND month = '" + hidden_month.Value + "' AND year = '" + hidden_year.Value + "' limit 1),(SELECT start_date_common  FROM pay_unit_master  INNER JOIN  pay_billing_master  ON  pay_unit_master.unit_code = pay_billing_master.billing_unit_code  AND  pay_unit_master.comp_code =  pay_billing_master.comp_code   WHERE pay_unit_master.client_code  = '" + Session["CLIENT_CODE"].ToString() + "' AND  pay_unit_master.comp_code  = '" + Session["COMP_CODE"].ToString() + "' AND  unit_code  IN (" + unit_code + ") limit 1))");
    }
    protected void btnclose_Click1(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {

    }
    protected void gv_fullmonthot_RowDataBound(object sender, GridViewRowEventArgs e)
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
            if ((e.Row.Cells[10].Text).Trim() != "")
            {
                CheckBox txtName = (e.Row.FindControl("chk_client") as CheckBox);
                txtName.Checked = true;
            }
        }
        e.Row.Cells[2].Visible = false;
        e.Row.Cells[10].Visible = false;

    }
    protected void btn_process_Click(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        Panel_2.Visible = true;
        show_attedance_link();
        hidden_month.Value = txttodate.Text.Substring(0, 2);
        hidden_year.Value = txttodate.Text.Substring(3);
        string function = where_function();
        gv_attendace_load(function);
        gv_approve_attendace_load(function);

        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);

        // ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Submit Successfully!!');", true);
        if (!gridcalender_update(int.Parse(hidden_month.Value), int.Parse(hidden_year.Value), 1, function))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please add Left Date for Unchecked Employees !!!');", true);
            return;
        }

        //Panel21.Visible = true;  comment 15-03-2021 komal add in tab
        //btn_reports.Visible = true;
        btn_save.Visible = true;
        btn_approve.Visible = true;
        Panel1.Visible = true;
        btn_visibility.Visible = true;
        //btn_attendance.Visible = true;
        att_upload_panel.Visible = false;
        ////panel_deployment.Visible = true;
        //if (checkcount())
        //{
        Session["client_code"] = Session["CLIENT_CODE"].ToString();
        // Session["unit_code"] = Session["NAME_UNIT"].ToString().Replace(" ", "_");
        Session["unit_code1"] = ddl_branch_name.SelectedValue;
        Session["client_code1"] = Session["CLIENT_CODE"].ToString();
        Session["year"] = txttodate.Text;

        Panel6.Visible = false;
        Panel10.Visible = false;
        Session["unit_code_addemp"] = ddl_branch_name.SelectedValue;

        //}
        //else
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Check Attendance(Present Days) !!!');", true);
        //}

    }
    private bool gridcalender_update(int mnth, int year, int counter, string where_function)
    {
        hidtab.Value = "1";
        string ot_applicable = d.getsinglestring("Select ot_applicable from pay_client_master where client_code = '" + Session["CLIENT_CODE"].ToString() + "' and comp_code = '" + Session["comp_code"].ToString() + "'");
        try
        {
            string date_common = get_start_date();
            string where_unit = "";
            //string function = where_function();
            string function = where_function;
            if (ddl_rm_bm.SelectedValue == "ALL")
            {
                //where_unit = "and client_code = '" + Session["CLIENT_CODE"].ToString() + "' and pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_employee_master.unit_code in (select unit_code from pay_unit_master where unit_code='" + Session["CODE_UNIT"].ToString() + "' " + function + " )"; 
                where_unit = "and client_code = '" + Session["CLIENT_CODE"].ToString() + "' and pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_employee_master.unit_code ='" + ddl_branch_name.SelectedValue + "' " + function + "";
            }
            else
            {
                where_unit = " and pay_employee_master.unit_code = '" + ddl_branch_name.SelectedValue + "' and rm_code='" + ddl_rm_bm.SelectedValue + "'";
            }

            string where = "";

            if (counter == 1)
            {
                // int flag = 0;
                d.con.Open();
                //MySqlCommand cmd = new MySqlCommand("SELECT flag, ot_applicable FROM pay_unit_master  INNER JOIN pay_client_master ON pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.client_code = pay_client_master.client_code where pay_unit_master.comp_code='" + Session["comp_code"].ToString() + "' and  unit_code='" + ddl_unitcode.SelectedValue + "' and pay_unit_master.client_code='" + ddl_client.SelectedValue + "'", d.con);
                //MySqlDataReader dr = cmd.ExecuteReader();
                //if (dr.Read())
                //{
                //    flag = int.Parse(dr.GetValue(0).ToString());

                //}
                ViewState["EMP_CODE"] = "";
                string insrt_where = "";
                btn_attendance.Visible = true;
                int mnth1 = mnth, year1 = year;
                if (date_common != "" && date_common != "1")
                {
                    mnth1 = --mnth1;
                    if (mnth1 == 0) { mnth1 = 12; year1 = --year1; }
                    insrt_where = " and (left_date >= str_to_date('" + date_common + "/" + mnth1 + "/" + year1 + "','%d/%m/%Y') || left_date is null) and joining_date <=  str_to_date('" + (int.Parse(date_common) - 1) + "/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y')";
                }
                else
                {
                    date_common = "1";

                    insrt_where = " and (left_date >= str_to_date('01/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') || left_date is null) and joining_date <=  str_to_date('" + DateTime.DaysInMonth(int.Parse(hidden_year.Value), int.Parse(hidden_month.Value)) + "/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y')";
                }

                string inlist = "", outlist = "", reliverlist = "";
                // int counter1 = 0;

                foreach (GridViewRow gvrow in gv_fullmonthot.Rows)
                {
                    System.Web.UI.WebControls.TextBox left_date_date = (System.Web.UI.WebControls.TextBox)gvrow.FindControl("left_date_date");

                    string emp_code = (string)gv_fullmonthot.DataKeys[gvrow.RowIndex].Value;

                    if (left_date_date.Text != "")
                    {
                        d.operation("update pay_employee_master set LEFT_DATE= str_to_date('" + left_date_date.Text + "','%d/%m/%Y'), LEFT_REASON='" + (((System.Web.UI.WebControls.TextBox)gvrow.FindControl("txt_emp_sample_left_reson")).Text.Trim() == "" ? "LEFT" : ((System.Web.UI.WebControls.TextBox)gvrow.FindControl("txt_emp_sample_left_reson")).Text) + "' where emp_code='" + emp_code + "' ");
                    }

                    var checkbox = gvrow.FindControl("chk_client") as CheckBox;
                    if (checkbox.Checked == true)
                    {
                        //counter1 = 1;
                        try
                        {
                            inlist = inlist + "'" + emp_code + "',";

                            if (gvrow.Cells[3].Text.ToUpper() == "RELIEVER")
                            {
                                reliverlist = reliverlist + "'" + emp_code + "',";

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
                    else
                    {
                        outlist = outlist + "'" + emp_code + "',";
                        if (left_date_date.Text == "")
                        {
                            return false;
                        }
                    }
                }
                //if (counter1 == 0)
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select Atleast One Employee.');", true);
                //    d.con.Close();
                //    emp_btn_process_Click(null, null);
                //    return;

                //}
                if (inlist.Length > 0)
                {
                    inlist = inlist.Substring(0, inlist.Length - 1);
                }
                else { inlist = "''"; }
                if (outlist.Length > 0)
                {
                    outlist = outlist.Substring(0, outlist.Length - 1);
                }
                else { outlist = "''"; }
                if (reliverlist.Length > 0)
                {
                    reliverlist = reliverlist.Substring(0, reliverlist.Length - 1);
                }
                else { reliverlist = "''"; }
                try
                {
                    //string function1 = where_function();
                    string function1 = where_function;
                    string unit_code = "", rm_code = "";


                    unit_code = "'" + ddl_branch_name.SelectedValue + "'";
                    if (ddl_rm_bm.SelectedValue != "ALL")
                    {
                        rm_code = "and rm_code='" + ddl_rm_bm.SelectedValue + "'";
                    }
                    else
                    {
                        rm_code = "";
                    }

                    //d.operation("INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(mnth, year, 1) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE,'" + mnth + "','" + year + "'," + CountDay(mnth, year, 2) + "," + CountDay(mnth, year, 3) + "," + CountDay(mnth, year, 1) + "," + d.PrintSundays(mnth, year, 0) + " FROM pay_employee_master WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code = '" + ddl_unitcode.SelectedValue + "' and emp_code not in (" + outlist + ") and EMP_CODE not in (select emp_code from pay_attendance_muster where comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code = '" + ddl_unitcode.SelectedValue + "' and emp_code in (" + inlist + ") AND MONTH = " + mnth + " AND YEAR= " + year + ") and (left_date >= str_to_date('1/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') || left_date is null) and STR_TO_DATE(concat('1/',date_format(joining_date, '%m/%Y')), '%d/%m/%Y') <=  str_to_date('1/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y'))");
                    d.operation("INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(mnth, year, 1) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE,'" + mnth + "','" + year + "'," + CountDay(mnth, year, 2) + "," + CountDay(mnth, year, 3) + "," + CountDay(mnth, year, 1) + "," + d.PrintSundays(mnth, year, 0) + " FROM pay_employee_master WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code IN(" + unit_code + ") " + rm_code + " and emp_code not in (" + outlist + ") and EMP_CODE not in (select emp_code from pay_attendance_muster where comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code IN(" + unit_code + ") and emp_code in (" + inlist + ") AND MONTH = " + mnth + " AND YEAR= " + year + ")  " + insrt_where + ")");
                    if (date_common != "" && date_common != "1")
                    {
                        d.operation("INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(mnth1, year1, 1) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE,'" + mnth1 + "','" + year1 + "'," + CountDay(mnth1, year1, 2) + "," + CountDay(mnth1, year1, 3) + "," + CountDay(mnth1, year1, 1) + "," + d.PrintSundays(mnth1, year1, 0) + " FROM pay_employee_master WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code IN(" + unit_code + ") " + rm_code + "  and emp_code not in (" + outlist + ") and EMP_CODE not in (select emp_code from pay_attendance_muster where comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code IN(" + unit_code + ") and emp_code in (" + inlist + ") AND MONTH = " + mnth1 + " AND YEAR= " + year1 + ") " + insrt_where + ")");
                    }

                    if (mnth == 1)
                    {
                        d.operation("update pay_attendance_muster set DAY26='PH' WHERE DAY26='P' and emp_CODE in (" + inlist + ") AND MONTH = " + mnth + " AND YEAR= " + year);
                    }
                    else if (mnth == 5)
                    {
                        d.operation("update pay_attendance_muster set DAY01='PH' WHERE DAY01='P' and emp_CODE in (" + inlist + ") AND MONTH = " + mnth + " AND YEAR= " + year);
                    }
                    else if (mnth == 8)
                    {
                        d.operation("update pay_attendance_muster set DAY15='PH' WHERE DAY15='P' and emp_CODE in (" + inlist + ") AND MONTH = " + mnth + " AND YEAR= " + year);
                    }
                    else if (mnth == 10)
                    {
                        d.operation("update pay_attendance_muster set DAY02='PH' WHERE DAY02='P' and emp_CODE in (" + inlist + ") AND MONTH = " + mnth + " AND YEAR= " + year);
                    }
                    if (ot_applicable == "1")
                    {
                        d.operation("INSERT INTO pay_ot_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintOTSundays(mnth, year, 1) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE,'" + mnth + "','" + year + "'," + CountDay(mnth, year, 2) + "," + CountDay(mnth, year, 3) + "," + CountDay(mnth, year, 1) + "," + d.PrintOTSundays(mnth, year, 0) + " FROM pay_employee_master WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code IN(" + unit_code + ") and emp_code not in (" + outlist + ") and EMP_CODE not in (select emp_code from pay_ot_muster where comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_codeIN(" + unit_code + ") and emp_code in (" + inlist + ") AND MONTH = " + mnth + " AND YEAR= " + year + ") and (left_date >= str_to_date('1/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') || left_date is null) and STR_TO_DATE(concat('1/',date_format(joining_date, '%m/%Y')), '%d/%m/%Y') <=  str_to_date('1/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y'))");

                        if (date_common != "" && date_common != "1")
                        {
                            d.operation("INSERT INTO pay_ot_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintOTSundays(mnth1, year1, 1) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE,'" + mnth1 + "','" + year1 + "'," + CountDay(mnth1, year1, 2) + "," + CountDay(mnth1, year1, 3) + "," + CountDay(mnth1, year1, 1) + "," + d.PrintOTSundays(mnth1, year1, 0) + " FROM pay_employee_master WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code IN(" + unit_code + ") and emp_code not in (" + outlist + ") and EMP_CODE not in (select emp_code from pay_ot_muster where comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code IN(" + unit_code + ") and emp_code in (" + inlist + ") AND MONTH = " + mnth1 + " AND YEAR= " + year1 + ") and (left_date >= str_to_date('1/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') || left_date is null) and STR_TO_DATE(concat('1/',date_format(joining_date, '%m/%Y')), '%d/%m/%Y') <=  str_to_date('1/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y'))");

                        }
                    }
                    ViewState["EMP_CODE"] = inlist;
                    //vikas add code 04/05/2019
                    if (ot_applicable == "2")
                    {
                        // d.operation("INSERT INTO pay_daily_ot_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintOTDaySundays(mnth, year, 1) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE,'" + mnth + "','" + year + "'," + CountDay(mnth, year, 2) + "," + CountDay(mnth, year, 3) + "," + CountDay(mnth, year, 1) + "," + d.PrintOTDaySundays(mnth, year, 0) + " FROM pay_employee_master WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code = '" + ddl_unitcode.SelectedValue + "' and emp_code not in (" + outlist + ") and EMP_CODE not in (select emp_code from pay_daily_ot_muster where comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code = '" + ddl_unitcode.SelectedValue + "' and emp_code in (" + inlist + ") AND MONTH = " + mnth + " AND YEAR= " + year + ")  " + insrt_where + ")");
                        d.operation("INSERT INTO pay_daily_ot_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintOTDaySundays(mnth, year, 1) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE,'" + mnth + "','" + year + "'," + CountDay(mnth, year, 2) + "," + CountDay(mnth, year, 3) + "," + CountDay(mnth, year, 1) + "," + d.PrintOTDaySundays(mnth, year, 0) + " FROM pay_employee_master WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code IN(" + unit_code + ") and emp_code not in (" + outlist + ") and EMP_CODE not in (select emp_code from pay_daily_ot_muster where comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code IN (" + unit_code + ") and emp_code in (" + inlist + ") AND MONTH = " + mnth + " AND YEAR= " + year + ") and (left_date >= str_to_date('1/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') || left_date is null) and STR_TO_DATE(concat('1/',date_format(joining_date, '%m/%Y')), '%d/%m/%Y') <=  str_to_date('1/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y'))");
                        if (date_common != "" && date_common != "1")
                        {
                            //  d.operation("INSERT INTO pay_daily_ot_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintOTDaySundays(mnth1, year1, 1) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE,'" + mnth1 + "','" + year1 + "'," + CountDay(mnth1, year1, 2) + "," + CountDay(mnth1, year1, 3) + "," + CountDay(mnth1, year1, 1) + "," + d.PrintOTDaySundays(mnth1, year1, 0) + " FROM pay_employee_master WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code = '" + ddl_unitcode.SelectedValue + "' and emp_code not in (" + outlist + ") and EMP_CODE not in (select emp_code from pay_daily_ot_muster where comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code = '" + ddl_unitcode.SelectedValue + "' and emp_code in (" + inlist + ") AND MONTH = " + mnth1 + " AND YEAR= " + year1 + ") " + insrt_where + ")");
                            d.operation("INSERT INTO pay_daily_ot_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintOTDaySundays(mnth1, year1, 1) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE,'" + mnth1 + "','" + year1 + "'," + CountDay(mnth1, year1, 2) + "," + CountDay(mnth1, year1, 3) + "," + CountDay(mnth1, year1, 1) + "," + d.PrintOTDaySundays(mnth1, year1, 0) + " FROM pay_employee_master WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code IN(" + unit_code + ") and emp_code not in (" + outlist + ") and EMP_CODE not in (select emp_code from pay_daily_ot_muster where comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code IN (" + unit_code + ") and emp_code in (" + inlist + ") AND MONTH = " + mnth1 + " AND YEAR= " + year1 + ") and (left_date >= str_to_date('1/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') || left_date is null) and STR_TO_DATE(concat('1/',date_format(joining_date, '%m/%Y')), '%d/%m/%Y') <=  str_to_date('1/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y'))");
                        }
                    }
                    //vikas end code 04/05/2019
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    d.operation("delete from pay_attendance_muster where emp_CODE in (" + outlist + ") AND MONTH = " + mnth + " AND YEAR= " + year);
                    d.operation("delete from pay_attendance_muster where emp_CODE in (" + outlist + ") AND FLAG = 0 AND MONTH = " + mnth1 + " AND YEAR= " + year1);
                    d.operation("delete from pay_ot_muster where emp_CODE in (" + outlist + ") AND MONTH = " + mnth + " AND YEAR= " + year);
                    //vikas add code 04/05/2019
                    d.operation("delete from pay_daily_ot_muster where emp_CODE in (" + outlist + ") AND MONTH = " + mnth + " AND YEAR= " + year);
                }

            }

            update_joining_left_date(function);
            //if (!ddl_unitcode.SelectedValue.Equals("ALL"))
            //{
            //    Session["UNIT_CODE"] = ddl_unitcode.SelectedValue;

            //}
            Session["state_name"] = d.getsinglestring("SELECT state_name FROM pay_rm_emp_details WHERE comp_code = '" + Session["comp_code"].ToString() + "' AND client_code = '" + Session["client_code"].ToString() + "' AND cluster_code = '" + Session["cluster_code"].ToString() + "' AND unit_code = '" + ddl_branch_name.SelectedValue + "'");
            d.update_attendance(Session["COMP_CODE"].ToString(), Session["CLIENT_CODE"].ToString(), ddl_branch_name.SelectedValue, hidden_month.Value + "/" + hidden_year.Value, int.Parse(date_common), Session["state_name"].ToString());
            string tempflag = d.getsinglestring("select  android_att_flag from pay_unit_master where comp_code='" + Session["COMP_CODE"].ToString() + "' and unit_code='" + ddl_branch_name.SelectedValue + "' and client_code='" + Session["CLIENT_CODE"].ToString() + "'");

            // Message = ViewState["Message"].ToString();
            MySqlDataAdapter adp = null;
            update_label(mnth, year, int.Parse(date_common));
            if (date_common == "1")
            {
                where = " and pay_attendance_muster.MONTH = '" + mnth + "' and pay_attendance_muster.YEAR = '" + year + "'";
                //d.con1.Open();

                where_unit = where_unit.Replace("and unit_code", "and shift_calendar.unit_code");
                if (ot_applicable == "1")
                {
                    // adp = new MySqlDataAdapter("SELECT pay_attendance_muster.*,IFNULL(pay_ot_muster.OT_DAY01, 0) AS 'OT_DAY01',IFNULL(pay_ot_muster.OT_DAY01, 0) AS 'OT_DAY01',  IFNULL(pay_ot_muster.OT_DAY02, 0) AS 'OT_DAY02',  IFNULL(pay_ot_muster.OT_DAY03, 0) AS 'OT_DAY03',  IFNULL(pay_ot_muster.OT_DAY04, 0) AS 'OT_DAY04',  IFNULL(pay_ot_muster.OT_DAY05, 0) AS 'OT_DAY05',  IFNULL(pay_ot_muster.OT_DAY06, 0) AS 'OT_DAY06',  IFNULL(pay_ot_muster.OT_DAY07, 0) AS 'OT_DAY07',  IFNULL(pay_ot_muster.OT_DAY08, 0) AS 'OT_DAY08',  IFNULL(pay_ot_muster.OT_DAY09, 0) AS 'OT_DAY09',  IFNULL(pay_ot_muster.OT_DAY10, 0) AS 'OT_DAY10',  IFNULL(pay_ot_muster.OT_DAY11, 0) AS 'OT_DAY11',  IFNULL(pay_ot_muster.OT_DAY12, 0) AS 'OT_DAY12',  IFNULL(pay_ot_muster.OT_DAY13, 0) AS 'OT_DAY13',  IFNULL(pay_ot_muster.OT_DAY14, 0) AS 'OT_DAY14',  IFNULL(pay_ot_muster.OT_DAY15, 0) AS 'OT_DAY15',  IFNULL(pay_ot_muster.OT_DAY16, 0) AS 'OT_DAY16',  IFNULL(pay_ot_muster.OT_DAY17, 0) AS 'OT_DAY17',  IFNULL(pay_ot_muster.OT_DAY18, 0) AS 'OT_DAY18',  IFNULL(pay_ot_muster.OT_DAY19, 0) AS 'OT_DAY19',  IFNULL(pay_ot_muster.OT_DAY20, 0) AS 'OT_DAY20',  IFNULL(pay_ot_muster.OT_DAY21, 0) AS 'OT_DAY21',  IFNULL(pay_ot_muster.OT_DAY22, 0) AS 'OT_DAY22',  IFNULL(pay_ot_muster.OT_DAY23, 0) AS 'OT_DAY23',  IFNULL(pay_ot_muster.OT_DAY24, 0) AS 'OT_DAY24',  IFNULL(pay_ot_muster.OT_DAY25, 0) AS 'OT_DAY25',  IFNULL(pay_ot_muster.OT_DAY26, 0) AS 'OT_DAY26',  IFNULL(pay_ot_muster.OT_DAY27, 0) AS 'OT_DAY27',  IFNULL(pay_ot_muster.OT_DAY28, 0) AS 'OT_DAY28',  IFNULL(pay_ot_muster.OT_DAY29, 0) AS 'OT_DAY29',  IFNULL(pay_ot_muster.OT_DAY30, 0) AS 'OT_DAY30',  IFNULL(pay_ot_muster.OT_DAY31, 0) AS 'OT_DAY31',(SELECT CASE Employee_type WHEN 'Reliever' THEN CONCAT(pay_employee_master.emp_name, '-', 'Reliever') ELSE pay_employee_master.emp_name END) AS 'emp_name' FROM pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.EMP_CODE =pay_employee_master.EMP_CODE and pay_attendance_muster.COMP_CODE = pay_employee_master.COMP_CODE and pay_attendance_muster.UNIT_CODE = pay_employee_master.UNIT_CODE left outer join pay_ot_muster on pay_attendance_muster.EMP_CODE =pay_ot_muster.EMP_CODE and pay_attendance_muster.COMP_CODE = pay_ot_muster.COMP_CODE and pay_attendance_muster.UNIT_CODE = pay_ot_muster.UNIT_CODE and pay_attendance_muster.MONTH = pay_ot_muster.MONTH and pay_attendance_muster.YEAR = pay_ot_muster.YEAR WHERE pay_employee_master.COMP_CODE ='" + Session["COMP_CODE"].ToString() + "'" + where_unit + " " + where + " ORDER BY pay_employee_master.EMP_name", d.con1);
                    // adp = new MySqlDataAdapter("SELECT pay_attendance_muster.*,IFNULL(pay_ot_muster.OT_DAY01, 0) AS 'OT_DAY01',IFNULL(pay_ot_muster.OT_DAY01, 0) AS 'OT_DAY01',  IFNULL(pay_ot_muster.OT_DAY02, 0) AS 'OT_DAY02',  IFNULL(pay_ot_muster.OT_DAY03, 0) AS 'OT_DAY03',  IFNULL(pay_ot_muster.OT_DAY04, 0) AS 'OT_DAY04',  IFNULL(pay_ot_muster.OT_DAY05, 0) AS 'OT_DAY05',  IFNULL(pay_ot_muster.OT_DAY06, 0) AS 'OT_DAY06',  IFNULL(pay_ot_muster.OT_DAY07, 0) AS 'OT_DAY07',  IFNULL(pay_ot_muster.OT_DAY08, 0) AS 'OT_DAY08',  IFNULL(pay_ot_muster.OT_DAY09, 0) AS 'OT_DAY09',  IFNULL(pay_ot_muster.OT_DAY10, 0) AS 'OT_DAY10',  IFNULL(pay_ot_muster.OT_DAY11, 0) AS 'OT_DAY11',  IFNULL(pay_ot_muster.OT_DAY12, 0) AS 'OT_DAY12',  IFNULL(pay_ot_muster.OT_DAY13, 0) AS 'OT_DAY13',  IFNULL(pay_ot_muster.OT_DAY14, 0) AS 'OT_DAY14',  IFNULL(pay_ot_muster.OT_DAY15, 0) AS 'OT_DAY15',  IFNULL(pay_ot_muster.OT_DAY16, 0) AS 'OT_DAY16',  IFNULL(pay_ot_muster.OT_DAY17, 0) AS 'OT_DAY17',  IFNULL(pay_ot_muster.OT_DAY18, 0) AS 'OT_DAY18',  IFNULL(pay_ot_muster.OT_DAY19, 0) AS 'OT_DAY19',  IFNULL(pay_ot_muster.OT_DAY20, 0) AS 'OT_DAY20',  IFNULL(pay_ot_muster.OT_DAY21, 0) AS 'OT_DAY21',  IFNULL(pay_ot_muster.OT_DAY22, 0) AS 'OT_DAY22',  IFNULL(pay_ot_muster.OT_DAY23, 0) AS 'OT_DAY23',  IFNULL(pay_ot_muster.OT_DAY24, 0) AS 'OT_DAY24',  IFNULL(pay_ot_muster.OT_DAY25, 0) AS 'OT_DAY25',  IFNULL(pay_ot_muster.OT_DAY26, 0) AS 'OT_DAY26',  IFNULL(pay_ot_muster.OT_DAY27, 0) AS 'OT_DAY27',  IFNULL(pay_ot_muster.OT_DAY28, 0) AS 'OT_DAY28',  IFNULL(pay_ot_muster.OT_DAY29, 0) AS 'OT_DAY29',  IFNULL(pay_ot_muster.OT_DAY30, 0) AS 'OT_DAY30',  IFNULL(pay_ot_muster.OT_DAY31, 0) AS 'OT_DAY31',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY01, 0) AS 'OT_DAILY_DAY01',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY02, 0) AS 'OT_DAILY_DAY02',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY03, 0) AS 'OT_DAILY_DAY03',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY04, 0) AS 'OT_DAILY_DAY04',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY05, 0) AS 'OT_DAILY_DAY05',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY06, 0) AS 'OT_DAILY_DAY06',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY07, 0) AS 'OT_DAILY_DAY07',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY08, 0) AS 'OT_DAILY_DAY08',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY09, 0) AS 'OT_DAILY_DAY09',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY10, 0) AS 'OT_DAILY_DAY10',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY11, 0) AS 'OT_DAILY_DAY11',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY12, 0) AS 'OT_DAILY_DAY12',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY13, 0) AS 'OT_DAILY_DAY13',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY14, 0) AS 'OT_DAILY_DAY14',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY15, 0) AS 'OT_DAILY_DAY15',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY16, 0) AS 'OT_DAILY_DAY16',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY17, 0) AS 'OT_DAILY_DAY17',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY18, 0) AS 'OT_DAILY_DAY18',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY19, 0) AS 'OT_DAILY_DAY19',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY20, 0) AS 'OT_DAILY_DAY20',IFNULL( pay_daily_ot_muster . OT_DAILY_DAY21 , 0) AS 'OT_DAILY_DAY21',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY22, 0) AS 'OT_DAILY_DAY22',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY22, 0) AS 'OT_DAILY_DAY22',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY23, 0) AS 'OT_DAILY_DAY23',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY24, 0) AS 'OT_DAILY_DAY24',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY25, 0) AS 'OT_DAILY_DAY25',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY26, 0) AS 'OT_DAILY_DAY26',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY27, 0) AS 'OT_DAILY_DAY27',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY28, 0) AS 'OT_DAILY_DAY28',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY29, 0) AS 'OT_DAILY_DAY29',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY30, 0) AS 'OT_DAILY_DAY30',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY31, 0) AS 'OT_DAILY_DAY31',(SELECT CASE Employee_type WHEN 'Reliever' THEN CONCAT(pay_employee_master.emp_name, '-', 'Reliever') ELSE pay_employee_master.emp_name END) AS 'emp_name' FROM pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.EMP_CODE =pay_employee_master.EMP_CODE and pay_attendance_muster.COMP_CODE = pay_employee_master.COMP_CODE and pay_attendance_muster.UNIT_CODE = pay_employee_master.UNIT_CODE left outer join pay_ot_muster on pay_attendance_muster.EMP_CODE =pay_ot_muster.EMP_CODE and pay_attendance_muster.COMP_CODE = pay_ot_muster.COMP_CODE and pay_attendance_muster.UNIT_CODE = pay_ot_muster.UNIT_CODE and pay_attendance_muster.MONTH = pay_ot_muster.MONTH and pay_attendance_muster.YEAR = pay_ot_muster.YEAR left outer join pay_daily_ot_muster on pay_attendance_muster.EMP_CODE =pay_daily_ot_muster.EMP_CODE  and pay_attendance_muster.COMP_CODE = pay_daily_ot_muster.COMP_CODE and pay_attendance_muster.UNIT_CODE = pay_daily_ot_muster.UNIT_CODE  and pay_attendance_muster.MONTH = pay_daily_ot_muster.MONTH and pay_attendance_muster.YEAR = pay_daily_ot_muster.YEAR  WHERE pay_employee_master.COMP_CODE ='" + Session["COMP_CODE"].ToString() + "'" + where_unit + " " + where + " ORDER BY pay_employee_master.EMP_name", d.con1);
                    //rahul changes 16-10-2019 ot time format
                    //old query
                    //adp = new MySqlDataAdapter("SELECT `pay_attendance_muster`.*, IFNULL(`pay_ot_muster`.`OT_DAY01`, 0) AS 'OT_DAY01', IFNULL(`pay_ot_muster`.`OT_DAY01`, 0) AS 'OT_DAY01', IFNULL(`pay_ot_muster`.`OT_DAY02`, 0) AS 'OT_DAY02', IFNULL(`pay_ot_muster`.`OT_DAY03`, 0) AS 'OT_DAY03', IFNULL(`pay_ot_muster`.`OT_DAY04`, 0) AS 'OT_DAY04', IFNULL(`pay_ot_muster`.`OT_DAY05`, 0) AS 'OT_DAY05', IFNULL(`pay_ot_muster`.`OT_DAY06`, 0) AS 'OT_DAY06', IFNULL(`pay_ot_muster`.`OT_DAY07`, 0) AS 'OT_DAY07', IFNULL(`pay_ot_muster`.`OT_DAY08`, 0) AS 'OT_DAY08',               IFNULL(`pay_ot_muster`.`OT_DAY09`, 0) AS 'OT_DAY09', IFNULL(`pay_ot_muster`.`OT_DAY10`, 0) AS 'OT_DAY10', IFNULL(`pay_ot_muster`.`OT_DAY11`, 0) AS 'OT_DAY11', IFNULL(`pay_ot_muster`.`OT_DAY12`, 0) AS 'OT_DAY12', IFNULL(`pay_ot_muster`.`OT_DAY13`, 0) AS 'OT_DAY13', IFNULL(`pay_ot_muster`.`OT_DAY14`, 0) AS 'OT_DAY14', IFNULL(`pay_ot_muster`.`OT_DAY15`, 0) AS 'OT_DAY15', IFNULL(`pay_ot_muster`.`OT_DAY16`, 0) AS 'OT_DAY16', IFNULL(`pay_ot_muster`.`OT_DAY17`, 0) AS 'OT_DAY17', IFNULL(`pay_ot_muster`.`OT_DAY18`, 0) AS 'OT_DAY18', IFNULL(`pay_ot_muster`.`OT_DAY19`, 0) AS 'OT_DAY19', IFNULL(`pay_ot_muster`.`OT_DAY20`, 0) AS 'OT_DAY20', IFNULL(`pay_ot_muster`.`OT_DAY21`, 0) AS 'OT_DAY21', IFNULL(`pay_ot_muster`.`OT_DAY22`, 0) AS 'OT_DAY22', IFNULL(`pay_ot_muster`.`OT_DAY23`, 0) AS 'OT_DAY23', IFNULL(`pay_ot_muster`.`OT_DAY24`, 0) AS 'OT_DAY24', IFNULL(`pay_ot_muster`.`OT_DAY25`, 0) AS 'OT_DAY25', IFNULL(`pay_ot_muster`.`OT_DAY26`, 0) AS 'OT_DAY26', IFNULL(`pay_ot_muster`.`OT_DAY27`, 0) AS 'OT_DAY27', IFNULL(`pay_ot_muster`.`OT_DAY28`, 0) AS 'OT_DAY28', IFNULL(`pay_ot_muster`.`OT_DAY29`, 0) AS 'OT_DAY29', IFNULL(`pay_ot_muster`.`OT_DAY30`, 0) AS 'OT_DAY30', IFNULL(`pay_ot_muster`.`OT_DAY31`, 0) AS 'OT_DAY31', CASE `OT_DAILY_DAY01` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY01`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY01', CASE `OT_DAILY_DAY02` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY02`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY02', CASE `OT_DAILY_DAY03` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY03`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY03', CASE `OT_DAILY_DAY04` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY04`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY04', CASE `OT_DAILY_DAY05` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY05`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY05', CASE `OT_DAILY_DAY06` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY06`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY06', CASE `OT_DAILY_DAY07` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY07`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY07', CASE `OT_DAILY_DAY08` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY08`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY08', CASE `OT_DAILY_DAY09` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY09`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY09', CASE `OT_DAILY_DAY10` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY10`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY10', CASE `OT_DAILY_DAY11` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY11`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY11', CASE `OT_DAILY_DAY12` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY12`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY12', CASE `OT_DAILY_DAY13` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY13`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY13', CASE `OT_DAILY_DAY14` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY14`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY14', CASE `OT_DAILY_DAY15` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY15`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY15', CASE `OT_DAILY_DAY16` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY16`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY16', CASE `OT_DAILY_DAY17` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY17`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY17', CASE `OT_DAILY_DAY18` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY18`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY18', CASE `OT_DAILY_DAY19` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY19`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY19', CASE `OT_DAILY_DAY20` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY20`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY20', CASE `OT_DAILY_DAY21` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY21`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY21', CASE `OT_DAILY_DAY22` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY22`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY22', CASE `OT_DAILY_DAY23` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY23`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY23', CASE `OT_DAILY_DAY24` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY24`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY24', CASE `OT_DAILY_DAY25` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY25`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY25', CASE `OT_DAILY_DAY26` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY26`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY26', CASE `OT_DAILY_DAY27` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY27`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY27', CASE `OT_DAILY_DAY28` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY28`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY28', CASE `OT_DAILY_DAY29` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY29`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY29', CASE `OT_DAILY_DAY30` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY30`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY30', CASE `OT_DAILY_DAY31` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY31`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY31', (SELECT CASE `Employee_type` WHEN 'Reliever' THEN CONCAT(`pay_employee_master`.`emp_name`, '-', 'Reliever') ELSE `pay_employee_master`.`emp_name` END) AS 'emp_name' FROM `pay_attendance_muster` INNER JOIN `pay_employee_master` ON `pay_attendance_muster`.`EMP_CODE` = `pay_employee_master`.`EMP_CODE` AND `pay_attendance_muster`.`COMP_CODE` = `pay_employee_master`.`COMP_CODE` AND `pay_attendance_muster`.`UNIT_CODE` = `pay_employee_master`.`UNIT_CODE` LEFT OUTER JOIN `pay_ot_muster` ON `pay_attendance_muster`.`EMP_CODE` = `pay_ot_muster`.`EMP_CODE` AND `pay_attendance_muster`.`COMP_CODE` = `pay_ot_muster`.`COMP_CODE` AND `pay_attendance_muster`.`UNIT_CODE` = `pay_ot_muster`.`UNIT_CODE` AND `pay_attendance_muster`.`MONTH` = `pay_ot_muster`.`MONTH` AND `pay_attendance_muster`.`YEAR` = `pay_ot_muster`.`YEAR` LEFT OUTER JOIN `pay_daily_ot_muster` ON `pay_attendance_muster`.`EMP_CODE` = `pay_daily_ot_muster`.`EMP_CODE` AND `pay_attendance_muster`.`COMP_CODE` = `pay_daily_ot_muster`.`COMP_CODE` AND `pay_attendance_muster`.`UNIT_CODE` = `pay_daily_ot_muster`.`UNIT_CODE` AND `pay_attendance_muster`.`MONTH` = `pay_daily_ot_muster`.`MONTH` AND `pay_attendance_muster`.`YEAR` = `pay_daily_ot_muster`.`YEAR`   WHERE pay_employee_master.COMP_CODE ='" + Session["COMP_CODE"].ToString() + "'" + where_unit + " " + where + " ORDER BY pay_employee_master.EMP_name", d.con1);

                    //time_to_sec convert
                    //adp = new MySqlDataAdapter("SELECT `pay_attendance_muster`.*, IFNULL(`pay_ot_muster`.`OT_DAY01`, 0) AS 'OT_DAY01', IFNULL(`pay_ot_muster`.`OT_DAY01`, 0) AS 'OT_DAY01', IFNULL(`pay_ot_muster`.`OT_DAY02`, 0) AS 'OT_DAY02', IFNULL(`pay_ot_muster`.`OT_DAY03`, 0) AS 'OT_DAY03', IFNULL(`pay_ot_muster`.`OT_DAY04`, 0) AS 'OT_DAY04', IFNULL(`pay_ot_muster`.`OT_DAY05`, 0) AS 'OT_DAY05', IFNULL(`pay_ot_muster`.`OT_DAY06`, 0) AS 'OT_DAY06', IFNULL(`pay_ot_muster`.`OT_DAY07`, 0) AS 'OT_DAY07', IFNULL(`pay_ot_muster`.`OT_DAY08`, 0) AS 'OT_DAY08',IFNULL(`pay_ot_muster`.`OT_DAY09`, 0) AS 'OT_DAY09', IFNULL(`pay_ot_muster`.`OT_DAY10`, 0) AS 'OT_DAY10', IFNULL(`pay_ot_muster`.`OT_DAY11`, 0) AS 'OT_DAY11', IFNULL(`pay_ot_muster`.`OT_DAY12`, 0) AS 'OT_DAY12', IFNULL(`pay_ot_muster`.`OT_DAY13`, 0) AS 'OT_DAY13', IFNULL(`pay_ot_muster`.`OT_DAY14`, 0) AS 'OT_DAY14', IFNULL(`pay_ot_muster`.`OT_DAY15`, 0) AS 'OT_DAY15', IFNULL(`pay_ot_muster`.`OT_DAY16`, 0) AS 'OT_DAY16', IFNULL(`pay_ot_muster`.`OT_DAY17`, 0) AS 'OT_DAY17', IFNULL(`pay_ot_muster`.`OT_DAY18`, 0) AS 'OT_DAY18', IFNULL(`pay_ot_muster`.`OT_DAY19`, 0) AS 'OT_DAY19', IFNULL(`pay_ot_muster`.`OT_DAY20`, 0) AS 'OT_DAY20', IFNULL(`pay_ot_muster`.`OT_DAY21`, 0) AS 'OT_DAY21', IFNULL(`pay_ot_muster`.`OT_DAY22`, 0) AS 'OT_DAY22', IFNULL(`pay_ot_muster`.`OT_DAY23`, 0) AS 'OT_DAY23', IFNULL(`pay_ot_muster`.`OT_DAY24`, 0) AS 'OT_DAY24', IFNULL(`pay_ot_muster`.`OT_DAY25`, 0) AS 'OT_DAY25', IFNULL(`pay_ot_muster`.`OT_DAY26`, 0) AS 'OT_DAY26', IFNULL(`pay_ot_muster`.`OT_DAY27`, 0) AS 'OT_DAY27', IFNULL(`pay_ot_muster`.`OT_DAY28`, 0) AS 'OT_DAY28', IFNULL(`pay_ot_muster`.`OT_DAY29`, 0) AS 'OT_DAY29', IFNULL(`pay_ot_muster`.`OT_DAY30`, 0) AS 'OT_DAY30', IFNULL(`pay_ot_muster`.`OT_DAY31`, 0) AS 'OT_DAY31',CASE `OT_DAILY_DAY01` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY01`),0) END AS 'OT_DAILY_DAY01', CASE `OT_DAILY_DAY02` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY02`) ,0) END AS 'OT_DAILY_DAY02', CASE `OT_DAILY_DAY03` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY03`) ,0) END AS 'OT_DAILY_DAY03', CASE `OT_DAILY_DAY04` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY04`) ,0) END AS 'OT_DAILY_DAY04', CASE `OT_DAILY_DAY05` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY05`) ,0) END AS 'OT_DAILY_DAY05', CASE `OT_DAILY_DAY06` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY06`) ,0) END AS 'OT_DAILY_DAY06', CASE `OT_DAILY_DAY07` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY07`) ,0) END AS 'OT_DAILY_DAY07', CASE `OT_DAILY_DAY08` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY08`) ,0) END AS 'OT_DAILY_DAY08', CASE `OT_DAILY_DAY09` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY09`) ,0) END AS 'OT_DAILY_DAY09', CASE `OT_DAILY_DAY10` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY10`) ,0) END AS 'OT_DAILY_DAY10', CASE `OT_DAILY_DAY11` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY11`) ,0) END AS 'OT_DAILY_DAY11', CASE `OT_DAILY_DAY12` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY12`) ,0) END AS 'OT_DAILY_DAY12', CASE `OT_DAILY_DAY13` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY13`) ,0) END AS 'OT_DAILY_DAY13', CASE `OT_DAILY_DAY14` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY14`) ,0) END AS 'OT_DAILY_DAY14', CASE `OT_DAILY_DAY15` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY15`) ,0) END AS 'OT_DAILY_DAY15', CASE `OT_DAILY_DAY16` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY16`) ,0) END AS 'OT_DAILY_DAY16', CASE `OT_DAILY_DAY17` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY17`) ,0) END AS 'OT_DAILY_DAY17', CASE `OT_DAILY_DAY18` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY18`) ,0) END AS 'OT_DAILY_DAY18', CASE `OT_DAILY_DAY19` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY19`) ,0) END AS 'OT_DAILY_DAY19', CASE `OT_DAILY_DAY20` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY20`) ,0) END AS 'OT_DAILY_DAY20', CASE `OT_DAILY_DAY21` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY21`) ,0) END AS 'OT_DAILY_DAY21', CASE `OT_DAILY_DAY22` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY22`) ,0) END AS 'OT_DAILY_DAY22', CASE `OT_DAILY_DAY23` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY23`) ,0) END AS 'OT_DAILY_DAY23', CASE `OT_DAILY_DAY24` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY24`) ,0) END AS 'OT_DAILY_DAY24', CASE `OT_DAILY_DAY25` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY25`) ,0) END AS 'OT_DAILY_DAY25', CASE `OT_DAILY_DAY26` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY26`) ,0) END AS 'OT_DAILY_DAY26', CASE `OT_DAILY_DAY27` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY27`) ,0) END AS 'OT_DAILY_DAY27', CASE `OT_DAILY_DAY28` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY28`) ,0) END AS 'OT_DAILY_DAY28', CASE `OT_DAILY_DAY29` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY29`) ,0) END AS 'OT_DAILY_DAY29', CASE `OT_DAILY_DAY30` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY30`) ,0), 0) END AS 'OT_DAILY_DAY30', CASE `OT_DAILY_DAY31` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY31`) ,0) END AS 'OT_DAILY_DAY31',(SELECT CASE `Employee_type` WHEN 'Reliever' THEN CONCAT(`pay_employee_master`.`emp_name`, '-', 'Reliever') ELSE `pay_employee_master`.`emp_name` END) AS 'emp_name',IFNULL(TIME_FORMAT(sec_to_time(`pay_daily_ot_muster`.`TOTAL_OT`),'%H:%i:%s') ,0) as TOTAL_OT  FROM `pay_attendance_muster` INNER JOIN `pay_employee_master` ON `pay_attendance_muster`.`EMP_CODE` = `pay_employee_master`.`EMP_CODE` AND `pay_attendance_muster`.`COMP_CODE` = `pay_employee_master`.`COMP_CODE` AND `pay_attendance_muster`.`UNIT_CODE` = `pay_employee_master`.`UNIT_CODE` LEFT OUTER JOIN `pay_ot_muster` ON `pay_attendance_muster`.`EMP_CODE` = `pay_ot_muster`.`EMP_CODE` AND `pay_attendance_muster`.`COMP_CODE` = `pay_ot_muster`.`COMP_CODE` AND `pay_attendance_muster`.`UNIT_CODE` = `pay_ot_muster`.`UNIT_CODE` AND `pay_attendance_muster`.`MONTH` = `pay_ot_muster`.`MONTH` AND `pay_attendance_muster`.`YEAR` = `pay_ot_muster`.`YEAR` LEFT OUTER JOIN `pay_daily_ot_muster` ON `pay_attendance_muster`.`EMP_CODE` = `pay_daily_ot_muster`.`EMP_CODE` AND `pay_attendance_muster`.`COMP_CODE` = `pay_daily_ot_muster`.`COMP_CODE` AND `pay_attendance_muster`.`UNIT_CODE` = `pay_daily_ot_muster`.`UNIT_CODE` AND `pay_attendance_muster`.`MONTH` = `pay_daily_ot_muster`.`MONTH` AND `pay_attendance_muster`.`YEAR` = `pay_daily_ot_muster`.`YEAR`   WHERE pay_employee_master.COMP_CODE ='" + Session["COMP_CODE"].ToString() + "'" + where_unit + " " + where + " ORDER BY pay_employee_master.EMP_name", d.con1);

                    adp = new MySqlDataAdapter("SELECT `pay_attendance_muster`.*, IFNULL(`pay_ot_muster`.`OT_DAY01`, 0) AS 'OT_DAY01', IFNULL(`pay_ot_muster`.`OT_DAY01`, 0) AS 'OT_DAY01', IFNULL(`pay_ot_muster`.`OT_DAY02`, 0) AS 'OT_DAY02', IFNULL(`pay_ot_muster`.`OT_DAY03`, 0) AS 'OT_DAY03', IFNULL(`pay_ot_muster`.`OT_DAY04`, 0) AS 'OT_DAY04', IFNULL(`pay_ot_muster`.`OT_DAY05`, 0) AS 'OT_DAY05', IFNULL(`pay_ot_muster`.`OT_DAY06`, 0) AS 'OT_DAY06', IFNULL(`pay_ot_muster`.`OT_DAY07`, 0) AS 'OT_DAY07', IFNULL(`pay_ot_muster`.`OT_DAY08`, 0) AS 'OT_DAY08', IFNULL(`pay_ot_muster`.`OT_DAY09`, 0) AS 'OT_DAY09', IFNULL(`pay_ot_muster`.`OT_DAY10`, 0) AS 'OT_DAY10', IFNULL(`pay_ot_muster`.`OT_DAY11`, 0) AS 'OT_DAY11', IFNULL(`pay_ot_muster`.`OT_DAY12`, 0) AS 'OT_DAY12', IFNULL(`pay_ot_muster`.`OT_DAY13`, 0) AS 'OT_DAY13', IFNULL(`pay_ot_muster`.`OT_DAY14`, 0) AS 'OT_DAY14', IFNULL(`pay_ot_muster`.`OT_DAY15`, 0) AS 'OT_DAY15', IFNULL(`pay_ot_muster`.`OT_DAY16`, 0) AS 'OT_DAY16', IFNULL(`pay_ot_muster`.`OT_DAY17`, 0) AS 'OT_DAY17', IFNULL(`pay_ot_muster`.`OT_DAY18`, 0) AS 'OT_DAY18', IFNULL(`pay_ot_muster`.`OT_DAY19`, 0) AS 'OT_DAY19', IFNULL(`pay_ot_muster`.`OT_DAY20`, 0) AS 'OT_DAY20', IFNULL(`pay_ot_muster`.`OT_DAY21`, 0) AS 'OT_DAY21', IFNULL(`pay_ot_muster`.`OT_DAY22`, 0) AS 'OT_DAY22', IFNULL(`pay_ot_muster`.`OT_DAY23`, 0) AS 'OT_DAY23', IFNULL(`pay_ot_muster`.`OT_DAY24`, 0) AS 'OT_DAY24', IFNULL(`pay_ot_muster`.`OT_DAY25`, 0) AS 'OT_DAY25', IFNULL(`pay_ot_muster`.`OT_DAY26`, 0) AS 'OT_DAY26', IFNULL(`pay_ot_muster`.`OT_DAY27`, 0) AS 'OT_DAY27', IFNULL(`pay_ot_muster`.`OT_DAY28`, 0) AS 'OT_DAY28', IFNULL(`pay_ot_muster`.`OT_DAY29`, 0) AS 'OT_DAY29', IFNULL(`pay_ot_muster`.`OT_DAY30`, 0) AS 'OT_DAY30', IFNULL(`pay_ot_muster`.`OT_DAY31`, 0) AS 'OT_DAY31', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY01`, 0) AS 'OT_DAILY_DAY01', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY02`, 0) AS 'OT_DAILY_DAY02', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY03`, 0) AS 'OT_DAILY_DAY03', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY04`, 0) AS 'OT_DAILY_DAY04', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY05`, 0) AS 'OT_DAILY_DAY05', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY06`, 0) AS 'OT_DAILY_DAY06', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY07`, 0) AS 'OT_DAILY_DAY07', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY08`, 0) AS 'OT_DAILY_DAY08', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY09`, 0) AS 'OT_DAILY_DAY09', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY10`, 0) AS 'OT_DAILY_DAY10', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY11`, 0) AS 'OT_DAILY_DAY11', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY12`, 0) AS 'OT_DAILY_DAY12', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY13`, 0) AS 'OT_DAILY_DAY13', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY14`, 0) AS 'OT_DAILY_DAY14', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY15`, 0) AS 'OT_DAILY_DAY15', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY16`, 0) AS 'OT_DAILY_DAY16', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY17`, 0) AS 'OT_DAILY_DAY17', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY18`, 0) AS 'OT_DAILY_DAY18', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY19`, 0) AS 'OT_DAILY_DAY19', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY20`, 0) AS 'OT_DAILY_DAY20', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY21`, 0) AS 'OT_DAILY_DAY21', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY22`, 0) AS 'OT_DAILY_DAY22', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY23`, 0) AS 'OT_DAILY_DAY23', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY24`, 0) AS 'OT_DAILY_DAY24', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY25`, 0) AS 'OT_DAILY_DAY25', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY26`, 0) AS 'OT_DAILY_DAY26', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY27`, 0) AS 'OT_DAILY_DAY27', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY28`, 0) AS 'OT_DAILY_DAY28', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY29`, 0) AS 'OT_DAILY_DAY29', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY30`, 0) AS 'OT_DAILY_DAY30', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY31`, 0) AS 'OT_DAILY_DAY31', (SELECT CASE `Employee_type` WHEN 'Reliever' THEN CONCAT(`pay_employee_master`.`emp_name`, '-', 'Reliever') ELSE `pay_employee_master`.`emp_name` END) AS 'emp_name', IFNULL(`pay_daily_ot_muster`.`TOTAL_OT`, 0) AS 'TOTAL_OT' FROM `pay_attendance_muster` INNER JOIN `pay_employee_master` ON `pay_attendance_muster`.`EMP_CODE` = `pay_employee_master`.`EMP_CODE` AND `pay_attendance_muster`.`COMP_CODE` = `pay_employee_master`.`COMP_CODE` AND `pay_attendance_muster`.`UNIT_CODE` = `pay_employee_master`.`UNIT_CODE` LEFT OUTER JOIN `pay_ot_muster` ON `pay_attendance_muster`.`EMP_CODE` = `pay_ot_muster`.`EMP_CODE` AND `pay_attendance_muster`.`COMP_CODE` = `pay_ot_muster`.`COMP_CODE` AND `pay_attendance_muster`.`UNIT_CODE` = `pay_ot_muster`.`UNIT_CODE` AND `pay_attendance_muster`.`MONTH` = `pay_ot_muster`.`MONTH` AND `pay_attendance_muster`.`YEAR` = `pay_ot_muster`.`YEAR` LEFT OUTER JOIN `pay_daily_ot_muster` ON `pay_attendance_muster`.`EMP_CODE` = `pay_daily_ot_muster`.`EMP_CODE` AND `pay_attendance_muster`.`COMP_CODE` = `pay_daily_ot_muster`.`COMP_CODE` AND `pay_attendance_muster`.`UNIT_CODE` = `pay_daily_ot_muster`.`UNIT_CODE` AND `pay_attendance_muster`.`MONTH` = `pay_daily_ot_muster`.`MONTH` AND `pay_attendance_muster`.`YEAR` = `pay_daily_ot_muster`.`YEAR` WHERE pay_employee_master.COMP_CODE ='" + Session["COMP_CODE"].ToString() + "'" + where_unit + " " + where + " ORDER BY pay_employee_master.EMP_name", d.con1);

                }
                else
                {
                    //adp = new MySqlDataAdapter("SELECT pay_attendance_muster.*,0 AS 'OT_DAY01',0 AS 'OT_DAY02',0 AS 'OT_DAY03',0 AS 'OT_DAY04',0 AS 'OT_DAY05',0 AS 'OT_DAY06',0 AS 'OT_DAY07',0 AS 'OT_DAY08',0 AS 'OT_DAY09',0 AS 'OT_DAY10',0 AS 'OT_DAY11',0 AS 'OT_DAY12',0 AS 'OT_DAY13',0 AS 'OT_DAY14',0 AS 'OT_DAY15',0 AS 'OT_DAY16',0 AS 'OT_DAY17',0 AS 'OT_DAY18',0 AS 'OT_DAY19',0 AS 'OT_DAY20',0 AS 'OT_DAY21',0 AS 'OT_DAY22',0 AS 'OT_DAY23',0 AS 'OT_DAY24',0 AS 'OT_DAY25',0 AS 'OT_DAY26',0 AS 'OT_DAY27',0 AS 'OT_DAY28',0 AS 'OT_DAY29',0 AS 'OT_DAY30',0 AS 'OT_DAY31',pay_employee_master.EMP_NAME FROM pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.EMP_CODE =pay_employee_master.EMP_CODE and pay_attendance_muster.COMP_CODE = pay_employee_master.COMP_CODE and pay_attendance_muster.UNIT_CODE = pay_employee_master.UNIT_CODE left outer join pay_ot_muster on pay_attendance_muster.EMP_CODE =pay_ot_muster.EMP_CODE and pay_attendance_muster.COMP_CODE = pay_ot_muster.COMP_CODE and pay_attendance_muster.UNIT_CODE = pay_ot_muster.UNIT_CODE and pay_attendance_muster.MONTH = pay_ot_muster.MONTH and pay_attendance_muster.YEAR = pay_ot_muster.YEAR WHERE pay_attendance_muster.COMP_CODE ='" + Session["COMP_CODE"].ToString() + "'" + where_unit + " " + where + " ORDER BY pay_employee_master.EMP_CODE", d.con1);//vv
                    // adp = new MySqlDataAdapter("SELECT pay_attendance_muster.*,IFNULL(pay_daily_ot_muster.OT_DAILY_DAY01, 0) AS 'OT_DAILY_DAY01',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY02, 0) AS 'OT_DAILY_DAY02',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY03, 0) AS 'OT_DAILY_DAY03',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY04, 0) AS 'OT_DAILY_DAY04',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY05, 0) AS 'OT_DAILY_DAY05',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY06, 0) AS 'OT_DAILY_DAY06',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY07, 0) AS 'OT_DAILY_DAY07',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY08, 0) AS 'OT_DAILY_DAY08',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY09, 0) AS 'OT_DAILY_DAY09',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY10, 0) AS 'OT_DAILY_DAY10',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY11, 0) AS 'OT_DAILY_DAY11',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY12, 0) AS 'OT_DAILY_DAY12',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY13, 0) AS 'OT_DAILY_DAY13',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY14, 0) AS 'OT_DAILY_DAY14',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY15, 0) AS 'OT_DAILY_DAY15',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY16, 0) AS 'OT_DAILY_DAY16',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY17, 0) AS 'OT_DAILY_DAY17',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY18, 0) AS 'OT_DAILY_DAY18',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY19, 0) AS 'OT_DAILY_DAY19',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY20, 0) AS 'OT_DAILY_DAY20',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY21, 0) AS 'OT_DAILY_DAY21',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY22, 0) AS 'OT_DAILY_DAY22',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY23, 0) AS 'OT_DAILY_DAY23',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY24, 0) AS 'OT_DAILY_DAY24',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY25, 0) AS 'OT_DAILY_DAY25',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY26, 0) AS 'OT_DAILY_DAY26',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY27, 0) AS 'OT_DAILY_DAY27',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY28, 0) AS 'OT_DAILY_DAY28',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY29, 0) AS 'OT_DAILY_DAY29',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY30, 0) AS 'OT_DAILY_DAY30',IFNULL(pay_daily_ot_muster.OT_DAILY_DAY31, 0) AS 'OT_DAILY_DAY31',0 AS 'OT_DAY01',0 AS 'OT_DAY02',0 AS 'OT_DAY03',0 AS 'OT_DAY04',0 AS 'OT_DAY05',0 AS 'OT_DAY06',0 AS 'OT_DAY07',0 AS 'OT_DAY08',0 AS 'OT_DAY09',0 AS 'OT_DAY10',0 AS 'OT_DAY11',0 AS 'OT_DAY12',0 AS 'OT_DAY13',0 AS 'OT_DAY14',0 AS 'OT_DAY15',0 AS 'OT_DAY16',0 AS 'OT_DAY17',0 AS 'OT_DAY18',0 AS 'OT_DAY19',0 AS 'OT_DAY20',0 AS 'OT_DAY21',0 AS 'OT_DAY22',0 AS 'OT_DAY23',0 AS 'OT_DAY24',0 AS 'OT_DAY25',0 AS 'OT_DAY26',0 AS 'OT_DAY27',0 AS 'OT_DAY28',0 AS 'OT_DAY29',0 AS 'OT_DAY30',0 AS 'OT_DAY31',(SELECT CASE Employee_type WHEN 'Reliever' THEN CONCAT(pay_employee_master.emp_name, '-', 'Reliever') ELSE pay_employee_master.emp_name END) AS 'emp_name' FROM pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.EMP_CODE =pay_employee_master.EMP_CODE and pay_attendance_muster.COMP_CODE = pay_employee_master.COMP_CODE and pay_attendance_muster.UNIT_CODE = pay_employee_master.UNIT_CODE left outer join pay_ot_muster on pay_employee_master.EMP_CODE =pay_ot_muster.EMP_CODE and pay_employee_master.COMP_CODE = pay_ot_muster.COMP_CODE and pay_employee_master.UNIT_CODE = pay_ot_muster.UNIT_CODE and pay_attendance_muster.MONTH = pay_ot_muster.MONTH and pay_attendance_muster.YEAR = pay_ot_muster.YEAR left outer join pay_daily_ot_muster on pay_employee_master.EMP_CODE =pay_daily_ot_muster.EMP_CODE and pay_employee_master.COMP_CODE = pay_daily_ot_muster.COMP_CODE and pay_employee_master.UNIT_CODE = pay_daily_ot_muster.UNIT_CODE and pay_attendance_muster.MONTH = pay_daily_ot_muster.MONTH and pay_attendance_muster.YEAR = pay_daily_ot_muster.YEAR  WHERE pay_employee_master.COMP_CODE ='" + Session["COMP_CODE"].ToString() + "'" + where_unit + " " + where + " ORDER BY pay_employee_master.emp_name", d.con1);

                    //rahul changes 16-10-2019 ot time format
                    //old query
                    // adp = new MySqlDataAdapter("SELECT `pay_attendance_muster`.*, CASE `OT_DAILY_DAY01` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY01`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY01', CASE `OT_DAILY_DAY02` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY02`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY02', CASE `OT_DAILY_DAY03` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY03`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY03', CASE `OT_DAILY_DAY04` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY04`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY04', CASE `OT_DAILY_DAY05` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY05`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY05', CASE `OT_DAILY_DAY06` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY06`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY06', CASE `OT_DAILY_DAY07` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY07`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY07', CASE `OT_DAILY_DAY08` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY08`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY08', CASE `OT_DAILY_DAY09` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY09`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY09', CASE `OT_DAILY_DAY10` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY10`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY10', CASE `OT_DAILY_DAY11` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY11`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY11', CASE `OT_DAILY_DAY12` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY12`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY12', CASE `OT_DAILY_DAY13` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY13`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY13', CASE `OT_DAILY_DAY14` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY14`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY14', CASE `OT_DAILY_DAY15` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY15`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY15', CASE `OT_DAILY_DAY16` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY16`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY16', CASE `OT_DAILY_DAY17` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY17`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY17', CASE `OT_DAILY_DAY18` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY18`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY18', CASE `OT_DAILY_DAY19` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY19`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY19', CASE `OT_DAILY_DAY20` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY20`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY20', CASE `OT_DAILY_DAY21` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY21`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY21', CASE `OT_DAILY_DAY22` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY22`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY22', CASE `OT_DAILY_DAY23` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY23`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY23', CASE `OT_DAILY_DAY24` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY24`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY24', CASE `OT_DAILY_DAY25` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY25`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY25', CASE `OT_DAILY_DAY26` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY26`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY26', CASE `OT_DAILY_DAY27` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY27`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY27', CASE `OT_DAILY_DAY28` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY28`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY28', CASE `OT_DAILY_DAY29` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY29`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY29', CASE `OT_DAILY_DAY30` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY30`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY30', CASE `OT_DAILY_DAY31` WHEN 0 THEN 0 ELSE IFNULL(SUBSTRING(TIME(FROM_UNIXTIME((`pay_daily_ot_muster`.`OT_DAILY_DAY31`) / 1000)),1, 8), 0) END AS 'OT_DAILY_DAY31', 0 AS 'OT_DAY01', 0 AS 'OT_DAY02', 0 AS 'OT_DAY03', 0 AS 'OT_DAY04', 0 AS 'OT_DAY05', 0 AS 'OT_DAY06', 0 AS 'OT_DAY07', 0 AS 'OT_DAY08', 0 AS 'OT_DAY09', 0 AS 'OT_DAY10', 0 AS 'OT_DAY11', 0 AS 'OT_DAY12', 0 AS 'OT_DAY13', 0 AS 'OT_DAY14', 0 AS 'OT_DAY15', 0 AS 'OT_DAY16', 0 AS 'OT_DAY17', 0 AS 'OT_DAY18', 0 AS 'OT_DAY19', 0 AS 'OT_DAY20', 0 AS 'OT_DAY21', 0 AS 'OT_DAY22', 0 AS 'OT_DAY23', 0 AS 'OT_DAY24', 0 AS 'OT_DAY25', 0 AS 'OT_DAY26', 0 AS 'OT_DAY27', 0 AS 'OT_DAY28', 0 AS 'OT_DAY29', 0 AS 'OT_DAY30', 0 AS 'OT_DAY31', (SELECT CASE `Employee_type` WHEN 'Reliever' THEN CONCAT(`pay_employee_master`.`emp_name`, '-', 'Reliever') ELSE `pay_employee_master`.`emp_name` END) AS 'emp_name' FROM `pay_attendance_muster` INNER JOIN `pay_employee_master` ON `pay_attendance_muster`.`EMP_CODE` = `pay_employee_master`.`EMP_CODE` AND `pay_attendance_muster`.`COMP_CODE` = `pay_employee_master`.`COMP_CODE` AND `pay_attendance_muster`.`UNIT_CODE` = `pay_employee_master`.`UNIT_CODE` LEFT OUTER JOIN `pay_ot_muster` ON `pay_employee_master`.`EMP_CODE` = `pay_ot_muster`.`EMP_CODE` AND `pay_employee_master`.`COMP_CODE` = `pay_ot_muster`.`COMP_CODE` AND `pay_employee_master`.`UNIT_CODE` = `pay_ot_muster`.`UNIT_CODE` AND `pay_attendance_muster`.`MONTH` = `pay_ot_muster`.`MONTH` AND `pay_attendance_muster`.`YEAR` = `pay_ot_muster`.`YEAR` LEFT OUTER JOIN `pay_daily_ot_muster` ON `pay_employee_master`.`EMP_CODE` = `pay_daily_ot_muster`.`EMP_CODE` AND `pay_employee_master`.`COMP_CODE` = `pay_daily_ot_muster`.`COMP_CODE` AND `pay_employee_master`.`UNIT_CODE` = `pay_daily_ot_muster`.`UNIT_CODE` AND `pay_attendance_muster`.`MONTH` = `pay_daily_ot_muster`.`MONTH` AND `pay_attendance_muster`.`YEAR` = `pay_daily_ot_muster`.`YEAR`  WHERE pay_employee_master.COMP_CODE ='" + Session["COMP_CODE"].ToString() + "'" + where_unit + " " + where + " ORDER BY pay_employee_master.emp_name", d.con1);

                    // time to sec convert 
                    //  adp = new MySqlDataAdapter("SELECT `pay_attendance_muster`.*, CASE `OT_DAILY_DAY01` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY01`) ,0) END AS 'OT_DAILY_DAY01', CASE `OT_DAILY_DAY02` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY02`) ,0) END AS 'OT_DAILY_DAY02', CASE `OT_DAILY_DAY03` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY03`) ,0) END AS 'OT_DAILY_DAY03', CASE `OT_DAILY_DAY04` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY04`) ,0) END AS 'OT_DAILY_DAY04', CASE `OT_DAILY_DAY05` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY05`) ,0) END AS 'OT_DAILY_DAY05', CASE `OT_DAILY_DAY06` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY06`) ,0) END AS 'OT_DAILY_DAY06', CASE `OT_DAILY_DAY07` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY07`) ,0) END AS 'OT_DAILY_DAY07', CASE `OT_DAILY_DAY08` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY08`) ,0) END AS 'OT_DAILY_DAY08', CASE `OT_DAILY_DAY09` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY09`) ,0) END AS 'OT_DAILY_DAY09', CASE `OT_DAILY_DAY10` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY10`) ,0) END AS 'OT_DAILY_DAY10', CASE `OT_DAILY_DAY11` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY11`) ,0) END AS 'OT_DAILY_DAY11', CASE `OT_DAILY_DAY12` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY12`) ,0) END AS 'OT_DAILY_DAY12', CASE `OT_DAILY_DAY13` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY13`) ,0) END AS 'OT_DAILY_DAY13', CASE `OT_DAILY_DAY14` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY14`) ,0) END AS 'OT_DAILY_DAY14', CASE `OT_DAILY_DAY15` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY15`) ,0) END AS 'OT_DAILY_DAY15', CASE `OT_DAILY_DAY16` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY16`) ,0) END AS 'OT_DAILY_DAY16', CASE `OT_DAILY_DAY17` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY17`) ,0) END AS 'OT_DAILY_DAY17', CASE `OT_DAILY_DAY18` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY18`) ,0) END AS 'OT_DAILY_DAY18', CASE `OT_DAILY_DAY19` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY19`) ,0) END AS 'OT_DAILY_DAY19', CASE `OT_DAILY_DAY20` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY20`) ,0) END AS 'OT_DAILY_DAY20', CASE `OT_DAILY_DAY21` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY21`) ,0) END AS 'OT_DAILY_DAY21', CASE `OT_DAILY_DAY22` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY22`) ,0) END AS 'OT_DAILY_DAY22', CASE `OT_DAILY_DAY23` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY23`) ,0) END AS 'OT_DAILY_DAY23', CASE `OT_DAILY_DAY24` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY24`) ,0) END AS 'OT_DAILY_DAY24', CASE `OT_DAILY_DAY25` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY25`) ,0) END AS 'OT_DAILY_DAY25', CASE `OT_DAILY_DAY26` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY26`) ,0) END AS 'OT_DAILY_DAY26', CASE `OT_DAILY_DAY27` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY27`) ,0) END AS 'OT_DAILY_DAY27', CASE `OT_DAILY_DAY28` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY28`) ,0) END AS 'OT_DAILY_DAY28', CASE `OT_DAILY_DAY29` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY29`) ,0) END AS 'OT_DAILY_DAY29', CASE `OT_DAILY_DAY30` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY30`) ,0) END AS 'OT_DAILY_DAY30', CASE `OT_DAILY_DAY31` WHEN 0 THEN 0 ELSE IFNULL(sec_to_time(`pay_daily_ot_muster`.`OT_DAILY_DAY31`) ,0) END AS 'OT_DAILY_DAY31', 0 AS 'OT_DAY01', 0 AS 'OT_DAY02', 0 AS 'OT_DAY03', 0 AS 'OT_DAY04', 0 AS 'OT_DAY05', 0 AS 'OT_DAY06', 0 AS 'OT_DAY07', 0 AS 'OT_DAY08', 0 AS 'OT_DAY09', 0 AS 'OT_DAY10', 0 AS 'OT_DAY11', 0 AS 'OT_DAY12', 0 AS 'OT_DAY13', 0 AS 'OT_DAY14', 0 AS 'OT_DAY15', 0 AS 'OT_DAY16', 0 AS 'OT_DAY17', 0 AS 'OT_DAY18', 0 AS 'OT_DAY19', 0 AS 'OT_DAY20', 0 AS 'OT_DAY21', 0 AS 'OT_DAY22', 0 AS 'OT_DAY23', 0 AS 'OT_DAY24', 0 AS 'OT_DAY25', 0 AS 'OT_DAY26', 0 AS 'OT_DAY27', 0 AS 'OT_DAY28', 0 AS 'OT_DAY29', 0 AS 'OT_DAY30', 0 AS 'OT_DAY31', (SELECT CASE `Employee_type` WHEN 'Reliever' THEN CONCAT(`pay_employee_master`.`emp_name`, '-', 'Reliever') ELSE `pay_employee_master`.`emp_name` END) AS 'emp_name',IFNULL(TIME_FORMAT(sec_to_time(`pay_daily_ot_muster`.`TOTAL_OT`),'%H:%i:%s') ,0) as TOTAL_OT FROM `pay_attendance_muster` INNER JOIN `pay_employee_master` ON `pay_attendance_muster`.`EMP_CODE` = `pay_employee_master`.`EMP_CODE` AND `pay_attendance_muster`.`COMP_CODE` = `pay_employee_master`.`COMP_CODE` AND `pay_attendance_muster`.`UNIT_CODE` = `pay_employee_master`.`UNIT_CODE` LEFT OUTER JOIN `pay_ot_muster` ON `pay_employee_master`.`EMP_CODE` = `pay_ot_muster`.`EMP_CODE` AND `pay_employee_master`.`COMP_CODE` = `pay_ot_muster`.`COMP_CODE` AND `pay_employee_master`.`UNIT_CODE` = `pay_ot_muster`.`UNIT_CODE` AND `pay_attendance_muster`.`MONTH` = `pay_ot_muster`.`MONTH` AND `pay_attendance_muster`.`YEAR` = `pay_ot_muster`.`YEAR` LEFT OUTER JOIN `pay_daily_ot_muster` ON `pay_employee_master`.`EMP_CODE` = `pay_daily_ot_muster`.`EMP_CODE` AND `pay_employee_master`.`COMP_CODE` = `pay_daily_ot_muster`.`COMP_CODE` AND `pay_employee_master`.`UNIT_CODE` = `pay_daily_ot_muster`.`UNIT_CODE` AND `pay_attendance_muster`.`MONTH` = `pay_daily_ot_muster`.`MONTH` AND `pay_attendance_muster`.`YEAR` = `pay_daily_ot_muster`.`YEAR`  WHERE pay_employee_master.COMP_CODE ='" + Session["COMP_CODE"].ToString() + "'" + where_unit + " " + where + " ORDER BY pay_employee_master.emp_name", d.con1);

                    adp = new MySqlDataAdapter("SELECT `pay_attendance_muster`.*, IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY01`, 0) AS 'OT_DAILY_DAY01', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY02`, 0) AS 'OT_DAILY_DAY02', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY03`, 0) AS 'OT_DAILY_DAY03', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY04`, 0) AS 'OT_DAILY_DAY04', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY05`, 0) AS 'OT_DAILY_DAY05', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY06`, 0) AS 'OT_DAILY_DAY06', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY07`, 0) AS 'OT_DAILY_DAY07', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY08`, 0) AS 'OT_DAILY_DAY08', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY09`, 0) AS 'OT_DAILY_DAY09', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY10`, 0) AS 'OT_DAILY_DAY10', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY11`, 0) AS 'OT_DAILY_DAY11', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY12`, 0) AS 'OT_DAILY_DAY12', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY13`, 0) AS 'OT_DAILY_DAY13', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY14`, 0) AS 'OT_DAILY_DAY14', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY15`, 0) AS 'OT_DAILY_DAY15', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY16`, 0) AS 'OT_DAILY_DAY16', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY17`, 0) AS 'OT_DAILY_DAY17', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY18`, 0) AS 'OT_DAILY_DAY18', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY19`, 0) AS 'OT_DAILY_DAY19', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY20`, 0) AS 'OT_DAILY_DAY20', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY21`, 0) AS 'OT_DAILY_DAY21', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY22`, 0) AS 'OT_DAILY_DAY22', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY23`, 0) AS 'OT_DAILY_DAY23', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY24`, 0) AS 'OT_DAILY_DAY24', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY25`, 0) AS 'OT_DAILY_DAY25', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY26`, 0) AS 'OT_DAILY_DAY26', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY27`, 0) AS 'OT_DAILY_DAY27', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY28`, 0) AS 'OT_DAILY_DAY28', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY29`, 0) AS 'OT_DAILY_DAY29', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY30`, 0) AS 'OT_DAILY_DAY30', IFNULL(`pay_daily_ot_muster`.`OT_DAILY_DAY31`, 0) AS 'OT_DAILY_DAY31', 0 AS 'OT_DAY01', 0 AS 'OT_DAY02', 0 AS 'OT_DAY03', 0 AS 'OT_DAY04', 0 AS 'OT_DAY05', 0 AS 'OT_DAY06', 0 AS 'OT_DAY07', 0 AS 'OT_DAY08', 0 AS 'OT_DAY09', 0 AS 'OT_DAY10', 0 AS 'OT_DAY11', 0 AS 'OT_DAY12', 0 AS 'OT_DAY13', 0 AS 'OT_DAY14', 0 AS 'OT_DAY15', 0 AS 'OT_DAY16', 0 AS 'OT_DAY17', 0 AS 'OT_DAY18', 0 AS 'OT_DAY19', 0 AS 'OT_DAY20', 0 AS 'OT_DAY21', 0 AS 'OT_DAY22', 0 AS 'OT_DAY23', 0 AS 'OT_DAY24', 0 AS 'OT_DAY25', 0 AS 'OT_DAY26', 0 AS 'OT_DAY27', 0 AS 'OT_DAY28', 0 AS 'OT_DAY29', 0 AS 'OT_DAY30', 0 AS 'OT_DAY31', (SELECT CASE `Employee_type` WHEN 'Reliever' THEN CONCAT(`pay_employee_master`.`emp_name`, '-', 'Reliever') ELSE `pay_employee_master`.`emp_name` END) AS 'emp_name', IFNULL(`pay_daily_ot_muster`.`TOTAL_OT`, 0) AS 'TOTAL_OT' FROM `pay_attendance_muster` INNER JOIN `pay_employee_master` ON `pay_attendance_muster`.`EMP_CODE` = `pay_employee_master`.`EMP_CODE` AND `pay_attendance_muster`.`COMP_CODE` = `pay_employee_master`.`COMP_CODE` AND `pay_attendance_muster`.`UNIT_CODE` = `pay_employee_master`.`UNIT_CODE` LEFT OUTER JOIN `pay_ot_muster` ON `pay_employee_master`.`EMP_CODE` = `pay_ot_muster`.`EMP_CODE` AND `pay_employee_master`.`COMP_CODE` = `pay_ot_muster`.`COMP_CODE` AND `pay_employee_master`.`UNIT_CODE` = `pay_ot_muster`.`UNIT_CODE` AND `pay_attendance_muster`.`MONTH` = `pay_ot_muster`.`MONTH` AND `pay_attendance_muster`.`YEAR` = `pay_ot_muster`.`YEAR` LEFT OUTER JOIN `pay_daily_ot_muster` ON `pay_employee_master`.`EMP_CODE` = `pay_daily_ot_muster`.`EMP_CODE` AND `pay_employee_master`.`COMP_CODE` = `pay_daily_ot_muster`.`COMP_CODE` AND `pay_employee_master`.`UNIT_CODE` = `pay_daily_ot_muster`.`UNIT_CODE` AND `pay_attendance_muster`.`MONTH` = `pay_daily_ot_muster`.`MONTH` AND `pay_attendance_muster`.`YEAR` = `pay_daily_ot_muster`.`YEAR` WHERE pay_employee_master.COMP_CODE ='" + Session["COMP_CODE"].ToString() + "'" + where_unit + " " + where + " ORDER BY pay_employee_master.emp_name", d.con1);

                }
            }
            else
            {
                //for 2  months timehseet start
                string getdays = d.get_calendar_days(int.Parse(date_common), (mnth.ToString().Length == 2 ? mnth.ToString() : "0" + mnth.ToString()) + "/" + year, 1, 1);

                if (!getdays.Contains("DAY31"))
                {
                    getdays = getdays + " 0 as 'DAY31',";
                }
                if (!getdays.Contains("DAY30"))
                {
                    getdays = getdays + " 0 as 'DAY30',";
                }
                if (!getdays.Contains("DAY29"))
                {
                    getdays = getdays + " 0 as 'DAY29',";
                }
                //vikas add 06/05/2019
                if (ot_applicable == "2" || ot_applicable == "1")
                {
                    if (ot_applicable == "2")
                    {
                        string get_otday = d.get_calendar_days(int.Parse(date_common), (mnth.ToString().Length == 2 ? mnth.ToString() : "0" + mnth.ToString()) + "/" + year, 4, 1);
                        if (!get_otday.Contains("OT_DAILY_DAY31"))
                        {
                            get_otday = get_otday + " 0 as 'OT_DAILY_DAY31',";
                        }
                        if (!get_otday.Contains("OT_DAILY_DAY30"))
                        {
                            get_otday = get_otday + " 0 as 'OT_DAY30',";
                        }
                        if (!get_otday.Contains("OT_DAILY_DAY29"))
                        {
                            get_otday = get_otday + " 0 as 'OT_DAILY_DAY29',";
                        }
                        //changes query rahul
                        adp = new MySqlDataAdapter("SELECT " + getdays + "" + get_otday + " pay_attendance_muster.TOT_DAYS_PRESENT,0 AS 'OT_DAY01',0 AS 'OT_DAY02',0 AS 'OT_DAY03',0 AS 'OT_DAY04',0 AS 'OT_DAY05',0 AS 'OT_DAY06',0 AS 'OT_DAY07',0 AS 'OT_DAY08',0 AS 'OT_DAY09',0 AS 'OT_DAY10',0 AS 'OT_DAY11',0 AS 'OT_DAY12',0 AS 'OT_DAY13',0 AS 'OT_DAY14',0 AS 'OT_DAY15',0 AS 'OT_DAY16',0 AS 'OT_DAY17',0 AS 'OT_DAY18',0 AS 'OT_DAY19',0 AS 'OT_DAY20',0 AS 'OT_DAY21',0 AS 'OT_DAY22',0 AS 'OT_DAY23',0 AS 'OT_DAY24',0 AS 'OT_DAY25',0 AS 'OT_DAY26',0 AS 'OT_DAY27',0 AS 'OT_DAY28',0 AS 'OT_DAY29',0 AS 'OT_DAY30',0 AS 'OT_DAY31', pay_attendance_muster.TOT_DAYS_ABSENT,pay_attendance_muster.TOT_LEAVES, pay_attendance_muster.WEEKLY_OFF, pay_attendance_muster.HOLIDAYS, pay_attendance_muster.TOT_WORKING_DAYS, pay_attendance_muster.ot_hours,(SELECT CASE Employee_type WHEN 'Reliever' THEN CONCAT(emp_name, '-', 'Reliever') ELSE emp_name END) AS 'EMP_NAME',pay_employee_master.emp_CODE, pay_employee_master.UNIT_CODE,IFNULL(`pay_daily_ot_muster`.`TOTAL_OT`,0) as TOTAL_OT FROM pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.EMP_CODE =pay_employee_master.EMP_CODE and pay_attendance_muster.COMP_CODE = pay_employee_master.COMP_CODE and pay_attendance_muster.UNIT_CODE = pay_employee_master.UNIT_CODE left outer join pay_ot_muster on pay_attendance_muster.EMP_CODE =pay_ot_muster.EMP_CODE and pay_attendance_muster.COMP_CODE = pay_ot_muster.COMP_CODE and pay_attendance_muster.UNIT_CODE = pay_ot_muster.UNIT_CODE and pay_attendance_muster.MONTH = pay_ot_muster.MONTH and pay_attendance_muster.YEAR = pay_ot_muster.YEAR LEFT JOIN pay_attendance_muster t2 ON t2.Year = " + (mnth == 1 ? year - 1 : year) + " AND pay_employee_master.COMP_CODE = t2.COMP_CODE AND pay_employee_master.UNIT_CODE = t2.UNIT_CODE AND pay_employee_master.EMP_CODE = t2.EMP_CODE AND t2.month = " + (mnth == 1 ? 12 : mnth - 1) + " LEFT OUTER JOIN pay_ot_muster t3 ON  " + (mnth == 1 ? year - 1 : year) + " = t3.YEAR AND pay_employee_master.UNIT_CODE = t3.UNIT_CODE AND pay_employee_master.EMP_CODE = t3.EMP_CODE AND pay_employee_master.COMP_CODE = t3.COMP_CODE AND t3.month = " + (mnth == 1 ? 12 : mnth - 1) + " LEFT OUTER JOIN `pay_daily_ot_muster` t4  ON  " + (mnth == 1 ? year - 1 : year) + " = `t4`.`YEAR` AND `pay_employee_master`.`UNIT_CODE` = `t4`.`UNIT_CODE` AND `pay_employee_master`.`EMP_CODE` = `t4`.`EMP_CODE` AND `pay_employee_master`.`COMP_CODE` = `t4`.`COMP_CODE` AND `t4`.`month` = " + (mnth == 1 ? 12 : mnth - 1) + " LEFT OUTER JOIN `pay_daily_ot_muster` ON `pay_attendance_muster`.`YEAR` = `pay_daily_ot_muster`.`YEAR` AND `pay_employee_master`.`UNIT_CODE` = `pay_daily_ot_muster`.`UNIT_CODE` AND `pay_employee_master`.`EMP_CODE` = `pay_daily_ot_muster`.`EMP_CODE` AND `pay_employee_master`.`COMP_CODE` = `pay_daily_ot_muster`.`COMP_CODE` AND `pay_daily_ot_muster`.`month` = `pay_attendance_muster`.`MONTH` WHERE pay_employee_master.COMP_CODE ='" + Session["COMP_CODE"].ToString() + "'" + where_unit + " and pay_attendance_muster.month = '" + hidden_month.Value + "' and  pay_attendance_muster.year = '" + hidden_year.Value + "' " + where + " ORDER BY pay_employee_master.EMP_name", d.con1);
                    }
                    //end code 06/05/2019

                    else if (ot_applicable == "1")
                    {
                        string get_otdays = d.get_calendar_days(int.Parse(date_common), (mnth.ToString().Length == 2 ? mnth.ToString() : "0" + mnth.ToString()) + "/" + year, 3, 1);
                        if (!get_otdays.Contains("OT_DAY31"))
                        {
                            get_otdays = get_otdays + " 0 as 'OT_DAY31',";
                        }
                        if (!get_otdays.Contains("OT_DAY30"))
                        {
                            get_otdays = get_otdays + " 0 as 'OT_DAY30',";
                        }
                        if (!get_otdays.Contains("OT_DAY29"))
                        {
                            get_otdays = get_otdays + " 0 as 'OT_DAY29',";
                        }
                        //  adp = new MySqlDataAdapter("SELECT " + getdays + "" + get_otdays + "" + get_otday + " pay_attendance_muster.TOT_DAYS_PRESENT, pay_attendance_muster.TOT_DAYS_ABSENT,pay_attendance_muster.TOT_LEAVES, pay_attendance_muster.WEEKLY_OFF, pay_attendance_muster.HOLIDAYS, pay_attendance_muster.TOT_WORKING_DAYS, pay_attendance_muster.ot_hours,(SELECT CASE Employee_type WHEN 'Reliever' THEN CONCAT(emp_name, '-', 'Reliever') ELSE emp_name END) AS 'EMP_NAME',pay_employee_master.emp_CODE, pay_employee_master.UNIT_CODE FROM pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.EMP_CODE =pay_employee_master.EMP_CODE and pay_attendance_muster.COMP_CODE = pay_employee_master.COMP_CODE and pay_attendance_muster.UNIT_CODE = pay_employee_master.UNIT_CODE left outer join pay_ot_muster on pay_attendance_muster.EMP_CODE =pay_ot_muster.EMP_CODE and pay_attendance_muster.COMP_CODE = pay_ot_muster.COMP_CODE and pay_attendance_muster.UNIT_CODE = pay_ot_muster.UNIT_CODE and pay_attendance_muster.MONTH = pay_ot_muster.MONTH and pay_attendance_muster.YEAR = pay_ot_muster.YEAR LEFT JOIN pay_attendance_muster t2 ON t2.Year = " + (mnth == 1 ? year - 1 : year) + " AND pay_employee_master.COMP_CODE = t2.COMP_CODE AND pay_employee_master.UNIT_CODE = t2.UNIT_CODE AND pay_employee_master.EMP_CODE = t2.EMP_CODE AND t2.month = " + (mnth == 1 ? 12 : mnth - 1) + " LEFT OUTER JOIN pay_ot_muster t3 ON  " + (mnth == 1 ? year - 1 : year) + " = t3.YEAR AND pay_employee_master.UNIT_CODE = t3.UNIT_CODE AND pay_employee_master.EMP_CODE = t3.EMP_CODE AND pay_employee_master.COMP_CODE = t3.COMP_CODE AND t3.month = " + (mnth == 1 ? 12 : mnth - 1) + " WHERE pay_employee_master.COMP_CODE ='" + Session["COMP_CODE"].ToString() + "'" + where_unit + " and pay_attendance_muster.month = '" + hidden_month.Value + "' and  pay_attendance_muster.year = '" + hidden_year.Value + "' " + where + " ORDER BY pay_employee_master.EMP_name", d.con1);
                        adp = new MySqlDataAdapter("SELECT " + getdays + "" + get_otdays + "0 AS 'OT_DAILY_DAY01',0 AS 'OT_DAILY_DAY02',0 AS 'OT_DAILY_DAY03',0 AS 'OT_DAILY_DAY04',0 AS 'OT_DAILY_DAY05',0 AS 'OT_DAILY_DAY06',0 AS 'OT_DAILY_DAY07',0 AS 'OT_DAILY_DAY08',0 AS 'OT_DAILY_DAY09',0 AS 'OT_DAILY_DAY10',0 AS 'OT_DAILY_DAY11',0 AS 'OT_DAILY_DAY12',0 AS 'OT_DAILY_DAY13',0 AS 'OT_DAILY_DAY14',0 AS 'OT_DAILY_DAY15',0 AS 'OT_DAILY_DAY16',0 AS 'OT_DAILY_DAY17',0 AS 'OT_DAILY_DAY18',0 AS 'OT_DAILY_DAY19',0 AS 'OT_DAILY_DAY20',0 AS 'OT_DAILY_DAY21',0 AS 'OT_DAILY_DAY22',0 AS 'OT_DAILY_DAY23',0 AS 'OT_DAILY_DAY24',0 AS 'OT_DAILY_DAY25',0 AS 'OT_DAILY_DAY26',0 AS 'OT_DAILY_DAY27',0 AS 'OT_DAILY_DAY28',0 AS 'OT_DAILY_DAY29',0 AS 'OT_DAILY_DAY30',0 AS 'OT_DAILY_DAY31', pay_attendance_muster.TOT_DAYS_PRESENT, pay_attendance_muster.TOT_DAYS_ABSENT,pay_attendance_muster.TOT_LEAVES, pay_attendance_muster.WEEKLY_OFF, pay_attendance_muster.HOLIDAYS, pay_attendance_muster.TOT_WORKING_DAYS, pay_attendance_muster.ot_hours,(SELECT CASE Employee_type WHEN 'Reliever' THEN CONCAT(emp_name, '-', 'Reliever') ELSE emp_name END) AS 'EMP_NAME',pay_employee_master.emp_CODE, pay_employee_master.UNIT_CODE,IFNULL(`pay_daily_ot_muster`.`TOTAL_OT`,0) as TOTAL_OT FROM pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.EMP_CODE =pay_employee_master.EMP_CODE and pay_attendance_muster.COMP_CODE = pay_employee_master.COMP_CODE and pay_attendance_muster.UNIT_CODE = pay_employee_master.UNIT_CODE left outer join pay_ot_muster on pay_attendance_muster.EMP_CODE =pay_ot_muster.EMP_CODE and pay_attendance_muster.COMP_CODE = pay_ot_muster.COMP_CODE and pay_attendance_muster.UNIT_CODE = pay_ot_muster.UNIT_CODE and pay_attendance_muster.MONTH = pay_ot_muster.MONTH and pay_attendance_muster.YEAR = pay_ot_muster.YEAR LEFT JOIN pay_attendance_muster t2 ON t2.Year = " + (mnth == 1 ? year - 1 : year) + " AND pay_employee_master.COMP_CODE = t2.COMP_CODE AND pay_employee_master.UNIT_CODE = t2.UNIT_CODE AND pay_employee_master.EMP_CODE = t2.EMP_CODE AND t2.month = " + (mnth == 1 ? 12 : mnth - 1) + " LEFT OUTER JOIN pay_ot_muster t3 ON  " + (mnth == 1 ? year - 1 : year) + " = t3.YEAR AND pay_employee_master.UNIT_CODE = t3.UNIT_CODE AND pay_employee_master.EMP_CODE = t3.EMP_CODE AND pay_employee_master.COMP_CODE = t3.COMP_CODE AND t3.month = " + (mnth == 1 ? 12 : mnth - 1) + " LEFT OUTER JOIN `pay_daily_ot_muster` t4  ON  " + (mnth == 1 ? year - 1 : year) + " = `t4`.`YEAR` AND `pay_employee_master`.`UNIT_CODE` = `t4`.`UNIT_CODE` AND `pay_employee_master`.`EMP_CODE` = `t4`.`EMP_CODE` AND `pay_employee_master`.`COMP_CODE` = `t4`.`COMP_CODE` AND `t4`.`month` = " + (mnth == 1 ? 12 : mnth - 1) + " LEFT OUTER JOIN `pay_daily_ot_muster` ON `pay_attendance_muster`.`YEAR` = `pay_daily_ot_muster`.`YEAR` AND `pay_employee_master`.`UNIT_CODE` = `pay_daily_ot_muster`.`UNIT_CODE` AND `pay_employee_master`.`EMP_CODE` = `pay_daily_ot_muster`.`EMP_CODE` AND `pay_employee_master`.`COMP_CODE` = `pay_daily_ot_muster`.`COMP_CODE` AND `pay_daily_ot_muster`.`month` = `pay_attendance_muster`.`MONTH` WHERE pay_employee_master.COMP_CODE ='" + Session["COMP_CODE"].ToString() + "'" + where_unit + " and pay_attendance_muster.month = '" + hidden_month.Value + "' and  pay_attendance_muster.year = '" + hidden_year.Value + "' " + where + " ORDER BY pay_employee_master.EMP_name", d.con1);
                    }
                }
                else
                {
                    //string function1 = where_function();
                    string function1 = where_function;
                    string unit_code = "";

                    //if (ddl_unitcode.SelectedValue == "ALL")
                    //{
                    //    unit_code = "select unit_code from pay_unit_master where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + Session["CLIENT_CODE"].ToString() + "' and  STATE_NAME  = '" + Session["state_name"].ToString() + "' and branch_status = '0' AND  unit_code  IN (SELECT DISTINCT ( unit_code ) FROM  pay_employee_master  WHERE '" + Session["comp_code"].ToString() + "' =  pay_employee_master . comp_code  AND  pay_employee_master . client_code  = '" + Session["CLIENT_CODE"].ToString() + "' and  client_wise_state  = '" + Session["state_name"].ToString() + "' " + function + " ) ";
                    //}
                    //else
                    //{
                    //Session["UNIT_CODE"] = ddl_unitcode.SelectedValue;
                    //unit_code = "pay_unit_master.unit_code = '" +Session["UNIT_CODE"].ToString() + "'";
                    unit_code = "'" + ddl_branch_name.SelectedValue + "'";
                    // }

                    if (tempflag == "yes")
                    {
                        string get_otday = d.get_calendar_days(int.Parse(date_common), (mnth.ToString().Length == 2 ? mnth.ToString() : "0" + mnth.ToString()) + "/" + year, 4, 1);
                        if (!get_otday.Contains("OT_DAILY_DAY31"))
                        {
                            get_otday = get_otday + " 0 as 'OT_DAILY_DAY31',";
                        }
                        if (!get_otday.Contains("OT_DAILY_DAY30"))
                        {
                            get_otday = get_otday + " 0 as 'OT_DAY30',";
                        }
                        if (!get_otday.Contains("OT_DAILY_DAY29"))
                        {
                            get_otday = get_otday + " 0 as 'OT_DAILY_DAY29',";
                        }
                        //changes query rahul
                        adp = new MySqlDataAdapter("SELECT " + getdays + "" + get_otday + " pay_attendance_muster.TOT_DAYS_PRESENT,0 AS 'OT_DAY01',0 AS 'OT_DAY02',0 AS 'OT_DAY03',0 AS 'OT_DAY04',0 AS 'OT_DAY05',0 AS 'OT_DAY06',0 AS 'OT_DAY07',0 AS 'OT_DAY08',0 AS 'OT_DAY09',0 AS 'OT_DAY10',0 AS 'OT_DAY11',0 AS 'OT_DAY12',0 AS 'OT_DAY13',0 AS 'OT_DAY14',0 AS 'OT_DAY15',0 AS 'OT_DAY16',0 AS 'OT_DAY17',0 AS 'OT_DAY18',0 AS 'OT_DAY19',0 AS 'OT_DAY20',0 AS 'OT_DAY21',0 AS 'OT_DAY22',0 AS 'OT_DAY23',0 AS 'OT_DAY24',0 AS 'OT_DAY25',0 AS 'OT_DAY26',0 AS 'OT_DAY27',0 AS 'OT_DAY28',0 AS 'OT_DAY29',0 AS 'OT_DAY30',0 AS 'OT_DAY31', pay_attendance_muster.TOT_DAYS_ABSENT,pay_attendance_muster.TOT_LEAVES, pay_attendance_muster.WEEKLY_OFF, pay_attendance_muster.HOLIDAYS, pay_attendance_muster.TOT_WORKING_DAYS, pay_attendance_muster.ot_hours,(SELECT CASE Employee_type WHEN 'Reliever' THEN CONCAT(emp_name, '-', 'Reliever') ELSE emp_name END) AS 'EMP_NAME',pay_employee_master.emp_CODE, pay_employee_master.UNIT_CODE,IFNULL(`pay_daily_ot_muster`.`TOTAL_OT`,0) as TOTAL_OT FROM pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.EMP_CODE =pay_employee_master.EMP_CODE and pay_attendance_muster.COMP_CODE = pay_employee_master.COMP_CODE and pay_attendance_muster.UNIT_CODE = pay_employee_master.UNIT_CODE left outer join pay_ot_muster on pay_attendance_muster.EMP_CODE =pay_ot_muster.EMP_CODE and pay_attendance_muster.COMP_CODE = pay_ot_muster.COMP_CODE and pay_attendance_muster.UNIT_CODE = pay_ot_muster.UNIT_CODE and pay_attendance_muster.MONTH = pay_ot_muster.MONTH and pay_attendance_muster.YEAR = pay_ot_muster.YEAR LEFT JOIN pay_attendance_muster t2 ON t2.Year = " + (mnth == 1 ? year - 1 : year) + " AND pay_employee_master.COMP_CODE = t2.COMP_CODE AND pay_employee_master.UNIT_CODE = t2.UNIT_CODE AND pay_employee_master.EMP_CODE = t2.EMP_CODE AND t2.month = " + (mnth == 1 ? 12 : mnth - 1) + " LEFT OUTER JOIN pay_ot_muster t3 ON  " + (mnth == 1 ? year - 1 : year) + " = t3.YEAR AND pay_employee_master.UNIT_CODE = t3.UNIT_CODE AND pay_employee_master.EMP_CODE = t3.EMP_CODE AND pay_employee_master.COMP_CODE = t3.COMP_CODE AND t3.month = " + (mnth == 1 ? 12 : mnth - 1) + " LEFT OUTER JOIN `pay_daily_ot_muster` t4  ON  " + (mnth == 1 ? year - 1 : year) + " = `t4`.`YEAR` AND `pay_employee_master`.`UNIT_CODE` = `t4`.`UNIT_CODE` AND `pay_employee_master`.`EMP_CODE` = `t4`.`EMP_CODE` AND `pay_employee_master`.`COMP_CODE` = `t4`.`COMP_CODE` AND `t4`.`month` = " + (mnth == 1 ? 12 : mnth - 1) + " LEFT OUTER JOIN `pay_daily_ot_muster` ON `pay_attendance_muster`.`YEAR` = `pay_daily_ot_muster`.`YEAR` AND `pay_employee_master`.`UNIT_CODE` = `pay_daily_ot_muster`.`UNIT_CODE` AND `pay_employee_master`.`EMP_CODE` = `pay_daily_ot_muster`.`EMP_CODE` AND `pay_employee_master`.`COMP_CODE` = `pay_daily_ot_muster`.`COMP_CODE` AND `pay_daily_ot_muster`.`month` = `pay_attendance_muster`.`MONTH` WHERE pay_employee_master.COMP_CODE ='" + Session["COMP_CODE"].ToString() + "'" + where_unit + " and pay_attendance_muster.month = '" + hidden_month.Value + "' and  pay_attendance_muster.year = '" + hidden_year.Value + "' " + where + "  " + where_unit + " ORDER BY pay_employee_master.EMP_name", d.con1);

                    }
                    else
                    {
                        adp = new MySqlDataAdapter("SELECT " + getdays + " pay_employee_master.emp_CODE, pay_employee_master.UNIT_CODE,0 AS 'OT_DAILY_DAY01',0 AS 'OT_DAILY_DAY02',0 AS 'OT_DAILY_DAY03',0 AS 'OT_DAILY_DAY04',0 AS 'OT_DAILY_DAY05',0 AS 'OT_DAILY_DAY06',0 AS 'OT_DAILY_DAY07',0 AS 'OT_DAILY_DAY08',0 AS 'OT_DAILY_DAY09',0 AS 'OT_DAILY_DAY10',0 AS 'OT_DAILY_DAY11',0 AS 'OT_DAILY_DAY12',0 AS 'OT_DAILY_DAY13',0 AS 'OT_DAILY_DAY14',0 AS 'OT_DAILY_DAY15',0 AS 'OT_DAILY_DAY16',0 AS 'OT_DAILY_DAY17',0 AS 'OT_DAILY_DAY18',0 AS 'OT_DAILY_DAY19',0 AS 'OT_DAILY_DAY20',0 AS 'OT_DAILY_DAY21',0 AS 'OT_DAILY_DAY22',0 AS 'OT_DAILY_DAY23',0 AS 'OT_DAILY_DAY24',0 AS 'OT_DAILY_DAY25',0 AS 'OT_DAILY_DAY26',0 AS 'OT_DAILY_DAY27',0 AS 'OT_DAILY_DAY28',0 AS 'OT_DAILY_DAY29',0 AS 'OT_DAILY_DAY30',0 AS 'OT_DAILY_DAY31',0 AS 'OT_DAY01',0 AS 'OT_DAY02',0 AS 'OT_DAY03',0 AS 'OT_DAY04',0 AS 'OT_DAY05',0 AS 'OT_DAY06',0 AS 'OT_DAY07',0 AS 'OT_DAY08',0 AS 'OT_DAY09',0 AS 'OT_DAY10',0 AS 'OT_DAY11',0 AS 'OT_DAY12',0 AS 'OT_DAY13',0 AS 'OT_DAY14',0 AS 'OT_DAY15',0 AS 'OT_DAY16',0 AS 'OT_DAY17',0 AS 'OT_DAY18',0 AS 'OT_DAY19',0 AS 'OT_DAY20',0 AS 'OT_DAY21',0 AS 'OT_DAY22',0 AS 'OT_DAY23',0 AS 'OT_DAY24',0 AS 'OT_DAY25',0 AS 'OT_DAY26',0 AS 'OT_DAY27',0 AS 'OT_DAY28',0 AS 'OT_DAY29',0 AS 'OT_DAY30',0 AS 'OT_DAY31',pay_attendance_muster.TOT_DAYS_PRESENT, pay_attendance_muster.TOT_DAYS_ABSENT,pay_attendance_muster.TOT_LEAVES,pay_attendance_muster.WEEKLY_OFF, pay_attendance_muster.HOLIDAYS, pay_attendance_muster.TOT_WORKING_DAYS,pay_attendance_muster.ot_hours,(SELECT CASE Employee_type WHEN 'Reliever' THEN CONCAT(emp_name, '-', 'Reliever') ELSE emp_name END) AS 'EMP_NAME',0 as TOTAL_OT FROM pay_attendance_muster LEFT JOIN pay_employee_master ON " + year + " = pay_attendance_muster.year AND pay_attendance_muster.COMP_CODE = pay_employee_master.COMP_CODE AND pay_attendance_muster.UNIT_CODE = pay_employee_master.UNIT_CODE AND pay_attendance_muster.EMP_CODE = pay_employee_master.EMP_CODE AND pay_attendance_muster.month = " + mnth + " LEFT JOIN pay_attendance_muster t2 ON t2.Year = " + (mnth == 1 ? year - 1 : year) + " AND pay_employee_master.COMP_CODE = t2.COMP_CODE AND pay_employee_master.UNIT_CODE = t2.UNIT_CODE AND pay_employee_master.EMP_CODE = t2.EMP_CODE AND t2.month = " + (mnth == 1 ? 12 : mnth - 1) + " WHERE pay_employee_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_employee_master.unit_code IN(" + unit_code + ")  " + where_unit + " order by emp_name", d.con1);
                        //adp = new MySqlDataAdapter("SELECT Distinct " + getdays + " pay_employee_master.emp_CODE, pay_employee_master.UNIT_CODE,0 AS 'OT_DAILY_DAY01',0 AS 'OT_DAILY_DAY02',0 AS 'OT_DAILY_DAY03',0 AS 'OT_DAILY_DAY04',0 AS 'OT_DAILY_DAY05',0 AS 'OT_DAILY_DAY06',0 AS 'OT_DAILY_DAY07',0 AS 'OT_DAILY_DAY08',0 AS 'OT_DAILY_DAY09',0 AS 'OT_DAILY_DAY10',0 AS 'OT_DAILY_DAY11',0 AS 'OT_DAILY_DAY12',0 AS 'OT_DAILY_DAY13',0 AS 'OT_DAILY_DAY14',0 AS 'OT_DAILY_DAY15',0 AS 'OT_DAILY_DAY16',0 AS 'OT_DAILY_DAY17',0 AS 'OT_DAILY_DAY18',0 AS 'OT_DAILY_DAY19',0 AS 'OT_DAILY_DAY20',0 AS 'OT_DAILY_DAY21',0 AS 'OT_DAILY_DAY22',0 AS 'OT_DAILY_DAY23',0 AS 'OT_DAILY_DAY24',0 AS 'OT_DAILY_DAY25',0 AS 'OT_DAILY_DAY26',0 AS 'OT_DAILY_DAY27',0 AS 'OT_DAILY_DAY28',0 AS 'OT_DAILY_DAY29',0 AS 'OT_DAILY_DAY30',0 AS 'OT_DAILY_DAY31',0 AS 'OT_DAY01',0 AS 'OT_DAY02',0 AS 'OT_DAY03',0 AS 'OT_DAY04',0 AS 'OT_DAY05',0 AS 'OT_DAY06',0 AS 'OT_DAY07',0 AS 'OT_DAY08',0 AS 'OT_DAY09',0 AS 'OT_DAY10',0 AS 'OT_DAY11',0 AS 'OT_DAY12',0 AS 'OT_DAY13',0 AS 'OT_DAY14',0 AS 'OT_DAY15',0 AS 'OT_DAY16',0 AS 'OT_DAY17',0 AS 'OT_DAY18',0 AS 'OT_DAY19',0 AS 'OT_DAY20',0 AS 'OT_DAY21',0 AS 'OT_DAY22',0 AS 'OT_DAY23',0 AS 'OT_DAY24',0 AS 'OT_DAY25',0 AS 'OT_DAY26',0 AS 'OT_DAY27',0 AS 'OT_DAY28',0 AS 'OT_DAY29',0 AS 'OT_DAY30',0 AS 'OT_DAY31',pay_attendance_muster.TOT_DAYS_PRESENT, pay_attendance_muster.TOT_DAYS_ABSENT,pay_attendance_muster.TOT_LEAVES,pay_attendance_muster.WEEKLY_OFF, pay_attendance_muster.HOLIDAYS, pay_attendance_muster.TOT_WORKING_DAYS,pay_attendance_muster.ot_hours,(SELECT CASE Employee_type WHEN 'Reliever' THEN CONCAT(emp_name, '-', 'Reliever') ELSE emp_name END) AS 'EMP_NAME' FROM pay_attendance_muster LEFT JOIN pay_employee_master ON " + year + " = pay_attendance_muster.year AND pay_attendance_muster.COMP_CODE = pay_employee_master.COMP_CODE AND pay_attendance_muster.UNIT_CODE = pay_employee_master.UNIT_CODE AND pay_attendance_muster.EMP_CODE = pay_employee_master.EMP_CODE AND pay_attendance_muster.month = " + mnth + " LEFT JOIN pay_attendance_muster t2 ON t2.Year = " + (mnth == 1 ? year - 1 : year) + " AND pay_employee_master.COMP_CODE = t2.COMP_CODE AND pay_employee_master.UNIT_CODE = t2.UNIT_CODE AND pay_employee_master.EMP_CODE = t2.EMP_CODE AND t2.month = " + (mnth == 1 ? 12 : mnth - 1) + " WHERE pay_employee_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_employee_master.unit_code IN(" + unit_code + ") order by emp_name", d.con1);

                    }


                }
            }
            //for 2  months timehseet end
            DataSet ds = new DataSet();
            adp.Fill(ds);
            // DataTable dt = new DataTable();
            //adp.Fill(dt);

            gv_attendance.DataSource = null;
            gv_attendance.DataBind();
            gv_fullmonthot.DataSource = null;
            gv_fullmonthot.DataBind();
            gv_attendance.DataSource = ds.Tables[0];
            //gv_attendance.DataSource = dt;
            gv_attendance.DataBind();

            // if (dt.Rows.Count > 0)
            if (ds.Tables[0].Rows.Count > 0)
            {
                loadheaders(int.Parse(hidden_month.Value), int.Parse(hidden_year.Value), int.Parse(date_common));
            }
            return true;
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con1.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
        }


    }
    private void update_label(int month, int year, int date_common)
    {
        hidtab.Value = "1";
        if (month.Equals(0) && year.Equals(0))
        {
            d.con.Open();
            try
            {
                MySqlCommand cmd = new MySqlCommand("SELECT MONTH(now()), YEAR(now())", d.con);
                MySqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    if (date_common == 1)
                    {
                        lbl_month_year.Text = getmonth(dr.GetValue(0).ToString()) + " " + dr.GetValue(1).ToString();
                    }
                    else
                    {
                        lbl_month_year.Text = getmonth((int.Parse(dr.GetValue(0).ToString()) - 1).ToString()) + " " + dr.GetValue(1).ToString() + " - " + getmonth(dr.GetValue(0).ToString()) + " " + dr.GetValue(1).ToString();
                    }
                    hidden_month.Value = (dr.GetValue(0).ToString().Length == 2 ? dr.GetValue(0).ToString() : "0" + dr.GetValue(0).ToString());
                    hidden_year.Value = dr.GetValue(1).ToString();
                }
                dr.Close();
                cmd.Dispose();
                d.con.Close();
            }
            catch (Exception ex) { throw ex; }
            finally { d.con.Close(); }
        }
        else
        {
            if (date_common == 1)
            {
                lbl_month_year.Text = getmonth(month.ToString()) + " " + year;
            }
            else
            {
                lbl_month_year.Text = getmonth((month - 1).ToString()) + " " + ((month - 1) == 0 ? year - 1 : year) + " - " + getmonth(month.ToString()) + " " + year;
            }
            hidden_month.Value = (month.ToString().Length == 2 ? month.ToString() : "0" + month.ToString());
            hidden_year.Value = year.ToString();

        }

        //Session["YEAR_MONTH"] = lbl_month_year.Text;
    }
    private string getmonth(string month)
    {
        if (month == "0")
        {
            month = "12";
        }

        if (month == "1")
        {
            return "JAN";
        }
        else if (month == "2")
        { return "FEB"; }
        else if (month == "3")
        { return "MAR"; }
        else if (month == "4")
        { return "APR"; }
        else if (month == "5")
        { return "MAY"; }
        else if (month == "6")
        { return "JUN"; }
        else if (month == "7")
        { return "JUL"; }
        else if (month == "8")
        { return "AUG"; }
        else if (month == "9")
        { return "SEP"; }
        else if (month == "10")
        { return "OCT"; }
        else if (month == "11")
        { return "NOV"; }
        else if (month == "12")
        { return "DEC"; }
        return "";

    }
    private void loadheaders(int month, int year, int datecommon)
    {
        hidtab.Value = "1";
        if (datecommon == 1)
        {
            DateTime dt = new DateTime(year, month, 1);
            gv_attendance.HeaderRow.Cells[41].Text = "1 " + dt.AddDays(0).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[42].Text = "2 " + dt.AddDays(1).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[43].Text = "3 " + dt.AddDays(2).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[44].Text = "4 " + dt.AddDays(3).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[45].Text = "5 " + dt.AddDays(4).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[46].Text = "6 " + dt.AddDays(5).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[47].Text = "7 " + dt.AddDays(6).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[48].Text = "8 " + dt.AddDays(7).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[49].Text = "9 " + dt.AddDays(8).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[50].Text = "10 " + dt.AddDays(9).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[51].Text = "11 " + dt.AddDays(10).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[52].Text = "12 " + dt.AddDays(11).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[53].Text = "13 " + dt.AddDays(12).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[54].Text = "14 " + dt.AddDays(13).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[55].Text = "15 " + dt.AddDays(14).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[56].Text = "16 " + dt.AddDays(15).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[57].Text = "17 " + dt.AddDays(16).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[58].Text = "18 " + dt.AddDays(17).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[59].Text = "19 " + dt.AddDays(18).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[60].Text = "20 " + dt.AddDays(19).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[61].Text = "21 " + dt.AddDays(20).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[62].Text = "22 " + dt.AddDays(21).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[63].Text = "23 " + dt.AddDays(22).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[64].Text = "24 " + dt.AddDays(23).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[65].Text = "25 " + dt.AddDays(24).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[66].Text = "26 " + dt.AddDays(25).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[67].Text = "27 " + dt.AddDays(26).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[68].Text = "28 " + dt.AddDays(27).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[69].Text = "29 " + dt.AddDays(28).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[70].Text = "30 " + dt.AddDays(29).DayOfWeek.ToString().Substring(0, 3).ToUpper();
            gv_attendance.HeaderRow.Cells[71].Text = "31 " + dt.AddDays(30).DayOfWeek.ToString().Substring(0, 3).ToUpper();
        }
        else
        {
            int month1 = 0, year1 = 0, j = 41, k = datecommon;
            month1 = month;
            year1 = year;
            --month1;
            if (month1 == 0) { month1 = 12; year1 = year1 - 1; }
            int daysinmonth = DateTime.DaysInMonth(year1, month1);
            DateTime dt = new DateTime(year1, month1, 1);
            for (int i = 0; daysinmonth >= (i + datecommon); i++)
            {
                gv_attendance.HeaderRow.Cells[j++].Text = (k) + " " + dt.AddDays(k - 1).DayOfWeek.ToString().Substring(0, 3).ToUpper();
                k = k + 1;
            }
            k = 1;
            dt = new DateTime(year, month, 1);
            for (int i = 1; (datecommon) > i; i++)
            {
                gv_attendance.HeaderRow.Cells[j++].Text = k + " " + dt.AddDays(k - 1).DayOfWeek.ToString().Substring(0, 3).ToUpper();
                k = k + 1;
            }
        }
    }
    protected void LinkButton2_Click(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        string function = where_function();
        if (hidden_month.Value.Equals("1"))
        {
            gridcalender_update(12, (int.Parse(hidden_year.Value) - 1), 0, function);
            //hidden_month.Value = "12"; hidden_year.Value = (int.Parse(hidden_year.Value) - 1).ToString();
        }
        else
        {
            gridcalender_update((int.Parse(hidden_month.Value) - 1), int.Parse(hidden_year.Value), 0, function);
            // hidden_month.Value = (int.Parse(hidden_month.Value) - 1).ToString(); 
        }
    }
    protected void LinkButton3_Click(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        string function = where_function();
        if (hidden_month.Value.Equals("12"))
        {
            gridcalender_update(1, (int.Parse(hidden_year.Value) + 1), 0, function);
            // hidden_month.Value = "1"; hidden_year.Value = (int.Parse(hidden_year.Value) + 1).ToString();
        }
        else
        {
            gridcalender_update((int.Parse(hidden_month.Value) + 1), int.Parse(hidden_year.Value), 0, function);
            //hidden_month.Value = (int.Parse(hidden_month.Value) - 1).ToString();
        }
    }
    protected void gv_attendance_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_attendance.UseAccessibleHeader = false;
            gv_attendance.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }//vinod dont apply catch

    }
    protected void shiftcalendar_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        hidtab.Value = "1";
        string unit_code = "";


        unit_code = "'" + ddl_branch_name.SelectedValue + "'";


        string ot_applicable = d.getsinglestring("Select ot_applicable from pay_client_master where client_code = '" + Session["CLIENT_CODE"].ToString() + "' and comp_code = '" + Session["comp_code"].ToString() + "'");

        //string start_date_common = d1.getsinglestring("SELECT IFNULL((SELECT start_date_common FROM pay_billing_master_history INNER JOIN pay_unit_master ON pay_billing_master_history.billing_unit_code = pay_unit_master.unit_code AND pay_billing_master_history.comp_code = pay_unit_master.comp_code WHERE pay_unit_master.client_code = '" + ddl_client.SelectedValue + "' AND pay_unit_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND unit_code IN( " + unit_code + ") AND month = '" + hidden_month.Value + "' AND year = '" + hidden_year.Value + "' limit 1),(SELECT start_date_common  FROM pay_billing_master  INNER JOIN  pay_unit_master  ON  pay_billing_master.billing_unit_code  =  pay_unit_master.unit_code  AND  pay_billing_master.comp_code  =  pay_unit_master.comp_code  WHERE pay_unit_master.client_code  = '" + ddl_client.SelectedValue + "' AND  pay_unit_master.comp_code  = '" + Session["COMP_CODE"].ToString() + "' AND  unit_code  IN( " + unit_code + ") limit 1))");
        string start_date_common = d1.getsinglestring("SELECT IFNULL((SELECT start_date_common FROM pay_unit_master INNER JOIN pay_billing_master_history ON  pay_unit_master.unit_code = pay_billing_master_history.billing_unit_code AND  pay_unit_master.comp_code = pay_billing_master_history.comp_code  WHERE pay_unit_master.client_code = '" + Session["CLIENT_CODE"].ToString() + "' AND pay_unit_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND unit_code IN( " + unit_code + ") AND month = '" + hidden_month.Value + "' AND year = '" + hidden_year.Value + "' limit 1),(SELECT start_date_common  FROM pay_unit_master  INNER JOIN  pay_billing_master  ON   pay_unit_master.unit_code = pay_billing_master.billing_unit_code    AND    pay_unit_master.comp_code = pay_billing_master.comp_code   WHERE pay_unit_master.client_code  = '" + Session["CLIENT_CODE"].ToString() + "' AND  pay_unit_master.comp_code  = '" + Session["COMP_CODE"].ToString() + "' AND  unit_code  IN( " + unit_code + ") limit 1))");
        //string end_date = get_end_date();

        //vikas add 07/05/2019

        string tempflag = d.getsinglestring("select  android_att_flag from pay_unit_master where comp_code='" + Session["COMP_CODE"].ToString() + "' and unit_code='" + ddl_branch_name.SelectedValue + "' and client_code='" + Session["CLIENT_CODE"].ToString() + "'");
        string ot_type = d.getsinglestring("select  billing_ot from pay_client_master where comp_code='" + Session["COMP_CODE"].ToString() + "'  and client_code='" + Session["CLIENT_CODE"].ToString() + "'");


        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (ot_type != "Without OT")
            {
                if (ot_applicable == "2")
                {
                    TextBox ot_text1 = (TextBox)e.Row.FindControl("txt_ot_hours") as TextBox;
                    // ot_text1.Visible = false; //rahul changes
                    ot_text1.Visible = true;
                }
                else if (ot_applicable == "3")
                {
                    if (tempflag == "yes")
                    {
                        TextBox ot_text1 = (TextBox)e.Row.FindControl("txt_ot_hours") as TextBox;
                        //ot_text1.Visible = false; //rahul changes
                        ot_text1.Visible = true;
                    }
                    else
                    {
                        int i = 31;
                        for (i = 1; i <= 31; i++)
                        {
                            var txtname = "txt_ot_" + i.ToString();
                            TextBox ot_text = (TextBox)e.Row.FindControl(txtname) as TextBox;
                            ot_text.Visible = false;
                        }
                        TextBox ot_text1 = (TextBox)e.Row.FindControl("txt_ot_hours") as TextBox;
                        ot_text1.Visible = true;
                    }


                }
                else
                {
                    int i = 31;
                    for (i = 1; i <= 31; i++)
                    {
                        var txtname = "txt_ot_" + i.ToString();
                        TextBox ot_text = (TextBox)e.Row.FindControl(txtname) as TextBox;
                        ot_text.Visible = false;
                    }
                    TextBox ot_text1 = (TextBox)e.Row.FindControl("txt_ot_hours") as TextBox;
                    //ot_text1.Visible = false;//rahul changes
                    ot_text1.Visible = true;
                }
            }
            else if (ot_type == "Without OT")
            {
                TextBox ot_text1 = (TextBox)e.Row.FindControl("txt_ot_hours") as TextBox;
                // ot_text1.Visible = false; //rahul changes
                ot_text1.Visible = false;
            }

            DataRowView drv = e.Row.DataItem as DataRowView;
            DropDownList ddlCategories1 = e.Row.FindControl("DropDownList1") as DropDownList;
            DropDownList ddlCategories2 = e.Row.FindControl("DropDownList2") as DropDownList;
            DropDownList ddlCategories3 = e.Row.FindControl("DropDownList3") as DropDownList;
            DropDownList ddlCategories4 = e.Row.FindControl("DropDownList4") as DropDownList;
            DropDownList ddlCategories5 = e.Row.FindControl("DropDownList5") as DropDownList;
            DropDownList ddlCategories6 = e.Row.FindControl("DropDownList6") as DropDownList;
            DropDownList ddlCategories7 = e.Row.FindControl("DropDownList7") as DropDownList;
            DropDownList ddlCategories8 = e.Row.FindControl("DropDownList8") as DropDownList;
            DropDownList ddlCategories9 = e.Row.FindControl("DropDownList9") as DropDownList;
            DropDownList ddlCategories10 = e.Row.FindControl("DropDownList10") as DropDownList;
            DropDownList ddlCategories11 = e.Row.FindControl("DropDownList11") as DropDownList;
            DropDownList ddlCategories12 = e.Row.FindControl("DropDownList12") as DropDownList;
            DropDownList ddlCategories13 = e.Row.FindControl("DropDownList13") as DropDownList;
            DropDownList ddlCategories14 = e.Row.FindControl("DropDownList14") as DropDownList;
            DropDownList ddlCategories15 = e.Row.FindControl("DropDownList15") as DropDownList;
            DropDownList ddlCategories16 = e.Row.FindControl("DropDownList16") as DropDownList;
            DropDownList ddlCategories17 = e.Row.FindControl("DropDownList17") as DropDownList;
            DropDownList ddlCategories18 = e.Row.FindControl("DropDownList18") as DropDownList;
            DropDownList ddlCategories19 = e.Row.FindControl("DropDownList19") as DropDownList;
            DropDownList ddlCategories20 = e.Row.FindControl("DropDownList20") as DropDownList;
            DropDownList ddlCategories21 = e.Row.FindControl("DropDownList21") as DropDownList;
            DropDownList ddlCategories22 = e.Row.FindControl("DropDownList22") as DropDownList;
            DropDownList ddlCategories23 = e.Row.FindControl("DropDownList23") as DropDownList;
            DropDownList ddlCategories24 = e.Row.FindControl("DropDownList24") as DropDownList;
            DropDownList ddlCategories25 = e.Row.FindControl("DropDownList25") as DropDownList;
            DropDownList ddlCategories26 = e.Row.FindControl("DropDownList26") as DropDownList;
            DropDownList ddlCategories27 = e.Row.FindControl("DropDownList27") as DropDownList;
            DropDownList ddlCategories28 = e.Row.FindControl("DropDownList28") as DropDownList;
            DropDownList ddlCategories29 = e.Row.FindControl("DropDownList29") as DropDownList;
            DropDownList ddlCategories30 = e.Row.FindControl("DropDownList30") as DropDownList;
            DropDownList ddlCategories31 = e.Row.FindControl("DropDownList31") as DropDownList;

            //ddlCategories1.Items.Insert(0, new ListItem("Select Shift", "0"));
            //string ddlCategories = "", finalddl = "";
            //hidden_month.Value = txttodate.Text.Substring(0, 2);
            //hidden_year.Value = txttodate.Text.Substring(3);
            //if (start_date_common != "" && start_date_common != "1")
            //{
            //    for (int i = (int.Parse(end_date) + 1); (int.Parse(end_date)) <= i && i <= CountDay(int.Parse(hidden_month.Value),int.Parse(hidden_year.Value),2); i++)
            //    {
            //        string cntrlname = "DropDownList" + i.ToString();
            //        DropDownList txt_day1 = (DropDownList)e.Row.FindControl(cntrlname);
            //        txt_day1.Attributes["disabled"] = "disabled";

            //        cntrlname = "OT_DropDownList" + i.ToString();
            //        txt_day1 = (DropDownList)e.Row.FindControl(cntrlname);
            //        txt_day1.Attributes["disabled"] = "disabled";

            //    }

            //}

            if (ddlCategories1 != null)
            {
                ddlCategories1.SelectedValue = drv["DAY01"].ToString();
                //ddlCategories1.Enabled = false;
            }
            else { ddlCategories1.SelectedValue = "0"; }
            fill_cell(e, ddlCategories1, 41);
            if (ddlCategories2 != null)
            {
                ddlCategories2.SelectedValue = drv["DAY02"].ToString();
            }
            else { ddlCategories2.SelectedValue = "0"; } fill_cell(e, ddlCategories2, 42);
            if (ddlCategories3 != null)
            {
                ddlCategories3.SelectedValue = drv["DAY03"].ToString();
            }
            else { ddlCategories3.SelectedValue = "0"; } fill_cell(e, ddlCategories3, 43);
            if (ddlCategories4 != null)
            {
                ddlCategories4.SelectedValue = drv["DAY04"].ToString();
            }
            else { ddlCategories4.SelectedValue = "0"; } fill_cell(e, ddlCategories4, 44);
            if (ddlCategories5 != null)
            {
                ddlCategories5.SelectedValue = drv["DAY05"].ToString();
            }
            else { ddlCategories5.SelectedValue = "0"; } fill_cell(e, ddlCategories5, 45);
            if (ddlCategories6 != null)
            {
                ddlCategories6.SelectedValue = drv["DAY06"].ToString();
            }
            else { ddlCategories6.SelectedValue = "0"; } fill_cell(e, ddlCategories6, 46);
            if (ddlCategories7 != null)
            {
                ddlCategories7.SelectedValue = drv["DAY07"].ToString();
            }
            else { ddlCategories7.SelectedValue = "0"; } fill_cell(e, ddlCategories7, 47);
            if (ddlCategories8 != null)
            {
                ddlCategories8.SelectedValue = drv["DAY08"].ToString();
            }
            else { ddlCategories8.SelectedValue = "0"; } fill_cell(e, ddlCategories8, 48);
            if (ddlCategories9 != null)
            {
                ddlCategories9.SelectedValue = drv["DAY09"].ToString();
            }
            else { ddlCategories9.SelectedValue = "0"; } fill_cell(e, ddlCategories9, 49);
            if (ddlCategories10 != null)
            {
                ddlCategories10.SelectedValue = drv["DAY10"].ToString();
            }
            else { ddlCategories10.SelectedValue = "0"; } fill_cell(e, ddlCategories10, 50);
            if (ddlCategories11 != null)
            {
                ddlCategories11.SelectedValue = drv["DAY11"].ToString();
            }
            else { ddlCategories11.SelectedValue = "0"; } fill_cell(e, ddlCategories11, 51);
            if (ddlCategories2 != null)
            {
                ddlCategories12.SelectedValue = drv["DAY12"].ToString();
            }
            else { ddlCategories12.SelectedValue = "0"; } fill_cell(e, ddlCategories12, 52);
            if (ddlCategories13 != null)
            {
                ddlCategories13.SelectedValue = drv["DAY13"].ToString();
            }
            else { ddlCategories13.SelectedValue = "0"; } fill_cell(e, ddlCategories13, 53);
            if (ddlCategories14 != null)
            {
                ddlCategories14.SelectedValue = drv["DAY14"].ToString();
            }
            else { ddlCategories14.SelectedValue = "0"; } fill_cell(e, ddlCategories14, 54);
            if (ddlCategories15 != null)
            {
                ddlCategories15.SelectedValue = drv["DAY15"].ToString();
            }
            else { ddlCategories15.SelectedValue = "0"; } fill_cell(e, ddlCategories15, 55);
            if (ddlCategories16 != null)
            {
                ddlCategories16.SelectedValue = drv["DAY16"].ToString();
            }
            else { ddlCategories16.SelectedValue = "0"; } fill_cell(e, ddlCategories16, 56);
            if (ddlCategories17 != null)
            {
                ddlCategories17.SelectedValue = drv["DAY17"].ToString();
            }
            else { ddlCategories17.SelectedValue = "0"; } fill_cell(e, ddlCategories17, 57);
            if (ddlCategories18 != null)
            {
                ddlCategories18.SelectedValue = drv["DAY18"].ToString();
            }
            else { ddlCategories18.SelectedValue = "0"; } fill_cell(e, ddlCategories18, 58);
            if (ddlCategories19 != null)
            {
                ddlCategories19.SelectedValue = drv["DAY19"].ToString();
            }
            else { ddlCategories19.SelectedValue = "0"; } fill_cell(e, ddlCategories19, 59);
            if (ddlCategories20 != null)
            {
                ddlCategories20.SelectedValue = drv["DAY20"].ToString();
            }
            else { ddlCategories20.SelectedValue = "0"; } fill_cell(e, ddlCategories20, 60);
            if (ddlCategories21 != null)
            {
                ddlCategories21.SelectedValue = drv["DAY21"].ToString();
            }
            else { ddlCategories21.SelectedValue = "0"; } fill_cell(e, ddlCategories21, 61);
            if (ddlCategories22 != null)
            {
                ddlCategories22.SelectedValue = drv["DAY22"].ToString();
            }
            else { ddlCategories22.SelectedValue = "0"; } fill_cell(e, ddlCategories22, 62);
            if (ddlCategories23 != null)
            {
                ddlCategories23.SelectedValue = drv["DAY23"].ToString();
            }
            else { ddlCategories23.SelectedValue = "0"; } fill_cell(e, ddlCategories23, 63);
            if (ddlCategories24 != null)
            {
                ddlCategories24.SelectedValue = drv["DAY24"].ToString();
            }
            else { ddlCategories24.SelectedValue = "0"; } fill_cell(e, ddlCategories24, 64);
            if (ddlCategories25 != null)
            {
                ddlCategories25.SelectedValue = drv["DAY25"].ToString();
            }
            else { ddlCategories25.SelectedValue = "0"; } fill_cell(e, ddlCategories25, 65);
            if (ddlCategories26 != null)
            {
                ddlCategories26.SelectedValue = drv["DAY26"].ToString();
            }
            else { ddlCategories26.SelectedValue = "0"; } fill_cell(e, ddlCategories26, 66);
            if (ddlCategories27 != null)
            {
                ddlCategories27.SelectedValue = drv["DAY27"].ToString();
            }
            else { ddlCategories27.SelectedValue = "0"; } fill_cell(e, ddlCategories27, 67);
            if (ddlCategories28 != null)
            {
                ddlCategories28.SelectedValue = drv["DAY28"].ToString();
            }
            else { ddlCategories28.SelectedValue = "0"; } fill_cell(e, ddlCategories28, 68);
            if (ddlCategories29 != null)
            {
                ddlCategories29.SelectedValue = drv["DAY29"].ToString();
            }
            else { ddlCategories29.SelectedValue = "0"; } fill_cell(e, ddlCategories29, 69);
            if (ddlCategories30 != null)
            {
                ddlCategories30.SelectedValue = drv["DAY30"].ToString();
            }
            else { ddlCategories30.SelectedValue = "0"; } fill_cell(e, ddlCategories30, 70);
            if (ddlCategories31 != null)
            {
                ddlCategories31.SelectedValue = drv["DAY31"].ToString();
            }
            else { ddlCategories31.SelectedValue = "0"; } fill_cell(e, ddlCategories31, 71);

            //string temp = d1.getsinglestring("select OT from pay_client_master where client_code = '" + ddl_client.SelectedValue + "'");
            //if (temp == "0")
            //{
            //    TextBox txtothours = e.Row.FindControl("txt_ot_hours") as TextBox;
            //    txtothours.ReadOnly = true;
            //}
            //else
            //{
            //    TextBox txtothours = e.Row.FindControl("txt_ot_hours") as TextBox;
            //    txtothours.ReadOnly = false;
            //}
            //vikas 
            TextBox text1 = e.Row.FindControl("txt_ot_1") as TextBox;
            TextBox text2 = e.Row.FindControl("txt_ot_2") as TextBox;
            TextBox text3 = e.Row.FindControl("txt_ot_3") as TextBox;
            TextBox text4 = e.Row.FindControl("txt_ot_4") as TextBox;
            TextBox text5 = e.Row.FindControl("txt_ot_5") as TextBox;
            TextBox text6 = e.Row.FindControl("txt_ot_6") as TextBox;
            TextBox text7 = e.Row.FindControl("txt_ot_7") as TextBox;
            TextBox text8 = e.Row.FindControl("txt_ot_8") as TextBox;
            TextBox text9 = e.Row.FindControl("txt_ot_9") as TextBox;
            TextBox text10 = e.Row.FindControl("txt_ot_10") as TextBox;
            TextBox text11 = e.Row.FindControl("txt_ot_11") as TextBox;
            TextBox text12 = e.Row.FindControl("txt_ot_12") as TextBox;
            TextBox text13 = e.Row.FindControl("txt_ot_13") as TextBox;
            TextBox text14 = e.Row.FindControl("txt_ot_14") as TextBox;
            TextBox text15 = e.Row.FindControl("txt_ot_15") as TextBox;
            TextBox text16 = e.Row.FindControl("txt_ot_16") as TextBox;
            TextBox text17 = e.Row.FindControl("txt_ot_17") as TextBox;
            TextBox text18 = e.Row.FindControl("txt_ot_18") as TextBox;
            TextBox text19 = e.Row.FindControl("txt_ot_19") as TextBox;
            TextBox text20 = e.Row.FindControl("txt_ot_20") as TextBox;
            TextBox text21 = e.Row.FindControl("txt_ot_21") as TextBox;
            TextBox text22 = e.Row.FindControl("txt_ot_22") as TextBox;
            TextBox text23 = e.Row.FindControl("txt_ot_23") as TextBox;
            TextBox text24 = e.Row.FindControl("txt_ot_24") as TextBox;
            TextBox text25 = e.Row.FindControl("txt_ot_25") as TextBox;
            TextBox text26 = e.Row.FindControl("txt_ot_26") as TextBox;
            TextBox text27 = e.Row.FindControl("txt_ot_27") as TextBox;
            TextBox text28 = e.Row.FindControl("txt_ot_28") as TextBox;
            TextBox text29 = e.Row.FindControl("txt_ot_29") as TextBox;
            TextBox text30 = e.Row.FindControl("txt_ot_30") as TextBox;
            TextBox text31 = e.Row.FindControl("txt_ot_31") as TextBox;
            if (ot_applicable == "2")
            {
                if (text1 != null)
                {
                    //ot_ddlCategories1.Visible = false;
                    text1.Text = drv["OT_DAILY_DAY01"].ToString();
                }
                else { text1.Text = "0"; }
                if (text2 != null)
                {
                    //ot_ddlCategories1.Visible = false;
                    text2.Text = drv["OT_DAILY_DAY02"].ToString();
                }
                else { text2.Text = "0"; }
                if (text3 != null)
                {
                    //ot_ddlCategories1.Visible = false;
                    text3.Text = drv["OT_DAILY_DAY03"].ToString();
                }
                else { text3.Text = "0"; }

                if (text4 != null)
                {
                    //ot_ddlCategories1.Visible = false;
                    text4.Text = drv["OT_DAILY_DAY04"].ToString();
                }
                else { text4.Text = "0"; }
                if (text5 != null)
                {
                    text5.Text = drv["OT_DAILY_DAY05"].ToString();
                }
                else { text5.Text = "0"; }

                if (text6 != null)
                {
                    text6.Text = drv["OT_DAILY_DAY06"].ToString();
                }
                else { text6.Text = "0"; }
                if (text7 != null)
                {
                    text7.Text = drv["OT_DAILY_DAY07"].ToString();
                }
                else { text7.Text = "0"; }
                if (text8 != null)
                {
                    text8.Text = drv["OT_DAILY_DAY08"].ToString();
                }
                else { text8.Text = "0"; }
                if (text9 != null)
                {
                    text9.Text = drv["OT_DAILY_DAY09"].ToString();
                }
                else { text9.Text = "0"; }
                if (text10 != null)
                {
                    text10.Text = drv["OT_DAILY_DAY10"].ToString();
                }
                else { text10.Text = "0"; }
                if (text11 != null)
                {
                    text11.Text = drv["OT_DAILY_DAY11"].ToString();
                }
                else { text11.Text = "0"; }
                if (text12 != null)
                {
                    text12.Text = drv["OT_DAILY_DAY12"].ToString();
                }
                else { text12.Text = "0"; }
                if (text13 != null)
                {
                    text13.Text = drv["OT_DAILY_DAY13"].ToString();
                }
                else { text13.Text = "0"; }
                if (text14 != null)
                {
                    text14.Text = drv["OT_DAILY_DAY14"].ToString();
                }
                else { text14.Text = "0"; }
                if (text15 != null)
                {
                    text15.Text = drv["OT_DAILY_DAY15"].ToString();
                }
                else { text15.Text = "0"; }
                if (text16 != null)
                {
                    text16.Text = drv["OT_DAILY_DAY16"].ToString();
                }
                else { text16.Text = "0"; }
                if (text17 != null)
                {
                    text17.Text = drv["OT_DAILY_DAY17"].ToString();
                }
                else { text17.Text = "0"; }
                if (text18 != null)
                {
                    text18.Text = drv["OT_DAILY_DAY18"].ToString();
                }
                else { text18.Text = "0"; }
                if (text19 != null)
                {
                    text19.Text = drv["OT_DAILY_DAY19"].ToString();
                }
                else { text19.Text = "0"; }
                if (text20 != null)
                {
                    text20.Text = drv["OT_DAILY_DAY20"].ToString();
                }
                else { text20.Text = "0"; }
                if (text21 != null)
                {
                    text21.Text = drv["OT_DAILY_DAY21"].ToString();
                }
                else { text21.Text = "0"; }
                if (text22 != null)
                {
                    text22.Text = drv["OT_DAILY_DAY22"].ToString();
                }
                else { text22.Text = "0"; }
                if (text23 != null)
                {
                    text23.Text = drv["OT_DAILY_DAY23"].ToString();
                }
                else { text23.Text = "0"; }
                if (text24 != null)
                {
                    text24.Text = drv["OT_DAILY_DAY24"].ToString();
                }
                else { text24.Text = "0"; }
                if (text25 != null)
                {
                    text25.Text = drv["OT_DAILY_DAY25"].ToString();
                }
                else { text25.Text = "0"; }
                if (text26 != null)
                {
                    text26.Text = drv["OT_DAILY_DAY26"].ToString();
                }
                else { text26.Text = "0"; }
                if (text27 != null)
                {
                    text27.Text = drv["OT_DAILY_DAY27"].ToString();
                }
                else { text27.Text = "0"; }
                if (text28 != null)
                {
                    text28.Text = drv["OT_DAILY_DAY28"].ToString();
                }
                else { text28.Text = "0"; }
                if (text29 != null)
                {
                    text29.Text = drv["OT_DAILY_DAY29"].ToString();
                }
                else { text29.Text = "0"; }
                if (text30 != null)
                {
                    text30.Text = drv["OT_DAILY_DAY30"].ToString();
                }
                else { text30.Text = "0"; }
                if (text31 != null)
                {
                    text31.Text = drv["OT_DAILY_DAY31"].ToString();
                }
                else { text31.Text = "0"; }
            }

            //vikas end 

            DropDownList ot_ddlCategories1 = e.Row.FindControl("OT_DropDownList1") as DropDownList;
            DropDownList ot_ddlCategories2 = e.Row.FindControl("OT_DropDownList2") as DropDownList;
            DropDownList ot_ddlCategories3 = e.Row.FindControl("OT_DropDownList3") as DropDownList;
            DropDownList ot_ddlCategories4 = e.Row.FindControl("OT_DropDownList4") as DropDownList;
            DropDownList ot_ddlCategories5 = e.Row.FindControl("OT_DropDownList5") as DropDownList;
            DropDownList ot_ddlCategories6 = e.Row.FindControl("OT_DropDownList6") as DropDownList;
            DropDownList ot_ddlCategories7 = e.Row.FindControl("OT_DropDownList7") as DropDownList;
            DropDownList ot_ddlCategories8 = e.Row.FindControl("OT_DropDownList8") as DropDownList;
            DropDownList ot_ddlCategories9 = e.Row.FindControl("OT_DropDownList9") as DropDownList;
            DropDownList ot_ddlCategories10 = e.Row.FindControl("OT_DropDownList10") as DropDownList;
            DropDownList ot_ddlCategories11 = e.Row.FindControl("OT_DropDownList11") as DropDownList;
            DropDownList ot_ddlCategories12 = e.Row.FindControl("OT_DropDownList12") as DropDownList;
            DropDownList ot_ddlCategories13 = e.Row.FindControl("OT_DropDownList13") as DropDownList;
            DropDownList ot_ddlCategories14 = e.Row.FindControl("OT_DropDownList14") as DropDownList;
            DropDownList ot_ddlCategories15 = e.Row.FindControl("OT_DropDownList15") as DropDownList;
            DropDownList ot_ddlCategories16 = e.Row.FindControl("OT_DropDownList16") as DropDownList;
            DropDownList ot_ddlCategories17 = e.Row.FindControl("OT_DropDownList17") as DropDownList;
            DropDownList ot_ddlCategories18 = e.Row.FindControl("OT_DropDownList18") as DropDownList;
            DropDownList ot_ddlCategories19 = e.Row.FindControl("OT_DropDownList19") as DropDownList;
            DropDownList ot_ddlCategories20 = e.Row.FindControl("OT_DropDownList20") as DropDownList;
            DropDownList ot_ddlCategories21 = e.Row.FindControl("OT_DropDownList21") as DropDownList;
            DropDownList ot_ddlCategories22 = e.Row.FindControl("OT_DropDownList22") as DropDownList;
            DropDownList ot_ddlCategories23 = e.Row.FindControl("OT_DropDownList23") as DropDownList;
            DropDownList ot_ddlCategories24 = e.Row.FindControl("OT_DropDownList24") as DropDownList;
            DropDownList ot_ddlCategories25 = e.Row.FindControl("OT_DropDownList25") as DropDownList;
            DropDownList ot_ddlCategories26 = e.Row.FindControl("OT_DropDownList26") as DropDownList;
            DropDownList ot_ddlCategories27 = e.Row.FindControl("OT_DropDownList27") as DropDownList;
            DropDownList ot_ddlCategories28 = e.Row.FindControl("OT_DropDownList28") as DropDownList;
            DropDownList ot_ddlCategories29 = e.Row.FindControl("OT_DropDownList29") as DropDownList;
            DropDownList ot_ddlCategories30 = e.Row.FindControl("OT_DropDownList30") as DropDownList;
            DropDownList ot_ddlCategories31 = e.Row.FindControl("OT_DropDownList31") as DropDownList;
            if (ot_applicable == "1")
            {
                if (ot_ddlCategories1 != null)
                {
                    //ot_ddlCategories1.Visible = false;
                    ot_ddlCategories1.SelectedValue = drv["OT_DAY01"].ToString();
                }
                else { ot_ddlCategories1.SelectedValue = "0"; }

                if (ot_ddlCategories2 != null)
                {
                    ot_ddlCategories2.SelectedValue = drv["OT_DAY02"].ToString();
                }
                else { ot_ddlCategories2.SelectedValue = "0"; }

                if (ot_ddlCategories3 != null)
                {
                    ot_ddlCategories3.SelectedValue = drv["OT_DAY03"].ToString();
                }
                else { ot_ddlCategories3.SelectedValue = "0"; }

                if (ot_ddlCategories4 != null)
                {
                    ot_ddlCategories4.SelectedValue = drv["OT_DAY04"].ToString();
                }
                else { ot_ddlCategories4.SelectedValue = "0"; }
                if (ot_ddlCategories5 != null)
                {
                    ot_ddlCategories5.SelectedValue = drv["OT_DAY05"].ToString();
                }
                else { ot_ddlCategories5.SelectedValue = "0"; }
                if (ot_ddlCategories6 != null)
                {
                    ot_ddlCategories6.SelectedValue = drv["OT_DAY06"].ToString();
                }
                else { ot_ddlCategories6.SelectedValue = "0"; }
                if (ot_ddlCategories7 != null)
                {
                    ot_ddlCategories7.SelectedValue = drv["OT_DAY07"].ToString();
                }
                else { ot_ddlCategories7.SelectedValue = "0"; }
                if (ot_ddlCategories8 != null)
                {
                    ot_ddlCategories8.SelectedValue = drv["OT_DAY08"].ToString();
                }
                else { ot_ddlCategories8.SelectedValue = "0"; }
                if (ot_ddlCategories9 != null)
                {
                    ot_ddlCategories9.SelectedValue = drv["OT_DAY09"].ToString();
                }
                else { ot_ddlCategories9.SelectedValue = "0"; }

                if (ot_ddlCategories10 != null)
                {
                    ot_ddlCategories10.SelectedValue = drv["OT_DAY10"].ToString();
                }
                else { ot_ddlCategories10.SelectedValue = "0"; }

                if (ot_ddlCategories11 != null)
                {
                    ot_ddlCategories11.SelectedValue = drv["OT_DAY11"].ToString();
                }
                else { ot_ddlCategories11.SelectedValue = "0"; }

                if (ot_ddlCategories2 != null)
                {
                    ot_ddlCategories12.SelectedValue = drv["OT_DAY12"].ToString();
                }
                else { ot_ddlCategories12.SelectedValue = "0"; }

                if (ot_ddlCategories13 != null)
                {
                    ot_ddlCategories13.SelectedValue = drv["OT_DAY13"].ToString();
                }
                else { ot_ddlCategories13.SelectedValue = "0"; }
                if (ot_ddlCategories14 != null)
                {
                    ot_ddlCategories14.SelectedValue = drv["OT_DAY14"].ToString();
                }
                else { ot_ddlCategories14.SelectedValue = "0"; }
                if (ot_ddlCategories15 != null)
                {
                    ot_ddlCategories15.SelectedValue = drv["OT_DAY15"].ToString();
                }
                else { ot_ddlCategories15.SelectedValue = "0"; }
                if (ot_ddlCategories16 != null)
                {
                    ot_ddlCategories16.SelectedValue = drv["OT_DAY16"].ToString();
                }
                else { ot_ddlCategories16.SelectedValue = "0"; }
                if (ot_ddlCategories17 != null)
                {
                    ot_ddlCategories17.SelectedValue = drv["OT_DAY17"].ToString();
                }
                else { ot_ddlCategories17.SelectedValue = "0"; }

                if (ot_ddlCategories18 != null)
                {
                    ot_ddlCategories18.SelectedValue = drv["OT_DAY18"].ToString();
                }
                else { ot_ddlCategories18.SelectedValue = "0"; }

                if (ot_ddlCategories19 != null)
                {
                    ot_ddlCategories19.SelectedValue = drv["OT_DAY19"].ToString();
                }
                else { ot_ddlCategories19.SelectedValue = "0"; }
                if (ot_ddlCategories20 != null)
                {
                    ot_ddlCategories20.SelectedValue = drv["OT_DAY20"].ToString();
                }
                else { ot_ddlCategories20.SelectedValue = "0"; }

                if (ot_ddlCategories21 != null)
                {
                    ot_ddlCategories21.SelectedValue = drv["OT_DAY21"].ToString();
                }
                else { ot_ddlCategories21.SelectedValue = "0"; }

                if (ot_ddlCategories22 != null)
                {
                    ot_ddlCategories22.SelectedValue = drv["OT_DAY22"].ToString();
                }
                else { ot_ddlCategories22.SelectedValue = "0"; }

                if (ot_ddlCategories23 != null)
                {
                    ot_ddlCategories23.SelectedValue = drv["OT_DAY23"].ToString();
                }
                else { ot_ddlCategories23.SelectedValue = "0"; }

                if (ot_ddlCategories24 != null)
                {
                    ot_ddlCategories24.SelectedValue = drv["OT_DAY24"].ToString();
                }
                else { ot_ddlCategories24.SelectedValue = "0"; }

                if (ot_ddlCategories25 != null)
                {
                    ot_ddlCategories25.SelectedValue = drv["OT_DAY25"].ToString();
                }
                else { ot_ddlCategories25.SelectedValue = "0"; }

                if (ot_ddlCategories26 != null)
                {
                    ot_ddlCategories26.SelectedValue = drv["OT_DAY26"].ToString();
                }
                else { ot_ddlCategories26.SelectedValue = "0"; }
                if (ot_ddlCategories27 != null)
                {
                    ot_ddlCategories27.SelectedValue = drv["OT_DAY27"].ToString();
                }
                else { ot_ddlCategories27.SelectedValue = "0"; }
                if (ot_ddlCategories28 != null)
                {
                    ot_ddlCategories28.SelectedValue = drv["OT_DAY28"].ToString();
                }
                else { ot_ddlCategories28.SelectedValue = "0"; }
                if (ot_ddlCategories29 != null)
                {
                    ot_ddlCategories29.SelectedValue = drv["OT_DAY29"].ToString();
                }
                else { ot_ddlCategories29.SelectedValue = "0"; }
                if (ot_ddlCategories30 != null)
                {
                    ot_ddlCategories30.SelectedValue = drv["OT_DAY30"].ToString();
                }
                else { ot_ddlCategories30.SelectedValue = "0"; }
                if (ot_ddlCategories31 != null)
                {
                    ot_ddlCategories31.SelectedValue = drv["OT_DAY31"].ToString();
                }
                else { ot_ddlCategories31.SelectedValue = "0"; }

            }
            else
            {
                ot_ddlCategories1.Visible = false;
                ot_ddlCategories2.Visible = false;
                ot_ddlCategories3.Visible = false;
                ot_ddlCategories4.Visible = false;
                ot_ddlCategories5.Visible = false;
                ot_ddlCategories6.Visible = false;
                ot_ddlCategories7.Visible = false;
                ot_ddlCategories8.Visible = false;
                ot_ddlCategories9.Visible = false;
                ot_ddlCategories10.Visible = false;
                ot_ddlCategories11.Visible = false;
                ot_ddlCategories12.Visible = false;
                ot_ddlCategories13.Visible = false;
                ot_ddlCategories14.Visible = false;
                ot_ddlCategories15.Visible = false;
                ot_ddlCategories16.Visible = false;
                ot_ddlCategories17.Visible = false;
                ot_ddlCategories18.Visible = false;
                ot_ddlCategories19.Visible = false;
                ot_ddlCategories20.Visible = false;
                ot_ddlCategories21.Visible = false;
                ot_ddlCategories22.Visible = false;
                ot_ddlCategories23.Visible = false;
                ot_ddlCategories24.Visible = false;
                ot_ddlCategories25.Visible = false;
                ot_ddlCategories26.Visible = false;
                ot_ddlCategories27.Visible = false;
                ot_ddlCategories28.Visible = false;
                ot_ddlCategories29.Visible = false;
                ot_ddlCategories30.Visible = false;
                ot_ddlCategories31.Visible = false;

            }
        }
        e.Row.Cells[1].Visible = false;
        e.Row.Cells[10].Visible = false;

        e.Row.Cells[11].Visible = false;
        e.Row.Cells[12].Visible = false;
        e.Row.Cells[13].Visible = false;
        e.Row.Cells[14].Visible = false;
        e.Row.Cells[15].Visible = false;
        e.Row.Cells[16].Visible = false;
        e.Row.Cells[17].Visible = false;
        e.Row.Cells[18].Visible = false;
        e.Row.Cells[19].Visible = false;
        e.Row.Cells[20].Visible = false;

        e.Row.Cells[21].Visible = false;
        e.Row.Cells[22].Visible = false;
        e.Row.Cells[23].Visible = false;
        e.Row.Cells[24].Visible = false;
        e.Row.Cells[25].Visible = false;
        e.Row.Cells[26].Visible = false;
        e.Row.Cells[27].Visible = false;
        e.Row.Cells[28].Visible = false;
        e.Row.Cells[29].Visible = false;
        e.Row.Cells[30].Visible = false;
        e.Row.Cells[31].Visible = false;
        e.Row.Cells[32].Visible = false;
        e.Row.Cells[33].Visible = false;
        e.Row.Cells[34].Visible = false;
        e.Row.Cells[35].Visible = false;
        e.Row.Cells[36].Visible = false;
        e.Row.Cells[37].Visible = false;
        e.Row.Cells[38].Visible = false;
        e.Row.Cells[39].Visible = false;
        e.Row.Cells[40].Visible = false;

        int days = 0;
        if (start_date_common == "1")
        {
            days = DateTime.DaysInMonth(int.Parse(hidden_year.Value), int.Parse(hidden_month.Value));
        }
        else
        {
            if ((int.Parse(hidden_month.Value) - 1) == 0)
            {
                days = DateTime.DaysInMonth(int.Parse(hidden_year.Value) - 1, 12);
            }
            else
            {
                days = DateTime.DaysInMonth(int.Parse(hidden_year.Value), int.Parse(hidden_month.Value) - 1);
            }
        }

        if (days == 30)
        {
            e.Row.Cells[71].Visible = false;
        }
        else if (days == 29)
        {
            e.Row.Cells[70].Visible = false;
            e.Row.Cells[71].Visible = false;
        }
        else if (days == 28)
        {
            e.Row.Cells[69].Visible = false;
            e.Row.Cells[70].Visible = false;
            e.Row.Cells[71].Visible = false;
        }


    }
    protected void btn_save_Click(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        Panel_2.Visible = true;
        string function = where_function();
        gv_attendace_load(function);
        gv_approve_attendace_load(function);

        string unit_code = "";


        unit_code = "'" + ddl_branch_name.SelectedValue + "'";



        if (d1.getsinglestring("select arrears_flag from pay_attendance_muster where comp_code = '" + Session["COMP_CODE"].ToString() + "' and MONTH = '" + hidden_month.Value + "' AND YEAR='" + hidden_year.Value + "' AND unit_code IN(" + unit_code + ")").Equals("1"))
        {

        }

        else
        {
            if (d1.getsinglestring("select rm_bm_approval_flag from pay_attendance_muster where comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code IN(" + unit_code + ") and month = '" + hidden_month.Value + "' and year = '" + hidden_year.Value + "'").Equals("2"))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Timesheet already approved, You cannot make changes !!')", true);
                return;
            }
        }
        string ot_applicable = d.getsinglestring("Select ot_applicable from pay_client_master where client_code = '" + Session["CLIENT_CODE"].ToString() + "' and comp_code = '" + Session["comp_code"].ToString() + "'");
        string tempflag = d.getsinglestring("select  android_att_flag from pay_unit_master where comp_code='" + Session["COMP_CODE"].ToString() + "' and unit_code='" + ddl_branch_name.SelectedValue + "' and client_code='" + Session["CLIENT_CODE"].ToString() + "'");

        //GridViewRow row = ((Control)sender).NamingContainer as GridViewRow;
        //if (checkcount() >= 50)
        //{
        int days = (CountDay(int.Parse(hidden_month.Value), int.Parse(hidden_year.Value), 2));
        int mnth1 = int.Parse(hidden_month.Value), year1 = int.Parse(hidden_year.Value);
        // string date_common = d1.getsinglestring("select start_date_common FROM pay_billing_master_history inner join pay_unit_master on pay_billing_master_history.billing_unit_code = pay_billing_master_history.billing_unit_code and pay_billing_master_history.comp_code = pay_unit_master.comp_code WHERE pay_unit_master.client_code ='" + ddl_client.SelectedValue + "' and pay_unit_master.comp_code='" + Session["COMP_CODE"].ToString() + "' limit 1");
        string date_common = d1.getsinglestring("SELECT IFNULL((SELECT start_date_common FROM pay_billing_master_history INNER JOIN pay_unit_master ON pay_billing_master_history.billing_unit_code = pay_unit_master.unit_code AND pay_billing_master_history.comp_code = pay_unit_master.comp_code WHERE pay_unit_master.client_code = '" + Session["CLIENT_CODE"].ToString() + "' AND pay_unit_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND unit_code IN(" + unit_code + ") AND month = '" + hidden_month.Value + "' AND year = '" + hidden_year.Value + "' limit 1),(SELECT start_date_common  FROM pay_billing_master  INNER JOIN  pay_unit_master  ON  pay_billing_master.billing_unit_code  =  pay_unit_master.unit_code  AND  pay_billing_master.comp_code  =  pay_unit_master.comp_code  WHERE pay_unit_master.client_code  = '" + Session["CLIENT_CODE"].ToString() + "' AND  pay_unit_master.comp_code  = '" + Session["COMP_CODE"].ToString() + "' AND  unit_code  IN(" + unit_code + ") limit 1))");

        if (date_common != "" && date_common != "1")
        {
            mnth1 = --mnth1;
            if (mnth1 == 0) { mnth1 = 12; year1 = --year1; }

        }
        else
        { date_common = "1"; }

        foreach (GridViewRow row in gv_attendance.Rows)
        {
            if (row != null)
            {
                DropDownList ddl1 = (DropDownList)row.FindControl("DropDownList1");
                DropDownList ddl2 = (DropDownList)row.FindControl("DropDownList2");
                DropDownList ddl3 = (DropDownList)row.FindControl("DropDownList3");
                DropDownList ddl4 = (DropDownList)row.FindControl("DropDownList4");
                DropDownList ddl5 = (DropDownList)row.FindControl("DropDownList5");
                DropDownList ddl6 = (DropDownList)row.FindControl("DropDownList6");
                DropDownList ddl7 = (DropDownList)row.FindControl("DropDownList7");
                DropDownList ddl8 = (DropDownList)row.FindControl("DropDownList8");
                DropDownList ddl9 = (DropDownList)row.FindControl("DropDownList9");
                DropDownList ddl10 = (DropDownList)row.FindControl("DropDownList10");
                DropDownList ddl11 = (DropDownList)row.FindControl("DropDownList11");
                DropDownList ddl12 = (DropDownList)row.FindControl("DropDownList12");
                DropDownList ddl13 = (DropDownList)row.FindControl("DropDownList13");
                DropDownList ddl14 = (DropDownList)row.FindControl("DropDownList14");
                DropDownList ddl15 = (DropDownList)row.FindControl("DropDownList15");
                DropDownList ddl16 = (DropDownList)row.FindControl("DropDownList16");
                DropDownList ddl17 = (DropDownList)row.FindControl("DropDownList17");
                DropDownList ddl18 = (DropDownList)row.FindControl("DropDownList18");
                DropDownList ddl19 = (DropDownList)row.FindControl("DropDownList19");
                DropDownList ddl20 = (DropDownList)row.FindControl("DropDownList20");
                DropDownList ddl21 = (DropDownList)row.FindControl("DropDownList21");
                DropDownList ddl22 = (DropDownList)row.FindControl("DropDownList22");
                DropDownList ddl23 = (DropDownList)row.FindControl("DropDownList23");
                DropDownList ddl24 = (DropDownList)row.FindControl("DropDownList24");
                DropDownList ddl25 = (DropDownList)row.FindControl("DropDownList25");
                DropDownList ddl26 = (DropDownList)row.FindControl("DropDownList26");
                DropDownList ddl27 = (DropDownList)row.FindControl("DropDownList27");
                DropDownList ddl28 = (DropDownList)row.FindControl("DropDownList28");
                DropDownList ddl29 = (DropDownList)row.FindControl("DropDownList29");
                DropDownList ddl30 = (DropDownList)row.FindControl("DropDownList30");
                DropDownList ddl31 = (DropDownList)row.FindControl("DropDownList31");
                TextBox txt_ot_hour = (TextBox)row.FindControl("txt_ot_hours");
                txt_ot_hour.Text = txt_ot_hour.Text.Replace(",", "");
                //double pcount = 0;
                //double acount = 0;
                //double halfdaycount = 0;
                //double leavescount = 0;
                //double holidaycount = 0;
                //double weeklyoff = 0;


                // double cocount = 0;

                //for (int j = 1; j <= days; j++)
                //{
                //    string cntrlname = "DropDownList" + j.ToString();
                //    DropDownList txt_day1 = (DropDownList)row.FindControl(cntrlname);
                //    if (txt_day1.SelectedValue == "P")
                //    {
                //        pcount++;
                //    }
                //    else if (txt_day1.SelectedValue == "A")
                //    {
                //        acount++;
                //    }
                //    else if (txt_day1.SelectedValue == "HD")
                //    {
                //        halfdaycount++;
                //    }
                //    else if (txt_day1.SelectedValue == "L")
                //    {
                //        leavescount++;
                //    }
                //    else if (txt_day1.SelectedValue == "W")
                //    {
                //        weeklyoff++;
                //    }
                //    else if (txt_day1.SelectedValue == "H")
                //    {
                //        holidaycount++;
                //    }
                //    else if (txt_day1.SelectedValue == "CL")
                //    {
                //        leavescount++;
                //    }
                //    else if (txt_day1.SelectedValue == "PL")
                //    {
                //        leavescount++;
                //    }
                //    else if (txt_day1.SelectedValue == "ML")
                //    {
                //        leavescount++;
                //    }
                //    else if (txt_day1.SelectedValue == "PH")
                //    {
                //        //leavescount++;
                //        pcount++;
                //    }
                //    //else if (txt_day1.SelectedValue == "CO")
                //    //{
                //    //    cocount++;
                //    //}
                //}
                //halfdaycount = halfdaycount / 2;
                //pcount = halfdaycount + pcount;

                //" + (txt_ot_hour.Text.Trim() == "" ? "0" : txt_ot_hour.Text) + "otnew"


                if (date_common == "1")
                {
                    d.operation("Update pay_attendance_muster set DAY01='" + ddl1.SelectedValue + "', DAY02='" + ddl2.SelectedValue + "', DAY03='" + ddl3.SelectedValue + "', DAY04='" + ddl4.SelectedValue + "', DAY05='" + ddl5.SelectedValue + "', DAY06='" + ddl6.SelectedValue + "', DAY07='" + ddl7.SelectedValue + "', DAY08='" + ddl8.SelectedValue + "', DAY09='" + ddl9.SelectedValue + "', DAY10='" + ddl10.SelectedValue + "', DAY11='" + ddl11.SelectedValue + "', DAY12='" + ddl12.SelectedValue + "', DAY13='" + ddl13.SelectedValue + "', DAY14='" + ddl14.SelectedValue + "', DAY15='" + ddl15.SelectedValue + "', DAY16='" + ddl16.SelectedValue + "', DAY17='" + ddl17.SelectedValue + "', DAY18='" + ddl18.SelectedValue + "', DAY19='" + ddl19.SelectedValue + "', DAY20='" + ddl20.SelectedValue + "', DAY21='" + ddl21.SelectedValue + "', DAY22='" + ddl22.SelectedValue + "', DAY23='" + ddl23.SelectedValue + "', DAY24='" + ddl24.SelectedValue + "', DAY25='" + ddl25.SelectedValue + "', DAY26='" + ddl26.SelectedValue + "', DAY27='" + ddl27.SelectedValue + "', DAY28='" + ddl28.SelectedValue + "', DAY29='" + ddl29.SelectedValue + "', DAY30='" + ddl30.SelectedValue + "', DAY31='" + ddl31.SelectedValue + "', ot_hours=" + (txt_ot_hour.Text.Trim() == "" ? "0" : txt_ot_hour.Text) + " where comp_code = '" + Session["COMP_CODE"].ToString() + "' and month = " + hidden_month.Value + " and year = " + hidden_year.Value + " and emp_code in (select emp_code from pay_employee_master where emp_code = '" + Convert.ToString(gv_attendance.DataKeys[row.RowIndex].Value) + "' and ( left_date > str_to_date('01/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') OR left_date IS NULL))");
                }
                else
                {
                    int datecommon = int.Parse(date_common);
                    int month1 = 0; int j = 41, k = datecommon, l = 1;
                    month1 = mnth1;
                    //year1 = year1;
                    string query = "";
                    //--month1;
                    if (month1 == 0) { month1 = 12; year1 = year1 - 1; }
                    int daysinmonth = DateTime.DaysInMonth(year1, month1);
                    DateTime dt = new DateTime(year1, month1, 1);
                    for (int i = 0; daysinmonth >= (i + datecommon); i++)
                    {
                        if (datecommon < 10)
                        {
                            string cntrlname = "DropDownList" + l.ToString();
                            DropDownList txt_day1 = (DropDownList)row.FindControl(cntrlname);
                            query = query + " day0" + (datecommon + i) + "= '" + txt_day1.SelectedValue + "',";
                            ++l;
                        }
                        else
                        {
                            string cntrlname = "DropDownList" + l.ToString();
                            DropDownList txt_day1 = (DropDownList)row.FindControl(cntrlname);
                            query = query + " day" + (datecommon + i) + "= '" + txt_day1.SelectedValue + "',";
                            ++l;
                        }
                    }
                    d.operation("Update pay_attendance_muster set " + query.Substring(0, query.Length - 1) + "  where comp_code = '" + Session["COMP_CODE"].ToString() + "' and month = " + month1 + " and year = " + year1 + " and emp_code = '" + Convert.ToString(gv_attendance.DataKeys[row.RowIndex].Value) + "'");
                    k = 1;
                    query = "";
                    dt = new DateTime(year1, mnth1, 1);
                    for (int i = 1; (datecommon) > i; i++)
                    {
                        if (i < 10)
                        {
                            string cntrlname = "DropDownList" + l.ToString();
                            DropDownList txt_day1 = (DropDownList)row.FindControl(cntrlname);
                            query = query + " day0" + i + "= '" + txt_day1.SelectedValue + "',";
                            ++l;
                        }
                        else
                        {
                            string cntrlname = "DropDownList" + l.ToString();
                            DropDownList txt_day1 = (DropDownList)row.FindControl(cntrlname);
                            query = query + " day" + i + "= '" + txt_day1.SelectedValue + "',";
                            ++l;
                        }
                    }
                    d.operation("Update pay_attendance_muster set " + query + " ot_hours=" + (txt_ot_hour.Text.Trim() == "" ? "0" : txt_ot_hour.Text) + " where comp_code = '" + Session["COMP_CODE"].ToString() + "' and month = " + hidden_month.Value + " and year = " + hidden_year.Value + " and emp_code = '" + Convert.ToString(gv_attendance.DataKeys[row.RowIndex].Value) + "'");
                }
                //vikas starrt code 04/05/2019

                if (ot_applicable == "2" || tempflag == "yes")
                {
                    TextBox ot_txt1 = (TextBox)row.FindControl("txt_ot_1");
                    TextBox ot_txt2 = (TextBox)row.FindControl("txt_ot_2");
                    TextBox ot_txt3 = (TextBox)row.FindControl("txt_ot_3");
                    TextBox ot_txt4 = (TextBox)row.FindControl("txt_ot_4");
                    TextBox ot_txt5 = (TextBox)row.FindControl("txt_ot_5");
                    TextBox ot_txt6 = (TextBox)row.FindControl("txt_ot_6");
                    TextBox ot_txt7 = (TextBox)row.FindControl("txt_ot_7");
                    TextBox ot_txt8 = (TextBox)row.FindControl("txt_ot_8");
                    TextBox ot_txt9 = (TextBox)row.FindControl("txt_ot_9");
                    TextBox ot_txt10 = (TextBox)row.FindControl("txt_ot_10");
                    TextBox ot_txt11 = (TextBox)row.FindControl("txt_ot_11");
                    TextBox ot_txt12 = (TextBox)row.FindControl("txt_ot_12");
                    TextBox ot_txt13 = (TextBox)row.FindControl("txt_ot_13");
                    TextBox ot_txt14 = (TextBox)row.FindControl("txt_ot_14");
                    TextBox ot_txt15 = (TextBox)row.FindControl("txt_ot_15");
                    TextBox ot_txt16 = (TextBox)row.FindControl("txt_ot_16");
                    TextBox ot_txt17 = (TextBox)row.FindControl("txt_ot_17");
                    TextBox ot_txt18 = (TextBox)row.FindControl("txt_ot_18");
                    TextBox ot_txt19 = (TextBox)row.FindControl("txt_ot_19");
                    TextBox ot_txt20 = (TextBox)row.FindControl("txt_ot_20");
                    TextBox ot_txt21 = (TextBox)row.FindControl("txt_ot_21");
                    TextBox ot_txt22 = (TextBox)row.FindControl("txt_ot_22");
                    TextBox ot_txt23 = (TextBox)row.FindControl("txt_ot_23");
                    TextBox ot_txt24 = (TextBox)row.FindControl("txt_ot_24");
                    TextBox ot_txt25 = (TextBox)row.FindControl("txt_ot_25");
                    TextBox ot_txt26 = (TextBox)row.FindControl("txt_ot_26");
                    TextBox ot_txt27 = (TextBox)row.FindControl("txt_ot_27");
                    TextBox ot_txt28 = (TextBox)row.FindControl("txt_ot_28");
                    TextBox ot_txt29 = (TextBox)row.FindControl("txt_ot_29");
                    TextBox ot_txt30 = (TextBox)row.FindControl("txt_ot_30");
                    TextBox ot_txt31 = (TextBox)row.FindControl("txt_ot_31");

                    if (date_common == "1")
                    {
                        int i = 31, l = 1; string query = "";
                        int datecommon = int.Parse(date_common);
                        Double total_otday = 0;
                        for (i = 1; i <= 31; i++)
                        {
                            if (i < 10)
                            {
                                string cntrlname = "txt_ot_" + l.ToString();
                                TextBox txt_day1 = (TextBox)row.FindControl(cntrlname);
                                // query = query + " OT_DAILY_DAY0" + (i) + "= '" + txt_day1.Text + "',";
                                // rahul changes 18-10-2019
                                if (txt_day1.Text.ToString() == "0")
                                {
                                    query = query + " OT_DAILY_DAY0" + (i) + "= '" + txt_day1.Text + "',";
                                    total_otday = (total_otday) + double.Parse(txt_day1.Text.ToString());
                                }
                                else
                                {
                                    //string aa = +year1 + "-" + mnth1 + "-0" + (i) + " " + txt_day1.Text.ToString();
                                    //query = query + " OT_DAILY_DAY0" + (i) + "= (UNIX_TIMESTAMP('" + aa + "')*1000),";

                                    //string aa = +year1 + "-" + mnth1 + "-0" + (i) + " " + txt_day1.Text.ToString();
                                    //query = query + " OT_DAILY_DAY0" + (i) + "= time_to_sec('" + txt_day1.Text.ToString() + "'),";

                                    query = query + " OT_DAILY_DAY0" + (i) + "= '" + txt_day1.Text + "',";
                                    total_otday = (total_otday) + double.Parse(txt_day1.Text.ToString());
                                }

                                ++l;
                            }
                            else
                            {
                                string cntrlname = "txt_ot_" + l.ToString();
                                TextBox txt_day1 = (TextBox)row.FindControl(cntrlname);
                                //query = query + " OT_DAILY_DAY" + (i) + "= '" + txt_day1.Text + "',";//DropDownList.SelectedValue
                                // rahul changes 18-10-2019
                                if (txt_day1.Text.ToString() == "0")
                                {
                                    query = query + " OT_DAILY_DAY" + (i) + "= '" + txt_day1.Text + "',";
                                    total_otday = (total_otday) + double.Parse(txt_day1.Text.ToString());
                                }
                                else
                                {

                                    string aa = +year1 + "-" + mnth1 + "-" + (i) + " " + txt_day1.Text.ToString();
                                    //query = query + " OT_DAILY_DAY" + (i) + "= (UNIX_TIMESTAMP('" + aa + "')*1000),";//DropDownList.SelectedValue
                                    //query = query + " OT_DAILY_DAY" + (i) + "= time_to_sec('" + txt_day1.Text.ToString() + "'),";//DropDownList.SelectedValue
                                    query = query + " OT_DAILY_DAY" + (i) + "= '" + txt_day1.Text + "',";
                                    total_otday = (total_otday) + double.Parse(txt_day1.Text.ToString());
                                }
                                // total_otday = (total_otday) + double.Parse(txt_day1.Text.ToString());
                                ++l;
                            }
                        }
                        //old query
                        //d.operation("Update pay_daily_ot_muster set OT_DAILY_DAY01='" + ot_txt1.Text + "', OT_DAILY_DAY02='" + ot_txt2.Text + "', OT_DAILY_DAY03='" + ot_txt3.Text + "', OT_DAILY_DAY04='" + ot_txt4.Text + "', OT_DAILY_DAY05='" + ot_txt5.Text + "', OT_DAILY_DAY06='" + ot_txt6.Text + "', OT_DAILY_DAY07='" + ot_txt7.Text + "', OT_DAILY_DAY08='" + ot_txt8.Text + "', OT_DAILY_DAY09='" + ot_txt9.Text + "', OT_DAILY_DAY10='" + ot_txt10.Text + "', OT_DAILY_DAY11='" + ot_txt11.Text + "', OT_DAILY_DAY12='" + ot_txt12.Text + "', OT_DAILY_DAY13='" + ot_txt13.Text + "', OT_DAILY_DAY14='" + ot_txt14.Text + "', OT_DAILY_DAY15='" + ot_txt15.Text + "', OT_DAILY_DAY16='" + ot_txt16.Text + "', OT_DAILY_DAY17='" + ot_txt17.Text + "', OT_DAILY_DAY18='" + ot_txt18.Text + "', OT_DAILY_DAY19='" + ot_txt19.Text + "', OT_DAILY_DAY20='" + ot_txt20.Text + "', OT_DAILY_DAY21='" + ot_txt21.Text + "', OT_DAILY_DAY22='" + ot_txt22.Text + "',  OT_DAILY_DAY23='" + ot_txt23.Text + "', OT_DAILY_DAY24='" + ot_txt24.Text + "', OT_DAILY_DAY25='" + ot_txt25.Text + "', OT_DAILY_DAY26='" + ot_txt26.Text + "', OT_DAILY_DAY27='" + ot_txt27.Text + "', OT_DAILY_DAY28='" + ot_txt28.Text + "', OT_DAILY_DAY29='" + ot_txt29.Text + "', OT_DAILY_DAY30='" + ot_txt30.Text + "', OT_DAILY_DAY31='" + ot_txt31.Text + "',TOTAL_OT='" + total_otday + "' where comp_code = '" + Session["COMP_CODE"].ToString() + "' and month = " + hidden_month.Value + " and year = " + hidden_year.Value + " and emp_code in (select emp_code from pay_employee_master where emp_code = '" + Convert.ToString(gv_attendance.DataKeys[row.RowIndex].Value) + "' and ( left_date > str_to_date('01/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') OR left_date IS NULL))");

                        // d.operation("Update pay_daily_ot_muster set OT_DAILY_DAY01=time_to_sec('" + ot_txt1.Text + "'), OT_DAILY_DAY02=time_to_sec('" + ot_txt2.Text + "'), OT_DAILY_DAY03=time_to_sec('" + ot_txt3.Text + "'), OT_DAILY_DAY04=time_to_sec('" + ot_txt4.Text + "'), OT_DAILY_DAY05=time_to_sec('" + ot_txt5.Text + "'), OT_DAILY_DAY06=time_to_sec('" + ot_txt6.Text + "'), OT_DAILY_DAY07=time_to_sec('" + ot_txt7.Text + "'), OT_DAILY_DAY08=time_to_sec('" + ot_txt8.Text + "'), OT_DAILY_DAY09=time_to_sec('" + ot_txt9.Text + "'), OT_DAILY_DAY10=time_to_sec('" + ot_txt10.Text + "'), OT_DAILY_DAY11=time_to_sec('" + ot_txt11.Text + "'), OT_DAILY_DAY12=time_to_sec('" + ot_txt12.Text + "'), OT_DAILY_DAY13=time_to_sec('" + ot_txt13.Text + "'), OT_DAILY_DAY14=time_to_sec('" + ot_txt14.Text + "'), OT_DAILY_DAY15=time_to_sec('" + ot_txt15.Text + "'), OT_DAILY_DAY16=time_to_sec('" + ot_txt16.Text + "'), OT_DAILY_DAY17=time_to_sec('" + ot_txt17.Text + "'), OT_DAILY_DAY18=time_to_sec('" + ot_txt18.Text + "'), OT_DAILY_DAY19=time_to_sec('" + ot_txt19.Text + "'), OT_DAILY_DAY20=time_to_sec('" + ot_txt20.Text + "'), OT_DAILY_DAY21=time_to_sec('" + ot_txt21.Text + "'), OT_DAILY_DAY22=time_to_sec('" + ot_txt22.Text + "'),  OT_DAILY_DAY23=time_to_sec('" + ot_txt23.Text + "'), OT_DAILY_DAY24=time_to_sec('" + ot_txt24.Text + "'), OT_DAILY_DAY25=time_to_sec('" + ot_txt25.Text + "'), OT_DAILY_DAY26=time_to_sec('" + ot_txt26.Text + "'), OT_DAILY_DAY27=time_to_sec('" + ot_txt27.Text + "'), OT_DAILY_DAY28=time_to_sec('" + ot_txt28.Text + "'), OT_DAILY_DAY29=time_to_sec('" + ot_txt29.Text + "'), OT_DAILY_DAY30=time_to_sec('" + ot_txt30.Text + "'), OT_DAILY_DAY31=time_to_sec('" + ot_txt31.Text + "'),TOTAL_OT='" + total_otday + "' where comp_code = '" + Session["COMP_CODE"].ToString() + "' and month = " + hidden_month.Value + " and year = " + hidden_year.Value + " and emp_code in (select emp_code from pay_employee_master where emp_code = '" + Convert.ToString(gv_attendance.DataKeys[row.RowIndex].Value) + "' and ( left_date > str_to_date('01/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') OR left_date IS NULL))");

                        d.operation("Update pay_daily_ot_muster set `OT_DAILY_DAY01` = '" + ot_txt1.Text + "',`OT_DAILY_DAY02` = '" + ot_txt2.Text + "',`OT_DAILY_DAY03` = '" + ot_txt3.Text + "',`OT_DAILY_DAY04` = '" + ot_txt4.Text + "',`OT_DAILY_DAY05` = '" + ot_txt5.Text + "',`OT_DAILY_DAY06` = '" + ot_txt6.Text + "',`OT_DAILY_DAY07` = '" + ot_txt7.Text + "',`OT_DAILY_DAY08` = '" + ot_txt8.Text + "',`OT_DAILY_DAY09` = '" + ot_txt9.Text + "',`OT_DAILY_DAY10` = '" + ot_txt10.Text + "',`OT_DAILY_DAY11` = '" + ot_txt11.Text + "',`OT_DAILY_DAY12` = '" + ot_txt12.Text + "',`OT_DAILY_DAY13` = '" + ot_txt13.Text + "',`OT_DAILY_DAY14` = '" + ot_txt14.Text + "',`OT_DAILY_DAY15` = '" + ot_txt15.Text + "',`OT_DAILY_DAY16` = '" + ot_txt16.Text + "',`OT_DAILY_DAY17` = '" + ot_txt17.Text + "',`OT_DAILY_DAY18` = '" + ot_txt18.Text + "',`OT_DAILY_DAY19` = '" + ot_txt19.Text + "',`OT_DAILY_DAY20` = '" + ot_txt20.Text + "',`OT_DAILY_DAY21` = '" + ot_txt21.Text + "',`OT_DAILY_DAY22` = '" + ot_txt22.Text + "',`OT_DAILY_DAY23` = '" + ot_txt23.Text + "',`OT_DAILY_DAY24` = '" + ot_txt24.Text + "',`OT_DAILY_DAY25` = '" + ot_txt25.Text + "',`OT_DAILY_DAY26` = '" + ot_txt26.Text + "',`OT_DAILY_DAY27` = '" + ot_txt27.Text + "',`OT_DAILY_DAY28` = '" + ot_txt28.Text + "',`OT_DAILY_DAY29` = '" + ot_txt29.Text + "',`OT_DAILY_DAY30` = '" + ot_txt30.Text + "',`OT_DAILY_DAY31` = '" + ot_txt31.Text + "',TOTAL_OT='" + total_otday + "' where comp_code = '" + Session["COMP_CODE"].ToString() + "' and month = " + hidden_month.Value + " and year = " + hidden_year.Value + " and emp_code in (select emp_code from pay_employee_master where emp_code = '" + Convert.ToString(gv_attendance.DataKeys[row.RowIndex].Value) + "' and ( left_date > str_to_date('01/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') OR left_date IS NULL))");


                        //string total_ot_second = d.getsinglestring("  select  (OT_DAILY_DAY01+OT_DAILY_DAY02+OT_DAILY_DAY03+OT_DAILY_DAY04+OT_DAILY_DAY05+OT_DAILY_DAY06+OT_DAILY_DAY07+OT_DAILY_DAY08+OT_DAILY_DAY09+OT_DAILY_DAY10+OT_DAILY_DAY11+OT_DAILY_DAY12+OT_DAILY_DAY13+OT_DAILY_DAY14+OT_DAILY_DAY15+OT_DAILY_DAY16+OT_DAILY_DAY17+OT_DAILY_DAY18+OT_DAILY_DAY19+OT_DAILY_DAY20+OT_DAILY_DAY21+OT_DAILY_DAY22+OT_DAILY_DAY23+OT_DAILY_DAY24+OT_DAILY_DAY25+OT_DAILY_DAY26+OT_DAILY_DAY27+OT_DAILY_DAY28+OT_DAILY_DAY29+OT_DAILY_DAY30+OT_DAILY_DAY31) as total_ot_hours from pay_daily_ot_muster where  comp_code = '" + Session["COMP_CODE"].ToString() + "' and month = " + hidden_month.Value + " and year = " + hidden_year.Value + " and emp_code in (select emp_code from pay_employee_master where emp_code = '" + Convert.ToString(gv_attendance.DataKeys[row.RowIndex].Value) + "' and ( left_date > str_to_date('01/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') OR left_date IS NULL)) ");

                        //  Update pay_daily_ot_muster total OT Hours
                        //d.operation("Update pay_daily_ot_muster set TOTAL_OT='" + total_ot_second + "' where comp_code = '" + Session["COMP_CODE"].ToString() + "' and month = " + hidden_month.Value + " and year = " + hidden_year.Value + " and emp_code in (select emp_code from pay_employee_master where emp_code = '" + Convert.ToString(gv_attendance.DataKeys[row.RowIndex].Value) + "' and ( left_date > str_to_date('01/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') OR left_date IS NULL))");

                        //string attendance_muster_ot_hours = d.getsinglestring("  select  replace (TIME_FORMAT( CASE `pay_daily_ot_muster`.`TOTAL_OT` WHEN 0 THEN 0 ELSE IFNULL(SEC_TO_TIME(`pay_daily_ot_muster`.`TOTAL_OT`), 0) END, '%H.%i'),'00.00','0') AS 'TOTAL_OT' from pay_daily_ot_muster where  comp_code = '" + Session["COMP_CODE"].ToString() + "' and month = " + hidden_month.Value + " and year = " + hidden_year.Value + " and emp_code in (select emp_code from pay_employee_master where emp_code = '" + Convert.ToString(gv_attendance.DataKeys[row.RowIndex].Value) + "' and ( left_date > str_to_date('01/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') OR left_date IS NULL)) ");
                        string attendance_muster_ot_hours = d.getsinglestring("  select  IFNULL(`pay_daily_ot_muster`.`TOTAL_OT`, 0)  AS 'TOTAL_OT' from pay_daily_ot_muster where  comp_code = '" + Session["COMP_CODE"].ToString() + "' and month = " + hidden_month.Value + " and year = " + hidden_year.Value + " and emp_code in (select emp_code from pay_employee_master where emp_code = '" + Convert.ToString(gv_attendance.DataKeys[row.RowIndex].Value) + "' and ( left_date > str_to_date('01/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') OR left_date IS NULL)) ");
                        if (attendance_muster_ot_hours == "") { attendance_muster_ot_hours = "0"; }
                        // update pay_attendance_muster ot_hours 
                        d.operation("Update pay_attendance_muster set ot_hours ='" + attendance_muster_ot_hours + "' where comp_code = '" + Session["COMP_CODE"].ToString() + "' and month = " + hidden_month.Value + " and year = " + hidden_year.Value + " and emp_code in (select emp_code from pay_employee_master where emp_code = '" + Convert.ToString(gv_attendance.DataKeys[row.RowIndex].Value) + "' and ( left_date > str_to_date('01/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') OR left_date IS NULL))");

                    }
                    else
                    {
                        int datecommon = int.Parse(date_common);
                        int month1 = 0; int j = 41, k = datecommon, l = 1;
                        month1 = mnth1;
                        //year1 = year1;
                        string query = "";
                        Double total_otday = 0;
                        //--month1;
                        if (month1 == 0) { month1 = 12; year1 = year1 - 1; }
                        int daysinmonth = DateTime.DaysInMonth(year1, month1);//
                        DateTime dt = new DateTime(year1, month1, 1);
                        for (int i = 0; daysinmonth >= (i + datecommon); i++)
                        {
                            if (datecommon < 10)
                            {
                                string cntrlname = "txt_ot_" + l.ToString();
                                TextBox txt_day1 = (TextBox)row.FindControl(cntrlname);
                                // query = query + " OT_DAILY_DAY0" + (datecommon + i) + "= '" + txt_day1.Text + "',";
                                // rahul changes 18-10-2019
                                if (txt_day1.Text.ToString() == "0")
                                {
                                    query = query + " OT_DAILY_DAY0" + (datecommon + i) + "= '" + txt_day1.Text + "',";
                                    total_otday = (total_otday) + double.Parse(txt_day1.Text.ToString());
                                }
                                else
                                {
                                    // string aa = +year1 + "-" + month1 + "-0" + (datecommon + i) + " " + txt_day1.Text.ToString();
                                    //query = query + " OT_DAILY_DAY0" + (datecommon + i) + "= (UNIX_TIMESTAMP('" + aa + "')*1000),";//DropDownList.SelectedValue
                                    // query = query + " OT_DAILY_DAY0" + (datecommon + i) + "= time_to_sec('" + txt_day1.Text.ToString() + "'),";//DropDownList.SelectedValue
                                    query = query + " OT_DAILY_DAY0" + (datecommon + i) + "= '" + txt_day1.Text + "',";
                                    total_otday = (total_otday) + double.Parse(txt_day1.Text.ToString());
                                }
                                // total_otday = (total_otday) + double.Parse(txt_day1.Text.ToString());
                                ++l;
                            }
                            else
                            {
                                string cntrlname = "txt_ot_" + l.ToString();
                                TextBox txt_day1 = (TextBox)row.FindControl(cntrlname);

                                // query = query + " OT_DAILY_DAY" + (datecommon + i) + "= '" + txt_day1.Text + "',";

                                // rahul changes 18-10-2019 8 pm
                                if (txt_day1.Text.ToString() == "0")
                                {
                                    query = query + " OT_DAILY_DAY" + (datecommon + i) + "= '" + txt_day1.Text + "',";
                                    total_otday = (total_otday) + double.Parse(txt_day1.Text.ToString());
                                }
                                else
                                {

                                    // string aa = +year1 + "-" + month1 + "-" + (datecommon + i) + " " + txt_day1.Text.ToString();
                                    //query = query + " OT_DAILY_DAY" + (datecommon + i) + "= (UNIX_TIMESTAMP('" + aa + "')*1000),";//DropDownList.SelectedValue
                                    //query = query + " OT_DAILY_DAY" + (datecommon + i) + "= time_to_sec('" + txt_day1.Text.ToString() + "'),";//DropDownList.SelectedValue
                                    query = query + " OT_DAILY_DAY" + (datecommon + i) + "= '" + txt_day1.Text + "',";
                                    total_otday = (total_otday) + double.Parse(txt_day1.Text.ToString());
                                }

                                // total_otday = (total_otday) + double.Parse(txt_day1.Text.ToString());
                                ++l;
                            }
                        }
                        d.operation("Update pay_daily_ot_muster set " + query.Substring(0, query.Length - 1) + ",TOTAL_OT='" + total_otday + "'  where comp_code = '" + Session["COMP_CODE"].ToString() + "' and month = " + month1 + " and year = " + year1 + " and emp_code = '" + Convert.ToString(gv_attendance.DataKeys[row.RowIndex].Value) + "'");
                        string attendance_muster_ot_hours_old_month = d.getsinglestring("  select  IFNULL(`pay_daily_ot_muster`.`TOTAL_OT`, 0) AS 'TOTAL_OT' from pay_daily_ot_muster where  comp_code = '" + Session["COMP_CODE"].ToString() + "' and month = " + month1 + " and year = " + year1 + " and emp_code in (select emp_code from pay_employee_master where emp_code = '" + Convert.ToString(gv_attendance.DataKeys[row.RowIndex].Value) + "' and ( left_date > str_to_date('01/" + month1 + "/" + year1 + "','%d/%m/%Y') OR left_date IS NULL)) ");
                        if (attendance_muster_ot_hours_old_month == "") { attendance_muster_ot_hours_old_month = "0"; }
                        k = 1;
                        query = "";
                        total_otday = 0;
                        dt = new DateTime(year1, mnth1, 1);
                        for (int i = 1; (datecommon) > i; i++)
                        {
                            if (i < 10)
                            {
                                string cntrlname = "txt_ot_" + l.ToString();
                                TextBox txt_day1 = (TextBox)row.FindControl(cntrlname);
                                //query = query + " OT_DAILY_DAY0" + i + "= '" + txt_day1.Text + "',";
                                // rahul changes 18-10-2019
                                if (txt_day1.Text.ToString() == "0")
                                {
                                    query = query + " OT_DAILY_DAY0" + (i) + "= '" + txt_day1.Text + "',";
                                    total_otday = (total_otday) + double.Parse(txt_day1.Text.ToString());
                                }
                                else
                                {

                                    //string aa = +year1 + "-" + mnth1 + "-0" + (i) + " " + txt_day1.Text.ToString();
                                    //query = query + " OT_DAILY_DAY0" + (i) + "= (UNIX_TIMESTAMP('" + aa + "')*1000),";//DropDownList.SelectedValue
                                    //query = query + " OT_DAILY_DAY0" + (i) + "= time_to_sec('" + txt_day1.Text.ToString() + "'),";//DropDownList.SelectedValue
                                    query = query + " OT_DAILY_DAY0" + (i) + "= '" + txt_day1.Text + "',";
                                    total_otday = (total_otday) + double.Parse(txt_day1.Text.ToString());
                                }
                                // total_otday = (total_otday) + double.Parse(txt_day1.Text.ToString());
                                ++l;
                            }
                            else
                            {
                                string cntrlname = "txt_ot_" + l.ToString();
                                TextBox txt_day1 = (TextBox)row.FindControl(cntrlname);
                                // query = query + " OT_DAILY_DAY" + i + "= '" + txt_day1.Text + "',";
                                // rahul changes 18-10-2019
                                if (txt_day1.Text.ToString() == "0")
                                {
                                    query = query + " OT_DAILY_DAY" + (i) + "= '" + txt_day1.Text + "',";
                                    total_otday = (total_otday) + double.Parse(txt_day1.Text.ToString());
                                }
                                else
                                {
                                    //string aa = +year1 + "-" + mnth1 + "-" + (i) + " " + txt_day1.Text.ToString();
                                    // query = query + " OT_DAILY_DAY" + (i) + "= (UNIX_TIMESTAMP('" + aa + "')*1000),";//DropDownList.SelectedValue
                                    //query = query + " OT_DAILY_DAY" + (i) + "= time_to_sec('" + txt_day1.Text.ToString() + "'),";//DropDownList.SelectedValue
                                    query = query + " OT_DAILY_DAY" + (i) + "= '" + txt_day1.Text + "',";
                                    total_otday = (total_otday) + double.Parse(txt_day1.Text.ToString());
                                }
                                // total_otday = (total_otday) + double.Parse(txt_day1.Text.ToString());
                                ++l;
                            }
                        }



                        // d.operation("Update pay_daily_ot_muster set " + query + "TOTAL_OT='" + total_otday + "'  where comp_code = '" + Session["COMP_CODE"].ToString() + "' and month = " + hidden_month.Value + " and year = " + hidden_year.Value + " and emp_code = '" + Convert.ToString(gv_attendance.DataKeys[row.RowIndex].Value) + "'");

                        // string total_ot_second = d.getsinglestring("  select  (OT_DAILY_DAY01+OT_DAILY_DAY02+OT_DAILY_DAY03+OT_DAILY_DAY04+OT_DAILY_DAY05+OT_DAILY_DAY06+OT_DAILY_DAY07+OT_DAILY_DAY08+OT_DAILY_DAY09+OT_DAILY_DAY10+OT_DAILY_DAY11+OT_DAILY_DAY12+OT_DAILY_DAY13+OT_DAILY_DAY14+OT_DAILY_DAY15+OT_DAILY_DAY16+OT_DAILY_DAY17+OT_DAILY_DAY18+OT_DAILY_DAY19+OT_DAILY_DAY20+OT_DAILY_DAY21+OT_DAILY_DAY22+OT_DAILY_DAY23+OT_DAILY_DAY24+OT_DAILY_DAY25+OT_DAILY_DAY26+OT_DAILY_DAY27+OT_DAILY_DAY28+OT_DAILY_DAY29+OT_DAILY_DAY30+OT_DAILY_DAY31) as total_ot_hours from pay_daily_ot_muster where  comp_code = '" + Session["COMP_CODE"].ToString() + "' and month = " + hidden_month.Value + " and year = " + hidden_year.Value + " and emp_code in (select emp_code from pay_employee_master where emp_code = '" + Convert.ToString(gv_attendance.DataKeys[row.RowIndex].Value) + "' and ( left_date > str_to_date('01/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') OR left_date IS NULL)) ");

                        d.operation("Update pay_daily_ot_muster set " + query + "TOTAL_OT='" + total_otday + "'  where comp_code = '" + Session["COMP_CODE"].ToString() + "' and month = " + hidden_month.Value + " and year = " + hidden_year.Value + " and emp_code = '" + Convert.ToString(gv_attendance.DataKeys[row.RowIndex].Value) + "'");

                        // string attendance_muster_ot_hours = d.getsinglestring("  select  replace (TIME_FORMAT( CASE `pay_daily_ot_muster`.`TOTAL_OT` WHEN 0 THEN 0 ELSE IFNULL(SEC_TO_TIME(`pay_daily_ot_muster`.`TOTAL_OT`), 0) END, '%H.%i'),'00.00','0') AS 'TOTAL_OT' from pay_daily_ot_muster where  comp_code = '" + Session["COMP_CODE"].ToString() + "' and month = " + hidden_month.Value + " and year = " + hidden_year.Value + " and emp_code in (select emp_code from pay_employee_master where emp_code = '" + Convert.ToString(gv_attendance.DataKeys[row.RowIndex].Value) + "' and ( left_date > str_to_date('01/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') OR left_date IS NULL)) ");

                        string attendance_muster_ot_hours = d.getsinglestring("  select  IFNULL(`pay_daily_ot_muster`.`TOTAL_OT`, 0) AS 'TOTAL_OT' from pay_daily_ot_muster where  comp_code = '" + Session["COMP_CODE"].ToString() + "' and month = " + hidden_month.Value + " and year = " + hidden_year.Value + " and emp_code in (select emp_code from pay_employee_master where emp_code = '" + Convert.ToString(gv_attendance.DataKeys[row.RowIndex].Value) + "' and ( left_date > str_to_date('01/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') OR left_date IS NULL)) ");
                        if (attendance_muster_ot_hours == "") { attendance_muster_ot_hours = "0"; }

                        double total_ot_hours_cal = (double.Parse(attendance_muster_ot_hours_old_month) + double.Parse(attendance_muster_ot_hours));

                        // update pay_attendance_muster ot_hours 
                        d.operation("Update pay_attendance_muster set ot_hours ='" + total_ot_hours_cal + "' where comp_code = '" + Session["COMP_CODE"].ToString() + "' and month = " + hidden_month.Value + " and year = " + hidden_year.Value + " and emp_code in (select emp_code from pay_employee_master where emp_code = '" + Convert.ToString(gv_attendance.DataKeys[row.RowIndex].Value) + "' and ( left_date > str_to_date('01/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') OR left_date IS NULL))");


                    }
                }
                //vikas end code 04//05/2019
                else if (ot_applicable == "1")
                {
                    DropDownList ot_ddl1 = (DropDownList)row.FindControl("OT_DropDownList1");
                    DropDownList ot_ddl2 = (DropDownList)row.FindControl("OT_DropDownList2");
                    DropDownList ot_ddl3 = (DropDownList)row.FindControl("OT_DropDownList3");
                    DropDownList ot_ddl4 = (DropDownList)row.FindControl("OT_DropDownList4");
                    DropDownList ot_ddl5 = (DropDownList)row.FindControl("OT_DropDownList5");
                    DropDownList ot_ddl6 = (DropDownList)row.FindControl("OT_DropDownList6");
                    DropDownList ot_ddl7 = (DropDownList)row.FindControl("OT_DropDownList7");
                    DropDownList ot_ddl8 = (DropDownList)row.FindControl("OT_DropDownList8");
                    DropDownList ot_ddl9 = (DropDownList)row.FindControl("OT_DropDownList9");
                    DropDownList ot_ddl10 = (DropDownList)row.FindControl("OT_DropDownList10");
                    DropDownList ot_ddl11 = (DropDownList)row.FindControl("OT_DropDownList11");
                    DropDownList ot_ddl12 = (DropDownList)row.FindControl("OT_DropDownList12");
                    DropDownList ot_ddl13 = (DropDownList)row.FindControl("OT_DropDownList13");
                    DropDownList ot_ddl14 = (DropDownList)row.FindControl("OT_DropDownList14");
                    DropDownList ot_ddl15 = (DropDownList)row.FindControl("OT_DropDownList15");
                    DropDownList ot_ddl16 = (DropDownList)row.FindControl("OT_DropDownList16");
                    DropDownList ot_ddl17 = (DropDownList)row.FindControl("OT_DropDownList17");
                    DropDownList ot_ddl18 = (DropDownList)row.FindControl("OT_DropDownList18");
                    DropDownList ot_ddl19 = (DropDownList)row.FindControl("OT_DropDownList19");
                    DropDownList ot_ddl20 = (DropDownList)row.FindControl("OT_DropDownList20");
                    DropDownList ot_ddl21 = (DropDownList)row.FindControl("OT_DropDownList21");
                    DropDownList ot_ddl22 = (DropDownList)row.FindControl("OT_DropDownList22");
                    DropDownList ot_ddl23 = (DropDownList)row.FindControl("OT_DropDownList23");
                    DropDownList ot_ddl24 = (DropDownList)row.FindControl("OT_DropDownList24");
                    DropDownList ot_ddl25 = (DropDownList)row.FindControl("OT_DropDownList25");
                    DropDownList ot_ddl26 = (DropDownList)row.FindControl("OT_DropDownList26");
                    DropDownList ot_ddl27 = (DropDownList)row.FindControl("OT_DropDownList27");
                    DropDownList ot_ddl28 = (DropDownList)row.FindControl("OT_DropDownList28");
                    DropDownList ot_ddl29 = (DropDownList)row.FindControl("OT_DropDownList29");
                    DropDownList ot_ddl30 = (DropDownList)row.FindControl("OT_DropDownList30");
                    DropDownList ot_ddl31 = (DropDownList)row.FindControl("OT_DropDownList31");

                    double zerocount = 0;
                    double twocount = 0;
                    double eightcount = 0;
                    int datecommon = int.Parse(date_common);
                    int days_ot = CountDay(int.Parse(hidden_month.Value), int.Parse(hidden_year.Value), 2);
                    for (int j = 1; j <= days_ot; j++)
                    {
                        string cntrlname = "OT_DropDownList" + j.ToString();
                        DropDownList txt_day1 = (DropDownList)row.FindControl(cntrlname);
                        if (txt_day1.SelectedValue == "0")
                        {
                            zerocount = zerocount + 0;
                        }
                        else if (txt_day1.SelectedValue == "2")
                        {
                            twocount = twocount + 2;
                        }
                        else if (txt_day1.SelectedValue == "8")
                        {
                            eightcount = eightcount + 8;
                        }
                    }
                    if (datecommon == 1)
                    {
                        d.operation("Update pay_ot_muster set OT_DAY01='" + ot_ddl1.SelectedValue + "', OT_DAY02='" + ot_ddl2.SelectedValue + "', OT_DAY03='" + ot_ddl3.SelectedValue + "', OT_DAY04='" + ot_ddl4.SelectedValue + "', OT_DAY05='" + ot_ddl5.SelectedValue + "', OT_DAY06='" + ot_ddl6.SelectedValue + "', OT_DAY07='" + ot_ddl7.SelectedValue + "', OT_DAY08='" + ot_ddl8.SelectedValue + "', OT_DAY09='" + ot_ddl9.SelectedValue + "', OT_DAY10='" + ot_ddl10.SelectedValue + "', OT_DAY11='" + ot_ddl11.SelectedValue + "', OT_DAY12='" + ot_ddl12.SelectedValue + "', OT_DAY13='" + ot_ddl13.SelectedValue + "', OT_DAY14='" + ot_ddl14.SelectedValue + "', OT_DAY15='" + ot_ddl15.SelectedValue + "', OT_DAY16='" + ot_ddl16.SelectedValue + "', OT_DAY17='" + ot_ddl17.SelectedValue + "', OT_DAY18='" + ot_ddl18.SelectedValue + "', OT_DAY19='" + ot_ddl19.SelectedValue + "', OT_DAY20='" + ot_ddl20.SelectedValue + "', OT_DAY21='" + ot_ddl21.SelectedValue + "', OT_DAY22='" + ot_ddl22.SelectedValue + "', OT_DAY23='" + ot_ddl23.SelectedValue + "', OT_DAY24='" + ot_ddl24.SelectedValue + "', OT_DAY25='" + ot_ddl25.SelectedValue + "', OT_DAY26='" + ot_ddl26.SelectedValue + "', OT_DAY27='" + ot_ddl27.SelectedValue + "', OT_DAY28='" + ot_ddl28.SelectedValue + "', OT_DAY29='" + ot_ddl29.SelectedValue + "',OT_DAY30='" + ot_ddl30.SelectedValue + "',OT_DAY31='" + ot_ddl31.SelectedValue + "',TOT_OT = '" + (twocount + eightcount) + "' where comp_code = '" + Session["COMP_CODE"].ToString() + "' and month = " + hidden_month.Value + " and year = " + hidden_year.Value + " and emp_code = '" + Convert.ToString(gv_attendance.DataKeys[row.RowIndex].Value) + "'");
                    }
                    else
                    {

                        int month1 = 0; int j = 41, k = datecommon, l = 1;
                        month1 = mnth1;
                        //year1 = year1;
                        string query = "";
                        //--month1;
                        if (month1 == 0) { month1 = 12; year1 = year1 - 1; }
                        int daysinmonth = DateTime.DaysInMonth(year1, month1);
                        DateTime dt = new DateTime(year1, month1, 1);
                        for (int i = 0; daysinmonth >= (i + datecommon); i++)
                        {
                            if (datecommon < 10)
                            {
                                string cntrlname = "OT_DropDownList" + l.ToString();
                                DropDownList txt_day1 = (DropDownList)row.FindControl(cntrlname);
                                query = query + " ot_day0" + (datecommon + i) + "= '" + txt_day1.SelectedValue + "',";
                                ++l;
                            }
                            else
                            {
                                string cntrlname = "OT_DropDownList" + l.ToString();
                                DropDownList txt_day1 = (DropDownList)row.FindControl(cntrlname);
                                query = query + " ot_day" + (datecommon + i) + "= '" + txt_day1.SelectedValue + "',";
                                ++l;
                            }
                        }
                        d.operation("Update pay_ot_muster set " + query.Substring(0, query.Length - 1) + "  where comp_code = '" + Session["COMP_CODE"].ToString() + "' and month = " + month1 + " and year = " + year1 + " and emp_code = '" + Convert.ToString(gv_attendance.DataKeys[row.RowIndex].Value) + "'");
                        k = 1;
                        query = "";
                        dt = new DateTime(year1, mnth1, 1);
                        for (int i = 1; (datecommon) > i; i++)
                        {
                            if (i < 10)
                            {
                                string cntrlname = "OT_DropDownList" + l.ToString();
                                DropDownList txt_day1 = (DropDownList)row.FindControl(cntrlname);
                                query = query + " ot_day0" + i + "= '" + txt_day1.SelectedValue + "',";
                                ++l;
                            }
                            else
                            {
                                string cntrlname = "OT_DropDownList" + l.ToString();
                                DropDownList txt_day1 = (DropDownList)row.FindControl(cntrlname);
                                query = query + " ot_day" + i + "= '" + txt_day1.SelectedValue + "',";
                                ++l;
                            }
                        }
                        d.operation("Update pay_ot_muster set " + query + " TOT_OT = '" + (twocount + eightcount) + "', ot_hours=" + (txt_ot_hour.Text.Trim() == "" ? "0" : txt_ot_hour.Text) + " where comp_code = '" + Session["COMP_CODE"].ToString() + "' and month = " + hidden_month.Value + " and year = " + hidden_year.Value + " and emp_code = '" + Convert.ToString(gv_attendance.DataKeys[row.RowIndex].Value) + "'");
                    }
                    twocount = 0;
                    eightcount = 0;
                }

            }
        }
        //}
        //else
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attendance Exceeds beyond the limits( "+ checkcount() +" Present Days) !!!');", true);
        //}
        gridcalender_update(int.Parse(hidden_month.Value), int.Parse(hidden_year.Value), 0, function);
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attendance Saved Successfully!!!');", true);
    }
    protected void btn_approve_Click(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        Panel_2.Visible = true;
        Notification_panel.Visible = false;
        try
        { ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true); }
        catch { }
        string function = where_function();
        string unit_code = "";


        unit_code = "'" + ddl_branch_name.SelectedValue + "'";
        string emp_code = "";
        if (ddl_rm_bm.SelectedValue != "ALL")
        {
            emp_code = "and rm_code='" + ddl_rm_bm.SelectedValue + "'";
        }
        else
        {
            emp_code = "";
        }

        if (checkcount() && checkreliever())
        {

            if (d1.getsinglestring("select arrears_flag from pay_attendance_muster where comp_code = '" + Session["COMP_CODE"].ToString() + "' and MONTH = '" + hidden_month.Value + "' AND YEAR='" + hidden_year.Value + "' AND unit_code IN(" + unit_code + ")").Equals("0"))
            {
                string approval_flag = d.getsinglestring("select rm_bm_approval_flag from pay_attendance_muster INNER JOIN pay_employee_master ON pay_attendance_muster.COMP_CODE = pay_employee_master.COMP_CODE AND pay_attendance_muster.unit_CODE = pay_employee_master.unit_CODE AND pay_attendance_muster.EMP_CODE = pay_employee_master.EMP_CODE where pay_attendance_muster.comp_code='" + Session["COMP_CODE"].ToString() + "' AND pay_attendance_muster.unit_code IN(" + unit_code + ") and pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.year = '" + hidden_year.Value + "' " + emp_code + "");
                if (approval_flag == "2" || approval_flag == "3")
                {
                    // attendance_status();
                    txt_document1.Text = "";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attendance Already Approved !!');", true);
                    return;

                }

                //if (d.getsinglestring("select unit_code from pay_files_timesheet where comp_code='" + Session["COMP_CODE"].ToString() + "' and client_Code='" + Session["CLIENT_CODE"].ToString() + "' and   month='" + txttodate.Text.Substring(0, 2) + "' and year='" + txttodate.Text.Substring(3) + "' and unit_code IN(" + unit_code + ") and flag = 0 ") == "")
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' First Upload Attendance Sheet  !!');", true);
                //    return;
                //}
                // upload_attendance_copy(document1_file);


                ///start vinod Merged 3 update queries 30/3/2020
                /// d.operation("Update pay_attendance_muster set flag = 1 where comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code IN(" + unit_code + ") and  emp_code in (" + ViewState["EMP_CODE"].ToString() + ") and month = '" + hidden_month.Value + "' and year = '" + hidden_year.Value + "'");
                // d.operation("Update pay_attendance_reject_master set flag = 1 where comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code IN(" + unit_code + ") and month = '" + hidden_month.Value + "' and year = '" + hidden_year.Value + "'");
                //  d.operation("update   pay_files_timesheet set  uploaded_by='" + Session["LOGIN_ID"].ToString() + "', uploaded_date=now() , flag = 0 , status = 'Approve By Admin', reject_status='0' where comp_code='" + Session["COMP_CODE"].ToString() + "' and client_Code='" + ddl_client.SelectedValue + "' and   month='" + txttodate.Text.Substring(0, 2) + "' and year='" + txttodate.Text.Substring(3) + "' and unit_code IN(" + unit_code + ")");
                // d.operation("delete from pay_attendance_muster where tot_days_present=0 and comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code IN(" + unit_code + ") and month = '" + hidden_month.Value + "' and year = '" + hidden_year.Value + "'");

                d.operation("Update pay_attendance_muster set  rm_bm_approval_flag='2', rm_bm_approval_status='Approve By BM',rm_bm_reject_reason ='' where comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code IN(" + unit_code + ") and  emp_code in (" + ViewState["EMP_CODE"].ToString() + ") and month = '" + hidden_month.Value + "' and year = '" + hidden_year.Value + "';update pay_files_timesheet set rm_bm_approval_flag='2', rm_bm_approval_status='Approve By BM', uploaded_by='" + Session["LOGIN_ID"].ToString() + "', uploaded_date=now(), reject_status='0' where comp_code='" + Session["COMP_CODE"].ToString() + "' and client_Code='" + Session["CLIENT_CODE"].ToString() + "' and   month=" + txttodate.Text.Substring(0, 2) + " and year=" + txttodate.Text.Substring(3) + " and unit_code IN(" + unit_code + ")");
                ///end vinod Merged 3 update queries 30/3/2020
            }
            else
            {
                d.operation("Update pay_attendance_muster set arrears_flag = 0 where comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code IN(" + unit_code + ") and month = '" + hidden_month.Value + "' and year = '" + hidden_year.Value + "'");
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attendance Approved Successfully !!');", true);
            // attendance_status();
            gv_attendace_load(function);
            txt_document1.Text = "";

            att_upload_panel.Visible = false;
            // Panel1.Visible = false;
            Panel6.Visible = false;
            Panel10.Visible = false;
            btn_save.Visible = false;
            btn_approve.Visible = false;
          
            btn_visibility.Visible = false;
            // btn_reject_gv.Visible = false;
            //txt_reject_reason_id.Visible = false;
        }

    }
    protected void btn_reject_gv_Click(object sender, EventArgs e)
    {

        hidtab.Value = "1";
        Panel_2.Visible = true;
        Notification_panel.Visible = false;
        try
        { ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true); }
        catch { }
        string function = where_function();
        string unit_code = "";


        unit_code = "'" + ddl_branch_name.SelectedValue + "'";
        string emp_code = "";
        if (ddl_rm_bm.SelectedValue != "ALL")
        {
            emp_code = "and rm_code='" + ddl_rm_bm.SelectedValue + "'";
        }
        else
        {
            emp_code = "";
        }
        int result = 0;
        if (txt_reject_reason.Text != "")
        {
            result = d.operation("Update pay_attendance_muster set  rm_bm_approval_flag='0', rm_bm_approval_status='Reject By BM',rm_bm_reject_reason ='" + txt_reject_reason.Text + "' where comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code IN(" + unit_code + ") and  emp_code in (" + ViewState["EMP_CODE"].ToString() + ") and month = '" + hidden_month.Value + "' and year = '" + hidden_year.Value + "';update pay_files_timesheet set rm_bm_approval_flag='2', rm_bm_approval_status='Approve By BM', uploaded_by='" + Session["LOGIN_ID"].ToString() + "', uploaded_date=now(), reject_status='0' where comp_code='" + Session["COMP_CODE"].ToString() + "' and client_Code='" + Session["CLIENT_CODE"].ToString() + "' and   month=" + txttodate.Text.Substring(0, 2) + " and year=" + txttodate.Text.Substring(3) + " and unit_code IN(" + unit_code + ")");
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Reject Reason !!');", true);
            return;
        }
        if (result != 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attendance Reject Successfully !!');", true);
            gv_attendace_load(function);
            txt_reject_reason.Text = "";

            att_upload_panel.Visible = false;
            // Panel1.Visible = false;
            Panel6.Visible = false;
            Panel10.Visible = false;
            btn_save.Visible = false;
            btn_approve.Visible = false;
            btn_visibility.Visible = false;
        }

    }
    protected void btn_attendance_upload_Click(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        string unit_code = "";
        //if (ddl_unitcode.SelectedValue == "ALL")
        //{
        //    unit_code = "select unit_code from pay_unit_master where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + Session["CLIENT_CODE"].ToString() + "' and  STATE_NAME  = '" + Session["state_name"].ToString() + "' and branch_status = '0' AND  unit_code  IN (SELECT DISTINCT ( unit_code ) FROM  pay_employee_master  WHERE '" + Session["comp_code"].ToString() + "' =  pay_employee_master . comp_code  AND  pay_employee_master . client_code  = '" + Session["CLIENT_CODE"].ToString() + "' and  client_wise_state  = '" + Session["state_name"].ToString() + "' " + function + " ) ";
        //}
        //else
        //{
        //Session["UNIT_CODE"] = ddl_unitcode.SelectedValue;
        //unit_code = "pay_unit_master.unit_code = '" +Session["UNIT_CODE"].ToString() + "'";
        unit_code = "'" + ddl_branch_name.SelectedValue + "'";
        // }




        string ot_applicable = d.getsinglestring("Select ot_applicable from pay_client_master where client_code = '" + Session["CLIENT_CODE"].ToString() + "' and comp_code = '" + Session["comp_code"].ToString() + "'");


        string flag = d.getsinglestring("select flag from pay_unit_master where comp_code='" + Session["comp_code"].ToString() + "' and  unit_code IN (" + unit_code + ") and client_code='" + Session["CLIENT_CODE"].ToString() + "'");

        if (flag == "0" || flag == "1" || flag == "")
        {
            string sql = "", pay_attendance_muster = "pay_attendance_muster";
            string daterange = "concat(upper(DATE_FORMAT(str_to_date('" + hidden_year.Value + "-" + hidden_month.Value + "-01','%Y-%m-%d'), '%D %b %Y')),' TO ',upper(DATE_FORMAT(LAST_DAY('" + hidden_year.Value + "-" + hidden_month.Value + "-01'), '%D %b %Y'))) as fromtodate";
            string start_date_common = get_start_date();

            string btn_attendance = "" + 1 + "";
            int month1 = int.Parse(hidden_month.Value);
            int year1 = int.Parse(hidden_year.Value);
            int monthdays = DateTime.DaysInMonth(year1, month1);
            int end_date1 = monthdays;
            int i = 0;
            //rahul  start
            //  string attendance = "";


            //string tempflag = d.getsinglestring("select  android_att_flag from pay_client_master where comp_code='" + Session["COMP_CODE"].ToString() + "' and client_code='" + ddl_client.SelectedValue.ToString() + "'");
            //string tempflag12 = d.getsinglestring("select  android_att_flag from pay_client_master where comp_code=(select comp_code from pay_employee_master where emp_code='" + Session["LOGIN_ID"].ToString() + "') and client_code=(select client_code from  pay_employee_master where emp_code='" + Session["LOGIN_ID"].ToString() + "')");

            string tempflag = d.getsinglestring("select  android_att_flag from pay_unit_master where comp_code='" + Session["COMP_CODE"].ToString() + "' and unit_code='" + ddl_branch_name.SelectedValue + "'");


            //if (tempflag == "yes")
            //{
            //    attendance = "";
            //}
            //end 
            if (ot_applicable == "1")
            {
                if (start_date_common != "" && start_date_common != "1")
                {
                    d.update_attendance(Session["COMP_CODE"].ToString(), Session["CLIENT_CODE"].ToString(), ddl_branch_name.SelectedValue, hidden_month.Value + "/" + hidden_year.Value, int.Parse(start_date_common), Session["state_name"].ToString());
                    //pay_attendance_muster = "pay_attendance_muster_diff pay_attendance_muster";
                    daterange = "concat(upper(DATE_FORMAT(str_to_date('" + ((int.Parse(hidden_month.Value) - 1) == 0 ? (int.Parse(hidden_year.Value) - 1).ToString() : hidden_year.Value) + "-" + ((int.Parse(hidden_month.Value) - 1) == 0 ? 12 : (int.Parse(hidden_month.Value) - 1)) + "-" + start_date_common + "','%Y-%m-%d'), '%D %b %Y')),' TO ',upper(DATE_FORMAT(str_to_date('" + hidden_year.Value + "-" + hidden_month.Value + "-" + (int.Parse(start_date_common) - 1) + "','%Y-%m-%d'), '%D %b %Y'))) as fromtodate";

                    //string ot_emp_code = d.getsinglestring("select emp_code from pay_ot_muster where emp_CODE='" + emp_code + "' AND MONTH = " + (int.Parse(hidden_month.Value) - 1) + " AND YEAR= " + hidden_year.Value);

                    int month = int.Parse(hidden_month.Value) - 1;
                    int year = int.Parse(hidden_year.Value);
                    if (month == 0) { month = 12; year = year - 1; }

                    // sql = "select (select client_name from pay_client_master where pay_client_master.client_code = pay_unit_master.client_code) as client_name,pay_unit_master.client_code,pay_unit_master.comp_code,concat(pay_unit_master.unit_add1,' , ',pay_unit_master.unit_city,' , ',pay_unit_master.state_name) as location , pay_unit_master.client_branch_code, pay_unit_master.unit_add2, " + daterange + ", pay_company_master.company_name, pay_company_master.address1, pay_company_master.PF_REG_NO, pay_company_master.company_pan_no, (select FIELD3 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'ESIC' and Field1=pay_company_master.state) as ESIC, (select FIELD2 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'GST' and client_Code is null) as GST, pay_employee_master.emp_name, pay_grade_master.grade_desc, date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date, " + d.get_calendar_days(int.Parse(start_date_common), hidden_month.Value + "/" + hidden_year.Value, 1) + "" + d.get_calendar_days(int.Parse(start_date_common), hidden_month.Value + "/" + hidden_year.Value, 3) + " pay_attendance_muster.tot_days_present,  pay_attendance_muster.tot_days_absent as absent,day(last_day(str_to_date('01/" + month + "/" + year + "','%d/%m/%Y'))) as 'total days',LocationHead_Name,LocationHead_mobileno,pay_ot_muster.TOT_OT from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code INNER JOIN pay_ot_muster ON pay_attendance_muster.emp_code = pay_ot_muster.emp_code AND pay_attendance_muster.comp_code = pay_ot_muster.comp_code AND pay_attendance_muster.UNIT_CODE = pay_ot_muster.UNIT_CODE and pay_attendance_muster.MONTH = pay_ot_muster.MONTH and pay_attendance_muster.YEAR = pay_ot_muster.YEAR left join pay_attendance_muster t2 on pay_attendance_muster.Year = t2.year and pay_attendance_muster.COMP_CODE = t2.COMP_CODE and pay_attendance_muster.UNIT_CODE = t2.UNIT_CODE and pay_attendance_muster.EMP_CODE = t2.EMP_CODE and t2.month = " + (int.Parse(hidden_month.Value) - 1) + " left outer join pay_ot_muster t3 on pay_ot_muster.YEAR = t3.YEAR and pay_ot_muster.UNIT_CODE = t3.UNIT_CODE and pay_ot_muster.EMP_CODE = t3.EMP_CODE and pay_ot_muster.COMP_CODE = t3.COMP_CODE AND t3.month = " + (int.Parse(hidden_month.Value) - 1) + " where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code = '" + ddl_unitcode.SelectedValue + "'  and  pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "'  and pay_ot_muster.month = '" + hidden_month.Value + "'  and pay_attendance_muster.tot_days_present > 0  and (str_to_date('" + hidden_year.Value + "-" + hidden_month.Value + "-" + (int.Parse(start_date_common) - 1) + "','%Y-%m-%d') >= pay_employee_master.joining_date and if(left_date is null,now(),left_date) >= str_to_date('" + hidden_year.Value + "-" + (int.Parse(hidden_month.Value) - 1) + "-" + start_date_common + "','%Y-%m-%d')) ORDER BY pay_employee_master.EMP_CODE";

                    sql = "select (select client_name from pay_client_master where pay_client_master.client_code = pay_unit_master.client_code) as client_name,pay_unit_master.client_code,pay_unit_master.comp_code,concat(pay_unit_master.unit_add1,' , ',pay_unit_master.unit_city,' , ',pay_unit_master.state_name) as location , pay_unit_master.client_branch_code, pay_unit_master.unit_add2, " + daterange + ", pay_company_master.company_name, pay_company_master.address1, pay_company_master.PF_REG_NO, pay_company_master.company_pan_no, (select FIELD3 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'ESIC' and Field1=pay_company_master.state) as ESIC, (select FIELD2 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'GST' and client_Code is null) as GST, pay_employee_master.emp_name, pay_grade_master.grade_desc, date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date, " + d.get_calendar_days(int.Parse(start_date_common), hidden_month.Value + "/" + hidden_year.Value, 1, 1) + "" + d.get_calendar_days(int.Parse(start_date_common), hidden_month.Value + "/" + hidden_year.Value, 3, 1) + " pay_attendance_muster.tot_days_present,  pay_attendance_muster.tot_days_absent as absent,day(last_day(str_to_date('01/" + month + "/" + year + "','%d/%m/%Y'))) as 'total days',LocationHead_Name,LocationHead_mobileno,pay_ot_muster.TOT_OT from pay_employee_master LEFT JOIN pay_attendance_muster ON pay_attendance_muster.emp_code = pay_employee_master.emp_code AND pay_attendance_muster.comp_code = pay_employee_master.comp_code  AND pay_attendance_muster.month =  '" + hidden_month.Value + "'   AND pay_attendance_muster.Year = '" + hidden_year.Value + "'   AND pay_attendance_muster.tot_days_present > 0  INNER JOIN pay_unit_master ON pay_employee_master.unit_code = pay_unit_master.unit_code AND pay_employee_master.comp_code = pay_unit_master.comp_code   left JOIN pay_grade_master ON pay_unit_master.comp_code = pay_grade_master.comp_code AND pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE  INNER JOIN pay_company_master ON pay_unit_master.comp_code = pay_company_master.comp_code  LEFT JOIN pay_ot_muster ON  pay_attendance_muster.emp_code = pay_ot_muster.emp_code AND pay_attendance_muster.comp_code = pay_ot_muster.comp_code  AND pay_attendance_muster.UNIT_CODE = pay_ot_muster.UNIT_CODE  AND pay_attendance_muster.MONTH = pay_ot_muster.MONTH  AND pay_attendance_muster.YEAR = pay_ot_muster.YEAR  AND pay_ot_muster.month =  '" + hidden_month.Value + "'  LEFT JOIN pay_attendance_muster t2   ON " + year + "= t2.year AND pay_company_master.COMP_CODE = t2.COMP_CODE  AND pay_unit_master.UNIT_CODE = t2.UNIT_CODE AND pay_employee_master.EMP_CODE = t2.EMP_CODE  AND t2.month ='" + month + "'  AND t2.tot_days_present > 0 LEFT OUTER JOIN pay_ot_muster t3   ON " + year + " = t3.YEAR  AND pay_unit_master.UNIT_CODE = t3.UNIT_CODE AND pay_employee_master.EMP_CODE = t3.EMP_CODE AND pay_company_master.COMP_CODE = t3.COMP_CODE   AND t3.month = '" + month + "' WHERE pay_company_master.comp_code =  '" + Session["comp_code"].ToString() + "'  AND pay_unit_master.unit_code IN( " + unit_code + ") AND pay_attendance_muster.month =  '" + hidden_month.Value + "'   AND pay_attendance_muster.Year = '" + hidden_year.Value + "' ORDER BY pay_employee_master.emp_name";
                }
                else
                {
                    sql = "select (select client_name from pay_client_master where pay_client_master.client_code = pay_unit_master.client_code) as client_name,pay_unit_master.client_code,pay_unit_master.comp_code,concat(pay_unit_master.unit_add1,' , ',pay_unit_master.unit_city,' , ',pay_unit_master.state_name) as location , pay_unit_master.client_branch_code, pay_unit_master.unit_add2, " + daterange + ", pay_company_master.company_name, pay_company_master.address1, pay_company_master.PF_REG_NO, pay_company_master.company_pan_no, (select FIELD3 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'ESIC' and Field1=pay_company_master.state) as ESIC, (select FIELD2 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'GST' and client_Code is null) as GST, pay_employee_master.emp_name, pay_grade_master.grade_desc, date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date, case when DAY01 = '0' then 'A' else DAY01 end as DAY01, case when DAY02 = '0' then 'A' else DAY02 end as DAY02, case when DAY03 = '0' then 'A' else DAY03 end as DAY03, case when DAY04 = '0' then 'A' else DAY04 end as DAY04, case when DAY05 = '0' then 'A' else DAY05 end as DAY05, case when DAY06 = '0' then 'A' else DAY06 end as DAY06, case when DAY07 = '0' then 'A' else DAY07 end as DAY07, case when DAY08 = '0' then 'A' else DAY08 end as DAY08, case when DAY09 = '0' then 'A' else DAY09 end as DAY09, case when DAY10 = '0' then 'A' else DAY10 end as DAY10, case when DAY11 = '0' then 'A' else DAY11 end as DAY11, case when DAY12 = '0' then 'A' else DAY12 end as DAY12, case when DAY13 = '0' then 'A' else DAY13 end as DAY13, case when DAY14 = '0' then 'A' else DAY14 end as DAY14, case when DAY15 = '0' then 'A' else DAY15 end as DAY15, case when DAY16 = '0' then 'A' else DAY16 end as DAY16, case when DAY17 = '0' then 'A' else DAY17 end as DAY17, case when DAY18 = '0' then 'A' else DAY18 end as DAY18, case when DAY19 = '0' then 'A' else DAY19 end as DAY19, case when DAY20 = '0' then 'A' else DAY20 end as DAY20, case when DAY21 = '0' then 'A' else DAY21 end as DAY21, case when DAY22 = '0' then 'A' else DAY22 end as DAY22, case when DAY23 = '0' then 'A' else DAY23 end as DAY23, case when DAY24 = '0' then 'A' else DAY24 end as DAY24, case when DAY25 = '0' then 'A' else DAY25 end as DAY25, case when DAY26 = '0' then 'A' else DAY26 end as DAY26, case when DAY27 = '0' then 'A' else DAY27 end as DAY27, case when DAY28 = '0' then 'A' else DAY28 end as DAY28, case when DAY29 = '0' then 'A' else DAY29 end as DAY29, case when DAY30 = '0' then 'A' else DAY30 end as DAY30, case when DAY31 = '0' then 'A' else DAY31 end as DAY31,OT_DAY01 , OT_DAY02 , OT_DAY03 , OT_DAY04 , OT_DAY05 , OT_DAY06 , OT_DAY07 , OT_DAY08 , OT_DAY09 , OT_DAY10 , OT_DAY11 , OT_DAY12 , OT_DAY13 , OT_DAY14 , OT_DAY15 , OT_DAY16 , OT_DAY17 , OT_DAY18 , OT_DAY19 , OT_DAY20 , OT_DAY21 , OT_DAY22 , OT_DAY23 , OT_DAY24 , OT_DAY25 , OT_DAY26 , OT_DAY27 , OT_DAY28 , OT_DAY29 , OT_DAY30 , OT_DAY31,TOT_OT, pay_attendance_muster.tot_days_present,pay_attendance_muster.tot_days_absent AS 'absent', DAY(LAST_DAY('" + hidden_year.Value + "-" + hidden_month.Value + "-1')) AS 'total days',LocationHead_Name,LocationHead_mobileno from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code LEFT JOIN pay_ot_muster ON pay_attendance_muster.emp_code = pay_ot_muster.emp_code AND pay_attendance_muster.comp_code = pay_ot_muster.comp_code AND pay_attendance_muster.UNIT_CODE = pay_ot_muster.UNIT_CODE and pay_attendance_muster.MONTH = pay_ot_muster.MONTH and pay_attendance_muster.YEAR = pay_ot_muster.YEAR where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code IN( " + unit_code + ") and pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "' ORDER BY pay_employee_master.emp_name";
                }

                i = 1;
            }
            else
            {

                if (start_date_common != "" && start_date_common != "1")
                {
                    d.update_attendance(Session["COMP_CODE"].ToString(), Session["CLIENT_CODE"].ToString(), ddl_branch_name.SelectedValue, hidden_month.Value + "/" + hidden_year.Value, int.Parse(start_date_common), Session["state_name"].ToString());
                    //pay_attendance_muster = "pay_attendance_muster_diff pay_attendance_muster";
                    daterange = "concat(upper(DATE_FORMAT(str_to_date('" + hidden_year.Value + "-" + (int.Parse(hidden_month.Value) - 1) + "-" + start_date_common + "','%Y-%m-%d'), '%D %b %Y')),' TO ',upper(DATE_FORMAT(str_to_date('" + hidden_year.Value + "-" + hidden_month.Value + "-" + (int.Parse(start_date_common) - 1) + "','%Y-%m-%d'), '%D %b %Y'))) as fromtodate";

                    if (tempflag == "yes")
                    {
                        sql = "";
                        ot_flag1 = 1;
                        string get_otday = d.get_calendar_days(int.Parse(start_date_common), hidden_month.Value + "/" + hidden_year.Value, 4, 1);
                        if (!get_otday.Contains("OT_DAILY_DAY31"))
                        {
                            get_otday = get_otday + " 0 as 'OT_DAILY_DAY31',";
                        }
                        if (!get_otday.Contains("OT_DAILY_DAY30"))
                        {
                            get_otday = get_otday + " 0 as 'OT_DAY30',";
                        }
                        if (!get_otday.Contains("OT_DAILY_DAY29"))
                        {
                            get_otday = get_otday + " 0 as 'OT_DAILY_DAY29',";
                        }
                        // sql = "select (select client_name from pay_client_master where pay_client_master.client_code = pay_unit_master.client_code) as client_name,pay_unit_master.client_code,pay_unit_master.comp_code,concat(pay_unit_master.unit_add1,' , ',pay_unit_master.unit_city,' , ',pay_unit_master.state_name) as location , pay_unit_master.client_branch_code, pay_unit_master.unit_add2, " + daterange + ", pay_company_master.company_name, pay_company_master.address1, pay_company_master.PF_REG_NO, pay_company_master.company_pan_no, (select FIELD3 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'ESIC' and Field1=pay_company_master.state) as ESIC, (select FIELD2 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'GST' and client_Code is null) as GST, pay_employee_master.emp_name, pay_grade_master.grade_desc, date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date," + d.get_calendar_days(int.Parse(start_date_common), hidden_month.Value + "/" + hidden_year.Value, 1, 1) + " " + get_otday + " pay_attendance_muster.tot_days_present,  pay_attendance_muster.tot_days_absent as absent,pay_attendance_muster.tot_working_days as 'total days',LocationHead_Name,LocationHead_mobileno,  IFNULL(`pay_daily_ot_muster`.`TOTAL_OT`, 0)  AS 'TOTAL_OT' from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code inner join pay_daily_ot_muster on  pay_daily_ot_muster . emp_code  =  pay_employee_master . emp_code  AND  pay_daily_ot_muster . comp_code  =  pay_employee_master . comp_code  left join pay_attendance_muster t2 on  t2.year = " + (int.Parse(hidden_month.Value) == 1 ? int.Parse(hidden_year.Value) - 1 : int.Parse(hidden_year.Value)) + "  and pay_employee_master.COMP_CODE = t2.COMP_CODE and pay_employee_master.UNIT_CODE = t2.UNIT_CODE and pay_employee_master.EMP_CODE = t2.EMP_CODE and t2.month = " + (int.Parse(hidden_month.Value) == 1 ? 12 : int.Parse(hidden_month.Value) - 1) + " LEFT JOIN `pay_daily_ot_muster` t4 ON `t4`.`year` = " + (int.Parse(hidden_month.Value) == 1 ? int.Parse(hidden_year.Value) - 1 : int.Parse(hidden_year.Value)) + "  AND `pay_employee_master`.`COMP_CODE` = `t4`.`COMP_CODE` AND `pay_employee_master`.`UNIT_CODE` = `t4`.`UNIT_CODE` AND `pay_employee_master`.`EMP_CODE` = `t4`.`EMP_CODE` AND `t4`.`month` = " + (int.Parse(hidden_month.Value) == 1 ? 12 : int.Parse(hidden_month.Value) - 1) + " where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code IN (" + unit_code + ")  and  pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "' " + attendance + " ORDER BY pay_employee_master.EMP_CODE";
                        sql = "select (select client_name from pay_client_master where pay_client_master.client_code = pay_unit_master.client_code) as client_name,pay_unit_master.client_code,pay_unit_master.comp_code,concat(pay_unit_master.unit_add1,' , ',pay_unit_master.unit_city,' , ',pay_unit_master.state_name) as location , pay_unit_master.client_branch_code, pay_unit_master.unit_add2, " + daterange + ", pay_company_master.company_name, pay_company_master.address1, pay_company_master.PF_REG_NO, pay_company_master.company_pan_no, (select FIELD3 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'ESIC' and Field1=pay_company_master.state) as ESIC, (select FIELD2 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'GST' and client_Code is null) as GST, pay_employee_master.emp_name, pay_grade_master.grade_desc, date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date," + d.get_calendar_days(int.Parse(start_date_common), hidden_month.Value + "/" + hidden_year.Value, 1, 1) + " " + get_otday + " pay_attendance_muster.tot_days_present,  pay_attendance_muster.tot_days_absent as absent,pay_attendance_muster.tot_working_days as 'total days',LocationHead_Name,LocationHead_mobileno, (IFNULL(`pay_daily_ot_muster`.`TOTAL_OT`, 0)+IFNULL(`t4`.`TOTAL_OT`, 0))  AS 'TOTAL_OT' from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code inner join pay_daily_ot_muster on  pay_daily_ot_muster . emp_code  =  pay_employee_master . emp_code  AND  pay_daily_ot_muster . comp_code  =  pay_employee_master . comp_code  left join pay_attendance_muster t2 on  t2.year = " + (int.Parse(hidden_month.Value) == 1 ? int.Parse(hidden_year.Value) - 1 : int.Parse(hidden_year.Value)) + "  and pay_employee_master.COMP_CODE = t2.COMP_CODE and pay_employee_master.UNIT_CODE = t2.UNIT_CODE and pay_employee_master.EMP_CODE = t2.EMP_CODE and t2.month = " + (int.Parse(hidden_month.Value) == 1 ? 12 : int.Parse(hidden_month.Value) - 1) + " LEFT JOIN `pay_daily_ot_muster` t4 ON `t4`.`year` = " + (int.Parse(hidden_month.Value) == 1 ? int.Parse(hidden_year.Value) - 1 : int.Parse(hidden_year.Value)) + "  AND `pay_employee_master`.`COMP_CODE` = `t4`.`COMP_CODE` AND `pay_employee_master`.`UNIT_CODE` = `t4`.`UNIT_CODE` AND `pay_employee_master`.`EMP_CODE` = `t4`.`EMP_CODE` AND `t4`.`month` = " + (int.Parse(hidden_month.Value) == 1 ? 12 : int.Parse(hidden_month.Value) - 1) + " where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code IN (" + unit_code + ")  and  pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "' group by pay_employee_master.emp_code ORDER BY pay_employee_master.emp_name";
                    }
                    else
                    {

                        //555555

                        sql = "select (select client_name from pay_client_master where pay_client_master.client_code = pay_unit_master.client_code) as client_name,pay_unit_master.client_code,pay_unit_master.comp_code,concat(pay_unit_master.unit_add1,' , ',pay_unit_master.unit_city,' , ',pay_unit_master.state_name) as location , pay_unit_master.client_branch_code, pay_unit_master.unit_add2, " + daterange + ", pay_company_master.company_name, pay_company_master.address1, pay_company_master.PF_REG_NO, pay_company_master.company_pan_no, (select FIELD3 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'ESIC' and Field1=pay_company_master.state) as ESIC, (select FIELD2 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'GST' and client_Code is null) as GST,pay_employee_master.emp_code, pay_employee_master.emp_name, pay_grade_master.grade_desc, date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date, " + d.get_calendar_days(int.Parse(start_date_common), hidden_month.Value + "/" + hidden_year.Value, 1, 1) + " pay_attendance_muster.tot_days_present,  pay_attendance_muster.tot_days_absent as absent,pay_attendance_muster.tot_working_days as 'total days',LocationHead_Name,LocationHead_mobileno from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code left join pay_attendance_muster t2 on  t2.year = " + (int.Parse(hidden_month.Value) == 1 ? int.Parse(hidden_year.Value) - 1 : int.Parse(hidden_year.Value)) + " and pay_employee_master.COMP_CODE = t2.COMP_CODE and pay_employee_master.UNIT_CODE = t2.UNIT_CODE and pay_employee_master.EMP_CODE = t2.EMP_CODE and t2.month = " + (int.Parse(hidden_month.Value) == 1 ? 12 : int.Parse(hidden_month.Value) - 1) + " where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code IN (" + unit_code + ")  and  pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "' ORDER BY pay_employee_master.emp_name";

                        // sql = "select  date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date, " + d.get_calendar_days(int.Parse(start_date_common), hidden_month.Value + "/" + hidden_year.Value, 1, 1) + " pay_attendance_muster.tot_days_present, from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code left join pay_attendance_muster t2 on  t2.year = " + (int.Parse(hidden_month.Value) == 1 ? int.Parse(hidden_year.Value) - 1 : int.Parse(hidden_year.Value)) + " and pay_employee_master.COMP_CODE = t2.COMP_CODE and pay_employee_master.UNIT_CODE = t2.UNIT_CODE and pay_employee_master.EMP_CODE = t2.EMP_CODE and t2.month = " + (int.Parse(hidden_month.Value) == 1 ? 12 : int.Parse(hidden_month.Value) - 1) + " where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code IN (" + unit_code + ")  and  pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "' " + attendance + " ORDER BY pay_employee_master.emp_name";
                    }


                }
                // attendaces 21-20 cycle end and 1-31 days satrt
                else
                {
                    //sql = "select (select client_name from pay_client_master where pay_client_master.client_code = pay_unit_master.client_code) as client_name,pay_unit_master.client_code,pay_unit_master.comp_code,concat(pay_unit_master.unit_add1,' , ',pay_unit_master.unit_city,' , ',pay_unit_master.state_name) as location , pay_unit_master.client_branch_code, pay_unit_master.unit_add2, " + daterange + ", pay_company_master.company_name, pay_company_master.address1, pay_company_master.PF_REG_NO, pay_company_master.company_pan_no, (select FIELD3 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'ESIC' and Field1=pay_company_master.state) as ESIC, (select FIELD2 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'GST' and client_Code is null) as GST, pay_employee_master.emp_name, pay_grade_master.grade_desc, date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date, case when DAY01 = '0' then 'A' else DAY01 end as DAY01, case when DAY02 = '0' then 'A' else DAY02 end as DAY02, case when DAY03 = '0' then 'A' else DAY03 end as DAY03, case when DAY04 = '0' then 'A' else DAY04 end as DAY04, case when DAY05 = '0' then 'A' else DAY05 end as DAY05, case when DAY06 = '0' then 'A' else DAY06 end as DAY06, case when DAY07 = '0' then 'A' else DAY07 end as DAY07, case when DAY08 = '0' then 'A' else DAY08 end as DAY08, case when DAY09 = '0' then 'A' else DAY09 end as DAY09, case when DAY10 = '0' then 'A' else DAY10 end as DAY10, case when DAY11 = '0' then 'A' else DAY11 end as DAY11, case when DAY12 = '0' then 'A' else DAY12 end as DAY12, case when DAY13 = '0' then 'A' else DAY13 end as DAY13, case when DAY14 = '0' then 'A' else DAY14 end as DAY14, case when DAY15 = '0' then 'A' else DAY15 end as DAY15, case when DAY16 = '0' then 'A' else DAY16 end as DAY16, case when DAY17 = '0' then 'A' else DAY17 end as DAY17, case when DAY18 = '0' then 'A' else DAY18 end as DAY18, case when DAY19 = '0' then 'A' else DAY19 end as DAY19, case when DAY20 = '0' then 'A' else DAY20 end as DAY20, case when DAY21 = '0' then 'A' else DAY21 end as DAY21, case when DAY22 = '0' then 'A' else DAY22 end as DAY22, case when DAY23 = '0' then 'A' else DAY23 end as DAY23, case when DAY24 = '0' then 'A' else DAY24 end as DAY24, case when DAY25 = '0' then 'A' else DAY25 end as DAY25, case when DAY26 = '0' then 'A' else DAY26 end as DAY26, case when DAY27 = '0' then 'A' else DAY27 end as DAY27, case when DAY28 = '0' then 'A' else DAY28 end as DAY28, case when DAY29 = '0' then 'A' else DAY29 end as DAY29, case when DAY30 = '0' then 'A' else DAY30 end as DAY30, case when DAY31 = '0' then 'A' else DAY31 end as DAY31, tot_days_present, tot_days_absent as absent,DAY(LAST_DAY('" + hidden_year.Value + "-" + hidden_month.Value + "-1')) as 'total days',LocationHead_Name,LocationHead_mobileno from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code IN (" + unit_code + ") and pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "' " + attendance + " ORDER BY pay_employee_master.EMP_CODE";
                    daterange = "concat(upper(DATE_FORMAT(str_to_date('" + hidden_year.Value + "-" + (int.Parse(hidden_month.Value)) + "-" + start_date_common + "','%Y-%m-%d'), '%D %b %Y')),' TO ',upper(DATE_FORMAT(str_to_date('" + hidden_year.Value + "-" + hidden_month.Value + "-" + end_date1 + "','%Y-%m-%d'), '%D %b %Y'))) as fromtodate";

                    // sql = "select (select client_name from pay_client_master where pay_client_master.client_code = pay_unit_master.client_code) as client_name,pay_unit_master.client_code,pay_unit_master.comp_code,concat(pay_unit_master.unit_add1,' , ',pay_unit_master.unit_city,' , ',pay_unit_master.state_name) as location , pay_unit_master.client_branch_code, pay_unit_master.unit_add2, " + daterange + ", pay_company_master.company_name, pay_company_master.address1, pay_company_master.PF_REG_NO, pay_company_master.company_pan_no, (select FIELD3 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'ESIC' and Field1=pay_company_master.state) as ESIC, (select FIELD2 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'GST' and client_Code is null) as GST, pay_employee_master.emp_name, pay_grade_master.grade_desc, date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date, case when DAY01 = '0' then 'A' else DAY01 end as DAY01, case when DAY02 = '0' then 'A' else DAY02 end as DAY02, case when DAY03 = '0' then 'A' else DAY03 end as DAY03, case when DAY04 = '0' then 'A' else DAY04 end as DAY04, case when DAY05 = '0' then 'A' else DAY05 end as DAY05, case when DAY06 = '0' then 'A' else DAY06 end as DAY06, case when DAY07 = '0' then 'A' else DAY07 end as DAY07, case when DAY08 = '0' then 'A' else DAY08 end as DAY08, case when DAY09 = '0' then 'A' else DAY09 end as DAY09, case when DAY10 = '0' then 'A' else DAY10 end as DAY10, case when DAY11 = '0' then 'A' else DAY11 end as DAY11, case when DAY12 = '0' then 'A' else DAY12 end as DAY12, case when DAY13 = '0' then 'A' else DAY13 end as DAY13, case when DAY14 = '0' then 'A' else DAY14 end as DAY14, case when DAY15 = '0' then 'A' else DAY15 end as DAY15, case when DAY16 = '0' then 'A' else DAY16 end as DAY16, case when DAY17 = '0' then 'A' else DAY17 end as DAY17, case when DAY18 = '0' then 'A' else DAY18 end as DAY18, case when DAY19 = '0' then 'A' else DAY19 end as DAY19, case when DAY20 = '0' then 'A' else DAY20 end as DAY20, case when DAY21 = '0' then 'A' else DAY21 end as DAY21, case when DAY22 = '0' then 'A' else DAY22 end as DAY22, case when DAY23 = '0' then 'A' else DAY23 end as DAY23, case when DAY24 = '0' then 'A' else DAY24 end as DAY24, case when DAY25 = '0' then 'A' else DAY25 end as DAY25, case when DAY26 = '0' then 'A' else DAY26 end as DAY26, case when DAY27 = '0' then 'A' else DAY27 end as DAY27, case when DAY28 = '0' then 'A' else DAY28 end as DAY28, case when DAY29 = '0' then 'A' else DAY29 end as DAY29, case when DAY30 = '0' then 'A' else DAY30 end as DAY30, case when DAY31 = '0' then 'A' else DAY31 end as DAY31, pay_attendance_muster. tot_days_present ,pay_attendance_muster. tot_days_absent  AS 'absent',DAY(LAST_DAY('" + hidden_year.Value + "-" + hidden_month.Value + "-1')) as 'total days',LocationHead_Name,LocationHead_mobileno from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code inner join pay_daily_ot_muster on  pay_daily_ot_muster . emp_code  =  pay_employee_master . emp_code  AND  pay_daily_ot_muster . comp_code  =  pay_employee_master . comp_code  where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code = '" + ddl_unitcode.SelectedValue + "' and pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "' " + attendance + " ORDER BY pay_employee_master.EMP_CODE";
                    //if (((Session["comp_code"].ToString() == "C01") && (ddl_unitcode.SelectedValue == "U951")) || ((Session["comp_code"].ToString() == "C02") && (ddl_unitcode.SelectedValue == "U1036")))
                    if (tempflag == "yes")
                    {
                        sql = "";
                        ot_flag1 = 1;
                        //sql = "select (select client_name from pay_client_master where pay_client_master.client_code = pay_unit_master.client_code) as client_name,pay_unit_master.client_code,pay_unit_master.comp_code,concat(pay_unit_master.unit_add1,' , ',pay_unit_master.unit_city,' , ',pay_unit_master.state_name) as location , pay_unit_master.client_branch_code, pay_unit_master.unit_add2, " + daterange + ", pay_company_master.company_name, pay_company_master.address1, pay_company_master.PF_REG_NO, pay_company_master.company_pan_no, (select FIELD3 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'ESIC' and Field1=pay_company_master.state) as ESIC, (select FIELD2 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'GST' and client_Code is null) as GST, pay_employee_master.emp_name, pay_grade_master.grade_desc, date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date, case when DAY01 = '0' then 'A' else DAY01 end as DAY01, case when DAY02 = '0' then 'A' else DAY02 end as DAY02, case when DAY03 = '0' then 'A' else DAY03 end as DAY03, case when DAY04 = '0' then 'A' else DAY04 end as DAY04, case when DAY05 = '0' then 'A' else DAY05 end as DAY05, case when DAY06 = '0' then 'A' else DAY06 end as DAY06, case when DAY07 = '0' then 'A' else DAY07 end as DAY07, case when DAY08 = '0' then 'A' else DAY08 end as DAY08, case when DAY09 = '0' then 'A' else DAY09 end as DAY09, case when DAY10 = '0' then 'A' else DAY10 end as DAY10, case when DAY11 = '0' then 'A' else DAY11 end as DAY11, case when DAY12 = '0' then 'A' else DAY12 end as DAY12, case when DAY13 = '0' then 'A' else DAY13 end as DAY13, case when DAY14 = '0' then 'A' else DAY14 end as DAY14, case when DAY15 = '0' then 'A' else DAY15 end as DAY15, case when DAY16 = '0' then 'A' else DAY16 end as DAY16, case when DAY17 = '0' then 'A' else DAY17 end as DAY17, case when DAY18 = '0' then 'A' else DAY18 end as DAY18, case when DAY19 = '0' then 'A' else DAY19 end as DAY19, case when DAY20 = '0' then 'A' else DAY20 end as DAY20, case when DAY21 = '0' then 'A' else DAY21 end as DAY21, case when DAY22 = '0' then 'A' else DAY22 end as DAY22, case when DAY23 = '0' then 'A' else DAY23 end as DAY23, case when DAY24 = '0' then 'A' else DAY24 end as DAY24, case when DAY25 = '0' then 'A' else DAY25 end as DAY25, case when DAY26 = '0' then 'A' else DAY26 end as DAY26, case when DAY27 = '0' then 'A' else DAY27 end as DAY27, case when DAY28 = '0' then 'A' else DAY28 end as DAY28, case when DAY29 = '0' then 'A' else DAY29 end as DAY29, case when DAY30 = '0' then 'A' else DAY30 end as DAY30, case when DAY31 = '0' then 'A' else DAY31 end as DAY31, pay_attendance_muster. tot_days_present ,pay_attendance_muster. tot_days_absent  AS 'absent',DAY(LAST_DAY('" + hidden_year.Value + "-" + hidden_month.Value + "-1')) as 'total days',LocationHead_Name,LocationHead_mobileno,SUBSTR(sec_to_time( OT_DAILY_DAY01 ),1,8) as ot_daily_day01,SUBSTR(sec_to_time( OT_DAILY_DAY02 ),1,8) as ot_daily_day02,SUBSTR(sec_to_time( OT_DAILY_DAY03 ),1,8) as ot_daily_day03,SUBSTR(sec_to_time( OT_DAILY_DAY04 ),1,8) as ot_daily_day04,SUBSTR(sec_to_time( OT_DAILY_DAY05 ),1,8) as ot_daily_day05,SUBSTR(sec_to_time( OT_DAILY_DAY06 ),1,8) as ot_daily_day06,SUBSTR(sec_to_time( OT_DAILY_DAY07 ),1,8) as ot_daily_day07,SUBSTR(sec_to_time( OT_DAILY_DAY08 ),1,8) as ot_daily_day08,SUBSTR(sec_to_time( OT_DAILY_DAY09 ),1,8) as ot_daily_day09,SUBSTR(sec_to_time( OT_DAILY_DAY10 ),1,8) as ot_daily_day10,SUBSTR(sec_to_time( OT_DAILY_DAY11 ),1,8) as ot_daily_day11,SUBSTR(sec_to_time( OT_DAILY_DAY12 ),1,8) as ot_daily_day12,SUBSTR(sec_to_time( OT_DAILY_DAY13 ),1,8) as ot_daily_day13,SUBSTR(sec_to_time( OT_DAILY_DAY14 ),1,8) as ot_daily_day14,SUBSTR(sec_to_time( OT_DAILY_DAY15 ),1,8) as ot_daily_day15,SUBSTR(sec_to_time( OT_DAILY_DAY16 ),1,8) as ot_daily_day16,SUBSTR(sec_to_time( OT_DAILY_DAY17 ),1,8) as ot_daily_day17,SUBSTR(sec_to_time( OT_DAILY_DAY18 ),1,8) as ot_daily_day18,SUBSTR(sec_to_time( OT_DAILY_DAY19 ),1,8) as ot_daily_day19,SUBSTR(sec_to_time( OT_DAILY_DAY20 ),1,8) as ot_daily_day20,SUBSTR(sec_to_time( OT_DAILY_DAY21 ),1,8) as ot_daily_day21,SUBSTR(sec_to_time( OT_DAILY_DAY22 ),1,8) as ot_daily_day22,SUBSTR(sec_to_time( OT_DAILY_DAY23 ),1,8) as ot_daily_day23,SUBSTR(sec_to_time( OT_DAILY_DAY24 ),1,8) as ot_daily_day24,SUBSTR(sec_to_time( OT_DAILY_DAY25 ),1,8) as ot_daily_day25,SUBSTR(sec_to_time( OT_DAILY_DAY26 ),1,8) as ot_daily_day26,SUBSTR(sec_to_time( OT_DAILY_DAY27 ),1,8) as ot_daily_day27,SUBSTR(sec_to_time( OT_DAILY_DAY28 ),1,8) as ot_daily_day28,SUBSTR(sec_to_time( OT_DAILY_DAY29 ),1,8) as ot_daily_day29,SUBSTR(sec_to_time( OT_DAILY_DAY30 ),1,8) as ot_daily_day30,SUBSTR(sec_to_time( OT_DAILY_DAY31 ),1,8) as ot_daily_day31,SUBSTR(sec_to_time(  TOTAL_OT  ),1,8) as  TOTAL_OT   from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code inner join pay_daily_ot_muster on  pay_daily_ot_muster . emp_code  =  pay_employee_master . emp_code  AND  pay_daily_ot_muster . comp_code  =  pay_employee_master . comp_code  where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code = '" + ddl_unitcode.SelectedValue + "' and pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "' " + attendance + " ORDER BY pay_employee_master.EMP_CODE";
                        sql = "SELECT pay_employee_master.emp_code, CASE WHEN `DAY01` = '0' THEN 'A' ELSE `DAY01` END AS 'DAY01', CASE WHEN `DAY02` = '0' THEN 'A' ELSE `DAY02` END AS 'DAY02', CASE WHEN `DAY03` = '0' THEN 'A' ELSE `DAY03` END AS 'DAY03', CASE WHEN `DAY04` = '0' THEN 'A' ELSE `DAY04` END AS 'DAY04', CASE WHEN `DAY05` = '0' THEN 'A' ELSE `DAY05` END AS 'DAY05', CASE WHEN `DAY06` = '0' THEN 'A' ELSE `DAY06` END AS 'DAY06', CASE WHEN `DAY07` = '0' THEN 'A' ELSE `DAY07` END AS 'DAY07', CASE WHEN `DAY08` = '0' THEN 'A' ELSE `DAY08` END AS 'DAY08', CASE WHEN `DAY09` = '0' THEN 'A' ELSE `DAY09` END AS 'DAY09', CASE WHEN `DAY10` = '0' THEN 'A' ELSE `DAY10` END AS 'DAY10', CASE WHEN `DAY11` = '0' THEN 'A' ELSE `DAY11` END AS 'DAY11', CASE WHEN `DAY12` = '0' THEN 'A' ELSE `DAY12` END AS 'DAY12', CASE WHEN `DAY13` = '0' THEN 'A' ELSE `DAY13` END AS 'DAY13', CASE WHEN `DAY14` = '0' THEN 'A' ELSE `DAY14` END AS 'DAY14', CASE WHEN `DAY15` = '0' THEN 'A' ELSE `DAY15` END AS 'DAY15', CASE WHEN `DAY16` = '0' THEN 'A' ELSE `DAY16` END AS 'DAY16', CASE WHEN `DAY17` = '0' THEN 'A' ELSE `DAY17` END AS 'DAY17', CASE WHEN `DAY18` = '0' THEN 'A' ELSE `DAY18` END AS 'DAY18', CASE WHEN `DAY19` = '0' THEN 'A' ELSE `DAY19` END AS 'DAY19', CASE WHEN `DAY20` = '0' THEN 'A' ELSE `DAY20` END AS 'DAY20', CASE WHEN `DAY21` = '0' THEN 'A' ELSE `DAY21` END AS 'DAY21', CASE WHEN `DAY22` = '0' THEN 'A' ELSE `DAY22` END AS 'DAY22', CASE WHEN `DAY23` = '0' THEN 'A' ELSE `DAY23` END AS 'DAY23', CASE WHEN `DAY24` = '0' THEN 'A' ELSE `DAY24` END AS 'DAY24', CASE WHEN `DAY25` = '0' THEN 'A' ELSE `DAY25` END AS 'DAY25', CASE WHEN `DAY26` = '0' THEN 'A' ELSE `DAY26` END AS 'DAY26', CASE WHEN `DAY27` = '0' THEN 'A' ELSE `DAY27` END AS 'DAY27', CASE WHEN `DAY28` = '0' THEN 'A' ELSE `DAY28` END AS 'DAY28', CASE WHEN `DAY29` = '0' THEN 'A' ELSE `DAY29` END AS 'DAY29', CASE WHEN `DAY30` = '0' THEN 'A' ELSE `DAY30` END AS 'DAY30', CASE WHEN `DAY31` = '0' THEN 'A' ELSE `DAY31` END AS 'DAY31', `pay_attendance_muster`.`tot_days_present`, `pay_attendance_muster`.`tot_days_absent` AS 'absent', DAY(LAST_DAY('" + hidden_year.Value + "-" + hidden_month.Value + "-1')) AS 'total days', `LocationHead_Name`, `LocationHead_mobileno`, `OT_DAILY_DAY01` AS 'ot_daily_day01', `OT_DAILY_DAY02` AS 'ot_daily_day02', `OT_DAILY_DAY03` AS 'ot_daily_day03', `OT_DAILY_DAY04` AS 'ot_daily_day04', `OT_DAILY_DAY05` AS 'ot_daily_day05', `OT_DAILY_DAY06` AS 'ot_daily_day06', `OT_DAILY_DAY07` AS 'ot_daily_day07', `OT_DAILY_DAY08` AS 'ot_daily_day08', `OT_DAILY_DAY09` AS 'ot_daily_day09', `OT_DAILY_DAY10` AS 'ot_daily_day10', `OT_DAILY_DAY11` AS 'ot_daily_day11', `OT_DAILY_DAY12` AS 'ot_daily_day12', `OT_DAILY_DAY13` AS 'ot_daily_day13', `OT_DAILY_DAY14` AS 'ot_daily_day14', `OT_DAILY_DAY15` AS 'ot_daily_day15', `OT_DAILY_DAY16` AS 'ot_daily_day16', `OT_DAILY_DAY17` AS 'ot_daily_day17', `OT_DAILY_DAY18` AS 'ot_daily_day18', `OT_DAILY_DAY19` AS 'ot_daily_day19', `OT_DAILY_DAY20` AS 'ot_daily_day20', `OT_DAILY_DAY21` AS 'ot_daily_day21', `OT_DAILY_DAY22` AS 'ot_daily_day22', `OT_DAILY_DAY23` AS 'ot_daily_day23', `OT_DAILY_DAY24` AS 'ot_daily_day24', `OT_DAILY_DAY25` AS 'ot_daily_day25', `OT_DAILY_DAY26` AS 'ot_daily_day26', `OT_DAILY_DAY27` AS 'ot_daily_day27', `OT_DAILY_DAY28` AS 'ot_daily_day28', `OT_DAILY_DAY29` AS 'ot_daily_day29', `OT_DAILY_DAY30` AS 'ot_daily_day30', `OT_DAILY_DAY31` AS 'ot_daily_day31', `TOTAL_OT` AS 'TOTAL_OT' from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code inner join pay_daily_ot_muster on  pay_daily_ot_muster . emp_code  =  pay_employee_master . emp_code  AND  pay_daily_ot_muster . comp_code  =  pay_employee_master . comp_code  where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code = '" + ddl_branch_name.SelectedValue + "' and pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "' ORDER BY pay_employee_master.emp_name";

                    }
                    else
                    {
                        // sql = "select (select client_name from pay_client_master where pay_client_master.client_code = pay_unit_master.client_code) as client_name,pay_unit_master.client_code,pay_unit_master.comp_code,concat(pay_unit_master.unit_add1,' , ',pay_unit_master.unit_city,' , ',pay_unit_master.state_name) as location , pay_unit_master.client_branch_code, pay_unit_master.unit_add2, " + daterange + ", pay_company_master.company_name, pay_company_master.address1, pay_company_master.PF_REG_NO, pay_company_master.company_pan_no, (select FIELD3 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'ESIC' and Field1=pay_company_master.state) as ESIC, (select FIELD2 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'GST' and client_Code is null) as GST, pay_employee_master.emp_name, pay_grade_master.grade_desc, date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date, case when DAY01 = '0' then 'A' else DAY01 end as DAY01, case when DAY02 = '0' then 'A' else DAY02 end as DAY02, case when DAY03 = '0' then 'A' else DAY03 end as DAY03, case when DAY04 = '0' then 'A' else DAY04 end as DAY04, case when DAY05 = '0' then 'A' else DAY05 end as DAY05, case when DAY06 = '0' then 'A' else DAY06 end as DAY06, case when DAY07 = '0' then 'A' else DAY07 end as DAY07, case when DAY08 = '0' then 'A' else DAY08 end as DAY08, case when DAY09 = '0' then 'A' else DAY09 end as DAY09, case when DAY10 = '0' then 'A' else DAY10 end as DAY10, case when DAY11 = '0' then 'A' else DAY11 end as DAY11, case when DAY12 = '0' then 'A' else DAY12 end as DAY12, case when DAY13 = '0' then 'A' else DAY13 end as DAY13, case when DAY14 = '0' then 'A' else DAY14 end as DAY14, case when DAY15 = '0' then 'A' else DAY15 end as DAY15, case when DAY16 = '0' then 'A' else DAY16 end as DAY16, case when DAY17 = '0' then 'A' else DAY17 end as DAY17, case when DAY18 = '0' then 'A' else DAY18 end as DAY18, case when DAY19 = '0' then 'A' else DAY19 end as DAY19, case when DAY20 = '0' then 'A' else DAY20 end as DAY20, case when DAY21 = '0' then 'A' else DAY21 end as DAY21, case when DAY22 = '0' then 'A' else DAY22 end as DAY22, case when DAY23 = '0' then 'A' else DAY23 end as DAY23, case when DAY24 = '0' then 'A' else DAY24 end as DAY24, case when DAY25 = '0' then 'A' else DAY25 end as DAY25, case when DAY26 = '0' then 'A' else DAY26 end as DAY26, case when DAY27 = '0' then 'A' else DAY27 end as DAY27, case when DAY28 = '0' then 'A' else DAY28 end as DAY28, case when DAY29 = '0' then 'A' else DAY29 end as DAY29, case when DAY30 = '0' then 'A' else DAY30 end as DAY30, case when DAY31 = '0' then 'A' else DAY31 end as DAY31, pay_attendance_muster. tot_days_present ,pay_attendance_muster. tot_days_absent  AS 'absent',DAY(LAST_DAY('" + hidden_year.Value + "-" + hidden_month.Value + "-1')) as 'total days',LocationHead_Name,LocationHead_mobileno from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code inner join pay_daily_ot_muster on  pay_daily_ot_muster . emp_code  =  pay_employee_master . emp_code  AND  pay_daily_ot_muster . comp_code  =  pay_employee_master . comp_code  where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code = '" + ddl_unitcode.SelectedValue + "' and pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "' " + attendance + " ORDER BY pay_employee_master.EMP_CODE";

                        // origial query chage query 12-03-2020
                        //sql = "select (select client_name from pay_client_master where pay_client_master.client_code = pay_unit_master.client_code) as client_name,pay_unit_master.client_code,pay_unit_master.comp_code,concat(pay_unit_master.unit_add1,' , ',pay_unit_master.unit_city,' , ',pay_unit_master.state_name) as location , pay_unit_master.client_branch_code, pay_unit_master.unit_add2, " + daterange + ", pay_company_master.company_name, pay_company_master.address1, pay_company_master.PF_REG_NO, pay_company_master.company_pan_no, (select FIELD3 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'ESIC' and Field1=pay_company_master.state) as ESIC, (select FIELD2 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'GST' and client_Code is null) as GST, pay_employee_master.emp_name, pay_grade_master.grade_desc, date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date, case when DAY01 = '0' then 'A' else DAY01 end as DAY01, case when DAY02 = '0' then 'A' else DAY02 end as DAY02, case when DAY03 = '0' then 'A' else DAY03 end as DAY03, case when DAY04 = '0' then 'A' else DAY04 end as DAY04, case when DAY05 = '0' then 'A' else DAY05 end as DAY05, case when DAY06 = '0' then 'A' else DAY06 end as DAY06, case when DAY07 = '0' then 'A' else DAY07 end as DAY07, case when DAY08 = '0' then 'A' else DAY08 end as DAY08, case when DAY09 = '0' then 'A' else DAY09 end as DAY09, case when DAY10 = '0' then 'A' else DAY10 end as DAY10, case when DAY11 = '0' then 'A' else DAY11 end as DAY11, case when DAY12 = '0' then 'A' else DAY12 end as DAY12, case when DAY13 = '0' then 'A' else DAY13 end as DAY13, case when DAY14 = '0' then 'A' else DAY14 end as DAY14, case when DAY15 = '0' then 'A' else DAY15 end as DAY15, case when DAY16 = '0' then 'A' else DAY16 end as DAY16, case when DAY17 = '0' then 'A' else DAY17 end as DAY17, case when DAY18 = '0' then 'A' else DAY18 end as DAY18, case when DAY19 = '0' then 'A' else DAY19 end as DAY19, case when DAY20 = '0' then 'A' else DAY20 end as DAY20, case when DAY21 = '0' then 'A' else DAY21 end as DAY21, case when DAY22 = '0' then 'A' else DAY22 end as DAY22, case when DAY23 = '0' then 'A' else DAY23 end as DAY23, case when DAY24 = '0' then 'A' else DAY24 end as DAY24, case when DAY25 = '0' then 'A' else DAY25 end as DAY25, case when DAY26 = '0' then 'A' else DAY26 end as DAY26, case when DAY27 = '0' then 'A' else DAY27 end as DAY27, case when DAY28 = '0' then 'A' else DAY28 end as DAY28, case when DAY29 = '0' then 'A' else DAY29 end as DAY29, case when DAY30 = '0' then 'A' else DAY30 end as DAY30, case when DAY31 = '0' then 'A' else DAY31 end as DAY31, pay_attendance_muster. tot_days_present ,pay_attendance_muster. tot_days_absent  AS 'absent',DAY(LAST_DAY('" + hidden_year.Value + "-" + hidden_month.Value + "-1')) as 'total days',LocationHead_Name,LocationHead_mobileno from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code  where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code = '" + ddl_unitcode.SelectedValue + "' and pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "' " + attendance + " ORDER BY pay_employee_master.emp_name";


                        sql = "select pay_employee_master.emp_code, case when DAY01 = '0' then 'A' else DAY01 end as DAY01, case when DAY02 = '0' then 'A' else DAY02 end as DAY02, case when DAY03 = '0' then 'A' else DAY03 end as DAY03, case when DAY04 = '0' then 'A' else DAY04 end as DAY04, case when DAY05 = '0' then 'A' else DAY05 end as DAY05, case when DAY06 = '0' then 'A' else DAY06 end as DAY06, case when DAY07 = '0' then 'A' else DAY07 end as DAY07, case when DAY08 = '0' then 'A' else DAY08 end as DAY08, case when DAY09 = '0' then 'A' else DAY09 end as DAY09, case when DAY10 = '0' then 'A' else DAY10 end as DAY10, case when DAY11 = '0' then 'A' else DAY11 end as DAY11, case when DAY12 = '0' then 'A' else DAY12 end as DAY12, case when DAY13 = '0' then 'A' else DAY13 end as DAY13, case when DAY14 = '0' then 'A' else DAY14 end as DAY14, case when DAY15 = '0' then 'A' else DAY15 end as DAY15, case when DAY16 = '0' then 'A' else DAY16 end as DAY16, case when DAY17 = '0' then 'A' else DAY17 end as DAY17, case when DAY18 = '0' then 'A' else DAY18 end as DAY18, case when DAY19 = '0' then 'A' else DAY19 end as DAY19, case when DAY20 = '0' then 'A' else DAY20 end as DAY20, case when DAY21 = '0' then 'A' else DAY21 end as DAY21, case when DAY22 = '0' then 'A' else DAY22 end as DAY22, case when DAY23 = '0' then 'A' else DAY23 end as DAY23, case when DAY24 = '0' then 'A' else DAY24 end as DAY24, case when DAY25 = '0' then 'A' else DAY25 end as DAY25, case when DAY26 = '0' then 'A' else DAY26 end as DAY26, case when DAY27 = '0' then 'A' else DAY27 end as DAY27, case when DAY28 = '0' then 'A' else DAY28 end as DAY28, case when DAY29 = '0' then 'A' else DAY29 end as DAY29, case when DAY30 = '0' then 'A' else DAY30 end as DAY30, case when DAY31 = '0' then 'A' else DAY31 end as DAY31 from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code  where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code = '" + ddl_branch_name.SelectedValue + "' and pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "' ORDER BY pay_employee_master.emp_name";
                    }
                }
                i = 2;
            }
            MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, d.con);
            DataSet ds = new DataSet();
            dscmd.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {
                Response.Clear();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", "attachment;filename= " + Session["CLIENT_CODE"].ToString() + "_" + ddl_branch_name.SelectedValue + "_" + ".xlsx");
                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                Repeater Repeater1 = new Repeater();
                Repeater1.DataSource = ds;

                Repeater1.HeaderTemplate = new MyTemplate(ListItemType.Header, i, ds, start_date_common, d.get_calendar_days(int.Parse(start_date_common), hidden_month.Value + "/" + hidden_year.Value, 0, 1), ot_flag1, btn_attendance);
                Repeater1.ItemTemplate = new MyTemplate(ListItemType.Item, i, ds, start_date_common, "", ot_flag1, btn_attendance);
                Repeater1.FooterTemplate = new MyTemplate(ListItemType.Footer, i, ds, start_date_common, "", ot_flag1, btn_attendance);
                Repeater1.DataBind();

                System.IO.StringWriter stringWrite = new System.IO.StringWriter();
                System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);
                Repeater1.RenderControl(htmlWrite);

                string style = @"<style> .textmode { } </style>";
                Response.Write(style);
                Response.Output.Write(stringWrite.ToString());


                string abc = stringWrite.ToString();

                string unitcode = Convert.ToString(Session["unit_code"] = ddl_branch_name.SelectedValue.Replace(" ", "_"));
                string path = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\");
                string fname = null;
                fname = Session["CLIENT_CODE"].ToString() + "_" + ddl_branch_name.SelectedValue + "_" + ".xlsx";
                //  string filename1 = path + "emp_Attendance_Copy_" + unitcode + ".xls";
                string filename1 = path + fname;


                System.IO.File.WriteAllText(filename1, abc);
                Response.Flush();
                Response.End();

                //   Session["month"] = txttodate.Text.Substring(0, 2);
                Session["year"] = txttodate.Text;

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No Matching Records Found.');", true);
            }
        }


    }
    protected void btn_report_update_Click(object sender, EventArgs e)
    {
        // upload_emp(int days);
        hidtab.Value = "2";
        Panel_2.Visible = true;
        upload_emp();
    }



    private void upload_emp()
    {
        hidtab.Value = "1";
        try
        {



            string fileExt = System.IO.Path.GetExtension(FileUpload1.FileName);


            string fname = null;

            string FilePath = "";
            if (FileUpload1.HasFile)
            {

                try
                {
                    if (fileExt.ToUpper() == ".XLS" || fileExt.ToUpper() == ".XLSX")
                    {
                        string FileName = Path.GetFileName(FileUpload1.PostedFile.FileName);
                        FileUpload1.PostedFile.SaveAs(Server.MapPath("~/Downloads/") + FileName);
                        string Extension = Path.GetExtension(FileUpload1.PostedFile.FileName);
                        if (Extension == ".xls" || Extension == ".xlsx")
                        {

                            string path = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\");

                            fname = Session["CLIENT_CODE"].ToString() + "_" + ddl_branch_name.SelectedValue + "_" + fileExt;
                            //fname = ddlunitclient1.SelectedValue + "_" + ddl_gv_statewise.SelectedValue + "_" + ddl_gv_branchwise.SelectedValue + "_" + fileExt;
                            File.Copy(Server.MapPath("~/Downloads/") + FileName, Server.MapPath("~/Downloads/") + fname, true);

                            string FolderPath = "~/Downloads/";
                            FilePath = Server.MapPath(FolderPath + fname);
                            //FileUpload1.SaveAs(FilePath);
                            btn_Import_Click(FilePath, Extension, "Yes", FileName, fname);

                            btn_process_Click(null, null);
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Report file Uploaded Successfully...');", true);
                            // File.Delete(FilePath);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload a valid excel file.');", true);
                        }
                    }
                }
                catch (Exception ee)
                {
                    throw ee;
                    // ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('System Error - Please Try again....');", true);
                }
                finally
                {
                    File.Delete(FilePath);
                }
            }


        }
        catch (Exception ex) { throw ex; }
        finally { }

    }
    public void btn_Import_Click(string FilePath, string Extension, string IsHDR, string filename, string fname)
    {

        string conStr = "";
        switch (Extension)
        {
            case ".xls":
                conStr = ConfigurationManager.ConnectionStrings["Excel03ConString"].ConnectionString;
                break;
            case ".xlsx":
                conStr = ConfigurationManager.ConnectionStrings["Excel07ConString"].ConnectionString;
                break;
        }
        conStr = String.Format(conStr, FilePath, IsHDR);
        OleDbConnection connExcel = new OleDbConnection(conStr);
        OleDbCommand cmdExcel = new OleDbCommand();
        //   OleDbCommand cmdExcel1 = new OleDbCommand();
        OleDbDataAdapter oda = new OleDbDataAdapter();
        // OleDbDataAdapter oda1 = new OleDbDataAdapter();
        System.Data.DataTable dt = new System.Data.DataTable();
        //System.Data.DataTable dt1 = new System.Data.DataTable();
        cmdExcel.Connection = connExcel;
        //cmdExcel1.Connection = connExcel;

        // Get The Name of First Sheet
        connExcel.Open();
        System.Data.DataTable dtExcelSchema;
        dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);

        string sheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();

        // string sheetName =  ddl_client.SelectedValue + "_" + ddl_unitcode.SelectedValue + "_" + ddl_state.SelectedValue + "_" + ".xlsx";
        connExcel.Close();

        //Read Data from First Sheet

        connExcel.Open();
        cmdExcel.CommandText = "SELECT * FROM [" + sheetName + "]";
        oda.SelectCommand = cmdExcel;
        oda.Fill(dt);

        connExcel.Close();


        foreach (DataRow r in dt.Rows)
        {

            if (!r[0].ToString().Trim().ToUpper().Contains("SL"))
            {
                if (r[0].ToString().Trim() != "" && r[1].ToString().Trim() != "" && r[2].ToString().Trim() != "" && r[3].ToString().Trim() != "" && r[4].ToString().Trim() != "" && r[5].ToString().Trim() != "" && r[6].ToString().Trim() != "" && r[7].ToString().Trim() != "" && r[8].ToString().Trim() != "" && r[9].ToString().Trim() != "" && r[10].ToString().Trim() != "" && r[11].ToString().Trim() != "" && r[12].ToString().Trim() != "" && r[13].ToString().Trim() != "" && r[14].ToString().Trim() != "" && r[15].ToString().Trim() != "" && r[16].ToString().Trim() != "" && r[17].ToString().Trim() != "" && r[18].ToString().Trim() != "" && r[19].ToString().Trim() != "" && r[20].ToString().Trim() != "" && r[21].ToString().Trim() != "" && r[22].ToString().Trim() != "" && r[23].ToString().Trim() != "" && r[24].ToString().Trim() != "" && r[25].ToString().Trim() != "" && r[26].ToString().Trim() != "" && r[27].ToString().Trim() != "" && r[28].ToString().Trim() != "" && r[29].ToString().Trim() != "" && r[30].ToString().Trim() != "" && r[31].ToString().Trim() != "")
                {
                    string unit_code = null;
                    //if (ddl_unitcode.SelectedValue == "ALL")
                    //{

                    //    unit_code = d.getsinglestring("select group_concat(unit_code) from pay_unit_master where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + Session["CLIENT_CODE"].ToString() + "'  AND  branch_status  = '0'");
                    //    unit_code = "'" + unit_code + "'";
                    //    unit_code = unit_code.Replace(",", "','");
                    //}
                    //else
                    //{
                    //    Session["UNIT_CODE"] = ddl_unitcode.SelectedValue;
                    //    //unit_code = "pay_unit_master.unit_code = '" + ddl_unitcode.SelectedValue + "'";
                    unit_code = "'" + ddl_branch_name.SelectedValue + "'";
                    //}


                    string emp_code = "" + r[1].ToString().Trim() + "";

                    string tot_working_days = d.getsinglestring("select distinct `TOT_WORKING_DAYS` from pay_attendance_muster where comp_code = '" + Session["comp_code"].ToString() + "' and unit_code in(" + unit_code + ") and emp_code = '" + emp_code + "' and month = '" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "' ");


                    string header = "";
                    string header1 = "";

                    // header = "DAY01 = '" + r[8].ToString().Trim() + "',DAY02='" + r[9].ToString().Trim() + "',DAY03 = '" + r[10].ToString().Trim() + "',DAY04='" + r[11].ToString().Trim() + "',DAY05='" + r[12].ToString().Trim() + "',DAY06='" + r[13].ToString().Trim() + "',DAY07='" + r[14].ToString().Trim() + "',DAY08='" + r[15].ToString().Trim() + "',DAY09='" + r[16].ToString().Trim() + "',DAY10='" + r[17].ToString().Trim() + "',DAY11='" + r[18].ToString().Trim() + "',DAY12='" + r[19].ToString().Trim() + "',DAY13='" + r[20].ToString().Trim() + "',DAY14='" + r[21].ToString().Trim() + "',DAY15='" + r[22].ToString().Trim() + "',DAY16='" + r[23].ToString().Trim() + "',DAY17='" + r[24].ToString().Trim() + "',DAY18='" + r[25].ToString().Trim() + "',DAY19='" + r[26].ToString().Trim() + "',DAY20='" + r[27].ToString().Trim() + "',DAY21='" + r[28].ToString().Trim() + "',DAY22='" + r[29].ToString().Trim() + "',DAY23='" + r[30].ToString().Trim() + "',DAY24='" + r[31].ToString().Trim() + "',DAY25='" + r[32].ToString().Trim() + "' ,DAY26='" + r[2].ToString().Trim() + "',DAY27='" + r[3].ToString().Trim() + "',DAY28='" + r[4].ToString().Trim() + "'";

                    if (tot_working_days == "28")
                    {
                        header1 = "";
                    }

                    if (tot_working_days == "29")
                    {
                        header1 = ",DAY29='" + r[5].ToString().Trim() + "'";
                    }


                    if (tot_working_days == "30")
                    {
                        header1 = ",DAY29='" + r[5].ToString().Trim() + "',DAY30='" + r[6].ToString().Trim() + "'";
                    }


                    if (tot_working_days == "31")
                    {
                        header1 = ",DAY29='" + r[5].ToString().Trim() + "',DAY30='" + r[6].ToString().Trim() + "', DAY31='" + r[7].ToString().Trim() + "'";
                    }


                    int res = 0;
                    res = d.operation("update pay_attendance_muster set DAY01 = '" + r[8].ToString().Trim() + "',DAY02='" + r[9].ToString().Trim() + "',DAY03 = '" + r[10].ToString().Trim() + "',DAY04='" + r[11].ToString().Trim() + "',DAY05='" + r[12].ToString().Trim() + "',DAY06='" + r[13].ToString().Trim() + "',DAY07='" + r[14].ToString().Trim() + "',DAY08='" + r[15].ToString().Trim() + "',DAY09='" + r[16].ToString().Trim() + "',DAY10='" + r[17].ToString().Trim() + "',DAY11='" + r[18].ToString().Trim() + "',DAY12='" + r[19].ToString().Trim() + "',DAY13='" + r[20].ToString().Trim() + "',DAY14='" + r[21].ToString().Trim() + "',DAY15='" + r[22].ToString().Trim() + "',DAY16='" + r[23].ToString().Trim() + "',DAY17='" + r[24].ToString().Trim() + "',DAY18='" + r[25].ToString().Trim() + "',DAY19='" + r[26].ToString().Trim() + "',DAY20='" + r[27].ToString().Trim() + "',DAY21='" + r[28].ToString().Trim() + "',DAY22='" + r[29].ToString().Trim() + "',DAY23='" + r[30].ToString().Trim() + "',DAY24='" + r[31].ToString().Trim() + "',DAY25='" + r[32].ToString().Trim() + "' ,DAY26='" + r[2].ToString().Trim() + "',DAY27='" + r[3].ToString().Trim() + "',DAY28='" + r[4].ToString().Trim() + "' " + header1 + "   where comp_code = '" + Session["comp_code"].ToString() + "' and unit_code  in (" + unit_code + ") and emp_code = '" + emp_code + "' and month = '" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "' and flag = '0' ");

                }
            }


        }





    }
    protected void grid_reject_attendace_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {

            }
        }
        e.Row.Cells[4].Visible = false;
    }
    protected void grid_reject_attendace_PreRender(object sender, EventArgs e)
    {
        try
        {
            grid_reject_attendace.UseAccessibleHeader = false;
            grid_reject_attendace.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }
    protected void downloadfile(string filename, string unit_name)
    {

        try
        {
            var result = filename.Substring(filename.Length - 4);
            if (result.Contains("jpeg"))
            {
                result = ".jpeg";
            }

            string path2 = Server.MapPath("~\\approved_attendance_images\\" + filename);
            string unitName = unit_name + "-Attendance" + result;
            Response.Clear();
            Response.ContentType = "Application/pdf/jpg/jpeg/png/zip";
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + unitName);
            Response.TransmitFile("~\\approved_attendance_images\\" + filename);
            Response.WriteFile(path2);
            HttpContext.Current.ApplicationInstance.CompleteRequest();
            Response.End();
            Response.Close();





        }
        catch (Exception ex) { }


    }
    protected void lnkDownload_Command(object sender, CommandEventArgs e)
    {
        hidtab.Value = "1";
        string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ',' });
        string filename = commandArgs[0];
        string unit_name = commandArgs[1];

        //string filename = e.CommandArgument.ToString();
        ////string unit_name = gv_approve_attendace.SelectedRow.Cells[2].ToString();
        if (filename != "")
        {
            downloadfile(filename, unit_name);
        }

        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attachment File Cannot Be Uploaded !!!')", true);
        }
    }
    protected void lnk_deployment_Command(object sender, CommandEventArgs e)
    {
        hidtab.Value = "1";
        int result = 0;
        string unit_code = e.CommandArgument.ToString();

        result = d.operation("update pay_unit_master set deployment_flag = '1' , unit_month='" + txttodate.Text.Substring(0, 2) + "' , unit_year ='" + txttodate.Text.Substring(3) + "' where COMP_CODE='" + Session["COMP_CODE"].ToString() + "' and unit_code='" + unit_code + "'");
        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Branch  Approved Successfully !!');", true);

        gv_load_deployment();
        // attendance_status();

    }
    protected void lnk_hold_Command(object sender, CommandEventArgs e)
    {
        hidtab.Value = "1";
        int result = 0;
        string unit_code = e.CommandArgument.ToString();

        result = d.operation("update pay_unit_master set deployment_flag = '0' where COMP_CODE='" + Session["COMP_CODE"].ToString() + "' and unit_code='" + unit_code + "'");


        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Branch  Are Hold !!');", true);
        gv_load_deployment();
        // attendance_status();

    }
    public class MyTemplate : ITemplate
    {
        ListItemType type;
        LiteralControl lc;
        DataSet ds;

        int i;
        DAL d = new DAL();
        static int ctr;
        static int att_ctr;
        int daysadd = 0;
        string header = "", header1 = "";
        string bodystr = "", start_date_common = "", btn_attendance;
        int ot_flag1;
        public MyTemplate(ListItemType type, int i, DataSet ds, string start_date_common, string header1, int ot_flag1, string btn_attendance)
        {
            this.type = type;
            this.ds = ds;
            this.i = i;
            this.start_date_common = start_date_common;
            this.header1 = header1;
            this.ot_flag1 = ot_flag1;
            this.btn_attendance = btn_attendance;
            ctr = 0;
            att_ctr = 0;
            header = "<th>1</th><th>2</th><th>3</th><th>4</th><th>5</th><th>6</th><th>7</th><th>8</th><th>9</th><th>10</th><th>11</th><th>12</th><th>13</th><th>14</th><th>15</th><th>16</th><th>17</th><th>18</th><th>19</th><th>20</th><th>21</th><th>22</th><th>23</th><th>24</th><th>25</th><th>26</th><th>27</th><th>28</th>";
            int days = int.Parse(ds.Tables[0].Rows[ctr]["total days"].ToString());
            if (days == 29)
            { header = header + "<th>29</th><th>OT</th>"; daysadd = 1; }
            else if (days == 30)
            {
                header = header + "<th>29</th><th>30</th><th>OT</th>"; daysadd = 2;
            }
            else if (days == 31)
            {
                header = header + "<th>29</th><th>30</th><th>31</th><th>OT</th>"; daysadd = 3;
            }
        }
        public void InstantiateIn(Control container)
        {
            switch (type)
            {
                case ListItemType.Header:

                    if (start_date_common != "" && start_date_common != "1")
                    {
                        header = header1;

                        //12-03-2020 for report upload
                        if (btn_attendance == "2")
                        {
                            header = header + "<th>OT</th>";
                        }
                    }
                    //if (i == 1)
                    //{
                    // lc = new LiteralControl("<table border=1 style=font-size:10;text-align:center;vertical-align:middle;><tr><th colspan=" + (36 + daysadd) + " style=font-size:10;text-align:center;vertical-align:middle;><b>Attendance Sheet</b></th></tr><tr><th colspan=3 font-size=8>Name of the Principal Employer:</th><th width=300 colspan=15>" + ds.Tables[0].Rows[ctr]["client_name"].ToString() + "</th><th width=110 text-size=8 colspan=6>Name of the Service Provider:</th><th width=350 colspan=" + (12 + daysadd) + ">" + ds.Tables[0].Rows[ctr]["company_name"].ToString() + "</th></tr><tr><th colspan=3>Location:</th><th colspan=15>" + ds.Tables[0].Rows[ctr]["location"].ToString() + "</th><th colspan=6>Address of the Service Provider:</th><th width=380  colspan=" + (12 + daysadd) + ">" + ds.Tables[0].Rows[ctr]["address1"].ToString() + "</th></tr><tr><th colspan=3>Location Code:</th><th colspan=15>" + ds.Tables[0].Rows[ctr]["client_branch_code"].ToString() + "</th><th colspan=6>PF Registration No:</th><th colspan=" + (12 + daysadd) + ">" + ds.Tables[0].Rows[ctr]["pf_reg_no"].ToString() + "</th></tr><tr><th colspan=3 rowspan=2>Complete Address of the Location:</th><th colspan=15 rowspan=2>" + ds.Tables[0].Rows[ctr]["unit_add2"].ToString() + "</th><th colspan=6>ESIC Registration No:</th><th colspan=" + (12 + daysadd) + ">'" + ds.Tables[0].Rows[ctr]["esic"].ToString() + "</th></tr><tr><th colspan=6>PAN No.</th><th colspan=" + (12 + daysadd) + ">" + ds.Tables[0].Rows[ctr]["company_pan_no"].ToString() + "</th></tr><tr><th colspan=3>Attendance for the Month:</th><th colspan=15>" + ds.Tables[0].Rows[ctr]["fromtodate"].ToString() + "</th><th colspan=6>GSTIN/ UIN: </th><th colspan=" + (12 + daysadd) + ">" + ds.Tables[0].Rows[ctr]["gst"].ToString() + "</th></tr><tr style=text-align:center;vertical-align:middle;><th style=text-align:center;vertical-align:middle; width=20>SL. NO.</th><th width=130>NAME</th><th width=70>DOJ (DD-MM-YYYY)</th><th width=90>Designation</th><th width=70>Particulars</th>" + header + "<th width=30>PRESENT DAYS</th><th width=30>ABSENT DAYS</th><th width=40 style=text-align:center;vertical-align:middle;>TOTAL MONTH DAYS (P+WO)</th></tr>");

                    if (btn_attendance == "2")
                    {
                        lc = new LiteralControl("<table border=1 style=font-size:10;text-align:center;vertical-align:middle;><tr><th colspan=" + (37 + daysadd) + " style=font-size:10;text-align:center;vertical-align:middle;><b>Attendance Sheet</b></th></tr><tr><th colspan=3 font-size=8>Name of the Principal Employer:</th><th width=300 colspan=15>" + ds.Tables[0].Rows[ctr]["client_name"].ToString() + "</th><th width=110 text-size=8 colspan=6>Name of the Service Provider:</th><th width=350 colspan=" + (13 + daysadd) + ">" + ds.Tables[0].Rows[ctr]["company_name"].ToString() + "</th></tr><tr><th colspan=3>Location:</th><th colspan=15>" + ds.Tables[0].Rows[ctr]["location"].ToString() + "</th><th colspan=6>Address of the Service Provider:</th><th width=380  colspan=" + (13 + daysadd) + ">" + ds.Tables[0].Rows[ctr]["address1"].ToString() + "</th></tr><tr><th colspan=3>Location Code:</th><th colspan=15>" + ds.Tables[0].Rows[ctr]["client_branch_code"].ToString() + "</th><th colspan=6>PF Registration No:</th><th colspan=" + (13 + daysadd) + ">" + ds.Tables[0].Rows[ctr]["pf_reg_no"].ToString() + "</th></tr><tr><th colspan=3 rowspan=2>Complete Address of the Location:</th><th colspan=15 rowspan=2>" + ds.Tables[0].Rows[ctr]["unit_add2"].ToString() + "</th><th colspan=6>ESIC Registration No:</th><th colspan=" + (13 + daysadd) + ">'" + ds.Tables[0].Rows[ctr]["esic"].ToString() + "</th></tr><tr><th colspan=6>PAN No.</th><th colspan=" + (13 + daysadd) + ">" + ds.Tables[0].Rows[ctr]["company_pan_no"].ToString() + "</th></tr><tr><th colspan=3>Attendance for the Month:</th><th colspan=15>" + ds.Tables[0].Rows[ctr]["fromtodate"].ToString() + "</th><th colspan=6>GSTIN/ UIN: </th><th colspan=" + (13 + daysadd) + ">" + ds.Tables[0].Rows[ctr]["gst"].ToString() + "</th></tr><tr style=text-align:center;vertical-align:middle;><th style=text-align:center;vertical-align:middle; width=20>SL. NO.</th><th width=130>NAME</th><th width=70>DOJ (DD-MM-YYYY)</th><th width=90>Designation</th><th width=70>Particulars</th>" + header + "<th width=30>PRESENT DAYS</th><th width=30>ABSENT DAYS</th><th width=40 style=text-align:center;vertical-align:middle;>TOTAL MONTH DAYS (P+WO)</th></tr>");

                    }


                    if (btn_attendance == "1")
                    {
                        // change for report upload 12-03-2020
                        lc = new LiteralControl("<table border=1><tr><th colspan=" + (30 + daysadd) + " style=font-size:10;text-align:center;vertical-align:middle;></th></tr><tr style=text-align:center;vertical-align:middle;><th style=text-align:center;vertical-align:middle; width=20>SL. NO.</th><th width=130>emp code</th>" + header + "</tr>");
                    }

                    //}
                    //else {
                    //    lc = new LiteralControl("<table border=1><tr><th colspan=" + (36 + daysadd) + ">Attendance Sheet</th></tr><tr><th colspan=3>Name of the Principal Employer:</th><th colspan=9>" + ds.Tables[0].Rows[ctr]["client_name"].ToString() + "</th><th colspan=6>Name of the Service Provider:</th><th colspan=21>" + ds.Tables[0].Rows[ctr]["company_name"].ToString() + "</th></tr><tr><th colspan=3>Location:</th><th colspan=9>" + ds.Tables[0].Rows[ctr]["location"].ToString() + "</th><th colspan=6>Address of the Service Provider:</th><th colspan=21>" + ds.Tables[0].Rows[ctr]["address1"].ToString() + "</th></tr><tr><th colspan=3>Location Code:</th><th colspan=9>" + ds.Tables[0].Rows[ctr]["client_branch_code"].ToString() + "</th><th colspan=6>PF Registration No:</th><th colspan=21>" + ds.Tables[0].Rows[ctr]["pf_reg_no"].ToString() + "</th></tr><tr><th colspan=3 rowspan=2>Complete Address of the Location:</th><th colspan=9 rowspan=2>" + ds.Tables[0].Rows[ctr]["unit_add2"].ToString() + "</th><th colspan=6>ESIC Registration No:</th><th colspan=21>'" + ds.Tables[0].Rows[ctr]["esic"].ToString() + "</th></tr><tr><th colspan=6>PAN No.</th><th colspan=21>" + ds.Tables[0].Rows[ctr]["company_pan_no"].ToString() + "</th></tr><tr><th colspan=3>Attendance for the Month:</th><th colspan=9>" + ds.Tables[0].Rows[ctr]["fromtodate"].ToString() + "</th><th colspan=6>GSTIN/ UIN: </th><th colspan=21>" + ds.Tables[0].Rows[ctr]["gst"].ToString() + "</th></tr><tr><th>SL. NO.</th><th>NAME</th><th>DOJ (DD-MM-YYYY)</th><th>Designation</th>" + header + "<th>PRESENT DAYS</th><th>ABSENT DAYS</th><th>TOTAL MONTH DAYS (P+WO)</th><th>STATUS</th></tr>");
                    //}
                    header = "";
                    break;
                case ListItemType.Item:
                    string iot_applicable = d.getsinglestring("Select iot_applicable from pay_client_master where client_code = '" + ds.Tables[0].Rows[ctr]["client_code"].ToString() + "' and comp_code ='" + ds.Tables[0].Rows[ctr]["comp_code"].ToString() + "'");

                    string color = "";

                    bodystr = "";
                    //if (ds.Tables[0].Rows[ctr]["DAY01"].ToString() == "A") { color = "red"; }      else if (ds.Tables[0].Rows[ctr]["DAY01"].ToString() == "W"){ color = "pink"; } 	else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY01"].ToString()=="" ? "A" : ds.Tables[0].Rows[ctr]["DAY01"].ToString() + "</td>";
                    //if (ds.Tables[0].Rows[ctr]["DAY02"].ToString() == "A") { color = "red"; }      else if (ds.Tables[0].Rows[ctr]["DAY02"].ToString() == "W"){ color = "pink"; } 	else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY02"].ToString()=="" ? "A" : ds.Tables[0].Rows[ctr]["DAY02"].ToString() + "</td>";
                    //if (ds.Tables[0].Rows[ctr]["DAY03"].ToString() == "A") { color = "red"; }      else if (ds.Tables[0].Rows[ctr]["DAY03"].ToString() == "W"){ color = "pink"; } 	else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY03"].ToString()=="" ? "A" : ds.Tables[0].Rows[ctr]["DAY03"].ToString() + "</td>";
                    //if (ds.Tables[0].Rows[ctr]["DAY04"].ToString() == "A") { color = "red"; }      else if (ds.Tables[0].Rows[ctr]["DAY04"].ToString() == "W"){ color = "pink"; } 	else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY04"].ToString()=="" ? "A" : ds.Tables[0].Rows[ctr]["DAY04"].ToString() + "</td>";
                    //if (ds.Tables[0].Rows[ctr]["DAY05"].ToString() == "A") { color = "red"; }      else if (ds.Tables[0].Rows[ctr]["DAY05"].ToString() == "W"){ color = "pink"; } 	else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY05"].ToString()=="" ? "A" : ds.Tables[0].Rows[ctr]["DAY05"].ToString() + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY01"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY01"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY01"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY02"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY02"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY02"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY03"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY03"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY03"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY04"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY04"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY04"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY05"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY05"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY05"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY06"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY06"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY06"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY07"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY07"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY07"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY08"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY08"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY08"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY09"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY09"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY09"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY10"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY10"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY10"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY11"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY11"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY11"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY12"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY12"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY12"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY13"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY13"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY13"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY14"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY14"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY14"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY15"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY15"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY15"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY16"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY16"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY16"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY17"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY17"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY17"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY18"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY18"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY18"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY19"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY19"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY19"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY20"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY20"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY20"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY21"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY21"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY21"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY22"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY22"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY22"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY23"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY23"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY23"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY24"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY24"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY24"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY25"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY25"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY25"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY26"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY26"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY26"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY27"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY27"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY27"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY28"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY28"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY28"] + "</td>";
                    //vikas change for excel ot 23/10/2019
                    string ot_bodystr = "";
                    if (ot_flag1 == 1)
                    {
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY01"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY02"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY03"] + "</td>";
                        // ot_bodystr = ot_bodystr + "<td>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY03"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY04"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY05"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY06"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY07"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY08"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY09"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY10"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY11"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY12"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY13"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY14"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY15"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY16"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY17"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY18"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY19"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY20"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY21"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY22"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY23"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY24"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY25"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY26"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY27"] + "</td>";
                        ot_bodystr = ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY28"] + "</td>";
                    }
                    string iot_body = "";
                    int days1 = int.Parse(ds.Tables[0].Rows[ctr]["total days"].ToString());
                    string present_days = "";
                    string absent_days = "";
                    string ot_hrs = "";

                    if (days1 == 29)
                    {
                        if (ds.Tables[0].Rows[ctr]["DAY29"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY29"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY29"] + "</td>";
                        iot_body = "<td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td>";
                        //vikas change for ot 23/10
                        if (ot_flag1 == 1)
                        {
                            ot_bodystr = ot_bodystr + "<td>" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY29"] + "</td>";
                        }
                        //bodystr = "<td>" + ds.Tables[0].Rows[ctr]["DAY29"] + "</td>"; 
                    }
                    else if (days1 == 30)
                    {
                        if (ds.Tables[0].Rows[ctr]["DAY29"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY29"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY29"] + "</td>";
                        if (ds.Tables[0].Rows[ctr]["DAY30"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY30"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY30"] + "</td>";
                        iot_body = "<td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td>";
                        //vikas change for ot 23/10
                        if (ot_flag1 == 1)
                        {
                            ot_bodystr = ot_bodystr + "<td>" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY29"] + "</td>";
                            ot_bodystr = ot_bodystr + "<td>" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY30"] + "</td>";
                        }
                        // bodystr = "<td>" + ds.Tables[0].Rows[ctr]["DAY29"] + "</td><td>" + ds.Tables[0].Rows[ctr]["DAY30"] + "</td>";
                    }
                    else if (days1 == 31)
                    {
                        if (ds.Tables[0].Rows[ctr]["DAY29"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY29"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY29"] + "</td>";
                        if (ds.Tables[0].Rows[ctr]["DAY30"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY30"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY30"] + "</td>";
                        if (ds.Tables[0].Rows[ctr]["DAY31"].ToString() == "A") { color = "red"; } else if (ds.Tables[0].Rows[ctr]["DAY31"].ToString() == "W") { color = "pink"; } else { color = "white"; } bodystr = bodystr + "<td style=text-align:center;vertical-align:middle; bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY31"] + "</td>";
                        iot_body = "<td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td>";
                        //vikas change for ot 23/10
                        if (ot_flag1 == 1)
                        {
                            ot_bodystr = ot_bodystr + "<td>" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY29"] + "</td>";
                            ot_bodystr = ot_bodystr + "<td>" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY30"] + "</td>";
                            ot_bodystr = ot_bodystr + "<td>" + ds.Tables[0].Rows[ctr]["OT_DAILY_DAY31"] + "</td>";
                        }
                        //  bodystr = "<td>" + ds.Tables[0].Rows[ctr]["DAY29"] + "</td><td>" + ds.Tables[0].Rows[ctr]["DAY30"] + "</td><td>" + ds.Tables[0].Rows[ctr]["DAY31"] + "</td>";
                    }
                    else
                    {
                        iot_body = "<td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td>";

                    }
                    if (i == 1)
                    {
                        string ot_body = "";

                        if (days1 == 29)
                        {
                            ot_body = "<td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY01"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY02"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY03"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY04"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY05"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY06"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY07"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY08"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY09"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY10"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY11"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY12"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY13"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY14"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY15"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY16"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY17"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY18"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY19"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY20"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY21"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY22"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY23"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY24"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY25"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY26"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY27"] + "</td><td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY28"] + "</td><td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY29"] + "</td> ";
                            iot_body = "<td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td>";
                        }
                        else if (days1 == 30)
                        {
                            ot_body = "<td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY01"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY02"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY03"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY04"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY05"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY06"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY07"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY08"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY09"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY10"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY11"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY12"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY13"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY14"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY15"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY16"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY17"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY18"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY19"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY20"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY21"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY22"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY23"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY24"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY25"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY26"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY27"] + "</td><td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY28"] + "</td><td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY29"] + "</td><td style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY30"] + "</td>";
                            iot_body = "<td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td>";
                        }
                        else if (days1 == 31)
                        {
                            ot_body = "<td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY01"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY02"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY03"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY04"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY05"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY06"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY07"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY08"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY09"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY10"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY11"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY12"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY13"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY14"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY15"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY16"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY17"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY18"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY19"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY20"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY21"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY22"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY23"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY24"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY25"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY26"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY27"] + "</td><td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY28"] + "</td><td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY29"] + "</td><td style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY30"] + "</td><td style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY31"] + "</td> ";
                            iot_body = "<td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td>";
                        }
                        else
                        {
                            ot_body = "<td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY01"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY02"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY03"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY04"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY05"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY06"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY07"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY08"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY09"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY10"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY11"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY12"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY13"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY14"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY15"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY16"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY17"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY18"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY19"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY20"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY21"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY22"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY23"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY24"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY25"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY26"] + "</td>  <td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY27"] + "</td><td	style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["OT_DAY28"] + "</td>";
                            iot_body = "<td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td>";
                        }

                        present_days = (days1 == 31 ? " = SUM(COUNTIF(F" + ((ctr * 2) + 9) + ":AJ" + ((ctr * 2) + 9) + ",\"P\")+COUNTIF(F" + ((ctr * 2) + 9) + ":AJ" + ((ctr * 2) + 9) + ",\"PH\")+COUNTIF(F" + ((ctr * 2) + 9) + ":AJ" + ((ctr * 2) + 9) + ",\"HD\")/2)" : (days1 == 28) ? " = SUM(COUNTIF(F" + ((ctr * 2) + 9) + ":AG" + ((ctr * 2) + 9) + ",\"P\")+COUNTIF(F" + ((ctr * 2) + 9) + ":AG" + ((ctr * 2) + 9) + ",\"PH\")+COUNTIF(F" + ((ctr * 2) + 9) + ":AG" + ((ctr * 2) + 9) + ",\"HD\")/2)" : (days1 == 29) ? " = SUM(COUNTIF(F" + ((ctr * 2) + 9) + ":AH" + ((ctr * 2) + 9) + ",\"P\")+COUNTIF(F" + ((ctr * 2) + 9) + ":AH" + ((ctr * 2) + 9) + ",\"PH\")+COUNTIF(F" + ((ctr * 2) + 9) + ":AH" + ((ctr * 2) + 9) + ",\"HD\")/2)" : "=SUM(COUNTIF(F" + ((ctr * 2) + 9) + ":AI" + ((ctr * 2) + 9) + ",\"P\")+COUNTIF(F" + ((ctr * 2) + 9) + ":AI" + ((ctr * 2) + 9) + ",\"PH\")+COUNTIF(F" + ((ctr * 2) + 9) + ":AI" + ((ctr * 2) + 9) + ",\"HD\")/2)");
                        absent_days = (days1 == 31 ? " = COUNTIF(F" + ((ctr * 2) + 9) + ":AJ" + ((ctr * 2) + 9) + ",\"A\")" : (days1 == 28) ? " = COUNTIF(F" + ((ctr * 2) + 9) + ":AG" + ((ctr * 2) + 9) + ",\"A\")" : (days1 == 29) ? " = COUNTIF(F" + ((ctr * 2) + 9) + ":AH" + ((ctr * 2) + 9) + ",\"A\")" : "=COUNTIF(F" + ((ctr * 2) + 9) + ":AI" + ((ctr * 2) + 9) + ",\"A\")");
                        ot_hrs = (days1 == 31 ? "=SUM(F" + ((ctr * 2) + 10) + ":AJ" + ((ctr * 2) + 10) + ")" : (days1 == 28) ? "=SUM(F" + ((ctr * 2) + 10) + ":AG" + ((ctr * 2) + 10) + ")" : (days1 == 29) ? "=SUM(F" + ((ctr * 2) + 10) + ":AH" + ((ctr * 2) + 10) + ")" : "=SUM(F" + ((ctr * 2) + 10) + ":AI" + ((ctr * 2) + 10) + ")");

                        if (iot_applicable == "1")
                        {
                            present_days = (days1 == 31 ? "=SUM(COUNTIF(F" + ((ctr * 4) + 9) + ":AJ" + ((ctr * 4) + 9) + ",\"P\")+COUNTIF(F" + ((ctr * 4) + 9) + ":AJ" + ((ctr * 4) + 9) + ",\"PH\")+COUNTIF(F" + ((ctr * 4) + 9) + ":AJ" + ((ctr * 4) + 9) + ",\"HD\")/2)" : (days1 == 28) ? "=SUM(COUNTIF(F" + ((ctr * 4) + 9) + ":AG" + ((ctr * 4) + 9) + ",\"P\")+COUNTIF(F" + ((ctr * 4) + 9) + ":AG" + ((ctr * 4) + 9) + ",\"PH\")+COUNTIF(F" + ((ctr * 4) + 9) + ":AG" + ((ctr * 4) + 9) + ",\"HD\")/2)" : (days1 == 29) ? "=SUM(COUNTIF(F" + ((ctr * 4) + 9) + ":AH" + ((ctr * 4) + 9) + ",\"P\")+COUNTIF(F" + ((ctr * 4) + 9) + ":AH" + ((ctr * 4) + 9) + ",\"PH\")+COUNTIF(F" + ((ctr * 4) + 9) + ":AH" + ((ctr * 4) + 9) + ",\"HD\")/2)" : "=SUM(COUNTIF(F" + ((ctr * 4) + 9) + ":AI" + ((ctr * 4) + 9) + ",\"P\")+COUNTIF(F" + ((ctr * 4) + 9) + ":AI" + ((ctr * 4) + 9) + ",\"PH\")+COUNTIF(F" + ((ctr * 4) + 9) + ":AI" + ((ctr * 4) + 9) + ",\"HD\")/2)");
                            absent_days = (days1 == 31 ? "=COUNTIF(F" + ((ctr * 4) + 9) + ":AJ" + ((ctr * 4) + 9) + ",\"A\")" : (days1 == 28) ? "=COUNTIF(F" + ((ctr * 4) + 9) + ":AG" + ((ctr * 4) + 9) + ",\"A\")" : (days1 == 29) ? "=COUNTIF(F" + ((ctr * 4) + 9) + ":AH" + ((ctr * 4) + 9) + ",\"A\")" : "=COUNTIF(F" + ((ctr * 4) + 9) + ":AI" + ((ctr * 4) + 9) + ",\"A\")");
                            ot_hrs = (days1 == 31 ? "=SUM(F" + ((ctr * 4) + 10) + ":AJ" + ((ctr * 4) + 10) + ")" : (days1 == 28) ? "=SUM(F" + ((ctr * 4) + 10) + ":AG" + ((ctr * 4) + 10) + ")" : (days1 == 29) ? "=SUM(F" + ((ctr * 4) + 10) + ":AH" + ((ctr * 4) + 10) + ")" : "=SUM(F" + ((ctr * 4) + 10) + ":AI" + ((ctr * 4) + 10) + ")");


                            if (btn_attendance == "2")
                            {
                                lc = new LiteralControl("<tr><td  style=text-align:center;vertical-align:middle;>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_name"].ToString().ToUpper() + "</td><td  style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["joining_date"].ToString() + "</td><td  style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["grade_desc"].ToString().ToUpper() + "</td><td>Attendance</td>" + bodystr + "<td style=text-align:center;vertical-align:middle;>" + present_days + "</td><td style=text-align:center;vertical-align:middle;>" + absent_days + "</td><td style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["total days"] + "</td></tr><tr><td colspan = 4></td><td>Extra Hours</td>" + ot_body + "<td style=text-align:center;vertical-align:middle;>" + ot_hrs + "</td><td></td><td style=text-align:center;vertical-align:middle;>" + ot_hrs + "</td></tr><tr><td colspan = 4></td><td>IN TIME</td>" + iot_body + "<td></td><td></td><td></td></tr><tr><td colspan = 4></td><td>OUT TIME</td>" + iot_body + "<td></td><td></td><td></td></tr>");
                            }

                            if (btn_attendance == "1")
                            {

                                // 12-03-2020 for report upload
                                lc = new LiteralControl("<tr><td  style=text-align:center;vertical-align:middle;>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_code"].ToString().ToUpper() + "</td>" + bodystr + "</tr><tr>" + ot_body + "<td style=text-align:center;vertical-align:middle;>" + ot_hrs + "</td><td></td><td style=text-align:center;vertical-align:middle;>" + ot_hrs + "</td></tr><tr><td colspan = 4></td><td>IN TIME</td>" + iot_body + "<td></td><td></td><td></td></tr><tr><td colspan = 4></td><td>OUT TIME</td>" + iot_body + "<td></td><td></td><td></td></tr>");
                            }

                        }
                        else
                        {
                            if (btn_attendance == "2")
                            {

                                lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_name"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["joining_date"].ToString() + "</td><td>" + ds.Tables[0].Rows[ctr]["grade_desc"].ToString().ToUpper() + "</td><td>Attendance</td>" + bodystr + "<td style=text-align:center;vertical-align:middle;>" + present_days + "</td><td style=text-align:center;vertical-align:middle;>" + absent_days + "</td><td style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["total days"] + "</td></tr><tr><td colspan = 4></td><td>Extra Hours</td>" + ot_body + "<td style=text-align:center;vertical-align:middle;>" + ot_hrs + "</td><td></td><td style=text-align:center;vertical-align:middle;>" + ot_hrs + "</td></tr>");
                            }
                            if (btn_attendance == "1")
                            {
                                // 12-03-2020 for report upload
                                lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_code"].ToString().ToUpper() + "</td>" + bodystr + "</tr><tr>" + ot_body + "<td style=text-align:center;vertical-align:middle;>" + ot_hrs + "</td><td></td><td style=text-align:center;vertical-align:middle;>" + ot_hrs + "</td></tr>");
                            }

                        }

                    }
                    else
                    {
                        present_days = (days1 == 31 ? "=SUM(COUNTIF(F" + (ctr + 9) + ":AJ" + (ctr + 9) + ",\"P\")+COUNTIF(F" + (ctr + 9) + ":AJ" + (ctr + 9) + ",\"PH\")+COUNTIF(F" + (ctr + 9) + ":AJ" + (ctr + 9) + ",\"HD\")/2)" : (days1 == 28) ? " =SUM(COUNTIF(F" + (ctr + 9) + ":AG" + (ctr + 9) + ",\"P\")+COUNTIF(F" + (ctr + 9) + ":AG" + (ctr + 9) + ",\"PH\")+COUNTIF(F" + (ctr + 9) + ":AG" + (ctr + 9) + ",\"HD\")/2) " : (days1 == 29) ? " =SUM(COUNTIF(F" + (ctr + 9) + ":AH" + (ctr + 9) + ",\"P\")+COUNTIF(F" + (ctr + 9) + ":AH" + (ctr + 9) + ",\"PH\")+COUNTIF(F" + (ctr + 9) + ":AH" + (ctr + 9) + ",\"HD\")/2) " : "=SUM(COUNTIF(F" + (ctr + 9) + ":AI" + (ctr + 9) + ",\"P\")+COUNTIF(F" + (ctr + 9) + ":AI" + (ctr + 9) + ",\"PH\")+COUNTIF(F" + (ctr + 9) + ":AI" + (ctr + 9) + ",\"HD\")/2)");
                        absent_days = (days1 == 31 ? "=COUNTIF(F" + (ctr + 9) + ":AJ" + (ctr + 9) + ",\"A\")" : (days1 == 28) ? "=COUNTIF(F" + (ctr + 9) + ":AG" + (ctr + 9) + ",\"A\")" : (days1 == 29) ? "=COUNTIF(F" + (ctr + 9) + ":AH" + (ctr + 9) + ",\"A\")" : "=COUNTIF(F" + (ctr + 9) + ":AI" + (ctr + 9) + ",\"A\")");

                        if (iot_applicable == "1")
                        {
                            present_days = (days1 == 31 ? "=SUM(COUNTIF(F" + ((ctr * 3) + 9) + ":AJ" + ((ctr * 3) + 9) + ",\"P\")+COUNTIF(F" + ((ctr * 3) + 9) + ":AJ" + ((ctr * 3) + 9) + ",\"PH\")+COUNTIF(F" + ((ctr * 3) + 9) + ":AJ" + ((ctr * 3) + 9) + ",\"HD\")/2)" : (days1 == 28) ? "=SUM(COUNTIF(F" + ((ctr * 3) + 9) + ":AG" + ((ctr * 3) + 9) + ",\"P\")+COUNTIF(F" + ((ctr * 3) + 9) + ":AG" + ((ctr * 3) + 9) + ",\"PH\")+COUNTIF(F" + ((ctr * 3) + 9) + ":AG" + ((ctr * 3) + 9) + ",\"HD\")/2)" : (days1 == 29) ? "=SUM(COUNTIF(F" + ((ctr * 3) + 9) + ":AH" + ((ctr * 3) + 9) + ",\"P\")+COUNTIF(F" + ((ctr * 3) + 9) + ":AH" + ((ctr * 3) + 9) + ",\"PH\")+COUNTIF(F" + ((ctr * 3) + 9) + ":AH" + ((ctr * 3) + 9) + ",\"HD\")/2)" : "=SUM(COUNTIF(F" + ((ctr * 3) + 9) + ":AI" + ((ctr * 3) + 9) + ",\"P\")+COUNTIF(F" + ((ctr * 3) + 9) + ":AI" + ((ctr * 3) + 9) + ",\"PH\")+COUNTIF(F" + ((ctr * 3) + 9) + ":AI" + ((ctr * 3) + 9) + ",\"HD\")/2)");
                            absent_days = (days1 == 31 ? "=COUNTIF(F" + ((ctr * 3) + 9) + ":AJ" + ((ctr * 3) + 9) + ",\"A\")" : (days1 == 28) ? "=COUNTIF(F" + ((ctr * 3) + 9) + ":AG" + ((ctr * 3) + 9) + ",\"A\")" : (days1 == 29) ? "=COUNTIF(F" + ((ctr * 3) + 9) + ":AH" + ((ctr * 3) + 9) + ",\"A\")" : "=COUNTIF(F" + ((ctr * 3) + 9) + ":AI" + ((ctr * 3) + 9) + ",\"A\")");

                            if (btn_attendance == "2")
                            {
                                // lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_code"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_name"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["joining_date"].ToString() + "</td><td>" + ds.Tables[0].Rows[ctr]["grade_desc"].ToString().ToUpper() + "</td><td>Attendance</td>" + bodystr + "<td style=text-align:center;vertical-align:middle;>" + present_days + "</td><td style=text-align:center;vertical-align:middle;>" + absent_days + "</td><td style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["total days"] + "</td></tr><tr><td colspan = 4></td><td>IN TIME</td>" + iot_body + "<td></td><td></td><td></td></tr><tr><td colspan = 4></td><td>OUT TIME</td>" + iot_body + "<td></td><td></td><td></td></tr>");
                                lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_name"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["joining_date"].ToString() + "</td><td>" + ds.Tables[0].Rows[ctr]["grade_desc"].ToString().ToUpper() + "</td><td>Attendance</td>" + bodystr + "<td style=text-align:center;vertical-align:middle;>" + present_days + "</td><td style=text-align:center;vertical-align:middle;>" + absent_days + "</td><td style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["total days"] + "</td></tr><tr><td colspan = 4></td><td>IN TIME</td>" + iot_body + "<td></td><td></td><td></td></tr><tr><td colspan = 4></td><td>OUT TIME</td>" + iot_body + "<td></td><td></td><td></td></tr>");

                            }

                            if (btn_attendance == "1")
                            {
                                // 12-03-2020 for report upload
                                lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_code"].ToString().ToUpper() + "</td>" + bodystr + "</tr><tr><td colspan = 4></td><td>IN TIME</td>" + iot_body + "<td></td><td></td><td></td></tr><tr><td colspan = 4></td><td>OUT TIME</td>" + iot_body + "<td></td><td></td><td></td></tr>");

                            }
                        }
                        else
                        {
                            // android ot applicable flag
                            if (ot_flag1 == 1)
                            {
                                present_days = (days1 == 31 ? "=SUM(COUNTIF(F" + (att_ctr + 9) + ":AJ" + (att_ctr + 9) + ",\"P\")+COUNTIF(F" + (att_ctr + 9) + ":AJ" + (att_ctr + 9) + ",\"PH\")+COUNTIF(F" + (att_ctr + 9) + ":AJ" + (att_ctr + 9) + ",\"HD\")/2)" : (days1 == 28) ? " =SUM(COUNTIF(F" + (att_ctr + 9) + ":AG" + (att_ctr + 9) + ",\"P\")+COUNTIF(F" + (att_ctr + 9) + ":AG" + (att_ctr + 9) + ",\"PH\")+COUNTIF(F" + (att_ctr + 9) + ":AG" + (att_ctr + 9) + ",\"HD\")/2) " : (days1 == 29) ? " =SUM(COUNTIF(F" + (att_ctr + 9) + ":AH" + (att_ctr + 9) + ",\"P\")+COUNTIF(F" + (att_ctr + 9) + ":AH" + (att_ctr + 9) + ",\"PH\")+COUNTIF(F" + (att_ctr + 9) + ":AH" + (att_ctr + 9) + ",\"HD\")/2) " : "=SUM(COUNTIF(F" + (att_ctr + 9) + ":AI" + (att_ctr + 9) + ",\"P\")+COUNTIF(F" + (att_ctr + 9) + ":AI" + (att_ctr + 9) + ",\"PH\")+COUNTIF(F" + (att_ctr + 9) + ":AI" + (att_ctr + 9) + ",\"HD\")/2)");
                                absent_days = (days1 == 31 ? "=COUNTIF(F" + (att_ctr + 9) + ":AJ" + (att_ctr + 9) + ",\"A\")" : (days1 == 28) ? "=COUNTIF(F" + (att_ctr + 9) + ":AG" + (att_ctr + 9) + ",\"A\")" : (days1 == 29) ? "=COUNTIF(F" + (att_ctr + 9) + ":AH" + (att_ctr + 9) + ",\"A\")" : "=COUNTIF(F" + (att_ctr + 9) + ":AI" + (att_ctr + 9) + ",\"A\")");

                                // lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_name"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["joining_date"].ToString() + "</td><td>" + ds.Tables[0].Rows[ctr]["grade_desc"].ToString().ToUpper() + "</td><td>Attendance</td>" + bodystr + "<td style=text-align:center;vertical-align:middle;>" + present_days + "</td><td style=text-align:center;vertical-align:middle;>" + absent_days + "</td><td style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["total days"] + "</td></tr><tr><td></td><td></td><td></td><td></td><td>OT</td>" + ot_bodystr + "<td></td><td style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["TOTAL_OT"] + "</td><td></td></tr>");

                                //  lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_name"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["joining_date"].ToString() + "</td><td>" + ds.Tables[0].Rows[ctr]["grade_desc"].ToString().ToUpper() + "</td><td>Attendance</td>" + bodystr + "<td style=text-align:center;vertical-align:middle;>" + present_days + "</td><td style=text-align:center;vertical-align:middle;>" + absent_days + "</td><td style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["total days"] + "</td></tr><tr><td></td><td></td><td></td><td></td><td>OT</td>" + ot_bodystr + "<td></td><td style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["TOTAL_OT"] + "</td></tr>");


                                if (btn_attendance == "2")
                                {
                                    lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_name"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["joining_date"].ToString() + "</td><td>" + ds.Tables[0].Rows[ctr]["grade_desc"].ToString().ToUpper() + "</td><td>Attendance</td>" + bodystr + "<td></td><td style=text-align:center;vertical-align:middle;>" + present_days + "</td><td style=text-align:center;vertical-align:middle;>" + absent_days + "</td><td style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["total days"] + "</td></tr><tr><td></td><td></td><td></td><td></td><td>OT</td>" + ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["TOTAL_OT"] + "</td><td>0</td><td>0</td><td>0</td></tr>");

                                }
                                if (btn_attendance == "1")
                                {
                                    // 12-03-2020 for report upload
                                    lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_code"].ToString().ToUpper() + "</td>" + bodystr + "<td></td></tr><tr><td></td><td></td><td></td><td></td><td>OT</td>" + ot_bodystr + "<td style=text-align:center;vertical-align:middle;>'" + ds.Tables[0].Rows[ctr]["TOTAL_OT"] + "</td><td>0</td><td>0</td><td>0</td></tr>");

                                }
                            }
                            else
                            {
                                if (btn_attendance == "2")
                                {
                                    lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_name"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["joining_date"].ToString() + "</td><td>" + ds.Tables[0].Rows[ctr]["grade_desc"].ToString().ToUpper() + "</td><td>Attendance</td>" + bodystr + "<td>0</td><td style=text-align:center;vertical-align:middle;>" + present_days + "</td><td style=text-align:center;vertical-align:middle;>" + absent_days + "</td><td style=text-align:center;vertical-align:middle;>" + ds.Tables[0].Rows[ctr]["total days"] + "</td></tr>");

                                }

                                if (btn_attendance == "1")
                                {
                                    // 12-03-2020 for report upload
                                    lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_code"].ToString().ToUpper() + "</td>" + bodystr + "</tr>");

                                }
                            }
                        }
                    }
                    bodystr = "";
                    ctr++;
                    //att_ctr++;
                    att_ctr = att_ctr + 2;
                    break;

                case ListItemType.Footer:

                    // 12-02-2020 FOR REPORT UPLOAD

                    if (btn_attendance == "1")
                    {
                        lc = new LiteralControl("<tr></tr>");
                    }

                    if (btn_attendance == "2")
                    {
                        lc = new LiteralControl("<tr><td rowspan=6></td><td><b>P = Present</b></td><td colspan =4>NAME OF THE MANAGER</td><td style=text-align:center;vertical-align:middle; colspan=14><b>" + ds.Tables[0].Rows[0]["LocationHead_Name"].ToString() + "</b></td><td height=120 colspan=" + (17 + daysadd) + " rowspan=6 align=center><b>Stamp and Signature of the Service Provider</b></td></tr><tr><td><b>A = Absent</b></td><td colspan =4>&nbsp;<p> SIGNATURE OF THE MANAGER</td><td colspan=14></td></tr><tr><td ><b>W = Weekly Off</b></td><td colspan =4>DATE OF SIGNATURE</td><td colspan=14></td></tr><tr><td><b>PH = Paid Holiday</b></td><td colspan =4>MOBILE NO.</td><td style=text-align:center;vertical-align:middle; colspan=14><b>" + ds.Tables[0].Rows[0]["LocationHead_mobileno"].ToString() + "</b></td></tr><tr><td><b>L = Leave</b></td><td colspan =4> LANDLINE NO.</td><td colspan=14></td></tr><tr><td></td><td colspan =4>STAMP</td><td colspan=14></td></tr></table>");

                    }
                    ctr = 0;
                    break;
            }
            container.Controls.Add(lc);
        }
    }
    int CountDay(int month, int year, int counter)
    {
        hidtab.Value = "1";
        //d1.getsinglestring("SELECT start_date_common FROM pay_billing_master_history INNER JOIN pay_unit_master ON pay_billing_master_history.billing_unit_code = pay_unit_master.unit_code AND pay_billing_master_history.comp_code = pay_unit_master.comp_code WHERE pay_unit_master.client_code = '" + ddl_client.SelectedValue + "' AND pay_unit_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND unit_code = '"+ddl_unitcode.SelectedValue+"' AND month = '"+hidden_month.Value+"' AND year = '"+hidden_year.Value+"'  ");
        //string start_date_common = get_start_date();
        //string end_date_common = get_end_date();
        string unit_code = "";

        //if (ddl_unitcode.SelectedValue == "ALL")
        //{
        //    unit_code = "select unit_code from pay_unit_master where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "' and  STATE_NAME  = '" + ddl_state.SelectedValue + "' and branch_status ='0'";
        //}
        //else
        //{
        //    Session["UNIT_CODE"] = ddl_unitcode.SelectedValue;
        //unit_code = "pay_unit_master.unit_code = '" + ddl_unitcode.SelectedValue + "'";
        unit_code = "'" + ddl_branch_name.SelectedValue + "'";
        // }





        string start_date_common = d1.getsinglestring("SELECT IFNULL((SELECT start_date_common FROM pay_billing_master_history INNER JOIN pay_unit_master ON pay_billing_master_history.billing_unit_code = pay_unit_master.unit_code AND pay_billing_master_history.comp_code = pay_unit_master.comp_code WHERE pay_unit_master.client_code = '" + Session["CLIENT_CODE"].ToString() + "' AND pay_unit_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND unit_code IN(" + unit_code + ") AND month = '" + hidden_month.Value + "' AND year = '" + hidden_year.Value + "' limit 1),(SELECT start_date_common  FROM pay_billing_master  INNER JOIN  pay_unit_master  ON  pay_billing_master . billing_unit_code  =  pay_unit_master . unit_code  AND  pay_billing_master . comp_code  =  pay_unit_master . comp_code  WHERE pay_unit_master . client_code  = '" + Session["CLIENT_CODE"].ToString() + "' AND  pay_unit_master . comp_code  = '" + Session["COMP_CODE"].ToString() + "' AND  unit_code  IN(" + unit_code + ") limit 1))");
        string end_date_common = d1.getsinglestring("SELECT IFNULL((SELECT end_date_common FROM pay_billing_master_history INNER JOIN pay_unit_master ON pay_billing_master_history.billing_unit_code = pay_unit_master.unit_code AND pay_billing_master_history.comp_code = pay_unit_master.comp_code WHERE pay_unit_master.client_code = '" + Session["CLIENT_CODE"].ToString() + "' AND pay_unit_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND unit_code IN(" + unit_code + ") AND month = '" + hidden_month.Value + "' AND year = '" + hidden_year.Value + "' limit 1), (SELECT end_date_common  FROM pay_billing_master  INNER JOIN  pay_unit_master  ON  pay_billing_master . billing_unit_code  =  pay_unit_master . unit_code  AND  pay_billing_master . comp_code  =  pay_unit_master . comp_code  WHERE pay_unit_master . client_code  = '" + Session["CLIENT_CODE"].ToString() + "' AND  pay_unit_master . comp_code  = '" + Session["COMP_CODE"].ToString() + "' AND  unit_code IN(" + unit_code + ") limit 1))");

        int NoOfSunday = 0;

        var firstDay = (dynamic)null;

        if (start_date_common != "1")
        {
            // if ((month - 1) == 0) {
            firstDay = new DateTime((month == 1 ? year - 1 : year), (month == 1 ? 12 : month - 1), int.Parse(start_date_common));
            //}
            //else{
            //firstDay = new DateTime(year, (month-1), int.Parse(start_date_common));
            //}
        }
        else
        {

            firstDay = new DateTime(year, month, 1);
        }
        int NumOfDay = 0;
        if (month == 3 && start_date_common != "1")
        {
            var day26 = firstDay.AddDays(25);
            var day27 = firstDay.AddDays(26);
            var day28 = firstDay.AddDays(27);

            if ((day26.Month == month && day26.DayOfWeek == DayOfWeek.Sunday)
          || (day27.Month == month && day27.DayOfWeek == DayOfWeek.Sunday)
          || (day28.Month == month && day28.DayOfWeek == DayOfWeek.Sunday))
            {
                NoOfSunday = 5;
            }
            else
            {
                NoOfSunday = 4;
            }
            if (start_date_common != "1")
            {

                var start_date = new DateTime((month == 1 ? year - 1 : year), (month == 1 ? 12 : month - 1), int.Parse(start_date_common));
                var end_date = new DateTime(year, (month), int.Parse(end_date_common));
                if ((end_date.Date - start_date.Date).Days == 28)
                {
                    day28 = day27;
                }
                if ((end_date.Date - start_date.Date).Days + 1 == 30)
                {
                    day28 = day27;
                }
                if ((day26.Month == month && day26.DayOfWeek == DayOfWeek.Sunday)
            || (day27.Month == month && day27.DayOfWeek == DayOfWeek.Sunday)
            || (day28.Month == month && day28.DayOfWeek == DayOfWeek.Sunday))
                {
                    NoOfSunday = 5;
                }
                else
                {
                    NoOfSunday = 4;
                }

                NumOfDay = (end_date.Date - start_date.Date).Days;
                NumOfDay = ++NumOfDay;
            }
            else
            {
                NumOfDay = DateTime.DaysInMonth(year, month);
            }

        }
        else
        {
            var day29 = firstDay.AddDays(28);
            var day30 = firstDay.AddDays(29);
            var day31 = firstDay.AddDays(30);
            if ((day29.Month == month && day29.DayOfWeek == DayOfWeek.Sunday)
           || (day30.Month == month && day30.DayOfWeek == DayOfWeek.Sunday)
           || (day31.Month == month && day31.DayOfWeek == DayOfWeek.Sunday))
            {
                NoOfSunday = 5;
            }
            else
            {
                NoOfSunday = 4;
            }
            if (start_date_common != "1")
            {
                //int year1 = year;
                //if (month == 12)
                //{
                //    year1 = year - 1;
                //}
                //else { year1 = year; }
                //for (int j = 0; j <= (d.CountDay((month - 1), year1, 1) - 1); j++)
                //{
                //    var date = new DateTime(year1,(month - 1),int.Parse(start_date_common));

                //    var dayscount = date.AddDays(j);
                //}

                var start_date = new DateTime((month == 1 ? year - 1 : year), (month == 1 ? 12 : month - 1), int.Parse(start_date_common));
                var end_date = new DateTime(year, (month), int.Parse(end_date_common));
                if ((end_date.Date - start_date.Date).Days == 28)
                {
                    day31 = day30;
                }
                if ((end_date.Date - start_date.Date).Days + 1 == 30)
                {
                    day31 = day30;
                }
                if ((day29.Month == month && day29.DayOfWeek == DayOfWeek.Sunday)
            || (day30.Month == month && day30.DayOfWeek == DayOfWeek.Sunday)
            || (day31.Month == month && day31.DayOfWeek == DayOfWeek.Sunday))
                {
                    NoOfSunday = 5;
                }
                else
                {
                    NoOfSunday = 4;
                }

                NumOfDay = (end_date.Date - start_date.Date).Days;
                NumOfDay = ++NumOfDay;
            }
            else
            {
                NumOfDay = DateTime.DaysInMonth(year, month);
            }

        }



        //if (counter == 2)
        //{
        //    if (NumOfDay.Equals(32))
        //    {
        //        NumOfDay = 31;
        //    }
        //    return NumOfDay;
        //}
        //if (counter == 1)
        //{
        //    return NumOfDay - NoOfSunday;
        //}
        //else
        //{ return NoOfSunday; }
        if (counter == 1)
        {//calendar days
            return NumOfDay;
        }
        else
        { //working days
            return NumOfDay - NoOfSunday;
        }
    }
    public string PrintOTDaySundays(int month, int year, int counter)
    {
        hidtab.Value = "1";
        string days = "", sun_day = "";
        CultureInfo ci = new CultureInfo("en-US");
        int dayss = ci.Calendar.GetDaysInMonth(year, month);
        for (int i = 1; i <= dayss; i++)
        {
            if (new DateTime(year, month, i).DayOfWeek == DayOfWeek.Sunday)
            {
                sun_day = sun_day + "'0',";
                if (i < 10)
                {
                    days = days + "OT_DAILY_DAY0" + i + ",";
                }
                else
                {
                    days = days + "OT_DAILY_DAY" + i + ",";
                }
            }
        }
        if (counter == 1)
        {
            return days.Substring(0, days.Length - 1);
        }
        else
        { return sun_day.Substring(0, sun_day.Length - 1); }
    }
    private void fill_cell(GridViewRowEventArgs e, DropDownList tb, int location)
    {

        if (tb.SelectedValue == "P")
        {
            tb.BackColor = Color.LimeGreen;
        }
        else if (tb.SelectedValue == "A")
        {
            tb.BackColor = Color.Red;
        }
        else if (tb.SelectedValue == "HD")
        {
            tb.BackColor = Color.Orange;
        }
        else if (tb.SelectedValue == "L")
        {
            tb.BackColor = Color.Yellow;
        }
        else if (tb.SelectedValue == "W")
        {
            tb.BackColor = Color.Violet;
        }
        else if (tb.SelectedValue == "H")
        {
            tb.BackColor = Color.Pink;
        }
        else if (tb.SelectedValue == "CL")
        {
            tb.BackColor = Color.Yellow;
        }
        else if (tb.SelectedValue == "PL")
        {
            tb.BackColor = Color.YellowGreen;
        }
        else if (tb.SelectedValue == "ML")
        {
            tb.BackColor = Color.Wheat;
        }
        else if (tb.SelectedValue == "PH")
        {
            tb.BackColor = Color.Aqua;
        }
        else if (tb.SelectedValue == "CO")
        {
            tb.BackColor = Color.Peru;
        }
    }
    public bool checkcount()
    {
        int days = 0;
        //string datediff = "";
        //string start_date_common = d1.getsinglestring("SELECT IFNULL((SELECT start_date_common FROM pay_billing_master_history INNER JOIN pay_unit_master ON pay_billing_master_history.billing_unit_code = pay_unit_master.unit_code AND pay_billing_master_history.comp_code = pay_unit_master.comp_code WHERE pay_unit_master.client_code = '" + ddl_client.SelectedValue + "' AND pay_unit_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND unit_code = '" + ddl_unitcode.SelectedValue + "' AND month = '" + hidden_month.Value + "' AND year = '" + hidden_year.Value + "' limit 1),(SELECT start_date_common  FROM pay_billing_master  INNER JOIN  pay_unit_master  ON  pay_billing_master.billing_unit_code  =  pay_unit_master.unit_code  AND  pay_billing_master.comp_code  =  pay_unit_master.comp_code  WHERE pay_unit_master.client_code  = '" + ddl_client.SelectedValue + "' AND  pay_unit_master.comp_code  = '" + Session["COMP_CODE"].ToString() + "' AND  unit_code  = '" + ddl_unitcode.SelectedValue + "' limit 1))");
        //string end_date_common = d1.getsinglestring("SELECT IFNULL((SELECT end_date_common FROM pay_billing_master_history INNER JOIN pay_unit_master ON pay_billing_master_history.billing_unit_code = pay_unit_master.unit_code AND pay_billing_master_history.comp_code = pay_unit_master.comp_code WHERE pay_unit_master.client_code = '" + ddl_client.SelectedValue + "' AND pay_unit_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND unit_code = '" + ddl_unitcode.SelectedValue + "' AND month = '" + hidden_month.Value + "' AND year = '" + hidden_year.Value + "' limit 1), (SELECT start_date_common  FROM pay_billing_master  INNER JOIN  pay_unit_master  ON  pay_billing_master.billing_unit_code  =  pay_unit_master.unit_code  AND  pay_billing_master.comp_code  =  pay_unit_master.comp_code  WHERE pay_unit_master.client_code  = '" + ddl_client.SelectedValue + "' AND  pay_unit_master.comp_code  = '" + Session["COMP_CODE"].ToString() + "' AND  unit_code  = '" + ddl_unitcode.SelectedValue + "' limit 1))");

        //int mnth1 = int.Parse(hidden_month.Value), year1 = int.Parse(hidden_year.Value);
        //if (start_date_common != "" && start_date_common != "1")
        //{
        //    mnth1 = --mnth1;

        //    if (mnth1 == 0) { mnth1 = 12; year1 = --year1; }

        //    datediff = "DATEDIFF('" + ((mnth1 + 1) == 13 ? (year1 + 1) : year1) + "-" + int.Parse(hidden_month.Value) + "-" + end_date_common + "', '" + year1 + "-" + mnth1 + "-" + (int.Parse(start_date_common) - 1) + "')";
        //}
        //else {
        //    datediff = "DATEDIFF('" + ((mnth1 + 1) == 13 ? (year1 + 1) : year1) + "-" + ((mnth1 + 1) == 13 ? 1 : (mnth1 + 1)) + "-01', '" + year1 + "-" + mnth1 + "-01')";
        //}
        string function = where_function();
        string unit_code = "";

        //if (ddl_unitcode.SelectedValue == "ALL")
        //{

        //    //select unit_code from pay_unit_master where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "' and  STATE_NAME  = '" + ddl_state.SelectedValue + "' and branch_status = '0' AND  unit_code  IN (SELECT DISTINCT ( unit_code ) FROM  pay_employee_master  WHERE '" + Session["comp_code"].ToString() + "' =  pay_employee_master . comp_code  AND  pay_employee_master . client_code  = '" + ddl_client.SelectedValue + "' and  client_wise_state  = '" + ddl_state.SelectedValue + "' " + function + " 
        //    unit_code = d.getsinglestring("select group_concat(unit_code) from pay_unit_master where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "' and  STATE_NAME  = '" + ddl_state.SelectedValue + "' and branch_status = '0' AND  unit_code  IN (SELECT DISTINCT ( unit_code ) FROM  pay_employee_master  WHERE '" + Session["comp_code"].ToString() + "' =  pay_employee_master . comp_code  AND  pay_employee_master . client_code  = '" + ddl_client.SelectedValue + "' and  client_wise_state  = '" + ddl_state.SelectedValue + "' " + function + " ) ");
        //    unit_code = "'" + unit_code + "'";
        //    unit_code = unit_code.Replace(",", "','");
        //}
        //else
        //{
        //    Session["UNIT_CODE"] = ddl_unitcode.SelectedValue;
        //    //unit_code = "pay_unit_master.unit_code = '" + ddl_unitcode.SelectedValue + "'";
        unit_code = "'" + ddl_branch_name.SelectedValue + "'";
        //}

        double total_count = 0;
        //string total_present_days = d.getsinglestring("Select sum(TOT_DAYS_PRESENT) from pay_attendance_muster where  UNIT_CODE='" + ddl_unitcode.SelectedValue + "' and pay_attendance_muster.month = '" + txttodate.Text.Substring(0, 2) + "' and pay_attendance_muster.Year = '" + txttodate.Text.Substring(3) + "' and comp_code = '" + Session["comp_code"].ToString() + "'");
        // string countdays = "";
        d.con1.Open();
        try
        {
            MySqlCommand cmd = new MySqlCommand("SELECT Pay_designation_count.DESIGNATION, (Pay_designation_count.count), pay_billing_master.designation, pay_billing_master.month_calc FROM Pay_designation_count inner join pay_grade_master on Pay_designation_count.DESIGNATION = pay_grade_master.grade_desc inner join pay_billing_master on Pay_designation_count.comp_code =  pay_billing_master.comp_code  and Pay_designation_count.unit_code =  pay_billing_master.billing_unit_code and pay_billing_master.DESIGNATION = pay_grade_master.graDE_code WHERE Pay_designation_count.client_code = '" + Session["CLIENT_CODE"].ToString() + "' AND Pay_designation_count.unit_code IN (" + unit_code + ") AND Pay_designation_count.comp_code ='" + Session["COMP_CODE"].ToString() + "' GROUP BY Pay_designation_count.designation  ", d.con1);
            MySqlDataReader dr1 = cmd.ExecuteReader();
            while (dr1.Read())
            {
                if (dr1.GetValue(3).ToString() == "1")
                {
                    // countdays = d.getsinglestring("(SELECT " + datediff + "  FROM  (SELECT ADDDATE('" + hidden_year.Value + "-" + hidden_month.Value + "-" + start_date_common + "', INTERVAL @i:=@i+1 DAY) AS DAY FROM ( SELECT a.a FROM (SELECT 0 AS a UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) AS a CROSS JOIN (SELECT 0 AS a UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) AS b CROSS JOIN (SELECT 0 AS a UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) AS c ) a JOIN (SELECT @i := -1) r1 WHERE  @i < " + datediff + "  ) AS dateTable WHERE WEEKDAY(dateTable.Day) IN (6) ORDER BY dateTable.Day)");

                    days = CountDay(int.Parse(hidden_month.Value), int.Parse(hidden_year.Value), 1);
                    // days = int.Parse(countdays);
                }
                else
                {
                    days = CountDay(int.Parse(hidden_month.Value), int.Parse(hidden_year.Value), 2);
                    //countdays = d.getsinglestring("(SELECT (" + datediff + " -  count(1))  FROM  (SELECT ADDDATE('" + hidden_year.Value + "-" + hidden_month.Value + "-" + start_date_common + "', INTERVAL @i:=@i+1 DAY) AS DAY FROM ( SELECT a.a FROM (SELECT 0 AS a UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) AS a CROSS JOIN (SELECT 0 AS a UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) AS b CROSS JOIN (SELECT 0 AS a UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) AS c ) a JOIN (SELECT @i := -1) r1 WHERE  @i < " + datediff + "  ) AS dateTable WHERE WEEKDAY(dateTable.Day) IN (6) ORDER BY dateTable.Day)");
                    //days = int.Parse(countdays);
                }

                if (ddl_branch_name.SelectedValue == "ALL")
                {
                    double emp_days = double.Parse(d.getsinglestring("select ifnull(sum(DESIGNATION_CODE),0) from pay_employee_master   where comp_code = '" + Session["COMP_CODE"].ToString() + "' and client_code ='" + Session["CLIENT_CODE"].ToString() + "' and client_wise_state='" + Session["state_name"].ToString() + "' and  grade_code='" + dr1.GetValue(2).ToString() + "' "));

                    double count_days1 = double.Parse(d.getsinglestring("select ifnull(sum(tot_days_present),0) from pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.emp_code = pay_employee_master.emp_code  AND pay_attendance_muster.unit_code = pay_employee_master.unit_code and grade_code='" + dr1.GetValue(2).ToString() + "' inner join pay_unit_master on  pay_unit_master . unit_code  =  pay_employee_master . unit_code  AND  pay_unit_master . comp_code  =  pay_employee_master . comp_code  where pay_attendance_muster.month = " + hidden_month.Value + " and pay_attendance_muster.year=" + hidden_year.Value + " and pay_attendance_muster.comp_code = '" + Session["COMP_CODE"].ToString() + "' and pay_unit_master.client_code ='" + Session["CLIENT_CODE"].ToString() + "' and pay_unit_master.state_name='" + Session["state_name"].ToString() + "'"));


                    if (dr1.GetValue(0).ToString().ToUpper() == "JR SALES OFFICER")
                    {

                        DataTable dt = new DataTable();

                        MySqlCommand cmd1 = new MySqlCommand("select emp_code from pay_attendance_muster where  comp_code = '" + Session["COMP_CODE"].ToString() + "' and pay_attendance_muster.month = " + hidden_month.Value + " and pay_attendance_muster.year=" + hidden_year.Value + "  and pay_attendance_muster.unit_code IN(" + unit_code + ")", d.con1);
                        MySqlDataAdapter dt_item = new MySqlDataAdapter(cmd1);
                        dt_item.Fill(dt);

                        foreach (DataRow r in dt.Rows)
                        {
                            double emp_days1 = double.Parse(d.getsinglestring("select ifnull(sum(DESIGNATION_CODE),0) from pay_employee_master   where comp_code = '" + Session["COMP_CODE"].ToString() + "' and client_code ='" + Session["CLIENT_CODE"].ToString() + "' and client_wise_state='" + Session["state_name"].ToString() + "' and  grade_code='" + dr1.GetValue(2).ToString() + "'  and emp_code = '" + r[0].ToString() + "' "));
                            string emp_name = d.getsinglestring("select pay_employee_master.emp_name from pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.emp_code = pay_employee_master.emp_code  AND pay_attendance_muster.unit_code = pay_employee_master.unit_code and grade_code='" + dr1.GetValue(2).ToString() + "' where pay_attendance_muster.month = " + hidden_month.Value + " and pay_attendance_muster.year=" + hidden_year.Value + " and pay_attendance_muster.comp_code = '" + Session["COMP_CODE"].ToString() + "' and pay_attendance_muster.unit_code IN(" + unit_code + ")  and pay_employee_master.emp_code = '" + r[0].ToString() + "' and tot_days_present > " + emp_days1);
                            if (!emp_name.Equals(""))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attendance for " + emp_name + " Exceeds beyond the limits( " + emp_days1 + " Present Days) !!!');", true);
                                return false;
                            }
                        }
                        d.con.Close();
                        dt_item.Dispose();

                        total_count = emp_days;
                        if (total_count < count_days1)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attendance (" + count_days1 + ") Exceeds beyond the limits( " + total_count + " Present Days) for Designation " + dr1.GetValue(0).ToString() + " !!!');", true);
                            return false;
                        }
                    }
                    total_count = double.Parse(dr1.GetValue(1).ToString()) * days;
                    //if (total_count < count_days1)
                    //{
                    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attendance (" + count_days1 + ") Exceeds beyond the limits( " + total_count + " Present Days) for Designation " + dr1.GetValue(0).ToString() + " !!!');", true);
                    //    return false;
                    //}
                    string emp_name1 = d.getsinglestring("select pay_employee_master.emp_name from pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.emp_code = pay_employee_master.emp_code  AND pay_attendance_muster.unit_code = pay_employee_master.unit_code and grade_code='" + dr1.GetValue(2).ToString() + "' where pay_attendance_muster.month = " + hidden_month.Value + " and pay_attendance_muster.year=" + hidden_year.Value + " and pay_attendance_muster.comp_code = '" + Session["COMP_CODE"].ToString() + "' and pay_attendance_muster.unit_code IN(" + unit_code + ") and tot_days_present > " + days);
                    if (!emp_name1.Equals(""))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attendance for " + emp_name1 + " Exceeds beyond the limits( " + days + " Present Days) !!!');", true);
                        return false;
                    }
                }
                else
                {
                    double emp_days = double.Parse(d.getsinglestring("select ifnull(sum(DESIGNATION_CODE),0) from pay_employee_master   where comp_code = '" + Session["COMP_CODE"].ToString() + "'  and unit_code = '" + ddl_branch_name.SelectedValue + "' and  grade_code='" + dr1.GetValue(2).ToString() + "' "));
                    double count_days1 = double.Parse(d.getsinglestring("select ifnull(sum(tot_days_present),0) from pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.emp_code = pay_employee_master.emp_code  AND pay_attendance_muster.unit_code = pay_employee_master.unit_code and grade_code='" + dr1.GetValue(2).ToString() + "' where pay_attendance_muster.month = " + hidden_month.Value + " and pay_attendance_muster.year=" + hidden_year.Value + " and pay_attendance_muster.comp_code = '" + Session["COMP_CODE"].ToString() + "' and pay_attendance_muster.unit_code = '" + ddl_branch_name.SelectedValue + "'"));


                    if (dr1.GetValue(0).ToString().ToUpper() == "JR SALES OFFICER")
                    {

                        DataTable dt = new DataTable();
                        MySqlCommand cmd1 = new MySqlCommand("select emp_code from pay_attendance_muster where  comp_code = '" + Session["COMP_CODE"].ToString() + "' and pay_attendance_muster.month = " + hidden_month.Value + " and pay_attendance_muster.year=" + hidden_year.Value + " and unit_code ='" + ddl_branch_name.SelectedValue + "'", d.con);
                        MySqlDataAdapter dt_item1 = new MySqlDataAdapter(cmd1);
                        dt_item1.Fill(dt);

                        foreach (DataRow r in dt.Rows)
                        {
                            double emp_days1 = double.Parse(d.getsinglestring("select ifnull(sum(DESIGNATION_CODE),0) from pay_employee_master   where comp_code = '" + Session["COMP_CODE"].ToString() + "'  and unit_code = '" + ddl_branch_name.SelectedValue + "' and  grade_code='" + dr1.GetValue(2).ToString() + "' and emp_code = '" + r[0].ToString() + "' "));
                            string emp_name = d.getsinglestring("select pay_employee_master.emp_name from pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.emp_code = pay_employee_master.emp_code  AND pay_attendance_muster.unit_code = pay_employee_master.unit_code and grade_code='" + dr1.GetValue(2).ToString() + "' where pay_attendance_muster.month = " + hidden_month.Value + " and pay_attendance_muster.year=" + hidden_year.Value + " and pay_attendance_muster.comp_code = '" + Session["COMP_CODE"].ToString() + "' and pay_attendance_muster.unit_code IN(" + unit_code + ") and pay_attendance_muster.emp_code = '" + r[0].ToString() + "' and tot_days_present > " + emp_days1);
                            if (!emp_name.Equals(""))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attendance for " + emp_name + " Exceeds beyond the limits( " + emp_days1 + " Present Days) !!!');", true);
                                return false;
                            }
                        }
                        d.con.Close();
                        dt_item1.Dispose();

                        total_count = emp_days;
                        if (total_count < count_days1)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attendance (" + count_days1 + ") Exceeds beyond the limits( " + total_count + " Present Days) for Designation " + dr1.GetValue(0).ToString() + " !!!');", true);
                            return false;
                        }
                    }
                    total_count = double.Parse(dr1.GetValue(1).ToString()) * days;
                    //if (total_count < count_days1)
                    //{
                    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attendance (" + count_days1 + ") Exceeds beyond the limits( " + total_count + " Present Days) for Designation " + dr1.GetValue(0).ToString() + " !!!');", true);
                    //    return false;
                    //}
                    string emp_name1 = d.getsinglestring("select pay_employee_master.emp_name from pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.emp_code = pay_employee_master.emp_code  AND pay_attendance_muster.unit_code = pay_employee_master.unit_code and grade_code='" + dr1.GetValue(2).ToString() + "' where pay_attendance_muster.month = " + hidden_month.Value + " and pay_attendance_muster.year=" + hidden_year.Value + " and pay_attendance_muster.comp_code = '" + Session["COMP_CODE"].ToString() + "' and pay_attendance_muster.unit_code IN(" + unit_code + ") and tot_days_present > " + days);
                    if (!emp_name1.Equals(""))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attendance for " + emp_name1 + " Exceeds beyond the limits( " + days + " Present Days) !!!');", true);
                        return false;
                    }
                }
            }
            dr1.Close();
            d.con1.Close();

            //if (total_present_days == "") { total_present_days = "0"; }
            //if (int.Parse(total_present_days) > total_count)
            //{
            //    return total_count;
            //}

            //double pcount = 0;
            //double halfdaycount = 0;
            //int count_days = CountDay(int.Parse(hidden_month.Value), int.Parse(hidden_year.Value), 2);
            //foreach (GridViewRow row in gv_attendance.Rows)
            //{
            //    if (row != null)
            //    {
            //        for (int j = 1; j <= count_days; j++)
            //        {
            //            string cntrlname = "DropDownList" + j.ToString();
            //            DropDownList txt_day1 = (DropDownList)row.FindControl(cntrlname);
            //            if (txt_day1.SelectedValue == "P")
            //            {
            //                pcount++;
            //            }
            //            else if (txt_day1.SelectedValue == "HD")
            //            {
            //                halfdaycount++;
            //            }

            //            else if (txt_day1.SelectedValue == "PH")
            //            {
            //                //leavescount++;
            //                pcount++;
            //            }
            //            //else if (txt_day1.SelectedValue == "CO")
            //            //{
            //            //    cocount++;
            //            //}
            //        }
            //        halfdaycount = halfdaycount / 2;
            //        pcount = halfdaycount + pcount;
            //    }

            //}
            //required_count = total_count;
            //actual_count = pcount;
            //if(total_count >= pcount)
            //{
            //    return true;
            //}
            return true;
        }
        catch (Exception ex) { throw ex; }
        finally { d.con1.Close(); }
    }
    private Boolean checkreliever()
    {
        string function = where_function();
        string unit_code = "";

        //if (ddl_unitcode.SelectedValue == "ALL")
        //{
        //    unit_code = d.getsinglestring("select group_concat(unit_code) from pay_unit_master where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "' and  STATE_NAME  = '" + ddl_state.SelectedValue + "' and branch_status = '0' AND  unit_code  IN (SELECT DISTINCT ( unit_code ) FROM  pay_employee_master  WHERE '" + Session["comp_code"].ToString() + "' =  pay_employee_master . comp_code  AND  pay_employee_master . client_code  = '" + ddl_client.SelectedValue + "' and  client_wise_state  = '" + ddl_state.SelectedValue + "' " + function + " ) ");
        //    unit_code = "'" + unit_code + "'";
        //    unit_code = unit_code.Replace(",", "','");
        //}
        //else
        //{
        //    Session["UNIT_CODE"] = ddl_unitcode.SelectedValue;
        //unit_code = "pay_unit_master.unit_code = '" + ddl_unitcode.SelectedValue + "'";
        unit_code = "'" + ddl_branch_name.SelectedValue + "'";
        //}



        string emp_name = d.getsinglestring("select group_concat(emp_name) from pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.emp_code = pay_employee_master.emp_code where pay_attendance_muster.month = " + hidden_month.Value + " and pay_attendance_muster.year=" + hidden_year.Value + " and pay_attendance_muster.comp_code = '" + Session["COMP_CODE"].ToString() + "' and pay_attendance_muster.unit_code IN(" + unit_code + ") and employee_type = 'Reliever' and tot_days_present > 14");

        if (emp_name != "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Releiver (" + emp_name + ") have attendance more than 15 days, Please make them Permanent !!!');", true);
            return false;

        }
        return true;
    }
    protected void upload_Click(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        Panel_2.Visible = true;
        try
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
        }
        catch { }

        if (document1_file.HasFile)
        {

            string fileExt = System.IO.Path.GetExtension(document1_file.FileName);
            if (fileExt.ToUpper() == ".JPG" || fileExt.ToUpper() == ".PNG" || fileExt == ".PDF" || fileExt == ".pdf" || fileExt.ToUpper() == ".JPEG" || fileExt.ToUpper() == ".RAR" || fileExt.ToUpper() == ".ZIP")
            {
                string fileName = Path.GetFileName(document1_file.PostedFile.FileName);
                document1_file.PostedFile.SaveAs(Server.MapPath("~/approved_attendance_images/") + fileName);
                string id = d.getsinglestring("select ifnull(max(id),0) from pay_files_timesheet");

                string file_name = GenerateFileName(ddl_branch_name.SelectedValue);
                string new_file_name = Session["CLIENT_CODE"].ToString() + "_" + file_name.Substring(0, 10) + id + fileExt;

                File.Copy(Server.MapPath("~/approved_attendance_images/") + fileName, Server.MapPath("~/approved_attendance_images/") + new_file_name, true);
                File.Delete(Server.MapPath("~/approved_attendance_images/") + fileName);

                string function = where_function();
                string unit_code = "";

                //if (ddl_rm_bm.SelectedValue == "ALL")
                //{
                //    unit_code = d.getsinglestring("select group_concat(unit_code) from pay_unit_master where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + Session["CLIENT_CODE"].ToString() + "'  and branch_status = '0'  AND  unit_code  IN (SELECT DISTINCT ( unit_code ) FROM  pay_employee_master  WHERE '" + Session["comp_code"].ToString() + "' =  pay_employee_master . comp_code  AND  pay_employee_master . client_code  = '" + Session["CLIENT_CODE"].ToString() + "' " + function + ")");
                //    unit_code = "'" + unit_code + "'";
                //    unit_code = unit_code.Replace(",", "','");
                //}
                //else
                //{
                //    Session["UNIT_CODE"] = ddl_rm_bm.SelectedValue;
                //unit_code = "pay_unit_master.unit_code = '" + ddl_unitcode.SelectedValue + "'";
                unit_code = "'" + ddl_branch_name.SelectedValue + "'";
                // }

                string[] abc = unit_code.Split(',');


                if (d.getsinglestring("select  pay_files_timesheet. unit_code  from pay_files_timesheet   where pay_files_timesheet.comp_code='" + Session["COMP_CODE"].ToString() + "' and pay_files_timesheet.client_Code='" + Session["CLIENT_CODE"].ToString() + "' and   month='" + txttodate.Text.Substring(0, 2) + "' and year='" + txttodate.Text.Substring(3) + "' and pay_files_timesheet.unit_code IN(" + unit_code + ") ") == "")
                {
                    foreach (object obj in abc)
                    {
                        d.operation("insert into pay_files_timesheet (comp_code, client_code, unit_code, file_name, description, month, year, uploaded_by, uploaded_date,state) values ('" + Session["COMP_CODE"].ToString() + "','" + Session["CLIENT_CODE"].ToString() + "'," + obj + ",'" + new_file_name + "','" + txt_document1.Text + "'," + int.Parse(txttodate.Text.Substring(0, 2)) + "," + int.Parse(txttodate.Text.Substring(3)) + ",'" + Session["LOGIN_ID"].ToString() + "',now(),'" + Session["state_name"].ToString() + "')");
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Attendance Sheet Upload Succsefully Please  Click on Approve to Approve Attendance !!');", true);
                    }
                }
                else
                {
                    foreach (object obj in abc)
                    {

                        d.operation("update pay_files_timesheet set file_name='" + new_file_name + "', description='" + txt_document1.Text + "', uploaded_by='" + Session["LOGIN_ID"].ToString() + "', uploaded_date=now() , flag = 0 ,status = NULL where comp_code='" + Session["COMP_CODE"].ToString() + "' and client_Code='" + Session["CLIENT_CODE"].ToString() + "'  and   month='" + txttodate.Text.Substring(0, 2) + "' and year='" + txttodate.Text.Substring(3) + "' and unit_code= " + obj + " ");
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Attendance Sheet Upload Succsefully ..!!  Please  Click on Approve to Approve Attendance!!');", true);
                    }
                }


            }

            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select only JPG, PNG and PDF Files  !!');", true);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please select only JPG, PNG and PDF Files !!!')", true);
                return;
            }





        }
    }
    public string GenerateFileName(string unit_code)
    {
        return unit_code + "_" + Guid.NewGuid();
    }
    protected void gridService_RowDataBound(object sender, GridViewRowEventArgs e)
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
            //e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gridService, "Select$" + e.Row.RowIndex);
        }
    }
    protected void btn_add_emp_Click(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        Session["client_code"] = Session["CLIENT_CODE"].ToString();
        Session["unit_code_addemp"] = ddl_branch_name.SelectedValue;
        ModalPopupExtender2.Show();
    }
    protected void btn_attendance_Click(object sender, EventArgs e)
    {
        string unit_code = "";
        string rm_code = "";

        unit_code = "'" + ddl_branch_name.SelectedValue + "'";

        Session["rm_CODE"] = ddl_rm_bm.SelectedValue;
        rm_code = " and pay_employee_master.rm_code = '" + Session["rm_CODE"].ToString() + "'";


        string ot_applicable = d.getsinglestring("Select ot_applicable from pay_client_master where client_code = '" + Session["CLIENT_CODE"].ToString() + "' and comp_code = '" + Session["comp_code"].ToString() + "'");


        string flag = d.getsinglestring("select flag from pay_unit_master where comp_code='" + Session["comp_code"].ToString() + "' and  unit_code IN (" + unit_code + ") and client_code='" + Session["CLIENT_CODE"].ToString() + "'");

        if (flag == "0" || flag == "1" || flag == "")
        {
            string sql = "", pay_attendance_muster = "pay_attendance_muster";
            string daterange = "concat(upper(DATE_FORMAT(str_to_date('" + hidden_year.Value + "-" + hidden_month.Value + "-01','%Y-%m-%d'), '%D %b %Y')),' TO ',upper(DATE_FORMAT(LAST_DAY('" + hidden_year.Value + "-" + hidden_month.Value + "-01'), '%D %b %Y'))) as fromtodate";
            string start_date_common = get_start_date();
            string btn_attendance = "" + 2 + "";
            int month1 = int.Parse(hidden_month.Value);
            int year1 = int.Parse(hidden_year.Value);
            int monthdays = DateTime.DaysInMonth(year1, month1);
            int end_date1 = monthdays;
            int i = 0;
            //rahul  start
            //string attendance = " and pay_attendance_muster.tot_days_present > 0";


            //string tempflag = d.getsinglestring("select  android_att_flag from pay_client_master where comp_code='" + Session["COMP_CODE"].ToString() + "' and client_code='" + ddl_client.SelectedValue.ToString() + "'");
            //string tempflag12 = d.getsinglestring("select  android_att_flag from pay_client_master where comp_code=(select comp_code from pay_employee_master where emp_code='" + Session["LOGIN_ID"].ToString() + "') and client_code=(select client_code from  pay_employee_master where emp_code='" + Session["LOGIN_ID"].ToString() + "')");

            string tempflag = d.getsinglestring("select  android_att_flag from pay_unit_master where comp_code='" + Session["COMP_CODE"].ToString() + "' and unit_code='" + ddl_branch_name.SelectedValue + "'");


            //if (tempflag == "yes")
            //{
            //    attendance = "";
            //}
            //end 
            if (ot_applicable == "1")
            {
                if (start_date_common != "" && start_date_common != "1")
                {
                    d.update_attendance(Session["COMP_CODE"].ToString(), Session["CLIENT_CODE"].ToString(), ddl_branch_name.SelectedValue, hidden_month.Value + "/" + hidden_year.Value, int.Parse(start_date_common), Session["state_name"].ToString());
                    //pay_attendance_muster = "pay_attendance_muster_diff pay_attendance_muster";
                    daterange = "concat(upper(DATE_FORMAT(str_to_date('" + ((int.Parse(hidden_month.Value) - 1) == 0 ? (int.Parse(hidden_year.Value) - 1).ToString() : hidden_year.Value) + "-" + ((int.Parse(hidden_month.Value) - 1) == 0 ? 12 : (int.Parse(hidden_month.Value) - 1)) + "-" + start_date_common + "','%Y-%m-%d'), '%D %b %Y')),' TO ',upper(DATE_FORMAT(str_to_date('" + hidden_year.Value + "-" + hidden_month.Value + "-" + (int.Parse(start_date_common) - 1) + "','%Y-%m-%d'), '%D %b %Y'))) as fromtodate";

                    //string ot_emp_code = d.getsinglestring("select emp_code from pay_ot_muster where emp_CODE='" + emp_code + "' AND MONTH = " + (int.Parse(hidden_month.Value) - 1) + " AND YEAR= " + hidden_year.Value);

                    int month = int.Parse(hidden_month.Value) - 1;
                    int year = int.Parse(hidden_year.Value);
                    if (month == 0) { month = 12; year = year - 1; }

                    // sql = "select (select client_name from pay_client_master where pay_client_master.client_code = pay_unit_master.client_code) as client_name,pay_unit_master.client_code,pay_unit_master.comp_code,concat(pay_unit_master.unit_add1,' , ',pay_unit_master.unit_city,' , ',pay_unit_master.state_name) as location , pay_unit_master.client_branch_code, pay_unit_master.unit_add2, " + daterange + ", pay_company_master.company_name, pay_company_master.address1, pay_company_master.PF_REG_NO, pay_company_master.company_pan_no, (select FIELD3 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'ESIC' and Field1=pay_company_master.state) as ESIC, (select FIELD2 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'GST' and client_Code is null) as GST, pay_employee_master.emp_name, pay_grade_master.grade_desc, date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date, " + d.get_calendar_days(int.Parse(start_date_common), hidden_month.Value + "/" + hidden_year.Value, 1) + "" + d.get_calendar_days(int.Parse(start_date_common), hidden_month.Value + "/" + hidden_year.Value, 3) + " pay_attendance_muster.tot_days_present,  pay_attendance_muster.tot_days_absent as absent,day(last_day(str_to_date('01/" + month + "/" + year + "','%d/%m/%Y'))) as 'total days',LocationHead_Name,LocationHead_mobileno,pay_ot_muster.TOT_OT from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code INNER JOIN pay_ot_muster ON pay_attendance_muster.emp_code = pay_ot_muster.emp_code AND pay_attendance_muster.comp_code = pay_ot_muster.comp_code AND pay_attendance_muster.UNIT_CODE = pay_ot_muster.UNIT_CODE and pay_attendance_muster.MONTH = pay_ot_muster.MONTH and pay_attendance_muster.YEAR = pay_ot_muster.YEAR left join pay_attendance_muster t2 on pay_attendance_muster.Year = t2.year and pay_attendance_muster.COMP_CODE = t2.COMP_CODE and pay_attendance_muster.UNIT_CODE = t2.UNIT_CODE and pay_attendance_muster.EMP_CODE = t2.EMP_CODE and t2.month = " + (int.Parse(hidden_month.Value) - 1) + " left outer join pay_ot_muster t3 on pay_ot_muster.YEAR = t3.YEAR and pay_ot_muster.UNIT_CODE = t3.UNIT_CODE and pay_ot_muster.EMP_CODE = t3.EMP_CODE and pay_ot_muster.COMP_CODE = t3.COMP_CODE AND t3.month = " + (int.Parse(hidden_month.Value) - 1) + " where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code = '" + ddl_unitcode.SelectedValue + "'  and  pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "'  and pay_ot_muster.month = '" + hidden_month.Value + "'  and pay_attendance_muster.tot_days_present > 0  and (str_to_date('" + hidden_year.Value + "-" + hidden_month.Value + "-" + (int.Parse(start_date_common) - 1) + "','%Y-%m-%d') >= pay_employee_master.joining_date and if(left_date is null,now(),left_date) >= str_to_date('" + hidden_year.Value + "-" + (int.Parse(hidden_month.Value) - 1) + "-" + start_date_common + "','%Y-%m-%d')) ORDER BY pay_employee_master.EMP_CODE";

                    sql = "select (select client_name from pay_client_master where pay_client_master.client_code = pay_unit_master.client_code) as client_name,pay_unit_master.client_code,pay_unit_master.comp_code,concat(pay_unit_master.unit_add1,' , ',pay_unit_master.unit_city,' , ',pay_unit_master.state_name) as location , pay_unit_master.client_branch_code, pay_unit_master.unit_add2, " + daterange + ", pay_company_master.company_name, pay_company_master.address1, pay_company_master.PF_REG_NO, pay_company_master.company_pan_no, (select FIELD3 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'ESIC' and Field1=pay_company_master.state) as ESIC, (select FIELD2 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'GST' and client_Code is null) as GST, pay_employee_master.emp_name, pay_grade_master.grade_desc, date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date, " + d.get_calendar_days(int.Parse(start_date_common), hidden_month.Value + "/" + hidden_year.Value, 1, 1) + "" + d.get_calendar_days(int.Parse(start_date_common), hidden_month.Value + "/" + hidden_year.Value, 3, 1) + " pay_attendance_muster.tot_days_present,  pay_attendance_muster.tot_days_absent as absent,day(last_day(str_to_date('01/" + month + "/" + year + "','%d/%m/%Y'))) as 'total days',LocationHead_Name,LocationHead_mobileno,pay_ot_muster.TOT_OT from pay_employee_master LEFT JOIN pay_attendance_muster ON pay_attendance_muster.emp_code = pay_employee_master.emp_code AND pay_attendance_muster.comp_code = pay_employee_master.comp_code  AND pay_attendance_muster.month =  '" + hidden_month.Value + "'   AND pay_attendance_muster.Year = '" + hidden_year.Value + "'   AND pay_attendance_muster.tot_days_present > 0  INNER JOIN pay_unit_master ON pay_employee_master.unit_code = pay_unit_master.unit_code AND pay_employee_master.comp_code = pay_unit_master.comp_code   left JOIN pay_grade_master ON pay_unit_master.comp_code = pay_grade_master.comp_code AND pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE  INNER JOIN pay_company_master ON pay_unit_master.comp_code = pay_company_master.comp_code  LEFT JOIN pay_ot_muster ON  pay_attendance_muster.emp_code = pay_ot_muster.emp_code AND pay_attendance_muster.comp_code = pay_ot_muster.comp_code  AND pay_attendance_muster.UNIT_CODE = pay_ot_muster.UNIT_CODE  AND pay_attendance_muster.MONTH = pay_ot_muster.MONTH  AND pay_attendance_muster.YEAR = pay_ot_muster.YEAR  AND pay_ot_muster.month =  '" + hidden_month.Value + "'  LEFT JOIN pay_attendance_muster t2   ON " + year + "= t2.year AND pay_company_master.COMP_CODE = t2.COMP_CODE  AND pay_unit_master.UNIT_CODE = t2.UNIT_CODE AND pay_employee_master.EMP_CODE = t2.EMP_CODE  AND t2.month ='" + month + "'  AND t2.tot_days_present > 0 LEFT OUTER JOIN pay_ot_muster t3   ON " + year + " = t3.YEAR  AND pay_unit_master.UNIT_CODE = t3.UNIT_CODE AND pay_employee_master.EMP_CODE = t3.EMP_CODE AND pay_company_master.COMP_CODE = t3.COMP_CODE   AND t3.month = '" + month + "' WHERE pay_company_master.comp_code =  '" + Session["comp_code"].ToString() + "'  AND pay_unit_master.unit_code IN( " + unit_code + ") AND pay_attendance_muster.month =  '" + hidden_month.Value + "'   AND pay_attendance_muster.Year = '" + hidden_year.Value + "' ORDER BY pay_employee_master.emp_name";
                }
                else
                {
                    sql = "select (select client_name from pay_client_master where pay_client_master.client_code = pay_unit_master.client_code) as client_name,pay_unit_master.client_code,pay_unit_master.comp_code,concat(pay_unit_master.unit_add1,' , ',pay_unit_master.unit_city,' , ',pay_unit_master.state_name) as location , pay_unit_master.client_branch_code, pay_unit_master.unit_add2, " + daterange + ", pay_company_master.company_name, pay_company_master.address1, pay_company_master.PF_REG_NO, pay_company_master.company_pan_no, (select FIELD3 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'ESIC' and Field1=pay_company_master.state) as ESIC, (select FIELD2 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'GST' and client_Code is null) as GST, pay_employee_master.emp_name, pay_grade_master.grade_desc, date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date, case when DAY01 = '0' then 'A' else DAY01 end as DAY01, case when DAY02 = '0' then 'A' else DAY02 end as DAY02, case when DAY03 = '0' then 'A' else DAY03 end as DAY03, case when DAY04 = '0' then 'A' else DAY04 end as DAY04, case when DAY05 = '0' then 'A' else DAY05 end as DAY05, case when DAY06 = '0' then 'A' else DAY06 end as DAY06, case when DAY07 = '0' then 'A' else DAY07 end as DAY07, case when DAY08 = '0' then 'A' else DAY08 end as DAY08, case when DAY09 = '0' then 'A' else DAY09 end as DAY09, case when DAY10 = '0' then 'A' else DAY10 end as DAY10, case when DAY11 = '0' then 'A' else DAY11 end as DAY11, case when DAY12 = '0' then 'A' else DAY12 end as DAY12, case when DAY13 = '0' then 'A' else DAY13 end as DAY13, case when DAY14 = '0' then 'A' else DAY14 end as DAY14, case when DAY15 = '0' then 'A' else DAY15 end as DAY15, case when DAY16 = '0' then 'A' else DAY16 end as DAY16, case when DAY17 = '0' then 'A' else DAY17 end as DAY17, case when DAY18 = '0' then 'A' else DAY18 end as DAY18, case when DAY19 = '0' then 'A' else DAY19 end as DAY19, case when DAY20 = '0' then 'A' else DAY20 end as DAY20, case when DAY21 = '0' then 'A' else DAY21 end as DAY21, case when DAY22 = '0' then 'A' else DAY22 end as DAY22, case when DAY23 = '0' then 'A' else DAY23 end as DAY23, case when DAY24 = '0' then 'A' else DAY24 end as DAY24, case when DAY25 = '0' then 'A' else DAY25 end as DAY25, case when DAY26 = '0' then 'A' else DAY26 end as DAY26, case when DAY27 = '0' then 'A' else DAY27 end as DAY27, case when DAY28 = '0' then 'A' else DAY28 end as DAY28, case when DAY29 = '0' then 'A' else DAY29 end as DAY29, case when DAY30 = '0' then 'A' else DAY30 end as DAY30, case when DAY31 = '0' then 'A' else DAY31 end as DAY31,OT_DAY01 , OT_DAY02 , OT_DAY03 , OT_DAY04 , OT_DAY05 , OT_DAY06 , OT_DAY07 , OT_DAY08 , OT_DAY09 , OT_DAY10 , OT_DAY11 , OT_DAY12 , OT_DAY13 , OT_DAY14 , OT_DAY15 , OT_DAY16 , OT_DAY17 , OT_DAY18 , OT_DAY19 , OT_DAY20 , OT_DAY21 , OT_DAY22 , OT_DAY23 , OT_DAY24 , OT_DAY25 , OT_DAY26 , OT_DAY27 , OT_DAY28 , OT_DAY29 , OT_DAY30 , OT_DAY31,TOT_OT, pay_attendance_muster.tot_days_present,pay_attendance_muster.tot_days_absent AS 'absent', DAY(LAST_DAY('" + hidden_year.Value + "-" + hidden_month.Value + "-1')) AS 'total days',LocationHead_Name,LocationHead_mobileno from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code LEFT JOIN pay_ot_muster ON pay_attendance_muster.emp_code = pay_ot_muster.emp_code AND pay_attendance_muster.comp_code = pay_ot_muster.comp_code AND pay_attendance_muster.UNIT_CODE = pay_ot_muster.UNIT_CODE and pay_attendance_muster.MONTH = pay_ot_muster.MONTH and pay_attendance_muster.YEAR = pay_ot_muster.YEAR where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code IN( " + unit_code + ") and pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "' ORDER BY pay_employee_master.emp_name";
                }

                i = 1;
            }
            else
            {

                if (start_date_common != "" && start_date_common != "1")
                {
                    d.update_attendance(Session["COMP_CODE"].ToString(), Session["CLIENT_CODE"].ToString(), ddl_branch_name.SelectedValue, hidden_month.Value + "/" + hidden_year.Value, int.Parse(start_date_common), Session["state_name"].ToString());
                    //pay_attendance_muster = "pay_attendance_muster_diff pay_attendance_muster";
                    daterange = "concat(upper(DATE_FORMAT(str_to_date('" + hidden_year.Value + "-" + (int.Parse(hidden_month.Value) - 1) + "-" + start_date_common + "','%Y-%m-%d'), '%D %b %Y')),' TO ',upper(DATE_FORMAT(str_to_date('" + hidden_year.Value + "-" + hidden_month.Value + "-" + (int.Parse(start_date_common) - 1) + "','%Y-%m-%d'), '%D %b %Y'))) as fromtodate";

                    //if (tempflag == "yes")
                    //{
                    //    sql = "";
                    //    ot_flag1 = 1;
                    //    string get_otday = d.get_calendar_days(int.Parse(start_date_common), hidden_month.Value + "/" + hidden_year.Value, 4, 1);
                    //    if (!get_otday.Contains("OT_DAILY_DAY31"))
                    //    {
                    //        get_otday = get_otday + " 0 as 'OT_DAILY_DAY31',";
                    //    }
                    //    if (!get_otday.Contains("OT_DAILY_DAY30"))
                    //    {
                    //        get_otday = get_otday + " 0 as 'OT_DAY30',";
                    //    }
                    //    if (!get_otday.Contains("OT_DAILY_DAY29"))
                    //    {
                    //        get_otday = get_otday + " 0 as 'OT_DAILY_DAY29',";
                    //    }
                    //// sql = "select (select client_name from pay_client_master where pay_client_master.client_code = pay_unit_master.client_code) as client_name,pay_unit_master.client_code,pay_unit_master.comp_code,concat(pay_unit_master.unit_add1,' , ',pay_unit_master.unit_city,' , ',pay_unit_master.state_name) as location , pay_unit_master.client_branch_code, pay_unit_master.unit_add2, " + daterange + ", pay_company_master.company_name, pay_company_master.address1, pay_company_master.PF_REG_NO, pay_company_master.company_pan_no, (select FIELD3 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'ESIC' and Field1=pay_company_master.state) as ESIC, (select FIELD2 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'GST' and client_Code is null) as GST, pay_employee_master.emp_name, pay_grade_master.grade_desc, date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date," + d.get_calendar_days(int.Parse(start_date_common), hidden_month.Value + "/" + hidden_year.Value, 1, 1) + " " + get_otday + " pay_attendance_muster.tot_days_present,  pay_attendance_muster.tot_days_absent as absent,pay_attendance_muster.tot_working_days as 'total days',LocationHead_Name,LocationHead_mobileno,  IFNULL(`pay_daily_ot_muster`.`TOTAL_OT`, 0)  AS 'TOTAL_OT' from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code inner join pay_daily_ot_muster on  pay_daily_ot_muster . emp_code  =  pay_employee_master . emp_code  AND  pay_daily_ot_muster . comp_code  =  pay_employee_master . comp_code  left join pay_attendance_muster t2 on  t2.year = " + (int.Parse(hidden_month.Value) == 1 ? int.Parse(hidden_year.Value) - 1 : int.Parse(hidden_year.Value)) + "  and pay_employee_master.COMP_CODE = t2.COMP_CODE and pay_employee_master.UNIT_CODE = t2.UNIT_CODE and pay_employee_master.EMP_CODE = t2.EMP_CODE and t2.month = " + (int.Parse(hidden_month.Value) == 1 ? 12 : int.Parse(hidden_month.Value) - 1) + " LEFT JOIN `pay_daily_ot_muster` t4 ON `t4`.`year` = " + (int.Parse(hidden_month.Value) == 1 ? int.Parse(hidden_year.Value) - 1 : int.Parse(hidden_year.Value)) + "  AND `pay_employee_master`.`COMP_CODE` = `t4`.`COMP_CODE` AND `pay_employee_master`.`UNIT_CODE` = `t4`.`UNIT_CODE` AND `pay_employee_master`.`EMP_CODE` = `t4`.`EMP_CODE` AND `t4`.`month` = " + (int.Parse(hidden_month.Value) == 1 ? 12 : int.Parse(hidden_month.Value) - 1) + " where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code IN (" + unit_code + ")  and  pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "' " + attendance + " ORDER BY pay_employee_master.EMP_CODE";
                    //    sql = "select (select client_name from pay_client_master where pay_client_master.client_code = pay_unit_master.client_code) as client_name,pay_unit_master.client_code,pay_unit_master.comp_code,concat(pay_unit_master.unit_add1,' , ',pay_unit_master.unit_city,' , ',pay_unit_master.state_name) as location , pay_unit_master.client_branch_code, pay_unit_master.unit_add2, " + daterange + ", pay_company_master.company_name, pay_company_master.address1, pay_company_master.PF_REG_NO, pay_company_master.company_pan_no, (select FIELD3 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'ESIC' and Field1=pay_company_master.state) as ESIC, (select FIELD2 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'GST' and client_Code is null) as GST, pay_employee_master.emp_name, pay_grade_master.grade_desc, date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date," + d.get_calendar_days(int.Parse(start_date_common), hidden_month.Value + "/" + hidden_year.Value, 1, 1) + " " + get_otday + " pay_attendance_muster.tot_days_present,  pay_attendance_muster.tot_days_absent as absent,pay_attendance_muster.tot_working_days as 'total days',LocationHead_Name,LocationHead_mobileno, (IFNULL(`pay_daily_ot_muster`.`TOTAL_OT`, 0)+IFNULL(`t4`.`TOTAL_OT`, 0))  AS 'TOTAL_OT' from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code inner join pay_daily_ot_muster on  pay_daily_ot_muster . emp_code  =  pay_employee_master . emp_code  AND  pay_daily_ot_muster . comp_code  =  pay_employee_master . comp_code  left join pay_attendance_muster t2 on  t2.year = " + (int.Parse(hidden_month.Value) == 1 ? int.Parse(hidden_year.Value) - 1 : int.Parse(hidden_year.Value)) + "  and pay_employee_master.COMP_CODE = t2.COMP_CODE and pay_employee_master.UNIT_CODE = t2.UNIT_CODE and pay_employee_master.EMP_CODE = t2.EMP_CODE and t2.month = " + (int.Parse(hidden_month.Value) == 1 ? 12 : int.Parse(hidden_month.Value) - 1) + " LEFT JOIN `pay_daily_ot_muster` t4 ON `t4`.`year` = " + (int.Parse(hidden_month.Value) == 1 ? int.Parse(hidden_year.Value) - 1 : int.Parse(hidden_year.Value)) + "  AND `pay_employee_master`.`COMP_CODE` = `t4`.`COMP_CODE` AND `pay_employee_master`.`UNIT_CODE` = `t4`.`UNIT_CODE` AND `pay_employee_master`.`EMP_CODE` = `t4`.`EMP_CODE` AND `t4`.`month` = " + (int.Parse(hidden_month.Value) == 1 ? 12 : int.Parse(hidden_month.Value) - 1) + " where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code IN (" + unit_code + ")  and  pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "' group by pay_employee_master.emp_code ORDER BY pay_employee_master.emp_name";
                    //}
                    //else
                    //{
                    sql = "select (select client_name from pay_client_master where pay_client_master.client_code = pay_unit_master.client_code) as client_name,pay_unit_master.client_code,pay_unit_master.comp_code,concat(pay_unit_master.unit_add1,' , ',pay_unit_master.unit_city,' , ',pay_unit_master.state_name) as location , pay_unit_master.client_branch_code, pay_unit_master.unit_add2, " + daterange + ", pay_company_master.company_name, pay_company_master.address1, pay_company_master.PF_REG_NO, pay_company_master.company_pan_no, (select FIELD3 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'ESIC' and Field1=pay_company_master.state) as ESIC, (select FIELD2 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'GST' and client_Code is null) as GST, pay_employee_master.emp_name, pay_grade_master.grade_desc, date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date, " + d.get_calendar_days(int.Parse(start_date_common), hidden_month.Value + "/" + hidden_year.Value, 1, 1) + " pay_attendance_muster.tot_days_present,  pay_attendance_muster.tot_days_absent as absent,pay_attendance_muster.tot_working_days as 'total days',LocationHead_Name,LocationHead_mobileno from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code left join pay_attendance_muster t2 on  t2.year = " + (int.Parse(hidden_month.Value) == 1 ? int.Parse(hidden_year.Value) - 1 : int.Parse(hidden_year.Value)) + " and pay_employee_master.COMP_CODE = t2.COMP_CODE and pay_employee_master.UNIT_CODE = t2.UNIT_CODE and pay_employee_master.EMP_CODE = t2.EMP_CODE and t2.month = " + (int.Parse(hidden_month.Value) == 1 ? 12 : int.Parse(hidden_month.Value) - 1) + " where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code IN (" + unit_code + ")  and  pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "' " + rm_code + " ORDER BY pay_employee_master.emp_name";

                    //}


                }
                // attendaces 21-20 cycle end and 1-31 days satrt
                else
                {
                    //sql = "select (select client_name from pay_client_master where pay_client_master.client_code = pay_unit_master.client_code) as client_name,pay_unit_master.client_code,pay_unit_master.comp_code,concat(pay_unit_master.unit_add1,' , ',pay_unit_master.unit_city,' , ',pay_unit_master.state_name) as location , pay_unit_master.client_branch_code, pay_unit_master.unit_add2, " + daterange + ", pay_company_master.company_name, pay_company_master.address1, pay_company_master.PF_REG_NO, pay_company_master.company_pan_no, (select FIELD3 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'ESIC' and Field1=pay_company_master.state) as ESIC, (select FIELD2 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'GST' and client_Code is null) as GST, pay_employee_master.emp_name, pay_grade_master.grade_desc, date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date, case when DAY01 = '0' then 'A' else DAY01 end as DAY01, case when DAY02 = '0' then 'A' else DAY02 end as DAY02, case when DAY03 = '0' then 'A' else DAY03 end as DAY03, case when DAY04 = '0' then 'A' else DAY04 end as DAY04, case when DAY05 = '0' then 'A' else DAY05 end as DAY05, case when DAY06 = '0' then 'A' else DAY06 end as DAY06, case when DAY07 = '0' then 'A' else DAY07 end as DAY07, case when DAY08 = '0' then 'A' else DAY08 end as DAY08, case when DAY09 = '0' then 'A' else DAY09 end as DAY09, case when DAY10 = '0' then 'A' else DAY10 end as DAY10, case when DAY11 = '0' then 'A' else DAY11 end as DAY11, case when DAY12 = '0' then 'A' else DAY12 end as DAY12, case when DAY13 = '0' then 'A' else DAY13 end as DAY13, case when DAY14 = '0' then 'A' else DAY14 end as DAY14, case when DAY15 = '0' then 'A' else DAY15 end as DAY15, case when DAY16 = '0' then 'A' else DAY16 end as DAY16, case when DAY17 = '0' then 'A' else DAY17 end as DAY17, case when DAY18 = '0' then 'A' else DAY18 end as DAY18, case when DAY19 = '0' then 'A' else DAY19 end as DAY19, case when DAY20 = '0' then 'A' else DAY20 end as DAY20, case when DAY21 = '0' then 'A' else DAY21 end as DAY21, case when DAY22 = '0' then 'A' else DAY22 end as DAY22, case when DAY23 = '0' then 'A' else DAY23 end as DAY23, case when DAY24 = '0' then 'A' else DAY24 end as DAY24, case when DAY25 = '0' then 'A' else DAY25 end as DAY25, case when DAY26 = '0' then 'A' else DAY26 end as DAY26, case when DAY27 = '0' then 'A' else DAY27 end as DAY27, case when DAY28 = '0' then 'A' else DAY28 end as DAY28, case when DAY29 = '0' then 'A' else DAY29 end as DAY29, case when DAY30 = '0' then 'A' else DAY30 end as DAY30, case when DAY31 = '0' then 'A' else DAY31 end as DAY31, tot_days_present, tot_days_absent as absent,DAY(LAST_DAY('" + hidden_year.Value + "-" + hidden_month.Value + "-1')) as 'total days',LocationHead_Name,LocationHead_mobileno from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code IN (" + unit_code + ") and pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "' " + attendance + " ORDER BY pay_employee_master.EMP_CODE";
                    daterange = "concat(upper(DATE_FORMAT(str_to_date('" + hidden_year.Value + "-" + (int.Parse(hidden_month.Value)) + "-" + start_date_common + "','%Y-%m-%d'), '%D %b %Y')),' TO ',upper(DATE_FORMAT(str_to_date('" + hidden_year.Value + "-" + hidden_month.Value + "-" + end_date1 + "','%Y-%m-%d'), '%D %b %Y'))) as fromtodate";

                    // sql = "select (select client_name from pay_client_master where pay_client_master.client_code = pay_unit_master.client_code) as client_name,pay_unit_master.client_code,pay_unit_master.comp_code,concat(pay_unit_master.unit_add1,' , ',pay_unit_master.unit_city,' , ',pay_unit_master.state_name) as location , pay_unit_master.client_branch_code, pay_unit_master.unit_add2, " + daterange + ", pay_company_master.company_name, pay_company_master.address1, pay_company_master.PF_REG_NO, pay_company_master.company_pan_no, (select FIELD3 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'ESIC' and Field1=pay_company_master.state) as ESIC, (select FIELD2 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'GST' and client_Code is null) as GST, pay_employee_master.emp_name, pay_grade_master.grade_desc, date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date, case when DAY01 = '0' then 'A' else DAY01 end as DAY01, case when DAY02 = '0' then 'A' else DAY02 end as DAY02, case when DAY03 = '0' then 'A' else DAY03 end as DAY03, case when DAY04 = '0' then 'A' else DAY04 end as DAY04, case when DAY05 = '0' then 'A' else DAY05 end as DAY05, case when DAY06 = '0' then 'A' else DAY06 end as DAY06, case when DAY07 = '0' then 'A' else DAY07 end as DAY07, case when DAY08 = '0' then 'A' else DAY08 end as DAY08, case when DAY09 = '0' then 'A' else DAY09 end as DAY09, case when DAY10 = '0' then 'A' else DAY10 end as DAY10, case when DAY11 = '0' then 'A' else DAY11 end as DAY11, case when DAY12 = '0' then 'A' else DAY12 end as DAY12, case when DAY13 = '0' then 'A' else DAY13 end as DAY13, case when DAY14 = '0' then 'A' else DAY14 end as DAY14, case when DAY15 = '0' then 'A' else DAY15 end as DAY15, case when DAY16 = '0' then 'A' else DAY16 end as DAY16, case when DAY17 = '0' then 'A' else DAY17 end as DAY17, case when DAY18 = '0' then 'A' else DAY18 end as DAY18, case when DAY19 = '0' then 'A' else DAY19 end as DAY19, case when DAY20 = '0' then 'A' else DAY20 end as DAY20, case when DAY21 = '0' then 'A' else DAY21 end as DAY21, case when DAY22 = '0' then 'A' else DAY22 end as DAY22, case when DAY23 = '0' then 'A' else DAY23 end as DAY23, case when DAY24 = '0' then 'A' else DAY24 end as DAY24, case when DAY25 = '0' then 'A' else DAY25 end as DAY25, case when DAY26 = '0' then 'A' else DAY26 end as DAY26, case when DAY27 = '0' then 'A' else DAY27 end as DAY27, case when DAY28 = '0' then 'A' else DAY28 end as DAY28, case when DAY29 = '0' then 'A' else DAY29 end as DAY29, case when DAY30 = '0' then 'A' else DAY30 end as DAY30, case when DAY31 = '0' then 'A' else DAY31 end as DAY31, pay_attendance_muster. tot_days_present ,pay_attendance_muster. tot_days_absent  AS 'absent',DAY(LAST_DAY('" + hidden_year.Value + "-" + hidden_month.Value + "-1')) as 'total days',LocationHead_Name,LocationHead_mobileno from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code inner join pay_daily_ot_muster on  pay_daily_ot_muster . emp_code  =  pay_employee_master . emp_code  AND  pay_daily_ot_muster . comp_code  =  pay_employee_master . comp_code  where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code = '" + ddl_unitcode.SelectedValue + "' and pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "' " + attendance + " ORDER BY pay_employee_master.EMP_CODE";
                    //if (((Session["comp_code"].ToString() == "C01") && (ddl_unitcode.SelectedValue == "U951")) || ((Session["comp_code"].ToString() == "C02") && (ddl_unitcode.SelectedValue == "U1036")))
                    //if (tempflag == "yes")
                    //{
                    //    sql = "";
                    //    ot_flag1 = 1;
                    ////sql = "select (select client_name from pay_client_master where pay_client_master.client_code = pay_unit_master.client_code) as client_name,pay_unit_master.client_code,pay_unit_master.comp_code,concat(pay_unit_master.unit_add1,' , ',pay_unit_master.unit_city,' , ',pay_unit_master.state_name) as location , pay_unit_master.client_branch_code, pay_unit_master.unit_add2, " + daterange + ", pay_company_master.company_name, pay_company_master.address1, pay_company_master.PF_REG_NO, pay_company_master.company_pan_no, (select FIELD3 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'ESIC' and Field1=pay_company_master.state) as ESIC, (select FIELD2 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'GST' and client_Code is null) as GST, pay_employee_master.emp_name, pay_grade_master.grade_desc, date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date, case when DAY01 = '0' then 'A' else DAY01 end as DAY01, case when DAY02 = '0' then 'A' else DAY02 end as DAY02, case when DAY03 = '0' then 'A' else DAY03 end as DAY03, case when DAY04 = '0' then 'A' else DAY04 end as DAY04, case when DAY05 = '0' then 'A' else DAY05 end as DAY05, case when DAY06 = '0' then 'A' else DAY06 end as DAY06, case when DAY07 = '0' then 'A' else DAY07 end as DAY07, case when DAY08 = '0' then 'A' else DAY08 end as DAY08, case when DAY09 = '0' then 'A' else DAY09 end as DAY09, case when DAY10 = '0' then 'A' else DAY10 end as DAY10, case when DAY11 = '0' then 'A' else DAY11 end as DAY11, case when DAY12 = '0' then 'A' else DAY12 end as DAY12, case when DAY13 = '0' then 'A' else DAY13 end as DAY13, case when DAY14 = '0' then 'A' else DAY14 end as DAY14, case when DAY15 = '0' then 'A' else DAY15 end as DAY15, case when DAY16 = '0' then 'A' else DAY16 end as DAY16, case when DAY17 = '0' then 'A' else DAY17 end as DAY17, case when DAY18 = '0' then 'A' else DAY18 end as DAY18, case when DAY19 = '0' then 'A' else DAY19 end as DAY19, case when DAY20 = '0' then 'A' else DAY20 end as DAY20, case when DAY21 = '0' then 'A' else DAY21 end as DAY21, case when DAY22 = '0' then 'A' else DAY22 end as DAY22, case when DAY23 = '0' then 'A' else DAY23 end as DAY23, case when DAY24 = '0' then 'A' else DAY24 end as DAY24, case when DAY25 = '0' then 'A' else DAY25 end as DAY25, case when DAY26 = '0' then 'A' else DAY26 end as DAY26, case when DAY27 = '0' then 'A' else DAY27 end as DAY27, case when DAY28 = '0' then 'A' else DAY28 end as DAY28, case when DAY29 = '0' then 'A' else DAY29 end as DAY29, case when DAY30 = '0' then 'A' else DAY30 end as DAY30, case when DAY31 = '0' then 'A' else DAY31 end as DAY31, pay_attendance_muster. tot_days_present ,pay_attendance_muster. tot_days_absent  AS 'absent',DAY(LAST_DAY('" + hidden_year.Value + "-" + hidden_month.Value + "-1')) as 'total days',LocationHead_Name,LocationHead_mobileno,SUBSTR(sec_to_time( OT_DAILY_DAY01 ),1,8) as ot_daily_day01,SUBSTR(sec_to_time( OT_DAILY_DAY02 ),1,8) as ot_daily_day02,SUBSTR(sec_to_time( OT_DAILY_DAY03 ),1,8) as ot_daily_day03,SUBSTR(sec_to_time( OT_DAILY_DAY04 ),1,8) as ot_daily_day04,SUBSTR(sec_to_time( OT_DAILY_DAY05 ),1,8) as ot_daily_day05,SUBSTR(sec_to_time( OT_DAILY_DAY06 ),1,8) as ot_daily_day06,SUBSTR(sec_to_time( OT_DAILY_DAY07 ),1,8) as ot_daily_day07,SUBSTR(sec_to_time( OT_DAILY_DAY08 ),1,8) as ot_daily_day08,SUBSTR(sec_to_time( OT_DAILY_DAY09 ),1,8) as ot_daily_day09,SUBSTR(sec_to_time( OT_DAILY_DAY10 ),1,8) as ot_daily_day10,SUBSTR(sec_to_time( OT_DAILY_DAY11 ),1,8) as ot_daily_day11,SUBSTR(sec_to_time( OT_DAILY_DAY12 ),1,8) as ot_daily_day12,SUBSTR(sec_to_time( OT_DAILY_DAY13 ),1,8) as ot_daily_day13,SUBSTR(sec_to_time( OT_DAILY_DAY14 ),1,8) as ot_daily_day14,SUBSTR(sec_to_time( OT_DAILY_DAY15 ),1,8) as ot_daily_day15,SUBSTR(sec_to_time( OT_DAILY_DAY16 ),1,8) as ot_daily_day16,SUBSTR(sec_to_time( OT_DAILY_DAY17 ),1,8) as ot_daily_day17,SUBSTR(sec_to_time( OT_DAILY_DAY18 ),1,8) as ot_daily_day18,SUBSTR(sec_to_time( OT_DAILY_DAY19 ),1,8) as ot_daily_day19,SUBSTR(sec_to_time( OT_DAILY_DAY20 ),1,8) as ot_daily_day20,SUBSTR(sec_to_time( OT_DAILY_DAY21 ),1,8) as ot_daily_day21,SUBSTR(sec_to_time( OT_DAILY_DAY22 ),1,8) as ot_daily_day22,SUBSTR(sec_to_time( OT_DAILY_DAY23 ),1,8) as ot_daily_day23,SUBSTR(sec_to_time( OT_DAILY_DAY24 ),1,8) as ot_daily_day24,SUBSTR(sec_to_time( OT_DAILY_DAY25 ),1,8) as ot_daily_day25,SUBSTR(sec_to_time( OT_DAILY_DAY26 ),1,8) as ot_daily_day26,SUBSTR(sec_to_time( OT_DAILY_DAY27 ),1,8) as ot_daily_day27,SUBSTR(sec_to_time( OT_DAILY_DAY28 ),1,8) as ot_daily_day28,SUBSTR(sec_to_time( OT_DAILY_DAY29 ),1,8) as ot_daily_day29,SUBSTR(sec_to_time( OT_DAILY_DAY30 ),1,8) as ot_daily_day30,SUBSTR(sec_to_time( OT_DAILY_DAY31 ),1,8) as ot_daily_day31,SUBSTR(sec_to_time(  TOTAL_OT  ),1,8) as  TOTAL_OT   from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code inner join pay_daily_ot_muster on  pay_daily_ot_muster . emp_code  =  pay_employee_master . emp_code  AND  pay_daily_ot_muster . comp_code  =  pay_employee_master . comp_code  where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code = '" + ddl_unitcode.SelectedValue + "' and pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "' " + attendance + " ORDER BY pay_employee_master.EMP_CODE";
                    //    sql = "SELECT (SELECT `client_name` FROM `pay_client_master` WHERE `pay_client_master`.`client_code` = `pay_unit_master`.`client_code`) AS 'client_name', `pay_unit_master`.`client_code`, `pay_unit_master`.`comp_code`, CONCAT(`pay_unit_master`.`unit_add1`, ' , ', `pay_unit_master`.`unit_city`, ' , ', `pay_unit_master`.`state_name`) AS 'location', `pay_unit_master`.`client_branch_code`, `pay_unit_master`.`unit_add2`, " + daterange + ", `pay_company_master`.`company_name`, `pay_company_master`.`address1`, `pay_company_master`.`PF_REG_NO`, `pay_company_master`.`company_pan_no`, (SELECT `FIELD3` FROM `pay_zone_master` WHERE `comp_code` = `pay_company_master`.`comp_code` AND `type` = 'ESIC' AND `Field1` = `pay_company_master`.`state`) AS 'ESIC', (SELECT `FIELD2` FROM `pay_zone_master` WHERE `comp_code` = `pay_company_master`.`comp_code` AND `type` = 'GST' AND `client_Code` IS NULL) AS 'GST', `pay_employee_master`.`emp_name`, `pay_grade_master`.`grade_desc`, DATE_FORMAT(`pay_employee_master`.`joining_date`, '%d-%m-%Y') AS 'joining_date', CASE WHEN `DAY01` = '0' THEN 'A' ELSE `DAY01` END AS 'DAY01', CASE WHEN `DAY02` = '0' THEN 'A' ELSE `DAY02` END AS 'DAY02', CASE WHEN `DAY03` = '0' THEN 'A' ELSE `DAY03` END AS 'DAY03', CASE WHEN `DAY04` = '0' THEN 'A' ELSE `DAY04` END AS 'DAY04', CASE WHEN `DAY05` = '0' THEN 'A' ELSE `DAY05` END AS 'DAY05', CASE WHEN `DAY06` = '0' THEN 'A' ELSE `DAY06` END AS 'DAY06', CASE WHEN `DAY07` = '0' THEN 'A' ELSE `DAY07` END AS 'DAY07', CASE WHEN `DAY08` = '0' THEN 'A' ELSE `DAY08` END AS 'DAY08', CASE WHEN `DAY09` = '0' THEN 'A' ELSE `DAY09` END AS 'DAY09', CASE WHEN `DAY10` = '0' THEN 'A' ELSE `DAY10` END AS 'DAY10', CASE WHEN `DAY11` = '0' THEN 'A' ELSE `DAY11` END AS 'DAY11', CASE WHEN `DAY12` = '0' THEN 'A' ELSE `DAY12` END AS 'DAY12', CASE WHEN `DAY13` = '0' THEN 'A' ELSE `DAY13` END AS 'DAY13', CASE WHEN `DAY14` = '0' THEN 'A' ELSE `DAY14` END AS 'DAY14', CASE WHEN `DAY15` = '0' THEN 'A' ELSE `DAY15` END AS 'DAY15', CASE WHEN `DAY16` = '0' THEN 'A' ELSE `DAY16` END AS 'DAY16', CASE WHEN `DAY17` = '0' THEN 'A' ELSE `DAY17` END AS 'DAY17', CASE WHEN `DAY18` = '0' THEN 'A' ELSE `DAY18` END AS 'DAY18', CASE WHEN `DAY19` = '0' THEN 'A' ELSE `DAY19` END AS 'DAY19', CASE WHEN `DAY20` = '0' THEN 'A' ELSE `DAY20` END AS 'DAY20', CASE WHEN `DAY21` = '0' THEN 'A' ELSE `DAY21` END AS 'DAY21', CASE WHEN `DAY22` = '0' THEN 'A' ELSE `DAY22` END AS 'DAY22', CASE WHEN `DAY23` = '0' THEN 'A' ELSE `DAY23` END AS 'DAY23', CASE WHEN `DAY24` = '0' THEN 'A' ELSE `DAY24` END AS 'DAY24', CASE WHEN `DAY25` = '0' THEN 'A' ELSE `DAY25` END AS 'DAY25', CASE WHEN `DAY26` = '0' THEN 'A' ELSE `DAY26` END AS 'DAY26', CASE WHEN `DAY27` = '0' THEN 'A' ELSE `DAY27` END AS 'DAY27', CASE WHEN `DAY28` = '0' THEN 'A' ELSE `DAY28` END AS 'DAY28', CASE WHEN `DAY29` = '0' THEN 'A' ELSE `DAY29` END AS 'DAY29', CASE WHEN `DAY30` = '0' THEN 'A' ELSE `DAY30` END AS 'DAY30', CASE WHEN `DAY31` = '0' THEN 'A' ELSE `DAY31` END AS 'DAY31', `pay_attendance_muster`.`tot_days_present`, `pay_attendance_muster`.`tot_days_absent` AS 'absent', DAY(LAST_DAY('" + hidden_year.Value + "-" + hidden_month.Value + "-1')) AS 'total days', `LocationHead_Name`, `LocationHead_mobileno`, `OT_DAILY_DAY01` AS 'ot_daily_day01', `OT_DAILY_DAY02` AS 'ot_daily_day02', `OT_DAILY_DAY03` AS 'ot_daily_day03', `OT_DAILY_DAY04` AS 'ot_daily_day04', `OT_DAILY_DAY05` AS 'ot_daily_day05', `OT_DAILY_DAY06` AS 'ot_daily_day06', `OT_DAILY_DAY07` AS 'ot_daily_day07', `OT_DAILY_DAY08` AS 'ot_daily_day08', `OT_DAILY_DAY09` AS 'ot_daily_day09', `OT_DAILY_DAY10` AS 'ot_daily_day10', `OT_DAILY_DAY11` AS 'ot_daily_day11', `OT_DAILY_DAY12` AS 'ot_daily_day12', `OT_DAILY_DAY13` AS 'ot_daily_day13', `OT_DAILY_DAY14` AS 'ot_daily_day14', `OT_DAILY_DAY15` AS 'ot_daily_day15', `OT_DAILY_DAY16` AS 'ot_daily_day16', `OT_DAILY_DAY17` AS 'ot_daily_day17', `OT_DAILY_DAY18` AS 'ot_daily_day18', `OT_DAILY_DAY19` AS 'ot_daily_day19', `OT_DAILY_DAY20` AS 'ot_daily_day20', `OT_DAILY_DAY21` AS 'ot_daily_day21', `OT_DAILY_DAY22` AS 'ot_daily_day22', `OT_DAILY_DAY23` AS 'ot_daily_day23', `OT_DAILY_DAY24` AS 'ot_daily_day24', `OT_DAILY_DAY25` AS 'ot_daily_day25', `OT_DAILY_DAY26` AS 'ot_daily_day26', `OT_DAILY_DAY27` AS 'ot_daily_day27', `OT_DAILY_DAY28` AS 'ot_daily_day28', `OT_DAILY_DAY29` AS 'ot_daily_day29', `OT_DAILY_DAY30` AS 'ot_daily_day30', `OT_DAILY_DAY31` AS 'ot_daily_day31', `TOTAL_OT` AS 'TOTAL_OT' from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code inner join pay_daily_ot_muster on  pay_daily_ot_muster . emp_code  =  pay_employee_master . emp_code  AND  pay_daily_ot_muster . comp_code  =  pay_employee_master . comp_code  where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code = '" + ddl_branch_name.SelectedValue + "' and pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "' " + rm_code + " ORDER BY pay_employee_master.emp_name";

                    //}
                    //else
                    //{
                    // sql = "select (select client_name from pay_client_master where pay_client_master.client_code = pay_unit_master.client_code) as client_name,pay_unit_master.client_code,pay_unit_master.comp_code,concat(pay_unit_master.unit_add1,' , ',pay_unit_master.unit_city,' , ',pay_unit_master.state_name) as location , pay_unit_master.client_branch_code, pay_unit_master.unit_add2, " + daterange + ", pay_company_master.company_name, pay_company_master.address1, pay_company_master.PF_REG_NO, pay_company_master.company_pan_no, (select FIELD3 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'ESIC' and Field1=pay_company_master.state) as ESIC, (select FIELD2 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'GST' and client_Code is null) as GST, pay_employee_master.emp_name, pay_grade_master.grade_desc, date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date, case when DAY01 = '0' then 'A' else DAY01 end as DAY01, case when DAY02 = '0' then 'A' else DAY02 end as DAY02, case when DAY03 = '0' then 'A' else DAY03 end as DAY03, case when DAY04 = '0' then 'A' else DAY04 end as DAY04, case when DAY05 = '0' then 'A' else DAY05 end as DAY05, case when DAY06 = '0' then 'A' else DAY06 end as DAY06, case when DAY07 = '0' then 'A' else DAY07 end as DAY07, case when DAY08 = '0' then 'A' else DAY08 end as DAY08, case when DAY09 = '0' then 'A' else DAY09 end as DAY09, case when DAY10 = '0' then 'A' else DAY10 end as DAY10, case when DAY11 = '0' then 'A' else DAY11 end as DAY11, case when DAY12 = '0' then 'A' else DAY12 end as DAY12, case when DAY13 = '0' then 'A' else DAY13 end as DAY13, case when DAY14 = '0' then 'A' else DAY14 end as DAY14, case when DAY15 = '0' then 'A' else DAY15 end as DAY15, case when DAY16 = '0' then 'A' else DAY16 end as DAY16, case when DAY17 = '0' then 'A' else DAY17 end as DAY17, case when DAY18 = '0' then 'A' else DAY18 end as DAY18, case when DAY19 = '0' then 'A' else DAY19 end as DAY19, case when DAY20 = '0' then 'A' else DAY20 end as DAY20, case when DAY21 = '0' then 'A' else DAY21 end as DAY21, case when DAY22 = '0' then 'A' else DAY22 end as DAY22, case when DAY23 = '0' then 'A' else DAY23 end as DAY23, case when DAY24 = '0' then 'A' else DAY24 end as DAY24, case when DAY25 = '0' then 'A' else DAY25 end as DAY25, case when DAY26 = '0' then 'A' else DAY26 end as DAY26, case when DAY27 = '0' then 'A' else DAY27 end as DAY27, case when DAY28 = '0' then 'A' else DAY28 end as DAY28, case when DAY29 = '0' then 'A' else DAY29 end as DAY29, case when DAY30 = '0' then 'A' else DAY30 end as DAY30, case when DAY31 = '0' then 'A' else DAY31 end as DAY31, pay_attendance_muster. tot_days_present ,pay_attendance_muster. tot_days_absent  AS 'absent',DAY(LAST_DAY('" + hidden_year.Value + "-" + hidden_month.Value + "-1')) as 'total days',LocationHead_Name,LocationHead_mobileno from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code inner join pay_daily_ot_muster on  pay_daily_ot_muster . emp_code  =  pay_employee_master . emp_code  AND  pay_daily_ot_muster . comp_code  =  pay_employee_master . comp_code  where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code = '" + ddl_unitcode.SelectedValue + "' and pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "' " + attendance + " ORDER BY pay_employee_master.EMP_CODE";
                    sql = "select (select client_name from pay_client_master where pay_client_master.client_code = pay_unit_master.client_code) as client_name,pay_unit_master.client_code,pay_unit_master.comp_code,concat(pay_unit_master.unit_add1,' , ',pay_unit_master.unit_city,' , ',pay_unit_master.state_name) as location , pay_unit_master.client_branch_code, pay_unit_master.unit_add2, " + daterange + ", pay_company_master.company_name, pay_company_master.address1, pay_company_master.PF_REG_NO, pay_company_master.company_pan_no, (select FIELD3 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'ESIC' and Field1=pay_company_master.state) as ESIC, (select FIELD2 from pay_zone_master where comp_code = pay_company_master.comp_code and type = 'GST' and client_Code is null) as GST, pay_employee_master.emp_name, pay_grade_master.grade_desc, date_format(pay_employee_master.joining_date,'%d-%m-%Y') as joining_date, case when DAY01 = '0' then 'A' else DAY01 end as DAY01, case when DAY02 = '0' then 'A' else DAY02 end as DAY02, case when DAY03 = '0' then 'A' else DAY03 end as DAY03, case when DAY04 = '0' then 'A' else DAY04 end as DAY04, case when DAY05 = '0' then 'A' else DAY05 end as DAY05, case when DAY06 = '0' then 'A' else DAY06 end as DAY06, case when DAY07 = '0' then 'A' else DAY07 end as DAY07, case when DAY08 = '0' then 'A' else DAY08 end as DAY08, case when DAY09 = '0' then 'A' else DAY09 end as DAY09, case when DAY10 = '0' then 'A' else DAY10 end as DAY10, case when DAY11 = '0' then 'A' else DAY11 end as DAY11, case when DAY12 = '0' then 'A' else DAY12 end as DAY12, case when DAY13 = '0' then 'A' else DAY13 end as DAY13, case when DAY14 = '0' then 'A' else DAY14 end as DAY14, case when DAY15 = '0' then 'A' else DAY15 end as DAY15, case when DAY16 = '0' then 'A' else DAY16 end as DAY16, case when DAY17 = '0' then 'A' else DAY17 end as DAY17, case when DAY18 = '0' then 'A' else DAY18 end as DAY18, case when DAY19 = '0' then 'A' else DAY19 end as DAY19, case when DAY20 = '0' then 'A' else DAY20 end as DAY20, case when DAY21 = '0' then 'A' else DAY21 end as DAY21, case when DAY22 = '0' then 'A' else DAY22 end as DAY22, case when DAY23 = '0' then 'A' else DAY23 end as DAY23, case when DAY24 = '0' then 'A' else DAY24 end as DAY24, case when DAY25 = '0' then 'A' else DAY25 end as DAY25, case when DAY26 = '0' then 'A' else DAY26 end as DAY26, case when DAY27 = '0' then 'A' else DAY27 end as DAY27, case when DAY28 = '0' then 'A' else DAY28 end as DAY28, case when DAY29 = '0' then 'A' else DAY29 end as DAY29, case when DAY30 = '0' then 'A' else DAY30 end as DAY30, case when DAY31 = '0' then 'A' else DAY31 end as DAY31, pay_attendance_muster. tot_days_present ,pay_attendance_muster. tot_days_absent  AS 'absent',DAY(LAST_DAY('" + hidden_year.Value + "-" + hidden_month.Value + "-1')) as 'total days',LocationHead_Name,LocationHead_mobileno from pay_employee_master INNER JOIN " + pay_attendance_muster + " ON pay_attendance_muster.emp_code = pay_employee_master.emp_code and pay_attendance_muster.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_attendance_muster.unit_code = pay_unit_master.unit_code and pay_attendance_muster.comp_code = pay_unit_master.comp_code inner join pay_grade_master on pay_unit_master.comp_code=pay_grade_master.comp_code and pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE inner join pay_company_master on pay_unit_master.comp_code=pay_company_master.comp_code  where pay_company_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code = '" + ddl_branch_name.SelectedValue + "' and pay_attendance_muster.month = '" + hidden_month.Value + "' and pay_attendance_muster.Year = '" + hidden_year.Value + "' " + rm_code + " ORDER BY pay_employee_master.emp_name";

                    // }
                }
                i = 2;
            }
            MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, d.con);
            DataSet ds = new DataSet();
            dscmd.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {
                Response.Clear();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", "attachment;filename=Attendance_Copy_" + ddl_branch_name.SelectedValue.Replace(" ", "_") + ".xls");
                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                Repeater Repeater1 = new Repeater();
                Repeater1.DataSource = ds;
                Repeater1.HeaderTemplate = new MyTemplate(ListItemType.Header, i, ds, start_date_common, d.get_calendar_days(int.Parse(start_date_common), hidden_month.Value + "/" + hidden_year.Value, 0, 1), ot_flag1, btn_attendance);
                Repeater1.ItemTemplate = new MyTemplate(ListItemType.Item, i, ds, start_date_common, "", ot_flag1, btn_attendance);
                Repeater1.FooterTemplate = new MyTemplate(ListItemType.Footer, i, ds, start_date_common, "", ot_flag1, btn_attendance);
                Repeater1.DataBind();

                System.IO.StringWriter stringWrite = new System.IO.StringWriter();
                System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);
                Repeater1.RenderControl(htmlWrite);

                string style = @"<style> .textmode { } </style>";
                Response.Write(style);
                Response.Output.Write(stringWrite.ToString());


                string abc = stringWrite.ToString();

                string unitcode = Convert.ToString(Session["unit_code"] = ddl_branch_name.SelectedValue.Replace(" ", "_"));
                string path = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\");
                string filename1 = path + "Attendance_Copy_" + unitcode + ".xls";



                System.IO.File.WriteAllText(filename1, abc);
                Response.Flush();
                Response.End();

                //   Session["month"] = txttodate.Text.Substring(0, 2);
                Session["year"] = txttodate.Text;

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No Matching Records Found.');", true);
            }
        }
    }
    //chaitali code end
    protected void offer_letter_link()
    {
        d.con.Open();
        try
        {
            hidtab.Value = "2";
            ViewState["link_send"] = 0;

            ViewState["emp_details_uploaded"] = 0;
            ViewState["offer_letter_send"] = 0;
            ViewState["offer_letter_accepted"] = 0;
            ViewState["offer_letter_rejected"] = 0;

            ViewState["remaining"] = 0;
            ViewState["total_Joining"] = 0;
            ViewState["kyc_rejected"] = 0;
            string where = "";
            if (ddl_rm_summary.SelectedValue != "ALL")
            {
                where = "and pay_rm_emp_details.rm_code='" + ddl_rm_summary.SelectedValue + "'";
            }

            // link send code
            System.Data.DataTable dt_item = new System.Data.DataTable();

            gv_link_send.DataSource = null;
            gv_link_send.DataBind();

            MySqlDataAdapter cmd_item = null;

            cmd_item = new MySqlDataAdapter("SELECT rm_name,`emp_name`,`mob_no2`, case when send_email_flag = '1' then 'Link Send' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and `send_email_flag` = '1' and cluster_code='" + Session["cluster_code"].ToString() + "' " + where + "", d.con);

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

            cmd_item1 = new MySqlDataAdapter("SELECT rm_name,`emp_name`,`mob_no2`, case when send_email_flag = '2' then 'Employee Data Uploaded'  end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and cluster_code='" + Session["cluster_code"].ToString() + "' and `send_email_flag` = '2' " + where + "", d.con);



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

            cmd_item2 = new MySqlDataAdapter("SELECT rm_name,`emp_name`,`mob_no2`, case when send_email_flag = '4' then 'Offer Letter Send' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and cluster_code='" + Session["cluster_code"].ToString() + "' and `send_email_flag` = '4' " + where + "", d.con);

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

            cmd_item3 = new MySqlDataAdapter("SELECT rm_name,`emp_name`,`mob_no2`, case when send_email_flag = '5' then 'Offer Letter Accepted' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and cluster_code='" + Session["cluster_code"].ToString() + "' and `send_email_flag` = '5' " + where + " ", d.con);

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

            cmd_item4 = new MySqlDataAdapter("SELECT rm_name,`emp_name`,`mob_no2`, case when send_email_flag = '6' then 'Offer Letter Rejected' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and cluster_code='" + Session["cluster_code"].ToString() + "' and `send_email_flag` = '6' " + where + " and rejected_reason is not null ", d.con);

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

            //cmd_item5 = new MySqlDataAdapter("SELECT rm_name,pay_rm_emp_details.`emp_name`,`mob_no2`,send_email_flag  from  pay_rm_emp_details INNER JOIN pay_employee_master ON pay_rm_emp_details.comp_code = pay_employee_master.comp_code AND pay_rm_emp_details.unit_code = pay_employee_master.unit_code where pay_rm_emp_details.comp_code = '" + Session["comp_code"].ToString() + "' and pay_rm_emp_details.cluster_code='" + Session["cluster_code"].ToString() + "' " + where + "  AND pay_rm_emp_details.emp_name NOT IN (SELECT emp_name FROM pay_employee_master WHERE comp_code = '" + Session["comp_code"].ToString() + "'  " + where + ")  ", d.con);
            cmd_item5 = new MySqlDataAdapter("SELECT rm_name,pay_rm_emp_details.emp_name,mob_no2, case when send_email_flag = '10' then 'Joining Pending' end as 'send_email_flag'  from  pay_rm_emp_details   WHERE comp_code = '" + Session["comp_code"].ToString() + "' and cluster_code='" + Session["cluster_code"].ToString() + "'  and send_email_flag = '10' " + where + "", d.con);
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

            cmd_item6 = new MySqlDataAdapter("SELECT rm_name,`emp_name`,`mob_no2`, case when send_email_flag = '11' then 'Joining Completed' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and cluster_code='" + Session["cluster_code"].ToString() + "' and `send_email_flag` = '11' " + where + " ", d.con);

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

            cmd_item7 = new MySqlDataAdapter("SELECT rm_name,`emp_name`,`mob_no2`, rejected_by, case when send_email_flag = '9' then 'KYC Rejected' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and cluster_code='" + Session["cluster_code"].ToString() + "' and `send_email_flag` = '9' " + where + " and rejected_reason is not null ", d.con);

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
    protected void ddl_rm_offer_letter_SelectedIndexChanged(object sender, EventArgs e)
    {
        rm_ddl.Visible = true;
        Panel_1.Visible = true;
        getGrideview();
    }
    protected void ddl_rm_bm_SelectedIndexChanged(object sender, EventArgs e)
    {
        Panel_2.Visible = true;
        show_attedance_link();
    }
    protected void ddl_rm_summary_SelectedIndexChanged(object sender, EventArgs e)
    {
        offer_letter_link();
    }
    //protected void btn_reject_gv_Click(object sender, EventArgs e)
    //{
    //    string reject_reason = null;
    //    hidtab.Value = "1";
    //    Panel_2.Visible = true;
    //    Notification_panel.Visible = false;
    //    int result = 0;
    //    reject_reason = (txt_reject_reason.Text);

    //    if (reject_reason == "")
    //    {
    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Reject Reason')", true);
    //        //  gv_attendace_load();
    //        return;

    //    }

    //    if (reject_reason != "")
    //    {
    //        result = d.operation("update pay_files_timesheet set rm_bm_approval_flag = '0', rm_bm_approval_status='Rejected By BM',reject_status='" + reject_reason + "' where COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' and  month ='" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "'  and unit_code='" + ddl_branch_name.SelectedValue + "'");
    //        result = d.operation("update pay_attendance_muster set rm_bm_approval_flag = '0', rm_bm_approval_status='Rejected By BM' where COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' and  month ='" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "'  and unit_code='" + ddl_branch_name.SelectedValue + "' and emp_code in (" + ViewState["EMP_CODE"].ToString() + ")");
    //    }
    //    if (result > 0)
    //    {

    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attendace Rejected Successfully !!');", true);
    //        att_upload_panel.Visible = false;
    //        // Panel1.Visible = false;
    //        Panel6.Visible = false;
    //        Panel10.Visible = false;
    //        btn_save.Visible = false;
    //        btn_approve.Visible = false;
    //        btn_reject_gv.Visible = false;
    //        txt_reject_reason_id.Visible = false;
    //        //gv_attendace_load();
    //    }
    //    else
    //    {
    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attendace Not Rejected !!');", true);
    //        // gv_attendace_load();

    //    }
    //}
    protected void show_attedance_link()
    {
        d1.con.Open();
        try
        {
            hidtab.Value = "1";
            ViewState["approve_by_rm"] = 0;
            ViewState["approve_by_bm"] = 0;
            ViewState["rejected_by_bm"] = 0;
            ViewState["atte_not_approve_rm"] = 0;
            ViewState["by_rm"] = 0;
            ViewState["by_bm"] = 0;
            ViewState["by_bm_reject"] = 0;
            ViewState["not_approve_rm"] = 0;

            string where = "";
            if (ddl_rm_bm.SelectedValue != "ALL" && ddl_rm_bm.SelectedValue != "")
            {
                where = "and rm_code='" + ddl_rm_bm.SelectedValue + "'";
            }


            //atteandance appove by RM
            System.Data.DataTable dt_item = new System.Data.DataTable();

            gv_branch_approve_by_rm.DataSource = null;
            gv_branch_approve_by_rm.DataBind();

            MySqlDataAdapter cmd_item = null;
            MySqlDataAdapter cmd_item_1 = null;

            cmd_item = new MySqlDataAdapter("SELECT  pay_attendance_muster.emp_code,emp_name,rm_bm_approval_status FROM pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.UNIT_CODE=pay_employee_master.UNIT_CODE  and pay_attendance_muster.EMP_CODE=pay_employee_master.EMP_CODE where pay_attendance_muster.comp_code = '" + Session["comp_code"].ToString() + "' and cluster_code='" + Session["cluster_code"].ToString() + "' and pay_attendance_muster.unit_code='" + ddl_branch_name.SelectedValue + "' " + where + " and pay_attendance_muster.month='" + txttodate.Text.Substring(0, 2) + "' and pay_attendance_muster.year='" + txttodate.Text.Substring(3) + "' AND rm_bm_approval_flag = '1' and rm_bm_approval_status='Approve By RM'  group by pay_attendance_muster.EMP_CODE", d1.con);
            cmd_item_1 = new MySqlDataAdapter("SELECT  rm_code FROM pay_employee_master WHERE COMP_CODE = '" + Session["comp_code"].ToString() + "' AND unit_code = '" + ddl_branch_name.SelectedValue + "'  AND emp_code IN (SELECT  emp_code FROM pay_attendance_muster WHERE COMP_CODE = '" + Session["comp_code"].ToString() + "' AND unit_code = '" + ddl_branch_name.SelectedValue + "' AND month = '" + txttodate.Text.Substring(0, 2) + "' and rm_bm_approval_flag = 3 AND year = '" + txttodate.Text.Substring(3) + "') GROUP BY rm_code", d1.con);

            link_send = "0";
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ViewState["approve_by_rm"] = dt_item.Rows.Count.ToString();
                approve_by_rm = ViewState["approve_by_rm"].ToString();

                ViewState["by_rm"] = dt_item.Rows.Count.ToString();
                by_rm = ViewState["by_rm"].ToString();

                gv_branch_approve_by_rm.DataSource = dt_item;
                gv_branch_approve_by_rm.DataBind();

            }
            dt_item.Dispose();



            //Attedance Appove by BM
            System.Data.DataTable dt_item1 = new System.Data.DataTable();

            gv_branch_approve_by_bm.DataSource = null;
            gv_branch_approve_by_bm.DataBind();

            MySqlDataAdapter cmd_item1 = null;

            cmd_item1 = new MySqlDataAdapter("SELECT  pay_attendance_muster.emp_code,emp_name,rm_bm_approval_status FROM pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.UNIT_CODE=pay_employee_master.UNIT_CODE  and pay_attendance_muster.EMP_CODE=pay_employee_master.EMP_CODE where pay_attendance_muster.comp_code = '" + Session["comp_code"].ToString() + "' and cluster_code='" + Session["cluster_code"].ToString() + "' and pay_attendance_muster.unit_code='" + ddl_branch_name.SelectedValue + "' " + where + " and pay_attendance_muster.month='" + txttodate.Text.Substring(0, 2) + "' and pay_attendance_muster.year='" + txttodate.Text.Substring(3) + "'  AND rm_bm_approval_flag = '2' and rm_bm_approval_status='Approve By BM'  group by pay_attendance_muster.EMP_CODE", d1.con);



            emp_details_uploaded = "0";
            cmd_item1.Fill(dt_item1);
            if (dt_item1.Rows.Count > 0)
            {
                ViewState["approve_by_bm"] = dt_item1.Rows.Count.ToString();
                approve_by_bm = ViewState["approve_by_bm"].ToString();

                gv_branch_approve_by_bm.DataSource = dt_item1;
                gv_branch_approve_by_bm.DataBind();

            }
            dt_item1.Dispose();


            // Atteandance rejected by BM

            System.Data.DataTable dt_item2 = new System.Data.DataTable();

            gv_branch_reject_by_bm.DataSource = null;
            gv_branch_reject_by_bm.DataBind();

            MySqlDataAdapter cmd_item2 = null;

            cmd_item2 = new MySqlDataAdapter("SELECT  pay_attendance_muster.emp_code,emp_name,rm_bm_approval_status FROM pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.UNIT_CODE=pay_employee_master.UNIT_CODE  and pay_attendance_muster.EMP_CODE=pay_employee_master.EMP_CODE where pay_attendance_muster.comp_code = '" + Session["comp_code"].ToString() + "' and cluster_code='" + Session["cluster_code"].ToString() + "' and pay_attendance_muster.unit_code='" + ddl_branch_name.SelectedValue + "' " + where + " and pay_attendance_muster.month='" + txttodate.Text.Substring(0, 2) + "' and pay_attendance_muster.year='" + txttodate.Text.Substring(3) + "' AND rm_bm_approval_flag = '1' and rm_bm_approval_status='Rejected By BM'  group by pay_attendance_muster.EMP_CODE", d1.con);

            offer_letter_send = "0";
            cmd_item2.Fill(dt_item2);
            if (dt_item2.Rows.Count > 0)
            {
                ViewState["rejected_by_bm"] = dt_item2.Rows.Count.ToString();
                rejected_by_bm = ViewState["rejected_by_bm"].ToString();

                gv_branch_reject_by_bm.DataSource = dt_item2;
                gv_branch_reject_by_bm.DataBind();

            }
            dt_item2.Dispose();


            // attedance Not Approve By RM

            System.Data.DataTable dt_item3 = new System.Data.DataTable();

            gv_branch_not_approve_by_rm.DataSource = null;
            gv_branch_not_approve_by_rm.DataBind();

            MySqlDataAdapter cmd_item3 = null;

            cmd_item3 = new MySqlDataAdapter("SELECT  pay_attendance_muster.emp_code,emp_name,rm_bm_approval_status FROM pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.UNIT_CODE=pay_employee_master.UNIT_CODE  and pay_attendance_muster.EMP_CODE=pay_employee_master.EMP_CODE where pay_attendance_muster.comp_code = '" + Session["comp_code"].ToString() + "' and cluster_code='" + Session["cluster_code"].ToString() + "' and pay_attendance_muster.unit_code='" + ddl_branch_name.SelectedValue + "' " + where + "  AND rm_bm_approval_flag = '0'  and pay_attendance_muster.month='" + txttodate.Text.Substring(0, 2) + "' and pay_attendance_muster.year='" + txttodate.Text.Substring(3) + "'  group by pay_attendance_muster.EMP_CODE", d1.con);

            offer_letter_send = "0";
            cmd_item3.Fill(dt_item3);
            if (dt_item3.Rows.Count > 0)
            {
                ViewState["atte_not_approve_rm"] = dt_item3.Rows.Count.ToString();
                atte_not_approve_rm = ViewState["atte_not_approve_rm"].ToString();

                gv_branch_not_approve_by_rm.DataSource = dt_item3;
                gv_branch_not_approve_by_rm.DataBind();

            }
            dt_item3.Dispose();


            System.Data.DataTable dt_item4 = new System.Data.DataTable();
            MySqlDataAdapter cmd_item_4 = null;

            cmd_item_4 = new MySqlDataAdapter("SELECT  rm_code FROM pay_employee_master WHERE COMP_CODE = '" + Session["comp_code"].ToString() + "' AND unit_code = '" + ddl_branch_name.SelectedValue + "'  AND emp_code IN (SELECT  emp_code FROM pay_attendance_muster WHERE COMP_CODE = '" + Session["comp_code"].ToString() + "' AND unit_code = '" + ddl_branch_name.SelectedValue + "' AND month = '" + txttodate.Text.Substring(0, 2) + "' and rm_bm_approval_flag = 1 AND year = '" + txttodate.Text.Substring(3) + "') GROUP BY rm_code", d1.con);

            by_rm = "0";
            cmd_item_4.Fill(dt_item4);
            if (dt_item4.Rows.Count > 0)
            {
                ViewState["by_rm"] = dt_item4.Rows.Count.ToString();
                by_rm = ViewState["by_rm"].ToString();

            }
            dt_item4.Dispose();


            System.Data.DataTable dt_item5 = new System.Data.DataTable();
            MySqlDataAdapter cmd_item_5 = null;

            cmd_item_5 = new MySqlDataAdapter("SELECT  rm_code FROM pay_employee_master WHERE COMP_CODE = '" + Session["comp_code"].ToString() + "' AND unit_code = '" + ddl_branch_name.SelectedValue + "'  AND emp_code IN (SELECT  emp_code FROM pay_attendance_muster WHERE COMP_CODE = '" + Session["comp_code"].ToString() + "' AND unit_code = '" + ddl_branch_name.SelectedValue + "' AND month = '" + txttodate.Text.Substring(0, 2) + "' and rm_bm_approval_flag = 2 AND year = '" + txttodate.Text.Substring(3) + "') GROUP BY rm_code", d1.con);

            by_bm = "0";
            cmd_item_5.Fill(dt_item5);
            if (dt_item5.Rows.Count > 0)
            {
                ViewState["by_bm"] = dt_item5.Rows.Count.ToString();
                by_bm = ViewState["by_bm"].ToString();

            }
            dt_item5.Dispose();

            System.Data.DataTable dt_item6 = new System.Data.DataTable();
            MySqlDataAdapter cmd_item_6 = null;

            cmd_item_6 = new MySqlDataAdapter("SELECT  rm_code FROM pay_employee_master WHERE COMP_CODE = '" + Session["comp_code"].ToString() + "' AND unit_code = '" + ddl_branch_name.SelectedValue + "'  AND emp_code IN (SELECT  emp_code FROM pay_attendance_muster WHERE COMP_CODE = '" + Session["comp_code"].ToString() + "' AND unit_code = '" + ddl_branch_name.SelectedValue + "' AND month = '" + txttodate.Text.Substring(0, 2) + "' and rm_bm_approval_flag = 1 AND year = '" + txttodate.Text.Substring(3) + "') GROUP BY rm_code", d1.con);

            by_bm_reject = "0";
            cmd_item_6.Fill(dt_item6);
            if (dt_item6.Rows.Count > 0)
            {
                ViewState["by_bm_reject"] = dt_item6.Rows.Count.ToString();
                by_bm_reject = ViewState["by_bm_reject"].ToString();

            }
            dt_item6.Dispose();

            System.Data.DataTable dt_item7 = new System.Data.DataTable();
            MySqlDataAdapter cmd_item_7 = null;

            cmd_item_7 = new MySqlDataAdapter("SELECT  rm_code FROM pay_employee_master WHERE COMP_CODE = '" + Session["comp_code"].ToString() + "' AND unit_code = '" + ddl_branch_name.SelectedValue + "'  AND emp_code IN (SELECT  emp_code FROM pay_attendance_muster WHERE COMP_CODE = '" + Session["comp_code"].ToString() + "' AND unit_code = '" + ddl_branch_name.SelectedValue + "' AND month = '" + txttodate.Text.Substring(0, 2) + "' and rm_bm_approval_flag = 0 AND year = '" + txttodate.Text.Substring(3) + "') GROUP BY rm_code", d1.con);

            by_bm_reject = "0";
            cmd_item_7.Fill(dt_item7);
            if (dt_item7.Rows.Count > 0)
            {
                ViewState["not_approve_rm"] = dt_item7.Rows.Count.ToString();
                by_bm_reject = ViewState["not_approve_rm"].ToString();

            }
            dt_item6.Dispose();
            ViewState["approve_by_rm"] = 0;
            ViewState["approve_by_bm"] = 0;
            ViewState["rejected_by_bm"] = 0;
            ViewState["atte_not_approve_rm"] = 0;
            ViewState["by_rm"] = 0;
            ViewState["by_bm"] = 0;
            ViewState["by_bm_reject"] = 0;
            ViewState["not_approve_rm"] = 0;


        }
        catch (Exception ex) { throw ex; }
        finally { }


    }
    protected void ddl_branch_name_SelectedIndexChanged(object sender, EventArgs e)
    {
        show_attedance_link();
        ddl_rm_bm.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("SELECT DISTINCT rm_name, pay_rm_emp_details.rm_code FROM pay_rm_emp_details INNER JOIN pay_employee_master ON pay_employee_master.rm_code = pay_rm_emp_details.rm_code WHERE pay_rm_emp_details.comp_code ='" + Session["comp_code"].ToString() + "' and pay_rm_emp_details.cluster_code='" + Session["cluster_code"].ToString() + "' and pay_rm_emp_details.unit_code='" + ddl_branch_name.SelectedValue + "'  group by rm_code", d2.con);
        d2.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_rm_bm.DataSource = dt_item;
                ddl_rm_bm.DataTextField = dt_item.Columns[0].ToString();
                ddl_rm_bm.DataValueField = dt_item.Columns[1].ToString();
                ddl_rm_bm.DataBind();
            }
            dt_item.Dispose();

            d2.con.Close();
            ddl_rm_bm.Items.Insert(0, "ALL");
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();
            Panel_2.Visible = true;
        }
    }
    private void update_joining_left_date(string where_function)
    {
        //string function = where_function();
        string function = where_function;
        string unit_code = "";

        //if (ddl_unitcode.SelectedValue == "ALL")
        //{
        //    unit_code = "select unit_code from pay_unit_master where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "' and  STATE_NAME  = '" + ddl_state.SelectedValue + "' and branch_status = '0' AND  unit_code  IN (SELECT DISTINCT ( unit_code ) FROM  pay_employee_master  WHERE '" + Session["comp_code"].ToString() + "' =  pay_employee_master . comp_code  AND  pay_employee_master . client_code  = '" + ddl_client.SelectedValue + "' and  client_wise_state  = '" + ddl_state.SelectedValue + "' " + function + " )  ";
        //}
        //else
        //{
        //    Session["UNIT_CODE"] = ddl_unitcode.SelectedValue;
        //unit_code = "pay_unit_master.unit_code = '" + ddl_unitcode.SelectedValue + "'";
        unit_code = "'" + ddl_branch_name.SelectedValue + "'";
        //}



        string where = "";
        string ot_applicable = d.getsinglestring("Select ot_applicable from pay_client_master where client_code = '" + Session["CLIENT_CODE"].ToString() + "' and comp_code = '" + Session["comp_code"].ToString() + "'");
        string start_date_common = get_start_date();
        //string end_date_common = get_end_date();
        DateTime start_date, end_date;
        int month = int.Parse(hidden_month.Value);
        int year = int.Parse(hidden_year.Value);
        if (start_date_common != "" && start_date_common != "1")
        {
            if (start_date_common.Length == 1) { start_date_common = "0" + start_date_common; }
            month = --month;
            if (month == 0) { month = 12; year = --year; }
            where = "and (left_date between str_to_date('" + start_date_common + "/" + month + "/" + year + "','%d/%m/%Y') and str_to_date('" + (int.Parse(start_date_common) - 1) + "/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') or joining_date between str_to_date('" + start_date_common + "/" + month + "/" + year + "','%d/%m/%Y') and str_to_date('" + (int.Parse(start_date_common) - 1) + "/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y'))";
            start_date = DateTime.ParseExact(start_date_common + "/" + (month >= 10 ? month.ToString() : "0" + month.ToString()) + "/" + year, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            end_date = DateTime.ParseExact(((int.Parse(start_date_common) - 1) >= 10 ? (int.Parse(start_date_common) - 1).ToString() : "0" + (int.Parse(start_date_common) - 1).ToString()) + "/" + hidden_month.Value + "/" + hidden_year.Value, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        }
        else
        {
            start_date_common = "1";

            where = "and (left_date between str_to_date('1/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') and str_to_date('" + DateTime.DaysInMonth(int.Parse(hidden_year.Value), int.Parse(hidden_month.Value)) + "/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') or joining_date between str_to_date('1/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y') and str_to_date('" + DateTime.DaysInMonth(int.Parse(hidden_year.Value), int.Parse(hidden_month.Value)) + "/" + hidden_month.Value + "/" + hidden_year.Value + "','%d/%m/%Y'))";
            start_date = DateTime.ParseExact("01/" + hidden_month.Value + "/" + hidden_year.Value, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            end_date = start_date.AddMonths(1).AddDays(-1);
        }

        MySqlCommand cmd_item = new MySqlCommand("SELECT emp_code, date_format(joining_date,'%d/%m/%Y'), ifnull(DATE_FORMAT(left_date, '%d/%m/%Y'),'1') FROM pay_employee_master WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code IN(" + unit_code + ") " + where, d1.con1);
        d1.con1.Open();
        MySqlDataReader dr2 = cmd_item.ExecuteReader();
        try
        {
            while (dr2.Read())
            {
                string emp_code = dr2.GetValue(0).ToString();
                DateTime joining_date = DateTime.ParseExact(dr2.GetValue(1).ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime left_date;
                if (dr2.GetValue(2).ToString() == "1")
                {
                    left_date = end_date;
                }
                else
                {
                    left_date = DateTime.ParseExact(dr2.GetValue(2).ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }
                string query = "", start_date_common_query = "", End_date_common_query = "", ot_query = "", Ot_start_date_common_query = "", Ot_End_date_common_query = "";
                DateTime start_date1 = start_date;
                while (end_date >= start_date1)
                {
                    if (joining_date > start_date1)
                    {
                        if (start_date1.Day < 10)
                        {
                            query = query + "DAY0" + start_date1.Day + "='A',";
                            ot_query = ot_query + "OT_DAY0" + start_date1.Day + "='0',";
                            if (start_date1.Day >= int.Parse(start_date_common) && start_date_common != "1")
                            {
                                start_date_common_query = start_date_common_query + "DAY0" + start_date1.Day + "='A',";
                                Ot_start_date_common_query = Ot_start_date_common_query + "OT_DAY0" + start_date1.Day + "='0',";
                            }
                            else if (start_date_common != "1")
                            {
                                End_date_common_query = End_date_common_query + "DAY0" + start_date1.Day + "='A',";
                                Ot_End_date_common_query = Ot_End_date_common_query + "OT_DAY0" + start_date1.Day + "='0',";
                            }
                        }
                        else
                        {
                            query = query + "DAY" + start_date1.Day + "='A',";
                            ot_query = ot_query + "OT_DAY" + start_date1.Day + "='0',";
                            if (start_date1.Day >= int.Parse(start_date_common) && start_date_common != "1")
                            {
                                start_date_common_query = start_date_common_query + "DAY" + start_date1.Day + "='A',";

                                Ot_start_date_common_query = Ot_start_date_common_query + "OT_DAY" + start_date1.Day + "='0',";
                            }
                            else if (start_date_common != "1")
                            {
                                End_date_common_query = End_date_common_query + "DAY" + start_date1.Day + "='A',";
                                Ot_End_date_common_query = Ot_End_date_common_query + "OT_DAY" + start_date1.Day + "='0',";
                            }
                        }
                    }
                    if (left_date < start_date1)
                    {
                        if (start_date1.Day < 10)
                        {
                            query = query + "DAY0" + start_date1.Day + "='A',";
                            ot_query = ot_query + "OT_DAY0" + start_date1.Day + "='0',";
                            if (start_date1.Day >= int.Parse(start_date_common) && start_date_common != "1")
                            {
                                start_date_common_query = start_date_common_query + "DAY0" + start_date1.Day + "='A',";
                                Ot_start_date_common_query = Ot_start_date_common_query + "OT_DAY0" + start_date1.Day + "='0',";
                            }
                            else if (start_date_common != "1")
                            {
                                End_date_common_query = End_date_common_query + "DAY0" + start_date1.Day + "='A',";
                                Ot_End_date_common_query = Ot_End_date_common_query + "OT_DAY0" + start_date1.Day + "='0',";
                            }
                        }
                        else
                        {
                            query = query + "DAY" + start_date1.Day + "='A',";
                            ot_query = ot_query + "OT_DAY" + start_date1.Day + "='0',";
                            if (start_date1.Day >= int.Parse(start_date_common) && start_date_common != "1")
                            {
                                start_date_common_query = start_date_common_query + "DAY" + start_date1.Day + "='A',";
                                Ot_start_date_common_query = Ot_start_date_common_query + "OT_DAY" + start_date1.Day + "='0',";
                            }
                            else if (start_date_common != "1")
                            {
                                End_date_common_query = End_date_common_query + "DAY" + start_date1.Day + "='A',";
                                Ot_End_date_common_query = Ot_End_date_common_query + "OT_DAY" + start_date1.Day + "='0',";
                            }
                        }
                    }

                    start_date1 = start_date1.AddDays(1);
                }
                if (start_date_common != "" && start_date_common != "1")
                {
                    if (start_date_common_query != "")
                    {
                        d.operation("UPDATE pay_attendance_muster SET " + start_date_common_query.Substring(0, start_date_common_query.Length - 1) + " WHERE EMP_CODE = '" + emp_code + "' AND MONTH = '" + month + "' AND YEAR='" + year + "'");
                        if (ot_applicable == "1")
                        {
                            d.operation("UPDATE pay_ot_muster SET " + Ot_start_date_common_query.Substring(0, Ot_start_date_common_query.Length - 1) + " WHERE EMP_CODE = '" + emp_code + "' AND MONTH = '" + month + "' AND YEAR='" + year + "'");
                        }
                    }
                    if (End_date_common_query != "")
                    {
                        d.operation("UPDATE pay_attendance_muster SET " + End_date_common_query.Substring(0, End_date_common_query.Length - 1) + " WHERE EMP_CODE = '" + emp_code + "' AND MONTH = '" + hidden_month.Value + "' AND YEAR='" + hidden_year.Value + "'");
                        if (ot_applicable == "1")
                        {
                            d.operation("UPDATE pay_ot_muster SET " + Ot_End_date_common_query.Substring(0, Ot_End_date_common_query.Length - 1) + " WHERE EMP_CODE = '" + emp_code + "' AND MONTH = '" + hidden_month.Value + "' AND YEAR='" + hidden_year.Value + "'");
                        }
                    }
                }
                else
                {
                    if (query != "")
                    {
                        d.operation("UPDATE pay_attendance_muster SET " + query.Substring(0, query.Length - 1) + " WHERE EMP_CODE = '" + emp_code + "' AND MONTH = '" + hidden_month.Value + "' AND YEAR='" + hidden_year.Value + "'");
                        if (ot_applicable == "1")
                        {
                            d.operation("UPDATE pay_ot_muster SET " + ot_query.Substring(0, ot_query.Length - 1) + " WHERE EMP_CODE = '" + emp_code + "' AND MONTH = '" + hidden_month.Value + "' AND YEAR='" + hidden_year.Value + "'");
                        }
                    }
                }
            }
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            dr2.Close();
            cmd_item.Dispose();
            d1.con1.Close();
        }

    }
    protected void lnkView_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
        Session["Emp_code"] = grdrow.Cells[10].Text;
        Session["Conuter"] = "2";

        ModalPopupExtender1.Show();
    }
    protected void Button4_Click(object sender, EventArgs e)
    {
        Session["Emp_code"] = "";
        Session["Conuter"] = "";
        Panel_1.Visible = true;
        getGrideview();
    }
    protected void Button4_Click1(object sender, EventArgs e)
    {
        Session["Emp_code"] = "";
        Session["Conuter"] = "";
        Panel_1.Visible = true;
        getGrideview();
    }
}