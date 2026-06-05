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

public partial class zm_employee_details : System.Web.UI.Page
{
    DAL d = new DAL();
    DAL d1 = new DAL();
    DAL d2 = new DAL();

    RM_Email_Format rm_email = new RM_Email_Format();
    public static string month_name = "";
    ReportDocument crystalReport = new ReportDocument();
    public string link_send = "0", emp_details_uploaded = "0", offer_letter_send = "0", offer_letter_accepted = "0", offer_letter_rejected = "0", remaining = "0", total_Joining = "0", kyc_rejected = "0";
    public string Message = "0";
    public int file_uploaded = 0, ot_flag1 = 0;
    public string approve_by_bm = "0", approve_by_zm = "0", rejected_by_zm = "0", atte_not_approve_bm = "0";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["COMP_CODE"] == null || Session["COMP_CODE"].ToString() == "")
        {
            Response.Redirect("Login_Page.aspx");
        }


        if (!IsPostBack)
        {
            //string zone_name = Session["ZONE_NAME"].ToString();
            //string client_code = Session["CLIENT_CODE"].ToString();
            txttodate.Text = d.getCurrentMonthYear();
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
            ViewState["approve_by_bm"] = 0;
            ViewState["approve_by_zm"] = 0;
            ViewState["rejected_by_zm"] = 0;
            ViewState["atte_not_approve_bm"] = 0;
            //chaitali
            approve_by_bm = ViewState["approve_by_bm"].ToString();
            approve_by_zm = ViewState["approve_by_zm"].ToString();
            rejected_by_zm = ViewState["rejected_by_zm"].ToString();
            atte_not_approve_bm = ViewState["atte_not_approve_bm"].ToString();

            offer_letter_link();
            show_attedance_link();
            hidtab.Value = "0";
            //visibility
            date_picker.Visible = false;
            state_name.Visible = false;
            branch_name.Visible = false;
            Notification_panel.Visible = false;
            btn_attend_show.Visible = false;


            System.Data.DataTable dt_item1 = new System.Data.DataTable();
            MySqlDataAdapter cmd_item1 = new MySqlDataAdapter("select distinct state_name from pay_unit_master where comp_code='" + Session["comp_code"] + "'  and txt_zone ='" + Session["ZONE_NAME"] + "' and client_code='" + Session["client_code"].ToString() + "' ORDER BY client_code", d1.con);
            d1.con.Open();
            try
            {
                cmd_item1.Fill(dt_item1);
                if (dt_item1.Rows.Count > 0)
                {
                    ddl_zone_state.DataSource = dt_item1;
                    ddl_zone_state.DataTextField = dt_item1.Columns[0].ToString();
                    ddl_zone_state.DataBind();
                    ddl_link_state.DataSource = dt_item1;
                    ddl_link_state.DataTextField = dt_item1.Columns[0].ToString();
                    ddl_link_state.DataBind();
                    ddl_approval_state.DataSource = dt_item1;
                    ddl_approval_state.DataTextField = dt_item1.Columns[0].ToString();
                    ddl_approval_state.DataBind();

                }
                dt_item1.Dispose();

                d1.con.Close();
                ddl_zone_state.Items.Insert(0, "Select");
                ddl_link_state.Items.Insert(0, "ALL");
                ddl_approval_state.Items.Insert(0, "Select");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con.Close();
            }

        }


        link_send = ViewState["link_send"].ToString();
        emp_details_uploaded = ViewState["emp_details_uploaded"].ToString();
        offer_letter_send = ViewState["offer_letter_send"].ToString();
        offer_letter_accepted = ViewState["offer_letter_accepted"].ToString();
        offer_letter_rejected = ViewState["offer_letter_rejected"].ToString();

        approve_by_bm = ViewState["approve_by_bm"].ToString();
        approve_by_zm = ViewState["approve_by_zm"].ToString();
        rejected_by_zm = ViewState["rejected_by_zm"].ToString();
        atte_not_approve_bm = ViewState["atte_not_approve_bm"].ToString();

    }

    protected void btnclose_Click(object sender, EventArgs e)
    {
        txt_eename.Text = "";
        txt_email.Text = "";
        txt_mobile.Text = "";
        ddl_designation.SelectedIndex = 0;
        ddl_level.SelectedValue = "";
        ddl_zone_state.SelectedIndex = 0;
        ddl_zone_unit_code.SelectedIndex = 0;
        ddl_branch_manager.SelectedIndex = 0;
        ddl_rm.SelectedIndex = 0;
        gv_attendance_panel.Visible = false;
        gv_approve_attendace.DataSource = null;
        gv_approve_attendace.DataBind();
        Panel1.Visible = false;
        btn_client_attend.Visible = false;
    }

    //protected void btn_export_Click(object sender, EventArgs e)
    //{

    //    //Excel();
    //    string FilePath1 = Path.GetFileName(FileUpload1.PostedFile.FileName);
    //    string Extension1 = Path.GetExtension(FileUpload1.PostedFile.FileName);
    //    if (FileUpload1.HasFile)
    //    {

    //        //if (File.Exists(+'@'+FilePath1))
    //        if (Extension1 == ".xls" || Extension1 == ".xlsx")
    //        {
    //            if (Extension1 == ".xls")
    //            {
    //                Import_To_Grid(FilePath1, ".xls", "Yes");
    //            }
    //            else
    //            {
    //                Import_To_Grid(FilePath1, Extension1, "Yes");
    //            }
    //        }
    //        else
    //        {
    //            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Upload Excel file !!!');", true);
    //        }
    //    }

    //}

    //public void Import_To_Grid(string FilePath, string Extension, string isHDR)
    //{

    //    string rmEmployeeExcelFolder = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/RM_Employee_Excel/"));
    //    if (!Directory.Exists(rmEmployeeExcelFolder))
    //    {

    //        Directory.CreateDirectory(rmEmployeeExcelFolder);
    //    }

    //    try
    //    {
    //        string conStr = "";
    //        rmEmployeeExcelFolder = rmEmployeeExcelFolder + FilePath;

    //        FileUpload1.SaveAs(rmEmployeeExcelFolder);
    //        switch (Extension)
    //        {
    //            case ".xls": //Excel 97-03
    //                conStr = ConfigurationManager.ConnectionStrings["Excel03ConString"].ConnectionString;
    //                break;
    //            case ".xlsx": //Excel 07
    //                conStr = ConfigurationManager.ConnectionStrings["Excel07ConString"].ConnectionString;
    //                break;
    //        }

    //        conStr = String.Format(conStr, rmEmployeeExcelFolder, isHDR);

    //        OleDbConnection connExcel = new OleDbConnection(conStr);
    //        OleDbCommand cmdExcel = new OleDbCommand();
    //        OleDbDataAdapter oda = new OleDbDataAdapter();
    //        System.Data.DataTable dt = new System.Data.DataTable();

    //        cmdExcel.Connection = connExcel;

    //        //Get the name of First Sheet
    //        connExcel.Open();

    //        System.Data.DataTable dtExcelSchema;
    //        dtExcelSchema =
    //            connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
    //        string SheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
    //        connExcel.Close();

    //        //Read Data from First Sheet
    //        connExcel.Open();
    //        cmdExcel.CommandText = "SELECT * From [" + SheetName + "]";
    //        oda.SelectCommand = cmdExcel;
    //        oda.Fill(dt);
    //        connExcel.Close();


    //        foreach (DataRow r in dt.Rows)
    //        {
    //            if (r[0].ToString() != "")
    //            {
    //                string empCode = Id_As_Per_DOB();
    //                d.operation("insert into pay_rm_emp_details (comp_code,emp_code,client_code,emp_name,mob_no2,email_id) values ('" + Session["COMP_CODE"].ToString() + "','" + empCode + "','" + Session["CLIENT_CODE"].ToString() + "','" + r[0].ToString() + "'," + r[1].ToString() + ",'" + r[2].ToString() + "')");
    //                //d.operation("insert into pay_rm_emp_details (comp_code,emp_code,client_code,emp_name,mob_no2,email_id) values ('" + Session["COMP_CODE"].ToString() + "','" + empCode + "','" + Session["CLIENT_CODE"].ToString() + "','" + r[0].ToString() + "','" + r[1].ToString() + "','" + r[2].ToString() + "')");
    //                SendHtmlFormattedEmail(empCode, r[0].ToString(), r[2].ToString(), "", "");
    //            }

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

    //public void Excel()
    //{
    //    //check if file exists
    //    if (FileUpload1.HasFile)
    //    {
    //        string filePath = string.Empty;

    //        string path = Server.MapPath("~/RahulExcel/");
    //        if (!Directory.Exists(path))
    //        {
    //            Directory.CreateDirectory(path);
    //        }
    //        //get file path
    //        filePath = path + Path.GetFileName(FileUpload1.FileName);
    //        //get file extenstion
    //        string extension = Path.GetExtension(FileUpload1.FileName);
    //        //save file on "Uploads" folder of project
    //        FileUpload1.SaveAs(filePath);

    //        string conString = string.Empty;
    //        //check file extension
    //        switch (extension)
    //        {
    //            case ".xls": //Excel 97-03.
    //                conString = ConfigurationManager.ConnectionStrings["Excel031ConString"].ConnectionString;
    //                break;
    //            case ".xlsx": //Excel 07 and above.
    //                conString = ConfigurationManager.ConnectionStrings["Excel070ConString"].ConnectionString;
    //                break;
    //        }

    //        //create datatable object
    //        DataTable dt = new DataTable();
    //        conString = string.Format(conString, filePath);

    //        //Use OldDb to read excel
    //        using (OleDbConnection connExcel = new OleDbConnection(conString))
    //        {
    //            using (OleDbCommand cmdExcel = new OleDbCommand())
    //            {
    //                using (OleDbDataAdapter odaExcel = new OleDbDataAdapter())
    //                {
    //                    cmdExcel.Connection = connExcel;

    //                    //Get the name of First Sheet.
    //                    connExcel.Open();
    //                    DataTable dtExcelSchema;
    //                    dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
    //                    string sheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
    //                    connExcel.Close();

    //                    //Read Data from First Sheet.
    //                    connExcel.Open();
    //                    cmdExcel.CommandText = "SELECT * From [" + sheetName + "]";
    //                    odaExcel.SelectCommand = cmdExcel;
    //                    odaExcel.Fill(dt);
    //                    connExcel.Close();
    //                }
    //            }
    //        }

    //        //bind datatable with GridView
    //        //GridView1.DataSource = dt;
    //        //GridView1.DataBind();

    //    }
    //    else
    //    {
    //        //You did not specify a file to upload
    //    }


    //}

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
                body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"> <html xmlns=\"http://www.w3.org/1999/xhtml\"> <body> <h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\">Hello <b>{empName}</b>,<br /><br /> <h2 style = \"font-family:Arial;font-size:9pt; text-align:left;\">Request you to complete your joining formalities by using the below link. </h2><h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">{accept_url}   <h2 />   <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">We would like to have your response with in 7 (Seven) working Days.</h2> <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">Please feel free to contact us in case of any query/clarification.</h2 > <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >We are looking forward to have you in our team.</h2> <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >~Best regards,<br />IHMS Team<br />  </h2>  </body> </html>";

                body = body.Replace("{accept_url}", d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id);//Change aspx file name here
                body = body.Replace("{empName}", empName); // Employee Name here
            }
            else
            {
                body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"> <html xmlns=\"http://www.w3.org/1999/xhtml\"> <body> <h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\">Hello <b>{empName}</b>,<br /><br /> <h2 style = \"font-family:Arial;font-size:9pt; text-align:left;\">Request you to complete your joining formalities by using the below link. </h2><h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">{accept_url}   <h2 />   <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">We would like to have your response with in 7 (Seven) working Days.</h2> <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">Please feel free to contact us in case of any query/clarification.</h2 > <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >We are looking forward to have you in our team.</h2> <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >~Best regards,<br />IHMS Team<br />  </h2>  </body> </html>";

                //body = body.Replace("{accept_url}", d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id);//Change aspx file name here
                body = body.Replace("{empName}", empName); // Employee Name here

            }
            using (MailMessage mailMessage = new MailMessage())
            {
                mailMessage.From = new MailAddress(from_emailid);//from email id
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

    public void getGrideview()
    {
        string where = "";
        gv_RMEmployee_Details.DataSource = null;
        gv_RMEmployee_Details.DataBind();
        try
        {
            //if (ddl_approval_state.SelectedValue != "Select" && ddl_approval_state.SelectedValue != "")
            //{
            //    where = " and pay_rm_emp_details.state_name = '" + ddl_approval_state.SelectedValue + "' ";
            //}
            //if (ddl_approval_unit_code.SelectedValue != "ALL" && ddl_approval_unit_code.SelectedValue != "")
            //{
            //    where = " and pay_rm_emp_details.unit_code = '" + ddl_approval_unit_code.SelectedValue + "' ";
            //}

            MySqlDataAdapter dr = new MySqlDataAdapter("select pay_rm_emp_details.id,pay_rm_emp_details.emp_code,CONCAT(COALESCE(pay_rm_emp_details.`emp_name`,''),' ',COALESCE(`middle_name`,''),' ',COALESCE(`last_name`,'')) as 'emp_name', father_name,date_of_birth,pay_rm_emp_details.designation,pay_rm_emp_details.gender,email_id,mob_no2,salary_amount,send_email_flag, date_format(last_updated,'%d/%m/%Y %h:%i:%s %p') as last_updated,date_format(pay_rm_emp_details.joining_date,'%d/%m/%Y') as joining_date,rejected_reason, rm_name,cluster_name,pay_employee_master.EMP_NAME as 'so_jso_name', CASE WHEN send_email_flag = '0' THEN 'In  Bucket of IHMS Admin' WHEN send_email_flag = '1' THEN 'In  Bucket of Employee' WHEN send_email_flag = '2' THEN 'In  Bucket of IHMS Admin' WHEN send_email_flag = '3' THEN 'In  Bucket of Licesing Team' WHEN send_email_flag = '4' THEN 'In  Bucket of Employee' WHEN send_email_flag = '5' THEN 'In  Bucket of IHMS Admin' WHEN send_email_flag = '6' THEN 'In  Bucket of IHMS Admin' WHEN send_email_flag = '7' THEN 'In  Bucket of ZM' WHEN send_email_flag = '8' THEN 'In  Bucket of BM' WHEN send_email_flag = '9' THEN 'In  Bucket of Employee' WHEN send_email_flag = '10' THEN 'In  Bucket of Employee' WHEN send_email_flag = '11' THEN 'Employee Joined' WHEN send_email_flag = '12' THEN 'In  Bucket of IHMS Admin' WHEN send_email_flag = '13' THEN 'In  Bucket of IHMS Admin' WHEN send_email_flag = '14' THEN 'In  Bucket of Employee' WHEN send_email_flag = '15' THEN 'In  Bucket of ZM' WHEN send_email_flag = '16' THEN 'In  Bucket of IHMS Admin' END AS 'In_Bucket',rejected_reason   from  pay_rm_emp_details INNER JOIN pay_cluster_details ON pay_rm_emp_details.comp_code = pay_cluster_details.comp_code AND pay_rm_emp_details.cluster_code = pay_cluster_details.cluster_code left JOIN pay_employee_master ON pay_rm_emp_details.comp_code = pay_employee_master.comp_code AND pay_rm_emp_details.so_jso_code = pay_employee_master.emp_code     where pay_rm_emp_details.comp_code='" + Session["comp_code"] + "' and pay_rm_emp_details.client_code='" + Session["client_code"].ToString() + "' and zonal_code ='" + Session["ZONE_NAME"] + "' order by last_updated desc", d.con);
            d.con.Open();
            DataTable dt = new DataTable();
            //DataSet DS1 = new DataSet();
            dr.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                gv_RMEmployee_Details.DataSource = dt;
                gv_RMEmployee_Details.DataBind();
                hd.Visible = true;
            }
            else
            {
                hd.Visible = false;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No Record Found');", true);
            }

            d.con.Close();
        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }


    }

    protected void gv_RMEmployeeExcel_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            ((LinkButton)e.Row.Cells[9].FindControl("lnk_approve")).Visible = false;
            ((LinkButton)e.Row.Cells[10].FindControl("lnk_reject")).Visible = false;
            ((LinkButton)e.Row.Cells[9].FindControl("lnk_edit")).Visible = false;
            ((LinkButton)e.Row.Cells[9].FindControl("lnk_Delete")).Visible = false;
        }
        catch { }

        if (e.Row.Cells[12].Text == "15")
        {
            try
            {
                if (e.Row.Cells[5].Text == "SO" || e.Row.Cells[5].Text == "JSO")
                {
                ((LinkButton)e.Row.Cells[9].FindControl("lnk_approve")).Visible = true;
                ((LinkButton)e.Row.Cells[10].FindControl("lnk_reject")).Visible = true;
                ((LinkButton)e.Row.Cells[9].FindControl("lnk_edit")).Visible = true;
                }
            }
            catch { }
        }
		
		
		if (e.Row.Cells[12].Text == "0" || e.Row.Cells[12].Text == "1")
        {
            try
            {
                ((LinkButton)e.Row.Cells[9].FindControl("lnk_Delete")).Visible = true;
            }
            catch { }
        }
        e.Row.Cells[12].Text = rm_email.status_text(e.Row.Cells[12].Text);

       // e.Row.Cells[0].Visible = false;
        //e.Row.Cells[2].Visible = false;
        e.Row.Cells[11].Visible = false;
    }

    protected void lnk_reject_Command(object sender, CommandEventArgs e)
    {

        // string emp_code = e.CommandArgument.ToString();
        //string employee_email_id = gv_RMEmployee_Details.SelectedRow.Cells[1].Text;
        string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ',' });
        string empCode = commandArgs[0];
        GridViewRow row = (GridViewRow)(((LinkButton)sender)).NamingContainer;
        string rejectedreason = (row.FindControl("rejected_reason") as System.Web.UI.WebControls.TextBox).Text;
        //string empMailId = commandArgs[1];
        //string empName = commandArgs[2];
        // string url = OfferletterPdfSend(empCode, empName);
        //SendHtmlOfferletterEmail(empCode, empName, empMailId, "Software", "", url);
        d.operation("update pay_rm_emp_details set send_email_flag ='8', rejected_reason='" + rejectedreason + "', last_updated = now(),ZM_Rejected_datetime=NOW() where id=" + empCode);
        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Rejected Successfully');", true);
        getGrideview();
    }
    protected void lnk_approve_Command(object sender, CommandEventArgs e)
    {

        //  string emp_code = e.CommandArgument.ToString();
        //string employee_email_id = gv_RMEmployee_Details.SelectedRow.Cells[1].Text;
        string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ',' });
        string empCode = commandArgs[0];
        string empMailId = commandArgs[1];
        string empName = commandArgs[2];
        //string url = OfferletterPdfSend(empCode, empName);
       // string designation = d.getsinglestring("select designation from pay_rm_emp_details where id = " + empCode);
        string designation = commandArgs[3];
        string err_msge = rm_email.send_offer_letter(empCode, empName, empMailId, designation, "", Session["comp_code"].ToString(), Session["client_code"].ToString(), HttpContext.Current.Server.MapPath("~/."), HttpContext.Current.Server.MapPath("~/Offerletter_new_" + designation + ".rpt"));
       if (err_msge == "M0001")
       {
           ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Sending Mail Id.');", true);
           return;
       }
       else
       {
           d.operation("update pay_rm_emp_details set send_email_flag ='4', last_updated = now(),Offer_Letter_Sent_datetime=NOW() where id=" + empCode);
           ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Offer Letter Sent Successfully');", true);
       }
        getGrideview();
    }
//    private void ReportLoad(string query, string downloadfilename, string emp_name)
//    {
//        try
//        {
//            System.Data.DataTable dt = new System.Data.DataTable();
//            MySqlCommand cmd = new MySqlCommand(query, d.con);
//            d.con.Open();
//            MySqlDataReader sda = cmd.ExecuteReader();
//            dt.Constraints.Clear();
//            dt.Load(sda);
//            d.con.Close();

//            crystalReport.SetDataSource(dt);
//            crystalReport.Refresh();

//            //crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, this.Response, true, downloadfilename);
//            crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Offer_Letter_" + emp_name + ".pdf");
//        }
//        catch (Exception ex)
//        {
//            Response.Write("<script language='javascript'>alert('" + Server.HtmlEncode(ex.Message) + "')</script>");
//        }
//        finally
//        {
//            d.con.Close();
//            d1.con.Close();
//            d.con1.Close();
//        }
//    }
//    public void send_offer_letter(string id, string empName, string empEmailId, string empDesignation, string link_expire_date)
//    {
//        string from_emailid = "", email_password = "";
//        try
//        {
//            d.con.Open();
//            MySqlCommand cmd = new MySqlCommand("select email_id,password from pay_client_master where comp_code='" + Session["comp_code"].ToString() + "' and client_code='" + Session["client_code"].ToString() + "' ", d.con);
//            MySqlDataReader dr = cmd.ExecuteReader();
//            if (dr.Read())
//            {
//                from_emailid = dr.GetValue(0).ToString();
//                email_password = dr.GetValue(1).ToString();
//            }
//            d.con.Close();
//            if (from_emailid == "" || email_password == "")
//            {
//                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Mail Id and Password in Client Master.');", true);
//                return;
//            }

//            crystalReport.Load(Server.MapPath("~/Offerletter_new_" + empDesignation + ".rpt"));
//string header = null;
//            string footer = null;
//            //string stamp = null;
//            header = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_header.png");
//            footer = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer.png");
//            //stamp = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_stamp.jpg");
//            crystalReport.DataDefinition.FormulaFields["header"].Text = @"'" + header + "'";
//            crystalReport.DataDefinition.FormulaFields["footer"].Text = @"'" + footer + "'";
//           // crystalReport.DataDefinition.FormulaFields["stamp"].Text = @"'" + stamp + "'";
//            string query = "SELECT pay_rm_emp_details.level as comp_code, UPPER(EMP_NAME) AS 'emp_name', DATE_FORMAT(pay_rm_emp_details.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', present_ADDRESS AS 'address', pay_rm_emp_details.Designation AS 'grade_code', pay_rm_emp_details.salary_amount AS 'SALARY_PER_MONTH', pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE, pay_rm_emp_details.CITY, pay_rm_emp_details.state_name AS 'STATE', pay_rm_emp_details.mob_no1 AS 'COMPANY_CONTACT_NO', DATE_FORMAT(NOW(), '%d/%m/%Y') AS 'System_Date', pay_billing_master.basic_salary, pay_billing_master.vda_salary, pay_billing_master.other_allow, pay_billing_master.cca_salary, (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) AS 'sal_bonus', (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) AS 'sal_hra', ((pay_billing_master.sal_pf * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100))) / 100) AS 'sal_pf', ((pay_billing_master.sal_esic * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100))) / 100) AS 'sal_esic', ifnull((SELECT employee_contribution FROM pay_master_lwf WHERE pay_master_lwf.STATE_NAME =pay_billing_master.billing_state), 0) AS 'lwf', IFNULL((SELECT MIN(SLAB_AMOUNT) FROM pay_pt_slab_master WHERE STATE_NAME = pay_billing_master.billing_state AND pay_billing_master.basic_salary + pay_billing_master.vda_salary + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + pay_billing_master.other_allow + pay_billing_master.cca_salary BETWEEN FROM_AMOUNT AND TO_AMOUNT AND (STR_TO_DATE('01/01/2018', '%d/%m/%Y') BETWEEN STR_TO_DATE(CONCAT('01/01/2018'), '%d/%m/%Y') AND STR_TO_DATE(CONCAT('01/01/2019'), '%d/%m/%Y'))), 0) AS 'PT' FROM pay_rm_emp_details INNER JOIN pay_company_master ON pay_rm_emp_details.comp_code = pay_company_master.comp_code INNER JOIN pay_billing_master ON pay_rm_emp_details.unit_code = pay_billing_master.billing_unit_code AND pay_rm_emp_details.comp_code = pay_billing_master.comp_code AND pay_rm_emp_details.Designation = pay_billing_master.Designation WHERE pay_rm_emp_details.id=" + id;
//            //string query = "SELECT pay_rm_emp_details.comp_code, EMP_NAME, DATE_FORMAT(pay_rm_emp_details.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', present_ADDRESS as address, Designation as grade_code, pay_rm_emp_details.salary_amount as SALARY_PER_MONTH, pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE, pay_rm_emp_details.CITY, pay_rm_emp_details.state_name as STATE , pay_rm_emp_details.mob_no1 as COMPANY_CONTACT_NO, date_format(Now(),'%d/%m/%Y') AS 'System_Date' FROM pay_rm_emp_details INNER JOIN pay_company_master ON pay_rm_emp_details.comp_code = pay_company_master.comp_code  WHERE pay_rm_emp_details.id=" + id;
//            //if (empDesignation.Equals("JSO"))
//            //{
//            //    query = "SELECT pay_rm_emp_details.comp_code, UPPER(EMP_NAME) AS 'emp_name', DATE_FORMAT(pay_rm_emp_details.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', present_ADDRESS AS 'address', pay_rm_emp_details.Designation AS 'grade_code', pay_rm_emp_details.salary_amount AS 'SALARY_PER_MONTH', pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE, pay_rm_emp_details.CITY, pay_rm_emp_details.state_name AS 'STATE', pay_rm_emp_details.mob_no1 AS 'COMPANY_CONTACT_NO', DATE_FORMAT(NOW(), '%d/%m/%Y') AS 'System_Date', (pay_billing_master.basic_salary * pay_rm_emp_details.level/26) as basic_salary, (pay_billing_master.vda_salary * pay_rm_emp_details.level/26) as vda_salary, (pay_billing_master.other_allow * pay_rm_emp_details.level/26) as other_allow, (pay_billing_master.cca_salary * pay_rm_emp_details.level/26) as cca_salary, ((((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) * pay_rm_emp_details.level/26) AS 'sal_bonus', ((pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) * pay_rm_emp_details.level/26) AS 'sal_hra', (((pay_billing_master.sal_pf * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100))) / 100) * pay_rm_emp_details.level/26) AS 'sal_pf', (((pay_billing_master.sal_esic * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100))) / 100) * pay_rm_emp_details.level/26) AS 'sal_esic', (SELECT employee_contribution FROM pay_master_lwf WHERE pay_master_lwf.STATE_NAME =pay_billing_master.billing_state) AS 'lwf', IFNULL((SELECT MIN(SLAB_AMOUNT) FROM pay_pt_slab_master WHERE STATE_NAME = pay_billing_master.billing_state AND (pay_billing_master.basic_salary * pay_rm_emp_details.level/26) + (pay_billing_master.vda_salary * pay_rm_emp_details.level/26) + ((pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) * pay_rm_emp_details.level/26) + ((((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) * pay_rm_emp_details.level/26) + (pay_billing_master.other_allow * pay_rm_emp_details.level/26) + (pay_billing_master.cca_salary * pay_rm_emp_details.level/26) BETWEEN FROM_AMOUNT AND TO_AMOUNT AND (STR_TO_DATE('01/01/2018', '%d/%m/%Y') BETWEEN STR_TO_DATE(CONCAT('01/01/2018'), '%d/%m/%Y') AND STR_TO_DATE(CONCAT('01/01/2019'), '%d/%m/%Y'))), 0) AS 'PT' FROM pay_rm_emp_details INNER JOIN pay_company_master ON pay_rm_emp_details.comp_code = pay_company_master.comp_code INNER JOIN pay_billing_master ON pay_rm_emp_details.unit_code = pay_billing_master.billing_unit_code AND pay_rm_emp_details.comp_code = pay_billing_master.comp_code AND pay_rm_emp_details.Designation = pay_billing_master.Designation WHERE pay_rm_emp_details.id=" + id;
//            //}

//            ///crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, false, "Offerletter");
//            ReportLoad(query, "OFFER_LETTER", empName.ToUpper());

//            // Response.End();

//            // string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
//            string body = "";


//            // body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"><html xmlns=\"http://www.w3.org/1999/xhtml\"><head><title></title><style>.accept{padding:10px;text-align:left;width:100%;background-color:#090;color:#fff;font-size: 15px;font-weight: bold;}.accept:hover{background-color:#0c0;}button a{color: #fff;}.reject{padding:10px;text-align:left;width:100%;background-color:#f00;color:#fff;font-size: 15px;font-weight: bold;}.reject:hover{background-color:#900;}.table1 th td{border:1px solid #000;}</style></head><body><br/><br/><h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\"><b>Dear {UserName}, <p>Based on our discussion please find the letter of offer for the position of HA/ SO/ JSO attached herein for your kind perusal.<br /> We look forward to your kind acceptance of the same within 7 days from the receipt of this mail to help issue your letter of Appointment.<br /> Please click on the link below for providing us your confirmation.<br /></b></h2>    <br>    <table  align=\"left\" cellspacing=\"5\" cellpadding=\"10\" style = \"font-family:Arial;font-size:10pt;\"><tr><td align=\"left\" style=\"background-color:#090;\"><button class=\"accept\" ><a href=\"{accept_url}\" ><span>Accept Offer</span></a></button></td><td align=\"left\" style=\"background-color:#f00;\"><button class=\"reject\" ><a href=\"{reject_url}\" ><span>Reject Offer</span></a></button></td></tr></table> <p> Thanks & Regards <br /> IH&MS Team</body></html>";
//            body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"><html xmlns=\"http://www.w3.org/1999/xhtml\"><head><title></title><style>.accept{padding:10px;text-align:left;width:100%;background-color:#090;color:#fff;font-size: 15px;font-weight: bold;}.accept:hover{background-color:#0c0;}button a{color: #fff;}.reject{padding:10px;text-align:left;width:100%;background-color:#f00;color:#fff;font-size: 15px;font-weight: bold;}.reject:hover{background-color:#900;}.table1 th td{border:1px solid #000;}</style></head><body><br/><br/><h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\"><p>Dear {UserName},</p><p></p><p>Based on our discussion please find the letter of Offer for the position of " + (empDesignation.Equals("HA") ? "Health Associate" : (empDesignation.Equals("SO") ? "Sales Officer" : "Junior Sales Officer")) + " attached herein for your kind perusal. <br />We look forward to your kind acceptance of the same within 7 days from the receipt of this mail to help us issue your letter of Appointment.</p><p>Please click on the link below for providing us your confirmation.</p><p><br><table  align=\"left\" cellspacing=\"5\" cellpadding=\"10\" style = \"font-family:Arial;font-size:10pt;\"><tr><td align=\"left\" style=\"background-color:#090;\"><button class=\"accept\" ><a href=\"{accept_url}\" ><span>Accept Offer</span></a></button></td><td align=\"left\" style=\"background-color:#f00;\"><button class=\"reject\" ><a href=\"{reject_url}\" ><span>Reject Offer</span></a></button></td></tr></table></p><p>Thanks &amp; Regards</p><p>Ms. Shraddha Gaikawad<br /> +91 9370342741<br /> <b>Email ID:</b> supportdesk@ihmsindia.com<br /> <b>Immediate Reporting :</b> Ms. Rakshanda<br /> <b>Email ID :</b> account1@ihmsindia.com<br /> </p></body></html>";
//            body = body.Replace("{accept_url}", d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id + "&B=Accept");//Change aspx file name here
//            body = body.Replace("{reject_url}", d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id + "&B=Reject");//Change aspx file name here
//            body = body.Replace("{UserName}", empName); // Employee Name here


//            using (MailMessage mailMessage = new MailMessage())
//            {
//                mailMessage.From = new MailAddress(from_emailid);//from email id
//                //mailMessage.From = new MailAddress("adminservices.pune@ihms.co.in");//from email id
//                mailMessage.Subject = "Offer for the post of " + empDesignation.ToUpper();
//                mailMessage.Body = body;
//                mailMessage.Attachments.Add(new Attachment(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Offer_Letter_" + empName + ".pdf"));

//                mailMessage.IsBodyHtml = true;
//                //mailMessage.To.Add(new MailAddress("vinod@celtsoft.com"));//Change To email id here
//                mailMessage.To.Add(new MailAddress(empEmailId.ToString()));//Change To email id here
//                SmtpClient smtp = new SmtpClient("smtp.gmail.com");
//                //smtp.Host = ConfigurationManager.AppSettings["Host"];
//                smtp.EnableSsl = true;
//                System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
//                NetworkCred.UserName = from_emailid;//from email id
//                NetworkCred.Password = email_password;//from email id password
//                //NetworkCred.UserName = "adminservices.pune@ihms.co.in";//from email id
//                //NetworkCred.Password = "pune@321";//from email id password
//                smtp.UseDefaultCredentials = true;
//                smtp.Credentials = NetworkCred;
//                smtp.Port = 587;
//                smtp.Send(mailMessage);
//                //d.operation("update pay_rm_emp_details set send_email_flag ='1', last_updated = now() where id=" + id.ToString());
//            }
//        }
//        catch (Exception ee)
//        {
//            throw ee;
//        }
//        finally
//        {
//            File.Delete(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Offer_Letter_" + empName.ToUpper() + ".pdf");
//        }
//    }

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
    protected void btn_open_ess_Click(object sender, EventArgs e)
    {
        // string empCode = Id_As_Per_DOB();
        string id = d.getsinglestring("insert into pay_rm_emp_details (comp_code,client_code,emp_name,mob_no2,email_id,designation,level,send_email_flag,state_name,unit_code,branch_manager,rm_code,rm_name,zonal_code,send_link_by, last_updated,cluster_code) values ('" + Session["COMP_CODE"].ToString() + "','" + Session["CLIENT_CODE"].ToString() + "','" + txt_eename.Text + "'," + txt_mobile.Text + ",'" + txt_email.Text + "','" + ddl_designation.SelectedValue + "','" + (ddl_designation.SelectedValue == "JSO" ? ddl_level.SelectedValue : "") + "',0,'" + ddl_zone_state.SelectedValue + "','" + ddl_zone_unit_code.SelectedValue + "','" + ddl_branch_manager.SelectedValue + "','" + ddl_rm.SelectedValue + "','" + ddl_rm.SelectedItem + "','" + Session["Zone_name"].ToString() + "','ZM', now(),(select cluster_code from pay_rm_details where emp_code = '" + ddl_rm.SelectedValue + "'));select max(id) from pay_rm_emp_details");
        //SendHtmlFormattedEmail(id, txt_eename.Text, txt_email.Text, "", "");
        string targetURL = d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id;
        //System.Diagnostics.Process.Start(targetURL);
        Response.Write("<script>window.open('" + targetURL + "');</script>");
        btnclose_Click(null, null);
    }
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        //string empCode = Id_As_Per_DOB();
        string id = d.getsinglestring("insert into pay_rm_emp_details (comp_code,client_code,emp_name,mob_no2,email_id,designation,level,state_name,unit_code,branch_manager,rm_code,rm_name,zonal_code,send_link_by,last_updated,cluster_code) values ('" + Session["COMP_CODE"].ToString() + "','" + Session["CLIENT_CODE"].ToString() + "','" + txt_eename.Text + "'," + txt_mobile.Text + ",'" + txt_email.Text + "','" + ddl_designation.SelectedValue + "','" + (ddl_designation.SelectedValue == "JSO" ? ddl_level.SelectedValue : "select") + "','" + ddl_zone_state.SelectedValue + "','" + ddl_zone_unit_code.SelectedValue + "','" + ddl_branch_manager.SelectedValue + "','" + ddl_rm.SelectedValue + "','" + ddl_rm.SelectedItem + "','" + Session["Zone_name"].ToString() + "','ZM', now(),(select cluster_code from pay_rm_details where emp_code = '" + ddl_rm.SelectedValue + "'));select max(id) from pay_rm_emp_details");
        //d.operation("insert into pay_rm_emp_details (comp_code,emp_code,client_code,emp_name,mob_no2,email_id) values ('" + Session["COMP_CODE"].ToString() + "','" + empCode + "','" + Session["CLIENT_CODE"].ToString() + "','" + r[0].ToString() + "','" + r[1].ToString() + "','" + r[2].ToString() + "')");
        SendHtmlFormattedEmail(id, txt_eename.Text, txt_email.Text, "", "");
        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Link Sent Successfully');", true);
        // getGrideview();
        btnclose_Click(null, null);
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

            string where = "";


            if (ddl_link_state.SelectedValue != "ALL" && ddl_link_state.SelectedValue != "")
            {
                where = " and pay_rm_emp_details.state_name = '" + ddl_link_state.SelectedValue + "' ";
            }
            if (ddl_link_unit.SelectedValue != "ALL" && ddl_link_unit.SelectedValue != "")
            {
                where = " and pay_rm_emp_details.unit_code = '" + ddl_link_unit.SelectedValue + "' ";
            }

            // link send code
            System.Data.DataTable dt_item = new System.Data.DataTable();

            gv_link_send.DataSource = null;
            gv_link_send.DataBind();

            MySqlDataAdapter cmd_item = null;

            cmd_item = new MySqlDataAdapter("SELECT branch_manager,rm_name,send_link_by,emp_name,mob_no2, case when send_email_flag = '1' then 'Link Send' end as 'send_email_flag' from  pay_rm_emp_details inner join pay_unit_master  on pay_unit_master.comp_code = pay_rm_emp_details.comp_code and pay_unit_master.client_code = pay_rm_emp_details.client_code and  pay_unit_master.unit_code = pay_rm_emp_details.unit_code  where pay_rm_emp_details.comp_code='" + Session["comp_code"] + "' and pay_rm_emp_details.client_code='" + Session["client_code"].ToString() + "' and txt_zone ='" + Session["ZONE_NAME"] + "'  and send_email_flag = '1' and rejected_reason is null " + where, d.con);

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

            cmd_item1 = new MySqlDataAdapter("SELECT emp_name,mob_no2, case when send_email_flag = '2' then 'Employee Data Uploaded'  end as 'send_email_flag' from  pay_rm_emp_details inner join pay_unit_master  on pay_unit_master.comp_code = pay_rm_emp_details.comp_code and pay_unit_master.client_code = pay_rm_emp_details.client_code and  pay_unit_master.unit_code = pay_rm_emp_details.unit_code  where pay_rm_emp_details.comp_code='" + Session["comp_code"] + "' and pay_rm_emp_details.client_code='" + Session["client_code"].ToString() + "' and txt_zone ='" + Session["ZONE_NAME"] + "'  and send_email_flag = '2' " + where, d.con);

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

            cmd_item2 = new MySqlDataAdapter("SELECT emp_name,mob_no2, case when send_email_flag = '4' then 'Offer Letter Send' end as 'send_email_flag' from  pay_rm_emp_details inner join pay_unit_master  on pay_unit_master.comp_code = pay_rm_emp_details.comp_code and pay_unit_master.client_code = pay_rm_emp_details.client_code and  pay_unit_master.unit_code = pay_rm_emp_details.unit_code  where pay_rm_emp_details.comp_code='" + Session["comp_code"] + "' and pay_rm_emp_details.client_code='" + Session["client_code"].ToString() + "' and txt_zone ='" + Session["ZONE_NAME"] + "'  and send_email_flag = '4' " + where, d.con);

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

            cmd_item3 = new MySqlDataAdapter("SELECT emp_name,mob_no2, case when send_email_flag = '5' then 'Offer Letter Accepted' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and send_email_flag = '5' " + where, d.con);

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

            cmd_item4 = new MySqlDataAdapter("SELECT emp_name,mob_no2, case when send_email_flag = '6' then 'Offer Letter Rejected' end as 'send_email_flag' from  pay_rm_emp_details inner join pay_unit_master  on pay_unit_master.comp_code = pay_rm_emp_details.comp_code and pay_unit_master.client_code = pay_rm_emp_details.client_code and  pay_unit_master.unit_code = pay_rm_emp_details.unit_code  where pay_rm_emp_details.comp_code='" + Session["comp_code"] + "' and pay_rm_emp_details.client_code='" + Session["client_code"].ToString() + "' and txt_zone ='" + Session["ZONE_NAME"] + "'  and send_email_flag = '6' and rejected_reason is not null " + where, d.con);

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

            cmd_item5 = new MySqlDataAdapter("SELECT pay_rm_emp_details.emp_name,mob_no2,case when send_email_flag = '10' then 'Joining Pending' end as 'send_email_flag'  from  pay_rm_emp_details inner join pay_unit_master  on pay_unit_master.comp_code = pay_rm_emp_details.comp_code and pay_unit_master.client_code = pay_rm_emp_details.client_code and  pay_unit_master.unit_code = pay_rm_emp_details.unit_code   where pay_rm_emp_details.comp_code='" + Session["comp_code"] + "' and pay_rm_emp_details.client_code='" + Session["client_code"].ToString() + "' and txt_zone ='" + Session["ZONE_NAME"] + "' and send_email_flag = '10' " + where + "", d.con);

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

            cmd_item6 = new MySqlDataAdapter("SELECT emp_name,mob_no2, case when send_email_flag = '10' then 'Joining Completed' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and send_email_flag = '10' " + where, d.con);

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

            cmd_item7 = new MySqlDataAdapter("SELECT emp_name,mob_no2, rejected_by, case when send_email_flag = '9' then 'KYC Rejected' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and send_email_flag = '9' and rejected_reason is not null " + where, d.con);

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

    protected void ddl_zone_state_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_zone_state.SelectedValue != "Select")
        {
            ddl_zone_unit_code.DataSource = null;
            ddl_zone_unit_code.DataBind();

            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("select distinct UNIT_NAME,unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "'  and txt_zone ='" + Session["ZONE_NAME"] + "' and client_code='" + Session["client_code"].ToString() + "' and state_name = '" + ddl_zone_state.SelectedValue + "' ORDER BY client_code", d1.con);
            d1.con.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_zone_unit_code.DataSource = dt_item;
                    ddl_zone_unit_code.DataTextField = dt_item.Columns[0].ToString();
                    ddl_zone_unit_code.DataValueField = dt_item.Columns[1].ToString();
                    ddl_zone_unit_code.DataBind();

                }
                dt_item.Dispose();

                d1.con.Close();
                ddl_zone_unit_code.Items.Insert(0, "Select");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con.Close();
            }
        }
    }
    protected void ddl_zone_unit_code_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_zone_unit_code.SelectedValue != "Select")
        {
            ddl_branch_manager.DataSource = null;
            ddl_branch_manager.DataBind();

            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("select locationHead_name from pay_unit_master where comp_code='" + Session["comp_code"] + "'  and client_code='" + Session["client_code"].ToString() + "' and state_name = '" + ddl_zone_state.SelectedValue + "' and unit_code = '" + ddl_zone_unit_code.SelectedValue + "' ORDER BY locationHead_name", d1.con);
            d1.con.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_branch_manager.DataSource = dt_item;
                    ddl_branch_manager.DataTextField = dt_item.Columns[0].ToString();
                    ddl_branch_manager.DataBind();
                }
                dt_item.Dispose();

                d1.con.Close();
                ddl_branch_manager.Items.Insert(0, "Select");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con.Close();
            }
        }

    }
    protected void ddl_branch_manager_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_branch_manager.SelectedValue != "Select")
        {   //concat(rm_name,'-',emp_code)
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("select  rm_name,emp_code from pay_rm_details where comp_code='" + Session["comp_code"] + "'  and client_code='" + Session["client_code"].ToString() + "' and state = '" + ddl_zone_state.SelectedValue + "' and unit_code = '" + ddl_zone_unit_code.SelectedValue + "' ORDER BY client_code", d1.con);
            d1.con.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_rm.DataSource = dt_item;
                    ddl_rm.DataTextField = dt_item.Columns[0].ToString();
                    ddl_rm.DataValueField = dt_item.Columns[1].ToString();
                    ddl_rm.DataBind();
                }
                dt_item.Dispose();

                d1.con.Close();
                ddl_rm.Items.Insert(0, "Select");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con.Close();
            }
        }

    }

    protected void ddl_link_state_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        string where = "";
        if (ddl_link_state.SelectedValue != "Select")
        {
            if (ddl_link_state.SelectedValue != "ALL" && ddl_link_state.SelectedValue != "")
            {
                where = " and state_name = '" + ddl_link_state.SelectedValue + "' ";
            }

            ddl_link_unit.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("select distinct UNIT_NAME,unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "'  and txt_zone ='" + Session["ZONE_NAME"] + "' and client_code='" + Session["client_code"].ToString() + "' " + where + "  ORDER BY client_code", d1.con);
            d1.con.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_link_unit.DataSource = dt_item;
                    ddl_link_unit.DataTextField = dt_item.Columns[0].ToString();
                    ddl_link_unit.DataValueField = dt_item.Columns[1].ToString();
                    ddl_link_unit.DataBind();
                }
                dt_item.Dispose();

                d1.con.Close();
                ddl_link_unit.Items.Insert(0, "ALL");
                offer_letter_link();
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con.Close();
            }
        }


    }
    protected void ddl_link_unit_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        offer_letter_link();
    }
    protected void ddl_approval_state_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "2";

        if (ddl_approval_state.SelectedValue != "Select")
        {

            ddl_link_unit.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("select distinct UNIT_NAME,unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "'  and txt_zone ='" + Session["ZONE_NAME"] + "' and client_code='" + Session["client_code"].ToString() + "' and state_name = '" + ddl_approval_state.SelectedValue + "'  ORDER BY client_code", d1.con);
            d1.con.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_approval_unit_code.DataSource = dt_item;
                    ddl_approval_unit_code.DataTextField = dt_item.Columns[0].ToString();
                    ddl_approval_unit_code.DataValueField = dt_item.Columns[1].ToString();
                    ddl_approval_unit_code.DataBind();
                }
                dt_item.Dispose();

                d1.con.Close();
                ddl_approval_unit_code.Items.Insert(0, "ALL");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con.Close();
            }
        }


    }

    protected void ddl_approval_unit_code_SelectedIndexChanged(object sender, EventArgs e)
    {
        gv_RMEmployee_Details.DataSource = null;
        gv_RMEmployee_Details.DataBind();
        hd.Visible = false;
        //ddl_give_approval.SelectedIndex = 0;
    }

    protected void btn_attend_show_Click(object sender, EventArgs e)
    {
        hidtab.Value = "2";
        gv_attendance_panel.Visible = false;
        gv_approve_attendace.DataSource = null;
        gv_approve_attendace.DataBind();
        Panel1.Visible = false;
        btn_client_attend.Visible = false;
        if (ddl_give_approval.SelectedValue == "offer_letter")
        {
            getGrideview();
            gv_attendance_panel.Visible = true;
        }
        else if (ddl_give_approval.SelectedValue == "attendance")
        {
            string flag = d.getsinglestring("Select rm_bm_approval_flag from pay_attendance_muster where comp_code='" + Session["comp_code"].ToString() + "' and unit_code='" + ddl_approval_unit_code.SelectedValue + "' and month='" + txttodate.Text.Substring(0, 2) + "' and year='" + txttodate.Text.Substring(3) + "' and rm_bm_approval_status is not null ");
            //if (flag == "3")
            //{
            //   // ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Branch Already Approve By Zonal Manager');", true);
            //   // return;
            //}
            if (flag != "2" && flag != "3" && flag != "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('For This Branch Attendance Not Approve By Branch Manager');", true);
                return;
            }
            gv_attendace_load();
        }
    }
    protected void gv_attendace_load()
    {

        try
        {
            System.Data.DataTable dt = new System.Data.DataTable();

            //apporve_attendace gridview
            gv_approve_attendace.DataSource = null;
            gv_approve_attendace.DataBind();
            clear();
            //  dt = d.approve_attendance_download(Session["COMP_CODE"].ToString(), ddl_client_attend.SelectedValue, ddl_approval_state.SelectedValue, ddl_approval_unit_code.SelectedValue, txttodate.Text.Substring(0, 2), txttodate.Text.Substring(3), 1,"", "");

            //   DataTable dt = new DataTable();
            // string flag = " AND pay_files_timesheet.invoice_flag = 0  and  pay_files_timesheet.flag = 1 and pay_files_timesheet.status = 'Approve By Admin' and pay_files_timesheet.status is not null   order by pay_files_timesheet . state, pay_unit_master.unit_name";
            string where1 = "pay_employee_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_employee_master.client_code='" + Session["client_code"].ToString() + "' AND state_name = '" + ddl_approval_state.SelectedValue + "' and pay_attendance_muster.unit_code='" + ddl_approval_unit_code.SelectedValue + "' AND   pay_attendance_muster.month = '" + txttodate.Text.Substring(0, 2) + "' AND pay_attendance_muster.year = '" + txttodate.Text.Substring(3) + "' ";

            if (ddl_approval_state.SelectedValue == "ALL")
            {
                where1 = "pay_employee_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_employee_master.client_code='" + Session["client_code"].ToString() + "'   AND   pay_attendance_muster.month = '" + txttodate.Text.Substring(0, 2) + "' AND pay_attendance_muster.year = '" + txttodate.Text.Substring(3) + "' ";
            }
            else if (ddl_approval_unit_code.SelectedValue == "ALL")
            {
                where1 = "pay_employee_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_employee_master.client_code='" + Session["client_code"].ToString() + "' AND state_name = '" + ddl_approval_state.SelectedValue + "'  AND   pay_attendance_muster.month = '" + txttodate.Text.Substring(0, 2) + "' AND pay_attendance_muster.year = '" + txttodate.Text.Substring(3) + "'  ";
            }
            //if (count == 2)
            //{
            //   where1 = " pay_files_timesheet.rm_bm_approval_flag =2 || pay_files_timesheet.rm_bm_approval_flag =3 and " + where1;
            //}


            d.con.Open();
            //  MySqlCommand cmd = new MySqlCommand("SELECT  client_name  AS 'client_name',  pay_files_timesheet . state  as 'state_name',  unit_name  as 'branch_name', cast(concat( month ,'/',year) as char) as 'month_year',rm_bm_approval_status,   file_name  as 'Attendance_file', pay_files_timesheet.unit_code as 'unit_code',CASE WHEN reject_status = '0' THEN '' ELSE reject_status END AS 'rejected_reason',pay_files_timesheet.id FROM  pay_files_timesheet  INNER JOIN  pay_client_master  ON  pay_files_timesheet . client_code  =  pay_client_master . client_code  INNER JOIN  pay_unit_master  ON  pay_unit_master . COMP_CODE  =  pay_files_timesheet . COMP_CODE  AND  pay_unit_master . unit_code  =  pay_files_timesheet . unit_code  WHERE " + where1 + " ", d.con);
            MySqlCommand cmd = new MySqlCommand("SELECT client_name,state_name,pay_unit_master.UNIT_name AS 'branch_name',CAST(CONCAT(pay_attendance_muster.month,'/',pay_attendance_muster.year)AS CHAR) AS 'month_year',pay_attendance_muster.rm_bm_approval_status,pay_attendance_muster.unit_code AS 'unit_code', pay_employee_master.cluster_code,cluster_name,rm_name,rm_code,rm_bm_reject_reason as 'reject_reason' FROM pay_employee_master INNER JOIN pay_attendance_muster ON pay_attendance_muster.EMP_CODE = pay_employee_master.EMP_CODE INNER JOIN  pay_unit_master ON pay_attendance_muster.COMP_CODE = pay_unit_master.COMP_CODE AND pay_attendance_muster.UNIT_CODE = pay_unit_master.UNIT_CODE INNER JOIN pay_cluster_details ON pay_cluster_details.cluster_code = pay_employee_master.cluster_code INNER JOIN pay_rm_details ON pay_rm_details.emp_code = pay_employee_master.rm_code  where  " + where1 + "GROUP BY pay_employee_master.rm_code", d.con);
            MySqlDataAdapter dt_item = new MySqlDataAdapter(cmd);
            dt_item.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                gv_approve_attendace.DataSource = dt;
                gv_approve_attendace.DataBind();
                Panel1.Visible = true;
                btn_attend_approve.Visible = true;
                btn_reject_gv.Visible = true;
                string check_status = d.getsinglestring("SELECT pay_attendance_muster.rm_bm_approval_flag FROM pay_employee_master INNER JOIN pay_attendance_muster ON pay_attendance_muster.EMP_CODE = pay_employee_master.EMP_CODE INNER JOIN  pay_unit_master ON pay_attendance_muster.COMP_CODE = pay_unit_master.COMP_CODE AND pay_attendance_muster.UNIT_CODE = pay_unit_master.UNIT_CODE INNER JOIN pay_cluster_details ON pay_cluster_details.cluster_code = pay_employee_master.cluster_code INNER JOIN pay_client_master ON pay_employee_master.client_code = pay_client_master.client_code  where  " + where1 + " and rm_bm_approval_flag !='2' GROUP BY pay_employee_master.cluster_code");
                if (check_status != "" && check_status != "3")
                {
                    btn_attend_approve.Visible = false;
                    btn_reject_gv.Visible = false;
                }
                btn_client_attend.Visible = true;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No Matching Record Found');", true);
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
    protected void gv_approve_attendace_RowDataBound(object sender, GridViewRowEventArgs e)
    {


        Color color = System.Drawing.ColorTranslator.FromHtml("#90EE90");
        Color color1 = System.Drawing.ColorTranslator.FromHtml("#FF4C4C");
        Color color2 = System.Drawing.ColorTranslator.FromHtml("#FACC2E");
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
            if (e.Row.Cells[5].Text.ToUpper().Equals("APPROVE BY ZM"))
            {
                e.Row.BackColor = color;
            }
            else if (e.Row.Cells[5].Text.ToUpper().Equals("REJECT BY ZM"))
            {
                e.Row.BackColor = color1;
            }
        }

        e.Row.Cells[6].Visible = false;
        //e.Row.Cells[8].Visible = false;
        ////e.Row.Cells[9].Visible = false;
        ////e.Row.Cells[10].Visible = false;
        //e.Row.Cells[12].Visible = false;
    }
    protected void zip_download_Click(object sender, EventArgs e)
    {
        string clientdir = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "final_invoice\\" + Session["client_code"].ToString().Replace(" ", "_") + "_attendance");
        try
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = d.approve_attendance_download(Session["COMP_CODE"].ToString(), Session["client_code"].ToString(), ddl_approval_state.SelectedValue, ddl_approval_unit_code.SelectedValue, txttodate.Text.Substring(0, 2), txttodate.Text.Substring(3), 2, "", "");

            if (dt.Rows.Count > 0)
            {
                string zip_filename = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "final_invoice\\" + Session["client_code"].ToString().Replace(" ", "_") + "_ATTENDANCE.zip");
                if (System.IO.File.Exists(zip_filename))
                {
                    File.Delete(zip_filename);
                }

                //check if dir exists
                bool exists = System.IO.Directory.Exists(clientdir);

                if (exists)
                {
                    //delete files from dir
                    System.IO.DirectoryInfo di = new DirectoryInfo(clientdir);

                    foreach (FileInfo file in di.GetFiles())
                    {
                        file.Delete();
                    }
                }
                else
                {
                    System.IO.Directory.CreateDirectory(clientdir);
                }

                exists = System.IO.Directory.Exists(zip_filename);
                if (exists)
                {
                    File.Delete(zip_filename);
                }


                foreach (DataRow row in dt.Rows)
                {
                    string file = row.Field<string>("Attendance_file");
                    string new_file = (row.Field<string>("state_name")).ToUpper() + "_" + (row.Field<string>("branch_name")).ToUpper() + Path.GetExtension(file);
                    File.Copy(Server.MapPath("~\\approved_attendance_images\\" + file), clientdir + "\\" + new_file, true);
                }

                ZipFile.CreateFromDirectory(clientdir, zip_filename);
                Response.Clear();
                Response.ContentType = "Application/pdf";
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + Session["client_code"].ToString().Replace(" ", "_") + "_ATTENDANCE.zip");
                Response.TransmitFile(zip_filename);
                Response.End();
            }

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            System.IO.DirectoryInfo myDirInfo = new DirectoryInfo(clientdir);

            foreach (FileInfo file in myDirInfo.GetFiles())
            {
                file.Delete();
            }
        }
    }
    //protected void downloadfile(string filename, string unit_name)
    //{

    //    var result = filename.Substring(filename.Length - 4);
    //    if (result.Contains("jpeg"))
    //    {
    //        result = ".jpeg";
    //    }
    //    try
    //    {
    //        string path2 = Server.MapPath("~\\approved_attendance_images\\" + filename);
    //        string unitName = unit_name + "-Attendance" + result;
    //        Response.Clear();
    //        Response.ContentType = "Application/pdf/jpg/jpeg/png/zip";
    //        Response.AppendHeader("Content-Disposition", "attachment; filename=" + unitName);
    //        Response.TransmitFile("~\\approved_attendance_images\\" + filename);
    //        Response.WriteFile(path2);
    //        HttpContext.Current.ApplicationInstance.CompleteRequest();
    //        Response.End();
    //        Response.Close();

    //    }
    //    catch (Exception ex) { }


    //}
    //protected void lnkDownload_Command(object sender, CommandEventArgs e)
    //{

    //    string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ',' });
    //    string filename = commandArgs[0];
    //    string unit_name = commandArgs[1];

    //    if (filename != "")
    //    {
    //        downloadfile(filename, unit_name);
    //    }

    //    else
    //    {
    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attachment File Cannot Be Uploaded !!!')", true);
    //    }
    //}
    protected void gv_approve_attendace_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_approve_attendace.UseAccessibleHeader = false;
            gv_approve_attendace.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }

    protected void btn_attend_approve_Click(object sender, EventArgs e)
    {
        hidtab.Value = "2";
        try { ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true); }
        catch { }
        int result = 0;
        string emp_code = null;
        string unit_code = null;
        foreach (GridViewRow gvrow in gv_approve_attendace.Rows)
        {
            unit_code = null;
            emp_code = null;
            string cluster_code = null,rm_code=null;
            unit_code = (string)gv_approve_attendace.DataKeys[gvrow.RowIndex].Value;


            var checkbox = gvrow.FindControl("chk_client") as System.Web.UI.WebControls.CheckBox;
            if (checkbox.Checked == true)
            {

                try
                {
                    cluster_code = gvrow.Cells[7].Text;
                    rm_code = gvrow.Cells[9].Text;
                    string approval_val = d.getsinglestring("select rm_bm_approval_flag from pay_attendance_muster where  COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' and unit_code='" + unit_code + "' and month = '" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "' and emp_code in (select emp_code as 'emp_code' from pay_employee_master where  COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' and unit_code='" + unit_code + "' and cluster_code ='" + cluster_code + "' and rm_code ='" + rm_code + "') and (rm_bm_approval_flag = 0 || rm_bm_approval_flag = 1)");
                    if (approval_val == "0" || approval_val == "1")
                     {
                         ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attendace Can Not Approved By Cluster !!');", true);
                         return;
                     }
                    
                     emp_code = d.get_group_concat("select distinct(emp_code) as 'emp_code' from pay_attendance_muster where  COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' and unit_code='" + unit_code + "' and month = '" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "' and emp_code in (select emp_code as 'emp_code' from pay_employee_master where  COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' and unit_code='" + unit_code + "' and cluster_code ='" + cluster_code + "' and rm_code ='" + rm_code + "') and rm_bm_approval_flag != 0");


                    emp_code = emp_code.Replace(",", "','");
                    if (!emp_code.Equals(""))
                    {
                        result = d.operation("update pay_files_timesheet set rm_bm_approval_flag = '3',  rm_bm_approval_status = 'Approve By ZM', reject_status='0' where COMP_CODE='" + Session["COMP_CODE"].ToString() + "' and unit_code='" + unit_code + "' and month = '" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "'  ");

                        result = d.operation("update pay_attendance_muster set rm_bm_approval_flag = '3',rm_bm_approval_status = 'Approve By ZM',rm_bm_reject_reason ='' where COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' and  month ='" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "'  and unit_code='" + unit_code + "' and emp_code in('" + emp_code + "')");

                        // d.operation("Update pay_attendance_reject_master set flag = 1 where comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code = '" + unit_code + "' and month = '" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "'");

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

        }
        if (result > 0)
        {

            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attendace Approved Successfully !!');", true);
        }

        gv_attendace_load();
        show_attedance_link();
    }
    protected void btn_reject_gv_Click(object sender, EventArgs e)
    {
        string reject_reason = null;
        int result = 0;




        foreach (GridViewRow gvrow in gv_approve_attendace.Rows)
        {

            var checkbox = gvrow.FindControl("chk_client") as System.Web.UI.WebControls.CheckBox;
            if (checkbox.Checked == true)
            {
               
                string unit_code_rej = (string)gv_approve_attendace.DataKeys[gvrow.RowIndex].Value;
                TextBox txt_returnqty = (TextBox)gvrow.FindControl("reject_reason");
                reject_reason = (txt_returnqty.Text);
                string cluster_code = null, emp_code = null, rm_code=null;

                if (reject_reason != "")
                {

                    cluster_code = gvrow.Cells[7].Text;
                    rm_code = gvrow.Cells[9].Text;
                    emp_code = d.get_group_concat("select distinct(emp_code) as 'emp_code' from pay_attendance_muster where  COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' and unit_code='" + unit_code_rej + "' and month = '" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "' and emp_code in (select emp_code as 'emp_code' from pay_employee_master where  COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' and unit_code='" + unit_code_rej + "' and cluster_code ='" + cluster_code + "' and rm_code ='" + rm_code + "') and rm_bm_approval_flag != 0");


                    emp_code = emp_code.Replace(",", "','");
                    if (!emp_code.Equals(""))
                    {
                        result = d.operation("update pay_files_timesheet set rm_bm_approval_flag = '1', rm_bm_approval_status='Rejected By ZM',reject_status='" + reject_reason + "' where COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' and  month ='" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "'  and unit_code='" + unit_code_rej + "'");
                        result = d.operation("update pay_attendance_muster set rm_bm_approval_flag = '1', rm_bm_approval_status='Rejected By ZM',rm_bm_reject_reason='" + reject_reason + "' where COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' and  month ='" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "'  and unit_code='" + unit_code_rej + "' and emp_code in('" + emp_code + "')");

                    }
                   
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Reject Reason')", true);
                    return;

                }
               


            }

        }
        if (result > 0)
        {
            gv_attendace_load();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attendace Rejected Successfully !!');", true);
            //gv_attendace_load();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attendace Not Rejected !!');", true);
            gv_attendace_load();
            show_attedance_link();

        }
    }

    protected void btn_attend_Click(object sender, EventArgs e)
    {
        try
        {
            string where = "";
            where = " pay_attendance_muster.comp_code = '" + Session["comp_code"].ToString() + "' and pay_attendance_muster.unit_code = '" + ddl_approval_unit_code.SelectedValue + "'   and pay_attendance_muster.month = '" + txttodate.Text.Substring(0, 2) + "' and pay_attendance_muster.Year = '" + txttodate.Text.Substring(3) + "' and pay_attendance_muster.tot_days_present > 0 AND pay_attendance_muster.rm_bm_approval_flag =2 || pay_attendance_muster.rm_bm_approval_flag =3 ORDER BY  pay_unit_master.state_name , pay_unit_master.unit_name ,emp_name";
            if (ddl_approval_state.SelectedValue == "ALL")
            {
                where = " pay_attendance_muster.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.client_code='" + Session["client_code"].ToString() + "'  and pay_attendance_muster.month = '" + txttodate.Text.Substring(0, 2) + "' and pay_attendance_muster.Year = '" + txttodate.Text.Substring(3) + "' and pay_attendance_muster.tot_days_present > 0  AND pay_attendance_muster.rm_bm_approval_flag = 2 || pay_attendance_muster.rm_bm_approval_flag =3 ORDER BY  pay_unit_master.state_name , pay_unit_master.unit_name ,emp_name";
            }
            else if (ddl_approval_unit_code.SelectedValue == "ALL")
            {
                where = " pay_attendance_muster.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.client_code='" + Session["client_code"].ToString() + "'  and pay_unit_master.state_name = '" + ddl_approval_state.SelectedValue + "' and pay_attendance_muster.month = '" + txttodate.Text.Substring(0, 2) + "' and pay_attendance_muster.Year = '" + txttodate.Text.Substring(3) + "'  and pay_attendance_muster.tot_days_present > 0 AND pay_attendance_muster.rm_bm_approval_flag = 2 || pay_attendance_muster.rm_bm_approval_flag =3 ORDER BY  pay_unit_master.state_name , pay_unit_master.unit_name ,emp_name";
            }

            string getdays = "", sql = "";
            string start_date_common = get_start_date();
            if (start_date_common == "")
            {
                start_date_common = "1";
            }

            getdays = d.get_calendar_days(int.Parse(start_date_common), txttodate.Text, 1, 1);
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
            if (!getdays.Contains("DAY28"))
            {
                getdays = getdays + " 0 as 'DAY28',";
            }

            sql = "SELECT distinct  pay_unit_master.client_code, pay_unit_master.zone, pay_unit_master.txt_zone, pay_unit_master.state_name, branch_type, pay_unit_master.unit_city, pay_unit_master.unit_name, pay_unit_master.client_branch_code, emp_name, (SELECT  pay_grade_master.GRADE_DESC FROM pay_grade_master WHERE pay_grade_master.GRADE_CODE = pay_employee_master.GRADE_CODE limit 1) AS 'GRADE_DESC', pay_attendance_muster.ot_hours, " + getdays + " pay_attendance_muster.tot_days_present, pay_attendance_muster.tot_days_absent AS absent, pay_attendance_muster.tot_working_days AS 'total days', IF(pay_employee_master.LEFT_DATE IS NULL, 'CONTINUE', 'LEFT') AS 'STATUS' FROM pay_employee_master INNER JOIN pay_attendance_muster ON pay_attendance_muster.emp_code = pay_employee_master.emp_code AND pay_attendance_muster.comp_code = pay_employee_master.comp_code AND pay_attendance_muster.unit_code = pay_employee_master.unit_code INNER JOIN pay_unit_master ON pay_unit_master.COMP_CODE = pay_attendance_muster.COMP_CODE AND pay_unit_master.UNIT_CODE = pay_attendance_muster.UNIT_CODE LEFT JOIN pay_attendance_muster t2 ON t2.year = " + (int.Parse(txttodate.Text.Substring(0, 2)) == 1 ? int.Parse(txttodate.Text.Substring(3)) - 1 : int.Parse(txttodate.Text.Substring(3))) + " AND pay_attendance_muster.COMP_CODE = t2.COMP_CODE AND pay_attendance_muster.UNIT_CODE = t2.UNIT_CODE AND pay_attendance_muster.EMP_CODE = t2.EMP_CODE AND t2.month = " + (int.Parse(txttodate.Text.Substring(0, 2)) == 1 ? 12 : int.Parse(txttodate.Text.Substring(0, 2)) - 1) + " WHERE  " + where;

            DateTimeFormatInfo mfi = new DateTimeFormatInfo();
            month_name = mfi.GetMonthName(int.Parse(txttodate.Text.Substring(0, 2))).ToString();
            month_name = month_name + " " + txttodate.Text.Substring(3).ToUpper();
            string cal_days = "";

            cal_days = d.get_calendar_days(int.Parse(start_date_common), txttodate.Text, 0, 2);

            DataSet ds = new DataSet();

            MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, d.con);

            dscmd.SelectCommand.CommandTimeout = 200;

            dscmd.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {

                Response.Clear();
                Response.Buffer = true;

                Response.AddHeader("content-disposition", "attachment;filename=ATTENDANCE_COPY_" + Session["client_code"].ToString().Replace(" ", "_").Replace(",", "_").Replace(".", "_") + ".xls");

                Repeater Repeater1 = new Repeater();
                Repeater1.DataSource = ds;
                Repeater1.HeaderTemplate = new MyTemplate(ListItemType.Header, ds, start_date_common, cal_days, ddl_approval_state.SelectedValue);
                Repeater1.ItemTemplate = new MyTemplate(ListItemType.Item, ds, start_date_common, "", ddl_approval_state.SelectedValue);
                Repeater1.FooterTemplate = new MyTemplate(ListItemType.Footer, null, start_date_common, "", ddl_approval_state.SelectedValue);
                Repeater1.DataBind();

                System.IO.StringWriter stringWrite = new System.IO.StringWriter();
                System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);
                Repeater1.RenderControl(htmlWrite);

                string style = @"<style> .textmode { } </style>";
                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                Response.Write(style);
                Response.Output.Write(stringWrite.ToString());
                Response.Flush();
                Response.End();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No Matching Records Found.');", true);
            }
            d.con.Close();

        }
        catch (Exception ex) { throw ex; }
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
        static int ctr = 0;

        //i3  is use to row data
        int i, i3 = 1, state_change = 0, client_change = 0, month_days = 0, type_cl = 0, atten = 3;
        string invoice = "";
        string bill_date = "";
        double rate = 0, paid_days = 0, present_days = 0, absent_days = 0, total_days = 0, ot_hrs = 0, ot_rate = 0, ot_amount = 0, total_emp_count = 0, no_of_duties = 0;

        double rate1 = 0, paid_days1 = 0, present_days1 = 0, absent_days1 = 0, total_days1 = 0, ot_hrs1 = 0, ot_rate1 = 0, ot_amount1 = 0, sub_total1 = 0, total_emp_count1 = 0, no_of_duties1 = 0;

        //ADD MD 
        string washing1 = null, hra1 = null, s_allowance = null, allow = null, oth_allow = null, uniform1 = null, grp_insurance = null, op_cost = null, DUTY_HOURS = null, RATE = null, NO_OF_PAID_DAYS = null, BASE_AMOUNT = null, OT_HOURS = null, OT_RATE = null, OT_AMOUNT = null, TOTAL_BASE_AMT_OT_AMT = null, SERVICE_CHARGE = null, GRAND_TOTAL = null, GRAND_TOTAL1 = null, CGST = null, SGST = null, IGST = null, TOTAL_GST = null, TOTAL_CTC = null, CONVEYANCE_RATE = null, CONVEYANCE_BASE_RATE = null, YEARLY_BONUS = null, YEARLY_GRATUITY = null;
        string header = "", header1 = "", state_name = "", client = "";
        string bodystr = "", start_date_common = "", branch_type = "", state_name_ddl = "", client_name = "", days_t = "", BASIC = "", VDA = "", BASIC_VDA = "", PF = "", ESIC = "", UNIFORM = "", GROUP_INSURANCE = "", LWF = "", OPERATIONAL_COST = "", ALLOWANCE = "", SUB_TOTAL_A = "", OT_1_HR_AMOUNT = "", ESIC_ON_OT = "", SUB_TOTAL_AMOUNT_B = "", SUB_TOTAL_AB = "", RELIEVING_AMOUNT = "", SUB_TOTAL_C = "";
        public MyTemplate(ListItemType type, DataSet ds, string start_date_common, string header1, string state_name_ddl)
        {
            this.type = type;
            this.ds = ds;
            this.start_date_common = start_date_common;
            this.header1 = header1;
            this.state_name_ddl = state_name_ddl;
            ctr = 0;

        }
        public void InstantiateIn(Control container)
        {

            switch (type)
            {

                case ListItemType.Header:

                    header = "<th>1</th><th>2</th><th>3</th><th>4</th><th>5</th><th>6</th><th>7</th><th>8</th><th>9</th><th>10</th><th>11</th><th>12</th><th>13</th><th>14</th><th>15</th><th>16</th><th>17</th><th>18</th><th>19</th><th>20</th><th>21</th><th>22</th><th>23</th><th>24</th><th>25</th><th>26</th><th>27</th><th>28</th>";
                    int daysadd = 0;
                    int colspan = 41;
                    int days = int.Parse(ds.Tables[0].Rows[ctr]["total days"].ToString());
                    if (month_days > 0)
                    {
                        days = month_days;
                    }
                    if (days == 29)
                    { header = header + "<th>29</th>"; daysadd = 1; colspan = 42; }
                    else if (days == 30)
                    {
                        header = header + "<th>29</th><th>30</th>"; daysadd = 2;
                        colspan = 41;
                    }
                    else if (days == 31)
                    {
                        header = header + "<th>29</th><th>30</th><th>31</th>";
                        daysadd = 3;
                        colspan = 42;
                    }
                    if (start_date_common != "" && start_date_common != "1")
                    {
                        if (month_days == 0)
                        {
                            header = header1;
                        }
                    }
                    if (ds.Tables[0].Rows[ctr]["client_code"].ToString() == "BAGICTM")
                    {
                        colspan = colspan + 1;
                    }
                    if (type_cl == 1) { colspan = colspan - 1; }

                    lc = new LiteralControl("<table border=1><tr><th colspan=" + colspan + " bgcolor=yellow align=center>ATTENDANCE COPY FOR " + zm_employee_details.month_name.ToUpper() + "</th></tr><tr><th>SL. <br style=\"mso-data-placement:same-cell;\">NO.</th><th>STATE</th>" + (ds.Tables[0].Rows[ctr]["client_code"].ToString() == "BAGICTM" ? "<th>DISTRICT</th>" : "") + "<th>LOCATION</th><th>BRANCH<br style=\"mso-data-placement:same-cell;\"> CODE</th><th>NAME</th><th>DEG.</th><th>OT <br style=\"mso-data-placement:same-cell;\">HRS.</th>" + header + "<th>TOTAL <br style=\"mso-data-placement:same-cell;\">P/DAY</th><th>ABSENT<br style=\"mso-data-placement:same-cell;\"> DAY</th><th>TOTAL <br style=\"mso-data-placement:same-cell;\">DAYS</th>" + (type_cl == 1 ? "" : "<th>STATUS</th>") + "</tr>");
                    header = "";



                    break;
                case ListItemType.Item:

                    string color = "";
                    bodystr = "";
                    int start_first_row = 3;
                    if (ds.Tables[0].Rows[ctr]["DAY01"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY01"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY02"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY02"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY03"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY03"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY04"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY04"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY05"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY05"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY06"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY06"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY07"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY07"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY08"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY08"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY09"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY09"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY10"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY10"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY11"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY11"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY12"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY12"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY13"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY13"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY14"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY14"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY15"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY15"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY16"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY16"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY17"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY17"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY18"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY18"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY19"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY19"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY20"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY20"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY21"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY21"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY22"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY22"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY23"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY23"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY24"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY24"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY25"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY25"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY26"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY26"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY27"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY27"] + "</td>";
                    if (ds.Tables[0].Rows[ctr]["DAY28"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY28"] + "</td>";

                    days = int.Parse(ds.Tables[0].Rows[ctr]["total days"].ToString());
                    if (month_days > 0)
                    {
                        days = month_days;
                    }

                    if (days == 29)
                    {
                        if (ds.Tables[0].Rows[ctr]["DAY29"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY29"] + "</td>";
                        //bodystr = "<td>" + ds.Tables[0].Rows[ctr]["DAY29"] + "</td>"; 
                    }
                    else if (days == 30)
                    {
                        if (ds.Tables[0].Rows[ctr]["DAY29"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY29"] + "</td>";
                        if (ds.Tables[0].Rows[ctr]["DAY30"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY30"] + "</td>";

                        // bodystr = "<td>" + ds.Tables[0].Rows[ctr]["DAY29"] + "</td><td>" + ds.Tables[0].Rows[ctr]["DAY30"] + "</td>";
                    }
                    else if (days == 31)
                    {
                        if (ds.Tables[0].Rows[ctr]["DAY29"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY29"] + "</td>";
                        if (ds.Tables[0].Rows[ctr]["DAY30"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY30"] + "</td>";
                        if (ds.Tables[0].Rows[ctr]["DAY31"].ToString() == "A") { color = "red"; } else { color = "white"; } bodystr = bodystr + "<td bgcolor=" + color + ">" + ds.Tables[0].Rows[ctr]["DAY31"] + "</td>";

                        //  bodystr = "<td>" + ds.Tables[0].Rows[ctr]["DAY29"] + "</td><td>" + ds.Tables[0].Rows[ctr]["DAY30"] + "</td><td>" + ds.Tables[0].Rows[ctr]["DAY31"] + "</td>";
                    }
                    int count = bodystr.Split('A').Length - 1;
                    string present_day1 = (days == 31 ? " = SUM(COUNTIF(J" + (ctr + start_first_row) + ":AN" + (ctr + start_first_row) + ",\"P\")+COUNTIF(J" + (ctr + start_first_row) + ":AN" + (ctr + start_first_row) + ",\"PH\")+COUNTIF(J" + (ctr + start_first_row) + ":AN" + (ctr + start_first_row) + ",\"HD\")/2)" : (days == 28) ? " = SUM(COUNTIF(J" + (ctr + start_first_row) + ":AK" + (ctr + start_first_row) + ",\"P\")+COUNTIF(J" + (ctr + start_first_row) + ":AK" + (ctr + start_first_row) + ",\"PH\")+COUNTIF(H" + (ctr + start_first_row) + ":AI" + (ctr + start_first_row) + ",\"HD\")/2)" : (days == 29) ? " = SUM(COUNTIF(H" + (ctr + start_first_row) + ":AJ" + (ctr + start_first_row) + ",\"P\")+COUNTIF(J" + (ctr + start_first_row) + ":AL" + (ctr + start_first_row) + ",\"PH\")+COUNTIF(J" + (ctr + start_first_row) + ":AL" + (ctr + start_first_row) + ",\"HD\")/2)" : "=SUM(COUNTIF(J" + (ctr + start_first_row) + ":AM" + (ctr + start_first_row) + ",\"P\")+COUNTIF(J" + (ctr + start_first_row) + ":AM" + (ctr + start_first_row) + ",\"PH\")+COUNTIF(J" + (ctr + start_first_row) + ":AM" + (ctr + start_first_row) + ",\"HD\")/2)");
                    string absent_day1 = (days == 31 ? " = SUM(COUNTIF(J" + (ctr + start_first_row) + ":AN" + (ctr + start_first_row) + ",\"A\")+COUNTIF(J" + (ctr + start_first_row) + ":AN" + (ctr + start_first_row) + ",\"HD\")/2)" : (days == 28) ? " = SUM(COUNTIF(J" + (ctr + start_first_row) + ":AK" + (ctr + start_first_row) + ",\"A\")+COUNTIF(J" + (ctr + start_first_row) + ":AK" + (ctr + start_first_row) + ",\"HD\")/2)" : (days == 29) ? " = SUM(COUNTIF(J" + (ctr + start_first_row) + ":AJ" + (ctr + start_first_row) + ",\"A\")+COUNTIF(H" + (ctr + start_first_row) + ":AJ" + (ctr + start_first_row) + ",\"HD\")/2)" : "=SUM(COUNTIF(H" + (ctr + start_first_row) + ":AJ" + (ctr + start_first_row) + ",\"A\")+COUNTIF(J" + (ctr + start_first_row) + ":AM" + (ctr + start_first_row) + ",\"HD\")/2)");

                    //int absent = Convert.ToInt32 (bodystr.Contains("A"));

                    if (state_name != ds.Tables[0].Rows[ctr]["state_name"].ToString().ToUpper())
                    {
                        if (state_name != "")
                        {
                            int col_span = (int.Parse(ds.Tables[0].Rows[ctr]["total days"].ToString()) + 9);
                            if (ds.Tables[0].Rows[ctr]["client_code"].ToString() == "BAGICTM")
                            {
                                col_span = col_span + 1;
                            }
                            lc.Text = lc.Text + "<tr><b><td align=center colspan=" + col_span + ">Total</td><td colspan=1>" + present_days1 + "</td><td colspan=1>" + absent_days1 + "</td><td colspan=1>" + total_days1 + "</td></b></tr>";
                            present_days1 = 0;
                            absent_days1 = 0;
                            total_days1 = 0;
                            state_change = 1;
                        }
                        state_name = ds.Tables[0].Rows[ctr]["state_name"].ToString().ToUpper();
                    }

                    lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["state_name"].ToString().ToUpper() + "</td>" + (ds.Tables[0].Rows[ctr]["client_code"].ToString() == "BAGICTM" ? "<td>" + ds.Tables[0].Rows[ctr]["unit_city"].ToString().ToUpper() + "</td>" : "") + "<td>" + ds.Tables[0].Rows[ctr]["unit_name"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["client_branch_code"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_name"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["grade_desc"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["ot_hours"].ToString().ToUpper() + "</td>" + bodystr + "<td>" + (month_days == 0 ? ds.Tables[0].Rows[ctr]["tot_days_present"] : present_day1) + "</td><td>" + (month_days == 0 ? count.ToString() : absent_day1) + "</td><td>" + (month_days == 0 ? ds.Tables[0].Rows[ctr]["total days"].ToString() : month_days.ToString()) + "</td>" + (type_cl == 1 ? "" : "<td>" + ds.Tables[0].Rows[ctr]["STATUS"].ToString() + "</td>") + "</tr>");
                    if (month_days == 0)
                    {
                        present_days = present_days + double.Parse(ds.Tables[0].Rows[ctr]["tot_days_present"].ToString());
                        absent_days = absent_days + count;
                        total_days = total_days + double.Parse(ds.Tables[0].Rows[ctr]["total days"].ToString());

                        present_days1 = present_days1 + double.Parse(ds.Tables[0].Rows[ctr]["tot_days_present"].ToString());
                        absent_days1 = absent_days1 + count;
                        total_days1 = total_days1 + double.Parse(ds.Tables[0].Rows[ctr]["total days"].ToString());


                        if (ds.Tables[0].Rows.Count == ctr + 1)
                        {
                            int col_span = (int.Parse(ds.Tables[0].Rows[ctr]["total days"].ToString()) + 7);
                            if (ds.Tables[0].Rows[ctr]["client_code"].ToString() == "BAGICTM")
                            {
                                col_span = col_span + 1;
                            }
                            lc.Text = lc.Text + "<tr><b><td align=center colspan=" + col_span + ">Total</td><td colspan=1>" + present_days1 + "</td><td colspan=1>" + absent_days1 + "</td><td colspan=1>" + total_days1 + "</td></b></tr>";
                            present_days1 = 0;
                            absent_days1 = 0;
                            total_days1 = 0;
                            if (state_name_ddl.Equals("ALL"))
                            {
                                lc.Text = lc.Text + "<tr><b><td align=center colspan=" + col_span + ">Grand Total</td><td colspan=1>" + present_days + "</td><td colspan=1>" + absent_days + "</td><td colspan=1>" + total_days + "</td></b></tr>";
                            }
                        }
                        bodystr = "";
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

    public void clear()
    {
        gv_approve_attendace.DataSource = null;
        gv_approve_attendace.DataBind();
        gv_attendance_panel.Visible = false;
        btn_attend_approve.Visible = false;
        btn_reject_gv.Visible = false;
        btn_client_attend.Visible = false;

    }
    protected string get_start_date()
    {
        return d1.getsinglestring("SELECT IFNULL((SELECT start_date_common FROM pay_billing_master_history INNER JOIN pay_unit_master ON pay_billing_master_history.billing_unit_code = pay_unit_master.unit_code AND pay_billing_master_history.comp_code = pay_unit_master.comp_code WHERE pay_billing_master_history.billing_client_code = '" + Session["client_code"].ToString() + "' AND month = '" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "' and  pay_billing_master_history.comp_code = '" + Session["COMP_CODE"].ToString() + "' limit 1),(SELECT start_date_common FROM pay_billing_master INNER JOIN pay_unit_master ON pay_billing_master.billing_unit_code = pay_unit_master.unit_code AND pay_billing_master.comp_code = pay_unit_master.comp_code WHERE pay_billing_master.billing_client_code = '" + Session["client_code"].ToString() + "' AND pay_billing_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' limit 1))");
    }
    protected void show_attedance_link()
    {
        d2.con.Open();
        try
        {
            //hidtab.Value = "1";
            ViewState["approve_by_bm"] = 0;
            ViewState["approve_by_zm"] = 0;
            ViewState["rejected_by_zm"] = 0;
            ViewState["atte_not_approve_bm"] = 0;

            //string where = "";
            //if (ddl_rm_summary.SelectedValue != "ALL")
            //{
            //    where = "and rm_code='" + ddl_rm_summary.SelectedValue + "'";
            //}


            //atteandance appove by BM
            System.Data.DataTable dt_item = new System.Data.DataTable();

            gv_branch_approve_by_bm.DataSource = null;
            gv_branch_approve_by_bm.DataBind();

            MySqlDataAdapter cmd_item = null;

            cmd_item = new MySqlDataAdapter("SELECT distinct pay_attendance_muster.emp_code,emp_name,rm_bm_approval_status FROM pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.UNIT_CODE=pay_employee_master.UNIT_CODE  and pay_attendance_muster.EMP_CODE=pay_employee_master.EMP_CODE INNER JOIN pay_unit_master ON pay_attendance_muster.COMP_CODE = pay_unit_master.COMP_CODE AND pay_attendance_muster.UNIT_CODE = pay_unit_master.UNIT_CODE where pay_attendance_muster.comp_code = '" + Session["comp_code"].ToString() + "' and  txt_zone ='" + Session["ZONE_NAME"] + "' and pay_attendance_muster.month='" + txttodate.Text.Substring(0, 2) + "' and pay_attendance_muster.year='" + txttodate.Text.Substring(3) + "'  AND rm_bm_approval_flag = '2' and rm_bm_approval_status='Approve By BM'", d2.con);

            link_send = "0";
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ViewState["approve_by_bm"] = dt_item.Rows.Count.ToString();
                approve_by_bm = ViewState["approve_by_bm"].ToString();

                gv_branch_approve_by_bm.DataSource = dt_item;
                gv_branch_approve_by_bm.DataBind();

            }
            dt_item.Dispose();



            //Attedance Appove by ZM
            System.Data.DataTable dt_item1 = new System.Data.DataTable();

            gv_branch_approve_by_zm.DataSource = null;
            gv_branch_approve_by_zm.DataBind();

            MySqlDataAdapter cmd_item1 = null;

            cmd_item1 = new MySqlDataAdapter("SELECT distinct pay_attendance_muster.emp_code,emp_name,rm_bm_approval_status FROM pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.UNIT_CODE=pay_employee_master.UNIT_CODE  and pay_attendance_muster.EMP_CODE=pay_employee_master.EMP_CODE INNER JOIN pay_unit_master ON pay_attendance_muster.COMP_CODE = pay_unit_master.COMP_CODE AND pay_attendance_muster.UNIT_CODE = pay_unit_master.UNIT_CODE where pay_attendance_muster.comp_code = '" + Session["comp_code"].ToString() + "' and  txt_zone ='" + Session["ZONE_NAME"] + "' and pay_attendance_muster.month='" + txttodate.Text.Substring(0, 2) + "' and pay_attendance_muster.year='" + txttodate.Text.Substring(3) + "'  AND rm_bm_approval_flag = '3' and rm_bm_approval_status='Approve By ZM'", d2.con);



            emp_details_uploaded = "0";
            cmd_item1.Fill(dt_item1);
            if (dt_item1.Rows.Count > 0)
            {
                ViewState["approve_by_zm"] = dt_item1.Rows.Count.ToString();
                approve_by_bm = ViewState["approve_by_zm"].ToString();

                gv_branch_approve_by_zm.DataSource = dt_item1;
                gv_branch_approve_by_zm.DataBind();

            }
            dt_item1.Dispose();


            // Atteandance rejected by ZM

            System.Data.DataTable dt_item2 = new System.Data.DataTable();

            gv_branch_reject_by_zm.DataSource = null;
            gv_branch_reject_by_zm.DataBind();

            MySqlDataAdapter cmd_item2 = null;

            cmd_item2 = new MySqlDataAdapter("SELECT distinct pay_attendance_muster.emp_code,emp_name,rm_bm_approval_status FROM pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.UNIT_CODE=pay_employee_master.UNIT_CODE  and pay_attendance_muster.EMP_CODE=pay_employee_master.EMP_CODE INNER JOIN pay_unit_master ON pay_attendance_muster.COMP_CODE = pay_unit_master.COMP_CODE AND pay_attendance_muster.UNIT_CODE = pay_unit_master.UNIT_CODE where pay_attendance_muster.comp_code = '" + Session["comp_code"].ToString() + "' and  txt_zone ='" + Session["ZONE_NAME"] + "' and pay_attendance_muster.month='" + txttodate.Text.Substring(0, 2) + "' and pay_attendance_muster.year='" + txttodate.Text.Substring(3) + "'  AND rm_bm_approval_flag = '1' and rm_bm_approval_status='Rejected By ZM'", d2.con);

            offer_letter_send = "0";
            cmd_item2.Fill(dt_item2);
            if (dt_item2.Rows.Count > 0)
            {
                ViewState["rejected_by_zm"] = dt_item2.Rows.Count.ToString();
                rejected_by_zm = ViewState["rejected_by_zm"].ToString();

                gv_branch_reject_by_zm.DataSource = dt_item2;
                gv_branch_reject_by_zm.DataBind();

            }
            dt_item2.Dispose();


            // attedance Not Approve By BM

            System.Data.DataTable dt_item3 = new System.Data.DataTable();

            gv_branch_not_approve_by_bm.DataSource = null;
            gv_branch_not_approve_by_bm.DataBind();

            MySqlDataAdapter cmd_item3 = null;

            cmd_item3 = new MySqlDataAdapter("SELECT distinct pay_attendance_muster.emp_code,emp_name,rm_bm_approval_status FROM pay_attendance_muster inner join pay_employee_master on pay_attendance_muster.UNIT_CODE=pay_employee_master.UNIT_CODE  and pay_attendance_muster.EMP_CODE=pay_employee_master.EMP_CODE INNER JOIN pay_unit_master ON pay_attendance_muster.COMP_CODE = pay_unit_master.COMP_CODE AND pay_attendance_muster.UNIT_CODE = pay_unit_master.UNIT_CODE where pay_attendance_muster.comp_code = '" + Session["comp_code"].ToString() + "' and  txt_zone ='" + Session["ZONE_NAME"] + "' and pay_attendance_muster.month='" + txttodate.Text.Substring(0, 2) + "' and pay_attendance_muster.year='" + txttodate.Text.Substring(3) + "'  AND rm_bm_approval_flag = '1'", d2.con);

            offer_letter_send = "0";
            cmd_item3.Fill(dt_item3);
            if (dt_item3.Rows.Count > 0)
            {
                ViewState["atte_not_approve_bm"] = dt_item3.Rows.Count.ToString();
                atte_not_approve_bm = ViewState["atte_not_approve_bm"].ToString();

                gv_branch_not_approve_by_bm.DataSource = dt_item3;
                gv_branch_not_approve_by_bm.DataBind();

            }
            dt_item3.Dispose();

            //ViewState["approve_by_bm"] = 0;
            //ViewState["approve_by_zm"] = 0;
            //ViewState["rejected_by_zm"] = 0;
            //ViewState["atte_not_approve_bm"] = 0;




        }
        catch (Exception ex) { throw ex; }
        finally { }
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
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    //e.Row.Attributes["onmouseover"] = "this.style.cursor='pointer';this.style.textDecoration='underline';";
        //    //e.Row.Attributes["onmouseout"] = "this.style.textDecoration='none';";
        //    //e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gridService, "Select$" + e.Row.RowIndex);
        //}
    }
    protected void lnk_edit_Command(object sender, CommandEventArgs e)
    {
        string id = e.CommandArgument.ToString();
        string targetURL = d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id + "&C=ZM";
        //System.Diagnostics.Process.Start(targetURL);
        Response.Write("<script>window.open('" + targetURL + "');</script>");
    }
    protected void ddl_give_approval_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "2";
        date_picker.Visible = false;
        state_name.Visible = false;
        branch_name.Visible = false;
        Notification_panel.Visible = false;
        btn_attend_show.Visible = false;
        gv_attendance_panel.Visible = false;
        if (ddl_give_approval.SelectedValue == "attendance")
        {
            gv_attendance_panel.Visible = false;
            date_picker.Visible = true;
            state_name.Visible = true;
            branch_name.Visible = true;
            btn_attend_show.Visible = true;
            ddl_approval_state.SelectedValue = "Select";
        }
        else if (ddl_give_approval.SelectedValue == "offer_letter")
        {
            Panel1.Visible = false;
            btn_client_attend.Visible = false;
            btn_attend_show.Visible = true;
            gv_attendance_panel.Visible = true;
        }
    }
	protected void lnk_Delete_Command(object sender, CommandEventArgs e)
    {
        d.operation("delete from pay_rm_emp_details where id=" + e.CommandArgument.ToString());
        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Employee Record Deleted Sucessfully');", true);
        getGrideview();
    }
 protected void lnkView_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
        Session["Emp_code"] = grdrow.Cells[11].Text;
        Session["Conuter"] = "1";

        ModalPopupExtender1.Show();
    }
    protected void Button4_Click(object sender, EventArgs e)
    {
        // load_gridview();
    }
    protected void Button4_Click1(object sender, EventArgs e)
    {
        Session["Emp_code"] = "";
        Session["Conuter"] = "";
        //getGrideview();
    }
}