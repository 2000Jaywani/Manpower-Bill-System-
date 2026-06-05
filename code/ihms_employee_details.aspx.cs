using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Web;
using System.IO;
using System.Net.Mail;
using System.Configuration;
using System.Data.OleDb;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Security.Cryptography;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

public partial class ihms_employee_details : System.Web.UI.Page
{
    DAL d = new DAL();
    DAL d1 = new DAL();
    ReportDocument crystalReport = new ReportDocument();
    RM_Email_Format rm_email = new RM_Email_Format();
    public string link_send = "0", movte_emp_master = "0", offer_letter_send = "0", offer_letter_pending = "0", not_movte_emp = "0", remaining = "0", total_Joining = "0";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["COMP_CODE"] == null || Session["COMP_CODE"].ToString() == "")
        {
            Response.Redirect("Login_Page.aspx");
        }
        if (!IsPostBack)
        {
            ViewState["link_send"] = 0;
            ViewState["movte_emp_master"] = 0;
            ViewState["offer_letter_send"] = 0;
            ViewState["offer_letter_pending"] = 0;
            ViewState["not_movte_emp"] = 0;

            ViewState["remaining"] = 0;
            ViewState["total_Joining"] = 0;

            Session["client_code"] = "BJH";


            link_send = ViewState["link_send"].ToString();
            movte_emp_master = ViewState["movte_emp_master"].ToString();
            offer_letter_send = ViewState["offer_letter_send"].ToString();
            offer_letter_pending = ViewState["offer_letter_pending"].ToString();
            not_movte_emp = ViewState["not_movte_emp"].ToString();
            remaining = ViewState["remaining"].ToString();
            total_Joining = ViewState["total_Joining"].ToString();



            panel_link.Visible = false;
            client_list();  // client select 08-04-2021
            header.Visible = false;
            // gridview_approve_reject();
        }
    }

    protected void btnclose_Click(object sender, EventArgs e)
    {
        Response.Redirect("Home.aspx");
    }

    protected void btn_export_Click(object sender, EventArgs e)
    {

        //Excel();
        string FilePath1 = Path.GetFileName(FileUpload1.PostedFile.FileName);
        string Extension1 = Path.GetExtension(FileUpload1.PostedFile.FileName);
        if (FileUpload1.HasFile)
        {

            //if (File.Exists(+'@'+FilePath1))
            if (Extension1 == ".xls" || Extension1 == ".xlsx")
            {
                if (Extension1 == ".xls")
                {
                    Import_To_Grid(FilePath1, ".xls", "Yes");
                }
                else
                {
                    Import_To_Grid(FilePath1, Extension1, "Yes");
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Upload Excel file !!!');", true);
            }
        }

    }

    public void Import_To_Grid(string FilePath, string Extension, string isHDR)
    {

        string rmEmployeeExcelFolder = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/RM_Employee_Excel/"));
        if (!Directory.Exists(rmEmployeeExcelFolder))
        {

            Directory.CreateDirectory(rmEmployeeExcelFolder);
        }

        try
        {
            string conStr = "";
            rmEmployeeExcelFolder = rmEmployeeExcelFolder + FilePath;

            FileUpload1.SaveAs(rmEmployeeExcelFolder);
            switch (Extension)
            {
                case ".xls": //Excel 97-03
                    conStr = ConfigurationManager.ConnectionStrings["Excel03ConString"].ConnectionString;
                    break;
                case ".xlsx": //Excel 07
                    conStr = ConfigurationManager.ConnectionStrings["Excel07ConString"].ConnectionString;
                    break;
            }

            conStr = String.Format(conStr, rmEmployeeExcelFolder, isHDR);

            OleDbConnection connExcel = new OleDbConnection(conStr);
            OleDbCommand cmdExcel = new OleDbCommand();
            OleDbDataAdapter oda = new OleDbDataAdapter();
            System.Data.DataTable dt = new System.Data.DataTable();

            cmdExcel.Connection = connExcel;

            //Get the name of First Sheet
            connExcel.Open();

            System.Data.DataTable dtExcelSchema;
            dtExcelSchema =
                connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
            string SheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
            connExcel.Close();

            //Read Data from First Sheet
            connExcel.Open();
            cmdExcel.CommandText = "SELECT * From [" + SheetName + "]";
            oda.SelectCommand = cmdExcel;
            oda.Fill(dt);
            connExcel.Close();


            foreach (DataRow r in dt.Rows)
            {
                if (r[0].ToString() != "")
                {
                    //string empCode = Id_As_Per_DOB();
                    d.operation("insert into pay_rm_emp_details (comp_code,client_code,emp_name,mob_no2,email_id,last_updated) values ('" + Session["COMP_CODE"].ToString() + "','" + Session["CLIENT_CODE"].ToString() + "','" + r[0].ToString() + "','" + r[1].ToString() + "','" + r[2].ToString() + "',now())");
                    //SendHtmlFormattedEmail(empCode, r[0].ToString(), r[2].ToString(), "", "","");
                }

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

    public void Excel()
    {
        //check if file exists
        if (FileUpload1.HasFile)
        {
            string filePath = string.Empty;

            string path = Server.MapPath("~/RahulExcel/");
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            //get file path
            filePath = path + Path.GetFileName(FileUpload1.FileName);
            //get file extenstion
            string extension = Path.GetExtension(FileUpload1.FileName);
            //save file on "Uploads" folder of project
            FileUpload1.SaveAs(filePath);

            string conString = string.Empty;
            //check file extension
            switch (extension)
            {
                case ".xls": //Excel 97-03.
                    conString = ConfigurationManager.ConnectionStrings["Excel031ConString"].ConnectionString;
                    break;
                case ".xlsx": //Excel 07 and above.
                    conString = ConfigurationManager.ConnectionStrings["Excel070ConString"].ConnectionString;
                    break;
            }

            //create datatable object
            DataTable dt = new DataTable();
            conString = string.Format(conString, filePath);

            //Use OldDb to read excel
            using (OleDbConnection connExcel = new OleDbConnection(conString))
            {
                using (OleDbCommand cmdExcel = new OleDbCommand())
                {
                    using (OleDbDataAdapter odaExcel = new OleDbDataAdapter())
                    {
                        cmdExcel.Connection = connExcel;

                        //Get the name of First Sheet.
                        connExcel.Open();
                        DataTable dtExcelSchema;
                        dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                        string sheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
                        connExcel.Close();

                        //Read Data from First Sheet.
                        connExcel.Open();
                        cmdExcel.CommandText = "SELECT * From [" + sheetName + "]";
                        odaExcel.SelectCommand = cmdExcel;
                        odaExcel.Fill(dt);
                        connExcel.Close();
                    }
                }
            }

            //bind datatable with GridView
            //GridView1.DataSource = dt;
            //GridView1.DataBind();

        }
        else
        {
            //You did not specify a file to upload
        }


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

    public void SendHtmlFormattedEmail(string id, string empName, string empEmailId, string empDesignation, string link_expire_date, string rejectedreason)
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
            //code for sending reject reason in mail
            string reject_reason_body = "";
            if (rejectedreason != "")
            {
                reject_reason_body = "<h2 style = \"font-family:Arial;font-size:9pt; text-align:left;\">Your Application is Rejected because : <b>{rejectedreason}.</b><p> Please Update using the below link. </h2>";
            }
            else { reject_reason_body = ""; }
            //end

            string body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"> <html xmlns=\"http://www.w3.org/1999/xhtml\"> <body> <h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\">Hello <b>{empName}</b>,<br /><br />" + reject_reason_body + " <h2 style = \"font-family:Arial;font-size:9pt; text-align:left;\">Request you to complete your joining formalities by using the below link. </h2><h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">{accept_url}   <h2 />   <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">We would like to have your response with in 7 (Seven) working Days.</h2> <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">Please feel free to contact us in case of any query/clarification.</h2 > <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >We are looking forward to have you in our team.</h2> <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >~Best regards,Ms. Deepali Kakade<br /> +91 7276246202<br /> <b>Email ID:</b> supportdesk@ihmsindia.com<br /> <b>Immediate Reporting :</b> Ms. Rakshanda<br /> <b>Email ID :</b> account1@ihmsindia.com<br />   </body> </html>";

            body = body.Replace("{accept_url}", d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id);//Change aspx file name here
            body = body.Replace("{empName}", empName); // Employee Name here
            body = body.Replace("{rejectedreason}", rejectedreason);

            using (MailMessage mailMessage = new MailMessage())
            {
                mailMessage.From = new MailAddress(from_emailid);//from email id
                //mailMessage.From = new MailAddress("adminservices.pune@ihms.co.in");//from email id
                mailMessage.Subject = "IH&MS - Application rejected by IH&MS";
                mailMessage.Body = body;
                mailMessage.IsBodyHtml = true;
                //mailMessage.To.Add(new MailAddress("vinod@celtsoft.com"));//Change To email id here
                mailMessage.To.Add(new MailAddress(empEmailId));//Change To email id here
                SmtpClient smtp = new SmtpClient("smtp.gmail.com");
                //smtp.Host = ConfigurationManager.AppSettings["Host"];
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
    //chaitali code for gridview approve rejection 1-04-2021

    // gv selection changes komal 06-04-2021 komal

    protected void gridview_approve_reject()
    {
        hidtab.Value = "0";
        try
        {

            process_gv.DataSource = null;
            process_gv.DataBind();

            System.Data.DataTable dt = new System.Data.DataTable();

            d1.con.Open();
            MySqlCommand cmd = null;

            if (ddl_kyc_type.SelectedValue != "Select")
            {
                string where = "";

                if (ddl_kyc_type.SelectedValue != "ALL")
                {
                    where = " and send_email_flag ='" + ddl_kyc_type.SelectedValue + "' ";
                }


                cmd = new MySqlCommand("SELECT  pay_rm_emp_details.id, pay_rm_emp_details.cluster_code, pay_rm_emp_details.working_hrs, pay_rm_emp_details.level, pay_rm_emp_details.designation, pay_rm_details.emp_code, pay_rm_emp_details.client_code, pay_client_master.client_name, pay_rm_emp_details.state_name, pay_rm_emp_details.unit_code, pay_unit_master.unit_name, CASE WHEN pay_rm_emp_details.designation = 'JSO' THEN 'Junior Sales Officer' WHEN pay_rm_emp_details.designation = 'SO' THEN 'Sales Officer' WHEN pay_rm_emp_details.designation = 'HA' THEN 'Health Associate' END AS 'designation1',CONCAT(COALESCE(pay_rm_emp_details.`emp_name`,''),' ',COALESCE(`middle_name`,''),' ',COALESCE(`last_name`,'')) as 'emp_name', father_name, relation, date_of_birth, IF(pay_rm_emp_details.gender = 'F', 'Female', 'Male') AS gender, pay_rm_emp_details.email_id, present_address, pay_rm_emp_details.city, pin_code, mob_no1, DATE_FORMAT(pay_rm_emp_details.joining_date, '%d/%m/%Y') AS 'joining_date', adhar_no, pay_rm_emp_details.pan_number, nationality, pay_rm_emp_details.bank_holder_name, bank_name, bank_ac_no, IFSC_code, original_photo, original_adhar_card, EMP_ADHAR_PAN, bank_passbook, EMP_ADHAR_PAN, other1, other2, other3, other4, admin_upload AS 'admin_upload_pan', rejected_reason, send_email_flag, pay_rm_emp_details.rm_code, zonal_code, pay_rm_details.rm_name, pay_cluster_details.cluster_name, (pay_employee_master.emp_name) AS 'so_name',last_updated, CASE WHEN send_email_flag = '0' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '1' THEN 'In Bucket of Employee' WHEN send_email_flag = '2' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '3' THEN 'In Bucket of Licesing Team' WHEN send_email_flag = '4' THEN 'In Bucket of Employee' WHEN send_email_flag = '5' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '6' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '7' THEN 'In Bucket of ZM' WHEN send_email_flag = '8' THEN 'In Bucket of BM' WHEN send_email_flag = '9' THEN 'In Bucket of Employee' WHEN send_email_flag = '10' THEN 'In Bucket of Employee' WHEN send_email_flag = '11' THEN 'Employee Joined' WHEN send_email_flag = '12' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '13' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '14' THEN 'In Bucket of Employee' WHEN send_email_flag = '15' THEN 'In Bucket of ZM' WHEN send_email_flag = '16' THEN 'In Bucket of IHMS Admin' END AS 'In_Bucket'  FROM pay_rm_emp_details INNER JOIN pay_unit_master ON pay_rm_emp_details.comp_code = pay_unit_master.comp_code AND pay_rm_emp_details.unit_code = pay_unit_master.unit_code AND pay_rm_emp_details.client_code = pay_unit_master.client_code INNER JOIN pay_client_master ON pay_rm_emp_details.comp_code = pay_client_master.comp_code AND pay_rm_emp_details.client_code = pay_client_master.client_code LEFT OUTER JOIN pay_rm_details ON pay_rm_details.emp_code = pay_rm_emp_details.rm_code LEFT OUTER JOIN pay_cluster_details ON pay_rm_emp_details.cluster_code = pay_cluster_details.cluster_code LEFT JOIN pay_employee_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_rm_emp_details.client_code = pay_unit_master.client_code AND pay_employee_master.emp_code = pay_rm_emp_details.so_jso_code AND send_link_by = 'SO' where pay_rm_emp_details.comp_code = '" + Session["comp_code"].ToString() + "' " + where + "  order by last_updated desc", d.con);

                MySqlDataAdapter dt_item = new MySqlDataAdapter(cmd);
                dt_item.SelectCommand.CommandTimeout = 200;
                dt_item.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    process_gv.DataSource = dt;
                    process_gv.DataBind();
                }

                d1.con.Close();


            }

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

    protected void process_gv_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        try
        {
            ((LinkButton)e.Row.Cells[36].FindControl("lnk_apt_letter")).Visible = false;
            ((LinkButton)e.Row.Cells[36].FindControl("lnk_movte_emp")).Visible = false;
            ((LinkButton)e.Row.Cells[34].FindControl("lnk_approve")).Visible = false;
            ((LinkButton)e.Row.Cells[35].FindControl("lnk_reject")).Visible = false;
            ((LinkButton)e.Row.Cells[36].FindControl("lnk_appointment")).Visible = false;
            ((LinkButton)e.Row.Cells[45].FindControl("lnk_delete")).Visible = false;
        }
        catch { }


        if (e.Row.Cells[37].Text == "2")
        {
            try
            {
                ((LinkButton)e.Row.Cells[38].FindControl("lnk_approve")).Visible = true;
                ((LinkButton)e.Row.Cells[38].FindControl("lnk_reject")).Visible = true;
            }
            catch { }
        }
        else if (e.Row.Cells[37].Text == "5")
        {
            try
            {
                ((LinkButton)e.Row.Cells[41].FindControl("lnk_appointment")).Visible = true;
                ((LinkButton)e.Row.Cells[41].FindControl("lnk_apt_letter")).Visible = true;
            }
            catch { }
        }
        else if (e.Row.Cells[37].Text == "8")
        {

            ((LinkButton)e.Row.Cells[38].FindControl("lnk_approve")).Visible = true;
        }
        else if (e.Row.Cells[37].Text == "12")
        {
            ((LinkButton)e.Row.Cells[41].FindControl("lnk_movte_emp")).Visible = true;
        }
        else if (e.Row.Cells[37].Text == "16")
        {

            ((LinkButton)e.Row.Cells[38].FindControl("lnk_approve")).Visible = true;
        }
        else if (e.Row.Cells[37].Text == "1")
        {

            ((LinkButton)e.Row.Cells[45].FindControl("lnk_delete")).Visible = true;
        }
        else if (e.Row.Cells[37].Text == "0")
        {

            ((LinkButton)e.Row.Cells[45].FindControl("lnk_delete")).Visible = true;
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //RM_Email_Format rm_email = new RM_Email_Format();
            e.Row.Cells[37].Text = rm_email.status_text(e.Row.Cells[37].Text);
        }

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataRowView dr = (DataRowView)e.Row.DataItem;

            // approve btn visibility 05-04-2021 komal

            //LinkButton lb3 = e.Row.FindControl("lnk_movte_emp") as LinkButton;
            //lb3.Visible = false;

            //if (dr["send_email_flag"].ToString() != "Emp Data Updated")
            //{
            //    LinkButton lb1 = e.Row.FindControl("lnk_approve") as LinkButton;
            //    lb1.Visible = false;

            //    LinkButton lb2 = e.Row.FindControl("lnk_reject") as LinkButton;
            //    lb2.Visible = false;
            //}

            //if (dr["send_email_flag"].ToString() == "Joining Letter Send")
            //{

            //    lb3.Visible = true;
            //}


            string imageUrl, imageUrl2, imageUrl3, imageUrl4, imageUrl5, imageUrl6 = "";

            LinkButton ori_photo = e.Row.FindControl("link_original_photo_uploaded") as LinkButton;
            ori_photo.Visible = false;

            if (dr["original_photo"].ToString() != "")
            {
                imageUrl = "~/EMP_Images/" + dr["original_photo"];
                (e.Row.FindControl("original_photo") as Image).ImageUrl = imageUrl;

                //var result = dr["original_photo"].ToString().Substring(dr["original_photo"].ToString().Length - 4);
                if (dr["original_photo"].ToString().ToUpper().Contains(".PDF"))
                {
                    ori_photo.Visible = true;
                    imageUrl = "~/Images/pdf_format.jpg";
                    (e.Row.FindControl("original_photo") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                }

            }

            LinkButton ori_adhar_photo = e.Row.FindControl("link_adhar_card") as LinkButton;
            ori_adhar_photo.Visible = false;

            if (dr["original_adhar_card"].ToString() != "")
            {


                imageUrl2 = "~/EMP_Images/" + dr["original_adhar_card"];
                (e.Row.FindControl("original_adhar_card") as Image).ImageUrl = imageUrl2;

                // var result = dr["original_adhar_card"].ToString().Substring(dr["original_adhar_card"].ToString().Length - 4);
                if (dr["original_adhar_card"].ToString().ToUpper().Contains(".PDF"))
                {
                    ori_adhar_photo.Visible = true;
                    imageUrl = "~/Images/pdf_format.jpg";
                    (e.Row.FindControl("original_adhar_card") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                }


            }

            LinkButton bank_passbook1 = e.Row.FindControl("bank_passbook1") as LinkButton;
            bank_passbook1.Visible = false;


            if (dr["bank_passbook"].ToString() != "")
            {

                imageUrl3 = "~/EMP_Images/" + dr["bank_passbook"];
                (e.Row.FindControl("bank_passbook") as Image).ImageUrl = imageUrl3;
                //var result = dr["bank_passbook"].ToString().Substring(dr["bank_passbook"].ToString().Length - 4);
                if (dr["bank_passbook"].ToString().ToUpper().Contains(".PDF"))
                {
                    bank_passbook1.Visible = true;
                    imageUrl = "~/Images/pdf_format.jpg";
                    (e.Row.FindControl("bank_passbook") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                }
            }

            LinkButton pan_no = e.Row.FindControl("pan_card") as LinkButton;
            pan_no.Visible = false;


            if (dr["EMP_ADHAR_PAN"].ToString() != "")
            {

                imageUrl5 = "~/EMP_Images/" + dr["EMP_ADHAR_PAN"];
                (e.Row.FindControl("EMP_ADHAR_PAN") as Image).ImageUrl = imageUrl5;

                //var result = dr["EMP_ADHAR_PAN"].ToString().Substring(dr["EMP_ADHAR_PAN"].ToString().Length - 4);
                if (dr["EMP_ADHAR_PAN"].ToString().ToUpper().Contains(".PDF"))
                {
                    pan_no.Visible = true;
                    imageUrl = "~/Images/pdf_format.jpg";
                    (e.Row.FindControl("EMP_ADHAR_PAN") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                }

            }


            if (dr["other1"].ToString() != "")
            {

                imageUrl5 = "~/EMP_Images/" + dr["other1"];
                (e.Row.FindControl("other1") as Image).ImageUrl = imageUrl5;

                //var result = dr["EMP_ADHAR_PAN"].ToString().Substring(dr["EMP_ADHAR_PAN"].ToString().Length - 4);
                if (dr["other1"].ToString().ToUpper().Contains(".PDF"))
                {
                    pan_no.Visible = true;
                    imageUrl = "~/Images/pdf_format.jpg";
                    (e.Row.FindControl("other1") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                }

            }

            LinkButton other_1 = e.Row.FindControl("emp_other1") as LinkButton;
            other_1.Visible = false;


            if (dr["other2"].ToString() != "")
            {

                imageUrl5 = "~/EMP_Images/" + dr["other2"];
                (e.Row.FindControl("other2") as Image).ImageUrl = imageUrl5;

                //var result = dr["EMP_ADHAR_PAN"].ToString().Substring(dr["EMP_ADHAR_PAN"].ToString().Length - 4);
                if (dr["other2"].ToString().ToUpper().Contains(".PDF"))
                {
                    pan_no.Visible = true;
                    imageUrl = "~/Images/pdf_format.jpg";
                    (e.Row.FindControl("other2") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                }

            }
            LinkButton other_2 = e.Row.FindControl("emp_other2") as LinkButton;
            other_2.Visible = false;

            if (dr["other3"].ToString() != "")
            {

                imageUrl5 = "~/EMP_Images/" + dr["other3"];
                (e.Row.FindControl("other3") as Image).ImageUrl = imageUrl5;

                //var result = dr["EMP_ADHAR_PAN"].ToString().Substring(dr["EMP_ADHAR_PAN"].ToString().Length - 4);
                if (dr["other3"].ToString().ToUpper().Contains(".PDF"))
                {
                    pan_no.Visible = true;
                    imageUrl = "~/Images/pdf_format.jpg";
                    (e.Row.FindControl("other3") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                }

            }
            LinkButton other_3 = e.Row.FindControl("emp_other3") as LinkButton;
            other_3.Visible = false;

            if (dr["other4"].ToString() != "")
            {

                imageUrl5 = "~/EMP_Images/" + dr["other4"];
                (e.Row.FindControl("other4") as Image).ImageUrl = imageUrl5;

                //var result = dr["EMP_ADHAR_PAN"].ToString().Substring(dr["EMP_ADHAR_PAN"].ToString().Length - 4);
                if (dr["other4"].ToString().ToUpper().Contains(".PDF"))
                {
                    pan_no.Visible = true;
                    imageUrl = "~/Images/pdf_format.jpg";
                    (e.Row.FindControl("other4") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                }

            }
            LinkButton other_4 = e.Row.FindControl("emp_other4") as LinkButton;
            other_4.Visible = false;

            if (dr["admin_upload_pan"].ToString() != "")
            {

                imageUrl5 = "~/EMP_Images/" + dr["admin_upload_pan"];
                (e.Row.FindControl("admin_upload_pan") as Image).ImageUrl = imageUrl5;

                //var result = dr["EMP_ADHAR_PAN"].ToString().Substring(dr["EMP_ADHAR_PAN"].ToString().Length - 4);
                if (dr["admin_upload_pan"].ToString().ToUpper().Contains(".PDF"))
                {
                    pan_no.Visible = true;
                    imageUrl = "~/Images/pdf_format.jpg";
                    (e.Row.FindControl("admin_upload_pan") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                }

            }
            LinkButton admin_upload_pan = e.Row.FindControl("dwn_admin_uploaded_pan") as LinkButton;
            admin_upload_pan.Visible = false;



        }

        e.Row.Cells[43].Visible = false;
        e.Row.Cells[42].Visible = false;
        e.Row.Cells[44].Visible = false;
        e.Row.Cells[45].Visible = false;
        e.Row.Cells[46].Visible = false;
        e.Row.Cells[47].Visible = false;
    }
    //protected void process_gv_PreRender(object sender, EventArgs e)
    //{
    //    try
    //    {
    //      //  process_gv.UseAccessibleHeader = false;
    //        process_gv.HeaderRow.TableSection = TableRowSection.TableHeader;
    //    }
    //    catch { }
    //}

    // approve and insert record 06-04-2021 komal
    protected void lnk_approve_Command(object sender, CommandEventArgs e)
    {
        int result = 0;
        string emp_code = e.CommandArgument.ToString();
        string check_file = d.getsinglestring("select admin_upload from pay_rm_emp_details where comp_code='" + Session["comp_code"].ToString() + "' and id='" + emp_code + "'");
        if (check_file != "")
        {
            result = d.operation("update pay_rm_emp_details set send_email_flag ='3', last_updated=now(),IHMS_Approved_datetime=now() where id='" + emp_code + "'");
            if (result > 0)
            {
                gridview_approve_reject();

                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Employee Approve Successfully !!');", true);
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Upload Pan Card ScreenShot first');", true);
            gridview_approve_reject();
            return;
        }
    }
    // end komal 06-04-2021 

    public static string GetSha256FromString(string strData)
    {
        var message = Encoding.ASCII.GetBytes(strData);
        SHA256Managed hashString = new SHA256Managed();
        string hex = "";

        var hashValue = hashString.ComputeHash(message);
        foreach (byte x in hashValue)
        {
            hex += String.Format("{0:x2}", x);
        }
        return hex;
    }

    protected void lnk_reject_Command(object sender, CommandEventArgs e)
    {
        int result = 0;
        string emp_name = "";
        string email_id = "";
        string emp_code = e.CommandArgument.ToString();

        GridViewRow row = (GridViewRow)(((LinkButton)sender)).NamingContainer;
        string rejectedreason = (row.FindControl("rejected_reason") as System.Web.UI.WebControls.TextBox).Text;


        if (rejectedreason != "")
        {
            //result = d.operation("update pay_rm_emp_details set send_email_flag ='1', last_updated=now(), rejected_reason='" + rejectedreason + "',rejected_by = 'Rejected By IHMS' where id=" + emp_code);
            emp_name = d.getsinglestring("SELECT emp_name FROM pay_rm_emp_details where id='" + emp_code + "'");
            email_id = d.getsinglestring("SELECT email_id FROM pay_rm_emp_details where id='" + emp_code + "'");


            SendHtmlFormattedEmail(emp_code, "" + emp_name + "", "" + email_id + "", "", "", "" + rejectedreason + "");

            d.operation("update pay_rm_emp_details set send_email_flag ='9',IHMS_Rejected_datetime=now(),rejected_reason='" + rejectedreason + "',last_updated=now() where id =" + emp_code);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Reject Reason !!');", true);
            return;
        }
        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Rejection Email sent to Employee !!');", true);
        gridview_approve_reject();
    }
    protected void ddl_kyc_type_SelectedIndexChanged(object sender, EventArgs e)
    {
        process_gv.DataSource = null;
        process_gv.DataBind();

        gridview_approve_reject();

        // images_data();
    }



    protected void downloadfile(string filename)
    {
        try
        {
            string path2 = Server.MapPath("~\\EMP_Images\\" + filename);

            bool code = File.Exists(path2);
            if (code == true)
            {
                Response.Clear();
                Response.ContentType = "Application/pdf";
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(path2));

                Response.TransmitFile("~\\EMP_Images\\" + filename);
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




    protected void link_original_photo_uploaded_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string emp_id = grdrow1.Cells[1].Text;

        // string image_id = commandArgs[0];

        string original_photo = d.getsinglestring("select original_photo from pay_rm_emp_details where id = " + emp_id);

        downloadfile(original_photo);

    }
    protected void link_adhar_card_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string emp_id = grdrow1.Cells[1].Text;

        // string image_id = commandArgs[0];

        string original_photo = d.getsinglestring("select original_adhar_card from pay_rm_emp_details where id = " + emp_id);

        downloadfile(original_photo);
    }
    protected void bank_passbook1_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string emp_id = grdrow1.Cells[1].Text;

        // string image_id = commandArgs[0];

        string original_photo = d.getsinglestring("select bank_passbook from pay_rm_emp_details where id = " + emp_id);

        downloadfile(original_photo);
    }
    protected void pan_card_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string emp_id = grdrow1.Cells[1].Text;

        // string image_id = commandArgs[0];

        string original_photo = d.getsinglestring("select EMP_ADHAR_PAN from pay_rm_emp_details where id = " + emp_id);

        downloadfile(original_photo);
    }

    protected void lnk_appointment_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;

        string id = grdrow1.Cells[1].Text;
        string emp_name = grdrow1.Cells[9].Text;
        string email_id = grdrow1.Cells[15].Text;
        string designation1 = grdrow1.Cells[44].Text;
        SendHtmlappointletterEmail(id, emp_name, email_id, designation1, "");
        d.operation("update pay_rm_emp_details set send_email_flag ='14', last_updated=now(),appo_letter_sent_datetime=now() where id=" + id);
        gridview_approve_reject();
        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Appointment Letter Sent Successfully !!');", true);
    }

    protected void lnk_movte_emp_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;

        string id = grdrow1.Cells[1].Text;
        string state_name = grdrow1.Cells[6].Text;
        string unit_name = grdrow1.Cells[7].Text;
        string emp_name = grdrow1.Cells[9].Text;
        string father_name = grdrow1.Cells[10].Text;
        string relation = grdrow1.Cells[11].Text;
        string date_of_birth = grdrow1.Cells[12].Text;
        string gender = grdrow1.Cells[13].Text;
        string working_hr = grdrow1.Cells[14].Text;
        string email_id = grdrow1.Cells[15].Text;
        string present_address = grdrow1.Cells[16].Text;
        string city = grdrow1.Cells[17].Text;
        string pin_code = grdrow1.Cells[18].Text;
        string mob_no1 = grdrow1.Cells[19].Text;
        string joining_date = grdrow1.Cells[20].Text;
        string adhar_no = grdrow1.Cells[21].Text;
        string pan_no = grdrow1.Cells[22].Text;
        string nationality = grdrow1.Cells[23].Text;
        string bank_holder_name = grdrow1.Cells[24].Text;
        string bank_name = grdrow1.Cells[25].Text;
        string bank_ac_no = grdrow1.Cells[26].Text;
        string ifsc_code = grdrow1.Cells[27].Text;
        //string original_photo = grdrow1.Cells[25].Text;
        //string original_adhar_card = grdrow1.Cells[26].Text;
        //string bank_passbook = grdrow1.Cells[27].Text;
        //string EMP_ADHAR_PAN = grdrow1.Cells[28].Text;
        string client_code = grdrow1.Cells[42].Text;
        string unit_code = grdrow1.Cells[43].Text;
        string designation1 = grdrow1.Cells[44].Text;
        string rm_code = grdrow1.Cells[45].Text;
        string level = grdrow1.Cells[46].Text;
        string designation = grdrow1.Cells[8].Text;
        string zone = grdrow1.Cells[2].Text;
        string cluster_code = grdrow1.Cells[47].Text;
        //get new emp code

        //check if emp_code already assigned
        string emp_code1 = d.getsinglestring("select emp_code from pay_rm_emp_details where id = " + id);

        //check if any missing emp_code in series
        //if (designation1.Equals("HA") && emp_code1.Trim().Equals(""))
        //{
        //    emp_code1 = d.getsinglestring("SELECT @id := cast(replace(t1.emp_code,'HA','') as unsigned) FROM pay_employee_master AS t1, pay_employee_master AS t2 WHERE cast(replace(t1.emp_code,'HA','') as unsigned) < cast(replace(t2.emp_code,'HA','') as unsigned) and t1.client_Code = 'BJH' and t1.grade_Code = 'HA'; SELECT @id1 := MIN(cast(replace(t2.emp_code,'HA','') as unsigned)) - 1 FROM pay_employee_master AS t1, pay_employee_master AS t2 WHERE cast(replace(t1.emp_code,'HA','') as unsigned) < cast(replace(t2.emp_code,'HA','') as unsigned) and t1.client_Code = 'BJH' and t1.grade_Code = 'HA'; SELECT cast(replace(t1.emp_code,'HA','') as unsigned)+1 AS 'Missing From' FROM pay_employee_master AS t1, pay_employee_master AS t2 WHERE cast(replace(t1.emp_code,'HA','') as unsigned) < cast(replace(t2.emp_code,'HA','') as unsigned) and t1.client_Code = 'BJH' and t1.grade_Code = 'HA' GROUP BY cast(replace(t1.emp_code,'HA','') as unsigned) HAVING @id < @id1 limit 1");
        //}
        //else if ((designation1.Equals("SO") || designation1.Equals("JSO")) && emp_code1.Trim().Equals(""))
        //{
        //    emp_code1 = d.getsinglestring("SELECT t1.emp_code+1 AS 'Missing From' FROM pay_employee_master AS t1, pay_employee_master AS t2 WHERE t1.emp_code < t2.emp_code and t1.client_Code = 'BJH' and t1.grade_Code in ('SO', 'JSO') GROUP BY t1.emp_code HAVING t1.emp_code < MIN(t2.emp_code) - 1 limit 1");
        //}

        //Get new emp_Code
        if (emp_code1.Trim().Equals(""))
        {
            emp_code1 = new_code(designation1);
        }

        string so_emp_code = "";

        if (designation1.Equals("HA"))
        {
            so_emp_code = (d.getsinglestring("select so_jso_code from pay_rm_emp_details where id = " + id));
        }

        try
        {

            d.operation("insert into pay_employee_master (comp_code,emp_code,client_code,client_wise_state,GRADE_CODE,EMP_NAME,EMP_FATHER_NAME,FATHER_RELATION,BIRTH_DATE,GENDER,attendance_id,EMP_EMAIL_ID,EMP_CURRENT_ADDRESS,EMP_CURRENT_PIN,EMP_MOBILE_NO,JOINING_DATE,P_TAX_NUMBER,EMP_NEW_PAN_NO,EMP_NATIONALITY,BANK_HOLDER_NAME,PF_BANK_NAME,original_bank_account_no,PF_IFSC_CODE,unit_code,EMP_CURRENT_STATE,EMP_CURRENT_CITY,EMP_PERM_STATE,EMP_PERM_CITY,EMP_BLOOD_GROUP,PF_SHEET,EMP_VISA_COUNTRY,NFD_CODE,employee_type,rm_code,legal_flag,ap_status,reject_reason,LOCATION,so_code,designation_code,cluster_code,QUALIFICATION_1,YEAR_OF_PASSING_1,QUALIFICATION_2,YEAR_OF_PASSING_2,QUALIFICATION_3,YEAR_OF_PASSING_3,first_name,name_middle,name_last,name_title) select '" + Session["comp_code"].ToString() + "','" + emp_code1 + "','" + client_code + "','" + state_name + "','" + designation1 + "','" + emp_name + "','" + father_name + "','Father',str_to_date('" + date_of_birth + "','%d/%m/%Y'),'M','" + working_hr + "','" + email_id + "','" + present_address + "','" + pin_code + "','" + mob_no1 + "',str_to_date('" + joining_date + "','%d/%m/%Y'),'" + adhar_no + "','" + pan_no + "','" + nationality + "','" + bank_holder_name + "','" + bank_name + "','" + bank_ac_no + "','" + ifsc_code + "','" + unit_code + "','" + state_name + "','" + city + "','" + state_name + "','" + city + "','A+','No','Indian','N','Permanent','" + rm_code + "',2,'Approve By Leagal','Approve By Leagal',(Select distinct(state_name) from pay_unit_master where unit_code='" + unit_code + "' and comp_code = '" + Session["comp_code"].ToString() + "'),'" + so_emp_code + "','" + level + "','" + cluster_code + "', qualification1,year_of_passing1,qualification2,year_of_passing2,qualification3,year_of_passing3,emp_name,middle_name,last_name,title from pay_rm_emp_details where  id = " + id);
            //move_files(id, emp_code1);

            //d.operation("insert into pay_images_master (comp_code,emp_code,original_photo,original_adhar_card,bank_passbook,EMP_ADHAR_PAN,EMP_NAME)values ('" + Session["comp_code"].ToString() + "','" + emp_code1 + "','" + original_photo + "','" + original_adhar_card + "','" + bank_passbook + "','" + EMP_ADHAR_PAN + "','" + emp_name + "')");
            d.operation("insert into pay_images_master (comp_code,emp_code,original_photo,original_adhar_card,EMP_ADHAR_PAN,bank_passbook,EMP_NAME) select comp_code,'" + emp_code1 + "', original_photo, original_adhar_card, emp_adhar_pan, bank_passbook,'" + emp_name + "' from pay_rm_emp_details where id = " + id);
            d.operation("insert into pay_document_details(comp_code,emp_code,client_code,unit_code,document_type)values('" + Session["comp_code"].ToString() + "','" + emp_code1 + "','" + client_code + "','" + unit_code + "','Id_Card')");

            d.operation("INSERT INTO pay_user_master(LOGIN_ID,USER_NAME,USER_PASSWORD,flag,create_user, create_date, password_changed_date,first_login,comp_code,UNIT_FLAG,unit_code,client_code,client_zone) VALUES('" + emp_code1 + "','" + emp_name + "','" + GetSha256FromString(date_of_birth.Replace("/", "")) + "','A','" + Session["USERID"].ToString() + "',now(),now(),'0','" + Session["comp_code"].ToString() + "','" + (designation1 == "HA" ? "0" : "6") + "','" + unit_code + "','" + client_code + "','" + zone + "')");

            //send userid passsword over email
            id_card(emp_code1, emp_name, unit_code, designation1);

            if (SenduserpasswordEmail(emp_code1, emp_name, date_of_birth.Replace("/", ""), email_id, designation1, (d.getsinglestring("select upper(client_name) from pay_client_master where client_code = '" + client_code + "'")), (d.getsinglestring("select concat(upper(unit_name),', ',upper(unit_city),', ',upper(state_name)) from pay_unit_master where unit_code = '" + unit_code + "' and client_code = '" + client_code + "'"))) == 0)
            {
                throw new InvalidOperationException("Email Not sent of deployment letter.");
            }
            else
            {
                d.operation("update pay_rm_emp_details set send_email_flag ='11', last_updated=now(), emp_code= '" + emp_code1 + "',Employee_Joined_datetime=now() where id=" + id);
                gridview_approve_reject();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Deployment Letter / Employee Created Successfully !!');", true);
            }
        }
        catch (Exception ex)
        {
            d.operation("delete from pay_employee_master where emp_code = '" + emp_code1 + "'");
            d.operation("delete from pay_images_master where emp_code = '" + emp_code1 + "'");
            d.operation("delete from pay_document_details where emp_code = '" + emp_code1 + "'");
            d.operation("delete from pay_user_master where LOGIN_ID = '" + emp_code1 + "'");
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Operation Failed, Please try again');", true);
        }
        finally
        {

        }


    }


    public void client_list()
    {
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("SELECT DISTINCT pay_client_master.client_code, client_NAME FROM pay_client_master INNER JOIN pay_client_state_role_grade ON pay_client_master.COMP_CODE = pay_client_state_role_grade.COMP_CODE and pay_client_master.client_code = pay_client_state_role_grade.client_code WHERE pay_client_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.emp_code IN ('" + Session["LOGIN_ID"] + "') and client_active_close='0'", d.con1);
        d.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {

                ddl_client.DataSource = dt_item;
                ddl_client.DataTextField = dt_item.Columns[1].ToString();
                ddl_client.DataValueField = dt_item.Columns[0].ToString();
                ddl_client.DataBind();

            }

            dt_item.Dispose();
            d.con1.Close();
            ddl_client.Items.Insert(0, "Select");

        }
        catch (Exception ex) { throw ex; }
        finally { }

    }

    protected void ddl_client_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "1";

        ddl_state.Items.Clear();

        MySqlCommand cmd_item1 = new MySqlCommand("SELECT distinct state FROM pay_designation_count where COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  CLIENT_CODE = '" + ddl_client.SelectedValue + "' and state in(SELECT DISTINCT (pay_client_state_role_grade.state_name) FROM pay_client_state_role_grade INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND  pay_client_state_role_grade.client_code='" + ddl_client.SelectedValue + "' AND  (pay_client_state_role_grade.emp_code IN ('" + Session["LOGIN_ID"].ToString() + "'))) AND  unit_code is null ORDER BY STATE", d1.con);
        d1.con.Open();
        try
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
            MySqlDataReader dr_item1 = cmd_item1.ExecuteReader();
            while (dr_item1.Read())
            {
                ddl_state.Items.Add(dr_item1[0].ToString());
                //ddl_location.Text = (dr_item1[0].ToString());
            }
            dr_item1.Close();
            d1.con.Close();
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();
        }

        ddl_state.Items.Insert(0, new ListItem("Select"));
        ddl_unitcode.Items.Insert(0, new ListItem("Select"));
        ddl_state.Items.Insert(1, new ListItem("ALL"));

    }
    protected void ddl_state_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "1";

        ddl_unitcode.Items.Clear();

        MySqlCommand cmd2 = new MySqlCommand("SELECT UNIT_CODE,UNIT_NAME, CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_NAME,'_',UNIT_ADD1) AS CUNIT FROM pay_unit_master  WHERE CLIENT_CODE = '" + ddl_client.SelectedValue + "' and STATE_NAME='" + ddl_state.SelectedValue + "'  AND comp_code='" + Session["comp_code"].ToString() + "' AND UNIT_CODE in(SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client.SelectedValue + "' AND pay_client_state_role_grade.state_name = '" + ddl_state.SelectedValue + "' AND (pay_client_state_role_grade.emp_code IN (" + Session["REPORTING_EMP_SERIES"].ToString() + ") OR pay_client_state_role_grade.emp_code = '" + Session["LOGIN_ID"].ToString() + "')) AND branch_status = 0  ", d.con);
        try
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
            d.con.Open();
            MySqlDataAdapter sda1 = new MySqlDataAdapter(cmd2);
            DataSet ds1 = new DataSet();
            sda1.Fill(ds1);
            ddl_unitcode.DataSource = ds1.Tables[0];
            ddl_unitcode.DataValueField = "UNIT_CODE";
            ddl_unitcode.DataTextField = "CUNIT";
            ddl_unitcode.DataBind();
            d.con.Close();
        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
        ddl_unitcode.Items.Insert(0, new ListItem("Select"));
        ddl_unitcode.Items.Insert(1, new ListItem("ALL"));
    }
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        hidtab.Value = "1";

        panel_link.Visible = true;

        offer_letter_link();

    }


    protected void offer_letter_link()
    {
        d.con.Open();
        try
        {
            ViewState["link_send"] = 0;

            ViewState["movte_emp_master"] = 0;
            ViewState["offer_letter_send"] = 0;
            ViewState["offer_letter_pending"] = 0;
            ViewState["not_movte_emp"] = 0;

            ViewState["remaining"] = 0;
            ViewState["total_Joining"] = 0;


            // link send code
            System.Data.DataTable dt_item = new System.Data.DataTable();

            gv_link_send.DataSource = null;
            gv_link_send.DataBind();


            string state = ""; string branch = "";

            if (ddl_state.SelectedValue != "ALL")
            {

                state = " and state_name = '" + ddl_state.SelectedValue + "'";

            }
            else { state = ""; }


            if (ddl_unitcode.SelectedValue != "ALL")
            {
                branch = " and unit_code = '" + ddl_unitcode.SelectedValue + "'";

            }
            else { branch = ""; }

            MySqlDataAdapter cmd_item = null;

            cmd_item = new MySqlDataAdapter("SELECT emp_name,mob_no2,rm_name,send_link_by,branch_manager, case when send_email_flag = '1' then 'Link Send' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "'  " + state + "  " + branch + " and send_email_flag = '1' and rejected_reason is null ", d.con);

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


            // movte to employee master

            System.Data.DataTable dt_item1 = new System.Data.DataTable();

            gv_movte_emp.DataSource = null;
            gv_movte_emp.DataBind();

            MySqlDataAdapter cmd_item1 = null;

            cmd_item1 = new MySqlDataAdapter("SELECT emp_name,mob_no2,rm_name,send_link_by,branch_manager, case when send_email_flag = '11' then 'Movte To Employee Master'  end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "' " + state + " " + branch + " and send_email_flag = '11' ", d.con);



            movte_emp_master = "0";
            cmd_item1.Fill(dt_item1);
            if (dt_item1.Rows.Count > 0)
            {
                ViewState["emp_details_uploaded"] = dt_item1.Rows.Count.ToString();
                movte_emp_master = ViewState["emp_details_uploaded"].ToString();

                gv_movte_emp.DataSource = dt_item1;
                gv_movte_emp.DataBind();

            }
            dt_item1.Dispose();


            // offer letter send

            System.Data.DataTable dt_item2 = new System.Data.DataTable();

            gv_offer_letter_send.DataSource = null;
            gv_offer_letter_send.DataBind();

            MySqlDataAdapter cmd_item2 = null;

            cmd_item2 = new MySqlDataAdapter("SELECT emp_name,mob_no2, rm_name,send_link_by,branch_manager, case when send_email_flag = '4' then 'Offer Letter Send' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "'  " + state + " " + branch + " and send_email_flag = '4' ", d.con);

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


            // offer letter Pending

            System.Data.DataTable dt_item3 = new System.Data.DataTable();

            gv_offer_letter_pending.DataSource = null;
            gv_offer_letter_pending.DataBind();

            MySqlDataAdapter cmd_item3 = null;

            cmd_item3 = new MySqlDataAdapter("SELECT emp_name,mob_no2,rm_name,send_link_by,branch_manager, case when send_email_flag != '4' then 'Offer Letter Pending' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "'  " + state + "  " + branch + " and send_email_flag != '4' ", d.con);

            offer_letter_pending = "0";
            cmd_item3.Fill(dt_item3);
            if (dt_item3.Rows.Count > 0)
            {
                ViewState["offer_letter_pending"] = dt_item3.Rows.Count.ToString();
                offer_letter_pending = ViewState["offer_letter_pending"].ToString();

                gv_offer_letter_pending.DataSource = dt_item3;
                gv_offer_letter_pending.DataBind();

            }
            dt_item3.Dispose();




            // Not Movte to Employee master

            System.Data.DataTable dt_item4 = new System.Data.DataTable();

            gv_not_movte_emp.DataSource = null;
            gv_not_movte_emp.DataBind();

            MySqlDataAdapter cmd_item4 = null;

            cmd_item4 = new MySqlDataAdapter("SELECT emp_name,mob_no2,rm_name,send_link_by,branch_manager, case when send_email_flag != '11' then 'Not Movte To Employee Master' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and send_email_flag != '11' and client_code = '" + ddl_client.SelectedValue + "' " + state + " " + branch + "  ", d.con);

            not_movte_emp = "0";
            cmd_item4.Fill(dt_item4);
            if (dt_item4.Rows.Count > 0)
            {
                ViewState["offer_letter_rejected"] = dt_item4.Rows.Count.ToString();
                not_movte_emp = ViewState["not_movte_emp"].ToString();

                gv_not_movte_emp.DataSource = dt_item4;
                gv_not_movte_emp.DataBind();

            }
            dt_item4.Dispose();



            // Joining letter Pending

            System.Data.DataTable dt_item5 = new System.Data.DataTable();

            gv_remaining.DataSource = null;
            gv_remaining.DataBind();

            MySqlDataAdapter cmd_item5 = null;

            cmd_item5 = new MySqlDataAdapter("SELECT emp_name,mob_no2,rm_name,send_link_by,branch_manager, case when send_email_flag != '10' then 'Joining Pending' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and send_email_flag != '10' and client_code = '" + ddl_client.SelectedValue + "'  " + state + "  " + branch + "  ", d.con);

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



            //  Joining letter send

            System.Data.DataTable dt_item6 = new System.Data.DataTable();

            gv_total_Joining.DataSource = null;
            gv_total_Joining.DataBind();

            MySqlDataAdapter cmd_item6 = null;

            cmd_item6 = new MySqlDataAdapter("SELECT emp_name,mob_no2,rm_name,send_link_by,branch_manager, case when send_email_flag = '10' then 'Joining Letter Send' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "'  " + state + " " + branch + " and send_email_flag = '10' ", d.con);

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

            link_send = ViewState["link_send"].ToString();
            movte_emp_master = ViewState["movte_emp_master"].ToString();
            offer_letter_send = ViewState["offer_letter_send"].ToString();
            offer_letter_pending = ViewState["offer_letter_pending"].ToString();
            not_movte_emp = ViewState["not_movte_emp"].ToString();
            remaining = ViewState["remaining"].ToString();
            total_Joining = ViewState["total_Joining"].ToString();




        }
        catch (Exception ex) { throw ex; }
        finally { }
    }

    protected string new_code(string designation)
    {
        int max_empcode = 0;
        d1.con.Open();
        int i = 0;

        if (designation == "HA")
        {
            i = 1;
        }
        else if (designation == "SO" || designation == "JSO")
        {
            i = 2;
        }


        try
        {
            MySqlCommand cmdmax = null;
            if (i == 1)
            {
                cmdmax = new MySqlCommand("SELECT MAX(CAST(SUBSTRING(EMP_CODE, 3, 7) AS UNSIGNED))+1 FROM  pay_employee_master WHERE comp_code='" + Session["comp_code"].ToString() + "' and EMP_CODE like 'HA%'", d1.con);
            }
            else if (i == 2)
            {
                cmdmax = new MySqlCommand("SELECT MAX(CAST(emp_code AS UNSIGNED))+1 FROM pay_employee_master WHERE comp_code='" + Session["comp_code"].ToString() + "' and EMP_CODE like '7777%'", d1.con);
            }
            MySqlDataReader drmax = cmdmax.ExecuteReader();
            if (drmax.Read())
            {
                d1.con1.Open();
                try
                {
                    string str = drmax.GetValue(0).ToString();
                    if (str == "")
                    {
                        if (i == 1)
                        {
                            return "HA000001";
                        }
                        else if (i == 2)
                        {
                            return "77777001";
                        }
                    }
                    else
                    {
                        max_empcode = int.Parse(str);
                        if (i == 2)
                        {
                            return max_empcode.ToString();
                        }
                        if (max_empcode < 10)
                        {
                            return "HA00000" + max_empcode;
                        }
                        else if (max_empcode >= 10 && max_empcode < 100)
                        {
                            return "HA0000" + max_empcode;
                        }
                        else if (max_empcode >= 100 && max_empcode < 1000)
                        {
                            return "HA000" + max_empcode;
                        }
                        else if (max_empcode >= 1000 && max_empcode < 10000)
                        {
                            return "HA00" + max_empcode;
                        }
                        else if (max_empcode >= 10000 && max_empcode < 100000)
                        {
                            return "HA0" + max_empcode;
                        }
                        else
                        {
                            return "HA" + max_empcode;
                        }

                    }

                    d1.con1.Close();
                    d1.con.Close();
                }
                catch (Exception ex) { throw ex; }
                finally
                {
                    d1.con.Close();
                    d1.con1.Close();
                }
            }
            drmax.Close();
            d1.con.Close();
            return "";

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();

        }
    }

    public int SenduserpasswordEmail(string login_id, string empName, string password, string empEmailId, string designation1, string client_name, string location)
    {
        Session["client_code"] = "BJH";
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
                return 0;
            }
        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }

        crystalReport.Load(Server.MapPath("~/deployment_letter_" + designation1 + ".rpt"));

        string header = null;
        string footer = null;
        header = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_header.png");
        footer = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer.png");
        crystalReport.DataDefinition.FormulaFields["header"].Text = @"'" + header + "'";
        crystalReport.DataDefinition.FormulaFields["footer"].Text = @"'" + footer + "'";


        string query = "SELECT emp_code AS 'id', EMP_NAME, DATE_FORMAT(JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', grade_code AS 'GRADE_CODE', concat(emp_current_city,' , ',emp_current_state) AS 'address', pay_unit_master.unit_city AS 'CITY1', pay_unit_master.state_name as state1, ctc_per_month AS 'salary_per_month', pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_CONTACT_NO, pay_company_master.COMPANY_WEBSITE, emp_current_city AS 'ADDRESS1', pay_billing_master.basic_salary, pay_billing_master.vda_salary, pay_billing_master.other_allow,pay_billing_master.cca_salary, (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) AS 'sal_bonus', (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) AS 'sal_hra', ((pay_billing_master.sal_pf * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100))) / 100) AS 'sal_pf', ((pay_billing_master.sal_esic * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100))) / 100) AS 'sal_esic', (SELECT employee_contribution FROM pay_master_lwf WHERE pay_master_lwf.STATE_NAME = pay_billing_master.billing_state) AS 'lwf', IFNULL((SELECT MIN(SLAB_AMOUNT) FROM pay_pt_slab_master WHERE STATE_NAME = pay_billing_master.billing_state AND pay_billing_master.basic_salary + pay_billing_master.vda_salary + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + pay_billing_master.other_allow + pay_billing_master.cca_salary BETWEEN FROM_AMOUNT AND TO_AMOUNT AND (STR_TO_DATE('01/01/2018', '%d/%m/%Y') BETWEEN STR_TO_DATE(CONCAT('01/01/2018'), '%d/%m/%Y') AND STR_TO_DATE(CONCAT('01/01/2019'), '%d/%m/%Y'))), 0) AS 'PT' FROM pay_employee_master INNER JOIN pay_company_master ON pay_employee_master.comp_code = pay_company_master.comp_code inner join pay_billing_master on pay_employee_master.unit_code = pay_billing_master.billing_unit_code and pay_employee_master.comp_code = pay_billing_master.comp_code and pay_employee_master.grade_code = pay_billing_master.Designation inner join pay_unit_master on pay_employee_master.comp_code = pay_unit_master.comp_code and pay_employee_master.unit_code = pay_unit_master.unit_code where pay_employee_master.emp_code='" + login_id + "'";

        //string query = "SELECT pay_rm_emp_details.comp_code, upper(EMP_NAME) as emp_name, DATE_FORMAT(pay_rm_emp_details.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', present_ADDRESS AS 'address', pay_rm_emp_details.Designation AS 'grade_code', pay_rm_emp_details.salary_amount AS 'SALARY_PER_MONTH', pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE, pay_rm_emp_details.CITY, pay_rm_emp_details.state_name AS 'STATE', pay_rm_emp_details.mob_no1 AS 'COMPANY_CONTACT_NO', DATE_FORMAT(NOW(), '%d/%m/%Y') AS 'System_Date', pay_billing_master.basic_salary, pay_billing_master.vda_salary, pay_billing_master.other_allow,pay_billing_master.cca_salary, ((pay_billing_master.basic_salary * pay_billing_master.sal_bonus)/100) as sal_bonus, ((pay_billing_master.hra_percent_salary * pay_billing_master.basic_salary)/100) as sal_hra, ((pay_billing_master.sal_pf * pay_billing_master.basic_salary)/100) as sal_pf, ((pay_billing_master.sal_esic * pay_billing_master.basic_salary)/100) as sal_esic, vda as lwf, vda as pt FROM pay_rm_emp_details INNER JOIN pay_company_master ON pay_rm_emp_details.comp_code = pay_company_master.comp_code inner join pay_billing_master on pay_rm_emp_details.unit_code = pay_billing_master.billing_unit_code and pay_rm_emp_details.comp_code = pay_billing_master.comp_code and pay_rm_emp_details.Designation = pay_billing_master.Designation WHERE pay_rm_emp_details.id=" + login_id;
        ReportLoad(query, "Deployment_Letter", empName, 1);

        try
        {
            //string body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"> <html xmlns=\"http://www.w3.org/1999/xhtml\"> <body> <h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\">Dear <b>{empName}</b>,<br /><br /> <h2 style = \"font-family:Arial;font-size:9pt; text-align:left;\">Please find below your login credentials of IH&MS portal.</h2><br /> <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\"><b><table><tr><td>Link (URL)</td><td>" + ConfigurationManager.AppSettings["URL"] + "</td></tr><tr><td>Login Id</td><td>" + login_id + "</td></tr><tr><td>Password</td><td>" + password + "</td></tr></table></b> <br />Please feel free to contact us in case of any query/clarification.</h2 ><br/><br/><h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >~Best regards,<br />IHMS Team<br />  </h2>  </body> </html>";

            string body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"><html xmlns=\"http://www.w3.org/1999/xhtml\"> <head> </head> <body> <p>Dear {empName},</p> <p></p> <p>We Welcome you on Board to work as " + (designation1.Equals("HA") ? "Health Associate" : (designation1.Equals("SO") ? "Sales Officer" : "Junior Sales Officer")) + " for our esteemed Client " + client_name + " at " + location + " location.</p> <p>We are happy to share you with your letter of Deployment and Digital ID card along with your user ID and Password.</p> <p> </p> <p></p> <p>User ID : " + login_id + "</p> <p>Password : " + password + "</p> <p></p> <p>Please open the following link for signing in with the above user ID and Password.</p> <p>Link : " + ConfigurationManager.AppSettings["URL"] + "</p> <p>Wishing you all the very Best for your future.</p> <p></p> <p>(Incase of any challenges in logging into your account kindly contact Ms. Deepali Kakade at 7276246202 or mail us at <asupportdesk@ihmsindia.com)</p> <p></p> <p>Thanks and Regards</p> <p>Ms. Deepali Kakade<br /> +91 7276246202<br /> <b>Email ID:</b> supportdesk@ihmsindia.com<br /> <b>Immediate Reporting :</b> Ms. Rakshanda<br /> <b>Email ID :</b> account1@ihmsindia.com<br /> </p> </body> </html>";
            if (designation1 == "HA")
            {
                body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"><html xmlns=\"http://www.w3.org/1999/xhtml\"> <head> </head> <body> <p>Dear {empName},</p> <p></p> <p>We Welcome you on Board to work as " + (designation1.Equals("HA") ? "Health Associate" : (designation1.Equals("SO") ? "Sales Officer" : "Junior Sales Officer")) + " for our esteemed Client " + client_name + " at " + location + " location.</p> <p>We are happy to share you with your letter of Deployment and Digital ID card.</p> <p> </p> <p>Wishing you all the very Best for your future.</p> <p></p> <p>(Incase of any challenges in logging into your account kindly contact Ms. Deepali Kakade at 7276246202 or mail us at <asupportdesk@ihmsindia.com)</p> <p></p> <p>Thanks and Regards</p> <p>Ms. Deepali Kakade<br /> +91 7276246202<br /> <b>Email ID:</b> supportdesk@ihmsindia.com<br /> <b>Immediate Reporting :</b> Ms. Rakshanda<br /> <b>Email ID :</b> account1@ihmsindia.com<br /> </p> </body> </html>";
            }

            //if (designation1.Equals("HA"))
            //{
            //    body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"> <html xmlns=\"http://www.w3.org/1999/xhtml\"> <body> <h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\">Dear <b>{empName}</b>,<br /><br /> <h2 style = \"font-family:Arial;font-size:9pt; text-align:left;\">Please find the attached deployment letter and ID Card.</h2><br /> <br />Please feel free to contact us in case of any query/clarification.</h2 ><br/><br/><h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >~Best regards,<br />IHMS Team<br />  </h2>  </body> </html>";
            //}

            body = body.Replace("{empName}", empName); // Employee Name here

            using (MailMessage mailMessage = new MailMessage())
            {
                mailMessage.From = new MailAddress(from_emailid);//from email id
                mailMessage.Subject = "Deployment letter for the post of " + designation1.ToUpper();
                mailMessage.Body = body;
                mailMessage.IsBodyHtml = true;
                mailMessage.To.Add(new MailAddress(empEmailId.ToString()));//Change To email id here
                mailMessage.Attachments.Add(new Attachment(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Deployment_Letter_" + empName + ".pdf"));
                mailMessage.Attachments.Add(new Attachment(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "ID_Card_" + empName + ".pdf"));
                SmtpClient smtp = new SmtpClient("smtp.gmail.com");
                smtp.EnableSsl = true;
                System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
                NetworkCred.UserName = from_emailid;//from email id
                NetworkCred.Password = email_password;//from email id password
                smtp.UseDefaultCredentials = true;
                smtp.Credentials = NetworkCred;
                smtp.Port = 587;
                smtp.Send(mailMessage);
            }
        }
        catch (Exception ee)
        {
            throw ee;
        }
        finally
        {
            File.Delete(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Deployment_Letter_" + empName + ".pdf");
            File.Delete(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "ID_Card_" + empName + ".pdf");
        }
        return 1;
    }

    private void ReportLoad(string query, string downloadfilename, string emp_name, int cnt)
    {
        try
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            MySqlCommand cmd = new MySqlCommand(query, d.con);
            d.con.Open();
            MySqlDataReader sda = cmd.ExecuteReader();
            dt.Constraints.Clear();
            dt.Load(sda);
            d.con.Close();

            crystalReport.SetDataSource(dt);
            crystalReport.Refresh();

            if (cnt == 1)
            {
                crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Deployment_Letter_" + emp_name + ".pdf");
            }
            else if (cnt == 2)
            {
                crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, this.Response, true, "Appointment_Letter_" + emp_name + ".pdf");
            }
        }
        catch (Exception ex)
        {
            //Response.Write("<script language='javascript'>alert('" + Server.HtmlEncode(ex.Message) + "')</script>");
        }
        finally
        {
            d.con.Close();
            d1.con.Close();
            d.con1.Close();
        }
    }

    private void id_card(string emp_code, string emp_name, string brancn, string grae)
    {
        d.con1.Open();
        try
        {
            MySqlCommand cmd4 = new MySqlCommand("select original_photo from pay_images_master where EMP_CODE ='" + emp_code + "' AND  comp_code='" + Session["comp_code"].ToString() + "'", d.con1);
            MySqlDataReader dr4 = cmd4.ExecuteReader();
            if (dr4.Read())
            {
                string s = dr4.GetValue(0).ToString();
                if ((s == ""))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please First Submit The Original Photo of Employee');", true);
                    dr4.Close();
                    d.con1.Close();
                    return;
                }
                else
                {
                    dr4.Close();
                    d.con1.Close();
                }

            }
            dr4.Close();
            d.con1.Close();
        }
        catch (Exception ex) { throw ex; }
        finally { d.con1.Close(); }

        string comp_logo = null;
        string comp_stamppath = null;
        try
        {
            string query = null;
            crystalReport.Load(Server.MapPath("~/I_Card_client_BJH.rpt"));
            string filepath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "EMP_Images\\");
            filepath = filepath.Replace("\\", "\\\\");
            if (Session["COMP_CODE"].ToString() == "C02")
            {
                comp_logo = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_1.png");
                comp_stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_stamp.png");
            }
            else
            {
                comp_logo = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_1.png");
                comp_stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_stamp.jpg");
            }
            // headerpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\");
            comp_logo = comp_logo.Replace("\\", "\\\\");
            comp_stamppath = comp_stamppath.Replace("\\", "\\\\");
            string dept_name = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\Bagic.png").Replace("\\", "\\\\");
            query = "SELECT pay_employee_master.EMP_CODE as 'celtcode', pay_employee_master.EMP_NAME, EMP_FATHER_NAME, BIRTH_DATE, GRADE_DESC, EMP_MOBILE_NO, LOCATION AS 'ADDRESS2', EMP_CURRENT_ADDRESS AS 'ADDRESS1', EMP_CURRENT_CITY AS 'EMP_CITY', concat('DOJ : ',upper(date_format(joining_date,'%d-%M-%Y'))) as 'joining_date',concat('ID : ',pay_employee_master.emp_code) as 'EMP_CODE',upper(concat('BAGIC',' - ',pay_unit_master.unit_name)) as 'city', EMP_CURRENT_STATE AS 'STATE', concat('" + filepath + "', pay_images_master.original_photo) AS 'PF_SHEET', pay_images_master.emp_signature, (SELECT CASE WHEN EMP_BLOOD_GROUP IS NOT NULL THEN EMP_BLOOD_GROUP ELSE '' END) AS 'GENDER', (SELECT client_name FROM pay_client_master WHERE client_code = pay_employee_master.client_code) AS 'BANK_CODE','" + comp_logo + "' as COMPANY_NAME,'" + comp_stamppath + "' as COMPANY_PAN_NO, '" + dept_name + "' as dept_name FROM pay_employee_master INNER JOIN pay_grade_master ON pay_grade_master.grade_code = pay_employee_master.grade_code AND pay_grade_master.comp_code = pay_employee_master.comp_code INNER JOIN pay_client_master ON pay_client_master.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_unit_master.unit_code = pay_employee_master.unit_code AND pay_unit_master.client_code = pay_client_master.client_code AND pay_unit_master.comp_code = pay_employee_master.comp_code INNER JOIN pay_images_master ON pay_employee_master.emp_code = pay_images_master.emp_code AND pay_employee_master.comp_code = pay_images_master.comp_code WHERE pay_unit_master.comp_code = pay_employee_master.comp_code AND pay_client_master.client_code = pay_employee_master.client_code and pay_employee_master.employee_type='Permanent' and left_date is null  and pay_employee_master.emp_code = '" + emp_code + "'";
            //  d.con1.Close();
            ReportLoad1(query, emp_code, emp_name);
        }
        catch (Exception ee)
        {
            throw ee;
        }
        finally
        {
            d.con1.Close();
        }

    }

    private void ReportLoad1(string query, string emp_code, string emp_name)
    {

        try
        {

            System.Data.DataTable dt = new System.Data.DataTable();
            MySqlCommand cmd = new MySqlCommand(query);
            MySqlDataReader sda = null;
            cmd.Connection = d.con;
            d.con.Open();
            sda = cmd.ExecuteReader();
            dt.Load(sda);
            d.con.Close();
            crystalReport.SetDataSource(dt);
            crystalReport.Refresh();

            crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "ID_Card_" + emp_name + ".pdf");

        }
        catch (Exception ex)
        {
            Response.Write("<script language='javascript'>alert('" + Server.HtmlEncode(ex.Message) + "')</script>");

        }
        finally
        {
            d.con.Close();
            d1.con.Close();
            d.con1.Close();
        }
    }

    //private void move_files(string id, string emp_code)
    //{
    //    MySqlCommand cmd_item1 = new MySqlCommand("select original_photo, original_adhar_card, emp_adhar_pan, bank_passbook from pay_rm_emp_details where id = " + id, d.con);
    //    d.con.Open();
    //    try
    //    {
    //        MySqlDataReader dr_item1 = cmd_item1.ExecuteReader();
    //        if (dr_item1.Read())
    //        {
    //            if(dr_item1.GetValue(0).ToString().Length > 2){
    //                string photo = emp_code + "_20" + dr_item1.GetValue(0).ToString().Substring((dr_item1.GetValue(0).ToString().IndexOf(".")), (dr_item1.GetValue(0).ToString().Length - dr_item1.GetValue(0).ToString().IndexOf(".")));
    //            }

    //            string path = System.IO.Path.Combine(System.Web.HttpContext.Current.Server.MapPath("~/."), "EMP_Images\\" + emp_code);
    //        }
    //        dr_item1.Close();
    //        d.con.Close();
    //    }
    //    catch (Exception ex) { throw ex; }
    //    finally { d.con.Close(); }
    //}
    protected void lnk_apt_letter_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;

        string id = grdrow1.Cells[1].Text;
        string emp_name = grdrow1.Cells[9].Text;
        string designation1 = grdrow1.Cells[44].Text;


        crystalReport.Load(Server.MapPath("~/AppoimentLetter_new_" + designation1.ToUpper() + ".rpt"));
        string header = null;
        string footer = null;
        header = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_header.png");
        footer = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer.png");
        crystalReport.DataDefinition.FormulaFields["header"].Text = @"'" + header + "'";
        crystalReport.DataDefinition.FormulaFields["footer"].Text = @"'" + footer + "'";


        string query = "SELECT pay_rm_emp_details.level as comp_code, UPPER(EMP_NAME) AS 'emp_name', DATE_FORMAT(pay_rm_emp_details.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', present_ADDRESS AS 'address', pay_rm_emp_details.Designation AS 'grade_code', pay_rm_emp_details.salary_amount AS 'SALARY_PER_MONTH', pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE, pay_rm_emp_details.CITY, pay_rm_emp_details.state_name AS 'STATE', pay_rm_emp_details.mob_no1 AS 'COMPANY_CONTACT_NO', DATE_FORMAT(NOW(), '%d/%m/%Y') AS 'System_Date', pay_billing_master.basic_salary, pay_billing_master.vda_salary, pay_billing_master.other_allow, pay_billing_master.cca_salary, (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) AS 'sal_bonus', (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) AS 'sal_hra', ((pay_billing_master.sal_pf * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100))) / 100) AS 'sal_pf', ((pay_billing_master.sal_esic * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100))) / 100) AS 'sal_esic', IFNULL((SELECT employee_contribution FROM pay_master_lwf WHERE pay_master_lwf.STATE_NAME =pay_billing_master.billing_state),0) AS 'lwf', IFNULL((SELECT MIN(SLAB_AMOUNT) FROM pay_pt_slab_master WHERE STATE_NAME = pay_billing_master.billing_state AND pay_billing_master.basic_salary + pay_billing_master.vda_salary + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + pay_billing_master.other_allow + pay_billing_master.cca_salary BETWEEN FROM_AMOUNT AND TO_AMOUNT AND (STR_TO_DATE('01/01/2018', '%d/%m/%Y') BETWEEN STR_TO_DATE(CONCAT('01/01/2018'), '%d/%m/%Y') AND STR_TO_DATE(CONCAT('01/01/2019'), '%d/%m/%Y'))), 0) AS 'PT' FROM pay_rm_emp_details INNER JOIN pay_company_master ON pay_rm_emp_details.comp_code = pay_company_master.comp_code INNER JOIN pay_billing_master ON pay_rm_emp_details.unit_code = pay_billing_master.billing_unit_code AND pay_rm_emp_details.comp_code = pay_billing_master.comp_code AND pay_rm_emp_details.Designation = pay_billing_master.Designation WHERE pay_rm_emp_details.id=" + id;

        //if (designation1.Equals("JSO"))
        //{
        //    query = "SELECT pay_rm_emp_details.comp_code, UPPER(EMP_NAME) AS 'emp_name', DATE_FORMAT(pay_rm_emp_details.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', present_ADDRESS AS 'address', pay_rm_emp_details.Designation AS 'grade_code', pay_rm_emp_details.salary_amount AS 'SALARY_PER_MONTH', pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE, pay_rm_emp_details.CITY, pay_rm_emp_details.state_name AS 'STATE', pay_rm_emp_details.mob_no1 AS 'COMPANY_CONTACT_NO', DATE_FORMAT(NOW(), '%d/%m/%Y') AS 'System_Date', (pay_billing_master.basic_salary * pay_rm_emp_details.level/26) as basic_salary, (pay_billing_master.vda_salary * pay_rm_emp_details.level/26) as vda_salary, (pay_billing_master.other_allow * pay_rm_emp_details.level/26) as other_allow, (pay_billing_master.cca_salary * pay_rm_emp_details.level/26) as cca_salary, ((((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) * pay_rm_emp_details.level/26) AS 'sal_bonus', ((pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) * pay_rm_emp_details.level/26) AS 'sal_hra', (((pay_billing_master.sal_pf * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100))) / 100) * pay_rm_emp_details.level/26) AS 'sal_pf', (((pay_billing_master.sal_esic * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100))) / 100) * pay_rm_emp_details.level/26) AS 'sal_esic', (SELECT employee_contribution FROM pay_master_lwf WHERE pay_master_lwf.STATE_NAME =pay_billing_master.billing_state) AS 'lwf', IFNULL((SELECT MIN(SLAB_AMOUNT) FROM pay_pt_slab_master WHERE STATE_NAME = pay_billing_master.billing_state AND (pay_billing_master.basic_salary * pay_rm_emp_details.level/26) + (pay_billing_master.vda_salary * pay_rm_emp_details.level/26) + ((pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) * pay_rm_emp_details.level/26) + ((((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) * pay_rm_emp_details.level/26) + (pay_billing_master.other_allow * pay_rm_emp_details.level/26) + (pay_billing_master.cca_salary * pay_rm_emp_details.level/26) BETWEEN FROM_AMOUNT AND TO_AMOUNT AND (STR_TO_DATE('01/01/2018', '%d/%m/%Y') BETWEEN STR_TO_DATE(CONCAT('01/01/2018'), '%d/%m/%Y') AND STR_TO_DATE(CONCAT('01/01/2019'), '%d/%m/%Y'))), 0) AS 'PT' FROM pay_rm_emp_details INNER JOIN pay_company_master ON pay_rm_emp_details.comp_code = pay_company_master.comp_code INNER JOIN pay_billing_master ON pay_rm_emp_details.unit_code = pay_billing_master.billing_unit_code AND pay_rm_emp_details.comp_code = pay_billing_master.comp_code AND pay_rm_emp_details.Designation = pay_billing_master.Designation WHERE pay_rm_emp_details.id=" + id;
        //}

        ReportLoad(query, "Appointment_Letter", emp_name.ToUpper(), 2);
    }

    public void SendHtmlappointletterEmail(string id, string empName, string empEmailId, string empDesignation, string link_expire_date)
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

            crystalReport.Load(Server.MapPath("~/AppoimentLetter_new_" + empDesignation + ".rpt"));
            string header = null;
            string footer = null;
            header = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_header.png");
            footer = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer.png");
            crystalReport.DataDefinition.FormulaFields["header"].Text = @"'" + header + "'";
            crystalReport.DataDefinition.FormulaFields["footer"].Text = @"'" + footer + "'";

            string query = "SELECT pay_rm_emp_details.level as comp_code, UPPER(EMP_NAME) AS 'emp_name', DATE_FORMAT(pay_rm_emp_details.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', present_ADDRESS AS 'address', pay_rm_emp_details.Designation AS 'grade_code', pay_rm_emp_details.salary_amount AS 'SALARY_PER_MONTH', pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE, pay_rm_emp_details.CITY, pay_rm_emp_details.state_name AS 'STATE', pay_rm_emp_details.mob_no1 AS 'COMPANY_CONTACT_NO', DATE_FORMAT(NOW(), '%d/%m/%Y') AS 'System_Date', pay_billing_master.basic_salary, pay_billing_master.vda_salary, pay_billing_master.other_allow, pay_billing_master.cca_salary, (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) AS 'sal_bonus', (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) AS 'sal_hra', ((pay_billing_master.sal_pf * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100))) / 100) AS 'sal_pf', ((pay_billing_master.sal_esic * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100))) / 100) AS 'sal_esic', ifnull((SELECT employee_contribution FROM pay_master_lwf WHERE pay_master_lwf.STATE_NAME =pay_billing_master.billing_state), 0) AS 'lwf', IFNULL((SELECT MIN(SLAB_AMOUNT) FROM pay_pt_slab_master WHERE STATE_NAME = pay_billing_master.billing_state AND pay_billing_master.basic_salary + pay_billing_master.vda_salary + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + pay_billing_master.other_allow + pay_billing_master.cca_salary BETWEEN FROM_AMOUNT AND TO_AMOUNT AND (STR_TO_DATE('01/01/2018', '%d/%m/%Y') BETWEEN STR_TO_DATE(CONCAT('01/01/2018'), '%d/%m/%Y') AND STR_TO_DATE(CONCAT('01/01/2019'), '%d/%m/%Y'))), 0) AS 'PT' FROM pay_rm_emp_details INNER JOIN pay_company_master ON pay_rm_emp_details.comp_code = pay_company_master.comp_code INNER JOIN pay_billing_master ON pay_rm_emp_details.unit_code = pay_billing_master.billing_unit_code AND pay_rm_emp_details.comp_code = pay_billing_master.comp_code AND pay_rm_emp_details.Designation = pay_billing_master.Designation WHERE pay_rm_emp_details.id=" + id;
            //string query = "SELECT pay_rm_emp_details.comp_code, EMP_NAME, DATE_FORMAT(pay_rm_emp_details.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', present_ADDRESS as address, Designation as grade_code, pay_rm_emp_details.salary_amount as SALARY_PER_MONTH, pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE, pay_rm_emp_details.CITY, pay_rm_emp_details.state_name as STATE , pay_rm_emp_details.mob_no1 as COMPANY_CONTACT_NO, date_format(Now(),'%d/%m/%Y') AS 'System_Date' FROM pay_rm_emp_details INNER JOIN pay_company_master ON pay_rm_emp_details.comp_code = pay_company_master.comp_code  WHERE pay_rm_emp_details.id=" + id;
            //if (empDesignation.Equals("JSO"))
            //{
            //    query = "SELECT pay_rm_emp_details.comp_code, UPPER(EMP_NAME) AS 'emp_name', DATE_FORMAT(pay_rm_emp_details.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', present_ADDRESS AS 'address', pay_rm_emp_details.Designation AS 'grade_code', pay_rm_emp_details.salary_amount AS 'SALARY_PER_MONTH', pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE, pay_rm_emp_details.CITY, pay_rm_emp_details.state_name AS 'STATE', pay_rm_emp_details.mob_no1 AS 'COMPANY_CONTACT_NO', DATE_FORMAT(NOW(), '%d/%m/%Y') AS 'System_Date', (pay_billing_master.basic_salary * pay_rm_emp_details.level/26) as basic_salary, (pay_billing_master.vda_salary * pay_rm_emp_details.level/26) as vda_salary, (pay_billing_master.other_allow * pay_rm_emp_details.level/26) as other_allow, (pay_billing_master.cca_salary * pay_rm_emp_details.level/26) as cca_salary, ((((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) * pay_rm_emp_details.level/26) AS 'sal_bonus', ((pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) * pay_rm_emp_details.level/26) AS 'sal_hra', (((pay_billing_master.sal_pf * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100))) / 100) * pay_rm_emp_details.level/26) AS 'sal_pf', (((pay_billing_master.sal_esic * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100))) / 100) * pay_rm_emp_details.level/26) AS 'sal_esic', (SELECT employee_contribution FROM pay_master_lwf WHERE pay_master_lwf.STATE_NAME =pay_billing_master.billing_state) AS 'lwf', IFNULL((SELECT MIN(SLAB_AMOUNT) FROM pay_pt_slab_master WHERE STATE_NAME = pay_billing_master.billing_state AND (pay_billing_master.basic_salary * pay_rm_emp_details.level/26) + (pay_billing_master.vda_salary * pay_rm_emp_details.level/26) + ((pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) * pay_rm_emp_details.level/26) + ((((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) * pay_rm_emp_details.level/26) + (pay_billing_master.other_allow * pay_rm_emp_details.level/26) + (pay_billing_master.cca_salary * pay_rm_emp_details.level/26) BETWEEN FROM_AMOUNT AND TO_AMOUNT AND (STR_TO_DATE('01/01/2018', '%d/%m/%Y') BETWEEN STR_TO_DATE(CONCAT('01/01/2018'), '%d/%m/%Y') AND STR_TO_DATE(CONCAT('01/01/2019'), '%d/%m/%Y'))), 0) AS 'PT' FROM pay_rm_emp_details INNER JOIN pay_company_master ON pay_rm_emp_details.comp_code = pay_company_master.comp_code INNER JOIN pay_billing_master ON pay_rm_emp_details.unit_code = pay_billing_master.billing_unit_code AND pay_rm_emp_details.comp_code = pay_billing_master.comp_code AND pay_rm_emp_details.Designation = pay_billing_master.Designation WHERE pay_rm_emp_details.id=" + id;
            //}

            ///crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, false, "Offerletter");
            ReportLoad2(query, "Appointment_Letter", empName.ToUpper());

            // Response.End();

            // string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
            string body = "";


            // body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"><html xmlns=\"http://www.w3.org/1999/xhtml\"><head><title></title><style>.accept{padding:10px;text-align:left;width:100%;background-color:#090;color:#fff;font-size: 15px;font-weight: bold;}.accept:hover{background-color:#0c0;}button a{color: #fff;}.reject{padding:10px;text-align:left;width:100%;background-color:#f00;color:#fff;font-size: 15px;font-weight: bold;}.reject:hover{background-color:#900;}.table1 th td{border:1px solid #000;}</style></head><body><br/><br/><h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\"><b>Dear {UserName}, <p>Based on our discussion please find the letter of offer for the position of HA/ SO/ JSO attached herein for your kind perusal.<br /> We look forward to your kind acceptance of the same within 7 days from the receipt of this mail to help issue your letter of Appointment.<br /> Please click on the link below for providing us your confirmation.<br /></b></h2>    <br>    <table  align=\"left\" cellspacing=\"5\" cellpadding=\"10\" style = \"font-family:Arial;font-size:10pt;\"><tr><td align=\"left\" style=\"background-color:#090;\"><button class=\"accept\" ><a href=\"{accept_url}\" ><span>Accept Appointment</span></a></button></td><td align=\"left\" style=\"background-color:#f00;\"><button class=\"reject\" ><a href=\"{reject_url}\" ><span>Reject Appointment</span></a></button></td></tr></table> <p> Thanks & Regards <br /> IH&MS Team</body></html>";
            body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"><html xmlns=\"http://www.w3.org/1999/xhtml\"><head><title></title><style>.accept{padding:10px;text-align:left;width:100%;background-color:#090;color:#fff;font-size: 15px;font-weight: bold;}.accept:hover{background-color:#0c0;}button a{color: #fff;}.reject{padding:10px;text-align:left;width:100%;background-color:#f00;color:#fff;font-size: 15px;font-weight: bold;}.reject:hover{background-color:#900;}.table1 th td{border:1px solid #000;}</style></head><body><br/><br/><h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\"><p>Dear {UserName},</p> <p></p> <p>We are pleased to appoint you for the position " + (empDesignation.Equals("HA") ? "Health Associate" : (empDesignation.Equals("SO") ? "Sales Officer" : "Junior Sales Officer")) + ". Based on documents submitted and acceptance of your Offer letter please find attached the Appointment Letter attached herein for your kind perusal.</p> <p>For further process kindly provide your confirmation allowing us to send your Deployment Letter along with your Digital ID card.</p> <p><table  align=\"left\" cellspacing=\"5\" cellpadding=\"10\" style = \"font-family:Arial;font-size:10pt;\"><tr><td align=\"left\" style=\"background-color:#090;\"><button class=\"accept\" ><a href=\"{accept_url}\" ><span>Accept Appointment</span></a></button></td><td align=\"left\" style=\"background-color:#f00;\"><button class=\"reject\" ><a href=\"{reject_url}\" ><span>Reject Appointment</span></a></button></td></tr></table></p> <p>Looking forward to your On boarding at the given time and Wishing you all the Very Best for your Future.</p> <p></p> <p>Thanks and Regards</p> <p>Ms. Deepali Kakade<br /> +91 7276246202<br /> <b>Email ID:</b> supportdesk@ihmsindia.com<br /> <b>Immediate Reporting :</b> Ms. Rakshanda<br /> <b>Email ID :</b> account1@ihmsindia.com<br /> </p> </body> </html>";

            body = body.Replace("{accept_url}", d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id + "&B=Accept");//Change aspx file name here
            body = body.Replace("{reject_url}", d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id + "&B=Reject");//Change aspx file name here
            body = body.Replace("{UserName}", empName); // Employee Name here


            using (MailMessage mailMessage = new MailMessage())
            {
                mailMessage.From = new MailAddress(from_emailid);//from email id
                //mailMessage.From = new MailAddress("adminservices.pune@ihms.co.in");//from email id
                mailMessage.Subject = "Letter of Appointment for the post of " + empDesignation.ToUpper();
                mailMessage.Body = body;
                mailMessage.Attachments.Add(new Attachment(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Appointment_Letter_" + empName + ".pdf"));

                mailMessage.IsBodyHtml = true;
                //mailMessage.To.Add(new MailAddress("vinod@celtsoft.com"));//Change To email id here
                mailMessage.To.Add(new MailAddress(empEmailId.ToString()));//Change To email id here
                SmtpClient smtp = new SmtpClient("smtp.gmail.com");
                //smtp.Host = ConfigurationManager.AppSettings["Host"];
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
                //d.operation("update pay_rm_emp_details set send_email_flag ='1', last_updated = now() where id=" + id.ToString());
            }
        }
        catch (Exception ee)
        {
            throw ee;
        }
        finally
        {
            File.Delete(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Appointment_Letter_" + empName + ".pdf");
        }
    }

    private void ReportLoad2(string query, string downloadfilename, string emp_name)
    {
        try
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            MySqlCommand cmd = new MySqlCommand(query, d.con);
            d.con.Open();
            MySqlDataReader sda = cmd.ExecuteReader();
            dt.Constraints.Clear();
            dt.Load(sda);
            d.con.Close();

            crystalReport.SetDataSource(dt);
            crystalReport.Refresh();

            //crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, this.Response, true, downloadfilename);
            crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Appointment_Letter_" + emp_name + ".pdf");
        }
        catch (Exception ex)
        {
            Response.Write("<script language='javascript'>alert('" + Server.HtmlEncode(ex.Message) + "')</script>");
        }
        finally
        {
            d.con.Close();
            d1.con.Close();
            d.con1.Close();
        }
    }
    protected void lnk_edit_Command(object sender, CommandEventArgs e)
    {
        string id = e.CommandArgument.ToString();
        string targetURL = d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=IHMS" + id;
        //System.Diagnostics.Process.Start(targetURL);
        Response.Write("<script>window.open('" + targetURL + "');</script>");
    }

    protected void gv_process_gv_PreRender(object sender, EventArgs e)
    {
        try
        {
            process_gv.UseAccessibleHeader = false;
            process_gv.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }//vinod dont apply catch
    }
    // komal code 13-05-2021

    protected void emp_other1_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string emp_id = grdrow1.Cells[1].Text;

        // string image_id = commandArgs[0];

        string other1 = d.getsinglestring("select other1 from pay_rm_emp_details where id = " + emp_id);

        downloadfile(other1);
    }
    protected void emp_other2_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string emp_id = grdrow1.Cells[1].Text;

        // string image_id = commandArgs[0];

        string other2 = d.getsinglestring("select other2 from pay_rm_emp_details where id = " + emp_id);

        downloadfile(other2);
    }
    protected void emp_other3_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string emp_id = grdrow1.Cells[1].Text;

        // string image_id = commandArgs[0];

        string other3 = d.getsinglestring("select other3 from pay_rm_emp_details where id = " + emp_id);

        downloadfile(other3);
    }
    protected void emp_other4_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string emp_id = grdrow1.Cells[1].Text;

        // string image_id = commandArgs[0];

        string other4 = d.getsinglestring("select other4 from pay_rm_emp_details where id = " + emp_id);

        downloadfile(other4);
    }
    protected void dwn_admin_uploaded_pan_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string emp_id = grdrow1.Cells[1].Text;

        string admin_upload = d.getsinglestring("select admin_upload from pay_rm_emp_details where id = " + emp_id);

        downloadfile(admin_upload);
    }

    protected void process_gv_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.Equals("save"))
        {
            //GridView Row Index
            int rowIndex = int.Parse(e.CommandArgument.ToString().Trim());

            String id = process_gv.DataKeys[rowIndex].Values["id"].ToString().Trim();


            //File Upload Instance of the Current Row
            FileUpload fileUpload = (FileUpload)process_gv.Rows[rowIndex].FindControl("admin_upload");
            upload_files_material(fileUpload, id);
        }
    }
    private void upload_files_material(FileUpload file1, string id)
    {
        try { ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true); }
        catch { }
        // hidtab.Value = "6";
        if (!file1.HasFile)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please Select file first !!!')", true);
            gridview_approve_reject();
        }
        if (file1.HasFile)
        {
            string fileExt = System.IO.Path.GetExtension(file1.FileName);
            if (fileExt.ToUpper() == ".JPG" || fileExt.ToUpper() == ".PNG" || fileExt == ".PDF" || fileExt == ".pdf" || fileExt.ToUpper() == ".JPEG" || fileExt.ToUpper() == ".RAR" || fileExt.ToUpper() == ".ZIP")
            {
                string fileName = Path.GetFileName(file1.PostedFile.FileName);
                file1.PostedFile.SaveAs(Server.MapPath("~/EMP_Images/") + fileName);

                string new_file_name = id + fileExt;
                File.Copy(Server.MapPath("~/EMP_Images/") + fileName, Server.MapPath("~/EMP_Images/") + new_file_name, true);
                File.Delete(Server.MapPath("~/EMP_Images/") + fileName);

                int res = 0;

                res = d.operation("update pay_rm_emp_details set admin_upload = '" + new_file_name + "' where comp_code = '" + Session["comp_code"].ToString() + "' and id='" + id + "' ");

                if (res > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('File uploaded Succsefully !!!')", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('File Not Uploaded Succsefully !!!')", true);
                }

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please select only JPG ,PNG, ZIP,PDF,JPEG Files !!!')", true);
            }

            gridview_approve_reject();
        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Document !!')", true);
        }
    }
    protected void lnkView_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
        Session["Emp_code"] = grdrow.Cells[1].Text;
        Session["Conuter"] = "4";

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
    }
    protected void btn_daily_report_Click(object sender, EventArgs e)
    {
        int counter = 0;
        daily_report_fun(1);
    }
    public class MyTemplate1 : ITemplate
    {

        ListItemType type;
        LiteralControl lc;
        DataSet ds;
        int counter;
        //string status;
        //string manual_invoice_type;
        int i = 0;
        static int ctr;
        public MyTemplate1(ListItemType type, DataSet ds, int counter)
        {
            this.type = type;
            this.ds = ds;
            this.counter = counter;
            ctr = 0;
        }
        public void InstantiateIn(Control container)
        {

            switch (type)
            {
                case ListItemType.Header:
                    if (counter == 1)
                    {
                        lc = new LiteralControl("<table border=1><table border=1><th bgcolor=yellow colspan=27 align=center> Daily report </th><tr><th>SR. NO.</th><th>Zone</th><th>Zonal Name</th><th>Cluster Name</th><th>RM Name</th><th>RM Code</th><th>Location Code</th><th>SO/JSO Name</th><th>SO/JSO Code for HA</th><th>State Name</th><th>Branch Name</th><th>Employee Designation</th><th>Employee Name</th><th>Employee Code</th><th>Date Of Birth</th><th>Email ID</th><th>Present Address</th><th>PinCode</th><th>Mobile Number</th><th>Joining Date</th><th>Adhar Number</th><th>Pan Number</th><th>Remarks</th><th>Status</th><th>IHMS Approved Date</th><th>Emp Joined Date</th><th>Rejected Reason</th></tr>");
                    }
                    else if (counter == 2)
                    {
                        lc = new LiteralControl("<table border=1><table border=1><th bgcolor=yellow colspan=27 align=center> Daily report </th><tr><th>SR. NO.</th><th>Zone</th><th>Zonal Name</th><th>Cluster Name</th><th>RM Name</th><th>RM Code</th><th>Location Code</th><th>SO/JSO Name</th><th>SO/JSO Code for HA</th><th>State Name</th><th>Branch Name</th><th>Employee Designation</th><th>Employee Name</th><th>Employee Code</th><th>Date Of Birth</th><th>Email ID</th><th>Present Address</th><th>PinCode</th><th>Mobile Number</th><th>Joining Date</th><th>Adhar Number</th><th>Pan Number</th><th>Remarks</th><th>Status</th><th>IHMS Approved Date</th><th>Emp Joined Date</th><th>Rejected Reason</th></tr>");
                    }
                    break;
                case ListItemType.Item:
                    if (counter == 1)
                    {
                        lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["zone_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["zm_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["cluster_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["rm_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["rm_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["Client_branch_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["so_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["so_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["state_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["unit_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["designation"] + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["ha_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["date_of_birth"] + "</td><td>" + ds.Tables[0].Rows[ctr]["email_id"] + "</td><td>" + ds.Tables[0].Rows[ctr]["present_address"] + "</td><td>" + ds.Tables[0].Rows[ctr]["pin_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["mob_no1"] + "</td><td>" + ds.Tables[0].Rows[ctr]["joining_date"] + "</td><td>" + ds.Tables[0].Rows[ctr]["adhar_no"] + "</td><td>" + ds.Tables[0].Rows[ctr]["PAN_Number"] + "</td><td>" + ds.Tables[0].Rows[ctr]["status"] + "</td><td>" + ds.Tables[0].Rows[ctr]["Remark"] + "</td><td>" + ds.Tables[0].Rows[ctr]["IHMS_Approved_datetime"] + "</td><td>" + ds.Tables[0].Rows[ctr]["Employee_Joined_datetime"] + "</td><td>" + ds.Tables[0].Rows[ctr]["rejected_reason"] + "</td></tr>");
                    }
                    else if (counter == 2)
                    {
                        lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["zone_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["zm_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["cluster_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["rm_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["rm_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["Client_branch_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["so_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["so_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["state_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["unit_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["designation"] + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["ha_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["date_of_birth"] + "</td><td>" + ds.Tables[0].Rows[ctr]["email_id"] + "</td><td>" + ds.Tables[0].Rows[ctr]["present_address"] + "</td><td>" + ds.Tables[0].Rows[ctr]["pin_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["mob_no1"] + "</td><td>" + ds.Tables[0].Rows[ctr]["joining_date"] + "</td><td>" + ds.Tables[0].Rows[ctr]["adhar_no"] + "</td><td>" + ds.Tables[0].Rows[ctr]["PAN_Number"] + "</td><td>" + ds.Tables[0].Rows[ctr]["status"] + "</td><td>" + ds.Tables[0].Rows[ctr]["Remark"] + "</td><td>" + ds.Tables[0].Rows[ctr]["IHMS_Approved_datetime"] + "</td><td>" + ds.Tables[0].Rows[ctr]["Employee_Joined_datetime"] + "</td><td>" + ds.Tables[0].Rows[ctr]["rejected_reason"] + "</td></tr>");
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
    protected void lnk_delete_Command(object sender, CommandEventArgs e)
    {
        int result = 0;
        string emp_code = e.CommandArgument.ToString();


        result = d.operation("delete from pay_rm_emp_details  where id =" + emp_code);
        if (result > 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Employee Delete Successfully');", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Employee Not Delete');", true);
            return;
        }
    }
    protected void btn_full_daily_report_Click(object sender, EventArgs e)
    {
        daily_report_fun(2);
    }
    protected void daily_report_fun(int counter)
    {
        try
        {
            string sql = "";
            string where = "";
            string yesterdays_date = "";
            string where1 = "";
            if (ddl_kyc_type.SelectedValue != "Select")
            {


                if (ddl_kyc_type.SelectedValue == "IHMS Approved")
                {
                    where1 = " and send_email_flag ='3' ";
                }
                else if (ddl_kyc_type.SelectedValue == "Employee Joined")
                {
                    where1 = " and send_email_flag ='11' ";
                }
                else if (ddl_kyc_type.SelectedValue == "Emp Data Updated")
                {
                    where1 = " and send_email_flag='2' "; //and (send_email_flag !='1' && send_email_flag !='3')
                }
            }

            yesterdays_date = d.getsinglestring("SELECT DATE_FORMAT(DATE_SUB(curdate(), INTERVAL 1 DAY),'%Y-%d-%m')");
            if (counter == 1)
            {
                sql = "SELECT pay_rm_emp_details.id,pay_employee_master.emp_code,zonal_code,pay_cluster_details.cluster_name,pay_rm_details.rm_name,'' as 'Location code',b_rm_code as 'rm_code',(pay_employee_master.emp_name) AS 'so_name', (pay_employee_master.emp_code) AS 'so_code',(pay_rm_emp_details.emp_code) AS 'ha_code',pay_rm_emp_details.state_name,pay_unit_master.unit_name,pay_rm_emp_details.designation,pay_rm_emp_details.emp_code,CONCAT(COALESCE(pay_rm_emp_details.`emp_name`,''),' ',COALESCE(`middle_name`,''),' ',COALESCE(`last_name`,'')) as 'emp_name',pay_rm_emp_details.PAN_Number,email_id,present_address,pin_code,mob_no1,CASE WHEN send_email_flag = '0' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '1' THEN 'In Bucket of Employee' WHEN send_email_flag = '2' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '3' THEN 'In Bucket of Licesing Team' WHEN send_email_flag = '4' THEN 'In Bucket of Employee' WHEN send_email_flag = '5' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '6' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '7' THEN 'In Bucket of ZM' WHEN send_email_flag = '8' THEN 'In Bucket of BM' WHEN send_email_flag = '9' THEN 'In Bucket of Employee' WHEN send_email_flag = '10' THEN 'In Bucket of Employee' WHEN send_email_flag = '11' THEN 'Employee Joined' WHEN send_email_flag = '12' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '13' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '14' THEN 'In Bucket of Employee' WHEN send_email_flag = '15' THEN 'In Bucket of ZM' WHEN send_email_flag = '16' THEN 'In Bucket of IHMS Admin' END AS 'Status',CASE WHEN send_email_flag = '0' THEN 'Link Not Sent' WHEN send_email_flag = '1' THEN 'Link Sent' WHEN send_email_flag = '2' THEN 'Emp Data Updated' WHEN send_email_flag = '3' THEN 'IHMS Approved' WHEN send_email_flag = '4' THEN 'Offer Letter Sent' WHEN send_email_flag = '5' THEN 'Offer Letter Accepted' WHEN send_email_flag = '6' THEN 'Offer Letter Rejected' WHEN send_email_flag = '7' THEN 'ZM Approved' WHEN send_email_flag = '8' THEN 'ZM Rejected' WHEN send_email_flag = '9' THEN 'IH&MS Rejected' WHEN send_email_flag = '10' THEN 'Joining Letter Sent' WHEN send_email_flag = '11' THEN 'Employee Joined' WHEN send_email_flag = '12' THEN 'Appointment Letter Accepted' WHEN send_email_flag = '13' THEN 'Appointment Letter Rejected' WHEN send_email_flag = '14' THEN 'Appointment Letter Sent' WHEN send_email_flag = '15' THEN 'Approved by Licensing Team' WHEN send_email_flag = '16' THEN 'Rejected by Licensing Team' END AS 'Remark',Client_branch_code,date_of_birth,pay_rm_emp_details.JOINING_DATE,adhar_no,zone_name,IHMS_Approved_datetime,Employee_Joined_datetime, user_name AS 'zm_name',rejected_reason FROM pay_rm_emp_details INNER JOIN pay_unit_master ON pay_rm_emp_details.comp_code = pay_unit_master.comp_code AND pay_rm_emp_details.client_code = pay_unit_master.client_code AND pay_rm_emp_details.unit_code = pay_unit_master.unit_code LEFT OUTER JOIN pay_rm_details ON pay_rm_details.emp_code = pay_rm_emp_details.rm_code LEFT OUTER JOIN pay_cluster_details ON pay_cluster_details.cluster_code = pay_rm_emp_details.cluster_code LEFT JOIN pay_employee_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_rm_emp_details.client_code = pay_unit_master.client_code AND pay_employee_master.emp_code = pay_rm_emp_details.so_jso_code LEFT OUTER JOIN pay_user_master ON pay_user_master.comp_code = pay_rm_emp_details.comp_code AND pay_user_master.client_code = pay_rm_emp_details.client_code AND pay_user_master.client_zone = pay_rm_emp_details.zonal_code AND login_id LIKE 'ICZ%' WHERE pay_rm_emp_details.comp_code = '" + Session["comp_code"].ToString() + "' AND (send_email_flag != '0' && send_email_flag != 8) " + where1 + " and last_updated between str_to_date(' " + yesterdays_date + " 18:00:00','%Y-%d-%m %H:%i:%s') and now()  ORDER BY last_updated DESC";
            }
            else if (counter == 2)
            {
                sql = "SELECT pay_rm_emp_details.id,pay_employee_master.emp_code,zonal_code,pay_cluster_details.cluster_name,pay_rm_details.rm_name,'' as 'Location code',b_rm_code as 'rm_code',(pay_employee_master.emp_name) AS 'so_name',(pay_employee_master.emp_code) AS 'so_code',(pay_rm_emp_details.emp_code) AS 'ha_code',pay_rm_emp_details.state_name,pay_unit_master.unit_name,pay_rm_emp_details.designation,pay_rm_emp_details.emp_code,CONCAT(COALESCE(pay_rm_emp_details.`emp_name`,''),' ',COALESCE(`middle_name`,''),' ',COALESCE(`last_name`,'')) as 'emp_name',pay_rm_emp_details.PAN_Number,email_id,present_address,pin_code,mob_no1,CASE WHEN send_email_flag = '0' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '1' THEN 'In Bucket of Employee' WHEN send_email_flag = '2' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '3' THEN 'In Bucket of Licesing Team' WHEN send_email_flag = '4' THEN 'In Bucket of Employee' WHEN send_email_flag = '5' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '6' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '7' THEN 'In Bucket of ZM' WHEN send_email_flag = '8' THEN 'In Bucket of BM' WHEN send_email_flag = '9' THEN 'In Bucket of Employee' WHEN send_email_flag = '10' THEN 'In Bucket of Employee' WHEN send_email_flag = '11' THEN 'Employee Joined' WHEN send_email_flag = '12' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '13' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '14' THEN 'In Bucket of Employee' WHEN send_email_flag = '15' THEN 'In Bucket of ZM' WHEN send_email_flag = '16' THEN 'In Bucket of IHMS Admin' END AS 'Status',CASE WHEN send_email_flag = '0' THEN 'Link Not Sent' WHEN send_email_flag = '1' THEN 'Link Sent' WHEN send_email_flag = '2' THEN 'Emp Data Updated' WHEN send_email_flag = '3' THEN 'IHMS Approved' WHEN send_email_flag = '4' THEN 'Offer Letter Sent' WHEN send_email_flag = '5' THEN 'Offer Letter Accepted' WHEN send_email_flag = '6' THEN 'Offer Letter Rejected' WHEN send_email_flag = '7' THEN 'ZM Approved' WHEN send_email_flag = '8' THEN 'ZM Rejected' WHEN send_email_flag = '9' THEN 'IH&MS Rejected' WHEN send_email_flag = '10' THEN 'Joining Letter Sent' WHEN send_email_flag = '11' THEN 'Employee Joined' WHEN send_email_flag = '12' THEN 'Appointment Letter Accepted' WHEN send_email_flag = '13' THEN 'Appointment Letter Rejected' WHEN send_email_flag = '14' THEN 'Appointment Letter Sent' WHEN send_email_flag = '15' THEN 'Approved by Licensing Team' WHEN send_email_flag = '16' THEN 'Rejected by Licensing Team' END AS 'Remark',Client_branch_code,date_of_birth,date_format(pay_rm_emp_details.JOINING_DATE,'%d/%m/%Y') as 'JOINING_DATE',adhar_no,zone_name,IHMS_Approved_datetime,Employee_Joined_datetime, user_name AS 'zm_name',rejected_reason FROM pay_rm_emp_details INNER JOIN pay_unit_master ON pay_rm_emp_details.comp_code = pay_unit_master.comp_code AND pay_rm_emp_details.client_code = pay_unit_master.client_code AND pay_rm_emp_details.unit_code = pay_unit_master.unit_code LEFT OUTER JOIN pay_rm_details ON pay_rm_details.emp_code = pay_rm_emp_details.rm_code LEFT OUTER JOIN pay_cluster_details ON pay_cluster_details.cluster_code = pay_rm_emp_details.cluster_code LEFT JOIN pay_employee_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_rm_emp_details.client_code = pay_unit_master.client_code AND pay_employee_master.emp_code = pay_rm_emp_details.so_jso_code LEFT OUTER JOIN pay_user_master ON pay_user_master.comp_code = pay_rm_emp_details.comp_code AND pay_user_master.client_code = pay_rm_emp_details.client_code AND pay_user_master.client_zone = pay_rm_emp_details.zonal_code AND login_id LIKE 'ICZ%' WHERE pay_rm_emp_details.comp_code = '" + Session["comp_code"].ToString() + "' AND (send_email_flag != '0' && send_email_flag != 8) " + where1 + "  ORDER BY last_updated DESC";
            }
            MySqlDataAdapter adp1 = new MySqlDataAdapter(sql, d.con);
            DataSet ds = new DataSet();
            adp1.SelectCommand.CommandTimeout = 200;
            adp1.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {
                Response.Clear();
                Response.Buffer = true;
                if (counter == 1)
                {
                    Response.AddHeader("content-disposition", "attachment;filename=Daily_Report" + ".xls");
                }
                else if (counter == 2)
                {
                    Response.AddHeader("content-disposition", "attachment;filename=Daily_full_Report" + ".xls");
                }
                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                Repeater Repeater1 = new Repeater();
                Repeater1.DataSource = ds;
                Repeater1.HeaderTemplate = new MyTemplate1(ListItemType.Header, ds, counter);
                Repeater1.ItemTemplate = new MyTemplate1(ListItemType.Item, ds, counter);
                Repeater1.FooterTemplate = new MyTemplate1(ListItemType.Footer, null, counter);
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

}