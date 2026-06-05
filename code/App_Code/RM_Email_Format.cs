using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Mail;
using System.Web;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.IO;
using System.Web.UI;

/// <summary>
/// Summary description for RM_Email_Format
/// </summary>
public class RM_Email_Format
{
    DAL d = new DAL();
    DAL d1 = new DAL();
    ReportDocument crystalReport = new ReportDocument();
   public  string total_link_send = "";
	public RM_Email_Format()
	{
		
	}

    public string Id_As_Per_DOB(string comp_code)
    {
        MySqlCommand cmdmax = new MySqlCommand();
        string initcode = "";
        string returnEmployeeid = "";
        //
        try
        {
            cmdmax = new MySqlCommand("SELECT MAX(CAST(SUBSTRING(login_id, 4, length(emp_code)-3)+1 AS UNSIGNED)) FROM pay_user_master WHERE comp_code='C01' and login_id like '77778' ", d1.con1);
            initcode = "77778";
            d1.con1.Open();
            MySqlDataReader drmax = cmdmax.ExecuteReader();
            if (drmax.Read())
            {
                int max_empcode = int.Parse(drmax.GetValue(0).ToString());
                if (max_empcode >= 100 && max_empcode < 1000)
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
                returnEmployeeid = "77778000";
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

    public void SendHtmlFormattedEmail(string comp_code,string id, string empName, string empEmailId, string empDesignation, string link_expire_date)
    {
        string from_emailid = "", email_password = "";
        try
        {
            d.con.Open();
            MySqlCommand cmd = new MySqlCommand("select email_id,password from pay_client_master where comp_code='" + comp_code + "' and client_code='BJH' ", d.con);
            MySqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                from_emailid = dr.GetValue(0).ToString();
                email_password = dr.GetValue(1).ToString();
            }
            d.con.Close();
            if (from_emailid == "" || email_password == "")
            {
                // ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Mail Id and Password in Client Master.');", true);
                //return;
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
                body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"> <html xmlns=\"http://www.w3.org/1999/xhtml\"> <body> <h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\">Hello <b>{empName}</b>,<br /><br /> <h2 style = \"font-family:Arial;font-size:9pt; text-align:left;\">Request you to complete your joining formalities by using the below link. </h2><h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">{accept_url}   <h2 />   <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">We would like to have your response with in 7 (Seven) working Days.</h2> <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">Please feel free to contact us in case of any query/clarification.</h2 > <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >We are looking forward to have you in our team.</h2> <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >~Best regards,<br />IH & MS Support Desk <br /> +91 9518372849<br /> <b>Email ID:</b> supportdesk@ihmsindia.com<br /> <b>Immediate Reporting :</b> Support Co-ordinator <br /> <b>Email ID :</b> account1@ihmsindia.com<br />   </h2>  </body> </html>";

                body = body.Replace("{accept_url}", d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id);//Change aspx file name here
                body = body.Replace("{empName}", empName); // Employee Name here
            }
            else
            {
                body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"> <html xmlns=\"http://www.w3.org/1999/xhtml\"> <body> <h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\">Hello <b>{empName}</b>,<br /><br /> <h2 style = \"font-family:Arial;font-size:9pt; text-align:left;\">Request you to complete your joining formalities by using the below link. </h2><h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">{accept_url}   <h2 />   <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">We would like to have your response with in 7 (Seven) working Days.</h2> <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\">Please feel free to contact us in case of any query/clarification.</h2 > <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >We are looking forward to have you in our team.</h2> <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >~Best regards,<br />IH & MS Support Desk <br /> +91 9518372849<br /> <b>Email ID:</b> supportdesk@ihmsindia.com<br /> <b>Immediate Reporting :</b> Support Co-ordinator <br /> <b>Email ID :</b> account1@ihmsindia.com<br />   </h2>  </body> </html>";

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
                SmtpClient smtp = new SmtpClient();
                smtp.Host = ConfigurationManager.AppSettings["Host"];
                smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableSsl"]);
                System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
                NetworkCred.UserName = ConfigurationManager.AppSettings["UserName"];//from email id
                NetworkCred.Password = ConfigurationManager.AppSettings["Password"];//from email id password
                //NetworkCred.UserName = "adminservices.pune@ihms.co.in";//from email id
                //NetworkCred.Password = "pune@321";//from email id password
                smtp.UseDefaultCredentials = true;
                smtp.Credentials = NetworkCred;
                smtp.Port = int.Parse(ConfigurationManager.AppSettings["Port"]);
                smtp.Send(mailMessage);
                d.operation("update pay_rm_emp_details set send_email_flag ='1' where comp_code='" + comp_code + "' and emp_code='" + id.ToString() + "' and email_id='" + empEmailId.ToString() + "'");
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

    public void SendHtmlFormattedEmail(string id, string empName, string empEmailId, string empDesignation, string link_expire_date)
    {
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
                mailMessage.From = new MailAddress(ConfigurationManager.AppSettings["UserName"]);//from email id
                //mailMessage.From = new MailAddress("adminservices.pune@ihms.co.in");//from email id
                mailMessage.Subject = "IH&MS - Link in email to update your KYC Information";
                mailMessage.Body = body;
                mailMessage.IsBodyHtml = true;
                //mailMessage.To.Add(new MailAddress("vinod@celtsoft.com"));//Change To email id here
                mailMessage.To.Add(new MailAddress(empEmailId.ToString()));//Change To email id here
                SmtpClient smtp = new SmtpClient();
                smtp.Host = ConfigurationManager.AppSettings["Host"];
                smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableSsl"]);
                System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
                NetworkCred.UserName = ConfigurationManager.AppSettings["UserName"];//from email id
                NetworkCred.Password = ConfigurationManager.AppSettings["Password"];//from email id password
                //NetworkCred.UserName = "adminservices.pune@ihms.co.in";//from email id
                //NetworkCred.Password = "pune@321";//from email id password
                smtp.UseDefaultCredentials = true;
                smtp.Credentials = NetworkCred;
                smtp.Port = int.Parse(ConfigurationManager.AppSettings["Port"]);
                smtp.Send(mailMessage);
                d.operation("update pay_rm_emp_details set send_email_flag ='1', last_updated = now() where id=" + id.ToString());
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

    public string RM_Total_Link_Send(string comp_code,string rm_code) {

        string total_link_send = "SELECT rm_name,emp_name,mob_no2, case when send_email_flag = '1' then 'Link Send' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + rm_code + "' and send_email_flag = '1' and rejected_reason is null";
        return total_link_send;
    }

    public string RM_Employee_Data_Upload(string comp_code, string rm_code)
    {
        string employeeDataUpload="SELECT rm_name,emp_name,mob_no2, case when send_email_flag = '2' then 'Employee Data Uploaded'  end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + rm_code + "' and send_email_flag = '2'";
        return employeeDataUpload;
    
    }

    public string RM_Offer_letter_Send(string comp_code,string rm_code) {
        string offerLetterSend = "SELECT rm_name,emp_name,mob_no2, case when send_email_flag = '4' then 'Offer Letter Send' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + rm_code + "' and send_email_flag = '4'";
        return offerLetterSend;
    }

    public string RM_Offer_Letter_Accepted(string comp_code, string rm_code)
    {
        string Offer_Letter_Accepted = "SELECT rm_name,emp_name,mob_no2, case when send_email_flag = '3' then 'Offer Letter Accepted' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + rm_code + "' and send_email_flag = '3'";
        return Offer_Letter_Accepted;
    }

    public string RM_Offer_Letter_Rejected(string comp_code, string rm_code)
    {
        string Offer_Letter_Rejected = "SELECT rm_name,emp_name,mob_no2, case when send_email_flag = '1' then 'Offer Letter Rejected' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + rm_code + "' and send_email_flag = '1' and rejected_reason is not null";
        return Offer_Letter_Rejected;
    
    }

    public string RM_Joining_Pending(string comp_code, string rm_code){
        string Joining_Pending = "SELECT rm_name,emp_name,mob_no2, case when send_email_flag != '1' then 'Joining Pending' when send_email_flag != '3' then 'Joining Pending'   end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + rm_code + "' and (send_email_flag != '1' && send_email_flag != '3')";
    return Joining_Pending;
    }

    public string RM_Joining_Completed(string comp_code, string rm_code){
    string Joining_Completed="SELECT rm_name,emp_name,mob_no2, case when send_email_flag = '3' then 'Joining Completed' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + rm_code + "' and send_email_flag = '3'";
    return Joining_Completed;
    }

    public string RM_KYC_Rejected(string comp_code, string rm_code)
    {
        string KYC_Rejected = "SELECT rm_name,emp_name,mob_no2, rejected_by, case when send_email_flag = '1' then 'KYC Rejected' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + rm_code + "' and send_email_flag = '1' and rejected_reason is not null ";
        return KYC_Rejected;
    }
    public string status_text(string status)
    {
        if (status == "0")
        {
            return "Link Not Sent";
        }
        else if (status == "1")
        {
            return "Link Sent";
        }
        else if (status == "2")
        {
            return "Emp Data Updated";
        }
        else if (status == "3")
        {
            return "IHMS Approved";
        }
        else if (status == "4")
        {
            return "Offer Letter Sent";
        }
        else if (status == "5")
        {
            return "Offer Letter Accepted";
        }
        else if (status == "6")
        {
            return "Offer Letter Rejected";
        }
        else if (status == "7")
        {
            return "ZM Approved";
        }
        else if (status == "8")
        {
            return "ZM Rejected";
        }
        else if (status == "9")
        {
            return "IH&MS Rejected";
        }
        else if (status == "10")
        {
            return "Joining Letter Sent";
        }
        else if (status == "11")
        {
            return "Employee Joined";
        }
        else if (status == "12")
        {
            return "Appointment Letter Accepted";
        }
        else if (status == "13")
        {
            return "Appointment Letter Rejected";
        }
        else if (status == "14")
        {
           return "Appointment Letter Sent";
        }
        else if (status == "15")
        {
            return "Approved by Licensing Team";
        }
        else if (status == "16")
        {
            return "Rejected by Licensing Team";
        }

        return "";
    }

    private void ReportLoad(string query, string downloadfilename, string emp_name, string path)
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
            crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, System.IO.Path.Combine(path, "Downloads\\") + "Offer_Letter_" + emp_name + ".pdf");
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            d.con.Close();
            d1.con.Close();
            d.con1.Close();
        }
    }
    public string send_offer_letter(string id, string empName, string empEmailId, string empDesignation, string link_expire_date, string comp_code, string client_code, string path,string rpt_path)
    {
        string from_emailid = "", email_password = "";
        try
        {
            d.con.Open();
            MySqlCommand cmd = new MySqlCommand("select email_id,password from pay_client_master where comp_code='" + comp_code  + "' and client_code='" + client_code + "' ", d.con);

            MySqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                from_emailid = dr.GetValue(0).ToString();
                email_password = dr.GetValue(1).ToString();
            }
            d.con.Close();
            if (from_emailid == "" || email_password == "")
            {
                return "M0001";
            }

            crystalReport.Load(rpt_path);
            string header = null;
            string footer = null;
            //string stamp = null;
            header = System.IO.Path.Combine(path, "Images\\C01_header.png");
            footer = System.IO.Path.Combine(path, "Images\\C01_footer.png");
            //stamp = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_stamp.jpg");
            crystalReport.DataDefinition.FormulaFields["header"].Text = @"'" + header + "'";
            crystalReport.DataDefinition.FormulaFields["footer"].Text = @"'" + footer + "'";
            // crystalReport.DataDefinition.FormulaFields["stamp"].Text = @"'" + stamp + "'";
            string query = "SELECT pay_rm_emp_details.level as comp_code, UPPER(EMP_NAME) AS 'emp_name', DATE_FORMAT(pay_rm_emp_details.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', present_ADDRESS AS 'address', pay_rm_emp_details.Designation AS 'grade_code', pay_rm_emp_details.salary_amount AS 'SALARY_PER_MONTH', pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE, pay_rm_emp_details.CITY, pay_rm_emp_details.state_name AS 'STATE', pay_rm_emp_details.mob_no1 AS 'COMPANY_CONTACT_NO', DATE_FORMAT(NOW(), '%d/%m/%Y') AS 'System_Date', pay_billing_master.basic_salary, pay_billing_master.vda_salary, pay_billing_master.other_allow, pay_billing_master.cca_salary, (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) AS 'sal_bonus', (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) AS 'sal_hra', ((pay_billing_master.sal_pf * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100))) / 100) AS 'sal_pf', ((pay_billing_master.sal_esic * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100))) / 100) AS 'sal_esic', ifnull((SELECT employee_contribution FROM pay_master_lwf WHERE pay_master_lwf.STATE_NAME =pay_billing_master.billing_state), 0) AS 'lwf', IFNULL((SELECT MIN(SLAB_AMOUNT) FROM pay_pt_slab_master WHERE STATE_NAME = pay_billing_master.billing_state AND pay_billing_master.basic_salary + pay_billing_master.vda_salary + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + pay_billing_master.other_allow + pay_billing_master.cca_salary BETWEEN FROM_AMOUNT AND TO_AMOUNT AND (STR_TO_DATE('01/01/2018', '%d/%m/%Y') BETWEEN STR_TO_DATE(CONCAT('01/01/2018'), '%d/%m/%Y') AND STR_TO_DATE(CONCAT('01/01/2019'), '%d/%m/%Y'))), 0) AS 'PT' FROM pay_rm_emp_details INNER JOIN pay_company_master ON pay_rm_emp_details.comp_code = pay_company_master.comp_code INNER JOIN pay_billing_master ON pay_rm_emp_details.unit_code = pay_billing_master.billing_unit_code AND pay_rm_emp_details.comp_code = pay_billing_master.comp_code AND pay_rm_emp_details.Designation = pay_billing_master.Designation WHERE pay_rm_emp_details.id=" + id;
            //string query = "SELECT pay_rm_emp_details.comp_code, EMP_NAME, DATE_FORMAT(pay_rm_emp_details.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', present_ADDRESS as address, Designation as grade_code, pay_rm_emp_details.salary_amount as SALARY_PER_MONTH, pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE, pay_rm_emp_details.CITY, pay_rm_emp_details.state_name as STATE , pay_rm_emp_details.mob_no1 as COMPANY_CONTACT_NO, date_format(Now(),'%d/%m/%Y') AS 'System_Date' FROM pay_rm_emp_details INNER JOIN pay_company_master ON pay_rm_emp_details.comp_code = pay_company_master.comp_code  WHERE pay_rm_emp_details.id=" + id;
            //if (empDesignation.Equals("JSO"))
            //{
            //    query = "SELECT pay_rm_emp_details.comp_code, UPPER(EMP_NAME) AS 'emp_name', DATE_FORMAT(pay_rm_emp_details.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', present_ADDRESS AS 'address', pay_rm_emp_details.Designation AS 'grade_code', pay_rm_emp_details.salary_amount AS 'SALARY_PER_MONTH', pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE, pay_rm_emp_details.CITY, pay_rm_emp_details.state_name AS 'STATE', pay_rm_emp_details.mob_no1 AS 'COMPANY_CONTACT_NO', DATE_FORMAT(NOW(), '%d/%m/%Y') AS 'System_Date', (pay_billing_master.basic_salary * pay_rm_emp_details.level/26) as basic_salary, (pay_billing_master.vda_salary * pay_rm_emp_details.level/26) as vda_salary, (pay_billing_master.other_allow * pay_rm_emp_details.level/26) as other_allow, (pay_billing_master.cca_salary * pay_rm_emp_details.level/26) as cca_salary, ((((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) * pay_rm_emp_details.level/26) AS 'sal_bonus', ((pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) * pay_rm_emp_details.level/26) AS 'sal_hra', (((pay_billing_master.sal_pf * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100))) / 100) * pay_rm_emp_details.level/26) AS 'sal_pf', (((pay_billing_master.sal_esic * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100))) / 100) * pay_rm_emp_details.level/26) AS 'sal_esic', (SELECT employee_contribution FROM pay_master_lwf WHERE pay_master_lwf.STATE_NAME =pay_billing_master.billing_state) AS 'lwf', IFNULL((SELECT MIN(SLAB_AMOUNT) FROM pay_pt_slab_master WHERE STATE_NAME = pay_billing_master.billing_state AND (pay_billing_master.basic_salary * pay_rm_emp_details.level/26) + (pay_billing_master.vda_salary * pay_rm_emp_details.level/26) + ((pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) * pay_rm_emp_details.level/26) + ((((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) * pay_rm_emp_details.level/26) + (pay_billing_master.other_allow * pay_rm_emp_details.level/26) + (pay_billing_master.cca_salary * pay_rm_emp_details.level/26) BETWEEN FROM_AMOUNT AND TO_AMOUNT AND (STR_TO_DATE('01/01/2018', '%d/%m/%Y') BETWEEN STR_TO_DATE(CONCAT('01/01/2018'), '%d/%m/%Y') AND STR_TO_DATE(CONCAT('01/01/2019'), '%d/%m/%Y'))), 0) AS 'PT' FROM pay_rm_emp_details INNER JOIN pay_company_master ON pay_rm_emp_details.comp_code = pay_company_master.comp_code INNER JOIN pay_billing_master ON pay_rm_emp_details.unit_code = pay_billing_master.billing_unit_code AND pay_rm_emp_details.comp_code = pay_billing_master.comp_code AND pay_rm_emp_details.Designation = pay_billing_master.Designation WHERE pay_rm_emp_details.id=" + id;
            //}

            ///crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, false, "Offerletter");
            ReportLoad(query, "OFFER_LETTER", empName.ToUpper(),path);

            // Response.End();

            // string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
            string body = "";


            // body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"><html xmlns=\"http://www.w3.org/1999/xhtml\"><head><title></title><style>.accept{padding:10px;text-align:left;width:100%;background-color:#090;color:#fff;font-size: 15px;font-weight: bold;}.accept:hover{background-color:#0c0;}button a{color: #fff;}.reject{padding:10px;text-align:left;width:100%;background-color:#f00;color:#fff;font-size: 15px;font-weight: bold;}.reject:hover{background-color:#900;}.table1 th td{border:1px solid #000;}</style></head><body><br/><br/><h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\"><b>Dear {UserName}, <p>Based on our discussion please find the letter of offer for the position of HA/ SO/ JSO attached herein for your kind perusal.<br /> We look forward to your kind acceptance of the same within 7 days from the receipt of this mail to help issue your letter of Appointment.<br /> Please click on the link below for providing us your confirmation.<br /></b></h2>    <br>    <table  align=\"left\" cellspacing=\"5\" cellpadding=\"10\" style = \"font-family:Arial;font-size:10pt;\"><tr><td align=\"left\" style=\"background-color:#090;\"><button class=\"accept\" ><a href=\"{accept_url}\" ><span>Accept Offer</span></a></button></td><td align=\"left\" style=\"background-color:#f00;\"><button class=\"reject\" ><a href=\"{reject_url}\" ><span>Reject Offer</span></a></button></td></tr></table> <p> Thanks & Regards <br /> IH&MS Team</body></html>";
            body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"><html xmlns=\"http://www.w3.org/1999/xhtml\"><head><title></title><style>.accept{padding:10px;text-align:left;width:100%;background-color:#090;color:#fff;font-size: 15px;font-weight: bold;}.accept:hover{background-color:#0c0;}button a{color: #fff;}.reject{padding:10px;text-align:left;width:100%;background-color:#f00;color:#fff;font-size: 15px;font-weight: bold;}.reject:hover{background-color:#900;}.table1 th td{border:1px solid #000;}</style></head><body><br/><br/><h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\"><p>Dear {UserName},</p><p></p><p>Based on our discussion please find the letter of Offer for the position of " + (empDesignation.Equals("HA") ? "Health Associate" : (empDesignation.Equals("SO") ? "Sales Officer" : "Junior Sales Officer")) + " attached herein for your kind perusal. <br />We look forward to your kind acceptance of the same within 7 days from the receipt of this mail to help us issue your letter of Appointment.</p><p>Please click on the link below for providing us your confirmation.</p><p><br><table  align=\"left\" cellspacing=\"5\" cellpadding=\"10\" style = \"font-family:Arial;font-size:10pt;\"><tr><td align=\"left\" style=\"background-color:#090;\"><button class=\"accept\" ><a href=\"{accept_url}\" ><span>Accept Offer</span></a></button></td><td align=\"left\" style=\"background-color:#f00;\"><button class=\"reject\" ><a href=\"{reject_url}\" ><span>Reject Offer</span></a></button></td></tr></table></p><p>Thanks &amp; Regards</p><p>IH & MS Support Desk <br /> +91 9518372849<br /> <b>Email ID:</b> supportdesk@ihmsindia.com<br /> <b>Immediate Reporting :</b> Support Co-Ordinator<br /> <b>Email ID :</b> account1@ihmsindia.com<br /> </p></body></html>";
            body = body.Replace("{accept_url}", d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id + "&B=Accept");//Change aspx file name here
            body = body.Replace("{reject_url}", d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id + "&B=Reject");//Change aspx file name here
            body = body.Replace("{UserName}", empName); // Employee Name here


            using (MailMessage mailMessage = new MailMessage())
            {
                mailMessage.From = new MailAddress(from_emailid);//from email id
                //mailMessage.From = new MailAddress("adminservices.pune@ihms.co.in");//from email id
                mailMessage.Subject = "Offer for the post of " + empDesignation.ToUpper();
                mailMessage.Body = body;
                mailMessage.Attachments.Add(new Attachment(System.IO.Path.Combine(path, "Downloads\\") + "Offer_Letter_" + empName + ".pdf"));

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
            return "T0001";
        }
        catch (Exception ee)
        {
            throw ee;
        }
        finally
        {
            File.Delete(System.IO.Path.Combine(path, "Downloads\\") + "Offer_Letter_" + empName.ToUpper() + ".pdf");
        }
    }

    public string SenduserpasswordEmail(string login_id, string empName, string password, string empEmailId, string designation1, string client_name, string location, string comp_code, string client_code, string rpt_path,string path)
    {
        string from_emailid = "", email_password = "";
        try
        {
            d.con.Open();
            MySqlCommand cmd = new MySqlCommand("select email_id,password from pay_client_master where comp_code='" + comp_code + "' and client_code='" + client_code + "' ", d.con);
            MySqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                from_emailid = dr.GetValue(0).ToString();
                email_password = dr.GetValue(1).ToString();
            }
            d.con.Close();
            if (from_emailid == "" || email_password == "")
            {
                return "M0001";
            }
        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }

        crystalReport.Load(rpt_path);

        string header = null;
        string footer = null;
        header = System.IO.Path.Combine(path, "Images\\C01_header.png");
        footer = System.IO.Path.Combine(path, "Images\\C01_footer.png");
        crystalReport.DataDefinition.FormulaFields["header"].Text = @"'" + header + "'";
        crystalReport.DataDefinition.FormulaFields["footer"].Text = @"'" + footer + "'";


        string query = "SELECT emp_code AS 'id', EMP_NAME, DATE_FORMAT(JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', grade_code AS 'GRADE_CODE', concat(emp_current_city,' , ',emp_current_state) AS 'address', pay_unit_master.unit_city AS 'CITY1', pay_unit_master.state_name as state1, ctc_per_month AS 'salary_per_month', pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_CONTACT_NO, pay_company_master.COMPANY_WEBSITE, emp_current_city AS 'ADDRESS1', pay_billing_master.basic_salary, pay_billing_master.vda_salary, pay_billing_master.other_allow,pay_billing_master.cca_salary, (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) AS 'sal_bonus', (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) AS 'sal_hra', ((pay_billing_master.sal_pf * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100))) / 100) AS 'sal_pf', ((pay_billing_master.sal_esic * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100))) / 100) AS 'sal_esic', (SELECT employee_contribution FROM pay_master_lwf WHERE pay_master_lwf.STATE_NAME = pay_billing_master.billing_state) AS 'lwf', IFNULL((SELECT MIN(SLAB_AMOUNT) FROM pay_pt_slab_master WHERE STATE_NAME = pay_billing_master.billing_state AND pay_billing_master.basic_salary + pay_billing_master.vda_salary + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + pay_billing_master.other_allow + pay_billing_master.cca_salary BETWEEN FROM_AMOUNT AND TO_AMOUNT AND (STR_TO_DATE('01/01/2018', '%d/%m/%Y') BETWEEN STR_TO_DATE(CONCAT('01/01/2018'), '%d/%m/%Y') AND STR_TO_DATE(CONCAT('01/01/2019'), '%d/%m/%Y'))), 0) AS 'PT' FROM pay_employee_master INNER JOIN pay_company_master ON pay_employee_master.comp_code = pay_company_master.comp_code inner join pay_billing_master on pay_employee_master.unit_code = pay_billing_master.billing_unit_code and pay_employee_master.comp_code = pay_billing_master.comp_code and pay_employee_master.grade_code = pay_billing_master.Designation inner join pay_unit_master on pay_employee_master.comp_code = pay_unit_master.comp_code and pay_employee_master.unit_code = pay_unit_master.unit_code where pay_employee_master.emp_code='" + login_id + "'";

        //string query = "SELECT pay_rm_emp_details.comp_code, upper(EMP_NAME) as emp_name, DATE_FORMAT(pay_rm_emp_details.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', present_ADDRESS AS 'address', pay_rm_emp_details.Designation AS 'grade_code', pay_rm_emp_details.salary_amount AS 'SALARY_PER_MONTH', pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE, pay_rm_emp_details.CITY, pay_rm_emp_details.state_name AS 'STATE', pay_rm_emp_details.mob_no1 AS 'COMPANY_CONTACT_NO', DATE_FORMAT(NOW(), '%d/%m/%Y') AS 'System_Date', pay_billing_master.basic_salary, pay_billing_master.vda_salary, pay_billing_master.other_allow,pay_billing_master.cca_salary, ((pay_billing_master.basic_salary * pay_billing_master.sal_bonus)/100) as sal_bonus, ((pay_billing_master.hra_percent_salary * pay_billing_master.basic_salary)/100) as sal_hra, ((pay_billing_master.sal_pf * pay_billing_master.basic_salary)/100) as sal_pf, ((pay_billing_master.sal_esic * pay_billing_master.basic_salary)/100) as sal_esic, vda as lwf, vda as pt FROM pay_rm_emp_details INNER JOIN pay_company_master ON pay_rm_emp_details.comp_code = pay_company_master.comp_code inner join pay_billing_master on pay_rm_emp_details.unit_code = pay_billing_master.billing_unit_code and pay_rm_emp_details.comp_code = pay_billing_master.comp_code and pay_rm_emp_details.Designation = pay_billing_master.Designation WHERE pay_rm_emp_details.id=" + login_id;
        ReportLoad(query, "Deployment_Letter", empName, 1,path);

        try
        {
            //string body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"> <html xmlns=\"http://www.w3.org/1999/xhtml\"> <body> <h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\">Dear <b>{empName}</b>,<br /><br /> <h2 style = \"font-family:Arial;font-size:9pt; text-align:left;\">Please find below your login credentials of IH&MS portal.</h2><br /> <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\"><b><table><tr><td>Link (URL)</td><td>" + ConfigurationManager.AppSettings["URL"] + "</td></tr><tr><td>Login Id</td><td>" + login_id + "</td></tr><tr><td>Password</td><td>" + password + "</td></tr></table></b> <br />Please feel free to contact us in case of any query/clarification.</h2 ><br/><br/><h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >~Best regards,<br />IHMS Team<br />  </h2>  </body> </html>";

            string body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"><html xmlns=\"http://www.w3.org/1999/xhtml\"> <head> </head> <body> <p>Dear {empName},</p> <p></p> <p>We Welcome you on Board to work as " + (designation1.Equals("HA") ? "Health Associate" : (designation1.Equals("SO") ? "Sales Officer" : "Junior Sales Officer")) + " for our esteemed Client " + client_name + " at " + location + " location.</p> <p>We are happy to share you with your letter of Deployment and Digital ID card along with your user ID and Password.</p> <p> </p> <p></p> <p>User ID : " + login_id + "</p> <p>Password : " + password + "</p> <p></p> <p>Please open the following link for signing in with the above user ID and Password.</p> <p>Link : " + ConfigurationManager.AppSettings["URL"] + "</p> <p>Wishing you all the very Best for your future.</p> <p></p> <p>(Incase of any challenges in logging into your account kindly contact IH & MS Support Desk at +91 9518372849 or mail us at <asupportdesk@ihmsindia.com)</p> <p></p> <p>Thanks and Regards</p> <p>IH & MS Support Desk <br /> +91 9518372849<br /> <b>Email ID:</b> supportdesk@ihmsindia.com<br /> <b>Immediate Reporting :</b> Support Co-ordinator<br /> <b>Email ID :</b> account1@ihmsindia.com<br /> </p> </body> </html>";
            if (designation1 == "HA")
            {
                body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"><html xmlns=\"http://www.w3.org/1999/xhtml\"> <head> </head> <body> <p>Dear {empName},</p> <p></p> <p>We Welcome you on Board to work as " + (designation1.Equals("HA") ? "Health Associate" : (designation1.Equals("SO") ? "Sales Officer" : "Junior Sales Officer")) + " for our esteemed Client " + client_name + " at " + location + " location.</p> <p>We are happy to share you with your letter of Deployment and Digital ID card.</p> <p> </p> <p>Wishing you all the very Best for your future.</p> <p></p> <p>(Incase of any challenges in logging into your account kindly contact IH & MS Support Desk at +91 9518372849<br /> or mail us at <asupportdesk@ihmsindia.com)</p> <p></p> <p>Thanks and Regards</p> <p>IH & MS Support Desk <br /> +91 9518372849<br /> <b>Email ID:</b> supportdesk@ihmsindia.com<br /> <b>Immediate Reporting :</b> Support Co-ordinator<br /> <b>Email ID :</b> account1@ihmsindia.com<br /> </p> </body> </html>";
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
                mailMessage.Attachments.Add(new Attachment(System.IO.Path.Combine(path, "Downloads\\") + "Deployment_Letter_" + empName + ".pdf"));
                mailMessage.Attachments.Add(new Attachment(System.IO.Path.Combine(path, "Downloads\\") + "ID_Card_" + empName + ".pdf"));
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
            File.Delete(System.IO.Path.Combine(path, "Downloads\\") + "Deployment_Letter_" + empName + ".pdf");
            File.Delete(System.IO.Path.Combine(path, "Downloads\\") + "ID_Card_" + empName + ".pdf");
        }
        return "1";
    }
    private void ReportLoad(string query, string downloadfilename, string emp_name, int cnt,string path)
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
                crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, System.IO.Path.Combine(path, "Downloads\\") + "Deployment_Letter_" + emp_name + ".pdf");
            }
            else if (cnt == 2)
            {
                //crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, HttpContext.Current.Response, true, "Appointment_Letter_" + emp_name + ".pdf");
            }
        }
        catch (Exception ex)
        {
            throw ex;
            //Response.Write("<script language='javascript'>alert('" + Server.HtmlEncode(ex.Message) + "')</script>");
        }
        finally
        {
            d.con.Close();
            d1.con.Close();
            d.con1.Close();
        }
    }

    public string appt_letter_query(string id)
    { 
    return "SELECT pay_rm_emp_details.level as comp_code, UPPER(EMP_NAME) AS 'emp_name', DATE_FORMAT(pay_rm_emp_details.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', present_ADDRESS AS 'address', pay_rm_emp_details.Designation AS 'grade_code', pay_rm_emp_details.salary_amount AS 'SALARY_PER_MONTH', pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE, pay_rm_emp_details.CITY, pay_rm_emp_details.state_name AS 'STATE', pay_rm_emp_details.mob_no1 AS 'COMPANY_CONTACT_NO', DATE_FORMAT(NOW(), '%d/%m/%Y') AS 'System_Date', pay_billing_master.basic_salary, pay_billing_master.vda_salary, pay_billing_master.other_allow, pay_billing_master.cca_salary, (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) AS 'sal_bonus', (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) AS 'sal_hra', ((pay_billing_master.sal_pf * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100))) / 100) AS 'sal_pf', ((pay_billing_master.sal_esic * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100))) / 100) AS 'sal_esic', IFNULL((SELECT employee_contribution FROM pay_master_lwf WHERE pay_master_lwf.STATE_NAME =pay_billing_master.billing_state),0) AS 'lwf', IFNULL((SELECT MIN(SLAB_AMOUNT) FROM pay_pt_slab_master WHERE STATE_NAME = pay_billing_master.billing_state AND pay_billing_master.basic_salary + pay_billing_master.vda_salary + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + pay_billing_master.other_allow + pay_billing_master.cca_salary BETWEEN FROM_AMOUNT AND TO_AMOUNT AND (STR_TO_DATE('01/01/2018', '%d/%m/%Y') BETWEEN STR_TO_DATE(CONCAT('01/01/2018'), '%d/%m/%Y') AND STR_TO_DATE(CONCAT('01/01/2019'), '%d/%m/%Y'))), 0) AS 'PT' FROM pay_rm_emp_details INNER JOIN pay_company_master ON pay_rm_emp_details.comp_code = pay_company_master.comp_code INNER JOIN pay_billing_master ON pay_rm_emp_details.unit_code = pay_billing_master.billing_unit_code AND pay_rm_emp_details.comp_code = pay_billing_master.comp_code AND pay_rm_emp_details.Designation = pay_billing_master.Designation WHERE pay_rm_emp_details.id=" + id;
    }

    public string SendHtmlappointletterEmail(string id, string empName, string empEmailId, string empDesignation, string comp_code, string client_code, string rpt_name, string path)
    {
        string from_emailid = "", email_password = "";
        try
        {
            d.con.Open();
            MySqlCommand cmd = new MySqlCommand("select email_id,password from pay_client_master where comp_code='" + comp_code + "' and client_code='" + client_code + "' ", d.con);
            MySqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                from_emailid = dr.GetValue(0).ToString();
                email_password = dr.GetValue(1).ToString();
            }
            d.con.Close();
            if (from_emailid == "" || email_password == "")
            {
                return "M0001";
            }
        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }

        try
        {

            crystalReport.Load(rpt_name);
            string header = null;
            string footer = null;
            header = System.IO.Path.Combine(path, "Images\\C01_header.png");
            footer = System.IO.Path.Combine(path, "Images\\C01_footer.png");
            crystalReport.DataDefinition.FormulaFields["header"].Text = @"'" + header + "'";
            crystalReport.DataDefinition.FormulaFields["footer"].Text = @"'" + footer + "'";

            string query = "SELECT pay_rm_emp_details.level as comp_code, UPPER(EMP_NAME) AS 'emp_name', DATE_FORMAT(pay_rm_emp_details.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', present_ADDRESS AS 'address', pay_rm_emp_details.Designation AS 'grade_code', pay_rm_emp_details.salary_amount AS 'SALARY_PER_MONTH', pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE, pay_rm_emp_details.CITY, pay_rm_emp_details.state_name AS 'STATE', pay_rm_emp_details.mob_no1 AS 'COMPANY_CONTACT_NO', DATE_FORMAT(NOW(), '%d/%m/%Y') AS 'System_Date', pay_billing_master.basic_salary, pay_billing_master.vda_salary, pay_billing_master.other_allow, pay_billing_master.cca_salary, (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) AS 'sal_bonus', (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) AS 'sal_hra', ((pay_billing_master.sal_pf * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100))) / 100) AS 'sal_pf', ((pay_billing_master.sal_esic * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100))) / 100) AS 'sal_esic', ifnull((SELECT employee_contribution FROM pay_master_lwf WHERE pay_master_lwf.STATE_NAME =pay_billing_master.billing_state), 0) AS 'lwf', IFNULL((SELECT MIN(SLAB_AMOUNT) FROM pay_pt_slab_master WHERE STATE_NAME = pay_billing_master.billing_state AND pay_billing_master.basic_salary + pay_billing_master.vda_salary + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + pay_billing_master.other_allow + pay_billing_master.cca_salary BETWEEN FROM_AMOUNT AND TO_AMOUNT AND (STR_TO_DATE('01/01/2018', '%d/%m/%Y') BETWEEN STR_TO_DATE(CONCAT('01/01/2018'), '%d/%m/%Y') AND STR_TO_DATE(CONCAT('01/01/2019'), '%d/%m/%Y'))), 0) AS 'PT' FROM pay_rm_emp_details INNER JOIN pay_company_master ON pay_rm_emp_details.comp_code = pay_company_master.comp_code INNER JOIN pay_billing_master ON pay_rm_emp_details.unit_code = pay_billing_master.billing_unit_code AND pay_rm_emp_details.comp_code = pay_billing_master.comp_code AND pay_rm_emp_details.Designation = pay_billing_master.Designation WHERE pay_rm_emp_details.id=" + id;
            //string query = "SELECT pay_rm_emp_details.comp_code, EMP_NAME, DATE_FORMAT(pay_rm_emp_details.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', present_ADDRESS as address, Designation as grade_code, pay_rm_emp_details.salary_amount as SALARY_PER_MONTH, pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE, pay_rm_emp_details.CITY, pay_rm_emp_details.state_name as STATE , pay_rm_emp_details.mob_no1 as COMPANY_CONTACT_NO, date_format(Now(),'%d/%m/%Y') AS 'System_Date' FROM pay_rm_emp_details INNER JOIN pay_company_master ON pay_rm_emp_details.comp_code = pay_company_master.comp_code  WHERE pay_rm_emp_details.id=" + id;
            //if (empDesignation.Equals("JSO"))
            //{
            //    query = "SELECT pay_rm_emp_details.comp_code, UPPER(EMP_NAME) AS 'emp_name', DATE_FORMAT(pay_rm_emp_details.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', present_ADDRESS AS 'address', pay_rm_emp_details.Designation AS 'grade_code', pay_rm_emp_details.salary_amount AS 'SALARY_PER_MONTH', pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE, pay_rm_emp_details.CITY, pay_rm_emp_details.state_name AS 'STATE', pay_rm_emp_details.mob_no1 AS 'COMPANY_CONTACT_NO', DATE_FORMAT(NOW(), '%d/%m/%Y') AS 'System_Date', (pay_billing_master.basic_salary * pay_rm_emp_details.level/26) as basic_salary, (pay_billing_master.vda_salary * pay_rm_emp_details.level/26) as vda_salary, (pay_billing_master.other_allow * pay_rm_emp_details.level/26) as other_allow, (pay_billing_master.cca_salary * pay_rm_emp_details.level/26) as cca_salary, ((((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) * pay_rm_emp_details.level/26) AS 'sal_bonus', ((pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) * pay_rm_emp_details.level/26) AS 'sal_hra', (((pay_billing_master.sal_pf * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100))) / 100) * pay_rm_emp_details.level/26) AS 'sal_pf', (((pay_billing_master.sal_esic * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100))) / 100) * pay_rm_emp_details.level/26) AS 'sal_esic', (SELECT employee_contribution FROM pay_master_lwf WHERE pay_master_lwf.STATE_NAME =pay_billing_master.billing_state) AS 'lwf', IFNULL((SELECT MIN(SLAB_AMOUNT) FROM pay_pt_slab_master WHERE STATE_NAME = pay_billing_master.billing_state AND (pay_billing_master.basic_salary * pay_rm_emp_details.level/26) + (pay_billing_master.vda_salary * pay_rm_emp_details.level/26) + ((pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) * pay_rm_emp_details.level/26) + ((((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) * pay_rm_emp_details.level/26) + (pay_billing_master.other_allow * pay_rm_emp_details.level/26) + (pay_billing_master.cca_salary * pay_rm_emp_details.level/26) BETWEEN FROM_AMOUNT AND TO_AMOUNT AND (STR_TO_DATE('01/01/2018', '%d/%m/%Y') BETWEEN STR_TO_DATE(CONCAT('01/01/2018'), '%d/%m/%Y') AND STR_TO_DATE(CONCAT('01/01/2019'), '%d/%m/%Y'))), 0) AS 'PT' FROM pay_rm_emp_details INNER JOIN pay_company_master ON pay_rm_emp_details.comp_code = pay_company_master.comp_code INNER JOIN pay_billing_master ON pay_rm_emp_details.unit_code = pay_billing_master.billing_unit_code AND pay_rm_emp_details.comp_code = pay_billing_master.comp_code AND pay_rm_emp_details.Designation = pay_billing_master.Designation WHERE pay_rm_emp_details.id=" + id;
            //}

            ///crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, false, "Offerletter");
            ReportLoad2(query, "Appointment_Letter", empName.ToUpper(),path);

            // Response.End();

            // string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
            string body = "";


            // body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"><html xmlns=\"http://www.w3.org/1999/xhtml\"><head><title></title><style>.accept{padding:10px;text-align:left;width:100%;background-color:#090;color:#fff;font-size: 15px;font-weight: bold;}.accept:hover{background-color:#0c0;}button a{color: #fff;}.reject{padding:10px;text-align:left;width:100%;background-color:#f00;color:#fff;font-size: 15px;font-weight: bold;}.reject:hover{background-color:#900;}.table1 th td{border:1px solid #000;}</style></head><body><br/><br/><h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\"><b>Dear {UserName}, <p>Based on our discussion please find the letter of offer for the position of HA/ SO/ JSO attached herein for your kind perusal.<br /> We look forward to your kind acceptance of the same within 7 days from the receipt of this mail to help issue your letter of Appointment.<br /> Please click on the link below for providing us your confirmation.<br /></b></h2>    <br>    <table  align=\"left\" cellspacing=\"5\" cellpadding=\"10\" style = \"font-family:Arial;font-size:10pt;\"><tr><td align=\"left\" style=\"background-color:#090;\"><button class=\"accept\" ><a href=\"{accept_url}\" ><span>Accept Appointment</span></a></button></td><td align=\"left\" style=\"background-color:#f00;\"><button class=\"reject\" ><a href=\"{reject_url}\" ><span>Reject Appointment</span></a></button></td></tr></table> <p> Thanks & Regards <br /> IH&MS Team</body></html>";
           // body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"><html xmlns=\"http://www.w3.org/1999/xhtml\"><head><title></title><style>.accept{padding:10px;text-align:left;width:100%;background-color:#090;color:#fff;font-size: 15px;font-weight: bold;}.accept:hover{background-color:#0c0;}button a{color: #fff;}.reject{padding:10px;text-align:left;width:100%;background-color:#f00;color:#fff;font-size: 15px;font-weight: bold;}.reject:hover{background-color:#900;}.table1 th td{border:1px solid #000;}</style></head><body><br/><br/><h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\"><p>Dear {UserName},</p> <p></p> <p>We are pleased to appoint you for the position " + (empDesignation.Equals("HA") ? "Health Associate" : (empDesignation.Equals("SO") ? "Sales Officer" : "Junior Sales Officer")) + ". Based on documents submitted and acceptance of your Offer letter please find attached the Appointment Letter attached herein for your kind perusal.</p> <p>For further process kindly provide your confirmation allowing us to send your Deployment Letter along with your Digital ID card.</p> <p><table  align=\"left\" cellspacing=\"5\" cellpadding=\"10\" style = \"font-family:Arial;font-size:10pt;\"><tr><td align=\"left\" style=\"background-color:#090;\"><button class=\"accept\" ><a href=\"{accept_url}\" ><span>Accept Appointment</span></a></button></td><td align=\"left\" style=\"background-color:#f00;\"><button class=\"reject\" ><a href=\"{reject_url}\" ><span>Reject Appointment</span></a></button></td></tr></table></p> <p>Looking forward to your On boarding at the given time and Wishing you all the Very Best for your Future.</p> <p></p> <p>Thanks and Regards</p> <p>Ms. Shraddha Gaikawad<br /> +91 9370342741<br /> <b>Email ID:</b> supportdesk@ihmsindia.com<br /> <b>Immediate Reporting :</b> Ms. Rakshanda<br /> <b>Email ID :</b> account1@ihmsindia.com<br /> </p> </body> </html>";

            body = body.Replace("{accept_url}", d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id + "&B=Accept");//Change aspx file name here
            body = body.Replace("{reject_url}", d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id + "&B=Reject");//Change aspx file name here
            body = body.Replace("{UserName}", empName); // Employee Name here


            using (MailMessage mailMessage = new MailMessage())
            {
                mailMessage.From = new MailAddress(from_emailid);//from email id
                //mailMessage.From = new MailAddress("adminservices.pune@ihms.co.in");//from email id
                mailMessage.Subject = "Letter of Appointment for the post of " + empDesignation.ToUpper();
                mailMessage.Body = body;
                mailMessage.Attachments.Add(new Attachment(System.IO.Path.Combine(path, "Downloads\\") + "Appointment_Letter_" + empName + ".pdf"));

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
            return "T0001";
        }
        catch (Exception ee)
        {
            throw ee;
        }
        finally
        {
            File.Delete(System.IO.Path.Combine(path, "Downloads\\") + "Appointment_Letter_" + empName + ".pdf");
        }
    }

    private void ReportLoad2(string query, string downloadfilename, string emp_name, string path)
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
            crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, System.IO.Path.Combine(path, "Downloads\\") + "Appointment_Letter_" + emp_name + ".pdf");
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            d.con.Close();
            d1.con.Close();
            d.con1.Close();
        }
    }

    public string status_bucket(string status)
    {
        if (status == "1")
        {
            return "Employee";
        }
        else if (status == "2")
        {
            return "IHMS";
        }
        else if (status == "3")
        {
            return "Licensing";
        }
        else if (status == "4")
        {
            return "Employee";
        }
        else if (status == "5")
        {
            return "IHMS";
        }
        else if (status == "6")
        {
            return "Employee";
        }
        else if (status == "7")
        {
            return "Employee";
        }
        else if (status == "8")
        {
            return "IHMS";
        }
        else if (status == "9")
        {
            return "Employee";
        }
        else if (status == "10")
        {
            return "Employee";
        }
        else if (status == "11")
        {
            return "Joined";
        }
        else if (status == "12")
        {
            return "IHMS";
        }
        else if (status == "13")
        {
            return "IHMS";
        }
        else if (status == "14")
        {
            return "Employee";
        }
        else if (status == "15")
        {
            return "ZM";
        }
        else if (status == "16")
        {
            return "IHMS";
        }
        return "";
    }
}