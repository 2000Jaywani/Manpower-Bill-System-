using System;
using System.Web;
using System.Data;
using MySql.Data.MySqlClient;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Globalization;
using System.IO;
using System.Drawing;
using System.Security.Cryptography;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;



public class ServiceAPI : IServiceAPI
{
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    DAL d = new DAL();
    DAL d1 = new DAL();
    RM_Email_Format rm_email_format = new RM_Email_Format();
    FolderDetails folderpathdetails = new FolderDetails();
    public ServiceAPI()
    {

    }

    string rahul;

    string working_imagepath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/Working_Images/"));
    string  site_auditpath= System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/site_audit/"));

    public void CreateNewAccount(string firstName, string lastName, string userName, string password)
    {
        try
        {
            d.operation("INSERT INTO UserDetails (firstName,lastName,userName,password) VALUES ('" + firstName + "','" + lastName + "','" + userName + "','" + password + "')");
        }
        catch (Exception error_dept_details)
        {
            log.Error(error_dept_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_dept_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            log.Info("Android - Finally CreateNewUser....");
        }

    }

    // Get Employee Details
    public DataTable GetUserDetails(string userName)
    {
        DataTable userDetailsTable = new DataTable();
        try
        {
            //userDetailsTable.Columns.Add(new DataColumn("firstName", typeof(String)));
            //userDetailsTable.Columns.Add(new DataColumn("lastName", typeof(String)));

            userDetailsTable.Columns.Add(new DataColumn("EMP_NAME", typeof(String)));
            userDetailsTable.Columns.Add(new DataColumn("EMP_CODE", typeof(String)));
            userDetailsTable.Columns.Add(new DataColumn("GRADE_CODE", typeof(String)));
            userDetailsTable.Columns.Add(new DataColumn("COMP_NAME", typeof(String)));
            userDetailsTable.Columns.Add(new DataColumn("UNIT_NAME", typeof(String)));
            userDetailsTable.Columns.Add(new DataColumn("DEPT_CODE", typeof(String)));
            userDetailsTable.Columns.Add(new DataColumn("EMP_MOBILE_NO", typeof(String)));
            userDetailsTable.Columns.Add(new DataColumn("GENDER", typeof(String)));
            userDetailsTable.Columns.Add(new DataColumn("SHIFT_TIME", typeof(String)));
            userDetailsTable.Columns.Add(new DataColumn("JOINING_DATE", typeof(String)));
            userDetailsTable.Columns.Add(new DataColumn("BIRTH_DATE", typeof(String)));
            userDetailsTable.Columns.Add(new DataColumn("REPORTING_TO", typeof(String)));
            userDetailsTable.Columns.Add(new DataColumn("COMP_CODE", typeof(String)));
            userDetailsTable.Columns.Add(new DataColumn("CLIENT_CODE", typeof(String)));
            userDetailsTable.Columns.Add(new DataColumn("UNIT_CODE", typeof(String)));

            log.Error("Android - Inside User Details..");
            //string query = "SELECT pay_employee_master.EMP_NAME as EMP_NAME,pay_employee_master.Emp_Code as EMP_CODE,(SELECT Grade_desc FROM pay_grade_master g WHERE g.grade_code = pay_employee_master.GRADE_CODE and g.comp_code = pay_employee_master.comp_CODE) AS 'GRADE_CODE',(SELECT company_name FROM pay_company_master c WHERE c.comp_code = pay_employee_master.comp_code) AS 'COMP_NAME',pay_unit_master.UNIT_NAME as UNIT_NAME,(SELECT DEPT_NAME FROM pay_department_master d WHERE d.DEPT_CODE = pay_employee_master.DEPT_CODE) AS 'DEPT_CODE',pay_employee_master.emp_mobile_no AS 'EMP_MOBILE_NO',CASE GENDER WHEN 'M' THEN 'Male' WHEN 'F' THEN 'Female' ELSE 'Other' END AS 'GENDER',pay_employee_master.in_time AS 'SHIFT_TIME',DATE_FORMAT(pay_employee_master.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE',DATE_FORMAT(pay_employee_master.BIRTH_DATE, '%d/%m/%Y') AS 'BIRTH_DATE', attendance_id AS 'REPORTING_TO' FROM pay_employee_master,pay_unit_master Where pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE and pay_employee_master.EMP_CODE='" + userName + "'";
            //string query = "SELECT pay_employee_master.EMP_NAME as EMP_NAME,pay_employee_master.Emp_Code as EMP_CODE,(SELECT Grade_desc FROM pay_grade_master g WHERE g.grade_code = pay_employee_master.GRADE_CODE and g.comp_code = pay_employee_master.comp_CODE) AS 'GRADE_CODE',(SELECT company_name FROM pay_company_master c WHERE c.comp_code = pay_employee_master.comp_code) AS 'COMP_NAME',pay_unit_master.UNIT_NAME as UNIT_NAME,pay_images_master.EMP_PHOTO  AS 'DEPT_CODE',pay_employee_master.emp_mobile_no AS 'EMP_MOBILE_NO',CASE GENDER WHEN 'M' THEN 'Male' WHEN 'F' THEN 'Female' ELSE 'Other' END AS 'GENDER',pay_employee_master.in_time AS 'SHIFT_TIME',DATE_FORMAT(pay_employee_master.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE',DATE_FORMAT(pay_employee_master.BIRTH_DATE, '%d/%m/%Y') AS 'BIRTH_DATE', attendance_id AS 'REPORTING_TO' FROM pay_employee_master,pay_unit_master,pay_images_master Where pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE and pay_employee_master.emp_code=pay_images_master.emp_code and pay_employee_master.EMP_CODE='" + userName + "'";
            string query = "";

            if (userName.Substring(0, 2).ToString() == "RM")
            {
                query = "select pay_rm_details.`rm_name` as 'EMP_NAME',pay_rm_details.`emp_code` as 'Emp_Code','RM' AS 'GRADE_CODE',  `pay_client_master`.`client_name`  AS 'COMP_NAME',`pay_unit_master`.`UNIT_NAME` as `UNIT_NAME`,'' AS 'DEPT_CODE', pay_rm_details.rm_mobileno AS 'EMP_MOBILE_NO', 'Male' AS 'GENDER','8' AS 'SHIFT_TIME', '21/03/2021' AS 'JOINING_DATE','19/01/1990' AS 'BIRTH_DATE', 'I00206' AS 'REPORTING_TO',pay_rm_details.unit_code as 'UNIT_CODE',  pay_rm_details.comp_code as 'COMP_CODE',pay_rm_details.client_code as 'CLIENT_CODE' from pay_rm_details INNER JOIN `pay_client_master` ON `pay_rm_details`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_rm_details`.`client_code` = `pay_client_master`.`client_code`  INNER JOIN `pay_unit_master` ON `pay_rm_details`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_rm_details`.`UNIT_CODE` = `pay_unit_master`.`UNIT_CODE` where emp_code='" + userName + "'";
            }
            else if (userName.Substring(0, 3).ToString() == "ICM")
            {
                query = "SELECT pay_cluster_details.cluster_name AS 'EMP_NAME', pay_cluster_details.cluster_code AS 'Emp_Code', 'CM' AS 'GRADE_CODE', pay_client_master.client_name AS 'COMP_NAME',  pay_cluster_details.zone_name as 'UNIT_NAME', '' AS 'DEPT_CODE', pay_cluster_details.cluster_mob_no AS 'EMP_MOBILE_NO', 'Male' AS 'GENDER', '8' AS 'SHIFT_TIME', '21/03/2021' AS 'JOINING_DATE', '19/01/1990' AS 'BIRTH_DATE', 'I00206' AS 'REPORTING_TO', pay_cluster_details.zone_name AS 'UNIT_CODE', pay_cluster_details.comp_code AS 'COMP_CODE', pay_cluster_details.client_code AS 'CLIENT_CODE' FROM pay_cluster_details INNER JOIN pay_client_master ON pay_cluster_details.comp_code = pay_client_master.comp_code AND pay_cluster_details.client_code = pay_client_master.client_code WHERE cluster_code = '" + userName + "'";
            }
            else if (userName.Substring(0, 3).ToString() == "777")
            {
                query = "select `pay_employee_master`.`EMP_NAME`,`pay_employee_master`.`Emp_Code` AS 'EMP_CODE',case pay_employee_master.`GRADE_CODE` when 'SO' then 'Sales Officer' when 'JSO' then 'Junior Sales Officer' when 'HA' then 'Health Associate' else '' end as 'GRADE_CODE',`pay_client_master`.`client_name`  AS 'COMP_NAME',`pay_unit_master`.`UNIT_NAME`,`pay_images_master`.`EMP_PHOTO` AS 'DEPT_CODE',`pay_employee_master`.`emp_mobile_no` AS 'EMP_MOBILE_NO',CASE `GENDER` WHEN 'M' THEN 'Male' WHEN 'F' THEN 'Female' ELSE 'Other' END AS 'GENDER',`pay_employee_master`.`in_time` AS 'SHIFT_TIME',DATE_FORMAT(`pay_employee_master`.`JOINING_DATE`, '%d/%m/%Y') AS 'JOINING_DATE',DATE_FORMAT(`pay_employee_master`.`BIRTH_DATE`, '%d/%m/%Y') AS 'BIRTH_DATE', pay_employee_master.`attendance_id` AS 'REPORTING_TO',pay_employee_master.unit_code as 'UNIT_CODE', pay_employee_master.comp_code as 'COMP_CODE',pay_employee_master.client_code as 'CLIENT_CODE'  from pay_employee_master inner join pay_company_master on pay_employee_master.comp_code=pay_company_master.comp_code  inner join pay_unit_master on `pay_employee_master`.`comp_code` = `pay_unit_master`.`comp_code` and `pay_employee_master`.`UNIT_CODE` = `pay_unit_master`.`UNIT_CODE` INNER JOIN `pay_client_master` ON `pay_employee_master`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_client_master`.`client_code`  left join pay_images_master on  `pay_employee_master`.`comp_code` = `pay_images_master`.`comp_code` and `pay_employee_master`.`emp_code` =  `pay_images_master`.`emp_code` where `pay_employee_master`.`EMP_CODE`='" + userName + "'";
            }
            else if (userName.Substring(0, 3).ToString() == "ICZ")
            {
                query = "SELECT pay_user_master.user_name AS 'EMP_NAME', pay_user_master.login_id AS 'Emp_Code', 'ZM' AS 'GRADE_CODE', pay_client_master.client_name AS 'COMP_NAME',  pay_user_master.client_zone as 'UNIT_NAME', '' AS 'DEPT_CODE', pay_zone_master.Field3 AS 'EMP_MOBILE_NO', 'Male' AS 'GENDER', '8' AS 'SHIFT_TIME', '21/03/2021' AS 'JOINING_DATE', '19/01/1990' AS 'BIRTH_DATE', 'I00206' AS 'REPORTING_TO', 'U2192' AS 'UNIT_CODE', pay_user_master.comp_code AS 'COMP_CODE', pay_user_master.client_code AS 'CLIENT_CODE' FROM pay_user_master INNER JOIN pay_client_master ON pay_user_master.comp_code = pay_client_master.comp_code AND pay_user_master.client_code = pay_client_master.client_code inner join pay_zone_master on pay_user_master.comp_code = pay_zone_master.comp_code AND pay_user_master.client_code = pay_zone_master.client_code and pay_user_master.user_name = pay_zone_master.field2 WHERE Login_id = '" + userName + "'";
            
            }
            //else if (userName.ToString() == "EMP_Photo")
            //{
            //query = "select `pay_employee_master`.`EMP_NAME`,`pay_employee_master`.`Emp_Code` AS 'EMP_CODE',pay_grade_master.Grade_desc AS 'GRADE_CODE',pay_company_master.company_name  AS 'COMP_NAME',`pay_unit_master`.`UNIT_NAME`,  CONCAT('/EMP_Images/',pay_document_verification.image_path) AS 'DEPT_CODE', `pay_employee_master`.`emp_mobile_no` AS 'EMP_MOBILE_NO',CASE `GENDER` WHEN 'M' THEN 'Male' WHEN 'F' THEN 'Female' ELSE 'Other' END AS 'GENDER',`pay_employee_master`.`in_time` AS 'SHIFT_TIME',DATE_FORMAT(`pay_employee_master`.`JOINING_DATE`, '%d/%m/%Y') AS 'JOINING_DATE',DATE_FORMAT(`pay_employee_master`.`BIRTH_DATE`, '%d/%m/%Y') AS 'BIRTH_DATE', pay_employee_master.`attendance_id` AS 'REPORTING_TO',pay_employee_master.unit_code as 'UNIT_CODE', pay_employee_master.comp_code as 'COMP_CODE',pay_employee_master.client_code as 'CLIENT_CODE'  from pay_employee_master inner join pay_company_master on pay_employee_master.comp_code=pay_company_master.comp_code inner join pay_unit_master on `pay_employee_master`.`comp_code` = `pay_unit_master`.`comp_code` and `pay_employee_master`.`UNIT_CODE` = `pay_unit_master`.`UNIT_CODE` inner join pay_grade_master on `pay_employee_master`.`grade_code` = `pay_grade_master`.`GRADE_CODE` and `pay_employee_master`.`comp_code` = `pay_grade_master`.`comp_code` left join pay_document_verification on `pay_employee_master`.`comp_code` = `pay_document_verification`.`comp_code` and `pay_employee_master`.`emp_code` = `pay_document_verification`.`emp_code` where `pay_employee_master`.`EMP_CODE`='" + userName + "'";//`EMP_CODE`='I06471'";
            //}
            else //if (userName.Substring(0, 3).ToString() == "")
            {
                //query = "select `pay_employee_master`.`EMP_NAME`,`pay_employee_master`.`Emp_Code` AS 'EMP_CODE',pay_employee_master.`GRADE_CODE`  as 'GRADE_CODE',pay_company_master.company_name  AS 'COMP_NAME',`pay_unit_master`.`UNIT_NAME`,`pay_images_master`.`EMP_PHOTO` AS 'DEPT_CODE',`pay_employee_master`.`emp_mobile_no` AS 'EMP_MOBILE_NO',CASE `GENDER` WHEN 'M' THEN 'Male' WHEN 'F' THEN 'Female' ELSE 'Other' END AS 'GENDER',`pay_employee_master`.`in_time` AS 'SHIFT_TIME',DATE_FORMAT(`pay_employee_master`.`JOINING_DATE`, '%d/%m/%Y') AS 'JOINING_DATE',DATE_FORMAT(`pay_employee_master`.`BIRTH_DATE`, '%d/%m/%Y') AS 'BIRTH_DATE', pay_employee_master.`attendance_id` AS 'REPORTING_TO',pay_employee_master.unit_code as 'UNIT_CODE', pay_employee_master.comp_code as 'COMP_CODE',pay_employee_master.client_code as 'CLIENT_CODE'  from pay_employee_master inner join pay_company_master on pay_employee_master.comp_code=pay_company_master.comp_code  inner join pay_unit_master on `pay_employee_master`.`comp_code` = `pay_unit_master`.`comp_code` and `pay_employee_master`.`UNIT_CODE` = `pay_unit_master`.`UNIT_CODE`  left join pay_images_master on  `pay_employee_master`.`comp_code` = `pay_images_master`.`comp_code` and `pay_employee_master`.`emp_code` =  `pay_images_master`.`emp_code` where `pay_employee_master`.`EMP_CODE`='" + userName + "'";
                 query = "select `pay_employee_master`.`EMP_NAME`,`pay_employee_master`.`Emp_Code` AS 'EMP_CODE',pay_grade_master.Grade_desc AS 'GRADE_CODE',pay_company_master.company_name  AS 'COMP_NAME',`pay_unit_master`.`UNIT_NAME`,`pay_images_master`.`EMP_PHOTO` AS 'DEPT_CODE',`pay_employee_master`.`emp_mobile_no` AS 'EMP_MOBILE_NO',CASE `GENDER` WHEN 'M' THEN 'Male' WHEN 'F' THEN 'Female' ELSE 'Other' END AS 'GENDER',`pay_employee_master`.`in_time` AS 'SHIFT_TIME',DATE_FORMAT(`pay_employee_master`.`JOINING_DATE`, '%d/%m/%Y') AS 'JOINING_DATE',DATE_FORMAT(`pay_employee_master`.`BIRTH_DATE`, '%d/%m/%Y') AS 'BIRTH_DATE', pay_employee_master.`attendance_id` AS 'REPORTING_TO',pay_employee_master.unit_code as 'UNIT_CODE', pay_employee_master.comp_code as 'COMP_CODE',pay_employee_master.client_code as 'CLIENT_CODE' from pay_employee_master inner join pay_company_master on pay_employee_master.comp_code=pay_company_master.comp_code inner join pay_unit_master on `pay_employee_master`.`comp_code` = `pay_unit_master`.`comp_code` and `pay_employee_master`.`UNIT_CODE` = `pay_unit_master`.`UNIT_CODE` inner join pay_grade_master on `pay_employee_master`.`grade_code` = `pay_grade_master`.`GRADE_CODE` and `pay_employee_master`.`comp_code` = `pay_grade_master`.`comp_code` left join pay_images_master on `pay_employee_master`.`comp_code` = `pay_images_master`.`comp_code` and `pay_employee_master`.`emp_code` = `pay_images_master`.`emp_code` where `pay_employee_master`.`EMP_CODE`='" + userName + "'";
            }
            
            MySqlCommand command = new MySqlCommand(query, d.con);
            d.con.Open();
            MySqlDataReader reader = command.ExecuteReader();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    //userDetailsTable.Rows.Add(reader["firstName"], reader["lastName"]);

                    userDetailsTable.Rows.Add(reader["EMP_NAME"].ToString(), reader["EMP_CODE"].ToString(),
                        reader["GRADE_CODE"].ToString(), reader["COMP_NAME"].ToString(), reader["UNIT_NAME"].ToString()
                        , reader["DEPT_CODE"].ToString(), reader["EMP_MOBILE_NO"].ToString(), reader["GENDER"].ToString(), reader["SHIFT_TIME"].ToString(), 
                        reader["JOINING_DATE"].ToString(), reader["BIRTH_DATE"].ToString(), reader["REPORTING_TO"].ToString(),
                        reader["UNIT_CODE"].ToString(), reader["COMP_CODE"].ToString(), reader["CLIENT_CODE"].ToString());
                }
            }

            reader.Close();
        }
        catch (Exception error_dept_details)
        {
            log.Error(error_dept_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_dept_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally GetUserDetails....");
            if (!Directory.Exists(FolderDetails.drivefolder))
            {
                Directory.CreateDirectory(FolderDetails.drivefolder);
            }
        }
        return userDetailsTable;
    }

    // Check User 
    public bool UserAuthentication(string userName, string passsword)
    {
        bool auth = false;
        log.Info("Android - Inside UserAuthentication");
        try
        {
           // string query1 = "SELECT * FROM pay_user_master WHERE Login_id='" + userName + "' AND USER_PASSWORD='" + passsword + "'";
            string query = "";

            if (userName.Substring(0, 2).ToString() == "RM" || userName.Substring(0, 3).ToString() == "ICM" || userName.Substring(0, 3).ToString() == "ICZ")
            {
            query = "SELECT pay_user_master.comp_code,Login_id,user_name,Role,flag,counter,modify_date FROM pay_user_master WHERE Login_id='" + userName + "' AND USER_PASSWORD='" + passsword + "'";
            }
            //else if (userName.Substring(0, 3).ToString() == "ICM" || userName.Substring(0, 3).ToString() == "ICZ")
            //{
            //    query = "SELECT pay_user_master.comp_code,Login_id,user_name,Role,flag,counter,modify_date FROM pay_user_master WHERE Login_id='" + userName + "' AND USER_PASSWORD='" + passsword + "'";
            //}
            else
            {
                //  query="SELECT pay_user_master.comp_code,Login_id,user_name,Role,flag,counter,modify_date FROM pay_user_master inner join pay_employee_master on  pay_employee_master.emp_code=pay_user_master.Login_id and pay_employee_master.comp_code=pay_user_master.comp_code WHERE Login_id='" + userName + "' AND USER_PASSWORD='" + passsword + "' ";
                query = "SELECT pay_user_master.comp_code,Login_id,user_name,Role,flag,counter,modify_date FROM pay_user_master inner join pay_employee_master on  pay_employee_master.emp_code=pay_user_master.Login_id and pay_employee_master.comp_code=pay_user_master.comp_code WHERE Login_id='" + userName + "' AND USER_PASSWORD='" + passsword + "' and (left_date ='' or left_date is null)";
            }

            MySqlCommand command = new MySqlCommand(query, d.con);
            d.con.Open();
            MySqlDataReader reader = command.ExecuteReader();

            //if (reader.HasRows)
            if (reader.Read())
            {
                //if (reader.GetValue(4).ToString() == "L")
                //{
                //    auth = false;
                //}
                //else
                //{
                //    auth = true;
                //    log.Error("Valid Username!!!");
                //}
                auth = true;
                log.Error("Valid Username!!!");
            }
            else
            {
                log.Error("Invalid Username!!!");
            }
            reader.Close();
            d.con.Close();
        }
        catch (Exception error_dept_details)
        {
            log.Error(error_dept_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_dept_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
           log.Error("Android - Finally User Authentication....");
        }

        return auth;

    }

    public DataTable GetDepartmentDetails()
    {

        DataTable deptTable = new DataTable();
        deptTable.Columns.Add("no", typeof(String));
        deptTable.Columns.Add("name", typeof(String));
        try
        {
            log.Info("Android - Inside DepartmentDetails..");
            string query = "SELECT comp_code as no,GRADE_CODE as name FROM pay_grade_master;";
            MySqlCommand command = new MySqlCommand(query, d.con);
            d.con.Open();
            
            MySqlDataReader reader = command.ExecuteReader();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    deptTable.Rows.Add(reader["no"], reader["name"]);
                }
            }

            reader.Close();
            d.con.Close();
        }
        catch (Exception error_dept_details)
        {
            log.Error(error_dept_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_dept_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally GetDepartmentDetails....");
        }

        return deptTable;

    }

    //---- Leave Details of an Employee ---//
    public DataTable GetLeaveDetails(string userName)
    {
        string Error_Message = "";
        DataTable userDetailsTable = new DataTable();
        DataTable userDetailsTable1 = new DataTable();

        userDetailsTable.Columns.Add(new DataColumn("LEAVE_ID", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("LEAVE_NAME", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("MAX_NO_OF_LEAVE", typeof(String)));
        //userDetailsTable.Columns.Add(new DataColumn("BALANCE_LEAVE", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("REPORTING_TO", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("Message", typeof(String)));
        

        try
        {

            log.Info("Android - Inside GetLeaveDetails..");
            // old query 
            // string query = "SELECT leave_id as LEAVE_ID, leave_name as LEAVE_NAME, max_no_of_leave as MAX_NO_OF_LEAVE,balance_leave as BALANCE_LEAVE,(SELECT emp_name FROM pay_employee_master a WHERE a.emp_code = pay_employee_master.REPORTING_TO) AS 'REPORTING_TO' FROM pay_leave_emp_balance ,pay_employee_master WHERE pay_leave_emp_balance.EMP_CODE = pay_employee_master.EMP_CODE AND pay_employee_master.EMP_CODE = '" + userName + "' group by pay_leave_emp_balance.leave_name";
            string query = "select  pay_assign_leave_policy.policy_id,pay_assign_leave_policy.policy_name,pay_leave_master.leave_name AS 'LEAVE_NAME',pay_leave_master.abbreviation as 'LEAVE_ID',max_no_of_leave AS 'MAX_NO_OF_LEAVE',(SELECT `emp_name` FROM `pay_employee_master` a WHERE `a`.`emp_code` = `pay_employee_master`.`REPORTING_TO`) AS 'REPORTING_TO' from  pay_assign_leave_policy inner join pay_leave_master on pay_assign_leave_policy.comp_code=pay_leave_master.comp_code  and pay_assign_leave_policy.policy_name=pay_leave_master.policy_name inner join pay_employee_master on  pay_assign_leave_policy.emp_code=pay_employee_master.emp_code and pay_assign_leave_policy.comp_code=pay_employee_master.comp_code where pay_assign_leave_policy.emp_code='" + userName + "' and pay_assign_leave_policy.comp_code=(select  comp_code from pay_employee_master where emp_code='" + userName + "' )";
            MySqlCommand command = new MySqlCommand(query, d.con);
            d.con.Open();
            MySqlDataReader reader = command.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    userDetailsTable.Rows.Add(reader["LEAVE_ID"].ToString(), reader["LEAVE_NAME"].ToString(),
                        reader["MAX_NO_OF_LEAVE"].ToString(), reader["REPORTING_TO"].ToString(),reader["Message"].ToString(),"Records Found");
                }
            }
            else
                {

                      {
                          userDetailsTable.Rows.Add("", "", "", "","Records Not Found");

                        }

                }

            

            reader.Close();
            d.con.Close();
        }
        catch (Exception error_leave_details)
        {
            log.Error(error_leave_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally GetLeaveDetails....");
        }
        return userDetailsTable;

    }

    // Leave Type Selected send Balance Leave

    public DataTable GetEmployeeLeaveBalance(string EMP_CODE, string Leave_type)
    {
        DataTable userDetailsTable = new DataTable();
        DataTable userDetailsTableabc = new DataTable();

        userDetailsTable.Columns.Add(new DataColumn("BALANCE_LEAVE", typeof(String)));
        userDetailsTableabc.Columns.Add(new DataColumn("MAX_NO_OF_LEAVE", typeof(String)));
        try
        {
            
            log.Info("Android - Inside Employee Leave Balances....");

            //string query = "SELECT balance_leave as BALANCE_LEAVE FROM pay_leave_emp_balance WHERE EMP_CODE = '" + EMP_CODE + "' AND leave_name='" + Leave_type + "'";
            string balance_leave = d.getsinglestring("select  max_no_of_leave AS 'MAX_NO_OF_LEAVE' from  pay_assign_leave_policy inner join pay_leave_master on pay_assign_leave_policy.comp_code=pay_leave_master.comp_code  and pay_assign_leave_policy.policy_name=pay_leave_master.policy_name where pay_assign_leave_policy.emp_code='" + EMP_CODE + "' and pay_assign_leave_policy.comp_code=(select  comp_code from pay_employee_master  where emp_code='" + EMP_CODE + "') and pay_leave_master.leave_name='" + Leave_type + "'");

            string query = "select max_no_of_leave as 'BALANCE_LEAVE' from pay_leave_transaction where emp_code='" + EMP_CODE + "'  and leave_type='" + Leave_type + "' order by leave_id desc limit 1 ";

            MySqlCommand command = new MySqlCommand(query, d.con);
            d.con.Open();
            MySqlDataReader reader = command.ExecuteReader();

            if (reader.HasRows)
            {
                if (reader.Read())
                {
                    //userDetailsTable.Rows.Add(reader["firstName"], reader["lastName"]);
                    if (reader["BALANCE_LEAVE"].ToString() != null)
                    {
                        userDetailsTable.Rows.Add(reader["BALANCE_LEAVE"].ToString());
                    }
                }
                else
                {
                    userDetailsTableabc.Rows.Add(balance_leave.ToString());
                }
            }
            userDetailsTable.Merge(userDetailsTableabc);
            reader.Close();
            d.con.Close();
        }
        catch (Exception error_attendance)
        {
            log.Error(error_attendance.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_attendance, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally Employee Leave Balance...." + userDetailsTable);
        }
        userDetailsTable.Merge(userDetailsTableabc);
        return userDetailsTable;
    }


    //private string getname(string EMP_CODE, string Leave_type)
    //{
    //    string emailid = "";
    //    string sql = "select  max_no_of_leave AS 'MAX_NO_OF_LEAVE' from  pay_assign_leave_policy inner join pay_leave_master on pay_assign_leave_policy.comp_code=pay_leave_master.comp_code  and pay_assign_leave_policy.policy_name=pay_leave_master.policy_name where pay_assign_leave_policy.emp_code='" + EMP_CODE + "' and pay_assign_leave_policy.comp_code=(select  comp_code from pay_employee_master  where emp_code='" + EMP_CODE + "') and pay_leave_master.leave_name='" + Leave_type + "'";

    //    MySqlCommand cmd = new MySqlCommand(sql, d.con);
    //    try
    //    {
    //        con.Open();
    //        emailid = (string)cmd.ExecuteScalar();
    //    }
    //    catch
    //    { }
    //    finally
    //    {
    //        con.Close();
    //        con.Dispose();
    //        cmd.Dispose();
    //    }

    //    return emailid;
    //}


    //Leave Apply Details Insert
    public void Employee_Leave_Apply(String EMP_CODE, string LeaveType, string Reporting_to, string Reason_for_leave, string Balance_leave, string Start_date, string End_date, string Number_of_leave)
    {
        int res;
        try
        {

            log.Error("Android - Inside Leave Apply");
            string query1 = "insert into pay_leave_transaction (comp_code,EMP_CODE,EMP_NAME,MANAGER,LEAVE_TYPE,FROM_DATE,TO_DATE,NO_OF_DAYS,LEAVE_REASON,LEAVE_APPLY_DATE) values ( (select comp_code from pay_employee_master where emp_code='" + EMP_CODE + "'),'" + EMP_CODE + "',(select emp_name from pay_employee_master where emp_code='" + EMP_CODE + "'),(select reporting_to from pay_employee_master where emp_code='" + EMP_CODE + "'),(select concat(leave_name,'-',abbreviation) from pay_leave_master where leave_name='" + LeaveType + "'),str_to_date('" + Start_date + "','%d/%m/%Y'),str_to_date('" + End_date + "', '%d/%m/%Y'),'" + Number_of_leave + "','" + Reason_for_leave + "',date(now()))";

            MySqlCommand command = new MySqlCommand(query1, d.con);
            d.con.Open();
            command.ExecuteNonQuery();

            d.con.Close();
            res = d.operation("Insert into pay_android_notification (not_read,EMP_CODE,notification,page_name) values ('0',(select reporting_to from pay_employee_master where emp_code='" + EMP_CODE + "'),(select concat('Android:Message from ',emp_name,' -Leave Approval') as emp_name from pay_employee_master where emp_code='" + EMP_CODE + "'),'Leave_form.aspx')");

        }
        catch (Exception error_leave_apply)
        {
            log.Error(error_leave_apply.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_apply, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally LeaveApply....");
        }

    }

    //HOUSEKEEPING Leave Apply Details Insert
    public void Houskeeping_Employee_Leave_Apply(String EMP_CODE, string Reporting_to, string Reason_for_leave, string Start_date, 
        string End_date, string Number_of_leave)
    {
        int res;
        try
        {

            // leave apply notification send to reporting to employee query
            //string query1 = " select  LEAVE_ID,emp_code,emp_name,`GRADE_CODE`,unit_name,client_name,date_format(from_date,'%d/%m/%Y') as 'from_date' ,date_format(to_date,'%d/%m/%Y') as 'to_date',NO_OF_DAYS LEAVE_REASON,LEAVE_STATUS,STATUS_COMMENT from  pay_leave_transaction  INNER JOIN `pay_unit_master` ON `pay_leave_transaction`.`unit_code` = `pay_unit_master`.`unit_code` AND `pay_leave_transaction`.`comp_code` = `pay_unit_master`.`comp_code` INNER JOIN `pay_client_master` ON `pay_leave_transaction`.`client_code` = `pay_client_master`.`client_code` AND `pay_leave_transaction`.`comp_code` = `pay_client_master`.`comp_code` where reporing_to='I02701' and (LEAVE_STATUS="" || LEAVE_STATUS=null) and android_flag=0 ";
            // 

            log.Error("Android - Inside Houskeeping_Employee_Leave_Apply");
            string reporting_to_get_operationetails = d.getsinglestring("select  emp_code from pay_op_management where comp_code=(select comp_code from pay_employee_master where emp_code='" + EMP_CODE + "') and client_code=(select client_code from pay_employee_master where emp_code='" + EMP_CODE + "') and unit_code=(select unit_code from pay_employee_master where emp_code='" + EMP_CODE + "') order by pay_op_management.id desc limit 1");
            //string query1 = "insert into pay_leave_transaction(comp_code,unit_code,client_code,emp_code,emp_name,MANAGER,reporing_to,GRADE_CODE,FROM_DATE,TO_DATE,NO_OF_DAYS,LEAVE_REASON,LEAVE_APPLY_DATE) select comp_code,unit_code,client_code,emp_code,emp_name,reporting_to,reporting_to,GRADE_CODE,str_to_date('" + Start_date + "','%d/%m/%Y'),str_to_date('" + End_date + "', '%d/%m/%Y'),'" + Number_of_leave + "','" + Reason_for_leave + "',date(now()) from pay_employee_master where emp_code='"+EMP_CODE+"'";
            string query1 = "insert into pay_leave_transaction(comp_code,unit_code,client_code,emp_code,emp_name,MANAGER,reporing_to,GRADE_CODE,FROM_DATE,TO_DATE,NO_OF_DAYS,LEAVE_REASON,LEAVE_APPLY_DATE) select comp_code,unit_code,client_code,emp_code,emp_name,reporting_to,'" + reporting_to_get_operationetails + "',GRADE_CODE,str_to_date('" + Start_date + "','%d/%m/%Y'),str_to_date('" + End_date + "', '%d/%m/%Y'),'" + Number_of_leave + "','" + Reason_for_leave + "',date(now()) from pay_employee_master where emp_code='" + EMP_CODE + "'";
           
            log.Error("Android - Inside Houskeeping_Employee_Leave_Apply "+query1);
            MySqlCommand command = new MySqlCommand(query1, d.con);
            d.con.Open();
            command.ExecuteNonQuery();

            d.con.Close();
           // res = d.operation("Insert into pay_android_notification (not_read,EMP_CODE,notification,page_name) values ('0',(select reporting_to from pay_employee_master where emp_code='" + EMP_CODE + "'),(select concat('Android:Message from ',emp_name,' -Leave Approval') as emp_name from pay_employee_master where emp_code='" + EMP_CODE + "'),'Leave_form.aspx')");

        }
        catch (Exception error_leave_apply)
        {
            log.Error(error_leave_apply.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_apply, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally Houskeeping_Employee_Leave_Apply....");
        }

    }


    // HOUSEKEEPING Apply Leave notification 

    public DataTable GetHKEmployeeLeaveApplyNotification(string EMP_CODE,string leave_status)
    {
        DataTable userDetailsTable = new DataTable();

        userDetailsTable.Columns.Add(new DataColumn("emp_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("client_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("unit_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("grade_code", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("from_date", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("to_date", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("no_of_days", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("leave_reason", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("leave_status", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("status_comment", typeof(String)));
        

        try
        {

              // Notes : 0	leave apply
                     //  1	send android notification and update this entry set android_flag='1'
                    //   2	Admin check leave application then set  approve  android_flage='2'
                    //   3	admin reject  leave application then set android_flag='3'
                    //   4	send android notification and update android_flag='4'

            string query="";
            log.Error("Android - Inside HK Employee Leave Notification....");
            if (leave_status == "0")
            {
                query = "select  LEAVE_ID,emp_code,emp_name,grade_code,unit_name,client_name,date_format(from_date,'%d/%m/%Y') as 'from_date' ,date_format(to_date,'%d/%m/%Y') as 'to_date',NO_OF_DAYS as 'no_of_days', LEAVE_REASON as 'leave_reason',LEAVE_STATUS as 'leave_status',STATUS_COMMENT as 'status_comment' from  pay_leave_transaction  INNER JOIN `pay_unit_master` ON `pay_leave_transaction`.`unit_code` = `pay_unit_master`.`unit_code` AND `pay_leave_transaction`.`comp_code` = `pay_unit_master`.`comp_code` INNER JOIN `pay_client_master` ON `pay_leave_transaction`.`client_code` = `pay_client_master`.`client_code` AND `pay_leave_transaction`.`comp_code` = `pay_client_master`.`comp_code` where reporing_to='" + EMP_CODE + "' and (LEAVE_STATUS='' || LEAVE_STATUS=null) and android_flag=0";
            }
            else if (leave_status == "2")
            {
                query = " select  LEAVE_ID,emp_code,emp_name,grade_code,unit_name,client_name,date_format(from_date,'%d/%m/%Y') as 'from_date' ,date_format(to_date,'%d/%m/%Y') as 'to_date',NO_OF_DAYS as 'no_of_days', LEAVE_REASON as 'leave_reason',LEAVE_STATUS as 'leave_status',STATUS_COMMENT as 'status_comment' from  pay_leave_transaction  INNER JOIN `pay_unit_master` ON `pay_leave_transaction`.`unit_code` = `pay_unit_master`.`unit_code` AND `pay_leave_transaction`.`comp_code` = `pay_unit_master`.`comp_code` INNER JOIN `pay_client_master` ON `pay_leave_transaction`.`client_code` = `pay_client_master`.`client_code` AND `pay_leave_transaction`.`comp_code` = `pay_client_master`.`comp_code`  where reporing_to='" + EMP_CODE + "'  and android_flag in ('2','3')";

            }
            else if (leave_status == "3")
            {

                query = " select  LEAVE_ID,emp_code,emp_name,grade_code,unit_name,client_name,date_format(from_date,'%d/%m/%Y') as 'from_date' ,date_format(to_date,'%d/%m/%Y') as 'to_date',NO_OF_DAYS as 'no_of_days', LEAVE_REASON as 'leave_reason',LEAVE_STATUS as 'leave_status',STATUS_COMMENT as 'status_comment' from  pay_leave_transaction  INNER JOIN `pay_unit_master` ON `pay_leave_transaction`.`unit_code` = `pay_unit_master`.`unit_code` AND `pay_leave_transaction`.`comp_code` = `pay_unit_master`.`comp_code` INNER JOIN `pay_client_master` ON `pay_leave_transaction`.`client_code` = `pay_client_master`.`client_code` AND `pay_leave_transaction`.`comp_code` = `pay_client_master`.`comp_code`  where emp_code='" + EMP_CODE + "'  and app_emp_flag='1'";

            }
            log.Error("Android - Inside HK Employee Leave Notification...."+query);
            MySqlCommand command = new MySqlCommand(query, d.con);
            d.con.Open();
            MySqlDataReader reader = command.ExecuteReader();

            //if (reader.HasRows)
            //{
                while (reader.Read())
                {
                    //userDetailsTable.Rows.Add(reader["firstName"], reader["lastName"]);

                    userDetailsTable.Rows.Add(reader["emp_name"].ToString(), reader["client_name"].ToString(), reader["unit_name"].ToString()
                        , reader["grade_code"].ToString(), reader["from_date"].ToString(), reader["to_date"].ToString(), reader["no_of_days"].ToString(), reader["leave_reason"].ToString(),
                        reader["leave_status"].ToString(), reader["status_comment"].ToString());
                    if (leave_status == "0")
                    {
                    d.operation("Update pay_leave_transaction set android_flag='1' where LEAVE_ID = '" + reader["LEAVE_ID"].ToString() + "'");
                    }
                    else if (leave_status == "2")
                    {
                        d.operation("Update pay_leave_transaction set android_flag='4', app_emp_flag='1' where LEAVE_ID = '" + reader["LEAVE_ID"].ToString() + "'");
                    }
                    else if (leave_status == "3")
                    {
                        d.operation("Update pay_leave_transaction set app_emp_flag='2' where LEAVE_ID = '" + reader["LEAVE_ID"].ToString() + "'");
                    }
                }
            //}

            reader.Close();
            d.con.Close();
        }
        catch (Exception error_attendance)
        {
            log.Error(error_attendance.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_attendance, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally HK Employee Leave Notification...." + userDetailsTable);
        }
        return userDetailsTable;
    }


    // Apply Leave notification 

    public DataTable GetEmployeeLeaveApplyNotification(string EMP_CODE)
    {
        DataTable userDetailsTable = new DataTable();

        userDetailsTable.Columns.Add(new DataColumn("NOTIFICATION", typeof(String)));


        try
        {

           // log.Error("Android - Inside Employee Leave Notification....");
            string query = "SELECT notification as NOTIFICATION FROM pay_android_notification WHERE EMP_CODE = '" + EMP_CODE + "' and not_read='0'";

            MySqlCommand command = new MySqlCommand(query, d.con);
            d.con.Open();
            MySqlDataReader reader = command.ExecuteReader();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    //userDetailsTable.Rows.Add(reader["firstName"], reader["lastName"]);

                    userDetailsTable.Rows.Add(reader["NOTIFICATION"].ToString());
                    d.operation("Update pay_android_notification set not_read='1' where EMP_CODE = '" + EMP_CODE + "'");
                }
            }

            reader.Close();
            d.con.Close();
        }
        catch (Exception error_attendance)
        {
            log.Error(error_attendance.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_attendance, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally Employee Leave Notification....");
        }
        return userDetailsTable;
    }


    //---- Attendance Details of an Employee ---//
    public DataTable GetAttendanceDetails(string EMP_CODE, string SELECT_DATE)
    {
        DataTable userDetailsTable = new DataTable();
        //userDetailsTable.Columns.Add(new DataColumn("firstName", typeof(String)));
        //userDetailsTable.Columns.Add(new DataColumn("lastName", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("TOT_DAYS_PRESENT", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("TOT_DAYS_ABSENT", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("TOT_HALF_DAYS", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("TOT_LEAVES", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("WEEKLY_OFF", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("HOLIDAYS", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("TOT_WORKING_DAYS", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("MONTH", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("YEAR", typeof(String)));
        try
        {
            log.Info("Android - Inside GetAttendanceData....");
            string month = SELECT_DATE.Substring(0, 2).ToString();
            string year = SELECT_DATE.Substring(3, 4).ToString();
            string query = "SELECT TOT_DAYS_PRESENT,TOT_DAYS_ABSENT,TOT_HALF_DAYS,TOT_LEAVES,WEEKLY_OFF,HOLIDAYS,TOT_WORKING_DAYS,MONTH,YEAR FROM pay_attendance_muster WHERE EMP_CODE = '" + EMP_CODE + "' AND MONTH='" + month + "' AND YEAR='" + year + "'";
            MySqlCommand command = new MySqlCommand(query, d.con);
            d.con.Open();
            MySqlDataReader reader = command.ExecuteReader();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    //userDetailsTable.Rows.Add(reader["firstName"], reader["lastName"]);

                    userDetailsTable.Rows.Add(reader["TOT_DAYS_PRESENT"].ToString(), reader["TOT_DAYS_ABSENT"].ToString(),
                        reader["TOT_HALF_DAYS"].ToString(), reader["TOT_LEAVES"].ToString(), reader["WEEKLY_OFF"].ToString()
                        , reader["HOLIDAYS"].ToString(), reader["TOT_WORKING_DAYS"].ToString(), reader["MONTH"].ToString(),
                        reader["YEAR"].ToString());
                }
            }

            reader.Close();
            d.con.Close();
        }
        catch (Exception error_attendance)
        {
            log.Error(error_attendance.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_attendance, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally GetAttendanceData....");
        }
        return userDetailsTable;
    }

    //----- Get Salary Data of an Employee ---------
    public bool GetSalaryData(string EMP_CODE, string SELECT_DATE)
    {
        string thisMonth = SELECT_DATE.Substring(0, 2).ToString();
        string thisYear = SELECT_DATE.Substring(3);
        bool auth = false;
        DateTimeFormatInfo mfi = new DateTimeFormatInfo();
        string month_name = mfi.GetMonthName(int.Parse(thisMonth.ToString()));
        if (!Directory.Exists(FolderDetails.Logs))
        {
            Directory.CreateDirectory(FolderDetails.Logs);
        }
        d1.con1.Open();
        try
        {
            //MySqlCommand cmd_hol = new MySqlCommand("select emp_code from pay_attendance where emp_code='" + EMP_CODE + "' and month='" + thisMonth + "' and year='" + thisYear + "'", d1.con1);
            //MySqlCommand cmd_hol = new MySqlCommand("select billing_unit_code from pay_billing_master_history where comp_code=(SELECT `comp_code` FROM `pay_employee_master` WHERE `emp_code` = '" + EMP_CODE + "') and billing_unit_code=(SELECT `unit_code` FROM `pay_employee_master` WHERE `emp_code` = '" + EMP_CODE + "') and month='" + thisMonth + "'  and year=''" + thisYear + "'", d1.con1);
            //MySqlCommand cmd_hol = new MySqlCommand("select unit_code from pay_salary_unit_rate where unit_code = (SELECT `unit_code` FROM `pay_employee_master` WHERE `emp_code` = '" + EMP_CODE + "') and month='" + thisMonth + "' and year='" + thisYear + "'", d1.con1);
            MySqlCommand cmd_hol = new MySqlCommand("SELECT unit_code,designation,comp_code,client_code,emp_code  FROM `pay_pro_master` WHERE `pay_pro_master`.`month` = '" + thisMonth + "' AND `pay_pro_master`.`year` = '" + thisYear + "' and `pay_pro_master`.`emp_code`='" + EMP_CODE + "' AND payment_status= '1' AND `pay_pro_master`.`Total_Days_Present` > 0 ", d1.con1);
            log.Error("salary cmd_hol ...." + "SELECT unit_code,designation,comp_code,client_code,emp_code  FROM `pay_pro_master` WHERE `pay_pro_master`.`month` = '" + thisMonth + "' AND `pay_pro_master`.`year` = '" + thisYear + "' and `pay_pro_master`.`emp_code`='" + EMP_CODE + "' AND payment_status= '1' AND `pay_pro_master`.`Total_Days_Present` > 0");
            MySqlDataReader dr_hol = cmd_hol.ExecuteReader();

            if (dr_hol.Read())
            {
                if (dr_hol.GetValue(0).ToString() == "" || dr_hol.GetValue(0).ToString() == null)
                {
                    auth = false;
                    log.Error("Android - Inside GetSalaryData....First call" + auth);
                    log.Error("salary cmd_hol ...." + dr_hol.GetValue(0).ToString() + "/" + dr_hol.GetValue(1).ToString() + "/" + dr_hol.GetValue(2).ToString() + "/" + dr_hol.GetValue(3).ToString());
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Month End Process completed, You cannot make changes !!')", true);
                    // d1.con1.Close();
                    //return auth;
                }
                else
                {
                    try
                    {
                        DAL d = new DAL();
                        ReportDocument crystalReport = new ReportDocument();
                        string query = "";


                        log.Error("Android - Inside GetSalaryData....");
                        // crystalReport.Load(HttpContext.Current.Server.MapPath("~/Salary_Slip_peremp.rpt"));
                        //DateTime dt = DateTime.Today;
                        //if (dr_hol.GetValue(2).ToString()=="C02")
                        //{
                        //    crystalReport.Load(HttpContext.Current.Server.MapPath("~/Salary_Slip_C02.rpt"));
                        //}
                        //else
                        //{
                        //    crystalReport.Load(HttpContext.Current.Server.MapPath("~/Salary_Slip.rpt"));
                        //}
                        string path1 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\");
                        string ot_applicable = d.getsinglestring("SELECT comp_logo from pay_company_master where comp_code = (select comp_code from pay_employee_master where emp_code='" + EMP_CODE + "')");
                        string companyimagepath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\" + ot_applicable);

                        crystalReport.Load(HttpContext.Current.Server.MapPath("~/Salary_Slip.rpt"));
                        string month_year = month_name + " " + thisYear;
                        // string month_year = thisMonth + " " + thisYear;
                        crystalReport.DataDefinition.FormulaFields["salary_monthyear"].Text = @"'" + month_year + "'";
                        crystalReport.DataDefinition.FormulaFields["company_image_path"].Text = @"'" + companyimagepath + "'";

                        if (dr_hol.GetValue(2).ToString().Equals("C01"))
                        { crystalReport.DataDefinition.FormulaFields["stamp"].Text = @"'" + path1 + "C01_stamp.jpg" + "'"; }
                        else
                        { crystalReport.DataDefinition.FormulaFields["stamp"].Text = @"'" + path1 + "C02_stamp.png" + "'"; }
                          query = "SELECT pay_pro_master.comp_code, COMPANY_NAME, COMP_ADDRESS1 as 'ADDRESS1', COMP_ADDRESS2 As 'ADDRESS2', COMP_CITY AS  'CITY', COMP_STATE as 'STATE', state_name as 'UnitState', unit_city as 'Unit_City', client as 'Client', grade, unit_code as 'Unitcode', ihms as 'ihms_code', Emp_Name, Emp_Code, Emp_Father, unit_name as 'Emp_City', Joining_Date, if(PAN_No is null or PAN_No='','IN PROCESS',PAN_No) AS 'UAN_No', if(PF_No is null or PF_No='','IN PROCESS',PF_No) AS PF_No,date_format(salary_date,'%d/%m/%Y') as  'PAN_No', if(ESI_No is null or ESI_No='','IN PROCESS',ESI_No) AS ESI_No, PerDayRate, Basic, Vda, emp_basic_vda AS 'basic_vda', hra_amount_salary AS 'hra', sal_bonus_gross AS 'Bonus_taxable', sal_bonus_after_gross 'bonus', leave_sal_gross 'leave_taxable', leave_sal_after_gross AS 'leaveDays', washing_salary AS 'washing', travelling_salary AS 'travelling', education_salary AS 'education', allowances_salary AS 'special_allo', cca_salary AS 'cca', other_allow AS 'other_allo', gratuity_gross AS 'Gratuity_taxable', gratuity_after_gross AS 'Gratuity', sal_pf AS 'PF', sal_esic AS 'ESIC', sal_ot AS 'ot_amount_salary', lwf_salary AS 'lwf', sal_uniform_rate AS 'Uniform', PT_AMOUNT AS 'pt', fine, advance_payment_mode AS 'advance', Total_Days_Present, Payment, Bank_holder_name, BANK_EMP_AC_CODE, PF_IFSC_CODE, PF_BANK_NAME, BANK_BRANCH, month_days as 'Working_Days', Bonus_Policy, ot_rate , esic_ot_applicable AS 'ESIC_OT', ot_hours, common_allow AS 'EMP_specialallow',absent_attendance_total, if(arrears_payment= 0, (IFNULL((SELECT  ROUND(SUM(pay_pro_master_arrears.Payment), 2) FROM pay_pro_master_arrears WHERE pay_pro_master_arrears.comp_code = pay_pro_master.comp_code AND pay_pro_master_arrears.client_code = pay_pro_master.client_code AND pay_pro_master_arrears.unit_code = pay_pro_master.unit_code AND pay_pro_master_arrears.emp_code = pay_pro_master.emp_code and salary_slip = 0  and pay_pro_master_arrears.payment_status = 1 GROUP BY pay_pro_master.EMP_CODE), 0)),arrears_payment) AS 'ot_policy_salary' FROM `pay_pro_master` WHERE `pay_pro_master`.`month` = '" + thisMonth + "' AND `pay_pro_master`.`year` = '" + thisYear + "' and `pay_pro_master`.`emp_code`='" + EMP_CODE + "' AND `pay_pro_master`.`comp_code` = '" + dr_hol.GetValue(2).ToString() + "'  AND payment_status= '1' and hdfc_type !='ot_bill' and employee_type IN ('Temporary', 'Permanent')";
                     
                        log.Error("salary query ...." + query);
                        DataTable dt = new DataTable();
                        MySqlCommand cmd = new MySqlCommand(query);
                        MySqlDataReader sda = null;
                        cmd.Connection = d.con;
                        d.con.Open();
                        sda = cmd.ExecuteReader();
                        dt.Load(sda);
                        d.con.Close();
                        crystalReport.Refresh();
                        crystalReport.SetDataSource(dt);
                        ExportOptions CrExportOptions;
                        DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
                        PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
                        string path = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Logs\\");
                        path = path.Replace("\\", "\\\\");
                        // changes folder location
                       //string path = FolderDetails.Logs;
                       
                        CrDiskFileDestinationOptions.DiskFileName = path + EMP_CODE + "_" + thisMonth + "_" + thisYear + ".pdf";
                        CrExportOptions = crystalReport.ExportOptions;
                        {
                            CrExportOptions.ExportDestinationType = ExportDestinationType.DiskFile;
                            CrExportOptions.ExportFormatType = ExportFormatType.PortableDocFormat;
                            CrExportOptions.DestinationOptions = CrDiskFileDestinationOptions;
                            CrExportOptions.FormatOptions = CrFormatTypeOptions;
                        }
                        crystalReport.Export();
                        CrDiskFileDestinationOptions = null;
                        CrExportOptions = null;
                        CrFormatTypeOptions = null;
                        crystalReport.Dispose();

                        auth = true;
                        log.Error("Android - Inside GetSalaryData....second call" + auth);
                        //return auth;

                    }
                    catch (Exception ex)
                    {
                        log.Error(ex.Message);
                        log.Error("Line Number : " + new System.Diagnostics.StackTrace(ex, true).GetFrame(0).GetFileLineNumber());

                        auth = false;
                        log.Error("Android - Inside GetSalaryData....Three call" + auth);
                        //return false;
                    }
                    finally
                    {
                        d.con.Close();
                        log.Error("Android - finally GetSalaryData....");
                    }


                    //auth = true;
                    // return auth;
                }

            }
            dr_hol.Dispose();
            cmd_hol.Dispose();
            d1.con1.Close();
            log.Error("Android - Inside GetSalaryData....final  call" + auth);
            return auth;
        }
        catch { }
        finally { d1.con1.Close(); }

        return auth;

    }


    // -------- Get Unit Lattitude,Longtitude And Distance ---------//
    public DataTable Getunit_Lattitude_Longtitude_Distance(string EMP_CODE)
    {
        DataTable userDetailsTable = new DataTable();
       
        userDetailsTable.Columns.Add(new DataColumn("UNIT_LATTITUDE", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("UNIT_LONGTITUDE", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("UNIT_DISTANCE", typeof(String)));

        try
        {

            log.Error("Android - Inside Getunit_Lattitude_Longtitude_Distance....");

            string query = "select unit_Lattitude as 'UNIT_LATTITUDE',unit_Longtitude as 'UNIT_LONGTITUDE',unit_distance as 'UNIT_DISTANCE' from pay_unit_master inner join pay_employee_master on pay_unit_master.comp_code=pay_employee_master.comp_code and pay_unit_master.unit_code=pay_employee_master.unit_code where pay_employee_master.emp_code='" + EMP_CODE + "'";

            MySqlCommand command = new MySqlCommand(query, d.con);
            d.con.Open();
            MySqlDataReader reader = command.ExecuteReader();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    userDetailsTable.Rows.Add(reader["UNIT_LATTITUDE"].ToString(), reader["UNIT_LONGTITUDE"].ToString(),
                        reader["UNIT_DISTANCE"].ToString());
                }
            }

            reader.Close();
            d.con.Close();
        }
        catch (Exception error_attendance)
        {
            log.Error(error_attendance.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_attendance, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally Getunit_Lattitude_Longtitude_Distance....");
        }
        return userDetailsTable;
    }


    //Employee Attendance send Android Mobile old android apk version 14
    public void Employee_Attendance_Apply(string unit_unitlatitude, string unit_unitlongtitude, string unit_distance, string unit_empaddress,
        string unit_emplatitude, string unit_emplongtitude, string emp_code, string mobile_imei, string attendances_click, string Upload_Image_base64)
    {
        int res;
        String query1 = "";
       

        if (!Directory.Exists(FolderDetails.attendance_images))
        {
            Directory.CreateDirectory(FolderDetails.attendance_images);
        }
        try
        {

            log.Error("Android - Inside Employee Attendances Apply");

            

            if (attendances_click == "Attendances_intime")
            {
                string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
                string image_name = emp_code + "_Intime_" + currentdate2 + ".png";

                //query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Attendances_intime,mobile_imei_no,Attendances_intime_images) values ((select comp_code from pay_employee_master where emp_code='" + emp_code + "'),(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'),'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "',(select emp_name from pay_employee_master where emp_code='" + emp_code + "'),now(),now(),'" + mobile_imei + "','" + image_name + "')";

                //time zone change 
                //query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Attendances_intime,mobile_imei_no,Attendances_intime_images) values ((select comp_code from pay_employee_master where emp_code='" + emp_code + "'),(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'),'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "',(select emp_name from pay_employee_master where emp_code='" + emp_code + "'),now(),now(),'" + mobile_imei + "','" + image_name + "')";

                //query select  only one date
                query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Attendances_intime,mobile_imei_no,Attendances_intime_images,indicate_offline_online_intime) select comp_code,unit_code ,'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "', emp_name ,now(),now(),'" + mobile_imei + "','" + image_name + "'.'Online' from pay_employee_master where `emp_code` = '" + emp_code + "' and emp_code not in (select emp_code from pay_android_attendance_logs where emp_code='" + emp_code + "' and date(Date_Time)=curdate()) limit 1";

                string verificationname = "Attendances_intime";
                log.Error("Android - Finally Employee INlocation intimequery ...." + query1);
                Base64ToImage(Upload_Image_base64, emp_code, verificationname, currentdate2);


            }
            else if (attendances_click == "Attendances_outtime")
            {
                string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
                string image_name = emp_code + "_Outtime_" + currentdate2 + ".png";
                //query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Attendances_outtime,mobile_imei_no,Attendances_outtime_images) values ((select comp_code from pay_employee_master where emp_code='" + emp_code + "'),(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'),'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "',(select emp_name from pay_employee_master where emp_code='" + emp_code + "'),now(),now(),'" + mobile_imei + "','" + image_name + "')";
                query1 = "UPDATE pay_android_attendance_logs SET Attendances_outtime=now(),Attendances_outtime_images='" + image_name + "',indicate_offline_online_outtime='Online' WHERE id = (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as t)";
                string verificationname = "Attendances_outtime";
                log.Error("Android - Finally Employee INlocation outtimequery ...." + query1);
                Base64ToImage(Upload_Image_base64, emp_code, verificationname, currentdate2);

            }
            else if (attendances_click == "Attendances_cameraintime")
            {
                string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
                string image_name = emp_code + "_cameraIntime_" + currentdate2 + ".png";
                //query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Camera_intime,mobile_imei_no,Camera_intime_images) values ((select comp_code from pay_employee_master where emp_code='" + emp_code + "'),(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'),'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "',(select emp_name from pay_employee_master where emp_code='" + emp_code + "'),now(),now(),'" + mobile_imei + "','" + image_name + "')";
                // time zone changes
                // query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Camera_intime,mobile_imei_no,Camera_intime_images) values ((select comp_code from pay_employee_master where emp_code='" + emp_code + "'),(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'),'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "',(select emp_name from pay_employee_master where emp_code='" + emp_code + "'),now(),now(),'" + mobile_imei + "','" + image_name + "')";

                query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Camera_intime,mobile_imei_no,Camera_intime_images,indicate_offline_online_intime) select comp_code ,unit_code ,'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "', emp_name,now(),now(),'" + mobile_imei + "','" + image_name + "','Online' from pay_employee_master where `emp_code` = '" + emp_code + "' and emp_code not in (select emp_code from pay_android_attendance_logs where emp_code='" + emp_code + "' and date(Date_Time)=curdate()) limit 1";


                string verificationname = "Attendances_cameraintime";
                log.Error("Android - Finally Employee outlocation cameraintimequery ...." + query1);
                Base64ToImage(Upload_Image_base64, emp_code, verificationname, currentdate2);
                // log.Error("Android - Inside Employee Attendances Apply" + Upload_Image_base64 + "/////" + verificationname);
            }
            else if (attendances_click == "Attendances_cameraouttime")
            {
                string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
                string image_name = emp_code + "_camerouttime_" + currentdate2 + ".png";
                //query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Camera_outtime,mobile_imei_no,Camera_outtime) values ((select comp_code from pay_employee_master where emp_code='" + emp_code + "'),(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'),'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "',(select emp_name from pay_employee_master where emp_code='" + emp_code + "'),now(),now(),'" + mobile_imei + "','" + image_name + "')";
                // query1 = "UPDATE pay_android_attendance_logs SET Camera_outtime=now(), Camera_outtime_images='" + image_name + "'  WHERE id = (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as t)";
                //tome zone changes
                query1 = "UPDATE pay_android_attendance_logs SET Camera_outtime=now(), Camera_outtime_images='" + image_name + "',indicate_offline_online_outtime='Online'  WHERE id = (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as t)";

                log.Error("Android - Finally Employee outlocation cameraouttimequery ...." + query1);
                string verificationname = attendances_click;
                Base64ToImage(Upload_Image_base64, emp_code, verificationname, currentdate2);
            }

            MySqlCommand command = new MySqlCommand(query1, d.con);
            d.con.Open();
            command.ExecuteNonQuery();

            d.con.Close();

            String split_length = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            int date = split_length.ToString().IndexOf('/');
            int day = int.Parse(split_length.ToString().Substring(0, 2));
            int months = int.Parse(split_length.ToString().Substring(3, 2));
            int years = int.Parse(split_length.ToString().Substring(6, 4));
            log.Error("Attendances Date format display split_length:" + split_length + " day:" + day + " months:" + months + " years:" + years);
            log.Error("Android - insert query " + "INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(months, years, 1) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE," + months + "," + years + "," + CountDay(months, years, 1) + "," + CountDay(months, years, 3) + "," + CountDay(months, years, 1) + "," + d.PrintSundays(months, years, 2) + " FROM pay_employee_master inner join pay_attendance_muster on pay_employee_master.emp_code=pay_attendance_muster.emp_code and pay_employee_master.comp_code=pay_attendance_muster.comp_code and pay_employee_master.unit_code=pay_attendance_muster.unit_code WHERE (pay_employee_master.LEFT_REASON='' || pay_employee_master.LEFT_REASON is null) AND pay_employee_master.EMP_CODE NOT IN (SELECT EMP_CODE FROM pay_attendance_muster  WHERE COMP_CODE in (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_attendance_muster.MONTH = '" + months + "' AND pay_attendance_muster.YEAR='" + years + "') AND pay_employee_master.COMP_CODE in (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_employee_master.UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'))");
            log.Error("Android - insert query " + "INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(months, years, 1) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE," + months + "," + years + "," + CountDay(months, years, 1) + "," + CountDay(months, years, 3) + "," + CountDay(months, years, 1) + "," + d.PrintSundays(months, years, 3) + " FROM pay_employee_master inner join pay_attendance_muster on pay_employee_master.emp_code=pay_attendance_muster.emp_code and pay_employee_master.comp_code=pay_attendance_muster.comp_code and pay_employee_master.unit_code=pay_attendance_muster.unit_code WHERE (pay_employee_master.LEFT_REASON='' || pay_employee_master.LEFT_REASON is null) AND pay_employee_master.EMP_CODE NOT IN (SELECT EMP_CODE FROM pay_attendance_muster  WHERE COMP_CODE in (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_attendance_muster.MONTH = '" + months + "' AND pay_attendance_muster.YEAR='" + years + "') AND pay_employee_master.COMP_CODE in (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_employee_master.UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'))");

            // vinod sir said comment that query
                                    // d.operation("INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(months, years, 1) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE," + months + "," + years + "," + CountDay(months, years, 1) + "," + CountDay(months, years, 3) + "," + CountDay(months, years, 1) + "," + d.PrintSundays(months, years, 2) + " FROM pay_employee_master WHERE (pay_employee_master.LEFT_REASON='' || pay_employee_master.LEFT_REASON is null) AND pay_employee_master.EMP_CODE NOT IN (SELECT EMP_CODE FROM pay_attendance_muster WHERE COMP_CODE in (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_attendance_muster.MONTH = '" + months + "' AND pay_attendance_muster.YEAR='" + years + "') AND pay_employee_master.COMP_CODE in (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_employee_master.UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'))");

            string tempflag = d.getsinglestring("select  android_att_flag from pay_client_master where comp_code=(select comp_code from pay_employee_master where emp_code='" + emp_code + "') and client_code=(select client_code from  pay_employee_master where emp_code='" + emp_code + "')");

            if (tempflag == "yes")
            {
                // P Falg replays A
                //d.operation("INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(months, years, 3) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE," + months + "," + years + "," + CountDay(months, years, 1) + "," + CountDay(months, years, 3) + "," + CountDay(months, years, 1) + "," + d.PrintSundays(months, years, 4) + " FROM pay_employee_master inner join pay_attendance_muster on pay_employee_master.emp_code=pay_attendance_muster.emp_code and pay_employee_master.comp_code=pay_attendance_muster.comp_code and pay_employee_master.unit_code=pay_attendance_muster.unit_code WHERE (pay_employee_master.LEFT_REASON='' || pay_employee_master.LEFT_REASON is null) AND pay_employee_master.EMP_CODE NOT IN (SELECT EMP_CODE FROM pay_attendance_muster  WHERE COMP_CODE in (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_attendance_muster.MONTH = '" + months + "' AND pay_attendance_muster.YEAR='" + years + "') AND pay_employee_master.COMP_CODE in (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_employee_master.UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'))");
                log.Error("Android inset =:- " + "INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(months, years, 3) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE," + months + "," + years + "," + CountDay(months, years, 1) + "," + CountDay(months, years, 3) + "," + CountDay(months, years, 1) + "," + d.PrintSundays(months, years, 4) + " from `pay_employee_master` WHERE `comp_code` = (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') and unit_code = (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') and employee_type = 'Permanent' and (pay_employee_master.LEFT_REASON='' || pay_employee_master.LEFT_REASON is null) AND `EMP_CODE` NOT IN (SELECT `emp_code` FROM `pay_attendance_muster` WHERE `comp_code` = (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') AND `MONTH` = '" + months + "' AND `YEAR` = '" + years + "'))");
                // d.operation("INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(months, years, 3) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE," + months + "," + years + "," + CountDay(months, years, 1) + "," + CountDay(months, years, 3) + "," + CountDay(months, years, 1) + "," + d.PrintSundays(months, years, 4) + " from `pay_employee_master` WHERE `comp_code` = (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') and unit_code = (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') and employee_type = 'Permanent' and (pay_employee_master.LEFT_REASON='' || pay_employee_master.LEFT_REASON is null) AND `EMP_CODE` NOT IN (SELECT `emp_code` FROM `pay_attendance_muster` WHERE `comp_code` = (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') AND `MONTH` = '" + months + "' AND `YEAR` = '" + years + "'))");

                d.operation("INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(months, years, 3) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE," + months + "," + years + "," + CountDay(months, years, 1) + "," + CountDay(months, years, 3) + "," + CountDay(months, years, 1) + "," + d.PrintSundays(months, years, 4) + " from `pay_employee_master` WHERE `comp_code` = (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') and unit_code = (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') and employee_type = 'Permanent' and (pay_employee_master.LEFT_REASON='' || pay_employee_master.LEFT_REASON is null) AND `EMP_CODE` NOT IN (SELECT `emp_code` FROM `pay_attendance_muster` WHERE `comp_code` = (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') and unit_code=(select unit_CODE from pay_employee_master where emp_code='" + emp_code + "') AND `MONTH` = '" + months + "' AND `YEAR` = '" + years + "'))");

                string temp1 = d.getsinglestring("select trim(attendance_id) from pay_employee_master where emp_code = '" + emp_code + "'");
                log.Error("Android - temp1" + temp1);
                if (attendances_click == "Attendances_outtime")
                {
                    if (temp1 == "8")
                    {
                        //string query = "Android - 8 hour:" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'";
                        //log.Error("Android - 8 hour:" + query);
                        log.Error("Android -Attendances_outtime 8 hour pay_attendance_muster :" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                        d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                        //log.Error("Android -Attendances_outtime 8 hour pay_attendance_muster :" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                    }
                    else if (temp1 == "12")
                    {
                        log.Error("Android -Attendances_outtime 12 hour pay_attendance_muster :" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('12:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('6:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                        d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('12:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('6:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                    }
                    else
                    {
                        log.Error("Android -Attendances_outtime 0 hour pay_attendance_muster :" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                        d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                    }
                }
                else if (attendances_click == "Attendances_cameraouttime")
                {
                    if (temp1 == "8")
                    {
                        //string query12 = "Android - camera 8 hour:" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'";
                        //log.Error("Android - camera 8 hour:" + query12);
                        log.Error("Android -Attendances_cameraouttime 8 hour pay_attendance_muster:" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                        d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                    }
                    else if (temp1 == "12")
                    {
                        log.Error("Android -Attendances_cameraouttime 12 hour pay_attendance_muster:" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('12:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('6:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                        d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('12:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('6:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                    }
                    else
                    {
                        log.Error("Android -Attendances_cameraouttime 0 hour pay_attendance_muster :" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                        d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");


                    }

                }

            }

        }

        catch (Exception error_leave_apply)
        {
            log.Error(error_leave_apply.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_apply, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally Employee Attendances Apply....");
        }

    }


    //Employee Attendance send Android Mobile new version apk version 15
    public void Employee_Attendance_Apply_New(string unit_unitlatitude, string unit_unitlongtitude, string unit_distance, string unit_empaddress,
        string unit_emplatitude, string unit_emplongtitude, string emp_code, string mobile_imei, string attendances_click, string Upload_Image_base64, 
        string indicate_offline_online,string offline_date )
    {
        int res;
        String query1="";
        string client_code = "", shiftwiseflag = "", temp1="";
        if (!Directory.Exists(FolderDetails.attendance_images))
        {
            Directory.CreateDirectory(FolderDetails.attendance_images);
        }
        try
        {
           
            log.Error("Android - Inside Employee Attendances Apply");

            DataSet dataSetEmployeedetails = d.getData(" select  client_code,shiftwise_emp,trim(attendance_id) as attendance_id  from pay_employee_master where emp_code='" + emp_code + "'");
            client_code = dataSetEmployeedetails.Tables[0].Rows[0]["client_code"].ToString();
            shiftwiseflag = dataSetEmployeedetails.Tables[0].Rows[0]["shiftwise_emp"].ToString();
            temp1 = dataSetEmployeedetails.Tables[0].Rows[0]["attendance_id"].ToString();

            if (attendances_click == "Attendances_intime")
            {
                string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
               string image_name = emp_code + "_Intime_" + currentdate2 + ".png";

                //query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Attendances_intime,mobile_imei_no,Attendances_intime_images) values ((select comp_code from pay_employee_master where emp_code='" + emp_code + "'),(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'),'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "',(select emp_name from pay_employee_master where emp_code='" + emp_code + "'),now(),now(),'" + mobile_imei + "','" + image_name + "')";

                //time zone change 
                //query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Attendances_intime,mobile_imei_no,Attendances_intime_images) values ((select comp_code from pay_employee_master where emp_code='" + emp_code + "'),(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'),'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "',(select emp_name from pay_employee_master where emp_code='" + emp_code + "'),now(),now(),'" + mobile_imei + "','" + image_name + "')";

                if (indicate_offline_online == "Online")
                {
                    if (client_code == "LNT" && shiftwiseflag == "Shiftwise")
                    {
                        query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Attendances_intime,mobile_imei_no,Attendances_intime_images,indicate_offline_online_intime) select comp_code,unit_code ,'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "', emp_name ,now(),now(),'" + mobile_imei + "','" + image_name + "','" + indicate_offline_online + "' from pay_employee_master where `emp_code` = '" + emp_code + "'";
                    }
                    else
                    {
                        query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Attendances_intime,mobile_imei_no,Attendances_intime_images,indicate_offline_online_intime) select comp_code,unit_code ,'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "', emp_name ,now(),now(),'" + mobile_imei + "','" + image_name + "','" + indicate_offline_online + "' from pay_employee_master where `emp_code` = '" + emp_code + "' and emp_code not in (select emp_code from pay_android_attendance_logs where emp_code='" + emp_code + "' and date(Date_Time)=curdate()) limit 1";
                    }
                    //query select  only one date
                    query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Attendances_intime,mobile_imei_no,Attendances_intime_images,indicate_offline_online_intime) select comp_code,unit_code ,'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "', emp_name ,now(),now(),'" + mobile_imei + "','" + image_name + "','" + indicate_offline_online + "' from pay_employee_master where `emp_code` = '" + emp_code + "' and emp_code not in (select emp_code from pay_android_attendance_logs where emp_code='" + emp_code + "' and date(Date_Time)=curdate()) limit 1";
                    string verificationname = "Attendances_intime";
                    log.Error("Android - Finally Employee INlocation intimequery ...." + query1);
                    Base64ToImage(Upload_Image_base64, emp_code, verificationname, currentdate2);
                }
                else
                {
                    if (client_code == "LNT" && shiftwiseflag == "Shiftwise")
                    {
                        query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Attendances_intime,mobile_imei_no,Attendances_intime_images,indicate_offline_online_intime) select comp_code,unit_code ,'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "', emp_name ,now(),now(),'" + mobile_imei + "','" + image_name + "','" + indicate_offline_online + "' from pay_employee_master where `emp_code` = '" + emp_code + "'";
                    }
                    else
                    {
                        query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Attendances_intime,mobile_imei_no,Attendances_intime_images,indicate_offline_online_intime) select comp_code,unit_code ,'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "', emp_name ,now(),now(),'" + mobile_imei + "','" + image_name + "','" + indicate_offline_online + "' from pay_employee_master where `emp_code` = '" + emp_code + "' and emp_code not in (select emp_code from pay_android_attendance_logs where emp_code='" + emp_code + "' and date(Date_Time)=curdate()) limit 1";
                    }
                    string verificationname = "Attendances_intime";
                    log.Error("Android - Finally Employee INlocation intimequery ...." + query1);
                    Base64ToImage(Upload_Image_base64, emp_code, verificationname, currentdate2);
                }


            }
            else if (attendances_click == "Attendances_outtime")
            {
                string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
                string image_name = emp_code + "_Outtime_" + currentdate2 + ".png";

                string offline_currentdate2="", offline_image_name="", offlineDay="", offlineMonths="", offlineYears="";

                if (offline_date != "" && indicate_offline_online == "Offline")
                {
                    offline_currentdate2 = offline_date.ToString().Replace("/", "_");
                    offline_image_name = emp_code + "_Outtime_" + offline_currentdate2 + ".png";

                     offlineDay = offline_date.ToString().Substring(0, 2);
                     offlineMonths = offline_date.ToString().Substring(3, 2);
                     offlineYears = offline_date.ToString().Substring(6, 4);
                }
               
                if (indicate_offline_online == "Online")
                {
                    //query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Attendances_outtime,mobile_imei_no,Attendances_outtime_images) values ((select comp_code from pay_employee_master where emp_code='" + emp_code + "'),(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'),'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "',(select emp_name from pay_employee_master where emp_code='" + emp_code + "'),now(),now(),'" + mobile_imei + "','" + image_name + "')";
                    query1 = "UPDATE pay_android_attendance_logs SET Attendances_outtime=now(),Attendances_outtime_images='" + image_name + "',indicate_offline_online_outtime='" + indicate_offline_online + "' WHERE id = (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as t)";
                    string verificationname = "Attendances_outtime";
                    log.Error("Android - Finally Employee INlocation outtimequery ...." + query1);
                    Base64ToImage(Upload_Image_base64, emp_code, verificationname, currentdate2);

                }
                else if (indicate_offline_online == "Offline")
                {
                    query1 = "UPDATE pay_android_attendance_logs SET Attendances_outtime=now(),Attendances_outtime_images='" + offline_image_name + "',indicate_offline_online_outtime='" + indicate_offline_online + "' WHERE DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + offlineYears + "-" + offlineMonths + "-" + offlineDay + "','%Y-%m-%d') and emp_code='" + emp_code + "'";
                    string verificationname = "Attendances_outtime";
                    log.Error("Android - Finally Employee INlocation outtimequery offline query ...." + query1);
                    Base64ToImage(Upload_Image_base64, emp_code, verificationname, offline_currentdate2);

                }
                else
                {
                    query1 = "UPDATE pay_android_attendance_logs SET Attendances_outtime=now(),Attendances_outtime_images='" + image_name + "',indicate_offline_online_outtime='" + indicate_offline_online + "' WHERE id = (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as t)";
                    string verificationname = "Attendances_outtime";
                    log.Error("Android - Finally Employee INlocation outtimequery ...." + query1);
                    Base64ToImage(Upload_Image_base64, emp_code, verificationname, currentdate2);
                }


            }
            else if (attendances_click == "Attendances_cameraintime")
            {
                string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
                string image_name = emp_code + "_cameraIntime_" + currentdate2 + ".png";
                //query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Camera_intime,mobile_imei_no,Camera_intime_images) values ((select comp_code from pay_employee_master where emp_code='" + emp_code + "'),(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'),'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "',(select emp_name from pay_employee_master where emp_code='" + emp_code + "'),now(),now(),'" + mobile_imei + "','" + image_name + "')";
                // time zone changes
               // query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Camera_intime,mobile_imei_no,Camera_intime_images) values ((select comp_code from pay_employee_master where emp_code='" + emp_code + "'),(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'),'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "',(select emp_name from pay_employee_master where emp_code='" + emp_code + "'),now(),now(),'" + mobile_imei + "','" + image_name + "')";

                if (indicate_offline_online == "Online")
                {
                    if (client_code == "LNT" && shiftwiseflag == "Shiftwise")
                    {
                        query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Camera_intime,mobile_imei_no,Camera_intime_images,indicate_offline_online_intime) select comp_code ,unit_code ,'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "', emp_name,now(),now(),'" + mobile_imei + "','" + image_name + "','" + indicate_offline_online + "' from pay_employee_master where `emp_code` = '" + emp_code + "'";
                    }
                    else
                    {
                        query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Camera_intime,mobile_imei_no,Camera_intime_images,indicate_offline_online_intime) select comp_code ,unit_code ,'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "', emp_name,now(),now(),'" + mobile_imei + "','" + image_name + "','" + indicate_offline_online + "' from pay_employee_master where `emp_code` = '" + emp_code + "' and emp_code not in (select emp_code from pay_android_attendance_logs where emp_code='" + emp_code + "' and date(Date_Time)=curdate()) limit 1";
                    }

                    string verificationname = "Attendances_cameraintime";
                    log.Error("Android - Finally Employee outlocation cameraintimequery ...." + query1);
                    Base64ToImage(Upload_Image_base64, emp_code, verificationname, currentdate2);
                    // log.Error("Android - Inside Employee Attendances Apply" + Upload_Image_base64 + "/////" + verificationname);
                
                }
                else
                {
                    if (client_code == "LNT" && shiftwiseflag == "Shiftwise")
                    {
                        query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Camera_intime,mobile_imei_no,Camera_intime_images,indicate_offline_online_intime) select comp_code ,unit_code ,'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "', emp_name,now(),now(),'" + mobile_imei + "','" + image_name + "','" + indicate_offline_online + "' from pay_employee_master where `emp_code` = '" + emp_code + "' ";
                    }
                    else
                    {
                        query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Camera_intime,mobile_imei_no,Camera_intime_images,indicate_offline_online_intime) select comp_code ,unit_code ,'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "', emp_name,now(),now(),'" + mobile_imei + "','" + image_name + "','" + indicate_offline_online + "' from pay_employee_master where `emp_code` = '" + emp_code + "' and emp_code not in (select emp_code from pay_android_attendance_logs where emp_code='" + emp_code + "' and date(Date_Time)=curdate()) limit 1";
                    }

                    string verificationname = "Attendances_cameraintime";
                    log.Error("Android - Finally Employee outlocation cameraintimequery ...." + query1);
                    Base64ToImage(Upload_Image_base64, emp_code, verificationname, currentdate2);
                    
                }
            }
            else if (attendances_click == "Attendances_cameraouttime")
            {
                string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
                string image_name = emp_code + "_camerouttime_" + currentdate2 + ".png";

                string offline_currentdate2 = "", offline_image_name = "", offlineDay = "", offlineMonths = "", offlineYears = "";

                if (offline_date != "" && indicate_offline_online == "Offline")
                {
                    offline_currentdate2 = offline_date.ToString().Replace("/", "_");
                    offline_image_name = emp_code + "_camerouttime_" + offline_currentdate2 + ".png";

                    offlineDay = offline_date.ToString().Substring(0, 2);
                    offlineMonths = offline_date.ToString().Substring(3, 2);
                    offlineYears = offline_date.ToString().Substring(6, 4);
                }


                //query1 = "insert into pay_android_attendance_logs (comp_code,UNIT_CODE,EMP_CODE,UNIT_LATITUDE,UNIT_LONGTUTDE,EMP_LATITUDE,EMP_LONGTUTDE,DISTANCES,ADDRESS,EMP_NAME,Date_Time,Camera_outtime,mobile_imei_no,Camera_outtime) values ((select comp_code from pay_employee_master where emp_code='" + emp_code + "'),(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'),'" + emp_code + "','" + unit_unitlatitude + "','" + unit_unitlongtitude + "','" + unit_emplatitude + "','" + unit_emplongtitude + "','" + unit_distance + "','" + unit_empaddress + "',(select emp_name from pay_employee_master where emp_code='" + emp_code + "'),now(),now(),'" + mobile_imei + "','" + image_name + "')";
                // query1 = "UPDATE pay_android_attendance_logs SET Camera_outtime=now(), Camera_outtime_images='" + image_name + "'  WHERE id = (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as t)";
                //tome zone changes

                if (indicate_offline_online == "Online")
                {
                    query1 = "UPDATE pay_android_attendance_logs SET Camera_outtime=now(), Camera_outtime_images='" + image_name + "',indicate_offline_online_outtime='" + indicate_offline_online + "'  WHERE id = (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as t)";
                    log.Error("Android - Finally Employee outlocation cameraouttimequery ...." + query1);
                    string verificationname = attendances_click;
                    Base64ToImage(Upload_Image_base64, emp_code, verificationname, currentdate2);
                }
                else if (indicate_offline_online == "Offline")
                {
                    query1 = "UPDATE pay_android_attendance_logs SET Camera_outtime=now(), Camera_outtime_images='" + offline_image_name + "',indicate_offline_online_outtime='" + indicate_offline_online + "'  WHERE DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + offlineYears + "-" + offlineMonths + "-" + offlineDay + "','%Y-%m-%d') and emp_code='" + emp_code + "'";
                    log.Error("Android - Finally Employee outlocation cameraouttimequery offline query ...." + query1);
                    string verificationname = attendances_click;
                    Base64ToImage(Upload_Image_base64, emp_code, verificationname, offline_currentdate2);
                }
                else {
                    query1 = "UPDATE pay_android_attendance_logs SET Camera_outtime=now(), Camera_outtime_images='" + image_name + "',indicate_offline_online_outtime='" + indicate_offline_online + "'  WHERE id = (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as t)";
                    log.Error("Android - Finally Employee outlocation cameraouttimequery ...." + query1);
                    string verificationname = attendances_click;
                    Base64ToImage(Upload_Image_base64, emp_code, verificationname, currentdate2);
                
                }
                
                //query1 = "UPDATE pay_android_attendance_logs SET Camera_outtime=now(), Camera_outtime_images='" + image_name + "',indicate_offline_online='" + indicate_offline_online + "'  WHERE id = (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as t)";
                
            }

            MySqlCommand command = new MySqlCommand(query1, d.con);
            d.con.Open();
            command.ExecuteNonQuery();

            d.con.Close();

            String split_length = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            int date = split_length.ToString().IndexOf('/');
            int  day = int.Parse(split_length.ToString().Substring(0, 2));
            int months = int.Parse(split_length.ToString().Substring(3, 2));
            int  years = int.Parse(split_length.ToString().Substring(6, 4));
            int monthafter, yearafter;
            monthafter = months; yearafter = years;
            int offDate = 0, offDay = 0, offMonths = 0, offYears = 0;
            string offlineDate = "";
            if (offline_date != "" && indicate_offline_online == "Offline")
            {
                // offline date get

                offlineDate=offline_date.ToString().Substring(0, 10);
                offDate = offline_date.ToString().IndexOf("/");
                offDay = int.Parse(offline_date.ToString().Substring(0, 2));
                offMonths = int.Parse(offline_date.ToString().Substring(3, 2));
                offYears = int.Parse(offline_date.ToString().Substring(6, 4));
            }

            log.Error("Attendances Date format display split_length:" + split_length + " day:" + day + " months:" + months + " years:" + years);
           
            log.Error("Android - insert query_1 " + "INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(months, years, 1) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE," + months + "," + years + "," + CountDay(months, years, 1) + "," + CountDay(months, years, 3) + "," + CountDay(months, years, 1) + "," + d.PrintSundays(months, years, 2) + " FROM pay_employee_master inner join pay_attendance_muster on pay_employee_master.emp_code=pay_attendance_muster.emp_code and pay_employee_master.comp_code=pay_attendance_muster.comp_code and pay_employee_master.unit_code=pay_attendance_muster.unit_code WHERE (pay_employee_master.LEFT_REASON='' || pay_employee_master.LEFT_REASON is null) AND pay_employee_master.EMP_CODE NOT IN (SELECT EMP_CODE FROM pay_attendance_muster  WHERE COMP_CODE in (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_attendance_muster.MONTH = '" + months + "' AND pay_attendance_muster.YEAR='" + years + "') AND pay_employee_master.COMP_CODE in (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_employee_master.UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'))");
            
            log.Error("Android - insert query_new " + "INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(months, years, 3) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE," + months + "," + years + "," + CountDay(months, years, 1) + "," + CountDay(months, years, 3) + "," + CountDay(months, years, 1) + "," + d.PrintSundays(months, years, 5) + " FROM pay_employee_master left outer join pay_attendance_muster on pay_employee_master.emp_code=pay_attendance_muster.emp_code and pay_employee_master.comp_code=pay_attendance_muster.comp_code and pay_employee_master.unit_code=pay_attendance_muster.unit_code WHERE (pay_employee_master.LEFT_REASON='' || pay_employee_master.LEFT_REASON is null) AND pay_employee_master.EMP_CODE NOT IN (SELECT EMP_CODE FROM pay_attendance_muster  WHERE COMP_CODE in (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_attendance_muster.MONTH = '" + months + "' AND pay_attendance_muster.YEAR='" + years + "') AND pay_employee_master.COMP_CODE in (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_employee_master.UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'))");

            log.Error("Android - insert query_other_client " + "INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(months, years, 3) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE," + months + "," + years + "," + CountDay(months, years, 1) + "," + CountDay(months, years, 3) + "," + CountDay(months, years, 1) + "," + d.PrintSundays(months, years, 4) + " from `pay_employee_master` WHERE `comp_code` = (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') and unit_code = (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') and employee_type = 'Permanent' and (pay_employee_master.LEFT_REASON='' || pay_employee_master.LEFT_REASON is null) AND `EMP_CODE` NOT IN (SELECT `emp_code` FROM `pay_attendance_muster` WHERE `comp_code` = (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') and unit_code=(select unit_CODE from pay_employee_master where emp_code='" + emp_code + "') AND `MONTH` = '" + months + "' AND `YEAR` = '" + years + "'))");
           

            log.Error("Android - insert query_2 " + "INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(months, years, 1) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE," + months + "," + years + "," + CountDay(months, years, 1) + "," + CountDay(months, years, 3) + "," + CountDay(months, years, 1) + "," + d.PrintSundays(months, years, 3) + " FROM pay_employee_master inner join pay_attendance_muster on pay_employee_master.emp_code=pay_attendance_muster.emp_code and pay_employee_master.comp_code=pay_attendance_muster.comp_code and pay_employee_master.unit_code=pay_attendance_muster.unit_code WHERE (pay_employee_master.LEFT_REASON='' || pay_employee_master.LEFT_REASON is null) AND pay_employee_master.EMP_CODE NOT IN (SELECT EMP_CODE FROM pay_attendance_muster  WHERE COMP_CODE in (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_attendance_muster.MONTH = '" + months + "' AND pay_attendance_muster.YEAR='" + years + "') AND pay_employee_master.COMP_CODE in (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_employee_master.UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'))");

            log.Error("Vinod Sir Commend Query : =" + "INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(months, years, 1) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE," + months + "," + years + "," + CountDay(months, years, 1) + "," + CountDay(months, years, 3) + "," + CountDay(months, years, 1) + "," + d.PrintSundays(months, years, 2) + " FROM pay_employee_master WHERE (pay_employee_master.LEFT_REASON='' || pay_employee_master.LEFT_REASON is null) AND pay_employee_master.EMP_CODE NOT IN (SELECT EMP_CODE FROM pay_attendance_muster WHERE COMP_CODE in (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_attendance_muster.MONTH = '" + months + "' AND pay_attendance_muster.YEAR='" + years + "') AND pay_employee_master.COMP_CODE in (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_employee_master.UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'))");

            // vinod sir said comment that query
           // d.operation("INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(months, years, 1) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE," + months + "," + years + "," + CountDay(months, years, 1) + "," + CountDay(months, years, 3) + "," + CountDay(months, years, 1) + "," + d.PrintSundays(months, years, 2) + " FROM pay_employee_master WHERE (pay_employee_master.LEFT_REASON='' || pay_employee_master.LEFT_REASON is null) AND pay_employee_master.EMP_CODE NOT IN (SELECT EMP_CODE FROM pay_attendance_muster WHERE COMP_CODE in (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_attendance_muster.MONTH = '" + months + "' AND pay_attendance_muster.YEAR='" + years + "') AND pay_employee_master.COMP_CODE in (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_employee_master.UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'))");

            string tempflag = d.getsinglestring("select  android_att_flag from pay_client_master where comp_code=(select comp_code from pay_employee_master where emp_code='" + emp_code + "') and client_code=(select client_code from  pay_employee_master where emp_code='" + emp_code + "')");

            if (tempflag == "yes")
            {
                // P Falg replays A
                //d.operation("INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(months, years, 3) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE," + months + "," + years + "," + CountDay(months, years, 1) + "," + CountDay(months, years, 3) + "," + CountDay(months, years, 1) + "," + d.PrintSundays(months, years, 4) + " FROM pay_employee_master inner join pay_attendance_muster on pay_employee_master.emp_code=pay_attendance_muster.emp_code and pay_employee_master.comp_code=pay_attendance_muster.comp_code and pay_employee_master.unit_code=pay_attendance_muster.unit_code WHERE (pay_employee_master.LEFT_REASON='' || pay_employee_master.LEFT_REASON is null) AND pay_employee_master.EMP_CODE NOT IN (SELECT EMP_CODE FROM pay_attendance_muster  WHERE COMP_CODE in (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_attendance_muster.MONTH = '" + months + "' AND pay_attendance_muster.YEAR='" + years + "') AND pay_employee_master.COMP_CODE in (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_employee_master.UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'))");
                log.Error("Android inset =:- " + "INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(months, years, 3) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE," + months + "," + years + "," + CountDay(months, years, 1) + "," + CountDay(months, years, 3) + "," + CountDay(months, years, 1) + "," + d.PrintSundays(months, years, 4) + " from `pay_employee_master` WHERE `comp_code` = (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') and unit_code = (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') and employee_type = 'Permanent' and (pay_employee_master.LEFT_REASON='' || pay_employee_master.LEFT_REASON is null) AND `EMP_CODE` NOT IN (SELECT `emp_code` FROM `pay_attendance_muster` WHERE `comp_code` = (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') AND `MONTH` = '" + months + "' AND `YEAR` = '" + years + "'))");
               // d.operation("INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(months, years, 3) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE," + months + "," + years + "," + CountDay(months, years, 1) + "," + CountDay(months, years, 3) + "," + CountDay(months, years, 1) + "," + d.PrintSundays(months, years, 4) + " from `pay_employee_master` WHERE `comp_code` = (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') and unit_code = (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') and employee_type = 'Permanent' and (pay_employee_master.LEFT_REASON='' || pay_employee_master.LEFT_REASON is null) AND `EMP_CODE` NOT IN (SELECT `emp_code` FROM `pay_attendance_muster` WHERE `comp_code` = (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') AND `MONTH` = '" + months + "' AND `YEAR` = '" + years + "'))");
                log.Error("Android inset =:- " + "INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(months, years, 3) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE," + months + "," + years + "," + CountDay(months, years, 1) + "," + CountDay(months, years, 3) + "," + CountDay(months, years, 1) + "," + d.PrintSundays(months, years, 4) + " from `pay_employee_master` WHERE `comp_code` = (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') and unit_code = (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') and employee_type = 'Permanent' and (pay_employee_master.LEFT_REASON='' || pay_employee_master.LEFT_REASON is null) AND `EMP_CODE` NOT IN (SELECT `emp_code` FROM `pay_attendance_muster` WHERE `comp_code` = (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') and unit_code=(select unit_CODE from pay_employee_master where emp_code='" + emp_code + "') AND `MONTH` = '" + months + "' AND `YEAR` = '" + years + "'))");
               
                // 
                if (emp_code.Substring(0, 4).ToString() == "7777" || emp_code.Substring(0, 2).ToString() == "RM")
                {
                    //log.Error("Android - cycleWisedate:-" + "SELECT IFNULL((SELECT start_date_common FROM pay_unit_master INNER JOIN pay_billing_master_history ON  pay_unit_master.unit_code = pay_billing_master_history.billing_unit_code AND  pay_unit_master.comp_code = pay_billing_master_history.comp_code WHERE pay_unit_master.client_code = 'BJH' AND pay_unit_master.comp_code = 'C01' AND unit_code IN (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND month = '" + months + "' AND year = '" + years + "' limit 1),(SELECT start_date_common  FROM pay_unit_master  INNER JOIN  pay_billing_master  ON    pay_unit_master.unit_code = pay_billing_master.billing_unit_code  AND   pay_unit_master.comp_code = pay_billing_master.comp_code   WHERE pay_unit_master.client_code  = 'BJH' AND  pay_unit_master.comp_code  = 'C01' AND  unit_code  IN (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') limit 1))");
                    //string cycleWisedate = d.getsinglestring("SELECT IFNULL((SELECT start_date_common FROM pay_unit_master INNER JOIN pay_billing_master_history ON  pay_unit_master.unit_code = pay_billing_master_history.billing_unit_code AND  pay_unit_master.comp_code = pay_billing_master_history.comp_code WHERE pay_unit_master.client_code = 'BJH' AND pay_unit_master.comp_code = 'C01' AND unit_code IN (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND month = '" + months + "' AND year = '" + years + "' limit 1),(SELECT start_date_common  FROM pay_unit_master  INNER JOIN  pay_billing_master  ON    pay_unit_master.unit_code = pay_billing_master.billing_unit_code  AND   pay_unit_master.comp_code = pay_billing_master.comp_code   WHERE pay_unit_master.client_code  = 'BJH' AND  pay_unit_master.comp_code  = 'C01' AND  unit_code  IN (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') limit 1))");

                    log.Error("Android - cycleWisedate:-" + " select  start_date_billing from pay_client_master where client_code=(select  client_code from pay_employee_master where emp_code='"+emp_code+"')");
                    string cycleWisedate = d.getsinglestring(" select  start_date_billing from pay_client_master where client_code=(select  client_code from pay_employee_master where emp_code='"+emp_code+"')");
                   
                    log.Error("Android - current month query :-"+"INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(months, years, 3) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE," + months + "," + years + "," + CountDay(months, years, 1) + "," + CountDay(months, years, 3) + "," + CountDay(months, years, 1) + "," + d.PrintSundays(months, years, 4) + " FROM pay_employee_master left outer join pay_attendance_muster on pay_employee_master.emp_code=pay_attendance_muster.emp_code and pay_employee_master.comp_code=pay_attendance_muster.comp_code and pay_employee_master.unit_code=pay_attendance_muster.unit_code WHERE (pay_employee_master.LEFT_REASON='' || pay_employee_master.LEFT_REASON is null) AND pay_employee_master.EMP_CODE NOT IN (SELECT EMP_CODE FROM pay_attendance_muster  WHERE COMP_CODE in (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_attendance_muster.MONTH = '" + months + "' AND pay_attendance_muster.YEAR='" + years + "') AND pay_employee_master.COMP_CODE in (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_employee_master.UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'))");
                    d.operation("INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(months, years, 3) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE," + months + "," + years + "," + CountDay(months, years, 1) + "," + CountDay(months, years, 3) + "," + CountDay(months, years, 1) + "," + d.PrintSundays(months, years, 4) + " FROM pay_employee_master left outer join pay_attendance_muster on pay_employee_master.emp_code=pay_attendance_muster.emp_code and pay_employee_master.comp_code=pay_attendance_muster.comp_code and pay_employee_master.unit_code=pay_attendance_muster.unit_code WHERE (pay_employee_master.LEFT_REASON='' || pay_employee_master.LEFT_REASON is null) AND pay_employee_master.EMP_CODE NOT IN (SELECT EMP_CODE FROM pay_attendance_muster  WHERE COMP_CODE in (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_attendance_muster.MONTH = '" + months + "' AND pay_attendance_muster.YEAR='" + years + "') AND pay_employee_master.COMP_CODE in (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_employee_master.UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'))");

                    if (cycleWisedate != "" && cycleWisedate != "1")
                    {
                        monthafter = monthafter + 1;
                        if (monthafter == 13) { monthafter = 01; yearafter = yearafter + 1; }
                        log.Error("Android - current after month query :-" + "INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(monthafter, yearafter, 3) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE," + monthafter + "," + yearafter + "," + CountDay(monthafter, yearafter, 1) + "," + CountDay(monthafter, yearafter, 3) + "," + CountDay(monthafter, yearafter, 1) + "," + d.PrintSundays(monthafter, yearafter, 4) + " FROM pay_employee_master left outer join pay_attendance_muster on pay_employee_master.emp_code=pay_attendance_muster.emp_code and pay_employee_master.comp_code=pay_attendance_muster.comp_code and pay_employee_master.unit_code=pay_attendance_muster.unit_code WHERE (pay_employee_master.LEFT_REASON='' || pay_employee_master.LEFT_REASON is null) AND pay_employee_master.EMP_CODE NOT IN (SELECT EMP_CODE FROM pay_attendance_muster  WHERE COMP_CODE in (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_attendance_muster.MONTH = '" + monthafter + "' AND pay_attendance_muster.YEAR='" + yearafter + "') AND pay_employee_master.COMP_CODE in (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_employee_master.UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'))");

                        d.operation("INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(monthafter, yearafter, 3) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE," + monthafter + "," + yearafter + "," + CountDay(monthafter, yearafter, 1) + "," + CountDay(monthafter, yearafter, 3) + "," + CountDay(monthafter, yearafter, 1) + "," + d.PrintSundays(monthafter, yearafter, 4) + " FROM pay_employee_master left outer join pay_attendance_muster on pay_employee_master.emp_code=pay_attendance_muster.emp_code and pay_employee_master.comp_code=pay_attendance_muster.comp_code and pay_employee_master.unit_code=pay_attendance_muster.unit_code WHERE (pay_employee_master.LEFT_REASON='' || pay_employee_master.LEFT_REASON is null) AND pay_employee_master.EMP_CODE NOT IN (SELECT EMP_CODE FROM pay_attendance_muster  WHERE COMP_CODE in (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_attendance_muster.MONTH = '" + monthafter + "' AND pay_attendance_muster.YEAR='" + yearafter + "') AND pay_employee_master.COMP_CODE in (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') AND pay_employee_master.UNIT_CODE in (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'))");
                    }

                }
                else
                {
                    d.operation("INSERT INTO pay_attendance_muster (COMP_CODE,EMP_CODE,UNIT_CODE,MONTH,YEAR,TOT_WORKING_DAYS,WEEKLY_OFF,TOT_DAYS_PRESENT," + d.PrintSundays(months, years, 3) + ") (SELECT pay_employee_master.COMP_CODE,pay_employee_master.EMP_CODE,pay_employee_master.UNIT_CODE," + months + "," + years + "," + CountDay(months, years, 1) + "," + CountDay(months, years, 3) + "," + CountDay(months, years, 1) + "," + d.PrintSundays(months, years, 4) + " from `pay_employee_master` WHERE `comp_code` = (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') and unit_code = (select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') and employee_type = 'Permanent' and (pay_employee_master.LEFT_REASON='' || pay_employee_master.LEFT_REASON is null) AND `EMP_CODE` NOT IN (SELECT `emp_code` FROM `pay_attendance_muster` WHERE `comp_code` = (select comp_CODE from pay_employee_master where emp_code='" + emp_code + "') and unit_code=(select unit_CODE from pay_employee_master where emp_code='" + emp_code + "') AND `MONTH` = '" + months + "' AND `YEAR` = '" + years + "'))");
                }
               
               // string temp1 = d.getsinglestring("select trim(attendance_id) from pay_employee_master where emp_code = '" + emp_code + "'");
               // string client_code = d.getsinglestring("select client_code from pay_employee_master where emp_code = '" + emp_code + "'");
                log.Error("Android - temp1"+temp1);

                // indicate_offline_online loop start
                if (indicate_offline_online == "Online")
                {
                    // Attendances_outtime loop start
                    if (attendances_click == "Attendances_outtime")
                    {
                        if (temp1 == "8")
                        {
                            //string query = "Android - 8 hour:" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'";
                            //log.Error("Android - 8 hour:" + query);
                            log.Error("Android -Attendances_outtime 8 hour pay_attendance_muster :" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                            d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                            //log.Error("Android -Attendances_outtime 8 hour pay_attendance_muster :" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                        }
                        else if (temp1 == "12")
                        {
                            log.Error("Android -Attendances_outtime 12 hour pay_attendance_muster :" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('12:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('6:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                            d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('12:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('6:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                        }
                        else
                        {
                            log.Error("Android -Attendances_outtime 0 hour pay_attendance_muster :" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                            d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                        }
                    }
                    // Attendances_outtime loop end

                    // Attendances_cameraouttime loop start
                    else if (attendances_click == "Attendances_cameraouttime")
                    {
                        if (temp1 == "8")
                        {
                            //string query12 = "Android - camera 8 hour:" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'";
                            //log.Error("Android - camera 8 hour:" + query12);
                            log.Error("Android -Attendances_cameraouttime 8 hour pay_attendance_muster:" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                            d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                        }
                        else if (temp1 == "12")
                        {
                            log.Error("Android -Attendances_cameraouttime 12 hour pay_attendance_muster:" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('12:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('6:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                            d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('12:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('6:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                        }
                        else
                        {
                            log.Error("Android -Attendances_cameraouttime 0 hour pay_attendance_muster :" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                            d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                        }

                       

                    }
                    // Attendances_cameraouttime loop close
                  
                    
                }
               // indicate_offline_online "Online" loop end

               // indicate_offline_online "Offline" loop start
                else if (indicate_offline_online == "Offline")
                {
                    // Attendances_outtime "Offline" loop start
                    if (attendances_click == "Attendances_outtime")
                    {
                        if (temp1 == "8")
                        {
                            //string query = "Android - 8 hour:" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'";
                            //log.Error("Android - 8 hour:" + query);
                            log.Error("Android -Attendances_outtime 8 hour pay_attendance_muster :" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + offlineDate + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + offYears + "-" + offMonths + "-" + offDay + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(offDay.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                            d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + offlineDate + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + offYears + "-" + offMonths + "-" + offDay + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(offDay.ToString()) + " = t.attend where month= '" + offMonths + "' AND YEAR='" + offYears + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                            //log.Error("Android -Attendances_outtime 8 hour pay_attendance_muster :" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                        }
                        else if (temp1 == "12")
                        {
                            log.Error("Android -Attendances_outtime 12 hour pay_attendance_muster :" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + offlineDate + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('12:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('6:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + offYears + "-" + offMonths + "-" + offDay + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(offDay.ToString()) + " = t.attend where month= '" + offMonths + "' AND YEAR='" + offYears + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                            d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + offlineDate + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('12:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('6:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + offYears + "-" + offMonths + "-" + offDay + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(offDay.ToString()) + " = t.attend where month= '" + offMonths + "' AND YEAR='" + offYears + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                        }
                        else
                        {
                            log.Error("Android -Attendances_outtime 0 hour pay_attendance_muster :" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + offlineDate + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + offYears + "-" + offMonths + "-" + offDay + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(offDay.ToString()) + " = t.attend where month= '" + offMonths + "' AND YEAR='" + offYears + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                            d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + offlineDate + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + offYears + "-" + offMonths + "-" + offDay + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(offDay.ToString()) + " = t.attend where month= '" + offMonths + "' AND YEAR='" + offYears + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                        }
                    }
                    // Attendances_outtime "Offline" loop end

                    // Attendances_cameraouttime "Offline" loop start
                    else if (attendances_click == "Attendances_cameraouttime")
                    {
                        if (temp1 == "8")
                        {
                            //string query12 = "Android - camera 8 hour:" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'";
                            //log.Error("Android - camera 8 hour:" + query12);
                            log.Error("Android -Attendances_cameraouttime 8 hour pay_attendance_muster:" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + offlineDate + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + offYears + "-" + offMonths + "-" + offDay + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(offDay.ToString()) + " = t.attend where month= '" + offMonths + "' AND YEAR='" + offYears + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                            d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + offlineDate + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + offYears + "-" + offMonths + "-" + offDay + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(offDay.ToString()) + " = t.attend where month= '" + offMonths + "' AND YEAR='" + offYears + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                        }
                        else if (temp1 == "12")
                        {
                            log.Error("Android -Attendances_cameraouttime 12 hour pay_attendance_muster:" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + offlineDate + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('12:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('6:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + offYears + "-" + offMonths + "-" + offDay + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(offDay.ToString()) + " = t.attend where month= '" + offMonths + "' AND YEAR='" + offYears + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                            d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + offlineDate + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('12:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('6:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + offYears + "-" + offMonths + "-" + offDay + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(offDay.ToString()) + " = t.attend where month= '" + offMonths + "' AND YEAR='" + offYears + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                        }
                        else
                        {
                            log.Error("Android -Attendances_cameraouttime 0 hour pay_attendance_muster :" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + offlineDate + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + offYears + "-" + offMonths + "-" + offDay + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(offDay.ToString()) + " = t.attend where month= '" + offMonths + "' AND YEAR='" + offYears + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                            d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + offlineDate + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + offYears + "-" + offMonths + "-" + offDay + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(offDay.ToString()) + " = t.attend where month= '" + offMonths + "' AND YEAR='" + offYears + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                        }

                       
                    }
                    // Attendances_cameraouttime "Offline" loop close

                }
                // indicate_offline_online "Offline" loop end
                // loop use offline and online not use employee start
                else
                {
                    // Attendances_outtime loop start
                    if (attendances_click == "Attendances_outtime")
                    {
                        if (temp1 == "8")
                        {
                            //string query = "Android - 8 hour:" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'";
                            //log.Error("Android - 8 hour:" + query);
                            log.Error("Android -Attendances_outtime 8 hour pay_attendance_muster :" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                            d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                            //log.Error("Android -Attendances_outtime 8 hour pay_attendance_muster :" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                        }
                        else if (temp1 == "12")
                        {
                            log.Error("Android -Attendances_outtime 12 hour pay_attendance_muster :" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('12:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('6:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                            d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('12:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('6:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                        }
                        else
                        {
                            log.Error("Android -Attendances_outtime 0 hour pay_attendance_muster :" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                            d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(Attendances_outtime,Attendances_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                        }
                    }
                    // Attendances_outtime loop end

                    // Attendances_cameraouttime loop start
                    else if (attendances_click == "Attendances_cameraouttime")
                    {
                        if (temp1 == "8")
                        {
                            //string query12 = "Android - camera 8 hour:" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'F' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'";
                            //log.Error("Android - camera 8 hour:" + query12);
                            log.Error("Android -Attendances_cameraouttime 8 hour pay_attendance_muster:" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                            d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                        }
                        else if (temp1 == "12")
                        {
                            log.Error("Android -Attendances_cameraouttime 12 hour pay_attendance_muster:" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('12:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('6:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                            d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('12:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('6:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                        }
                        else
                        {
                            log.Error("Android -Attendances_cameraouttime 0 hour pay_attendance_muster :" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                            d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'HD' ELSE 'A' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                        }
                      

                    }
                    // Attendances_cameraouttime loop close
                
                }
                // loop use offline and online not use employee end
                
                //  BJH client default attendances "P" marks start loop
                if (client_code == "BJH")
                {
                    string gradeCode, designation_code, startDate, endDate;
                    int countP = 0, countW = 0;
                    DataSet dataSetEmployeeDetails = d.getData("select  GRADE_CODE,DESIGNATION_CODE,start_date_billing,end_date_billing from pay_employee_master inner join  pay_client_master on pay_employee_master.comp_code=pay_client_master.comp_code and pay_employee_master.client_code=pay_client_master.client_code where pay_employee_master.client_code='BJH' and pay_employee_master.comp_code='C01' and emp_code='77778001';");
                    gradeCode = dataSetEmployeeDetails.Tables[0].Rows[0]["GRADE_CODE"].ToString();
                    designation_code = dataSetEmployeeDetails.Tables[0].Rows[0]["DESIGNATION_CODE"].ToString();
                    startDate = dataSetEmployeeDetails.Tables[0].Rows[0]["start_date_billing"].ToString();
                    endDate = dataSetEmployeeDetails.Tables[0].Rows[0]["end_date_billing"].ToString();

                    if (gradeCode == "JSO")
                    {
                        monthafter = months; yearafter = years;
                        monthafter = monthafter + 1;
                        if (monthafter == 13) { monthafter = 1; yearafter = yearafter + 1; }

                        DataSet dataSetliveMonth = d.getData("SELECT DAY21,DAY22,DAY23,DAY24,DAY25,DAY26,DAY27,DAY28,DAY29,DAY30,DAY31 FROM pay_attendance_muster where emp_code='"+emp_code+"' and month='"+months+"' and year='"+years+"';");
                        DataSet dataSetafterMonth = d.getData("SELECT DAY01,DAY02,DAY03,DAY04,DAY05,DAY06,DAY07,DAY08,DAY09,DAY10,DAY11,DAY12,DAY13,DAY14,DAY15,DAY16,DAY17,DAY18,DAY19,DAY20 FROM pay_attendance_muster where emp_code='"+emp_code+"' and month='"+monthafter+"' and year='"+yearafter+"';");
                        dataSetliveMonth.Merge(dataSetafterMonth);

                        foreach (System.Data.DataTable thisTable in dataSetliveMonth.Tables)
                        {
                            // For each row, print the values of each column.
                            foreach (DataRow row in thisTable.Rows)
                            {
                                foreach (DataColumn column in thisTable.Columns)
                                {
                                    string ss = row[column].ToString();
                                    if (ss == "P")
                                    {
                                        countP++;
                                    }
                                    else if (ss == "W")
                                    {
                                        countW++;
                                    }
                                    Console.WriteLine(row[column]);
                                }
                            }
                            //int p = countP;
                            //int W = countW;
                        }
                        log.Error("Android JSO Present days count:-" + gradeCode +":-"+ countP);

                        if (countP <= Int64.Parse(designation_code))
                        {
                            if (client_code == "BJH" && (attendances_click == "Attendances_intime" || attendances_click == "Attendances_outtime"))
                            {
                                log.Error("Android -BJH Attendances  Attendances_intime JSO:" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'P' ELSE 'P' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                                d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'P' ELSE 'P' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                            }
                            else if (client_code == "BJH" && (attendances_click == "Attendances_cameraintime" || attendances_click == "Attendances_cameraouttime"))
                            {
                                log.Error("Android -BJH Attendances  Attendances_cameraintime JSO:" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'P' ELSE 'P' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                                d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'P' ELSE 'P' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                            }
                        }

                    }
                    else
                    {

                    if (client_code == "BJH" && (attendances_click == "Attendances_intime" || attendances_click == "Attendances_outtime"))
                    {
                        log.Error("Android -BJH Attendances  Attendances_intime :" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'P' ELSE 'P' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");
                        d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'P' ELSE 'P' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                    }
                    else if (client_code == "BJH" && (attendances_click == "Attendances_cameraintime" || attendances_click == "Attendances_cameraouttime"))
                    {
                        log.Error("Android -BJH Attendances  Attendances_cameraintime :" + "update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'P' ELSE 'P' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                        d.operation("update pay_attendance_muster, (select CASE WHEN dayofweek(str_to_date('" + split_length + "','%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(CAMERA_outtime,CAMERA_intime) > time_format('4:00', '%H:%i') THEN 'P' ELSE 'P' END as attend from pay_android_attendance_logs where id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as a) and DATE_FORMAT(Date_time,'%Y-%m-%d') = DATE_FORMAT('" + years + "-" + months + "-" + day + "','%Y-%m-%d')) t set pay_attendance_muster.DAY" + chkday(day.ToString()) + " = t.attend where month= '" + months + "' AND YEAR='" + years + "' AND COMP_CODE = (select comp_code from pay_employee_master where emp_code='" + emp_code + "') AND UNIT_CODE=(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "') AND EMP_CODE='" + emp_code + "'");

                    }
                  }

                }
                
                //  BJH client default attendances "P" marks end loop
               
        }

        }

        catch (Exception error_leave_apply)
        {
            log.Error(error_leave_apply.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_apply, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally Employee Attendances Apply....");
        }

    }

    //----- Get Police verification report ---------
    public bool GetPoliceVerification(string EMP_CODE)
    {
        try
        {
            if (!Directory.Exists(FolderDetails.Logs))
            {
                Directory.CreateDirectory(FolderDetails.Logs);
            }
            DAL d = new DAL();
            ReportDocument crystalReport = new ReportDocument();
            log.Error("Android - Inside Get Police verification report....");
            // crystalReport.Load("E:\\PayRoll\\CeltPayroll\\MonthlySalary_PaySlip_all_GTS.rpt");
            crystalReport.Load(HttpContext.Current.Server.MapPath("~/rpt_police_verify_form.rpt"));
            
            crystalReport.Refresh();
            ExportOptions CrExportOptions;
            DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
            PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
           // string path = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Logs\\");
           // path = path.Replace("\\", "\\\\");
            // folder location change
            string path =FolderDetails.Logs;
           
            CrDiskFileDestinationOptions.DiskFileName = path + EMP_CODE + "_Police_verification" + ".pdf";
            // log.Error("Android - Inside Get Police verification report...." + CrDiskFileDestinationOptions.DiskFileName);
            CrExportOptions = crystalReport.ExportOptions;
            {
                CrExportOptions.ExportDestinationType = ExportDestinationType.DiskFile;
                CrExportOptions.ExportFormatType = ExportFormatType.PortableDocFormat;
                CrExportOptions.DestinationOptions = CrDiskFileDestinationOptions;
                CrExportOptions.FormatOptions = CrFormatTypeOptions;
                // log.Error("Android - Inside Get Police verification report123...." + CrExportOptions.FormatOptions);

            }
            crystalReport.Export();
            CrDiskFileDestinationOptions = null;
            CrExportOptions = null;
            CrFormatTypeOptions = null;
            crystalReport.Dispose();
            return true;

        }
        catch (Exception ex)
        {
            log.Error(ex.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(ex, true).GetFrame(0).GetFileLineNumber());
            return false;
        }
        finally
        {
            d.con.Close();
            log.Error("Android - finally Get Police verification ....");
        }
    }


    //----- Get Unitform Form report ---------
    public bool GetUniform_form(string EMP_CODE)
    {
        try
        {
            if (!Directory.Exists(FolderDetails.Logs))
            {
                Directory.CreateDirectory(FolderDetails.Logs);
            }
            DAL d = new DAL();
            ReportDocument crystalReport = new ReportDocument();
            string query = "";
            log.Error("Android - Inside Get Uniform  report....");
            // crystalReport.Load("E:\\PayRoll\\CeltPayroll\\MonthlySalary_PaySlip_all_GTS.rpt");
            crystalReport.Load(HttpContext.Current.Server.MapPath("~/uniform.rpt"));
          
            crystalReport.Refresh();
            ExportOptions CrExportOptions;
            DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
            PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
            //string path = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Logs\\");
            //log.Error("Android - Inside Get Uniform  report report...." + CrDiskFileDestinationOptions.DiskFileName);
            //path = path.Replace("\\", "\\\\");
            // folder location change
            string path =FolderDetails.Logs;
            log.Error("Android - Inside Get Uniform  report report...." + CrDiskFileDestinationOptions.DiskFileName);
            

            CrDiskFileDestinationOptions.DiskFileName = path + EMP_CODE + "_Employee_Uniform" + ".pdf";

            CrExportOptions = crystalReport.ExportOptions;
            {
                CrExportOptions.ExportDestinationType = ExportDestinationType.DiskFile;
                CrExportOptions.ExportFormatType = ExportFormatType.PortableDocFormat;
                CrExportOptions.DestinationOptions = CrDiskFileDestinationOptions;
                CrExportOptions.FormatOptions = CrFormatTypeOptions;
                log.Error("Android - Inside Get Uniform  report report...." + CrDiskFileDestinationOptions.DiskFileName);
            }
            crystalReport.Export();
            CrDiskFileDestinationOptions = null;
            CrExportOptions = null;
            CrFormatTypeOptions = null;
            crystalReport.Dispose();
            return true;

        }
        catch (Exception ex)
        {
            log.Error(ex.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(ex, true).GetFrame(0).GetFileLineNumber());
            return false;
        }
        finally
        {
            d.con.Close();
            log.Error("Android - finally Get Uniform ....");
        }
    }

    //police verification form image send 
    public void Police_verification_image_upload(string Upload_Image_base64, string EMP_CODE)
    {

        if (!Directory.Exists(FolderDetails.Temp_images))
        {
            Directory.CreateDirectory(FolderDetails.Temp_images);
        }

        try
        {
            log.Error("Android - Inside Police verification form image upload");
            String verificationname = "police_verification_form";
            string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
            Base64ToImage(Upload_Image_base64, EMP_CODE, verificationname, currentdate2);

            string emp_code_id = EMP_CODE + "_22.png";

           // string update = "UPDATE pay_images_master SET POLICE_VERIFICATION_DOC='" + emp_code_id + "' , MODIF_DATE=now() WHERE  comp_code = (select comp_code from pay_employee_master where emp_code='" + EMP_CODE + "')  AND EMP_CODE='" + EMP_CODE + "'";
            String insert = "insert into pay_document_verification (comp_code,emp_code,emp_name,image_name,image_path,cur_date)  select  comp_code,emp_code,emp_name,'" + verificationname + "', '" + emp_code_id + "', NOW() FROM `pay_employee_master` WHERE `emp_code` = '" + EMP_CODE + "'";
            MySqlCommand cmd_update = new MySqlCommand(insert, d.con);
            d.conopen();
            cmd_update.ExecuteNonQuery();
            d.conclose();
             log.Error("Android - query error");
          
        }
        catch (Exception error_leave_apply)
        {
            log.Error(error_leave_apply.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_apply, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally Police verification form upload ....");
        }

    }

    //Employee Adhar Card image send 
    public void Employee_adhar_card_image_send(string Upload_Image_base64, string EMP_CODE, string adhar_no)
    {
        if (!Directory.Exists(FolderDetails.Temp_images))
        {
            Directory.CreateDirectory(FolderDetails.Temp_images);
        }
        try
        {
            log.Error("Android - Inside Employee Adhar Card image send");
            String verificationname = "adhar_card_upload";
            string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
            Base64ToImage(Upload_Image_base64, EMP_CODE, verificationname, currentdate2);

            string emp_code_id = EMP_CODE + "_21.png";

           // string update = "UPDATE pay_images_master SET EMP_BANK_STATEMENT='" + emp_code_id + "' , MODIF_DATE=now() WHERE  comp_code = (select comp_code from pay_employee_master where emp_code='" + EMP_CODE + "')  AND EMP_CODE='" + EMP_CODE + "'";
            String insert = "insert into pay_document_verification (comp_code,emp_code,emp_name,image_name,image_path,cur_date) values ((select comp_code from pay_employee_master where emp_code='" + EMP_CODE + "'),'" + EMP_CODE + "',(select emp_name from pay_employee_master where emp_code='" + EMP_CODE + "'),'" + verificationname + "','" + emp_code_id + "',now())";
            MySqlCommand cmd_update = new MySqlCommand(insert, d.con);
            d.conopen();
            cmd_update.ExecuteNonQuery();
            d.conclose();

           

        }
        catch (Exception error_leave_apply)
        {
            log.Error(error_leave_apply.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_apply, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            d.conclose();
            log.Error("Android - Finally Employee Adhar card upload ....");
        }

    }


    //Employee Adhar Card Scanning details  send 
    public void Employee_adhar_card_scanning_details(string EMP_CODE, String scan_uid, String scan_name, String scan_gender, String scan_villageTehsil, String scan_district, String scan_state, String scan_postCode, String scan_dobrith)
    {
        String verificationname = "adhar_card_scanning";
     

                try
                {
                    log.Error("Android - Inside Employee Adhar Card scanning details send");
                   
                    string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
                    
                    String insert = "insert into pay_document_verification (comp_code,emp_code,emp_name,image_name,cur_date,field1,field2,field3,field4,field5,field6,field7,field8) values ((select comp_code from pay_employee_master where emp_code='" + EMP_CODE + "'),'" + EMP_CODE + "',(select emp_name from pay_employee_master where emp_code='" + EMP_CODE + "'),'" + verificationname + "',now(),'" + scan_uid + "','" + scan_name + "','" + scan_gender + "','" + scan_villageTehsil + "','" + scan_district + "','" + scan_state + "','" + scan_postCode + "','" + scan_dobrith + "')";
                    log.Error("Android - Inside Employee Adhar Card scanning details send :- " + insert);
                    MySqlCommand cmd_update = new MySqlCommand(insert, d.con);
                    d.conopen();
                    cmd_update.ExecuteNonQuery();
                    d.conclose();

                 
                }
                catch (Exception error_leave_apply)
                {
                    log.Error(error_leave_apply.Message);
                    log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_apply, true).GetFrame(0).GetFileLineNumber());
                }
                finally
                {
                    d.con.Close();
                    d.conclose();
                    log.Error("Android - Finally Employee Adhar card scanning details ....");
                }
            }



    //Employee Pan Card image send 
    public void Employee_pan_card_image_send(string Upload_Image_base64, string EMP_CODE, string pan_no)
    {
        if (!Directory.Exists(FolderDetails.Temp_images))
        {
            Directory.CreateDirectory(FolderDetails.Temp_images);
        }

        try
        {
            log.Error("Android - Inside Employee Pan Card image send");
            string verificationname = "Pan_card_upload";
            string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
            Base64ToImage(Upload_Image_base64, EMP_CODE, verificationname, currentdate2);

            string emp_code_id = EMP_CODE + "_2.png";

            //string update = "UPDATE pay_images_master SET EMP_ADHAR_PAN='" + emp_code_id + "' , MODIF_DATE=now() WHERE  comp_code = (select comp_code from pay_employee_master where emp_code='" + EMP_CODE + "')  AND EMP_CODE='" + EMP_CODE + "'";
            String insert = "insert into pay_document_verification (comp_code,emp_code,emp_name,image_name,image_path,cur_date) values ((select comp_code from pay_employee_master where emp_code='" + EMP_CODE + "'),'" + EMP_CODE + "',(select emp_name from pay_employee_master where emp_code='" + EMP_CODE + "'),'" + verificationname + "','" + emp_code_id + "',now())";
            MySqlCommand cmd_update = new MySqlCommand(insert, d.con);
            d.conopen();
            cmd_update.ExecuteNonQuery();
            d.conclose();


        }
        catch (Exception error_leave_apply)
        {
            log.Error(error_leave_apply.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_apply, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            d.conclose();
            log.Error("Android - Finally Employee Pan card upload ....");
        }

    }


    //Employee photo send
    
    public void Employee_photo_image_send(string Upload_Image_base64, string EMP_CODE)
    {
        if (!Directory.Exists(FolderDetails.Temp_images))
        {
            Directory.CreateDirectory(FolderDetails.Temp_images);
        }

        try
        {
            log.Error("Android - Inside Employee Photo image send");
            string verificationname = "Employee_photo_upload";
            string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
            Base64ToImage(Upload_Image_base64, EMP_CODE, verificationname, currentdate2);

            string emp_code_id = EMP_CODE + "_25.png";

            //string update = "UPDATE pay_images_master SET EMP_ADHAR_PAN='" + emp_code_id + "' , MODIF_DATE=now() WHERE  comp_code = (select comp_code from pay_employee_master where emp_code='" + EMP_CODE + "')  AND EMP_CODE='" + EMP_CODE + "'";
            String insert = "insert into pay_document_verification (comp_code,emp_code,emp_name,image_name,image_path,cur_date) values ((select comp_code from pay_employee_master where emp_code='" + EMP_CODE + "'),'" + EMP_CODE + "',(select emp_name from pay_employee_master where emp_code='" + EMP_CODE + "'),'" + verificationname + "','" + emp_code_id + "',now())";
            log.Error("Android - Inside Employee Photo image send" + insert);
            MySqlCommand cmd_update = new MySqlCommand(insert, d.con);
            d.conopen();
            cmd_update.ExecuteNonQuery();
            d.conclose();
                        
        }
        catch (Exception error_leave_apply)
        {
            log.Error(error_leave_apply.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_apply, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            d.conclose();
            log.Error("Android - Finally Employee Photo upload ....");
        }

    }

    
    //Employee Working image send 
    public void Employee_woring_image_send(string Upload_Image_base64, string EMP_CODE)
    {

        try
        {

            // runtime create Month date wise folder create code  start code
          //  log.Error("Android - Inside Employee working image send");
          //  String verificationname = "Working_image";
          //  String currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
          //  string currdate = DateTime.Now.ToString("dd-MM-yyyy");
           
          //  //string path = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/Working_Images/"));
          //  if (!Directory.Exists(FolderDetails.working_imagepath))
          //  {
          //      Directory.CreateDirectory(FolderDetails.working_imagepath);
          //  }
          //  string monthwise = DateTime.Now.ToString("MMM-yyyy");
          //  string monthwisepath = FolderDetails.working_imagepath + monthwise + "\\";
          //  if (!Directory.Exists(monthwisepath))
          //  {
          //      Directory.CreateDirectory(monthwisepath);
          //  }

          //  string newpath = monthwisepath + currdate + "\\";

          //  if (!Directory.Exists(newpath))
          //  {
          //      Directory.CreateDirectory(newpath);
          //  }

          //  String working_image_name1 = System.IO.Path.Combine(newpath).Replace("\\", "\\\\")+ EMP_CODE + "_Working_" + currentdate2 + ".png";
          //  string working_image_name = working_image_name1;

          //  log.Error("Line Number : " + FolderDetails.working_imagepath + " newpath:" + newpath + " working_image_name:" + working_image_name + " working_image_name1:" + working_image_name1);
          //// string  query1 = "insert into pay_android_working_image (comp_code,unit_code,emp_code,image_name,current_date) values ((select comp_code from pay_employee_master where emp_code='" + EMP_CODE + "'),(select UNIT_CODE from pay_employee_master where emp_code='" + EMP_CODE + "'),'" + EMP_CODE + "','" + working_image_name + "',now())";
          //  d.operation("insert into pay_android_working_image (comp_code,unit_code,emp_code,image_name,datecurrent) values ((select comp_code from pay_employee_master where emp_code='" + EMP_CODE + "'),(select UNIT_CODE from pay_employee_master where emp_code='" + EMP_CODE + "'),'" + EMP_CODE + "','" + working_image_name.ToString() + "',now())");
          // // Base64ToImage(Upload_Image_base64, EMP_CODE, verificationname, currentdate2);
          //  Base64ToImage(Upload_Image_base64, EMP_CODE, verificationname, working_image_name);

            // runtime create Month date wise folder create code  end code

            log.Error("Android - Inside Employee working image send");
            String verificationname = "Working_image";
            String currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
            String working_image_name = EMP_CODE + "_Working_" + currentdate2 + ".png";

            // string  query1 = "insert into pay_android_working_image (comp_code,unit_code,emp_code,image_name,current_date) values ((select comp_code from pay_employee_master where emp_code='" + EMP_CODE + "'),(select UNIT_CODE from pay_employee_master where emp_code='" + EMP_CODE + "'),'" + EMP_CODE + "','" + working_image_name + "',now())";
            d.operation("insert into pay_android_working_image (comp_code,unit_code,emp_code,image_name,datecurrent) values ((select comp_code from pay_employee_master where emp_code='" + EMP_CODE + "'),(select UNIT_CODE from pay_employee_master where emp_code='" + EMP_CODE + "'),'" + EMP_CODE + "','" + working_image_name + "',now())");
            Base64ToImage(Upload_Image_base64, EMP_CODE, verificationname, currentdate2);

        }
        catch (Exception error_leave_apply)
        {
            log.Error(error_leave_apply.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_apply, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally Employee working upload ....");
        }

    }

    //Employee Working image send New Field Add Category Name
    public void Employee_woring_image_send_new(string Upload_Image_base64, string EMP_CODE, string Category_name)
    {

        try
        {
            // runtime create month wise day wise folder code start

            //log.Error("Android - Inside Employee working image send");
            //String verificationname = "Working_image";
            //String currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
            //string currdate = DateTime.Now.ToString("dd-MM-yyyy");

            ////string path = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/Working_Images/"));
            //if (!Directory.Exists(FolderDetails.working_imagepath))
            //{
            //    Directory.CreateDirectory(FolderDetails.working_imagepath);
            //}
            //string monthwise = DateTime.Now.ToString("MMM-yyyy");
            //string monthwisepath = FolderDetails.working_imagepath + monthwise + "\\";
            //if (!Directory.Exists(monthwisepath))
            //{
            //    Directory.CreateDirectory(monthwisepath);
            //}

            //string newpath = monthwisepath + currdate + "\\";

            //if (!Directory.Exists(newpath))
            //{
            //    Directory.CreateDirectory(newpath);
            //}

            //String working_image_name1 = System.IO.Path.Combine(newpath).Replace("\\", "\\\\") + EMP_CODE + "_Working_" + currentdate2 + ".png";
            //string working_image_name = working_image_name1;

            //log.Error("Line Number : " + FolderDetails.working_imagepath + " newpath:" + newpath + " working_image_name:" + working_image_name + " working_image_name1:" + working_image_name1);
            //// string  query1 = "insert into pay_android_working_image (comp_code,unit_code,emp_code,image_name,current_date) values ((select comp_code from pay_employee_master where emp_code='" + EMP_CODE + "'),(select UNIT_CODE from pay_employee_master where emp_code='" + EMP_CODE + "'),'" + EMP_CODE + "','" + working_image_name + "',now())";
            //d.operation("insert into pay_android_working_image (comp_code,unit_code,emp_code,image_name,datecurrent,category_name) values ((select comp_code from pay_employee_master where emp_code='" + EMP_CODE + "'),(select UNIT_CODE from pay_employee_master where emp_code='" + EMP_CODE + "'),'" + EMP_CODE + "','" + working_image_name.ToString() + "',now(),'" + Category_name + "')");
            //// Base64ToImage(Upload_Image_base64, EMP_CODE, verificationname, currentdate2);
            //Base64ToImage(Upload_Image_base64, EMP_CODE, verificationname, working_image_name);

            // runtime create month wise day wise folder code end

            log.Error("Android - Inside Employee working image send");
            String verificationname = "Working_image";
            String currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
            String working_image_name = EMP_CODE + "_Working_" + currentdate2 + ".png";
            d.operation("insert into pay_android_working_image (comp_code,unit_code,emp_code,image_name,datecurrent,category_name) values ((select comp_code from pay_employee_master where emp_code='" + EMP_CODE + "'),(select UNIT_CODE from pay_employee_master where emp_code='" + EMP_CODE + "'),'" + EMP_CODE + "','" + working_image_name.ToString() + "',now(),'" + Category_name + "')");
            Base64ToImage(Upload_Image_base64, EMP_CODE, verificationname, currentdate2);

        }
        catch (Exception error_leave_apply)
        {
            log.Error(error_leave_apply.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_apply, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally Employee working upload ....");
        }

    }


    // Employee Geolocation latitude and longtitude 
    public void Employee_geolocation_lat_long(string emp_code, string emp_latitude, string emp_longtitude, string current_address)
    {
        log.Error("Android - Inside Employee Geolocation");
        //String currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
        try
        {
            d.operation("insert into pay_geolocation_address (comp_code,unit_code,client_code,emp_code,cur_latitude,cur_longtitude,cur_address,cur_date) values ((select comp_code from pay_employee_master where emp_code='" + emp_code + "'),(select UNIT_CODE from pay_employee_master where emp_code='" + emp_code + "'),(select client_code from pay_employee_master where emp_code='" + emp_code + "'),'" + emp_code + "','" + emp_latitude + "','" + emp_longtitude + "','" + current_address + "',now())");
           
        }
        catch (Exception error_geolocation)
        {
            log.Error(error_geolocation.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_geolocation, true).GetFrame(0).GetFileLineNumber());
       
        }
        finally 
        {
            log.Error("Android - Finally Employee Geolocation ....");
        }
    }


    //---- Client List Send ---//
    public DataTable GetClientList(string userName,string employeerequirementflag)
    {
        string query="";
        DataTable userDetailsTable = new DataTable();

        userDetailsTable.Columns.Add(new DataColumn("client_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("client_code", typeof(String)));

        try
        {

            log.Info("Android - Inside GetClientList..");
            //string query = "select client_name, pay_designation_count.client_code as client_code, pay_designation_count.designation as designation from pay_designation_count inner join pay_client_master on pay_client_master.comp_code = pay_designation_count.comp_code and pay_client_master.client_code = pay_designation_count.client_code where pay_designation_count.comp_code = (select comp_code from pay_employee_master where emp_code='" + userName + "') and client_name != 'Staff' group by pay_designation_count.designation order by 1";
            //string query = "select DISTINCT client_name,client_code from pay_client_master where comp_code=(select comp_code from pay_employee_master where emp_code='"+userName+"') order by client_name";
            if (employeerequirementflag=="1")
            {
                query = "select DISTINCT pay_client_master.client_name , pay_client_master.client_code from pay_op_management inner join pay_client_master on pay_client_master.comp_code=pay_op_management.comp_code and pay_client_master.client_code=pay_op_management.client_code where pay_op_management.emp_code='" + userName + "' order by pay_client_master.client_name";
            }
            else
            {
                query = "select DISTINCT client_name,client_code from pay_client_master where comp_code=(select comp_code from pay_employee_master where emp_code='" + userName + "') order by client_name";
            }
            
            MySqlCommand command = new MySqlCommand(query, d.con);
            d.con.Open();
            MySqlDataReader reader = command.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    userDetailsTable.Rows.Add(reader["client_name"].ToString(), reader["client_code"].ToString());
                }
            }

            reader.Close();
            d.con.Close();
        }
        catch (Exception error_leave_details)
        {
            log.Error(error_leave_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally GetClientList....");
        }
        return userDetailsTable;

    }


    //---- Client Unit List Send ---//
    public DataTable GetClientUnitList(string client_code,string userName)
    {
        DataTable userDetailsTable = new DataTable();

        userDetailsTable.Columns.Add(new DataColumn("unit_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("unit_code", typeof(String)));

        try
        {

            log.Info("Android - Inside GetClientUnitList..");
            //string query = "Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as unit_name, unit_code from pay_unit_master where comp_code=(select comp_code from pay_client_master where client_code='"+client_code+ "') and client_code = '"+client_code+ "' ORDER BY UNIT_CODE";
            string query = "Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as unit_name, pay_unit_master.unit_code  from pay_op_management inner join pay_unit_master on pay_unit_master.comp_code=pay_op_management.comp_code and pay_unit_master.unit_code=pay_op_management.unit_code where pay_op_management.client_code='" + client_code + "' and pay_op_management.emp_code='" + userName + "' order by pay_unit_master.UNIT_CODE";
            MySqlCommand command = new MySqlCommand(query, d.con);
            d.con.Open();
            MySqlDataReader reader = command.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    userDetailsTable.Rows.Add(reader["unit_name"].ToString(), reader["unit_code"].ToString());
                }
            }

            reader.Close();
            d.con.Close();
        }
        catch (Exception error_leave_details)
        {
            log.Error(error_leave_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally GetClientUnitList....");
        }
        return userDetailsTable;

    }

    //---- Employee requirement client wise Unit List Send ---//
    public DataTable GetEmployeeClientUnitList(string client_code)
    {
        DataTable userDetailsTable = new DataTable();

        userDetailsTable.Columns.Add(new DataColumn("unit_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("unit_code", typeof(String)));

        try
        {

            log.Info("Android - Inside GetClientUnitList..");
            string query = "Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as unit_name, unit_code from pay_unit_master where comp_code=(select comp_code from pay_client_master where client_code='"+client_code+ "') and client_code = '"+client_code+ "' ORDER BY UNIT_CODE";
            //string query = "Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as unit_name, pay_unit_master.unit_code  from pay_op_management inner join pay_unit_master on pay_unit_master.comp_code=pay_op_management.comp_code and pay_unit_master.unit_code=pay_op_management.unit_code where pay_op_management.client_code='" + client_code + "' and pay_op_management.emp_code='" + userName + "' order by pay_unit_master.UNIT_CODE";
            MySqlCommand command = new MySqlCommand(query, d.con);
            d.con.Open();
            MySqlDataReader reader = command.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    userDetailsTable.Rows.Add(reader["unit_name"].ToString(), reader["unit_code"].ToString());
                }
            }

            reader.Close();
            d.con.Close();
        }
        catch (Exception error_leave_details)
        {
            log.Error(error_leave_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally GetClientUnitList....");
        }
        return userDetailsTable;

    }

    //---- Client Unit Gradee Send ---//
    public DataTable GetClientUnitGradeList(string unit_code,string client_code )
    {
        DataTable userDetailsTable = new DataTable();

        userDetailsTable.Columns.Add(new DataColumn("designation", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("head_email_id", typeof(String)));

        try
        {

            log.Info("Android - Inside GetClientUnitGradeList..");
           // string query = "select designation from pay_designation_count where unit_code='" + unit_code + "' and client_code='" + client_code + "' order by designation";
           
            string email_id = d.getsinglestring("select  group_concat(pay_branch_mail_details.`head_email_id`) as head_email_id from pay_branch_mail_details where unit_code= '" + unit_code + "' and client_code = '" + client_code + "'");
           // string query = "SELECT `designation`,group_concat(pay_branch_mail_details.`head_email_id`)  as head_email_id FROM `pay_designation_count`  inner join pay_branch_mail_details on pay_designation_count.client_code=pay_branch_mail_details.client_code and  pay_designation_count.unit_code=pay_branch_mail_details.unit_code WHERE pay_designation_count.`unit_code` = '" + unit_code + "' AND pay_designation_count.`client_code` = '" + client_code + "'  ORDER BY `designation`";
            string query = "select  designation ,'" + email_id + "' as head_email_id from pay_designation_count where pay_designation_count.`unit_code` = '" + unit_code + "' AND pay_designation_count.`client_code` = '" + client_code + "'  ORDER BY `designation`";
            MySqlCommand command = new MySqlCommand(query, d.con);
            d.con.Open();
            MySqlDataReader reader = command.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    userDetailsTable.Rows.Add(reader["designation"].ToString(), reader["head_email_id"].ToString());
                }
            }

            reader.Close();
            d.con.Close();
        }
        catch (Exception error_leave_details)
        {
            log.Error(error_leave_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally GetClientUnitGradeList....");
        }
        return userDetailsTable;

    }

    // site audit data insert
    public void site_audio_data(string emp_code, string client_code, string unit_code, string grade_name, string ques_1_ans, string ques_2_ans, 
        string ques_3_ans, string ques_4_ans, string ques_5_ans, string ques_6_ans, string remarks, string ques_image_1, string ques_path_1,
        string ques_image_2, string ques_path_2, string ques_image_3, string ques_path_3, string ques_image_4, string ques_path_4, string ques_image_5,
        string ques_path_5, string current_address, string ques_image_6, string ques_path_6)
    {
        Image image = null;
        string question_path_1 = "", question_path_2 = "", question_path_3 = "", question_path_4 = "", question_path_5 = "", question_path_6 = "";
        log.Error("Android - Inside Employee site_audit_data");


        // create folder site_audit

        if (!Directory.Exists(FolderDetails.site_auditpath))
        {

            Directory.CreateDirectory(FolderDetails.site_auditpath);
        }


        String maxid = d.getsinglestring("select  max(id)+1  from pay_site_audit order by id desc");
        try
        {
            if (ques_path_1 == "question_1")
            {
                byte[] imageBytes = Convert.FromBase64String(ques_image_1);
                // Convert byte[] to Image
                using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                {
                    image = Image.FromStream(ms, true);
                    question_path_1 = maxid +"_"+ client_code + "_" + unit_code + "_" + ques_path_1 + ".png";
                    //image.Save(HttpContext.Current.Server.MapPath("~/site_audit/") + question_path_1, image.RawFormat);
                    image.Save(FolderDetails.site_auditpath + question_path_1, image.RawFormat);
                    log.Error("Android - Finally question 1 photo save Sucessfull ....");
                }
            }
            if (ques_path_2 == "question_2")
            {
                byte[] imageBytes = Convert.FromBase64String(ques_image_2);
                // Convert byte[] to Image
                using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                {
                    image = Image.FromStream(ms, true);
                    question_path_2 = maxid + "_" + client_code + "_" + unit_code + "_" + ques_path_2 + ".png";
                    //image.Save(HttpContext.Current.Server.MapPath("~/site_audit/") + question_path_2, image.RawFormat);
                    image.Save(FolderDetails.site_auditpath + question_path_2, image.RawFormat);
                    log.Error("Android - Finally question 2 photo save Sucessfull ....");
                }
            }
            if (ques_path_3 == "question_3")
            {
                byte[] imageBytes = Convert.FromBase64String(ques_image_3);
                // Convert byte[] to Image
                using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                {
                    image = Image.FromStream(ms, true);
                    question_path_3 = maxid + "_" + client_code + "_" + unit_code + "_" + ques_path_3 + ".png";
                    //image.Save(HttpContext.Current.Server.MapPath("~/site_audit/") + question_path_3, image.RawFormat);
                    image.Save(FolderDetails.site_auditpath + question_path_3, image.RawFormat);
                    log.Error("Android - Finally question 3 photo save Sucessfull ....");
                }
            }
            if (ques_path_4 == "question_4")
            {
                byte[] imageBytes = Convert.FromBase64String(ques_image_4);
                // Convert byte[] to Image
                using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                {
                    image = Image.FromStream(ms, true);
                    question_path_4 = maxid + "_" + client_code + "_" + unit_code + "_" + ques_path_4 + ".png";
                    //image.Save(HttpContext.Current.Server.MapPath("~/site_audit/") + question_path_4, image.RawFormat);
                    image.Save(FolderDetails.site_auditpath + question_path_4, image.RawFormat);
                   
                    log.Error("Android - Finally question 4 photo save  Sucessfull ....");
                }
            }
            if (ques_path_5 == "question_5")
            {
                byte[] imageBytes = Convert.FromBase64String(ques_image_5);
                // Convert byte[] to Image
                using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                {
                    image = Image.FromStream(ms, true);
                    question_path_5 = maxid + "_" + client_code + "_" + unit_code + "_" + ques_path_5 + ".png";
                    //image.Save(HttpContext.Current.Server.MapPath("~/site_audit/") + question_path_5, image.RawFormat);
                    image.Save(FolderDetails.site_auditpath + question_path_5, image.RawFormat);
                   
                    log.Error("Android - Finally question 5 photo save Sucessfull ....");
                }
            }
            if (ques_path_6 == "question_6")
            {
                byte[] imageBytes = Convert.FromBase64String(ques_image_6);
                // Convert byte[] to Image
                using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                {
                    image = Image.FromStream(ms, true);
                    question_path_6 = maxid + "_" + client_code + "_" + unit_code + "_" + ques_path_6 + ".png";
                    //image.Save(HttpContext.Current.Server.MapPath("~/site_audit/") + question_path_6, image.RawFormat);
                    image.Save(FolderDetails.site_auditpath + question_path_6, image.RawFormat);
                   
                    log.Error("Android - Finally question 6 photo save  Sucessfull ....");
                }
            }

            log.Error("Line Number : " + "insert into pay_site_audit (comp_code,client_code,unit_code,grade_name,emp_code,que_1_ans,que_2_ans,que_3_ans,que_4_ans,que_5_ans,que_6_ans,remark,cur_date,que_1_path,que_2_path,que_3_path,que_4_path,que_5_path,que_6_path,location) values ((select comp_code from pay_client_master where client_code='" + client_code + "'),'" + client_code + "','" + unit_code + "','" + grade_name + "','" + emp_code + "','" + ques_1_ans + "','" + ques_2_ans + "','" + ques_3_ans + "','" + ques_4_ans + "','" + ques_5_ans + "','" + ques_6_ans + "','" + remarks + "',now(),'" + question_path_1 + "','" + question_path_2 + "','" + question_path_3 + "','" + question_path_4 + "','" + question_path_5 + "','" + question_path_6 + "','" + current_address + "')");
            d.operation("insert into pay_site_audit (comp_code,client_code,unit_code,grade_name,emp_code,que_1_ans,que_2_ans,que_3_ans,que_4_ans,que_5_ans,que_6_ans,remark,cur_date,que_1_path,que_2_path,que_3_path,que_4_path,que_5_path,que_6_path,location) values ((select comp_code from pay_client_master where client_code='" + client_code + "'),'" + client_code + "','" + unit_code + "','" + grade_name + "','" + emp_code + "','" + ques_1_ans + "','" + ques_2_ans + "','" + ques_3_ans + "','" + ques_4_ans + "','" + ques_5_ans + "','" + ques_6_ans + "','" + remarks + "',now(),'" + question_path_1 + "','" + question_path_2 + "','" + question_path_3 + "','" + question_path_4 + "','" + question_path_5 + "','" + question_path_6 + "','" + current_address + "')");

        }
        catch (Exception error_geolocation)
        {
            log.Error(error_geolocation.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_geolocation, true).GetFrame(0).GetFileLineNumber());

        }
        finally
        {
            log.Error("Android - Finally Employee site_audit_data ....");
        }
    }

   
    // New Employee Requirement Form insert
    public void new_employee_requirement_form(string emp_code, string client_code, string unit_code, string grade_name,
        string employee_name, string father_name, string dob, string gender, string doj, 
        string blood_group, string working_hours, string address, string mobile_no, string bank_holder_name, 
        string account_no, string branch_name, string ifsc_code, string adhar_no, string adhar_image, string adhar_imgpath,string emp_image,
        string emp_imgpath,string police_image,string police_imgpath,string bankbook_image,string bankbook_imgpath)
    {
        Image image = null;
       string question_path_1="", question_path_2="", question_path_3="", question_path_4="";
        log.Error("Android - Inside new employee reuirement form");

        if (!Directory.Exists(FolderDetails.new_employee_requirement_document))
        {
            Directory.CreateDirectory(FolderDetails.new_employee_requirement_document);
        }

        try
        {
            string temp = d.getsinglestring("SELECT coalesce(MAX(id), 0)+1 as id FROM  pay_new_employee_requirement");
             log.Error("Android - Inside new employee reuirement form"+temp);
            if (adhar_imgpath == "empReuirement_adharcard")
            {
                byte[] imageBytes = Convert.FromBase64String(adhar_image);
                // Convert byte[] to Image
                using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                {
                    image = Image.FromStream(ms, true);
                    question_path_1 =  temp + "_adharcard.png";
                   // image.Save(HttpContext.Current.Server.MapPath("~/new_employee_requirement_document/") + question_path_1, image.RawFormat);
                   //folder location changes
                    image.Save(FolderDetails.new_employee_requirement_document + question_path_1, image.RawFormat);
                    
                    log.Error("Android - Finally empReuirement_adharcard  photo save Sucessfull ....");
                }
            }
            if (emp_imgpath == "empReuirement_emp")
            {
                byte[] imageBytes = Convert.FromBase64String(emp_image);
                // Convert byte[] to Image
                using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                {
                    image = Image.FromStream(ms, true);
                    question_path_2 = temp + "_employeeimage.png";
                   // image.Save(HttpContext.Current.Server.MapPath("~/new_employee_requirement_document/") + question_path_2, image.RawFormat);
                    //folder location changes
                    image.Save(FolderDetails.new_employee_requirement_document + question_path_2, image.RawFormat);
                   
                    log.Error("Android - Finally empReuirement_emp photo save Sucessfull ....");
                }
            }
            if (police_imgpath == "empReuirement_policeverification")
            {
                byte[] imageBytes = Convert.FromBase64String(police_image);
                // Convert byte[] to Image
                using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                {
                    image = Image.FromStream(ms, true);
                    question_path_3 =  temp + "_policeverification.png";
                    //image.Save(HttpContext.Current.Server.MapPath("~/new_employee_requirement_document/") + question_path_3, image.RawFormat);

                    //folder location changes
                    image.Save(FolderDetails.new_employee_requirement_document + question_path_3, image.RawFormat);
                    log.Error("Android - Finally empReuirement_policeverification  photo save Sucessfull ....");
                }
            }
            if (bankbook_imgpath == "empReuirement_bankbook")
            {
                byte[] imageBytes = Convert.FromBase64String(bankbook_image);
                // Convert byte[] to Image
                using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                {
                    image = Image.FromStream(ms, true);
                    question_path_4 = temp + "_bankbook.png";
                   // image.Save(HttpContext.Current.Server.MapPath("~/new_employee_requirement_document/") + question_path_4, image.RawFormat);

                    //folder location changes
                    image.Save(FolderDetails.new_employee_requirement_document + question_path_4, image.RawFormat);
                    log.Error("Android - Finally empReuirement_bankbook 4  photo save Sucessfull ....");
                }
            }


            log.Error("Line Number : " + "insert into pay_new_employee_requirement (comp_code,client_name,unit_name,grade,supervisor_code,new_employee_name,father_name,dob,gender,doj,blood_group,working_hours,address,mobile_no,bank_holder_name,account_no,branch_name,ifsc_code,adhar_no,adharcard_imgpath,employee_imgpath,police_imgpath,bank_imgpath,moveto_employeemaster,cur_date) values ((select comp_code from pay_client_master where client_code='" + client_code + "'),'" + client_code + "','" + unit_code + "','" + grade_name + "','" + emp_code + "','" + employee_name + "','" + father_name + "','" + dob + "','" + gender + "','" + doj + "','" + blood_group + "','" + working_hours + "','" + address + "','" + mobile_no + "','" + bank_holder_name + "','" + account_no + "','" + branch_name + "','" + ifsc_code + "','" + adhar_no + "','" + question_path_1 + "','" + question_path_2 + "','" + question_path_3 + "','" + question_path_4 + "','0',DATE_ADD(now(),INTERVAL 330 MINUTE))");
           // d.operation("insert into pay_new_employee_requirement (comp_code,client_name,unit_name,grade,supervisor_code,new_employee_name,father_name,dob,gender,doj,blood_group,working_hours,address,mobile_no,bank_holder_name,account_no,branch_name,ifsc_code,adhar_no,adharcard_imgpath,employee_imgpath,police_imgpath,bank_imgpath,moveto_employeemaster,cur_date) values ((select comp_code from pay_client_master where client_code='" + client_code + "'),'" + client_code + "','" + unit_code + "','" + grade_name + "','" + emp_code + "','" + employee_name + "','" + father_name + "','" + dob + "','" + gender + "','" + doj + "','" + blood_group + "','" + working_hours + "','" + address + "','" + mobile_no + "','" + bank_holder_name + "','" + account_no + "','" + branch_name + "','" + ifsc_code + "','" + adhar_no + "','" + question_path_1 + "','" + question_path_2 + "','" + question_path_3 + "','" + question_path_4 + "','0',now())");
           
            //time zone changes
            d.operation("insert into pay_new_employee_requirement (comp_code,client_name,unit_name,grade,supervisor_code,new_employee_name,father_name,dob,gender,doj,blood_group,working_hours,address,mobile_no,bank_holder_name,account_no,branch_name,ifsc_code,adhar_no,adharcard_imgpath,employee_imgpath,police_imgpath,bank_imgpath,moveto_employeemaster,cur_date) values ((select comp_code from pay_client_master where client_code='" + client_code + "'),'" + client_code + "','" + unit_code + "','" + grade_name + "','" + emp_code + "','" + employee_name + "','" + father_name + "','" + dob + "','" + gender + "','" + doj + "','" + blood_group + "','" + working_hours + "','" + address + "','" + mobile_no + "','" + bank_holder_name + "','" + account_no + "','" + branch_name + "','" + ifsc_code + "','" + adhar_no + "','" + question_path_1 + "','" + question_path_2 + "','" + question_path_3 + "','" + question_path_4 + "','0',now())");
          //  string maxid = d.getsinglestring("insert into pay_new_employee_requirement (comp_code,client_name,unit_name,grade,supervisor_code,new_employee_name,father_name,dob,gender,doj,blood_group,working_hours,address,mobile_no,bank_holder_name,account_no,branch_name,ifsc_code,adhar_no,adharcard_imgpath,employee_imgpath,police_imgpath,bank_imgpath,moveto_employeemaster,cur_date) values ((select comp_code from pay_client_master where client_code='" + client_code + "'),'" + client_code + "','" + unit_code + "','" + grade_name + "','" + emp_code + "','" + employee_name + "','" + father_name + "','" + dob + "','" + gender + "','" + doj + "','" + blood_group + "','" + working_hours + "','" + address + "','" + mobile_no + "','" + bank_holder_name + "','" + account_no + "','" + branch_name + "','" + ifsc_code + "','" + adhar_no + "','" + question_path_1 + "','" + question_path_2 + "','" + question_path_3 + "','" + question_path_4 + "','0',now());select max(id)+1 from pay_new_employee_requirement;");
           
        }
        catch (Exception error_geolocation)
        {
            log.Error(error_geolocation.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_geolocation, true).GetFrame(0).GetFileLineNumber());

        }
        finally
        {
            log.Error("Android - Finally Employee site_audit_data ....");
        }
    }


    //---- Adhar card , Police verification And pan card approved comment details ---//
    public DataTable GetAdharPolicePanApprovedComment(string userName)
    {
        string query = "";
        DataTable userDetailsTable = new DataTable();

        userDetailsTable.Columns.Add(new DataColumn("emp_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("image_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("comments", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("police_verification_End_date", typeof(String)));

        try
        {

            int res1;
            log.Info("Android - Inside GetAdharPolicePanApprovedComment..");
             //query = "select id,emp_name,image_name,comments from pay_document_verification where emp_code='"+userName+"' and android_flag='1'";
            query = "select id,pay_document_verification.emp_name,case `image_name` when 'police_verification_form' then 'Police verification form'	when 'adhar_card_upload' then 'Adhar card' when 'Pan_card_upload' then 'Pan card' when 'Employee_photo_upload' then 'Employee id card'  WHEN 'joining_form' THEN 'Joining Form'  WHEN 'form_11' THEN 'Form 11' WHEN 'form_2' THEN 'Form 2' WHEN 'bank_passbook' THEN 'Bank Passbook' WHEN 'passprt_size_photo' THEN 'Passport size photo' else '' end as image_name,pay_document_verification.comments,(select police_verification_End_date from pay_employee_master where police_verification_End_date > date_format(DATE_ADD(now(), INTERVAL 8 DAY),'%d/%m/%y')) as  police_verification_End_date from pay_document_verification  inner join pay_employee_master on pay_document_verification.emp_code= pay_employee_master.emp_code where pay_document_verification.emp_code='" + userName + "' and android_flag='1'";
             log.Info("Android - Inside GetAdharPolicePanApprovedComment.." + query);
            MySqlCommand command = new MySqlCommand(query, d1.con);
            d1.con.Open();
            MySqlDataReader reader1 = command.ExecuteReader();
            if (reader1.HasRows)
            {
                while (reader1.Read())
                {
                    userDetailsTable.Rows.Add(reader1["emp_name"].ToString(), reader1["image_name"].ToString(), reader1["comments"].ToString(), reader1["police_verification_End_date"].ToString());
                    log.Info("Android - Inside GetAdharPolicePanApprovedComment..update pay_document_verification set android_flag='2' where id='" + reader1["id"].ToString() + "'");

                    res1 = d.operation("update pay_document_verification set android_flag='2' where id='" + reader1["id"].ToString() + "'");
                }
            }

            reader1.Close();
            d1.con.Close();
        }
        catch (Exception error_leave_details)
        {
            log.Error(error_leave_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d1.con.Close();
            log.Error("Android - Finally GetAdharPolicePanApprovedComment....");
        }
        return userDetailsTable;

    }

    //----  Police verification  update notification details ---//
    public DataTable GetPoliceValidDate(string userName)
    {
        string query = "";
        DataTable userDetailsTable = new DataTable();

        userDetailsTable.Columns.Add(new DataColumn("emp_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("police_verification_End_date", typeof(String)));

        try
        {

            int res1;
            log.Info("Android - Inside GetPoliceValidDate..");
            //query = "select id,emp_name,image_name,comments from pay_document_verification where emp_code='"+userName+"' and android_flag='1'";
            query = "select emp_name, police_verification_End_date from pay_employee_master where emp_code='" + userName + "'";
            log.Info("Android - Inside GetPoliceValidDate.." + query);
            MySqlCommand command = new MySqlCommand(query, d1.con);
            d1.con.Open();
            MySqlDataReader reader1 = command.ExecuteReader();
            if (reader1.HasRows)
            {
                while (reader1.Read())
                {
                    userDetailsTable.Rows.Add(reader1["emp_name"].ToString(), reader1["police_verification_End_date"].ToString());
                   
                }
            }

            reader1.Close();
            d1.con.Close();
        }
        catch (Exception error_leave_details)
        {
            log.Error(error_leave_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d1.con.Close();
            log.Error("Android - Finally GetPoliceValidDate....");
        }
        return userDetailsTable;

    }

    // Site Audit Approve And reject comment send notification
    public DataTable GetSuiteAuditComment(string userName)
    {
        string query = "";
        DataTable userDetailsTable = new DataTable();

        userDetailsTable.Columns.Add(new DataColumn("emp_code", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("client_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("unit_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("grade_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("comment", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("cur_date", typeof(String)));

        try
        {

            int res1;
            log.Info("Android - Inside GetSuiteAuditComment..");
            //query = "select id,emp_name,image_name,comments from pay_document_verification where emp_code='"+userName+"' and android_flag='1'";
            query = "select pay_site_audit.id , pay_site_audit.emp_code, pay_client_master.client_name, CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as unit_name,pay_site_audit.grade_name, case android_flag when 1 then 'Approve site audit' when  2 then concat('Rejected :',`pay_site_audit`.`comment`) when  3 then `pay_site_audit`.`comment` else '' end as 'comment', pay_site_audit.android_flag,date_format(pay_site_audit.cur_date,'%d/%m/%Y') as cur_date from pay_site_audit inner join pay_client_master on pay_site_audit.comp_code=pay_client_master.comp_code and pay_site_audit.client_code=pay_client_master.client_code inner join pay_unit_master on pay_site_audit.comp_code=pay_unit_master.comp_code and pay_site_audit.unit_code=pay_unit_master.unit_code where pay_site_audit.emp_code='" + userName + "' and `android_flag` in('1','2') and `android_notification_flag`= '0'";
            log.Info("Android - Inside GetSuiteAuditComment.." + query);
            MySqlCommand command = new MySqlCommand(query, d1.con);
            d1.con.Open();
            MySqlDataReader reader1 = command.ExecuteReader();
            if (reader1.HasRows)
            {
                while (reader1.Read())
                {
                    userDetailsTable.Rows.Add(reader1["emp_code"].ToString(), reader1["client_name"].ToString(), reader1["unit_name"].ToString(), reader1["grade_name"].ToString(), reader1["comment"].ToString(), reader1["cur_date"].ToString());
                    log.Info("Android - Inside GetSuiteAuditComment..update pay_site_audit set android_notification_flag='1' where id='" + reader1["id"].ToString() + "'");

                    res1 = d.operation("update pay_site_audit set android_notification_flag='1' where id='" + reader1["id"].ToString() + "'");
                }
            }

            reader1.Close();
            d1.con.Close();
        }
        catch (Exception error_leave_details)
        {
            log.Error(error_leave_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d1.con.Close();
            log.Error("Android - Finally GetSuiteAuditComment....");
        }
        log.Info("Android - site audit data send " + userDetailsTable);

        return userDetailsTable;

    }


    // service rating Approve And reject comment send notification
    public DataTable GetServiceRatingComment(string userName)
    {
        string query = "";
        DataTable userDetailsTable = new DataTable();

        userDetailsTable.Columns.Add(new DataColumn("emp_code", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("client_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("unit_name", typeof(String)));
        //userDetailsTable.Columns.Add(new DataColumn("grade_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("comment", typeof(String)));
       // userDetailsTable.Columns.Add(new DataColumn("cur_date", typeof(String)));

        try
        {

            int res1;
            log.Info("Android - Inside GetServiceRatingComment..");
            //query = "select id,emp_name,image_name,comments from pay_document_verification where emp_code='"+userName+"' and android_flag='1'";
            query = "SELECT `pay_service_rating`.`id`, `pay_service_rating`.`emp_code`, `pay_client_master`.`client_name`, CONCAT((SELECT DISTINCT (`STATE_CODE`) FROM `pay_state_master` WHERE `STATE_NAME` = `pay_unit_master`.`STATE_NAME`), '_', `UNIT_CITY`, '_', `UNIT_ADD1`, '_', `UNIT_NAME`) AS 'unit_name', case pay_service_rating.flag when 1 then 'Approve service rating' when  2 then concat('Rejected :',`pay_service_rating`.`comment`) when  3 then `pay_service_rating`.`comment` else '' end  as 'comment', pay_service_rating.flag, `android_notification_flag` FROM `pay_service_rating` INNER JOIN `pay_client_master` ON `pay_service_rating`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_service_rating`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_service_rating`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_service_rating`.`unit_code` = `pay_unit_master`.`unit_code` WHERE `pay_service_rating`.`emp_code` = '" + userName + "' AND pay_service_rating.`flag` in('1','2') and `android_notification_flag`= '0'";
            log.Info("Android - Inside GetServiceRatingComment.." + query);
            MySqlCommand command = new MySqlCommand(query, d1.con);
            d1.con.Open();
            MySqlDataReader reader1 = command.ExecuteReader();
            if (reader1.HasRows)
            {
                while (reader1.Read())
                {
                   // userDetailsTable.Rows.Add(reader1["emp_code"].ToString(), reader1["client_name"].ToString(), reader1["unit_name"].ToString(), reader1["grade_name"].ToString(), reader1["comment"].ToString(), reader1["cur_date"].ToString());
                    userDetailsTable.Rows.Add(reader1["emp_code"].ToString(), reader1["client_name"].ToString(), reader1["unit_name"].ToString(), reader1["comment"].ToString());
				    log.Info("Android - Inside GetServiceRatingComment..update pay_service_rating set android_notification_flag='1' where id='" + reader1["id"].ToString() + "'");

                    res1 = d.operation("update pay_service_rating set android_notification_flag='1' where id='" + reader1["id"].ToString() + "'");
                }
            }

            reader1.Close();
            d1.con.Close();
        }
        catch (Exception error_leave_details)
        {
            log.Error(error_leave_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d1.con.Close();
            log.Error("Android - Finally GetServiceRatingComment....");
        }
        log.Info("Android - GetServiceRatingComment send " + userDetailsTable);

        return userDetailsTable;

    }

    // Operation management team schedule employee Site audit 
    public DataTable GetOperationSiteauditschedule(string userName)
    {
        string query = "";
        DataTable userDetailsTable = new DataTable();

        userDetailsTable.Columns.Add(new DataColumn("emp_code", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("client_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("state", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("unit_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("operation_date", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("start_time", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("end_time", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("comment", typeof(String)));

        try
        {

            int res1;
            log.Info("Android - Inside GetOperationSiteauditschedule..");
            //query = "select id,emp_name,image_name,comments from pay_document_verification where emp_code='"+userName+"' and android_flag='1'";
            //query = "select pay_op_management_details.id, pay_op_management_details.emp_code,pay_client_master.CLIENT_NAME as client_name,pay_op_management_details.state,CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as unit_name,date_format(`pay_op_management_details`.`OPERATION_DATE`,'%d/%m/%Y') as operation_date,pay_op_management_details.START_TIME as start_time,pay_op_management_details.END_TIME as end_time from pay_op_management_details inner join pay_client_master on pay_op_management_details.comp_code=pay_client_master.comp_code and pay_op_management_details.client_code=pay_client_master.client_code inner join pay_unit_master on pay_op_management_details.comp_code=pay_unit_master.comp_code and pay_op_management_details.unit_code=pay_unit_master.unit_code  where pay_op_management_details.emp_code='" + userName + "' and pay_op_management_details.android_flag='0'";
          
            // add comment field
            query = "select pay_op_management_details.id, pay_op_management_details.emp_code,pay_client_master.CLIENT_NAME as client_name,pay_op_management_details.state,CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as unit_name,date_format(`pay_op_management_details`.`OPERATION_DATE`,'%d/%m/%Y') as operation_date,pay_op_management_details.START_TIME as start_time,pay_op_management_details.END_TIME as end_time, ifnull(comment,status) as 'comment' from pay_op_management_details inner join pay_client_master on pay_op_management_details.comp_code=pay_client_master.comp_code and pay_op_management_details.client_code=pay_client_master.client_code inner join pay_unit_master on pay_op_management_details.comp_code=pay_unit_master.comp_code and pay_op_management_details.unit_code=pay_unit_master.unit_code  where pay_op_management_details.emp_code='" + userName + "' and pay_op_management_details.android_flag='1' and pay_op_management_details.flag in (1,2)";

            log.Info("Android - Inside GetOperationSiteauditschedule.." + query);
            MySqlCommand command = new MySqlCommand(query, d1.con);
            d1.con.Open();
            MySqlDataReader reader1 = command.ExecuteReader();
            if (reader1.HasRows)
            {
                while (reader1.Read())
                {
                    userDetailsTable.Rows.Add(reader1["emp_code"].ToString(), reader1["client_name"].ToString(), reader1["state"].ToString(), reader1["unit_name"].ToString(), reader1["operation_date"].ToString(), reader1["start_time"].ToString(), reader1["end_time"].ToString(), reader1["comment"].ToString());
                    log.Info("Android - Inside GetOperationSiteauditschedule..update pay_op_management_details set android_flag='2' where id='" + reader1["id"].ToString() + "'");

                    res1 = d.operation("update pay_op_management_details set android_flag='2' where id='" + reader1["id"].ToString() + "'");
                }
            }

            reader1.Close();
            d1.con.Close();
        }
        catch (Exception error_leave_details)
        {
            log.Error(error_leave_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d1.con.Close();
            log.Error("Android - Finally GetOperationSiteauditschedule....");
        }
        log.Info("Android - GetOperationSiteauditschedule send " + userDetailsTable);

        return userDetailsTable;

    }


    // Operation management team schedule GetOperationSiteauditschedule_Notification
    public DataTable GetOperationSiteauditschedule_Notification(string userName)
    {
        string query = "";
        DataTable userDetailsTable = new DataTable();

        userDetailsTable.Columns.Add(new DataColumn("emp_code", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("client_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("state", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("unit_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("operation_date", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("start_time", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("end_time", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("comment", typeof(String)));

        try
        {

            int res1;
            log.Info("Android - Inside GetOperationSiteauditschedule_Notification..");
            //query = "select id,emp_name,image_name,comments from pay_document_verification where emp_code='"+userName+"' and android_flag='1'";
            //query = "select pay_op_management_details.id, pay_op_management_details.emp_code,pay_client_master.CLIENT_NAME as client_name,pay_op_management_details.state,CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as unit_name,date_format(`pay_op_management_details`.`OPERATION_DATE`,'%d/%m/%Y') as operation_date,pay_op_management_details.START_TIME as start_time,pay_op_management_details.END_TIME as end_time from pay_op_management_details inner join pay_client_master on pay_op_management_details.comp_code=pay_client_master.comp_code and pay_op_management_details.client_code=pay_client_master.client_code inner join pay_unit_master on pay_op_management_details.comp_code=pay_unit_master.comp_code and pay_op_management_details.unit_code=pay_unit_master.unit_code  where pay_op_management_details.emp_code='" + userName + "' and pay_op_management_details.android_flag='0'";

            // add comment field
            query = "select pay_op_management_details.id, pay_op_management_details.emp_code,pay_client_master.CLIENT_NAME as client_name,pay_op_management_details.state,CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as unit_name,date_format(`pay_op_management_details`.`OPERATION_DATE`,'%d/%m/%Y') as operation_date,pay_op_management_details.START_TIME as start_time,pay_op_management_details.END_TIME as end_time, ifnull(comment,status) as 'comment' from pay_op_management_details inner join pay_client_master on pay_op_management_details.comp_code=pay_client_master.comp_code and pay_op_management_details.client_code=pay_client_master.client_code inner join pay_unit_master on pay_op_management_details.comp_code=pay_unit_master.comp_code and pay_op_management_details.unit_code=pay_unit_master.unit_code  where pay_op_management_details.emp_code='" + userName + "' and pay_op_management_details.android_flag='0' and pay_op_management_details.flag = '5' ";

            log.Info("Android - Inside GetOperationSiteauditschedule_Notification.." + query);
            MySqlCommand command = new MySqlCommand(query, d1.con);
            d1.con.Open();
            MySqlDataReader reader1 = command.ExecuteReader();
            if (reader1.HasRows)
            {
                while (reader1.Read())
                {
                    userDetailsTable.Rows.Add(reader1["emp_code"].ToString(), reader1["client_name"].ToString(), reader1["state"].ToString(), reader1["unit_name"].ToString(), reader1["operation_date"].ToString(), reader1["start_time"].ToString(), reader1["end_time"].ToString(), reader1["comment"].ToString());
                    log.Info("Android - Inside GetOperationSiteauditschedule_Notification..update pay_op_management_details set android_flag='1' where id='" + reader1["id"].ToString() + "'");

                    res1 = d.operation("update pay_op_management_details set android_flag='1' where id='" + reader1["id"].ToString() + "'");
                }
            }

            reader1.Close();
            d1.con.Close();
        }
        catch (Exception error_leave_details)
        {
            log.Error(error_leave_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d1.con.Close();
            log.Error("Android - Finally GetOperationSiteauditschedule_Notification....");
        }
        log.Info("Android - GetOperationSiteauditschedule_Notification send " + userDetailsTable);

        return userDetailsTable;

    }

    // get travelling expenses mode list
    public DataTable Gettravellingexpensesmode(string userName)
    {
        string query = "";
        DataTable userDetailsTable = new DataTable();

        userDetailsTable.Columns.Add(new DataColumn("chkair", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("chkbus", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("chktraint1", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("chktraint2", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("chktraint3", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("chkcabtaxi", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("chkauto", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("chkownedvehicle", typeof(String)));

        try
        {

            int res1;
            log.Info("Android - Inside Gettravellingexpensesmode..");
            query = "select chkair,chkbus,chktraint1,chktraint2,chktraint3,chkcabtaxi,chkauto,chkownedvehicle from pay_travel_policy_master where id = (select policy_id from pay_travel_emp_policy where emp_code = '" + userName + "')";
            log.Info("Android - Inside Gettravellingexpensesmode.." + query);
            MySqlCommand command = new MySqlCommand(query, d1.con);
            d1.con.Open();
            MySqlDataReader reader1 = command.ExecuteReader();
            if (reader1.HasRows)
            {
                while (reader1.Read())
                {
                    userDetailsTable.Rows.Add(reader1["chkair"].ToString(), reader1["chkbus"].ToString(), reader1["chktraint1"].ToString(), reader1["chktraint2"].ToString(), reader1["chktraint3"].ToString(), reader1["chkcabtaxi"].ToString(), reader1["chkauto"].ToString(), reader1["chkownedvehicle"].ToString());
                }
            }

            reader1.Close();
            d1.con.Close();
        }
        catch (Exception error_leave_details)
        {
            log.Error(error_leave_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d1.con.Close();
            log.Error("Android - Finally Gettravellingexpensesmode....");
        }
        log.Info("Android - Gettravellingexpensesmode send " + userDetailsTable);

        return userDetailsTable;
    }

    public DataTable GetUserContactDetails(String client_code, String unit_code, String userName)
    {
        DataTable userDetailsTable = new DataTable();
        try
        {

            userDetailsTable.Columns.Add(new DataColumn("LocationHead_Name", typeof(String)));
            userDetailsTable.Columns.Add(new DataColumn("LocationHead_mobileno", typeof(String)));
            userDetailsTable.Columns.Add(new DataColumn("LocationHead_Emailid", typeof(String)));
            userDetailsTable.Columns.Add(new DataColumn("emp_name", typeof(String)));
            userDetailsTable.Columns.Add(new DataColumn("emp_mobile_no", typeof(String)));

            log.Error("Android - Inside GetUserContactDetails..");
            string query = "select pay_unit_master.LocationHead_Name,pay_unit_master.LocationHead_mobileno,pay_unit_master.LocationHead_Emailid ,(SELECT emp_name FROM pay_employee_master a WHERE a.emp_code = pay_client_state_role_grade.emp_code) as 'emp_name',(SELECT EMP_MOBILE_NO FROM pay_employee_master a WHERE a.emp_code = pay_client_state_role_grade.emp_code) as 'emp_mobile_no' from  pay_unit_master inner join pay_client_state_role_grade on pay_unit_master.unit_code=pay_client_state_role_grade.unit_code and pay_unit_master.comp_code=pay_client_state_role_grade.comp_code where pay_unit_master.unit_code='" + unit_code + "' and pay_unit_master.comp_code=(select comp_code from pay_employee_master where emp_code='" + userName + "') and pay_unit_master.client_code='" + client_code + "' and pay_client_state_role_grade.department_type = 'Admin' limit 1";
            
            MySqlCommand command = new MySqlCommand(query, d.con);
            d.con.Open();
            MySqlDataReader reader = command.ExecuteReader();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    userDetailsTable.Rows.Add(reader["LocationHead_Name"].ToString(), reader["LocationHead_mobileno"].ToString(),
                        reader["LocationHead_Emailid"].ToString(), reader["emp_name"].ToString(), reader["emp_mobile_no"].ToString());
                }
            }

            reader.Close();
        }
        catch (Exception error_dept_details)
        {
            log.Error(error_dept_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_dept_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally GetUserContactDetails....");
        }
        return userDetailsTable;
    }


    //for field officer

    public DataTable GetUserContactFieldDetails(string emp_code)
    {
        DataTable userDetailsTable = new DataTable();
        try
        {

            userDetailsTable.Columns.Add(new DataColumn("ADMIN_NAME", typeof(String)));
            userDetailsTable.Columns.Add(new DataColumn("ADMIN_MOBILE_NO", typeof(String)));
            userDetailsTable.Columns.Add(new DataColumn("FIELD_OFFICER_NAME", typeof(String)));
            userDetailsTable.Columns.Add(new DataColumn("FEILD_OFFICER_MOBILE_NO", typeof(String)));


            log.Error("Android - Inside GetUserContactFieldDetails..");
            //string query = "SELECT pay_employee_master.EMP_NAME as EMP_NAME,pay_employee_master.Emp_Code as EMP_CODE,(SELECT Grade_desc FROM pay_grade_master g WHERE g.grade_code = pay_employee_master.GRADE_CODE and g.comp_code = pay_employee_master.comp_CODE) AS 'GRADE_CODE',(SELECT company_name FROM pay_company_master c WHERE c.comp_code = pay_employee_master.comp_code) AS 'COMP_NAME',pay_unit_master.UNIT_NAME as UNIT_NAME,(SELECT DEPT_NAME FROM pay_department_master d WHERE d.DEPT_CODE = pay_employee_master.DEPT_CODE) AS 'DEPT_CODE',pay_employee_master.emp_mobile_no AS 'EMP_MOBILE_NO',CASE GENDER WHEN 'M' THEN 'Male' WHEN 'F' THEN 'Female' ELSE 'Other' END AS 'GENDER',pay_employee_master.in_time AS 'SHIFT_TIME',DATE_FORMAT(pay_employee_master.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE',DATE_FORMAT(pay_employee_master.BIRTH_DATE, '%d/%m/%Y') AS 'BIRTH_DATE', attendance_id AS 'REPORTING_TO' FROM pay_employee_master,pay_unit_master Where pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE and pay_employee_master.EMP_CODE='" + userName + "'";
            //string query = "SELECT pay_employee_master.EMP_NAME as EMP_NAME,pay_employee_master.Emp_Code as EMP_CODE,(SELECT Grade_desc FROM pay_grade_master g WHERE g.grade_code = pay_employee_master.GRADE_CODE and g.comp_code = pay_employee_master.comp_CODE) AS 'GRADE_CODE',(SELECT company_name FROM pay_company_master c WHERE c.comp_code = pay_employee_master.comp_code) AS 'COMP_NAME',pay_unit_master.UNIT_NAME as UNIT_NAME,pay_images_master.EMP_PHOTO  AS 'DEPT_CODE',pay_employee_master.emp_mobile_no AS 'EMP_MOBILE_NO',CASE GENDER WHEN 'M' THEN 'Male' WHEN 'F' THEN 'Female' ELSE 'Other' END AS 'GENDER',pay_employee_master.in_time AS 'SHIFT_TIME',DATE_FORMAT(pay_employee_master.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE',DATE_FORMAT(pay_employee_master.BIRTH_DATE, '%d/%m/%Y') AS 'BIRTH_DATE', attendance_id AS 'REPORTING_TO' FROM pay_employee_master,pay_unit_master,pay_images_master Where pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE and pay_employee_master.emp_code=pay_images_master.emp_code and pay_employee_master.EMP_CODE='" + userName + "'";
            //string query = "SELECT (SELECT `pay_employee_master`.`EMP_NAME` FROM `pay_employee_master` WHERE `EMP_CODE` IN (SELECT `EMP_CODE` FROM `pay_client_state_role_grade` WHERE `pay_client_state_role_grade`.`comp_code` IN (SELECT `COMP_CODE` FROM `pay_op_management` WHERE `pay_op_management`.`EMP_CODE` = '" + emp_code + "') AND `pay_client_state_role_grade`.`unit_code` IN (SELECT `unit_code` FROM `pay_op_management` WHERE `pay_op_management`.`EMP_CODE` = '" + emp_code + "') AND `pay_client_state_role_grade`.`department_type` = 'Admin')) AS 'ADMIN_NAME', (SELECT `pay_employee_master`.`EMP_MOBILE_NO` FROM `pay_employee_master` WHERE `EMP_CODE` IN (SELECT `EMP_CODE` FROM `pay_client_state_role_grade` WHERE `pay_client_state_role_grade`.`comp_code` IN (SELECT `comp_code` FROM `pay_op_management` WHERE `pay_op_management`.`EMP_CODE` = '" + emp_code + "') AND `pay_client_state_role_grade`.`unit_code` IN (SELECT `unit_code` FROM `pay_op_management` WHERE `pay_op_management`.`EMP_CODE` = '" + emp_code + "') AND `pay_client_state_role_grade`.`department_type` = 'Admin')) AS 'ADMIN_MOBILE_NO', `pay_op_management`.`field_officer_name` AS 'FIELD_OFFICER_NAME', `pay_op_management`.`MOBILE_NO` AS 'FEILD_OFFICER_MOBILE_NO' FROM `pay_unit_master` INNER JOIN `pay_op_management` ON `pay_unit_master`.`comp_code` = `pay_op_management`.`comp_code` AND `pay_unit_master`.`unit_code` = `pay_op_management`.`unit_code` WHERE `pay_op_management`.`emp_code` = '" + emp_code + "'";
            string query = "select pay_op_management.mobile_no as 'FEILD_OFFICER_MOBILE_NO',pay_op_management.field_officer_name as 'FIELD_OFFICER_NAME',	(SELECT emp_name FROM pay_employee_master a WHERE a.emp_code = pay_client_state_role_grade.emp_code) as 'ADMIN_NAME',	(SELECT EMP_MOBILE_NO FROM pay_employee_master a WHERE a.emp_code = pay_client_state_role_grade.emp_code) as 'ADMIN_MOBILE_NO' 	from pay_client_state_role_grade inner join pay_op_management on pay_client_state_role_grade.comp_code=pay_op_management.comp_code and pay_client_state_role_grade.unit_code=pay_op_management.unit_code 	where pay_client_state_role_grade.department_type='Admin' and pay_client_state_role_grade.unit_code=(select unit_code from pay_employee_master where emp_code='"+emp_code+"') and  pay_client_state_role_grade.comp_code=(Select comp_code from pay_employee_master where emp_code='"+emp_code+"') limit 1";
            MySqlCommand command = new MySqlCommand(query, d.con);
            d.con.Open();
            MySqlDataReader reader = command.ExecuteReader();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    userDetailsTable.Rows.Add(reader["ADMIN_NAME"].ToString(), reader["ADMIN_MOBILE_NO"].ToString(),
                        reader["FIELD_OFFICER_NAME"].ToString(), reader["FEILD_OFFICER_MOBILE_NO"]);
                }
            }

            reader.Close();
        }
        catch (Exception error_dept_details)
        {
            log.Error(error_dept_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_dept_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally GetUserContactFieldDetails....");
        }
        return userDetailsTable;
    }

    // Employee Joining Document List 
    public void Joining_documentList(string emp_code, string ques_image_1, string ques_path_1, string ques_image_2, string ques_path_2, 
        string ques_image_3, string ques_path_3, string ques_image_4, string ques_path_4, string ques_image_5, string ques_path_5, string ques_image_6, string ques_path_6, string ques_image_7, string ques_path_7)
    {
        Image image = null;
        string verificationname = "";
        string emp_code_id = "";
        string question_path_1 = "", question_path_2 = "", question_path_3 = "", question_path_4 = "", question_path_5 = "", question_path_6 = "", question_path_7 = "";
        log.Error("Android - Inside Employee Joining_documentList");

        if (!Directory.Exists(FolderDetails.Temp_images))
        {
            Directory.CreateDirectory(FolderDetails.Temp_images);
        }

        try
        {
            if (ques_path_1 == "question_1")
            {
                byte[] imageBytes = Convert.FromBase64String(ques_image_1);
                // Convert byte[] to Image
                using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                {
                    image = Image.FromStream(ms, true);
                    verificationname = "joining_form";
                    emp_code_id = emp_code + "_26.png";
                    question_path_1 = emp_code + "_"  + ques_path_1 + ".png";

                    //image.Save(HttpContext.Current.Server.MapPath("~/joining_documents_kit/") + question_path_1, image.RawFormat);
                    //log.Error("Android - Finally question 1 photo save  Sucessfull ....");

                    String insert = "insert into pay_document_verification (comp_code,emp_code,emp_name,image_name,image_path,cur_date) values ((select comp_code from pay_employee_master where emp_code='" + emp_code + "'),'" + emp_code + "',(select emp_name from pay_employee_master where emp_code='" + emp_code + "'),'" + verificationname + "','" + emp_code_id + "',now())";

                    log.Error("Android - Inside Employee Adhar Card scanning details send :- " + insert);
                    MySqlCommand cmd_update = new MySqlCommand(insert, d.con);
                    d.conopen();
                    cmd_update.ExecuteNonQuery();
                    d.conclose();

                    image.Save(FolderDetails.Temp_images + emp_code_id, image.RawFormat);
                    log.Error("Android - Finally question 1 photo save  Sucessfull ....");
                }
            }
            if (ques_path_2 == "question_2")
            {
                byte[] imageBytes = Convert.FromBase64String(ques_image_2);
                // Convert byte[] to Image
                using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                {
                    image = Image.FromStream(ms, true);
                    verificationname = "form_11";
                    emp_code_id = emp_code + "_16.png";
                    question_path_2 = emp_code + "_" + ques_path_2 + ".png";
                    //image.Save(HttpContext.Current.Server.MapPath("~/joining_documents_kit/") + question_path_2, image.RawFormat);
                    //log.Error("Android - Finally question 2 photo save Sucessfull ....");
                    String insert = "insert into pay_document_verification (comp_code,emp_code,emp_name,image_name,image_path,cur_date) values ((select comp_code from pay_employee_master where emp_code='" + emp_code + "'),'" + emp_code + "',(select emp_name from pay_employee_master where emp_code='" + emp_code + "'),'" + verificationname + "','" + emp_code_id + "',now())";

                    log.Error("Android - Inside form_11 Card scanning details send :- " + insert);
                    MySqlCommand cmd_update = new MySqlCommand(insert, d.con);
                    d.conopen();
                    cmd_update.ExecuteNonQuery();
                    d.conclose();

                    //image.Save(HttpContext.Current.Server.MapPath("~/Temp_images/") + emp_code_id, image.RawFormat);
                    // floder change location
                    image.Save(FolderDetails.Temp_images+ emp_code_id, image.RawFormat);

                    log.Error("Android - Finally form_11 photo save  Sucessfull ....");
                }
            }
            if (ques_path_3 == "question_3")
            {
                byte[] imageBytes = Convert.FromBase64String(ques_image_3);
                // Convert byte[] to Image
                using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                {
                    image = Image.FromStream(ms, true);
                    verificationname = "form_2";
                    emp_code_id = emp_code + "_14.png";
                    question_path_3 = emp_code + "_" + ques_path_3 + ".png";
                    //image.Save(HttpContext.Current.Server.MapPath("~/joining_documents_kit/") + question_path_3, image.RawFormat);
                    //log.Error("Android - Finally question 3 photo save Sucessfull ....");
                    String insert = "insert into pay_document_verification (comp_code,emp_code,emp_name,image_name,image_path,cur_date) values ((select comp_code from pay_employee_master where emp_code='" + emp_code + "'),'" + emp_code + "',(select emp_name from pay_employee_master where emp_code='" + emp_code + "'),'" + verificationname + "','" + emp_code_id + "',now())";

                    log.Error("Android - Inside Employee form_2 details send :- " + insert);
                    MySqlCommand cmd_update = new MySqlCommand(insert, d.con);
                    d.conopen();
                    cmd_update.ExecuteNonQuery();
                    d.conclose();

                   // image.Save(HttpContext.Current.Server.MapPath("~/Temp_images/") + emp_code_id, image.RawFormat);
                    image.Save(FolderDetails.Temp_images + emp_code_id, image.RawFormat);
                    log.Error("Android - Finally form_2 photo save  Sucessfull ....");
                }
            }
            if (ques_path_4 == "question_4")
            {
                byte[] imageBytes = Convert.FromBase64String(ques_image_4);
                // Convert byte[] to Image
                using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                {
                    image = Image.FromStream(ms, true);
                    verificationname = "adhar_card_upload";
                    emp_code_id = emp_code + "_3.png";
                    question_path_4 = emp_code + "_" + ques_path_4 + ".png";
                    //image.Save(HttpContext.Current.Server.MapPath("~/joining_documents_kit/") + question_path_4, image.RawFormat);
                    //log.Error("Android - Finally question 4 photo save Sucessfull ....");
                    String insert = "insert into pay_document_verification (comp_code,emp_code,emp_name,image_name,image_path,cur_date) values ((select comp_code from pay_employee_master where emp_code='" + emp_code + "'),'" + emp_code + "',(select emp_name from pay_employee_master where emp_code='" + emp_code + "'),'" + verificationname + "','" + emp_code_id + "',now())";

                    log.Error("Android - Inside Employee adhar_card_upload details send :- " + insert);
                    MySqlCommand cmd_update = new MySqlCommand(insert, d.con);
                    d.conopen();
                    cmd_update.ExecuteNonQuery();
                    d.conclose();

                    //image.Save(HttpContext.Current.Server.MapPath("~/Temp_images/") + emp_code_id, image.RawFormat);
                    image.Save(FolderDetails.Temp_images + emp_code_id, image.RawFormat);
                    log.Error("Android - Finally adhar_card_upload photo save  Sucessfull ....");
                }
            }
            if (ques_path_5 == "question_5")
            {
                byte[] imageBytes = Convert.FromBase64String(ques_image_5);
                // Convert byte[] to Image
                using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                {
                    image = Image.FromStream(ms, true);
                    verificationname = "bank_passbook";
                    emp_code_id = emp_code + "_24.png";
                    question_path_5 = emp_code + "_" + ques_path_5 + ".png";
                    //image.Save(HttpContext.Current.Server.MapPath("~/joining_documents_kit/") + question_path_5, image.RawFormat);
                    //log.Error("Android - Finally question 5 photo save Sucessfull ....");
                    String insert = "insert into pay_document_verification (comp_code,emp_code,emp_name,image_name,image_path,cur_date) values ((select comp_code from pay_employee_master where emp_code='" + emp_code + "'),'" + emp_code + "',(select emp_name from pay_employee_master where emp_code='" + emp_code + "'),'" + verificationname + "','" + emp_code_id + "',now())";

                    log.Error("Android - Inside Employee bank_passbook details send :- " + insert);
                    MySqlCommand cmd_update = new MySqlCommand(insert, d.con);
                    d.conopen();
                    cmd_update.ExecuteNonQuery();
                    d.conclose();

                    //image.Save(HttpContext.Current.Server.MapPath("~/Temp_images/") + emp_code_id, image.RawFormat);
                    image.Save(FolderDetails.Temp_images + emp_code_id, image.RawFormat);
                    log.Error("Android - Finally bank_passbook photo save  Sucessfull ....");
                }
            }
            if (ques_path_6 == "question_6")
            {
                byte[] imageBytes = Convert.FromBase64String(ques_image_6);
                // Convert byte[] to Image
                using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                {
                    image = Image.FromStream(ms, true);
                    verificationname = "Pan_card_upload";
                    emp_code_id = emp_code + "_2.png";
                    question_path_6 = emp_code + "_" + ques_path_6 + ".png";
                    //image.Save(HttpContext.Current.Server.MapPath("~/joining_documents_kit/") + question_path_6, image.RawFormat);
                    //log.Error("Android - Finally question 6 photo save Sucessfull ....");
                    String insert = "insert into pay_document_verification (comp_code,emp_code,emp_name,image_name,image_path,cur_date) values ((select comp_code from pay_employee_master where emp_code='" + emp_code + "'),'" + emp_code + "',(select emp_name from pay_employee_master where emp_code='" + emp_code + "'),'" + verificationname + "','" + emp_code_id + "',now())";

                    log.Error("Android - Inside Employee Pan_card_upload details send :- " + insert);
                    MySqlCommand cmd_update = new MySqlCommand(insert, d.con);
                    d.conopen();
                    cmd_update.ExecuteNonQuery();
                    d.conclose();

                    //image.Save(HttpContext.Current.Server.MapPath("~/Temp_images/") + emp_code_id, image.RawFormat);
                    image.Save( FolderDetails.Temp_images + emp_code_id, image.RawFormat);
                    log.Error("Android - Finally Pan_card_upload photo save  Sucessfull ....");
                }
            }
            if (ques_path_7 == "question_7")
            {
                byte[] imageBytes = Convert.FromBase64String(ques_image_7);
                // Convert byte[] to Image
                using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                {
                    image = Image.FromStream(ms, true);
                    verificationname = "passprt_size_photo";
                    emp_code_id = emp_code + "_1.png";
                    question_path_7 = emp_code + "_" + ques_path_7 + ".png";
                    //image.Save(HttpContext.Current.Server.MapPath("~/joining_documents_kit/") + question_path_7, image.RawFormat);
                    //log.Error("Android - Finally question 7  photo save Sucessfull ....");
                    String insert = "insert into pay_document_verification (comp_code,emp_code,emp_name,image_name,image_path,cur_date) values ((select comp_code from pay_employee_master where emp_code='" + emp_code + "'),'" + emp_code + "',(select emp_name from pay_employee_master where emp_code='" + emp_code + "'),'" + verificationname + "','" + emp_code_id + "',now())";

                    log.Error("Android - Inside Employee passprt_size_photo details send :- " + insert);
                    MySqlCommand cmd_update = new MySqlCommand(insert, d.con);
                    d.conopen();
                    cmd_update.ExecuteNonQuery();
                    d.conclose();

                    //image.Save(HttpContext.Current.Server.MapPath("~/Temp_images/") + emp_code_id, image.RawFormat);
                    image.Save(FolderDetails.Temp_images + emp_code_id, image.RawFormat);
                    log.Error("Android - Finally passprt_size_photo photo save  Sucessfull ....");
                }
            }

           // log.Error("Line Number : " + "insert into pay_joining_doc_kit (comp_code,emp_code,joining_form,form_11,form_2,adhar_card,bank_document,pan_card,passport_size_photo,curr_date) values ((select comp_code from pay_employee_master where emp_code='" + emp_code + "'),'" + emp_code + "','" + question_path_1 + "','" + question_path_2 + "','" + question_path_3 + "','" + question_path_4 + "','" + question_path_5 + "','" + question_path_6 + "','" + question_path_7 + "',now())");
            //d.operation("insert into pay_joining_doc_kit (comp_code,unit_code,client_code,emp_code,joining_form,form_11,form_2,adhar_card,bank_document,pan_card,passport_size_photo,curr_date) values ((select comp_code from pay_employee_master where emp_code='" + emp_code + "'),(select unit_code from pay_employee_master where emp_code='" + emp_code + "'),(select client_code from pay_employee_master where emp_code='" + emp_code + "'),'" + emp_code + "','" + question_path_1 + "','" + question_path_2 + "','" + question_path_3 + "','" + question_path_4 + "','" + question_path_5 + "','" + question_path_6 + "','" + question_path_7 + "',now())");

        }
        catch (Exception error_geolocation)
        {
            log.Error(error_geolocation.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_geolocation, true).GetFrame(0).GetFileLineNumber());

        }
        finally
        {
            d.conclose();
            log.Error("Android - Finally Employee Joining_documentList ....");
        }
    }

    // Tab Employee Attendances details 
     public DataTable GetTabEmployeeAttendancesDetails(string super_emp_code)
    {
        string query = "";
        DataTable userDetailsTable = new DataTable();

        userDetailsTable.Columns.Add(new DataColumn("emp_code", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("emp_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("grade_code", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("grade_desc", typeof(String)));
         
        try
        {
           
            log.Info("Android - Inside GetTabEmployeeAttendancesDetails..");
            //query = "select id,emp_name,image_name,comments from pay_document_verification where emp_code='"+userName+"' and android_flag='1'";
            query = "select  emp_code,emp_name,pay_employee_master.grade_code as 'grade_code',pay_employee_master.employee_type, pay_grade_master.grade_desc as 'grade_desc' from pay_employee_master  inner join pay_grade_master on pay_employee_master.comp_code=pay_grade_master.comp_code  and pay_employee_master.grade_code=pay_grade_master.grade_code where pay_employee_master.comp_code=(select comp_code from pay_employee_master where emp_code='" + super_emp_code + "') and pay_employee_master.client_code=(select client_code from pay_employee_master where emp_code='" + super_emp_code + "')  and pay_employee_master.unit_code=(select  unit_code from pay_employee_master where emp_code='" + super_emp_code + "') and  pay_employee_master.employee_type='Permanent' and (left_date ='' or left_date is null) and pay_employee_master.grade_code !='SAM'";
            log.Info("Android - Inside GetTabEmployeeAttendancesDetails.." + query);
            MySqlCommand command = new MySqlCommand(query, d1.con);
            d1.con.Open();
            MySqlDataReader reader1 = command.ExecuteReader();
            if (reader1.HasRows)
            {
                while (reader1.Read())
                {
                    userDetailsTable.Rows.Add(reader1["emp_code"].ToString(), reader1["emp_name"].ToString(), reader1["grade_code"].ToString(), reader1["grade_desc"].ToString());
                  
                }
            }

            reader1.Close();
            d1.con.Close();
        }
        catch (Exception error_leave_details)
        {
            log.Error(error_leave_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d1.con.Close();
            log.Error("Android - Finally GetTabEmployeeAttendancesDetails....");
        }
        log.Info("Android - GetTabEmployeeAttendancesDetails send " + userDetailsTable);

        return userDetailsTable;

    }

    // Tab Employee Attendances send details
     public void TABEmployeeattendances_send(string EmpCode, string EmpName, string EmpDesignation, string EmpDesignation_code, string SupervisorEmpCode,
         string EmpShift, string Emppunctuality, string Empuniforms, string Empcap, string Empshoes, string Empbelt, string Empidcard, 
         string Empshaving, string Emphairs, string Empnails, string Empbriefing, string Empremarks, string Emp_intimeimage,string Emp_location)
     {
         //Tab
         if (!Directory.Exists(FolderDetails.tab_attendance_images))
         {
             Directory.CreateDirectory(FolderDetails.tab_attendance_images);
         }

         string currentdate_check = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
         string tab_employeecheck = d.getsinglestring("select  * from pay_tab_employee_attendances_details where emp_code='" + EmpCode + "' and date(currdate)=date(str_to_date('" + currentdate_check + "','%d/%m/%Y'))");

         if (tab_employeecheck.Equals(""))
         {
             try
             {
                 log.Error("Android - Inside TABEmployeeattendances_send");
                 String verificationname = "Tab_Employee_Attendances_IntimeImage";
                 string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
                 string image_name = EmpCode + "_Intime_" + currentdate2 + ".png";

                 Base64ToImage(Emp_intimeimage, EmpCode, verificationname, image_name);


                 log.Info("Android - Inside TABEmployeeattendances_send.." + "insert into pay_tab_employee_attendances_details (`comp_code` ,`client_code` ,`unit_code` ,`supervisor_emp_name` ,`supervisor_emp_code` ,`emp_code` ,`emp_name` ,`grade_code` ,`grade_desc` ,`shifttime` ,`punctuality`,`uniforms` ,`cap` ,`shoes` ,`belt` ,`id_card` ,`shaving` ,`hairs` ,`nails` ,`briefing` ,`remarks` ,`intime_imgpath` ,`currdate` ,`location_add` ) values ((select comp_code from pay_employee_master where emp_code='" + EmpCode + "'),(select client_code from pay_employee_master where emp_code='" + EmpCode + "'),(select unit_code from pay_employee_master where emp_code='" + EmpCode + "'),(select emp_name from pay_employee_master where emp_code='" + SupervisorEmpCode + "'),'" + SupervisorEmpCode + "','" + EmpCode + "','" + EmpName + "','" + EmpDesignation_code + "','" + EmpDesignation + "','" + EmpShift + "','" + Emppunctuality + "','" + Empuniforms + "','" + Empcap + "','" + Empshoes + "','" + Empbelt + "','" + Empidcard + "','" + Empshaving + "','" + Emphairs + "','" + Empnails + "','" + Empbriefing + "','" + Empremarks + "','" + image_name + "',now(),'" + Emp_location + "')");
                 // string update = "UPDATE pay_images_master SET POLICE_VERIFICATION_DOC='" + emp_code_id + "' , MODIF_DATE=now() WHERE  comp_code = (select comp_code from pay_employee_master where emp_code='" + EMP_CODE + "')  AND EMP_CODE='" + EMP_CODE + "'";
                 String insert = "insert into pay_tab_employee_attendances_details (`comp_code` ,`client_code` ,`unit_code` ,`supervisor_emp_name` ,`supervisor_emp_code` ,`emp_code` ,`emp_name` ,`grade_code` ,`grade_desc` ,`shifttime` ,`punctuality`,`uniforms` ,`cap` ,`shoes` ,`belt` ,`id_card` ,`shaving` ,`hairs` ,`nails` ,`briefing` ,`remarks` ,`intime_imgpath` ,`currdate` ,`location_add` ) values ((select comp_code from pay_employee_master where emp_code='" + EmpCode + "'),(select client_code from pay_employee_master where emp_code='" + EmpCode + "'),(select unit_code from pay_employee_master where emp_code='" + EmpCode + "'),(select emp_name from pay_employee_master where emp_code='" + SupervisorEmpCode + "'),'" + SupervisorEmpCode + "','" + EmpCode + "','" + EmpName + "','" + EmpDesignation_code + "','" + EmpDesignation + "','" + EmpShift + "','" + Emppunctuality + "','" + Empuniforms + "','" + Empcap + "','" + Empshoes + "','" + Empbelt + "','" + Empidcard + "','" + Empshaving + "','" + Emphairs + "','" + Empnails + "','" + Empbriefing + "','" + Empremarks + "','" + image_name + "',now(),'" + Emp_location + "')";

                 MySqlCommand cmd_update = new MySqlCommand(insert, d.con);
                 d.conopen();
                 cmd_update.ExecuteNonQuery();
                 d.conclose();
                 log.Error("Android - query error");

            }
            catch (Exception error_leave_apply)
            {
                log.Error(error_leave_apply.Message);
                log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_apply, true).GetFrame(0).GetFileLineNumber());
            }
            finally
            {
                d.con.Close();
                log.Error("Android - Finally TABEmployeeattendances_send ....");
            }

        }
        else
        {
            log.Error("Android -  Already add employee that date ....");

         }

     }

    // tab employee out time attendaces marks
     public void TABEmployeeattendances_outtimeMark(string EmpCode, string EmpName, string Emp_outimage) 
     {
         int res1;
         //tab
         if (!Directory.Exists(FolderDetails.tab_attendance_images))
         {
             Directory.CreateDirectory(FolderDetails.tab_attendance_images);
         }

     string currentdate_check = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

        try
        {
            string tab_employeecheck = d.getsinglestring("select  * from pay_tab_employee_attendances_details where emp_code='" + EmpCode + "' and date(currdate)=date(str_to_date('" + currentdate_check + "','%d/%m/%Y'))");

         if (!tab_employeecheck.Equals(""))
         {
             log.Error("Android - Inside TABEmployeeattendances_outtimeMark");
             String verificationname = "Tab_Employee_Attendances_OuttimeImage";
             string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
             string image_name = EmpCode + "_Outtime_" + currentdate2 + ".png";

                Base64ToImage(Emp_outimage, EmpCode, verificationname, image_name);
                res1 = d.operation("update pay_tab_employee_attendances_details set outtime_imgpath='" + image_name + "' where emp_code='" + EmpCode + "' and date(currdate)=date(str_to_date('" + currentdate_check + "','%d/%m/%Y'))");
            }
        }
        catch (Exception e) { }
        finally
        {

        }
        log.Error("Android - Finally TABEmployeeattendances_outtimeMark ....");
    }

     // Employee Document Details List 
     public DataTable GetEmployeeDocumentList(string emp_code)
     {
         string query = "";
         String url = HttpContext.Current.Server.MapPath("~/EMP_Images/");
         DataTable userDetailsTable = new DataTable();

         userDetailsTable.Columns.Add(new DataColumn("original_photo", typeof(String)));
         userDetailsTable.Columns.Add(new DataColumn("original_adhar_card", typeof(String)));
         userDetailsTable.Columns.Add(new DataColumn("emp_signature", typeof(String)));
         userDetailsTable.Columns.Add(new DataColumn("original_address_proof", typeof(String)));
         userDetailsTable.Columns.Add(new DataColumn("bank_passbook", typeof(String)));
         userDetailsTable.Columns.Add(new DataColumn("emp_adhar_pan", typeof(String)));

         try
         {

             log.Info("Android - Inside GetEmployeeDocumentList..");
             //query = "select id,emp_name,image_name,comments from pay_document_verification where emp_code='"+userName+"' and android_flag='1'";
            // query = "select  concat('" + url + "',original_photo) as 'original_photo',concat('" + url + "',original_adhar_card) as 'original_adhar_card' ,concat('" + url + "',emp_signature) as 'emp_signature',concat('" + url + "',original_address_proof) as 'original_address_proof',concat('" + url + "',bank_passbook) as 'bank_passbook',concat('" + url + "',emp_adhar_pan) as 'emp_adhar_pan' from pay_images_master where emp_code='" + emp_code + "'";
             query = "select  original_photo as 'original_photo',original_adhar_card as 'original_adhar_card' ,emp_signature as 'emp_signature',original_address_proof as 'original_address_proof',bank_passbook as 'bank_passbook',emp_adhar_pan as 'emp_adhar_pan' from pay_images_master where emp_code='" + emp_code + "'";
            
             log.Info("Android - Inside GetEmployeeDocumentList.." + query);
             MySqlCommand command = new MySqlCommand(query, d1.con);
             d1.con.Open();
             MySqlDataReader reader1 = command.ExecuteReader();
             if (reader1.HasRows)
             {
                 while (reader1.Read())
                 {
                     userDetailsTable.Rows.Add(reader1["original_photo"].ToString(), reader1["original_adhar_card"].ToString(), reader1["emp_signature"].ToString(), reader1["original_address_proof"].ToString(), reader1["bank_passbook"].ToString(), reader1["emp_adhar_pan"].ToString());

                 }
             }

             reader1.Close();
             d1.con.Close();
         }
         catch (Exception error_leave_details)
         {
             log.Error(error_leave_details.Message);
             log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
         }
         finally
         {
             d1.con.Close();
             log.Error("Android - Finally GetEmployeeDocumentList....");
         }
         log.Info("Android - GetEmployeeDocumentList send " + userDetailsTable);

         return userDetailsTable;

     }


     // service quality rating  data insert
     public void service_quality_rating_data(string client_code, string unit_code, string emp_code, string quesservice_1_ans, string quesservice_2_ans, string quesservice_3_ans, string quesservice_4_ans, string quesservice_5_ans, string quesservice_6_ans, string quesservice_7_ans, string quesservice_8_ans, string quesservice_9_ans, string quesservice_10_ans, string remarks)
     {
          log.Error("Android - Inside Service quality rating");
         try
         {

             log.Error("Line Number : " + "insert into pay_service_rating (comp_code,client_code,unit_code,emp_code,answer1,answer2,answer3,answer4,answer5,answer6,answer7,answer8,answer9,answer10,remark,state_name,unit_name,cur_date,emp_name) values ((select comp_code from pay_client_master where client_code='" + client_code + "'),'" + client_code + "','" + unit_code + "','" + emp_code + "','" + quesservice_1_ans + "','" + quesservice_2_ans + "','" + quesservice_3_ans + "','" + quesservice_4_ans + "','" + quesservice_5_ans + "','" + quesservice_6_ans + "','" + quesservice_7_ans + "','" + quesservice_8_ans + "','" + quesservice_9_ans + "','" + quesservice_10_ans + "','" + remarks + "',(select state_name from pay_unit_master where client_code='" + client_code + "' and unit_code='" + unit_code + "'),(select CONCAT((SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as 'unit_name' from pay_unit_master where client_code='" + client_code + "' and unit_code='" + unit_code + "'),now(),(select emp_name from pay_employee_master where emp_code='" + emp_code + "'))");
             d.operation("insert into pay_service_rating (comp_code,client_code,unit_code,emp_code,answer1,answer2,answer3,answer4,answer5,answer6,answer7,answer8,answer9,answer10,remark,state_name,unit_name,cur_date,emp_name) values ((select comp_code from pay_client_master where client_code='" + client_code + "'),'" + client_code + "','" + unit_code + "','" + emp_code + "','" + quesservice_1_ans + "','" + quesservice_2_ans + "','" + quesservice_3_ans + "','" + quesservice_4_ans + "','" + quesservice_5_ans + "','" + quesservice_6_ans + "','" + quesservice_7_ans + "','" + quesservice_8_ans + "','" + quesservice_9_ans + "','" + quesservice_10_ans + "','" + remarks + "',(select state_name from pay_unit_master where client_code='" + client_code + "' and unit_code='" + unit_code + "'),(select CONCAT((SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as 'unit_name' from pay_unit_master where client_code='" + client_code + "' and unit_code='" + unit_code + "'),now(),(select emp_name from pay_employee_master where emp_code='" + emp_code + "'))");

         }
         catch (Exception error_geolocation)
         {
             log.Error(error_geolocation.Message);
             log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_geolocation, true).GetFrame(0).GetFileLineNumber());

         }
         finally
         {
             log.Error("Android - Finally service quality rating data ....");
         }
     }

    // Android throw forget password
    public DataTable ForgetPassword(string emp_code, string birth_day, string adhar_card)
    {

        string query = "";
        string newpassowrd = "";
        string newPasswordsha256 = "";
        DataTable userDetailsTable = new DataTable();
        DataTable userDetailsTableabc = new DataTable();
        userDetailsTable.Columns.Add(new DataColumn("emp_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("new_password", typeof(String)));
        userDetailsTableabc.Columns.Add(new DataColumn("new_password", typeof(String)));
       

        try
        {

            log.Info("Android - Inside ForgetPassword..");
            query = "select emp_name,date_format(birth_date,'%d/%m/%Y') as 'birth_date',left_date from pay_employee_master where emp_code='" + emp_code + "' and birth_date='" + birth_day + "' and P_TAX_NUMBER='" + adhar_card + "'";

            log.Info("Android - Inside ForgetPassword.." + query);
            MySqlCommand command2 = new MySqlCommand(query, d.con);
            d.con.Open();
            MySqlDataReader reader2 = command2.ExecuteReader();
            if (reader2.HasRows)
            {
                while (reader2.Read())
                {
                    if (reader2["left_date"].ToString().Equals(""))
                    {
                        
                        newpassowrd = reader2["emp_name"].ToString().Substring(0,4).ToUpper() + reader2["birth_date"].ToString().Substring(6,4);
                        newPasswordsha256 = GetSha256FromString(newpassowrd);
                        log.Error("Line Number : update pay_user_master set user_password='" + newPasswordsha256 + "',flag='A',password_changed_date= date(now()) where Login_id='" + emp_code + "'");
                        int result = d1.operation("update pay_user_master set user_password='" + newPasswordsha256 + "',flag='A',password_changed_date= date(now()) where Login_id='" + emp_code + "'");
                        userDetailsTable.Rows.Add(reader2["emp_name"].ToString(), newpassowrd.ToString());

                        log.Error("Line Number : " + userDetailsTable);
                        
                    }
                    else
                    {

                    }
                }

                log.Error("Line Number : " + userDetailsTable);
            }

            reader2.Close();
            d.con.Close();
        }
        catch (Exception error_leave_details)
        {
            log.Error(error_leave_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d1.con.Close();
            log.Error("Android - Finally ForgetPassword....");
        }
        log.Info("Android - ForgetPassword send " + userDetailsTable);

        return userDetailsTable;

    }


    //Employee send pay_fire_extinguisher_photo  image send 
    public void Employee_fire_extinguisher_image_send(string type_extinguisher,string Upload_Image_base64, string EMP_CODE)
    {

        
        if (!Directory.Exists(FolderDetails.fire_extinguisher_image))
        {
            Directory.CreateDirectory(FolderDetails.fire_extinguisher_image);
        }

        try
        {
            log.Error("Android - Inside Employee Fire Extinguisher image send");
            String verificationname = "Fire_Extinguisher_image";
            String currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
            String working_image_name = EMP_CODE + "_Fire_Extinguisher_" + currentdate2 + ".png";

            // string  query1 = "insert into pay_android_working_image (comp_code,unit_code,emp_code,image_name,current_date) values ((select comp_code from pay_employee_master where emp_code='" + EMP_CODE + "'),(select UNIT_CODE from pay_employee_master where emp_code='" + EMP_CODE + "'),'" + EMP_CODE + "','" + working_image_name + "',now())";
            d.operation("insert into pay_fire_extinguisher_photo (comp_code,client_code,unit_code,emp_code,emp_name,unit_name,state_name,image_path,type_name,curr_date) select  pay_employee_master.comp_code,pay_unit_master.client_code,pay_employee_master.unit_code,emp_code,emp_name,pay_unit_master.unit_name,pay_unit_master.state_name,'" + working_image_name + "','" + type_extinguisher + "',date(now()) from pay_employee_master inner join pay_unit_master on pay_employee_master.comp_code=pay_unit_master.comp_code and  pay_employee_master.client_code=pay_unit_master.client_code and pay_employee_master.unit_code=pay_unit_master.unit_code where pay_employee_master.emp_code='" + EMP_CODE + "'");
            Base64ToImage(Upload_Image_base64, EMP_CODE, verificationname, currentdate2);

        }
        catch (Exception error_leave_apply)
        {
            log.Error(error_leave_apply.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_apply, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally Employee Employee Fire Extinguisher upload ....");
        }

    }

    // GetFireExtinguisherNotification notification 
    
    public DataTable GetFireExtinguisherNotification(string EMP_CODE)
    {
        DataTable userDetailsTable = new DataTable();

        userDetailsTable.Columns.Add(new DataColumn("emp_code", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("client_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("unit_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("type_name", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("curr_date", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("reject_reason", typeof(String)));
        
        //userDetailsTable.Columns.Add(new DataColumn("no_of_days", typeof(String)));
        //userDetailsTable.Columns.Add(new DataColumn("leave_reason", typeof(String)));
        //userDetailsTable.Columns.Add(new DataColumn("leave_status", typeof(String)));
        //userDetailsTable.Columns.Add(new DataColumn("status_comment", typeof(String)));


        try
        {


            string query = "";
            log.Error("Android - Inside GetFireExtinguisherNotification Notification....");

            query = "SELECT pay_fire_extinguisher_photo.id as 'ID', `emp_code`, `client_name`, CONCAT((SELECT DISTINCT (`STATE_CODE`) FROM `pay_state_master` WHERE `STATE_NAME` = `pay_unit_master`.`STATE_NAME`), '_', `UNIT_CITY`, '_', `UNIT_ADD1`, '_', pay_unit_master.`UNIT_NAME`) as 'unit_name', type_name,date_format(curr_date,'%d/%m/%Y') as 'curr_date',reject_reason FROM `pay_fire_extinguisher_photo` INNER JOIN `pay_client_master` ON `pay_fire_extinguisher_photo`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher_photo`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher_photo`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher_photo`.`client_code` = `pay_unit_master`.`client_code` AND `pay_fire_extinguisher_photo`.`unit_code` = `pay_unit_master`.`unit_code` WHERE `emp_code` = '" + EMP_CODE + "' AND `approve_fire` IN (1, 2)";
            
            log.Error("Android - Inside GetFireExtinguisherNotification Notification...." + query);
            MySqlCommand command = new MySqlCommand(query, d.con);
            d.con.Open();
            MySqlDataReader reader = command.ExecuteReader();

            //if (reader.HasRows)
            //{
            while (reader.Read())
            {
                //userDetailsTable.Rows.Add(reader["firstName"], reader["lastName"]);

                userDetailsTable.Rows.Add(reader["emp_code"].ToString(), reader["client_name"].ToString(), reader["unit_name"].ToString()
                    , reader["type_name"].ToString(), reader["curr_date"].ToString(), reader["reject_reason"].ToString());

                d.operation("Update pay_fire_extinguisher_photo set approve_fire='4' where id = '" + reader["ID"].ToString() + "'");
                
            }
            //}

            reader.Close();
            d.con.Close();
        }
        catch (Exception error_attendance)
        {
            log.Error(error_attendance.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_attendance, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally GetFireExtinguisherNotification Notification...." + userDetailsTable);
        }
        return userDetailsTable;
    }


    // Andorid Calandar view display Employee Attendances details
    public DataTable Getemployeemonthattendances(string emp_code,string month,string year)
    {
        string query = "";
        DataTable userDetailsTable = new DataTable();

        userDetailsTable.Columns.Add(new DataColumn("Date_Time", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("attendances", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("days", typeof(String)));
        

        try
        {

            int res1;
            log.Info("Android - Inside Getemployeemonthattendances..");

            // BJH Client employee add attendances default "P" grade is SO,JSO
            if (emp_code.Substring(0, 4).ToString() == "7777")
            {
                query = "SELECT date_format(Date_Time,'%d/%m/%Y') as 'Date_Time', CASE  WHEN DAYOFWEEK(STR_TO_DATE(`Date_Time`, '%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(`CAMERA_outtime`, `CAMERA_intime`) > TIME_FORMAT('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(`CAMERA_outtime`, `CAMERA_intime`) > TIME_FORMAT('4:00', '%H:%i') THEN 'P'  ELSE 'A' END AS 'attendances',date_format(`Date_Time`, '%d') as 'days' FROM `pay_android_attendance_logs` WHERE `emp_code` = '" + emp_code + "' and  date_time between str_to_date('01/" + month + "/" + year + "','%d/%m/%Y') and str_to_date('31/" + month + "/" + year + " 23:59:59','%d/%m/%Y %H:%i:%s') ";
            }
            else
            {
                query = "SELECT date_format(Date_Time,'%d/%m/%Y') as 'Date_Time', CASE  WHEN DAYOFWEEK(STR_TO_DATE(`Date_Time`, '%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(`CAMERA_outtime`, `CAMERA_intime`) > TIME_FORMAT('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(`CAMERA_outtime`, `CAMERA_intime`) > TIME_FORMAT('4:00', '%H:%i') THEN 'HD' when Camera_intime is NOT null AND Camera_outtime IS  null  then 'P' ELSE 'A' END AS 'attendances',date_format(`Date_Time`, '%d') as 'days' FROM `pay_android_attendance_logs` WHERE `emp_code` = '" + emp_code + "' and  date_time between str_to_date('01/" + month + "/" + year + "','%d/%m/%Y') and str_to_date('31/" + month + "/" + year + " 23:59:59','%d/%m/%Y %H:%i:%s') ";
            }
            //query = "SELECT date_format(Date_Time,'%d/%m/%Y') as 'Date_Time', CASE  WHEN DAYOFWEEK(STR_TO_DATE(`Date_Time`, '%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(`CAMERA_outtime`, `CAMERA_intime`) > TIME_FORMAT('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(`CAMERA_outtime`, `CAMERA_intime`) > TIME_FORMAT('4:00', '%H:%i') THEN 'HD' ELSE 'A' END AS 'attendances',date_format(`Date_Time`, '%d') as 'days' FROM `pay_android_attendance_logs` WHERE `emp_code` = '" + emp_code + "' and  date_time between str_to_date('01/" + month + "/" + year + "','%d/%m/%Y') and str_to_date('31/" + month + "/" + year + " 23:59:59','%d/%m/%Y %H:%i:%s') ";
            log.Info("Android - Inside Getemployeemonthattendances.." + query);
            MySqlCommand command = new MySqlCommand(query, d1.con);
            d1.con.Open();
            MySqlDataReader reader1 = command.ExecuteReader();
            if (reader1.HasRows)
            {
                while (reader1.Read())
                {
                    userDetailsTable.Rows.Add(reader1["Date_Time"].ToString(), reader1["attendances"].ToString(), reader1["days"].ToString());
                }
            }

            reader1.Close();
            d1.con.Close();
        }
        catch (Exception error_leave_details)
        {
            log.Error(error_leave_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d1.con.Close();
            log.Error("Android - Finally Getemployeemonthattendances....");
        }
        log.Info("Android - Getemployeemonthattendances send " + userDetailsTable);

        return userDetailsTable;
    }



    //----- Get Employee Joining Letter Pdf---------
    public bool GetEmployeeJoinLetterDownload(string EMP_CODE)
    {
        
        bool auth = false;
        DAL d = new DAL();

        if (!Directory.Exists(FolderDetails.Logs))
        {
            Directory.CreateDirectory(FolderDetails.Logs);
        }
        try
        {
          
            ReportDocument crystalReport = new ReportDocument();
            string query = "";
            string leftfooterpath = null;
            string stamppath = null;
            log.Error("Android - Inside GetEmployeeJoinLetterDownload....");
           
            string path1 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\");
            string ot_applicable = d.getsinglestring("SELECT comp_code from pay_company_master where comp_code = (select comp_code from pay_employee_master where emp_code='" + EMP_CODE + "')");
            
            string ClientCode = d.getsinglestring("SELECT client_code from pay_employee_master where emp_code = '" + EMP_CODE + "'");

            if (ot_applicable.Equals("C02"))
            {
                crystalReport.Load(HttpContext.Current.Server.MapPath("~/joining_letter.rpt"));
                leftfooterpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_footer1.png");
                stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_stamp.png");
                string companyimagepath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\") + d.getsinglestring("SELECT comp_logo from pay_company_master where comp_code = '" + ot_applicable + "'");
                crystalReport.DataDefinition.FormulaFields["company_image_path"].Text = @"'" + companyimagepath + "'";
               
            }
            else
            {
                if (ClientCode.Equals("BAGIC_OC"))
                {
                    crystalReport.Load(HttpContext.Current.Server.MapPath("~/joining_letter_oc1.rpt"));
                    leftfooterpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer1.png");
                    stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_stamp.jpg");
                    string companyimagepath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\") + d.getsinglestring("SELECT comp_logo from pay_company_master where comp_code = '" + ot_applicable + "'");
                    crystalReport.DataDefinition.FormulaFields["company_image_path"].Text = @"'" + companyimagepath + "'";
               
                }
                else if (ClientCode.Equals("BJH"))
                {
                 //crystalReport.Load(HttpContext.Current.Server.MapPath("~/AppoimentLetter.rpt"));
                    string empDesignation = d.getsinglestring("select  Lower(grade_code) from pay_employee_master where emp_code='" + EMP_CODE + "'");
                    crystalReport.Load(HttpContext.Current.Server.MapPath("~/AppoimentLetter_new_" + empDesignation + ".rpt"));
                }
                else
                {
                    crystalReport.Load(HttpContext.Current.Server.MapPath("~/joining_letter1.rpt"));
                    leftfooterpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer1.png");
                    stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_stamp.jpg");
                    string companyimagepath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\") + d.getsinglestring("SELECT comp_logo from pay_company_master where comp_code = '" + ot_applicable + "'");
                    crystalReport.DataDefinition.FormulaFields["company_image_path"].Text = @"'" + companyimagepath + "'";
                }
            }
           // string companyimagepath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\") + d.getsinglestring("SELECT comp_logo from pay_company_master where comp_code = '" + ot_applicable + "'");
           // crystalReport.DataDefinition.FormulaFields["company_image_path"].Text = @"'" + companyimagepath + "'";
           // crystalReport.Load(HttpContext.Current.Server.MapPath("~/Salary_Slip.rpt"));

            //query = "SELECT concat('THIS IS TO BE INFORM YOU THAT WE ARE ',pay_company_master.company_name,', @@@@@@@@EMPLOYEE NAME - ',pay_employee_master.emp_name,'  @@@@@@@@EMPLOYEE ID - ',pay_employee_master.id_as_per_dob,' @@@@@@@@DESIGNATION - ',pay_grade_master.grade_desc,' @@@@@@@@DEPLOYED CLIENT & ADDRESS - ',pay_client_master.client_name,' ',pay_unit_master.unit_add2,'. @@@@@@@@JOINING DATE -  ',upper(DATE_FORMAT(pay_employee_master.joining_date, '%D %b %Y'))) as 'rightfooterpath', pay_employee_master.emp_name,pay_grade_master.grade_desc, pay_client_master.client_name, pay_unit_master.unit_name, pay_unit_master.unit_add2, pay_employee_master.id_as_per_dob AS 'ihmscode', DATE_FORMAT(pay_employee_master.joining_date, '%d-%m-%Y') AS 'joining_date', upper(pay_company_master.company_name) as company_name, upper(pay_company_master.address1) as address1, pay_company_master.city, pay_company_master.state, pay_company_master.company_contact_no, pay_company_master . address1  as  address ,'" + leftfooterpath + "' as 'leftfooterpath' ,'" + stamppath + "' as 'stappath',CONCAT(UPPER( pay_company_master . company_name ), ',',  pay_company_master . address1 , ',',  pay_company_master . city , ',',  pay_company_master . state ) AS 'emp_name' FROM pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_company_master ON pay_employee_master.comp_code = pay_company_master.comp_code INNER JOIN pay_grade_master ON pay_employee_master.comp_code = pay_grade_master.comp_code AND pay_employee_master.grade_code = pay_grade_master.grade_code where pay_employee_master.emp_code='"+EMP_CODE+"'  and pay_employee_master.employee_type IN ('Permanent') and joining_letter_email =0 and left_date is null and pay_employee_master.legal_flag=2";
            
           // query = "SELECT pay_pro_master.comp_code, COMPANY_NAME, COMP_ADDRESS1 as 'ADDRESS1', COMP_ADDRESS2 As 'ADDRESS2', COMP_CITY AS  'CITY', COMP_STATE as 'STATE', state_name as 'UnitState', unit_city as 'Unit_City', client as 'Client', grade, unit_code as 'Unitcode', ihms as 'ihms_code', Emp_Name, Emp_Code, Emp_Father, Emp_City, Joining_Date, if(PAN_No is null or PAN_No='','IN PROCESS',PAN_No) AS 'UAN_No', if(PF_No is null or PF_No='','IN PROCESS',PF_No) AS PF_No,date_format(salary_date,'%d/%m/%Y') as  'PAN_No', if(ESI_No is null or ESI_No='','IN PROCESS',ESI_No) AS ESI_No, PerDayRate, Basic, Vda, emp_basic_vda AS 'basic_vda', hra_amount_salary AS 'hra', sal_bonus_gross AS 'Bonus_taxable', sal_bonus_after_gross 'bonus', leave_sal_gross 'leave_taxable', leave_sal_after_gross AS 'leaveDays', washing_salary AS 'washing', travelling_salary AS 'travelling', education_salary AS 'education', allowances_salary AS 'special_allo', cca_salary AS 'cca', other_allow AS 'other_allo', gratuity_gross AS 'Gratuity_taxable', gratuity_after_gross AS 'Gratuity', sal_pf AS 'PF', sal_esic AS 'ESIC', sal_ot AS 'ot_amount_salary', lwf_salary AS 'lwf', sal_uniform_rate AS 'Uniform', PT_AMOUNT AS 'pt', fine, advance_payment_mode AS 'advance', Total_Days_Present, Payment, Bank_holder_name, BANK_EMP_AC_CODE, PF_IFSC_CODE, PF_BANK_NAME, BANK_BRANCH, month_days as 'Working_Days', Bonus_Policy, ot_rate , esic_ot_applicable AS 'ESIC_OT', ot_hours, common_allow AS 'EMP_specialallow',if(arrears_payment= 0, (IFNULL((SELECT  ROUND(SUM(pay_pro_master_arrears.Payment), 2) FROM pay_pro_master_arrears WHERE pay_pro_master_arrears.comp_code = pay_pro_master.comp_code AND pay_pro_master_arrears.client_code = pay_pro_master.client_code AND pay_pro_master_arrears.unit_code = pay_pro_master.unit_code AND pay_pro_master_arrears.emp_code = pay_pro_master.emp_code and salary_slip = 0  and pay_pro_master_arrears.payment_status = 1 GROUP BY pay_pro_master.EMP_CODE), 0)),arrears_payment) AS 'ot_policy_salary' FROM `pay_pro_master` WHERE `pay_pro_master`.`month` = '" + thisMonth + "' AND `pay_pro_master`.`year` = '" + thisYear + "' and `pay_pro_master`.`emp_code`='" + EMP_CODE + "' AND `pay_pro_master`.`comp_code` = '" + dr_hol.GetValue(2).ToString() + "'  AND payment_status= '1' and employee_type IN ('Temporary', 'Permanent') ";

           // query = "SELECT concat('THIS IS TO BE INFORM YOU THAT WE ARE ',pay_company_master.company_name,', @@@@@@@@EMPLOYEE NAME - ',pay_employee_master.emp_name,'  @@@@@@@@EMPLOYEE ID - ',pay_employee_master.id_as_per_dob,' @@@@@@@@DESIGNATION - ',pay_grade_master.grade_desc,' @@@@@@@@DEPLOYED CLIENT & ADDRESS - ',pay_client_master.client_name,' ',pay_unit_master.unit_add2,'. @@@@@@@@JOINING DATE -  ',upper(DATE_FORMAT(pay_employee_master.joining_date, '%D %b %Y'))) as 'rightfooterpath', pay_employee_master.emp_name,pay_grade_master.grade_desc, pay_client_master.client_name, pay_unit_master.unit_name, pay_unit_master.unit_add2, pay_employee_master.id_as_per_dob AS 'ihmscode', DATE_FORMAT(pay_employee_master.joining_date, '%d-%m-%Y') AS 'joining_date', upper(pay_company_master.company_name) as company_name, upper(pay_company_master.address1) as address1, pay_company_master.city, pay_company_master.state, pay_company_master.company_contact_no, pay_company_master . address1  as  address ,'" + leftfooterpath + "' as 'leftfooterpath' ,'" + stamppath + "' as 'stappath',CONCAT(UPPER( pay_company_master . company_name ), ',',  pay_company_master . address1 , ',',  pay_company_master . city , ',',  pay_company_master . state ) AS 'emp_name' FROM pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_company_master ON pay_employee_master.comp_code = pay_company_master.comp_code INNER JOIN pay_grade_master ON pay_employee_master.comp_code = pay_grade_master.comp_code AND pay_employee_master.grade_code = pay_grade_master.grade_code where pay_employee_master.emp_code='" + EMP_CODE + "'  and pay_employee_master.employee_type IN ('Permanent') and joining_letter_email =0 and left_date is null and pay_employee_master.legal_flag=2";
            if (ClientCode.Equals("BJH"))
            {
                query = "SELECT emp_code as id, EMP_NAME, DATE_FORMAT(JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', grade_code AS 'GRADE_CODE', emp_current_state AS 'STATE', city AS 'CITY', ctc_per_month AS 'salary_per_month', pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_CONTACT_NO, pay_company_master.COMPANY_WEBSITE, emp_current_city AS 'ADDRESS1' FROM pay_employee_master INNER JOIN pay_company_master ON pay_employee_master.comp_code = pay_company_master.comp_code where emp_code='" + EMP_CODE + "'";
                //query = "SELECT pay_rm_emp_details.level as comp_code, UPPER(EMP_NAME) AS 'emp_name', DATE_FORMAT(pay_rm_emp_details.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', present_ADDRESS AS 'address', pay_rm_emp_details.Designation AS 'grade_code', pay_rm_emp_details.salary_amount AS 'SALARY_PER_MONTH', pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE, pay_rm_emp_details.CITY, pay_rm_emp_details.state_name AS 'STATE', pay_rm_emp_details.mob_no1 AS 'COMPANY_CONTACT_NO', DATE_FORMAT(NOW(), '%d/%m/%Y') AS 'System_Date', pay_billing_master.basic_salary, pay_billing_master.vda_salary, pay_billing_master.other_allow, pay_billing_master.cca_salary, (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) AS 'sal_bonus', (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) AS 'sal_hra', ((pay_billing_master.sal_pf * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100))) / 100) AS 'sal_pf', ((pay_billing_master.sal_esic * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100))) / 100) AS 'sal_esic', (SELECT employee_contribution FROM pay_master_lwf WHERE pay_master_lwf.STATE_NAME =pay_billing_master.billing_state) AS 'lwf', IFNULL((SELECT MIN(SLAB_AMOUNT) FROM pay_pt_slab_master WHERE STATE_NAME = pay_billing_master.billing_state AND pay_billing_master.basic_salary + pay_billing_master.vda_salary + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + pay_billing_master.other_allow + pay_billing_master.cca_salary BETWEEN FROM_AMOUNT AND TO_AMOUNT AND (STR_TO_DATE('01/01/2018', '%d/%m/%Y') BETWEEN STR_TO_DATE(CONCAT('01/01/2018'), '%d/%m/%Y') AND STR_TO_DATE(CONCAT('01/01/2019'), '%d/%m/%Y'))), 0) AS 'PT' FROM pay_rm_emp_details INNER JOIN pay_company_master ON pay_rm_emp_details.comp_code = pay_company_master.comp_code INNER JOIN pay_billing_master ON pay_rm_emp_details.unit_code = pay_billing_master.billing_unit_code AND pay_rm_emp_details.comp_code = pay_billing_master.comp_code AND pay_rm_emp_details.Designation = pay_billing_master.Designation WHERE pay_rm_emp_details.id=" + id;

            }
            else
            {
                query = "SELECT concat('THIS IS TO BE INFORM YOU THAT WE ARE ',pay_company_master.company_name,', @@@@@@@@EMPLOYEE NAME - ',pay_employee_master.emp_name,'  @@@@@@@@EMPLOYEE ID - ',pay_employee_master.id_as_per_dob,' @@@@@@@@DESIGNATION - ',pay_grade_master.grade_desc,' @@@@@@@@DEPLOYED CLIENT & ADDRESS - ',pay_client_master.client_name,' ',pay_unit_master.unit_add2,'. @@@@@@@@JOINING DATE -  ',upper(DATE_FORMAT(pay_employee_master.joining_date, '%D %b %Y'))) as 'rightfooterpath', pay_employee_master.emp_name,pay_grade_master.grade_desc, pay_client_master.client_name, pay_unit_master.unit_name, pay_unit_master.unit_add2, pay_employee_master.id_as_per_dob AS 'ihmscode', DATE_FORMAT(pay_employee_master.joining_date, '%d-%m-%Y') AS 'joining_date', upper(pay_company_master.company_name) as company_name, upper(pay_company_master.address1) as address1, pay_company_master.city, pay_company_master.state, pay_company_master.company_contact_no, pay_company_master . address1  as  address ,'" + leftfooterpath + "' as 'leftfooterpath' ,'" + stamppath + "' as 'stappath',CONCAT(UPPER( pay_company_master . company_name ), ',',  pay_company_master . address1 , ',',  pay_company_master . city , ',',  pay_company_master . state ) AS 'emp_name' FROM pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_company_master ON pay_employee_master.comp_code = pay_company_master.comp_code INNER JOIN pay_grade_master ON pay_employee_master.comp_code = pay_grade_master.comp_code AND pay_employee_master.grade_code = pay_grade_master.grade_code where pay_employee_master.emp_code='" + EMP_CODE + "'  and pay_employee_master.employee_type IN ('Permanent') and joining_letter_email =0 and left_date is null and pay_employee_master.legal_flag=2";
            }

            log.Error("GetEmployeeJoinLetterDownload query ...." + query);
            DataTable dt = new DataTable();
            MySqlCommand cmd = new MySqlCommand(query);
            MySqlDataReader sda = null;
            cmd.Connection = d.con;
            d.con.Open();
            sda = cmd.ExecuteReader();
            dt.Load(sda);
            d.con.Close();
            crystalReport.Refresh();
            crystalReport.SetDataSource(dt);
            ExportOptions CrExportOptions;
            DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
            PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
            string path = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\");

            path = path.Replace("\\", "\\\\");

           // crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Appointment_Letter_" + emp_name + ".pdf");
            // folder location change
           // string path = FolderDetails.Logs;

            CrDiskFileDestinationOptions.DiskFileName = path + "Joining_Letter_" + EMP_CODE + ".pdf";
            CrExportOptions = crystalReport.ExportOptions;
            {
                CrExportOptions.ExportDestinationType = ExportDestinationType.DiskFile;
                CrExportOptions.ExportFormatType = ExportFormatType.PortableDocFormat;
                CrExportOptions.DestinationOptions = CrDiskFileDestinationOptions;
                CrExportOptions.FormatOptions = CrFormatTypeOptions;
            }
            crystalReport.Export();
            CrDiskFileDestinationOptions = null;
            CrExportOptions = null;
            CrFormatTypeOptions = null;
            crystalReport.Dispose();

            auth = true;
            log.Error("Android - Inside GetEmployeeJoinLetterDownload....second call" + auth);
            //return auth;

        }
        catch (Exception ex)
        {
            log.Error(ex.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(ex, true).GetFrame(0).GetFileLineNumber());

            auth = false;
            log.Error("Android - Inside GetEmployeeJoinLetterDownload....Three call" + auth);
            //return false;
        }
        finally
        {
            d.con.Close();
            log.Error("Android - finally GetEmployeeJoinLetterDownload....");
        }
        return auth;

    }


    // ---------- Insert RM Employee Details----------
    public void RM_Employee_Details_Submit(string rmEmpCode, string Designation, string Levels, string emp_Name, string emp_Mobileno,
        string emp_Emailid, string rmEmployeeId)
    {
        // rm_employee_details be = new rm_employee_details();
        string zoneid, zoneempName, zoneName, rmemployeecode, rmemployeename, rmunitcode, rmunitname, rmstatename, clustercode, sojsoemployeecode, sojsoemployeename = "";
        try
        {
            log.Error("Android - Inside RM_Employee_Details_Submit....");
            // string rm_employee_comp_code = d.getsinglestring("");
            string rm_employee_comp_code = "C01";
            //string empCode = rm_email_format.Id_As_Per_DOB(rm_employee_comp_code);
            string id = "";

           //log.Error("Android -  RM_Employee_Details_Submit....insert into pay_rm_emp_details(comp_code,client_code,emp_name,mob_no2,email_id,designation,level,rm_code,unit_code,send_link_by,state_name,last_updated,rm_name) select comp_code,client_code,'" + emp_Name + "','" + emp_Mobileno + "','" + emp_Emailid + "',case '" + Designation + "' when 'Sales Officer' then 'SO' when 'Junior Sales Officer' then 'JSO' when 'Health Associate' then 'HA' else '' end as 'designation',case '" + Levels + "' when 'L1-1000' then 'L1' when 'L2-2000' then 'L2' when 'L3-3000' then 'L3' when 'L4-4000' then 'L4' else '' end as 'levels','" + rmEmpCode + "',unit_code,'RM',state,now(),rm_name from pay_rm_details where emp_code='" + rmEmpCode + "';select max(id) from pay_rm_emp_details");
           if (rmEmpCode.Substring(0,2).ToString() == "RM")
           {
              // d.operation("insert into pay_rm_emp_details(comp_code,emp_code,client_code,emp_name,mob_no2,email_id,designation,level,rm_code,unit_code,send_link_by,state_name,last_updated) select comp_code,'" + empCode + "',client_code,'" + emp_Name + "','" + emp_Mobileno + "','" + emp_Emailid + "',case '" + Designation + "' when 'Sales Officer' then 'SO' when 'Junior Sales Officer' then 'JCO' when 'Health Associate' then 'HA' else '' end as 'designation',case '" + Levels + "' when 'L1-1000' then 'L1' when 'L2-2000' then 'L2' when 'L3-3000' then 'L3' when 'L4-4000' then 'L4' else '' end as 'levels','" + rmEmpCode + "',unit_code,'RM',state,now() from pay_rm_details where emp_code='" + rmEmpCode + "'");

               DataSet dataSetZoneDetails = d.getData("select pay_rm_details.unit_code,unit_name,state,emp_code,rm_name,cluster_code,client_zone from pay_rm_details inner join pay_user_master on pay_rm_details.emp_code=pay_user_master.login_id where emp_code='" + rmEmpCode + "'");
               rmemployeecode = dataSetZoneDetails.Tables[0].Rows[0]["emp_code"].ToString();
               rmemployeename = dataSetZoneDetails.Tables[0].Rows[0]["rm_name"].ToString();
               rmunitcode = dataSetZoneDetails.Tables[0].Rows[0]["unit_code"].ToString();
               rmunitname = dataSetZoneDetails.Tables[0].Rows[0]["unit_name"].ToString();
               rmstatename = dataSetZoneDetails.Tables[0].Rows[0]["state"].ToString();
               clustercode = dataSetZoneDetails.Tables[0].Rows[0]["cluster_code"].ToString();
               zoneName = dataSetZoneDetails.Tables[0].Rows[0]["client_zone"].ToString();
               log.Error("Android -  RM_Employee_Details_Submit RM Call:- insert into pay_rm_emp_details(comp_code,client_code,emp_name,mob_no2,email_id,designation,level,rm_code,rm_name,unit_code,send_link_by,state_name,last_updated,zonal_code,cluster_code,rm_emp_code,rm_emp_name,rm_unit_code,rm_unit_name) select comp_code,client_code,'" + emp_Name + "','" + emp_Mobileno + "','" + emp_Emailid + "',case '" + Designation + "' when 'Sales Officer' then 'SO' when 'Junior Sales Officer' then 'JSO' when 'Health Associate' then 'HA' else ''  end as 'designation', '" + Levels + "' ,'" + rmemployeecode + "','" + rmemployeename + "','" + rmunitcode + "','RM','" + rmstatename + "',now(),'" + zoneName + "','" + clustercode + "','" + rmemployeecode + "','" + rmemployeename + "','" + rmunitcode + "','" + rmunitname + "' from pay_rm_details where emp_code='" + rmEmpCode + "';select max(id) from pay_rm_emp_details");
               id = d.getsinglestring("insert into pay_rm_emp_details(comp_code,client_code,emp_name,mob_no2,email_id,designation,level,rm_code,rm_name,unit_code,send_link_by,state_name,last_updated,zonal_code,cluster_code,rm_emp_code,rm_emp_name,rm_unit_code,rm_unit_name) select comp_code,client_code,'" + emp_Name + "','" + emp_Mobileno + "','" + emp_Emailid + "',case '" + Designation + "' when 'Sales Officer' then 'SO' when 'Junior Sales Officer' then 'JSO' when 'Health Associate' then 'HA' else ''  end as 'designation', '" + Levels + "' ,'" + rmemployeecode + "','" + rmemployeename + "','" + rmunitcode + "','RM','" + rmstatename + "',now(),'" + zoneName + "','" + clustercode + "','" + rmemployeecode + "','" + rmemployeename + "','" + rmunitcode + "','" + rmunitname + "' from pay_rm_details where emp_code='" + rmEmpCode + "';select max(id) from pay_rm_emp_details");

               //id = d.getsinglestring("insert into pay_rm_emp_details(comp_code,client_code,emp_name,mob_no2,email_id,designation,level,rm_code,unit_code,send_link_by,state_name,last_updated,rm_name) select comp_code,client_code,'" + emp_Name + "','" + emp_Mobileno + "','" + emp_Emailid + "',case '" + Designation + "' when 'Sales Officer' then 'SO' when 'Junior Sales Officer' then 'JSO' when 'Health Associate' then 'HA' else '' end as 'designation',case '" + Levels + "' when 'L1-1000' then 'L1' when 'L2-2000' then 'L2' when 'L3-3000' then 'L3' when 'L4-4000' then 'L4' else '' end as 'levels','" + rmEmpCode + "',unit_code,'RM',state,now(),rm_name from pay_rm_details where emp_code='" + rmEmpCode + "';select max(id) from pay_rm_emp_details");

                // id = d.getsinglestring("insert into pay_rm_emp_details (rm_name, comp_code,client_code,emp_name,mob_no2,email_id,designation,level,send_email_flag,rm_code,unit_code,send_link_by,state_name,last_updated) values ((select rm_name from pay_rm_details where pay_rm_details.emp_code='" + Session["LOGIN_ID"].ToString() + "'),'" + Session["COMP_CODE"].ToString() + "','" + Session["CLIENT_CODE"].ToString() + "','" + txt_eename.Text + "'," + txt_mobile.Text + ",'" + txt_email.Text + "','" + ddl_designation.SelectedValue + "','" + (ddl_designation.SelectedValue == "JSO" ? ddl_level.SelectedValue : "select") + "',1,'" + Session["LOGIN_ID"].ToString() + "','" + Session["UNIT_CODE"].ToString() + "','RM','" + Session["state_name"].ToString() + "',now());select max(id) from pay_rm_emp_details");

            }
            else if (rmEmpCode.Substring(0, 3).ToString() == "ICM")
            {
                DataSet dataSetZoneDetails = d.getData("select login_id,user_name,client_zone from pay_user_master where client_code='BJH' and client_zone=(select  client_zone from pay_user_master where login_id='" + rmEmpCode + "') and  role='Zone'");
                zoneid = dataSetZoneDetails.Tables[0].Rows[0]["login_id"].ToString();
                zoneempName = dataSetZoneDetails.Tables[0].Rows[0]["user_name"].ToString();
                zoneName = dataSetZoneDetails.Tables[0].Rows[0]["client_zone"].ToString();

           DataSet dataSetRMDetails = d.getData("select emp_code,rm_name,unit_code,unit_name,state from pay_rm_details where emp_code='" + rmEmployeeId + "'");
           rmemployeecode = dataSetRMDetails.Tables[0].Rows[0]["emp_code"].ToString();
           rmemployeename = dataSetRMDetails.Tables[0].Rows[0]["rm_name"].ToString();
           rmunitcode = dataSetRMDetails.Tables[0].Rows[0]["unit_code"].ToString();
           rmunitname = dataSetRMDetails.Tables[0].Rows[0]["unit_name"].ToString();
           rmstatename = dataSetRMDetails.Tables[0].Rows[0]["state"].ToString();
           log.Error("Android -  RM_Employee_Details_Submit CM Call:- insert into pay_rm_emp_details(comp_code,client_code,emp_name,mob_no2,email_id,designation,level,rm_code,rm_name,unit_code,send_link_by,state_name,last_updated,zonal_code,cluster_code,rm_emp_code,rm_emp_name,rm_unit_code,rm_unit_name) select comp_code,client_code,'" + emp_Name + "','" + emp_Mobileno + "','" + emp_Emailid + "',case '" + Designation + "' when 'Sales Officer' then 'SO' when 'Junior Sales Officer' then 'JSO' when 'Health Associate' then 'HA' else ''  end as 'designation', '" + Levels + "' ,'" + rmemployeecode + "','" + rmemployeename + "','" + rmunitcode + "','CM','" + rmstatename + "',now(),'" + zoneName + "','" + rmEmpCode + "','" + rmemployeecode + "','" + rmemployeename + "','" + rmunitcode + "','" + rmunitname + "' from pay_cluster_details where cluster_code='" + rmEmpCode + "';select max(id) from pay_rm_emp_details");
           id = d.getsinglestring("insert into pay_rm_emp_details(comp_code,client_code,emp_name,mob_no2,email_id,designation,level,rm_code,rm_name,unit_code,send_link_by,state_name,last_updated,zonal_code,cluster_code,rm_emp_code,rm_emp_name,rm_unit_code,rm_unit_name) select comp_code,client_code,'" + emp_Name + "','" + emp_Mobileno + "','" + emp_Emailid + "',case '" + Designation + "' when 'Sales Officer' then 'SO' when 'Junior Sales Officer' then 'JSO' when 'Health Associate' then 'HA' else ''  end as 'designation', '" + Levels + "' ,'" + rmemployeecode + "','" + rmemployeename + "','" + rmunitcode + "','CM','" + rmstatename + "',now(),'" + zoneName + "','" + rmEmpCode + "','" + rmemployeecode + "','" + rmemployeename + "','" + rmunitcode + "','" + rmunitname + "' from pay_cluster_details where cluster_code='" + rmEmpCode + "';select max(id) from pay_rm_emp_details");

          }
           else  if(rmEmpCode.Substring(0, 4).ToString() == "7777")
           {
               //d.operation("insert into pay_rm_emp_details(comp_code,emp_code,client_code,emp_name,mob_no2,email_id,designation,level,rm_code,unit_code,send_link_by,state_name,last_updated)  select comp_code,'" + empCode + "',client_code,'" + emp_Name + "','" + emp_Mobileno + "','" + emp_Emailid + "',case '" + Designation + "' when 'Sales Officer' then 'SO' when 'Junior Sales Officer' then 'JCO' when 'Health Associate' then 'HA' else '' end as 'designation',case '" + Levels + "' when 'L1-1000' then 'L1' when 'L2-2000' then 'L2' when 'L3-3000' then 'L3' when 'L4-4000' then 'L4' else '' end as 'levels','" + rmEmpCode + "',unit_code,`GRADE_CODE`,`EMP_PERM_STATE`,now() from pay_employee_master where emp_code='" + rmEmpCode + "'");
               DataSet dataSetRMDetails = d.getData("select pay_employee_master.emp_name,pay_employee_master.emp_code,rm_code,rm_name,pay_employee_master.cluster_code,zone_name,state, pay_employee_master.unit_code,unit_name from pay_employee_master inner join pay_cluster_details on pay_employee_master.comp_code=pay_cluster_details.comp_code and pay_employee_master.cluster_code=pay_cluster_details.cluster_code inner join pay_rm_details on pay_employee_master.comp_code=pay_rm_details.comp_code and pay_employee_master.rm_code=pay_rm_details.emp_code where pay_employee_master.emp_code='" + rmEmpCode + "'");
               rmemployeecode = dataSetRMDetails.Tables[0].Rows[0]["rm_code"].ToString();
               rmemployeename = dataSetRMDetails.Tables[0].Rows[0]["rm_name"].ToString();
               rmunitcode = dataSetRMDetails.Tables[0].Rows[0]["unit_code"].ToString();
               rmunitname = dataSetRMDetails.Tables[0].Rows[0]["unit_name"].ToString();
               rmstatename = dataSetRMDetails.Tables[0].Rows[0]["state"].ToString();
               zoneName = dataSetRMDetails.Tables[0].Rows[0]["zone_name"].ToString();
               clustercode = dataSetRMDetails.Tables[0].Rows[0]["cluster_code"].ToString();
               sojsoemployeecode = dataSetRMDetails.Tables[0].Rows[0]["emp_code"].ToString();
               sojsoemployeename = dataSetRMDetails.Tables[0].Rows[0]["emp_name"].ToString();

              //id = d.getsinglestring("insert into pay_rm_emp_details(comp_code,client_code,emp_name,mob_no2,email_id,designation,level,rm_code,unit_code,send_link_by,state_name,last_updated,rm_name)  select comp_code,client_code,'" + emp_Name + "','" + emp_Mobileno + "','" + emp_Emailid + "',case '" + Designation + "' when 'Sales Officer' then 'SO' when 'Junior Sales Officer' then 'JSO' when 'Health Associate' then 'HA' else '' end as 'designation',case '" + Levels + "' when 'L1-1000' then 'L1' when 'L2-2000' then 'L2' when 'L3-3000' then 'L3' when 'L4-4000' then 'L4' else '' end as 'levels','" + rmEmpCode + "',unit_code,`GRADE_CODE`,`EMP_PERM_STATE`,now(),emp_name from pay_employee_master where emp_code='" + rmEmpCode + "';select max(id) from pay_rm_emp_details");
               log.Error("Android -  RM_Employee_Details_Submit RM Call:- insert into pay_rm_emp_details(comp_code,client_code,emp_name,mob_no2,email_id,designation,level,rm_code,rm_name,unit_code,send_link_by,state_name,last_updated,zonal_code,cluster_code,rm_emp_code,rm_emp_name,rm_unit_code,rm_unit_name,so_jso_code,so_jso_name) select comp_code,client_code,'" + emp_Name + "','" + emp_Mobileno + "','" + emp_Emailid + "',case '" + Designation + "' when 'Sales Officer' then 'SO' when 'Junior Sales Officer' then 'JSO' when 'Health Associate' then 'HA' else ''  end as 'designation', '" + Levels + "' ,'" + rmemployeecode + "','" + rmemployeename + "','" + rmunitcode + "','RM','" + rmstatename + "',now(),'" + zoneName + "','" + clustercode + "','" + rmemployeecode + "','" + rmemployeename + "','" + rmunitcode + "','" + rmunitname + "','" + sojsoemployeecode + "','" + sojsoemployeename + "' from pay_rm_details where emp_code='" + rmEmpCode + "';select max(id) from pay_rm_emp_details");
               id = d.getsinglestring("insert into pay_rm_emp_details(comp_code,client_code,emp_name,mob_no2,email_id,designation,level,rm_code,rm_name,unit_code,send_link_by,state_name,last_updated,zonal_code,cluster_code,rm_emp_code,rm_emp_name,rm_unit_code,rm_unit_name,so_jso_code,so_jso_name) select comp_code,client_code,'" + emp_Name + "','" + emp_Mobileno + "','" + emp_Emailid + "',case '" + Designation + "' when 'Sales Officer' then 'SO' when 'Junior Sales Officer' then 'JSO' when 'Health Associate' then 'HA' else ''  end as 'designation', '" + Levels + "' ,'" + rmemployeecode + "','" + rmemployeename + "','" + rmunitcode + "','RM','" + rmstatename + "',now(),'" + zoneName + "','" + clustercode + "','" + rmemployeecode + "','" + rmemployeename + "','" + rmunitcode + "','" + rmunitname + "','" + sojsoemployeecode + "','" + sojsoemployeename + "' from pay_rm_details where emp_code='" + rmEmpCode + "';select max(id) from pay_rm_emp_details");

            }
            //d.operation("insert into pay_rm_emp_details(comp_code,emp_code,client_code,emp_name,mob_no2,email_id,designation,level,rm_code,unit_code)  select comp_code,'" + empCode + "',client_code,'" + emp_Name + "','" + emp_Mobileno + "','" + emp_Emailid + "','" + Designation + "','" + Levels + "','" + rmEmpCode + "',unit_code from pay_rm_details where emp_code='" + rmEmpCode + "'");

            // d.operation("insert into pay_rm_emp_details (comp_code,emp_code,client_code,emp_name,mob_no2,email_id,designation,level,send_email_flag) values ('" + Session["COMP_CODE"].ToString() + "','" + empCode + "','" + Session["CLIENT_CODE"].ToString() + "','" + txt_eename.Text + "'," + txt_mobile.Text + ",'" + txt_email.Text + "','" + ddl_designation.SelectedValue + "','" + (ddl_designation.SelectedValue == "JCO" ? ddl_level.SelectedValue : "select") + "',1)");
            // rm_email_format.SendHtmlFormattedEmail(rm_employee_comp_code, empCode, emp_Name, emp_Emailid, "", "");
            rm_email_format.SendHtmlFormattedEmail(rm_employee_comp_code, id, emp_Name, emp_Emailid, "", "");

        }
        catch (Exception ee)
        {

        }
        finally
        {
            log.Error("Android - Out Side RM_Employee_Details_Submit....");
        }
    }

   //----- Get Employee ID Card Pdf---------
   public bool GetEmployeeIDCardDownload(string EMP_CODE)
   {

       bool auth = false;
       DAL d = new DAL();

       if (!Directory.Exists(FolderDetails.Logs))
       {
           Directory.CreateDirectory(FolderDetails.Logs);
       }

       try
       {

           ReportDocument crystalReport = new ReportDocument();
           string query = "";
           string leftfooterpath = null;
           string stamppath = null;
           string comp_logo = null;
           string comp_stamppath = null;
           log.Error("Android - Inside GetEmployeeIDCardDownload....");

           string ClientCode = d.getsinglestring("SELECT client_code from pay_employee_master where emp_code = '" + EMP_CODE + "'");

           string path1 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\");
           string ot_applicable = d.getsinglestring("SELECT comp_code from pay_company_master where comp_code = (select comp_code from pay_employee_master where emp_code='" + EMP_CODE + "')");

            if (ot_applicable.Equals("C02"))
            {
                crystalReport.Load(HttpContext.Current.Server.MapPath("~/joining_letter.rpt"));
                leftfooterpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_footer1.png");
                stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_stamp.png");
                string companyimagepath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\") + d.getsinglestring("SELECT comp_logo from pay_company_master where comp_code = '" + ot_applicable + "'");
                crystalReport.DataDefinition.FormulaFields["company_image_path"].Text = @"'" + companyimagepath + "'";

            }
            else
            {
                if (ClientCode.Equals("BAGIC_OC"))
                {
                    crystalReport.Load(HttpContext.Current.Server.MapPath("~/joining_letter_oc1.rpt"));
                    leftfooterpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer1.png");
                    stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_stamp.jpg");
                    string companyimagepath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\") + d.getsinglestring("SELECT comp_logo from pay_company_master where comp_code = '" + ot_applicable + "'");
                    crystalReport.DataDefinition.FormulaFields["company_image_path"].Text = @"'" + companyimagepath + "'";

                }
                else if (ClientCode.Equals("BJH") || ClientCode.Equals("BAGIC VIN"))
                {
                    crystalReport.Load(HttpContext.Current.Server.MapPath("~/I_Card_client_BJH.rpt"));
                    comp_logo = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_1.png");
                    comp_stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_stamp.jpg");
                }
                else
                {
                    crystalReport.Load(HttpContext.Current.Server.MapPath("~/I_Card_client_BJH.rpt"));

                    comp_logo = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_1.png");
                    comp_stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_stamp.jpg");
                    //crystalReport.Load(HttpContext.Current.Server.MapPath("~/joining_letter1.rpt"));
                    ////crystalReport.Load(HttpContext.Current.Server.MapPath("~/I_Card_client_BJH.rpt"));
                    //leftfooterpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer1.png");
                    //stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_stamp.jpg");
                    //string companyimagepath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\") + d.getsinglestring("SELECT comp_logo from pay_company_master where comp_code = '" + ot_applicable + "'");
                    //crystalReport.DataDefinition.FormulaFields["company_image_path"].Text = @"'" + companyimagepath + "'";

                }
                

            }
            // crystalReport.Load(HttpContext.Current.Server.MapPath("~/Salary_Slip.rpt"));

            if (ClientCode.Equals("BJH") || ClientCode.Equals("BAGIC VIN"))
            {
                string filepath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "EMP_Images\\");
                filepath = filepath.Replace("\\", "\\\\");
                comp_logo = comp_logo.Replace("\\", "\\\\");
                comp_stamppath = comp_stamppath.Replace("\\", "\\\\");
                query = "SELECT pay_employee_master.EMP_CODE as 'EMP_CODE', pay_employee_master.EMP_NAME, EMP_FATHER_NAME, BIRTH_DATE, GRADE_DESC, EMP_MOBILE_NO, LOCATION AS 'ADDRESS2', EMP_CURRENT_ADDRESS AS 'ADDRESS1', EMP_CURRENT_CITY AS 'EMP_CITY', concat('DOJ : ',upper(date_format(joining_date,'%d-%M-%Y'))) as 'joining_date',concat('ID : ',id_as_per_dob) as 'EMP_CODE',upper(concat(pay_client_master.client_code,' - ',pay_unit_master.unit_city)) as 'city', EMP_CURRENT_STATE AS 'STATE', concat('" + filepath + "', pay_images_master.original_photo) AS 'PF_SHEET', pay_images_master.emp_signature, department_type AS 'DEPT_NAME', (SELECT CASE WHEN EMP_BLOOD_GROUP IS NOT NULL THEN EMP_BLOOD_GROUP ELSE '' END) AS 'GENDER', (SELECT client_name FROM pay_client_master WHERE client_code = pay_employee_master.client_code) AS 'BANK_CODE','" + comp_logo + "' as COMPANY_NAME,'" + comp_stamppath + "' as COMPANY_PAN_NO FROM pay_employee_master INNER JOIN pay_grade_master ON pay_grade_master.grade_code = pay_employee_master.grade_code AND pay_grade_master.comp_code = pay_employee_master.comp_code INNER JOIN pay_client_master ON pay_client_master.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_unit_master.unit_code = pay_employee_master.unit_code AND pay_unit_master.client_code = pay_client_master.client_code AND pay_unit_master.comp_code = pay_employee_master.comp_code INNER JOIN pay_images_master ON pay_employee_master.emp_code = pay_images_master.emp_code AND pay_employee_master.comp_code = pay_images_master.comp_code WHERE pay_unit_master.comp_code = pay_employee_master.comp_code AND pay_client_master.client_code = pay_employee_master.client_code and pay_employee_master.employee_type='Permanent' and left_date is null  and pay_employee_master.emp_code = '" + EMP_CODE + "'";
            }
            else
            {
                //string filepath2 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."),"EMP_Images\\");
                string filepath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "EMP_Images\\");
                filepath = filepath.Replace("\\", "\\\\");
                comp_logo = comp_logo.Replace("\\", "\\\\");
                comp_stamppath = comp_stamppath.Replace("\\", "\\\\");

               // query = "SELECT concat('THIS IS TO BE INFORM YOU THAT WE ARE ',pay_company_master.company_name,', @@@@@@@@EMPLOYEE NAME - ',pay_employee_master.emp_name,'  @@@@@@@@EMPLOYEE ID - ',pay_employee_master.id_as_per_dob,' @@@@@@@@DESIGNATION - ',pay_grade_master.grade_desc,' @@@@@@@@DEPLOYED CLIENT & ADDRESS - ',pay_client_master.client_name,' ',pay_unit_master.unit_add2,'. @@@@@@@@JOINING DATE -  ',upper(DATE_FORMAT(pay_employee_master.joining_date, '%D %b %Y'))) as 'rightfooterpath', pay_employee_master.emp_name,pay_grade_master.grade_desc, pay_client_master.client_name, pay_unit_master.unit_name, pay_unit_master.unit_add2, pay_employee_master.id_as_per_dob AS 'ihmscode', DATE_FORMAT(pay_employee_master.joining_date, '%d-%m-%Y') AS 'joining_date', upper(pay_company_master.company_name) as company_name, upper(pay_company_master.address1) as address1, pay_company_master.city, pay_company_master.state, pay_company_master.company_contact_no, pay_company_master . address1  as  address ,'" + leftfooterpath + "' as 'leftfooterpath' ,'" + stamppath + "' as 'stappath',CONCAT(UPPER( pay_company_master . company_name ), ',',  pay_company_master . address1 , ',',  pay_company_master . city , ',',  pay_company_master . state ) AS 'emp_name' FROM pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_company_master ON pay_employee_master.comp_code = pay_company_master.comp_code INNER JOIN pay_grade_master ON pay_employee_master.comp_code = pay_grade_master.comp_code AND pay_employee_master.grade_code = pay_grade_master.grade_code where pay_employee_master.emp_code='" + EMP_CODE + "'  and pay_employee_master.employee_type IN ('Permanent') and joining_letter_email =0 and left_date is null and pay_employee_master.legal_flag=2";
              // query = "SELECT pay_employee_master.EMP_CODE as 'EMP_CODE', pay_employee_master.EMP_NAME, EMP_FATHER_NAME, BIRTH_DATE, GRADE_DESC, EMP_MOBILE_NO, LOCATION AS 'ADDRESS2', EMP_CURRENT_ADDRESS AS 'ADDRESS1', EMP_CURRENT_CITY AS 'EMP_CITY', concat('DOJ : ',upper(date_format(joining_date,'%d-%M-%Y'))) as 'joining_date',concat('ID : ',id_as_per_dob) as 'EMP_CODE',upper(concat(pay_client_master.client_code,' - ',pay_unit_master.unit_city)) as 'city', EMP_CURRENT_STATE AS 'STATE', concat('" + filepath + "', pay_images_master.original_photo) AS 'PF_SHEET', pay_images_master.emp_signature, department_type AS 'DEPT_NAME', (SELECT CASE WHEN EMP_BLOOD_GROUP IS NOT NULL THEN EMP_BLOOD_GROUP ELSE '' END) AS 'GENDER', (SELECT client_name FROM pay_client_master WHERE client_code = pay_employee_master.client_code) AS 'BANK_CODE','" + comp_logo + "' as COMPANY_NAME,'" + comp_stamppath + "' as COMPANY_PAN_NO FROM pay_employee_master INNER JOIN pay_grade_master ON pay_grade_master.grade_code = pay_employee_master.grade_code AND pay_grade_master.comp_code = pay_employee_master.comp_code INNER JOIN pay_client_master ON pay_client_master.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_unit_master.unit_code = pay_employee_master.unit_code AND pay_unit_master.client_code = pay_client_master.client_code AND pay_unit_master.comp_code = pay_employee_master.comp_code INNER JOIN pay_images_master ON pay_employee_master.emp_code = pay_images_master.emp_code AND pay_employee_master.comp_code = pay_images_master.comp_code WHERE pay_unit_master.comp_code = pay_employee_master.comp_code AND pay_client_master.client_code = pay_employee_master.client_code and pay_employee_master.employee_type='Permanent' and left_date is null  and pay_employee_master.emp_code = '" + EMP_CODE + "'";
              // query="  SELECT pay_employee_master.EMP_CODE as 'celtcode', pay_employee_master.EMP_NAME, EMP_FATHER_NAME, BIRTH_DATE, GRADE_DESC, EMP_MOBILE_NO, LOCATION AS 'ADDRESS2', EMP_CURRENT_ADDRESS AS 'ADDRESS1', EMP_CURRENT_CITY AS 'EMP_CITY', concat('DOJ : ',upper(date_format(joining_date,'%d-%M-%Y'))) as 'joining_date',concat('ID : ',id_as_per_dob) as 'EMP_CODE',UPPER(CONCAT(case when pay_client_master.client_code = 'BAGICTM' then 'BAJAJ ALLIANZ GIC LTD.' when `pay_client_master`.client_code = '4' then 'BFL' else pay_client_master.client_name END, ' - ', pay_unit_master.unit_city)) AS 'city', EMP_CURRENT_STATE AS 'STATE', concat('" + filepath + "', pay_images_master.original_photo) AS 'PF_SHEET', pay_images_master.emp_signature, department_type AS 'DEPT_NAME', (SELECT CASE WHEN EMP_BLOOD_GROUP IS NOT NULL THEN EMP_BLOOD_GROUP ELSE '' END) AS 'GENDER', (SELECT client_name FROM pay_client_master WHERE client_code = pay_employee_master.client_code) AS 'BANK_CODE','" + comp_logo + "' as COMPANY_NAME,'" + comp_stamppath + "' as COMPANY_PAN_NO FROM pay_employee_master INNER JOIN pay_grade_master ON pay_grade_master.grade_code = pay_employee_master.grade_code AND pay_grade_master.comp_code = pay_employee_master.comp_code INNER JOIN pay_client_master ON pay_client_master.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_unit_master.unit_code = pay_employee_master.unit_code AND pay_unit_master.client_code = pay_client_master.client_code AND pay_unit_master.comp_code = pay_employee_master.comp_code INNER JOIN pay_images_master ON pay_employee_master.emp_code = pay_images_master.emp_code AND pay_employee_master.comp_code = pay_images_master.comp_code WHERE pay_employee_master.comp_code = pay_images_master.comp_code and pay_employee_master.id_card_dispatch='1'AND (`pay_employee_master`.`employee_type` = 'Permanent' || `pay_employee_master`.`employee_type` = 'Staff')  and left_date is null  and pay_employee_master.emp_code not in (select emp_code from pay_document_details where dispatch_flag= 1) and pay_employee_master.emp_code = '" + EMP_CODE + "' ";
                //radhika
               // query = "SELECT pay_employee_master.EMP_CODE as 'celtcode', pay_employee_master.EMP_NAME, EMP_FATHER_NAME, BIRTH_DATE, GRADE_DESC, EMP_MOBILE_NO, LOCATION AS 'ADDRESS2', EMP_CURRENT_ADDRESS AS 'ADDRESS1', EMP_CURRENT_CITY AS 'EMP_CITY', concat('DOJ : ',upper(date_format(joining_date,'%d-%M-%Y'))) as 'joining_date',concat('ID : ',id_as_per_dob) as 'EMP_CODE',UPPER(CONCAT(case when pay_client_master.client_code = 'BAGICTM' then 'BAJAJ ALLIANZ GIC LTD.' when `pay_client_master`.client_code = '4' then 'BFL' else pay_client_master.client_name END, ' - ', pay_unit_master.unit_city)) AS 'city', EMP_CURRENT_STATE AS 'STATE', concat('" + filepath + "', pay_images_master.original_photo) AS 'PF_SHEET', pay_images_master.emp_signature, department_type AS 'DEPT_NAME', (SELECT CASE WHEN EMP_BLOOD_GROUP IS NOT NULL THEN EMP_BLOOD_GROUP ELSE '' END) AS 'GENDER', (SELECT client_name FROM pay_client_master WHERE client_code = pay_employee_master.client_code) AS 'BANK_CODE','" + comp_logo + "' as COMPANY_NAME,'" + comp_stamppath + "' as COMPANY_PAN_NO FROM pay_employee_master INNER JOIN pay_grade_master ON pay_grade_master.grade_code = pay_employee_master.grade_code AND pay_grade_master.comp_code = pay_employee_master.comp_code INNER JOIN pay_client_master ON pay_client_master.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_unit_master.unit_code = pay_employee_master.unit_code AND pay_unit_master.client_code = pay_client_master.client_code AND pay_unit_master.comp_code = pay_employee_master.comp_code INNER JOIN pay_images_master ON pay_employee_master.emp_code = pay_images_master.emp_code AND pay_employee_master.comp_code = pay_images_master.comp_code WHERE pay_employee_master.comp_code = pay_images_master.comp_code and pay_employee_master.id_card_dispatch='0'AND (`pay_employee_master`.`employee_type` = 'Permanent' || `pay_employee_master`.`employee_type` = 'Staff')  and left_date is null  and pay_employee_master.emp_code not in (select emp_code from pay_document_details where dispatch_flag= 0) and pay_employee_master.emp_code = '" + EMP_CODE + "' ";
                query = "SELECT pay_employee_master.EMP_CODE as 'EMP_CODE', pay_employee_master.EMP_NAME, EMP_FATHER_NAME, BIRTH_DATE, GRADE_DESC, EMP_MOBILE_NO, LOCATION AS 'ADDRESS2', EMP_CURRENT_ADDRESS AS 'ADDRESS1', EMP_CURRENT_CITY AS 'EMP_CITY', concat('DOJ : ',upper(date_format(joining_date,'%d-%M-%Y'))) as 'joining_date',UPPER(CONCAT(case when pay_client_master.client_code = 'BAGICTM' then 'BAJAJ ALLIANZ GIC LTD.' when `pay_client_master`.client_code = '4' then 'BFL' else pay_client_master.client_name END, ' - ', pay_unit_master.unit_city)) AS 'city', EMP_CURRENT_STATE AS 'STATE', concat('" + filepath + "', pay_images_master.original_photo) AS 'PF_SHEET', pay_images_master.emp_signature, department_type AS 'DEPT_NAME', (SELECT CASE WHEN EMP_BLOOD_GROUP IS NOT NULL THEN EMP_BLOOD_GROUP ELSE '' END) AS 'GENDER', (SELECT client_name FROM pay_client_master WHERE client_code = pay_employee_master.client_code) AS 'BANK_CODE','" + comp_logo + "' as COMPANY_NAME,'" + comp_stamppath + "' as COMPANY_PAN_NO FROM pay_employee_master INNER JOIN pay_grade_master ON pay_grade_master.grade_code = pay_employee_master.grade_code AND pay_grade_master.comp_code = pay_employee_master.comp_code INNER JOIN pay_client_master ON pay_client_master.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_unit_master.unit_code = pay_employee_master.unit_code AND pay_unit_master.client_code = pay_client_master.client_code AND pay_unit_master.comp_code = pay_employee_master.comp_code INNER JOIN pay_images_master ON pay_employee_master.emp_code = pay_images_master.emp_code AND pay_employee_master.comp_code = pay_images_master.comp_code WHERE pay_employee_master.comp_code = pay_images_master.comp_code and pay_employee_master.id_card_dispatch='0'AND (`pay_employee_master`.`employee_type` = 'Permanent' || `pay_employee_master`.`employee_type` = 'Staff')  and left_date is null and pay_employee_master.emp_code = '" + EMP_CODE + "'";
            
            }
           // query = "SELECT concat('THIS IS TO BE INFORM YOU THAT WE ARE ',pay_company_master.company_name,', @@@@@@@@EMPLOYEE NAME - ',pay_employee_master.emp_name,'  @@@@@@@@EMPLOYEE ID - ',pay_employee_master.id_as_per_dob,' @@@@@@@@DESIGNATION - ',pay_grade_master.grade_desc,' @@@@@@@@DEPLOYED CLIENT & ADDRESS - ',pay_client_master.client_name,' ',pay_unit_master.unit_add2,'. @@@@@@@@JOINING DATE -  ',upper(DATE_FORMAT(pay_employee_master.joining_date, '%D %b %Y'))) as 'rightfooterpath', pay_employee_master.emp_name,pay_grade_master.grade_desc, pay_client_master.client_name, pay_unit_master.unit_name, pay_unit_master.unit_add2, pay_employee_master.id_as_per_dob AS 'ihmscode', DATE_FORMAT(pay_employee_master.joining_date, '%d-%m-%Y') AS 'joining_date', upper(pay_company_master.company_name) as company_name, upper(pay_company_master.address1) as address1, pay_company_master.city, pay_company_master.state, pay_company_master.company_contact_no, pay_company_master . address1  as  address ,'" + leftfooterpath + "' as 'leftfooterpath' ,'" + stamppath + "' as 'stappath',CONCAT(UPPER( pay_company_master . company_name ), ',',  pay_company_master . address1 , ',',  pay_company_master . city , ',',  pay_company_master . state ) AS 'emp_name' FROM pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_company_master ON pay_employee_master.comp_code = pay_company_master.comp_code INNER JOIN pay_grade_master ON pay_employee_master.comp_code = pay_grade_master.comp_code AND pay_employee_master.grade_code = pay_grade_master.grade_code where pay_employee_master.emp_code='" + EMP_CODE + "'  and pay_employee_master.employee_type IN ('Permanent') and joining_letter_email =0 and left_date is null and pay_employee_master.legal_flag=2";
            


           // query = "SELECT pay_pro_master.comp_code, COMPANY_NAME, COMP_ADDRESS1 as 'ADDRESS1', COMP_ADDRESS2 As 'ADDRESS2', COMP_CITY AS  'CITY', COMP_STATE as 'STATE', state_name as 'UnitState', unit_city as 'Unit_City', client as 'Client', grade, unit_code as 'Unitcode', ihms as 'ihms_code', Emp_Name, Emp_Code, Emp_Father, Emp_City, Joining_Date, if(PAN_No is null or PAN_No='','IN PROCESS',PAN_No) AS 'UAN_No', if(PF_No is null or PF_No='','IN PROCESS',PF_No) AS PF_No,date_format(salary_date,'%d/%m/%Y') as  'PAN_No', if(ESI_No is null or ESI_No='','IN PROCESS',ESI_No) AS ESI_No, PerDayRate, Basic, Vda, emp_basic_vda AS 'basic_vda', hra_amount_salary AS 'hra', sal_bonus_gross AS 'Bonus_taxable', sal_bonus_after_gross 'bonus', leave_sal_gross 'leave_taxable', leave_sal_after_gross AS 'leaveDays', washing_salary AS 'washing', travelling_salary AS 'travelling', education_salary AS 'education', allowances_salary AS 'special_allo', cca_salary AS 'cca', other_allow AS 'other_allo', gratuity_gross AS 'Gratuity_taxable', gratuity_after_gross AS 'Gratuity', sal_pf AS 'PF', sal_esic AS 'ESIC', sal_ot AS 'ot_amount_salary', lwf_salary AS 'lwf', sal_uniform_rate AS 'Uniform', PT_AMOUNT AS 'pt', fine, advance_payment_mode AS 'advance', Total_Days_Present, Payment, Bank_holder_name, BANK_EMP_AC_CODE, PF_IFSC_CODE, PF_BANK_NAME, BANK_BRANCH, month_days as 'Working_Days', Bonus_Policy, ot_rate , esic_ot_applicable AS 'ESIC_OT', ot_hours, common_allow AS 'EMP_specialallow',if(arrears_payment= 0, (IFNULL((SELECT  ROUND(SUM(pay_pro_master_arrears.Payment), 2) FROM pay_pro_master_arrears WHERE pay_pro_master_arrears.comp_code = pay_pro_master.comp_code AND pay_pro_master_arrears.client_code = pay_pro_master.client_code AND pay_pro_master_arrears.unit_code = pay_pro_master.unit_code AND pay_pro_master_arrears.emp_code = pay_pro_master.emp_code and salary_slip = 0  and pay_pro_master_arrears.payment_status = 1 GROUP BY pay_pro_master.EMP_CODE), 0)),arrears_payment) AS 'ot_policy_salary' FROM `pay_pro_master` WHERE `pay_pro_master`.`month` = '" + thisMonth + "' AND `pay_pro_master`.`year` = '" + thisYear + "' and `pay_pro_master`.`emp_code`='" + EMP_CODE + "' AND `pay_pro_master`.`comp_code` = '" + dr_hol.GetValue(2).ToString() + "'  AND payment_status= '1' and employee_type IN ('Temporary', 'Permanent') ";


            log.Error("GetEmployeeIDCardDownload query ...." + query);
            DataTable dt = new DataTable();
            MySqlCommand cmd = new MySqlCommand(query);
            MySqlDataReader sda = null;
            cmd.Connection = d.con;
            d.con.Open();
            sda = cmd.ExecuteReader();
            dt.Load(sda);
            d.con.Close();
            crystalReport.Refresh();
            crystalReport.SetDataSource(dt);
            ExportOptions CrExportOptions;
            DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
            PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
            string path = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\");
            path = path.Replace("\\", "\\\\");
            // folder location change
            // string path = FolderDetails.Logs;

           CrDiskFileDestinationOptions.DiskFileName = path + "ID_Card_" + EMP_CODE + ".pdf";
           CrExportOptions = crystalReport.ExportOptions;
           {
               CrExportOptions.ExportDestinationType = ExportDestinationType.DiskFile;
               CrExportOptions.ExportFormatType = ExportFormatType.PortableDocFormat;
               CrExportOptions.DestinationOptions = CrDiskFileDestinationOptions;
               CrExportOptions.FormatOptions = CrFormatTypeOptions;
           }
           crystalReport.Export();
           CrDiskFileDestinationOptions = null;
           CrExportOptions = null;
           CrFormatTypeOptions = null;
           crystalReport.Dispose();

           auth = true;
           log.Error("Android - Inside GetEmployeeIDCardDownload....second call" + auth);
           //return auth;

       }
       catch (Exception ex)
       {
           log.Error(ex.Message);
           log.Error("Line Number : " + new System.Diagnostics.StackTrace(ex, true).GetFrame(0).GetFileLineNumber());

           auth = false;
           log.Error("Android - Inside GetEmployeeIDCardDownload....Three call" + auth);
           //return false;
       }
       finally
       {
           d.con.Close();
           log.Error("Android - finally GetEmployeeIDCardDownload....");
       }
       return auth;

   }

   // RM Summary Link Details
   public DataTable GetRM_Summary_Report(string emp_code, string link_id)
   {
       string query = "";
       DataTable userDetailsTable = new DataTable();

       userDetailsTable.Columns.Add(new DataColumn("rm_name", typeof(String)));
       userDetailsTable.Columns.Add(new DataColumn("emp_name", typeof(String)));
       userDetailsTable.Columns.Add(new DataColumn("mob_no2", typeof(String)));
       userDetailsTable.Columns.Add(new DataColumn("send_email_flag", typeof(String)));


       try
       {

           int res1;
           log.Info("Android - Inside GetRM_Summary_Report..");

           string CompCode = d.getsinglestring("select  comp_code from pay_rm_emp_details where rm_code='" + emp_code + "' order by id desc limit 1");

           if (link_id == "RM_Total_Link_Send")
           {
           query=rm_email_format.RM_Total_Link_Send(CompCode,emp_code);
           }
           else if (link_id == "RM_Employee_Data_Upload")
           {
               query = rm_email_format.RM_Employee_Data_Upload(CompCode, emp_code);
           }
           else if (link_id == "RM_Offer_letter_Send")
           {
               query = rm_email_format.RM_Offer_letter_Send(CompCode, emp_code);
           }
           else if (link_id == "RM_Offer_Letter_Accepted")
           {
               query = rm_email_format.RM_Offer_Letter_Accepted(CompCode, emp_code);
           }
           else if (link_id == "RM_Offer_Letter_Rejected")
           {
               query = rm_email_format.RM_Offer_Letter_Rejected(CompCode, emp_code);
           }
           else if (link_id == "RM_Joining_Pending")
           {
               query = rm_email_format.RM_Joining_Pending(CompCode, emp_code);
           }
           else if (link_id == "RM_Joining_Completed")
           {
               query = rm_email_format.RM_Joining_Completed(CompCode, emp_code);
           }
           else if (link_id == "RM_KYC_Rejected")
           {
               query = rm_email_format.RM_KYC_Rejected(CompCode, emp_code);
           }

           //query = "SELECT date_format(Date_Time,'%d/%m/%Y') as 'Date_Time', CASE  WHEN DAYOFWEEK(STR_TO_DATE(`Date_Time`, '%d/%m/%Y')) = 1 THEN 'W' WHEN TIMEDIFF(`CAMERA_outtime`, `CAMERA_intime`) > TIME_FORMAT('8:00', '%H:%i') THEN 'P' WHEN TIMEDIFF(`CAMERA_outtime`, `CAMERA_intime`) > TIME_FORMAT('4:00', '%H:%i') THEN 'HD' ELSE 'A' END AS 'attendances',date_format(`Date_Time`, '%d') as 'days' FROM `pay_android_attendance_logs` WHERE `emp_code` = '" + emp_code + "' and  date_time between str_to_date('01/" + month + "/" + year + "','%d/%m/%Y') and str_to_date('31/" + month + "/" + year + " 23:59:59','%d/%m/%Y %H:%i:%s') ";
           log.Info("Android - Inside GetRM_Summary_Report.." + query);
           
           MySqlCommand command = new MySqlCommand(query, d1.con);
           d1.con.Open();
           MySqlDataReader reader1 = command.ExecuteReader();
           if (reader1.HasRows)
           {
               while (reader1.Read())
               {
                   userDetailsTable.Rows.Add(reader1["rm_name"].ToString(), reader1["emp_name"].ToString(), reader1["mob_no2"].ToString(), reader1["send_email_flag"].ToString());
               }
           }

           reader1.Close();
           d1.con.Close();
       }
       catch (Exception error_leave_details)
       {
           log.Error(error_leave_details.Message);
           log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
       }
       finally
       {
           d1.con.Close();
           log.Error("Android - Finally GetRM_Summary_Report....");
       }
       log.Info("Android - GetRM_Summary_Report send " + userDetailsTable);

       return userDetailsTable;
   }

   //---- Get Company State Name ---//
   public DataTable GetStateList()
   {
       DataTable userDetailsTable = new DataTable();

       userDetailsTable.Columns.Add(new DataColumn("STATE_NAME", typeof(String)));
       userDetailsTable.Columns.Add(new DataColumn("STATE_CODE", typeof(String)));

       try
       {

           log.Info("Android - Inside GetStateList..");
           string query = "SELECT distinct STATE_NAME,STATE_CODE FROM pay_state_master ORDER BY STATE_NAME";
           MySqlCommand command = new MySqlCommand(query, d.con);
           d.con.Open();
           MySqlDataReader reader = command.ExecuteReader();
           if (reader.HasRows)
           {
               while (reader.Read())
               {
                   userDetailsTable.Rows.Add(reader["STATE_NAME"].ToString(), reader["STATE_CODE"].ToString());
               }
           }

           reader.Close();
           d.con.Close();
       }
       catch (Exception error_leave_details)
       {
           log.Error(error_leave_details.Message);
           log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
       }
       finally
       {
           d.con.Close();
           log.Error("Android - Finally GetStateList....");
       }
       return userDetailsTable;

   }

   //---- Get Company City Name ---//
   public DataTable GetCityList(string state_name)
   {
       DataTable userDetailsTable = new DataTable();

       userDetailsTable.Columns.Add(new DataColumn("city", typeof(String)));
      // userDetailsTable.Columns.Add(new DataColumn("STATE_CODE", typeof(String)));

       try
       {

           log.Info("Android - Inside GetCityList..");
           string query = "SELECT city from pay_state_master where state_name='" + state_name + "' order by city";
           MySqlCommand command = new MySqlCommand(query, d.con);
           d.con.Open();
           MySqlDataReader reader = command.ExecuteReader();
           if (reader.HasRows)
           {
               while (reader.Read())
               {
                   userDetailsTable.Rows.Add(reader["city"].ToString());
               }
           }

           reader.Close();
           d.con.Close();
       }
       catch (Exception error_leave_details)
       {
           log.Error(error_leave_details.Message);
           log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
       }
       finally
       {
           d.con.Close();
           log.Error("Android - Finally GetCityList....");
       }
       return userDetailsTable;

   }

    public void Insert_pay_rm_emp_details(string rmEmpCode, string emp_Name, string father_name, string relation, string emp_designation, string emp_level,
        string dob, string gender, string emp_emailid, string jod, string presentAddress, string stateName, string city, string pinCode, string emp_mobileno,
        string adharcard, string panCard, string nationality, string bankHolderName, string bankName, string bankAcNo, string IFSCCode, string nomineeName,
        string nomineeRelation, string nomineeBirthDate, string qualification1, string yearOfPassing1, string originalPhoto, string txtemp,
        string originalAdharCard, string txtadharcard, string originalPanCard, string txtpancard, string originalBankPassbook, string txtbankbook,
        string rmemployeelistcode, string qualification2, string yearOfPassing2, string qualification3, string yearOfPassing3, string originaleducationproof,
        string txteducationproof, string originalother2, string txtother2, string originalother3, string txtother3, string originalother4, string txtother4)
    {

      
            //insert into pay_rm_emp_details (comp_code,client_code,unit_code,rm_code,rm_name,emp_name,father_name,relation,designation,level,date_of_birth,gender,email_id,joining_date,present_address,state_name,city,pin_code,mob_no2,adhar_no,pan_number,nationality,bank_holder_name,bank_name,bank_ac_no,IFSC_code,nominee_name,nominee_relation,nominee_birth_date,qualification1,year_of_passing1,original_photo,original_adhar_card,EMP_ADHAR_PAN,bank_passbook,send_link_by)  select comp_code,client_code,unit_code,'" + rmEmpCode + "',emp_name,'" + emp_Name + "','"+father_name+"','"+relation+"',case '" + emp_designation + "' when 'Sales Officer' then 'SO' when 'Junior Sales Officer' then 'JSO' when 'Health Associate' then 'HA' else '' end as 'designation','"+emp_level+"','"+dob+"','"+gender+"','"+emp_emailid+"','" + jod + "','" + presentAddress + "','" + stateName + "','" + city + "','" + pinCode + "','" + emp_mobileno + "','" + adharcard + "','" + panCard + "','" + nationality + "','" + bankName + "','" + bankAcNo + "','" + IFSCCode + "','" + nomineeName + "','" + nomineeRelation + "','" + nomineeBirthDate + "','" + qualification1 + "', '" + yearOfPassing1 + "', '" + originalPhoto + "', '" + originalAdharCard + "','" + originalPanCard + "', '" + originalBankPassbook + "',GRADE_CODE from pay_employee_master where emp_code='" + rmEmpCode + "';select max(id) from pay_rm_emp_details;

          Image image = null;
          string question_path_1 = "", question_path_2 = "", question_path_3 = "", question_path_4 = "", question_path_5 = "", question_path_6 = "", question_path_7 = "", question_path_8 = "";
          log.Error("Android - Inside Insert_pay_rm_emp_details");
          string zoneid, zoneempName, zoneName, rmemployeecode, rmemployeename, rmunitcode, rmunitname, rmstatename, clustercode, sojsoemployeecode, sojsoemployeename = "";
          string id = "";
      //if (!Directory.Exists(FolderDetails.new_employee_requirement_document))
          //{
          //    Directory.CreateDirectory(FolderDetails.new_employee_requirement_document);
          //}

          try
          {
              log.Error("Android - Inside new employee reuirement form :  insert into pay_rm_emp_details (comp_code,client_code,unit_code,rm_code,rm_name,emp_name,father_name,relation,designation,level,date_of_birth,gender,email_id,joining_date,present_address,state_name,city,pin_code,mob_no2,adhar_no,pan_number,nationality,bank_holder_name,bank_name,bank_ac_no,IFSC_code,nominee_name,nominee_relation,nominee_birth_date,qualification1,year_of_passing1,send_link_by)  select comp_code,client_code,unit_code,'" + rmEmpCode + "',emp_name,'" + emp_Name + "','" + father_name + "','" + relation + "',case '" + emp_designation + "' when 'Sales Officer' then 'SO' when 'Junior Sales Officer' then 'JSO' when 'Health Associate' then 'HA' else '' end as 'designation','" + emp_level + "','" + dob + "','" + gender + "','" + emp_emailid + "',str_to_date('" + jod + "','%d/%m/%Y'),'" + presentAddress + "','" + stateName + "','" + city + "','" + pinCode + "','" + emp_mobileno + "','" + adharcard + "','" + panCard + "','" + nationality + "','" + bankName + "','" + bankAcNo + "','" + IFSCCode + "','" + nomineeName + "','" + nomineeRelation + "','" + nomineeBirthDate + "','" + qualification1 + "', '" + yearOfPassing1 + "', GRADE_CODE from pay_employee_master where emp_code='" + rmEmpCode + "';select max(id) from pay_rm_emp_details;");

              if (rmEmpCode.Substring(0, 2).ToString() == "RM")
              {
                  // d.operation("insert into pay_rm_emp_details(comp_code,emp_code,client_code,emp_name,mob_no2,email_id,designation,level,rm_code,unit_code,send_link_by,state_name,last_updated) select comp_code,'" + empCode + "',client_code,'" + emp_Name + "','" + emp_Mobileno + "','" + emp_Emailid + "',case '" + Designation + "' when 'Sales Officer' then 'SO' when 'Junior Sales Officer' then 'JCO' when 'Health Associate' then 'HA' else '' end as 'designation',case '" + Levels + "' when 'L1-1000' then 'L1' when 'L2-2000' then 'L2' when 'L3-3000' then 'L3' when 'L4-4000' then 'L4' else '' end as 'levels','" + rmEmpCode + "',unit_code,'RM',state,now() from pay_rm_details where emp_code='" + rmEmpCode + "'");

                  DataSet dataSetZoneDetails = d.getData("select pay_rm_details.unit_code,unit_name,state,emp_code,rm_name,cluster_code,client_zone from pay_rm_details inner join pay_user_master on pay_rm_details.emp_code=pay_user_master.login_id where emp_code='" + rmEmpCode + "'");
                  rmemployeecode = dataSetZoneDetails.Tables[0].Rows[0]["emp_code"].ToString();
                  rmemployeename = dataSetZoneDetails.Tables[0].Rows[0]["rm_name"].ToString();
                  rmunitcode = dataSetZoneDetails.Tables[0].Rows[0]["unit_code"].ToString();
                  rmunitname = dataSetZoneDetails.Tables[0].Rows[0]["unit_name"].ToString();
                  rmstatename = dataSetZoneDetails.Tables[0].Rows[0]["state"].ToString();
                  clustercode = dataSetZoneDetails.Tables[0].Rows[0]["cluster_code"].ToString();
                  zoneName = dataSetZoneDetails.Tables[0].Rows[0]["client_zone"].ToString();
                  log.Error("Android -  RM_Employee_Details_Submit RM Call:- insert into pay_rm_emp_details (comp_code,client_code,unit_code,rm_code,rm_name,emp_name,father_name,relation,designation,level,date_of_birth,gender,email_id,joining_date,present_address,state_name,city,pin_code,mob_no2,adhar_no,pan_number,nationality,bank_holder_name,bank_name,bank_ac_no,IFSC_code,nominee_name,nominee_relation,nominee_birth_date,qualification1,year_of_passing1,send_link_by,zonal_code,cluster_code,rm_emp_code,rm_emp_name,rm_unit_code,rm_unit_name,last_updated,qualification2,year_of_passing2,qualification3,year_of_passing3)  select comp_code,client_code,unit_code,'" + rmEmpCode + "',emp_name,'" + emp_Name + "','" + father_name + "','" + relation + "',case '" + emp_designation + "' when 'Sales Officer' then 'SO' when 'Junior Sales Officer' then 'JSO' when 'Health Associate' then 'HA' else '' end as 'designation','" + emp_level + "','" + dob + "','" + gender + "','" + emp_emailid + "',str_to_date('" + jod + "','%d/%m/%Y'),'" + presentAddress + "','" + stateName + "','" + city + "','" + pinCode + "','" + emp_mobileno + "','" + adharcard + "','" + panCard + "','" + nationality + "','" + bankHolderName + "','" + bankName + "','" + bankAcNo + "','" + IFSCCode + "','" + nomineeName + "','" + nomineeRelation + "','" + nomineeBirthDate + "','" + qualification1 + "', '" + yearOfPassing1 + "', GRADE_CODE,'" + zoneName + "','" + clustercode + "','" + rmemployeecode + "','" + rmemployeename + "','" + rmunitcode + "','" + rmunitname + "',now(),'" + qualification2 + "', '" + yearOfPassing2 + "','" + qualification3 + "', '" + yearOfPassing3 + "'  from pay_employee_master where emp_code='" + rmEmpCode + "';select max(id) from pay_rm_emp_details;");

                  id = d.getsinglestring("insert into pay_rm_emp_details (comp_code,client_code,unit_code,rm_code,rm_name,emp_name,father_name,relation,designation,level,date_of_birth,gender,email_id,joining_date,present_address,state_name,city,pin_code,mob_no2,adhar_no,pan_number,nationality,bank_holder_name,bank_name,bank_ac_no,IFSC_code,nominee_name,nominee_relation,nominee_birth_date,qualification1,year_of_passing1,send_link_by,zonal_code,cluster_code,rm_emp_code,rm_emp_name,rm_unit_code,rm_unit_name,last_updated,qualification2,year_of_passing2,qualification3,year_of_passing3)  select comp_code,client_code,'" + rmunitcode + "','" + rmEmpCode + "',emp_name,'" + emp_Name + "','" + father_name + "','" + relation + "',case '" + emp_designation + "' when 'Sales Officer' then 'SO' when 'Junior Sales Officer' then 'JSO' when 'Health Associate' then 'HA' else '' end as 'designation','" + emp_level + "','" + dob + "','" + gender + "','" + emp_emailid + "',str_to_date('" + jod + "','%d/%m/%Y'),'" + presentAddress + "','" + stateName + "','" + city + "','" + pinCode + "','" + emp_mobileno + "','" + adharcard + "','" + panCard + "','" + nationality + "','" + bankHolderName + "','" + bankName + "','" + bankAcNo + "','" + IFSCCode + "','" + nomineeName + "','" + nomineeRelation + "','" + nomineeBirthDate + "','" + qualification1 + "', '" + yearOfPassing1 + "', GRADE_CODE,'" + zoneName + "','" + clustercode + "','" + rmemployeecode + "','" + rmemployeename + "','" + rmunitcode + "','" + rmunitname + "',now(),'" + qualification2 + "', '" + yearOfPassing2 + "','" + qualification3 + "', '" + yearOfPassing3 + "'  from pay_rm_details where emp_code='" + rmEmpCode + "';select max(id) from pay_rm_emp_details;");

              }
              else if (rmEmpCode.Substring(0, 3).ToString() == "ICM")
              {
                  DataSet dataSetZoneDetails = d.getData("select login_id,user_name,client_zone from pay_user_master where client_code='BJH' and client_zone=(select  client_zone from pay_user_master where login_id='" + rmEmpCode + "') and  role='Zone'");
                  zoneid = dataSetZoneDetails.Tables[0].Rows[0]["login_id"].ToString();
                  zoneempName = dataSetZoneDetails.Tables[0].Rows[0]["user_name"].ToString();
                  zoneName = dataSetZoneDetails.Tables[0].Rows[0]["client_zone"].ToString();

                  DataSet dataSetRMDetails = d.getData("select emp_code,rm_name,unit_code,unit_name,state from pay_rm_details where emp_code='" + rmemployeelistcode + "'");
                  rmemployeecode = dataSetRMDetails.Tables[0].Rows[0]["emp_code"].ToString();
                  rmemployeename = dataSetRMDetails.Tables[0].Rows[0]["rm_name"].ToString();
                  rmunitcode = dataSetRMDetails.Tables[0].Rows[0]["unit_code"].ToString();
                  rmunitname = dataSetRMDetails.Tables[0].Rows[0]["unit_name"].ToString();
                  rmstatename = dataSetRMDetails.Tables[0].Rows[0]["state"].ToString();
                  log.Error("Android -  RM_Employee_Details_Submit CM Call:- insert into pay_rm_emp_details (comp_code,client_code,unit_code,rm_code,rm_name,emp_name,father_name,relation,designation,level,date_of_birth,gender,email_id,joining_date,present_address,state_name,city,pin_code,mob_no2,adhar_no,pan_number,nationality,bank_holder_name,bank_name,bank_ac_no,IFSC_code,nominee_name,nominee_relation,nominee_birth_date,qualification1,year_of_passing1,send_link_by,zonal_code,cluster_code,rm_emp_code,rm_emp_name,rm_unit_code,rm_unit_name,last_updated,qualification2,year_of_passing2,qualification3,year_of_passing3)  select comp_code,client_code,'" + rmunitcode + "','" + rmemployeecode + "','" + rmemployeename + "','" + emp_Name + "','" + father_name + "','" + relation + "',case '" + emp_designation + "' when 'Sales Officer' then 'SO' when 'Junior Sales Officer' then 'JSO' when 'Health Associate' then 'HA' else '' end as 'designation','" + emp_level + "','" + dob + "','" + gender + "','" + emp_emailid + "',str_to_date('" + jod + "','%d/%m/%Y'),'" + presentAddress + "','" + stateName + "','" + city + "','" + pinCode + "','" + emp_mobileno + "','" + adharcard + "','" + panCard + "','" + nationality + "','" + bankHolderName + "','" + bankName + "','" + bankAcNo + "','" + IFSCCode + "','" + nomineeName + "','" + nomineeRelation + "','" + nomineeBirthDate + "','" + qualification1 + "', '" + yearOfPassing1 + "', 'CM','" + zoneName + "','" + rmEmpCode + "','" + rmemployeecode + "','" + rmemployeename + "','" + rmunitcode + "','" + rmunitname + "',now(),'" + qualification2 + "', '" + yearOfPassing2 + "','" + qualification3 + "', '" + yearOfPassing3 + "'  from pay_cluster_details where cluster_code='" + rmEmpCode + "';select max(id) from pay_rm_emp_details;");
                  id = d.getsinglestring("insert into pay_rm_emp_details (comp_code,client_code,unit_code,rm_code,rm_name,emp_name,father_name,relation,designation,level,date_of_birth,gender,email_id,joining_date,present_address,state_name,city,pin_code,mob_no2,adhar_no,pan_number,nationality,bank_holder_name,bank_name,bank_ac_no,IFSC_code,nominee_name,nominee_relation,nominee_birth_date,qualification1,year_of_passing1,send_link_by,zonal_code,cluster_code,rm_emp_code,rm_emp_name,rm_unit_code,rm_unit_name,last_updated,qualification2,year_of_passing2,qualification3,year_of_passing3)  select comp_code,client_code,'" + rmunitcode + "','" + rmemployeecode + "','" + rmemployeename + "','" + emp_Name + "','" + father_name + "','" + relation + "',case '" + emp_designation + "' when 'Sales Officer' then 'SO' when 'Junior Sales Officer' then 'JSO' when 'Health Associate' then 'HA' else '' end as 'designation','" + emp_level + "','" + dob + "','" + gender + "','" + emp_emailid + "',str_to_date('" + jod + "','%d/%m/%Y'),'" + presentAddress + "','" + stateName + "','" + city + "','" + pinCode + "','" + emp_mobileno + "','" + adharcard + "','" + panCard + "','" + nationality + "','" + bankHolderName + "','" + bankName + "','" + bankAcNo + "','" + IFSCCode + "','" + nomineeName + "','" + nomineeRelation + "','" + nomineeBirthDate + "','" + qualification1 + "', '" + yearOfPassing1 + "', 'CM','" + zoneName + "','" + rmEmpCode + "','" + rmemployeecode + "','" + rmemployeename + "','" + rmunitcode + "','" + rmunitname + "',now(),'" + qualification2 + "', '" + yearOfPassing2 + "','" + qualification3 + "', '" + yearOfPassing3 + "'  from pay_cluster_details where cluster_code='" + rmEmpCode + "';select max(id) from pay_rm_emp_details;");

              }
              else if (rmEmpCode.Substring(0, 4).ToString() == "7777")
              {
                  DataSet dataSetRMDetails = d.getData("select pay_employee_master.emp_name,pay_employee_master.emp_code,rm_code,rm_name,pay_employee_master.cluster_code,zone_name,state, pay_employee_master.unit_code,unit_name from pay_employee_master inner join pay_cluster_details on pay_employee_master.comp_code=pay_cluster_details.comp_code and pay_employee_master.cluster_code=pay_cluster_details.cluster_code inner join pay_rm_details on pay_employee_master.comp_code=pay_rm_details.comp_code and pay_employee_master.rm_code=pay_rm_details.emp_code where pay_employee_master.emp_code='" + rmEmpCode + "'");
                  rmemployeecode = dataSetRMDetails.Tables[0].Rows[0]["rm_code"].ToString();
                  rmemployeename = dataSetRMDetails.Tables[0].Rows[0]["rm_name"].ToString();
                  rmunitcode = dataSetRMDetails.Tables[0].Rows[0]["unit_code"].ToString();
                  rmunitname = dataSetRMDetails.Tables[0].Rows[0]["unit_name"].ToString();
                  rmstatename = dataSetRMDetails.Tables[0].Rows[0]["state"].ToString();
                  zoneName = dataSetRMDetails.Tables[0].Rows[0]["zone_name"].ToString();
                  clustercode = dataSetRMDetails.Tables[0].Rows[0]["cluster_code"].ToString();
                  sojsoemployeecode = dataSetRMDetails.Tables[0].Rows[0]["emp_code"].ToString();
                  sojsoemployeename = dataSetRMDetails.Tables[0].Rows[0]["emp_name"].ToString();

                  //id = d.getsinglestring("insert into pay_rm_emp_details(comp_code,client_code,emp_name,mob_no2,email_id,designation,level,rm_code,unit_code,send_link_by,state_name,last_updated,rm_name)  select comp_code,client_code,'" + emp_Name + "','" + emp_Mobileno + "','" + emp_Emailid + "',case '" + Designation + "' when 'Sales Officer' then 'SO' when 'Junior Sales Officer' then 'JSO' when 'Health Associate' then 'HA' else '' end as 'designation',case '" + Levels + "' when 'L1-1000' then 'L1' when 'L2-2000' then 'L2' when 'L3-3000' then 'L3' when 'L4-4000' then 'L4' else '' end as 'levels','" + rmEmpCode + "',unit_code,`GRADE_CODE`,`EMP_PERM_STATE`,now(),emp_name from pay_employee_master where emp_code='" + rmEmpCode + "';select max(id) from pay_rm_emp_details");
                  log.Error("Android -  RM_Employee_Details_Submit RM Call:- insert into pay_rm_emp_details (comp_code,client_code,unit_code,rm_code,rm_name,emp_name,father_name,relation,designation,level,date_of_birth,gender,email_id,joining_date,present_address,state_name,city,pin_code,mob_no2,adhar_no,pan_number,nationality,bank_holder_name,bank_name,bank_ac_no,IFSC_code,nominee_name,nominee_relation,nominee_birth_date,qualification1,year_of_passing1,send_link_by,zonal_code,cluster_code,rm_emp_code,rm_emp_name,rm_unit_code,rm_unit_name,so_jso_code,so_jso_name,last_updated,qualification2,year_of_passing2,qualification3,year_of_passing3)  select comp_code,client_code,unit_code,'" + rmEmpCode + "',emp_name,'" + emp_Name + "','" + father_name + "','" + relation + "',case '" + emp_designation + "' when 'Sales Officer' then 'SO' when 'Junior Sales Officer' then 'JSO' when 'Health Associate' then 'HA' else '' end as 'designation','" + emp_level + "','" + dob + "','" + gender + "','" + emp_emailid + "',str_to_date('" + jod + "','%d/%m/%Y'),'" + presentAddress + "','" + stateName + "','" + city + "','" + pinCode + "','" + emp_mobileno + "','" + adharcard + "','" + panCard + "','" + nationality + "','" + bankHolderName + "','" + bankName + "','" + bankAcNo + "','" + IFSCCode + "','" + nomineeName + "','" + nomineeRelation + "','" + nomineeBirthDate + "','" + qualification1 + "', '" + yearOfPassing1 + "', GRADE_CODE,'" + zoneName + "','" + clustercode + "','" + rmemployeecode + "','" + rmemployeename + "','" + rmunitcode + "','" + rmunitname + "','" + sojsoemployeecode + "','" + sojsoemployeename + "',now(),'" + qualification2 + "', '" + yearOfPassing2 + "','" + qualification3 + "', '" + yearOfPassing3 + "'  from pay_employee_master where emp_code='" + rmEmpCode + "';select max(id) from pay_rm_emp_details;");
                  id = d.getsinglestring("insert into pay_rm_emp_details (comp_code,client_code,unit_code,rm_code,rm_name,emp_name,father_name,relation,designation,level,date_of_birth,gender,email_id,joining_date,present_address,state_name,city,pin_code,mob_no2,adhar_no,pan_number,nationality,bank_holder_name,bank_name,bank_ac_no,IFSC_code,nominee_name,nominee_relation,nominee_birth_date,qualification1,year_of_passing1,send_link_by,zonal_code,cluster_code,rm_emp_code,rm_emp_name,rm_unit_code,rm_unit_name,so_jso_code,so_jso_name,last_updated,qualification2,year_of_passing2,qualification3,year_of_passing3)  select comp_code,client_code,unit_code,'" + rmemployeecode + "','" + rmemployeename + "','" + emp_Name + "','" + father_name + "','" + relation + "',case '" + emp_designation + "' when 'Sales Officer' then 'SO' when 'Junior Sales Officer' then 'JSO' when 'Health Associate' then 'HA' else '' end as 'designation','" + emp_level + "','" + dob + "','" + gender + "','" + emp_emailid + "',str_to_date('" + jod + "','%d/%m/%Y'),'" + presentAddress + "','" + stateName + "','" + city + "','" + pinCode + "','" + emp_mobileno + "','" + adharcard + "','" + panCard + "','" + nationality + "','" + bankHolderName + "','" + bankName + "','" + bankAcNo + "','" + IFSCCode + "','" + nomineeName + "','" + nomineeRelation + "','" + nomineeBirthDate + "','" + qualification1 + "', '" + yearOfPassing1 + "', GRADE_CODE,'" + zoneName + "','" + clustercode + "','" + rmemployeecode + "','" + rmemployeename + "','" + rmunitcode + "','" + rmunitname + "','" + sojsoemployeecode + "','" + sojsoemployeename + "',now(),'" + qualification2 + "', '" + yearOfPassing2 + "','" + qualification3 + "', '" + yearOfPassing3 + "'  from pay_employee_master where emp_code='" + rmEmpCode + "';select max(id) from pay_rm_emp_details;");

              }
              // 15-05-2021 commend id
              //id = d.getsinglestring("insert into pay_rm_emp_details (comp_code,client_code,unit_code,rm_code,rm_name,emp_name,father_name,relation,designation,level,date_of_birth,gender,email_id,joining_date,present_address,state_name,city,pin_code,mob_no2,adhar_no,pan_number,nationality,bank_holder_name,bank_name,bank_ac_no,IFSC_code,nominee_name,nominee_relation,nominee_birth_date,qualification1,year_of_passing1,send_link_by)  select comp_code,client_code,unit_code,'" + rmEmpCode + "',emp_name,'" + emp_Name + "','" + father_name + "','" + relation + "',case '" + emp_designation + "' when 'Sales Officer' then 'SO' when 'Junior Sales Officer' then 'JSO' when 'Health Associate' then 'HA' else '' end as 'designation','" + emp_level + "','" + dob + "','" + gender + "','" + emp_emailid + "',str_to_date('" + jod + "','%d/%m/%Y'),'" + presentAddress + "','" + stateName + "','" + city + "','" + pinCode + "','" + emp_mobileno + "','" + adharcard + "','" + panCard + "','" + nationality + "','" + bankHolderName + "','" + bankName + "','" + bankAcNo + "','" + IFSCCode + "','" + nomineeName + "','" + nomineeRelation + "','" + nomineeBirthDate + "','" + qualification1 + "', '" + yearOfPassing1 + "', GRADE_CODE from pay_employee_master where emp_code='" + rmEmpCode + "';select max(id) from pay_rm_emp_details;");
              
              if (txtemp ==  "empReuirement_emp")
              {
                  byte[] imageBytes = Convert.FromBase64String(originalPhoto);
                  // Convert byte[] to Image
                  using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                  {
                      image = Image.FromStream(ms, true);
                      //question_path_1 = id + "_01.png";
                      question_path_1 = id + "_01.jpg";
                      image.Save(HttpContext.Current.Server.MapPath("~/EMP_Images/") + question_path_1, image.RawFormat);
                      //folder location changes
                     // image.Save(FolderDetails.new_employee_requirement_document + question_path_1, image.RawFormat);
                      d.operation("UPDATE pay_rm_emp_details SET original_photo = '" + question_path_1 + "' where id = " + id);
                      log.Error("Android - Finally empReuirement_adharcard  photo save Sucessfull ....");
                  }
              }
              if (txtadharcard == "empReuirement_adharcard")
              {
                  byte[] imageBytes = Convert.FromBase64String(originalAdharCard);
                  // Convert byte[] to Image
                  using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                  {
                      image = Image.FromStream(ms, true);
                      question_path_2 = id + "_02.png";
                      image.Save(HttpContext.Current.Server.MapPath("~/EMP_Images/") + question_path_2, image.RawFormat);
                      //folder location changes
                      //image.Save(FolderDetails.new_employee_requirement_document + question_path_2, image.RawFormat);
                      d.operation("UPDATE pay_rm_emp_details SET original_adhar_card = '" + question_path_2 + "' where id = " + id);
                      log.Error("Android - Finally empReuirement_emp photo save Sucessfull ....");
                  }
              }
              if (txtpancard == "empReuirement_pancard")
              {
                  byte[] imageBytes = Convert.FromBase64String(originalPanCard);
                  // Convert byte[] to Image
                  using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                  {
                      image = Image.FromStream(ms, true);
                      question_path_3 = id + "_03.png";
                      image.Save(HttpContext.Current.Server.MapPath("~/EMP_Images/") + question_path_3, image.RawFormat);

                      //folder location changes
                      //image.Save(FolderDetails.new_employee_requirement_document + question_path_3, image.RawFormat);
                      d.operation("UPDATE pay_rm_emp_details SET EMP_ADHAR_PAN = '" + question_path_3 + "' where id = " + id);
                      log.Error("Android - Finally empReuirement_policeverification  photo save Sucessfull ....");
                  }
              }
              if (txtbankbook == "empReuirement_bankbook")
              {
                  byte[] imageBytes = Convert.FromBase64String(originalBankPassbook);
                  // Convert byte[] to Image
                  using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                  {
                      image = Image.FromStream(ms, true);
                      question_path_4 = id + "_04.png";
                      image.Save(HttpContext.Current.Server.MapPath("~/EMP_Images/") + question_path_4, image.RawFormat);

                      //folder location changes
                      //image.Save(FolderDetails.new_employee_requirement_document + question_path_4, image.RawFormat);
                      d.operation("UPDATE pay_rm_emp_details SET bank_passbook = '" + question_path_4 + "' where id = " + id);
                      log.Error("Android - Finally empReuirement_bankbook 4  photo save Sucessfull ....");
                  }
              }
              if (txteducationproof == "education_proof")
              {
                  byte[] imageBytes = Convert.FromBase64String(originaleducationproof);
                  // Convert byte[] to Image
                  using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                  {
                      image = Image.FromStream(ms, true);
                      question_path_5 = id + "_05.png";
                      image.Save(HttpContext.Current.Server.MapPath("~/EMP_Images/") + question_path_5, image.RawFormat);

                      //folder location changes
                      //image.Save(FolderDetails.new_employee_requirement_document + question_path_4, image.RawFormat);
                      d.operation("UPDATE pay_rm_emp_details SET other1 = '" + question_path_5 + "' where id = " + id);
                      log.Error("Android - Finally other1 5  photo save Sucessfull ....");
                  }
              }
              if (txtother2 == "other2")
              {
                  byte[] imageBytes = Convert.FromBase64String(originalother2);
                  // Convert byte[] to Image
                  using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                  {
                      image = Image.FromStream(ms, true);
                      question_path_6 = id + "_06.png";
                      image.Save(HttpContext.Current.Server.MapPath("~/EMP_Images/") + question_path_6, image.RawFormat);

                      //folder location changes
                      //image.Save(FolderDetails.new_employee_requirement_document + question_path_4, image.RawFormat);
                      d.operation("UPDATE pay_rm_emp_details SET other2 = '" + question_path_6 + "' where id = " + id);
                      log.Error("Android - Finally other2 6  photo save Sucessfull ....");
                  }
              }
              if (txtother3 == "other3")
              {
                  byte[] imageBytes = Convert.FromBase64String(originalother3);
                  // Convert byte[] to Image
                  using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                  {
                      image = Image.FromStream(ms, true);
                      question_path_7 = id + "_07.png";
                      image.Save(HttpContext.Current.Server.MapPath("~/EMP_Images/") + question_path_7, image.RawFormat);

                      //folder location changes
                      //image.Save(FolderDetails.new_employee_requirement_document + question_path_4, image.RawFormat);
                      d.operation("UPDATE pay_rm_emp_details SET other3 = '" + question_path_7 + "' where id = " + id);
                      log.Error("Android - Finally other3 7  photo save Sucessfull ....");
                  }
              }
              if (txtother4 == "other4")
              {
                  byte[] imageBytes = Convert.FromBase64String(originalother4);
                  // Convert byte[] to Image
                  using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                  {
                      image = Image.FromStream(ms, true);
                      question_path_8 = id + "_08.png";
                      image.Save(HttpContext.Current.Server.MapPath("~/EMP_Images/") + question_path_8, image.RawFormat);

                      //folder location changes
                      //image.Save(FolderDetails.new_employee_requirement_document + question_path_4, image.RawFormat);
                      d.operation("UPDATE pay_rm_emp_details SET other4 = '" + question_path_8 + "' where id = " + id);
                      log.Error("Android - Finally other4 8  photo save Sucessfull ....");
                  }
              }

             // log.Error("Line Number : " + "insert into pay_new_employee_requirement (comp_code,client_name,unit_name,grade,supervisor_code,new_employee_name,father_name,dob,gender,doj,blood_group,working_hours,address,mobile_no,bank_holder_name,account_no,branch_name,ifsc_code,adhar_no,adharcard_imgpath,employee_imgpath,police_imgpath,bank_imgpath,moveto_employeemaster,cur_date) values ((select comp_code from pay_client_master where client_code='" + client_code + "'),'" + client_code + "','" + unit_code + "','" + grade_name + "','" + emp_code + "','" + employee_name + "','" + father_name + "','" + dob + "','" + gender + "','" + doj + "','" + blood_group + "','" + working_hours + "','" + address + "','" + mobile_no + "','" + bank_holder_name + "','" + account_no + "','" + branch_name + "','" + ifsc_code + "','" + adhar_no + "','" + question_path_1 + "','" + question_path_2 + "','" + question_path_3 + "','" + question_path_4 + "','0',DATE_ADD(now(),INTERVAL 330 MINUTE))");
              // d.operation("insert into pay_new_employee_requirement (comp_code,client_name,unit_name,grade,supervisor_code,new_employee_name,father_name,dob,gender,doj,blood_group,working_hours,address,mobile_no,bank_holder_name,account_no,branch_name,ifsc_code,adhar_no,adharcard_imgpath,employee_imgpath,police_imgpath,bank_imgpath,moveto_employeemaster,cur_date) values ((select comp_code from pay_client_master where client_code='" + client_code + "'),'" + client_code + "','" + unit_code + "','" + grade_name + "','" + emp_code + "','" + employee_name + "','" + father_name + "','" + dob + "','" + gender + "','" + doj + "','" + blood_group + "','" + working_hours + "','" + address + "','" + mobile_no + "','" + bank_holder_name + "','" + account_no + "','" + branch_name + "','" + ifsc_code + "','" + adhar_no + "','" + question_path_1 + "','" + question_path_2 + "','" + question_path_3 + "','" + question_path_4 + "','0',now())");

              //time zone changes
             // d.operation("insert into pay_new_employee_requirement (comp_code,client_name,unit_name,grade,supervisor_code,new_employee_name,father_name,dob,gender,doj,blood_group,working_hours,address,mobile_no,bank_holder_name,account_no,branch_name,ifsc_code,adhar_no,adharcard_imgpath,employee_imgpath,police_imgpath,bank_imgpath,moveto_employeemaster,cur_date) values ((select comp_code from pay_client_master where client_code='" + client_code + "'),'" + client_code + "','" + unit_code + "','" + grade_name + "','" + emp_code + "','" + employee_name + "','" + father_name + "','" + dob + "','" + gender + "','" + doj + "','" + blood_group + "','" + working_hours + "','" + address + "','" + mobile_no + "','" + bank_holder_name + "','" + account_no + "','" + branch_name + "','" + ifsc_code + "','" + adhar_no + "','" + question_path_1 + "','" + question_path_2 + "','" + question_path_3 + "','" + question_path_4 + "','0',now())");
              //  string maxid = d.getsinglestring("insert into pay_new_employee_requirement (comp_code,client_name,unit_name,grade,supervisor_code,new_employee_name,father_name,dob,gender,doj,blood_group,working_hours,address,mobile_no,bank_holder_name,account_no,branch_name,ifsc_code,adhar_no,adharcard_imgpath,employee_imgpath,police_imgpath,bank_imgpath,moveto_employeemaster,cur_date) values ((select comp_code from pay_client_master where client_code='" + client_code + "'),'" + client_code + "','" + unit_code + "','" + grade_name + "','" + emp_code + "','" + employee_name + "','" + father_name + "','" + dob + "','" + gender + "','" + doj + "','" + blood_group + "','" + working_hours + "','" + address + "','" + mobile_no + "','" + bank_holder_name + "','" + account_no + "','" + branch_name + "','" + ifsc_code + "','" + adhar_no + "','" + question_path_1 + "','" + question_path_2 + "','" + question_path_3 + "','" + question_path_4 + "','0',now());select max(id)+1 from pay_new_employee_requirement;");

          }
          catch (Exception error_geolocation)
          {
              log.Error(error_geolocation.Message);
              log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_geolocation, true).GetFrame(0).GetFileLineNumber());

          }
          finally
          {
              log.Error("Android - Finally Employee Insert_pay_rm_emp_details ....");
          }

}


  //---- Get ZM State Name List ---//
  public DataTable GetZMStateList()
  {
      DataTable userDetailsTable = new DataTable();

      userDetailsTable.Columns.Add(new DataColumn("STATE_NAME", typeof(String)));
      userDetailsTable.Columns.Add(new DataColumn("STATE_CODE", typeof(String)));

      try
      {

          log.Info("Android - Inside GetStateList..");
          string query = "SELECT distinct STATE_NAME,STATE_CODE FROM pay_state_master ORDER BY STATE_NAME";
          MySqlCommand command = new MySqlCommand(query, d.con);
          d.con.Open();
          MySqlDataReader reader = command.ExecuteReader();
          if (reader.HasRows)
          {
              while (reader.Read())
              {
                  userDetailsTable.Rows.Add(reader["STATE_NAME"].ToString(), reader["STATE_CODE"].ToString());
              }
          }

          reader.Close();
          d.con.Close();
      }
      catch (Exception error_leave_details)
      {
          log.Error(error_leave_details.Message);
          log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
      }
      finally
      {
          d.con.Close();
          log.Error("Android - Finally GetStateList....");
      }
      return userDetailsTable;

  }

  //---- Get ZM State Name List ---//
  public DataTable GetCMUnderRMList(string emp_code)
  {
      DataTable userDetailsTable = new DataTable();

      userDetailsTable.Columns.Add(new DataColumn("Login_id", typeof(String)));
      userDetailsTable.Columns.Add(new DataColumn("user_name", typeof(String)));

      try
      {

          log.Info("Android - Inside GetCMUnderRMList..");
          string query = " select Login_id,user_name from pay_user_master where  `zone_region`='" + emp_code + "' and flag!='L'";
          MySqlCommand command = new MySqlCommand(query, d.con);
          d.con.Open();
          MySqlDataReader reader = command.ExecuteReader();
          if (reader.HasRows)
          {
              while (reader.Read())
              {
                  userDetailsTable.Rows.Add(reader["Login_id"].ToString(), reader["user_name"].ToString());
              }
          }

          reader.Close();
          d.con.Close();
      }
      catch (Exception error_leave_details)
      {
          log.Error(error_leave_details.Message);
          log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
      }
      finally
      {
          d.con.Close();
          log.Error("Android - Finally GetCMUnderRMList....");
      }
      return userDetailsTable;

  }

    // ------- VIN Employee visitor report details form submit ---//
  public void insertVIN_VisitorReportDetails(string vin_emp_code, string typeofvisitor, string empName, string empMobileNo, string comments, string imagebitmap, string stateName, string districtName, string talukaName, string villageName, string selectdate, string emp_latitude, string emp_longitude,string emp_address)
 {
     
    log.Error("Android - Inside insertVIN_VisitorReportDetails");

    if (!Directory.Exists(HttpContext.Current.Server.MapPath("~/VIN_VisitorReportDetails/")))
    {
        Directory.CreateDirectory(HttpContext.Current.Server.MapPath("~/VIN_VisitorReportDetails/"));
    }

    try
    {
         Image image = null;
         string imagePath = "";
         string id="";
         log.Error("Android -  insertVIN_VisitorReportDetails VIN Call:- INSERT INTO pay_prospect_meet (comp_code, client_code, unit_code,`branch_name`,`emp_code`,`emp_name`,`type_visitor`,`visitor_name`,`mobile_no`,`state_name`,`district`,`taluka`,`village_name`,`comment`,`prospect_date`,latitude ,longitude, current_address)SELECT`pay_employee_master`.`comp_code`,`pay_employee_master`.`client_code`,`pay_employee_master`.`unit_code`,`unit_name`,`emp_code`,`emp_name`,'" + typeofvisitor + "','" + empName + "','" + empMobileNo + "','" + stateName + "','" + districtName + "','" + talukaName + "','" + villageName + "','" + comments + "','" + selectdate + "','"+emp_latitude+"','"+emp_longitude+"','"+emp_address+"' FROM  `pay_employee_master` INNER JOIN `pay_unit_master` ON `pay_employee_master`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_employee_master`.`unit_code` = `pay_unit_master`.`unit_code` WHERE pay_employee_master.`emp_code` = '" + vin_emp_code + "';SELECT MAX(`id`) FROM `pay_prospect_meet`;");

         id = d.getsinglestring("INSERT INTO pay_prospect_meet (comp_code, client_code, unit_code,`branch_name`,`emp_code`,`emp_name`,`type_visitor`,`visitor_name`,`mobile_no`,`state_name`,`district`,`taluka`,`village_name`,`comment`,`prospect_date`,latitude ,longitude, current_address)SELECT`pay_employee_master`.`comp_code`,`pay_employee_master`.`client_code`,`pay_employee_master`.`unit_code`,`unit_name`,`emp_code`,`emp_name`,'" + typeofvisitor + "','" + empName + "','" + empMobileNo + "','" + stateName + "','" + districtName + "','" + talukaName + "','" + villageName + "','" + comments + "','" + selectdate + "','" + emp_latitude + "','" + emp_longitude + "','" + emp_address + "' FROM  `pay_employee_master` INNER JOIN `pay_unit_master` ON `pay_employee_master`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_employee_master`.`unit_code` = `pay_unit_master`.`unit_code` WHERE pay_employee_master.`emp_code` = '" + vin_emp_code + "';SELECT MAX(`id`) FROM `pay_prospect_meet`;");


        byte[] imageBytes = Convert.FromBase64String(imagebitmap);
        // Convert byte[] to Image
        using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
        {
            image = Image.FromStream(ms, true);
            imagePath = vin_emp_code + "_"+id+".png";
            image.Save(HttpContext.Current.Server.MapPath("~/VIN_VisitorReportDetails/") + imagePath, image.RawFormat);
            d.operation("UPDATE pay_prospect_meet SET `image_path_prospect` = '" + imagePath + "' where id = " + id);
            log.Error("Android - image save insertVIN_VisitorReportDetails ....");
        }

        }
        catch (Exception ee)
        {

        log.Error("Android - Error msg insertVIN_VisitorReportDetails ...."+ee);
    }
    
 }

// ------ VIN Business Report Details ----//
 public void insertVIN_BusinessReportDetails(string vin_emp_code, string agent_name, string agent_code, string motorProductType, string motorPolicyno, string motorPremiumrs, string healthProductType, string healthPolicyno, string healthPremiumrs, string otherProductType, string otherPolicyno, string otherPremiumrs)
 {

     log.Error("Android - Inside insertVIN_BusinessReportDetails");
     string id = "";

     try
     {

         log.Error("Android -  insertVIN_BusinessReportDetails VIN Call:- insert into pay_vin_business_form(comp_code,client_code,client_name,unit_code,unit_name,emp_code,emp_name,agent_name,agent_code,product_motor,no_policy_motor,primium_motor,lastupdate,branch_name,product_helth,no_policy_helth,primium_helth,product_other,no_policy_other,primium_other,state_name) select  pay_employee_master.comp_code,pay_employee_master.client_code,client_name,pay_employee_master.unit_code,unit_name,emp_code,emp_name,'" + agent_name + "','" + agent_code + "','" + motorProductType + "','" + motorPolicyno + "','" + motorPremiumrs + "',date(now()),unit_name,'" + healthProductType + "','" + healthPolicyno + "','" + healthPremiumrs + "','" + otherProductType + "','" + otherPolicyno + "','" + otherPremiumrs + "', pay_unit_master.STATE_NAME from pay_employee_master inner join pay_client_master on pay_employee_master.comp_code=pay_client_master.comp_code and pay_employee_master.client_code=pay_client_master.client_code inner join pay_unit_master on pay_employee_master.comp_code=pay_unit_master.comp_code and pay_employee_master.unit_code=pay_unit_master.unit_code  where emp_code='" + vin_emp_code + "';");

         id = d.getsinglestring("insert into pay_vin_business_form(comp_code,client_code,client_name,unit_code,unit_name,emp_code,emp_name,agent_name,agent_code,product_motor,no_policy_motor,primium_motor,lastupdate,branch_name,product_helth,no_policy_helth,primium_helth,product_other,no_policy_other,primium_other,state_name) select  pay_employee_master.comp_code,pay_employee_master.client_code,client_name,pay_employee_master.unit_code,unit_name,emp_code,emp_name,'" + agent_name + "','" + agent_code + "','" + motorProductType + "','" + motorPolicyno + "','" + motorPremiumrs + "',date(now()),unit_name,'" + healthProductType + "','" + healthPolicyno + "','" + healthPremiumrs + "','" + otherProductType + "','" + otherPolicyno + "','" + otherPremiumrs + "', pay_unit_master.STATE_NAME from pay_employee_master inner join pay_client_master on pay_employee_master.comp_code=pay_client_master.comp_code and pay_employee_master.client_code=pay_client_master.client_code inner join pay_unit_master on pay_employee_master.comp_code=pay_unit_master.comp_code and pay_employee_master.unit_code=pay_unit_master.unit_code  where emp_code='" + vin_emp_code + "';");

     }
     catch (Exception ee)
     {

         log.Error("Android - Error msg insertVIN_BusinessReportDetails ...." + ee);
     }

 }

 // ------- VIN Employee visitor  Document Collection page insert ---//
 public void insertVIN_DocumentCollection(string vin_emp_code, string typeofvisitor, string empName, string empMobileNo,string applicationNo, string comments, string stateName, string districtName, string talukaName, string villageName, string selectdate)
 {

     log.Error("Android - Inside insertVIN_DocumentCollection");

     try
     {
         string id = "";
         log.Error("Android -  insertVIN_DocumentCollection VIN Call:- INSERT INTO `pay_document_collection` (`comp_code`, `client_code`, `unit_code`, `branch_name`, `emp_code`, `emp_name`, `type_visitor`, agent_name, `mobile_no`,`application_no`,`state_name`, `district`, `taluka`, `village_name`, `comment`, `document_date`) SELECT `pay_employee_master`.`comp_code`, `pay_employee_master`.`client_code`, `pay_employee_master`.`unit_code`, `unit_name`, `emp_code`, `emp_name`, '" + typeofvisitor + "','" + empName + "','" + empMobileNo + "','" + applicationNo + "','" + stateName + "','" + districtName + "','" + talukaName + "','" + villageName + "','" + comments + "','" + selectdate + "'  FROM `pay_employee_master` INNER JOIN `pay_unit_master` ON `pay_employee_master`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_employee_master`.`unit_code` = `pay_unit_master`.`unit_code` WHERE pay_employee_master.`emp_code` = '" + vin_emp_code + "';");

         id = d.getsinglestring("INSERT INTO `pay_document_collection` (`comp_code`, `client_code`, `unit_code`, `branch_name`, `emp_code`, `emp_name`, `type_visitor`, agent_name, `mobile_no`,`application_no`,`state_name`, `district`, `taluka`, `village_name`, `comment`, `document_date`) SELECT `pay_employee_master`.`comp_code`, `pay_employee_master`.`client_code`, `pay_employee_master`.`unit_code`, `unit_name`, `emp_code`, `emp_name`, '" + typeofvisitor + "','" + empName + "','" + empMobileNo + "','" + applicationNo + "','" + stateName + "','" + districtName + "','" + talukaName + "','" + villageName + "','" + comments + "','" + selectdate + "'  FROM `pay_employee_master` INNER JOIN `pay_unit_master` ON `pay_employee_master`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_employee_master`.`unit_code` = `pay_unit_master`.`unit_code` WHERE pay_employee_master.`emp_code` = '" + vin_emp_code + "';");

     }
     catch (Exception ee)
     {

         log.Error("Android - Error msg insertVIN_DocumentCollection ...." + ee);
     }

 }

 // ------- VIN Employee visitor License Creation form insert ---//
 public void insertVIN_LicenseCreation(string vin_emp_code, string typeofvisitor, string empName, string empMobileNo, string applicationNo,
     string comments, string stateName, string districtName, string talukaName, string villageName, string selectdate, string licenseApplicable, 
     string licenseNumber, string licenseReason)
 {

     log.Error("Android - Inside insertVIN_LicenseCreation");

     try
     {
         string id = "";
         log.Error("Android -  insertVIN_LicenseCreation VIN Call:- INSERT INTO pay_license_creation (comp_code,client_code,unit_code,branch_name,emp_code,emp_name,type_visitor,agent_name,mobile_no,state_name,district,taluka,village_name,comment_license,license_date,application_no,license_applicable,license_number,license_reason) SELECT pay_employee_master.comp_code, pay_employee_master.client_code, pay_employee_master.unit_code, `unit_name`, `emp_code`, `emp_name`, '" + typeofvisitor + "','" + empName + "','" + empMobileNo + "','" + stateName + "','" + districtName + "','" + talukaName + "','" + villageName + "','" + comments + "','" + selectdate + "','" + applicationNo + "','" + licenseApplicable + "','" + licenseNumber + "','" + licenseReason + "'  FROM `pay_employee_master` INNER JOIN `pay_unit_master` ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code WHERE pay_employee_master.emp_code = '" + vin_emp_code + "';");

         id = d.getsinglestring("INSERT INTO pay_license_creation (comp_code,client_code,unit_code,branch_name,emp_code,emp_name,type_visitor,agent_name,mobile_no,state_name,district,taluka,village_name,comment_license,license_date,application_no,license_applicable,license_number,license_reason) SELECT pay_employee_master.comp_code, pay_employee_master.client_code, pay_employee_master.unit_code, unit_name, emp_code, emp_name, '" + typeofvisitor + "','" + empName + "','" + empMobileNo + "','" + stateName + "','" + districtName + "','" + talukaName + "','" + villageName + "','" + comments + "','" + selectdate + "','" + applicationNo + "','" + licenseApplicable + "','" + licenseNumber + "','" + licenseReason + "'  FROM `pay_employee_master` INNER JOIN `pay_unit_master` ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code WHERE pay_employee_master.emp_code = '" + vin_emp_code + "';");

     }
     catch (Exception ee)
     {

         log.Error("Android - Error msg insertVIN_LicenseCreation ...." + ee);
     }

 }

    // Details Agent details vin employee wise
    public DataTable selectVINAgentDetails(string vin_emp_code)
    {

     DataTable userDetailsTable = new DataTable();

     userDetailsTable.Columns.Add(new DataColumn("agent_name", typeof(String)));
     userDetailsTable.Columns.Add(new DataColumn("mobile_no", typeof(String)));
     userDetailsTable.Columns.Add(new DataColumn("license_number", typeof(String)));

     try
     {

         log.Info("Android - Inside selectVINAgentDetails..");
         string query = "  select agent_name,mobile_no,license_number from pay_license_creation where emp_code='" + vin_emp_code + "'";
         MySqlCommand command = new MySqlCommand(query, d.con);
         d.con.Open();
         MySqlDataReader reader = command.ExecuteReader();
         if (reader.HasRows)
         {
             while (reader.Read())
             {
                 userDetailsTable.Rows.Add(reader["agent_name"].ToString(), reader["mobile_no"].ToString(), reader["license_number"].ToString());
             }
         }

         reader.Close();
         d.con.Close();
     }
     catch (Exception error_leave_details)
     {
         log.Error(error_leave_details.Message);
         log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
     }
     finally
     {
         d.con.Close();
         log.Error("Android - Finally selectVINAgentDetails....");
     }
     return userDetailsTable;

 }


 public string  checkVINAgentApplicationNo(string applicationNo)
 {
     string auth = "";
     //DataSet Application_No ;
     log.Info("Android - Inside checkVINAgentApplicationNo");
     try
     {
         DataSet Application_No = d.getData("select * from pay_document_collection where application_no='" + applicationNo + "'");
         
         if (Application_No.Tables[0].Rows.Count > 0)
         {
             auth = "Agent Application no already present";
             log.Error("Agent Application no already present !!!");
         }
         else
         {
             auth = "";
             log.Error("Agent Application no not present!!!");
         }
         
     }
     catch (Exception error_dept_details)
     {
         log.Error(error_dept_details.Message);
         log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_dept_details, true).GetFrame(0).GetFileLineNumber());
     }
     finally
     {
        
         log.Error("Android - Finally checkVINAgentApplicationNo....");
     }

     return auth;

 }
 public string checkVINAgentApplicationNo_license(string applicationNo)
 {
     string auth = "";
     //DataSet Application_No ;
     log.Info("Android - Inside checkVINAgentApplicationNo_license");
     try
     {
         DataSet Application_No = d.getData("select * from pay_license_creation where application_no='" + applicationNo + "'");

         if (Application_No.Tables[0].Rows.Count > 0)
         {
             auth = "Agent Application no already present";
             log.Error("Agent Application no already present !!!");
         }
         else
         {
             auth = "";
             log.Error("Agent Application no not present!!!");
         }

     }
     catch (Exception error_dept_details)
     {
         log.Error(error_dept_details.Message);
         log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_dept_details, true).GetFrame(0).GetFileLineNumber());
     }
     finally
     {

         log.Error("Android - Finally checkVINAgentApplicationNo_license....");
     }

     return auth;

 }

 public string checkVINAgentLicenseNo(string licenseNo)
 {
     string auth = "";
     log.Info("Android - Inside checkVINAgentLicenseNo");
     try
     {

         DataSet license_No = d.getData("SELECT * FROM pay_license_creation where license_number='" + licenseNo + "'");

         if (license_No.Tables[0].Rows.Count > 0)
         {
             auth = "Agent License no already present";
             log.Error("Agent License no already present !!!");
         }
         else
         {
             auth = "";
             log.Error("Agent License no not present !!!");
         }
        
     }
     catch (Exception error_dept_details)
     {
         log.Error(error_dept_details.Message);
         log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_dept_details, true).GetFrame(0).GetFileLineNumber());
     }
     finally
     {
         
         log.Error("Android - Finally checkVINAgentLicenseNo....");
     }

     return auth;

 }

    public static string GetSha256FromString(string strData)
    {
        var message = System.Text.Encoding.ASCII.GetBytes(strData);
        SHA256Managed hashString = new SHA256Managed();
        string hex = "";

        var hashValue = hashString.ComputeHash(message);
        foreach (byte x in hashValue)
        {
            hex += String.Format("{0:x2}", x);
        }
        return hex;
    }


    public Image Base64ToImage(string base64String, string emp_code, string verification, string currentdate2)
    {
        // Convert base 64 string to byte[]

        Image image = null;
        String currentdate = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
        if (verification == "police_verification_form")
        {
            byte[] imageBytes = Convert.FromBase64String(base64String);
            // Convert byte[] to Image
            using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
            {
                image = Image.FromStream(ms, true);
               // image.Save(HttpContext.Current.Server.MapPath("~/Temp_images/") + emp_code + "_22" + ".png", image.RawFormat);
                image.Save(FolderDetails.Temp_images + emp_code + "_22" + ".png", image.RawFormat);
                log.Error("Android - Finally police verification form upload  photo save Sucessfull ....");
            }
        }
        else if (verification == "adhar_card_upload")
        {
            byte[] imageBytes = Convert.FromBase64String(base64String);
            // Convert byte[] to Image
            using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
            {
                image = Image.FromStream(ms, true);
                image.Save(FolderDetails.Temp_images + emp_code + "_21" + ".png", image.RawFormat);
                log.Error("Android - Finally Aadhar card upload  photo save sucessfull ....");
            }
        }
        else if (verification == "Pan_card_upload")
        {
            byte[] imageBytes = Convert.FromBase64String(base64String);
            // Convert byte[] to Image
            using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
            {
                image = Image.FromStream(ms, true);
                image.Save(FolderDetails.Temp_images + emp_code + "_2" + ".png", image.RawFormat);
                log.Error("Android - Finally Pan card upload photo save sucessfull ....");
            }

        }
        else if (verification == "Employee_photo_upload")
        {
            byte[] imageBytes = Convert.FromBase64String(base64String);
            // Convert byte[] to Image
            using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
            {
                image = Image.FromStream(ms, true);
                image.Save(FolderDetails.Temp_images + emp_code + "_25" + ".png", image.RawFormat);
                log.Error("Android - Finally Employee Employee_photo_upload Photo upload  sucessfull ....");
            }

        }
        else if (verification == "Working_image")
        {
            byte[] imageBytes = Convert.FromBase64String(base64String);
            // Convert byte[] to Image
            using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
            {
                // runtime create coder code start
                //image = Image.FromStream(ms, true);
                ////image.Save(HttpContext.Current.Server.MapPath("~/attendance_images/") + emp_code + "_Working_" + currentdate2 + ".png", image.RawFormat);
                //log.Error("Android - Finally Employee Employee_photo_upload Photo upload  sucessfull ....");
                //image.Save(currentdate2, image.RawFormat);

                //log.Error("Android - Finally Employee Working_image photo save  sucessfull ...." + currentdate2);

                // runtime create coder code end 

                image = Image.FromStream(ms, true);
                image.Save(HttpContext.Current.Server.MapPath("~/attendance_images/") + emp_code + "_Working_" + currentdate2 + ".png", image.RawFormat);
                log.Error("Android - Finally Employee Working_image photo save  sucessfull ....");
            }

        }
        else if (verification == "Attendances_intime")
        {
           // String currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
            byte[] imageBytes = Convert.FromBase64String(base64String);
            // Convert byte[] to Image
            using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
            {
                image = Image.FromStream(ms, true);
                image.Save(HttpContext.Current.Server.MapPath("~/attendance_images/") + emp_code + "_Intime_" + currentdate2 + ".png", image.RawFormat);
               
                //image.Save( FolderDetails.attendance_images + emp_code + "_Intime_" + currentdate2 + ".png", image.RawFormat);
               
                log.Error("Android - Finally Employee Intime Attendances_intime photo save  sucessfull ....");

            }

        }
        else if (verification == "Attendances_outtime")
        {
           // String currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
            byte[] imageBytes = Convert.FromBase64String(base64String);
            // Convert byte[] to Image
            using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
            {
                image = Image.FromStream(ms, true);
                image.Save(HttpContext.Current.Server.MapPath("~/attendance_images/") + emp_code + "_Outtime_" + currentdate2 + ".png", image.RawFormat);
                
                //image.Save( FolderDetails.attendance_images + emp_code + "_Outtime_" + currentdate2 + ".png", image.RawFormat);
                
                log.Error("Android - Finally Employee Intime Attendance  sucessfull ....");

            }

        }
        else if (verification == "Attendances_cameraintime")
        {
            try
            {
                byte[] imageBytes = Convert.FromBase64String(base64String);
                // Convert byte[] to Image
                using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                {
                    image = Image.FromStream(ms, true);
                    image.Save(HttpContext.Current.Server.MapPath("~/attendance_images/") + emp_code + "_cameraIntime_" + currentdate2 + ".png", image.RawFormat);
                    
                    //image.Save(FolderDetails.attendance_images + emp_code + "_cameraIntime_" + currentdate2 + ".png", image.RawFormat);
                    
                    log.Error("Android - Finally Employee Intime Attendances_cameraintime photo save sucessfull ....");
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                log.Error("Line Number : " + new System.Diagnostics.StackTrace(ex, true).GetFrame(0).GetFileLineNumber());
            }
            finally
            {
                d.con.Close();
                log.Error("Android - Finally Attendances_cameraintime....");
            }

        }
        else if (verification == "Attendances_cameraouttime")
        {
            try
            {
                byte[] imageBytes = Convert.FromBase64String(base64String);
                // Convert byte[] to Image
                using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                {
                    image = Image.FromStream(ms, true);
                    image.Save(HttpContext.Current.Server.MapPath("~/attendance_images/") + emp_code + "_camerouttime_" + currentdate2 + ".png", image.RawFormat);
                   // image.Save(FolderDetails.attendance_images + emp_code + "_camerouttime_" + currentdate2 + ".png", image.RawFormat);
                   
                    String image_name = emp_code + "_camerouttime_" + currentdate2 + ".png";
                    d.operation("UPDATE pay_android_attendance_logs SET Camera_outtime_images='" + image_name + "' WHERE id IN (SELECT max(id) FROM (SELECT id FROM pay_android_attendance_logs WHERE emp_code='" + emp_code + "') as t)");
                    log.Info("Android - Employee Attendances_cameraouttime photo save Successfull ....");
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                log.Error("Line Number : " + new System.Diagnostics.StackTrace(ex, true).GetFrame(0).GetFileLineNumber());
            }
            finally
            {
                d.con.Close();
                log.Error("Android - Finally Attendances_cameraouttime ....");
            }
        }
        else if (verification == "Tab_Employee_Attendances_IntimeImage")
        {
            // String currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
            byte[] imageBytes = Convert.FromBase64String(base64String);
            // Convert byte[] to Image
            using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
            {
                image = Image.FromStream(ms, true);
               // image.Save(HttpContext.Current.Server.MapPath("~/tab_attendance_images/") + emp_code + "_Intime_" + currentdate2 + ".png", image.RawFormat);
               
               // image.Save(HttpContext.Current.Server.MapPath("~/tab_attendance_images/") +  currentdate2 , image.RawFormat);
                image.Save(FolderDetails.tab_attendance_images + currentdate2, image.RawFormat);
                
                log.Error("Android - Finally Tab_Employee_Attendances_IntimeImage  Attendances_intime photo save  sucessfull ....");

            }

        }
        else if (verification == "Tab_Employee_Attendances_OuttimeImage")
        {
            // String currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
            byte[] imageBytes = Convert.FromBase64String(base64String);
            // Convert byte[] to Image
            using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
            {
                image = Image.FromStream(ms, true);
                // image.Save(HttpContext.Current.Server.MapPath("~/tab_attendance_images/") + emp_code + "_Intime_" + currentdate2 + ".png", image.RawFormat);
               
               // image.Save(HttpContext.Current.Server.MapPath("~/tab_attendance_images/") + currentdate2, image.RawFormat);

                image.Save(FolderDetails.tab_attendance_images + currentdate2, image.RawFormat);
                log.Error("Android - Finally Tab_Employee_Attendances_IntimeImage  Attendances_intime photo save  sucessfull ....");

            }

        }
        else if (verification == "Fire_Extinguisher_image")
        {
            byte[] imageBytes = Convert.FromBase64String(base64String);
            // Convert byte[] to Image
            using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
            {
                image = Image.FromStream(ms, true);
               // image.Save(HttpContext.Current.Server.MapPath("~/fire_extinguisher_image/") + emp_code + "_Fire_Extinguisher_" + currentdate2 + ".png", image.RawFormat);
                image.Save( FolderDetails.fire_extinguisher_image + emp_code + "_Fire_Extinguisher_" + currentdate2 + ".png", image.RawFormat);
              
                log.Error("Android - Finally Employee Fire_Extinguisher_image photo save  sucessfull ....");
            }

        }


        return image;
    }
    
    int CountDay(int month, int year, int counter)
    {
        int NoOfSunday = 0;
        var firstDay = new DateTime(year, month, 1);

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

        int NumOfDay = DateTime.DaysInMonth(year, month);
        if (counter == 1)
        {
            return NumOfDay - NoOfSunday;
        }
        else
        { return NoOfSunday; }
    }

    private string chkday(string day)
    {
        if (day == "1") { return "01"; }
        else if (day == "2") { return "02"; }
        else if (day == "3") { return "03"; }
        else if (day == "4") { return "04"; }
        else if (day == "5") { return "05"; }
        else if (day == "6") { return "06"; }
        else if (day == "7") { return "07"; }
        else if (day == "8") { return "08"; }
        else if (day == "9") { return "09"; }
        return day;

    }





    public DataTable GetRM_Summary_Report1(string emp_code)
    {

        string notication = "";
        string query = "";
        string error_msg = "";
        string Message = "";


        DataTable userDetailsTable = new DataTable();
        DataTable userDetailsTable2 = new DataTable();


        userDetailsTable.Columns.Add(new DataColumn("rm_summary", typeof(Rmdetails)));
        userDetailsTable.Columns.Add(new DataColumn("Message", typeof(Rmdetails)));
        userDetailsTable2.Columns.Add(new DataColumn("Message", typeof(String)));
        userDetailsTable2.Columns.Add(new DataColumn("Notification", typeof(String)));
        try
        {
            if (emp_code != "")
            {

                int res1;
                log.Info("Android - Inside GetRM_Summary_Report1..");

                string comp_code = d.getsinglestring("select  comp_code from pay_rm_emp_details where rm_code='" + emp_code + "' order by id desc limit 1");



                // query = "SELECT rm_name,emp_name,mob_no2, IFNULL((SELECT case when r1.send_email_flag = '1' then 'Link Send' end as 'send_email_flag' from  pay_rm_emp_details r1   where comp_code = '"+comp_code+"' and r1.Id=rm.Id and send_email_flag = '1' and rejected_reason is null),0) as RM_Total_Link_Send,(select case when r2.send_email_flag = '4' then 'Offer Letter Send' end as 'send_email_flag' from  pay_rm_emp_details r2 where comp_code = '"+comp_code+"' and r2.Id=rm.Id and send_email_flag = '4') as RM_Offer_letter_Send,(select case when r3.send_email_flag = '3' then 'Offer Letter Accepted' end as 'send_email_flag' from  pay_rm_emp_details r3 where comp_code = '"+comp_code+"' and r3.Id=rm.id and send_email_flag = '3') as RM_Offer_Letter_Accepted,(select case when r4.send_email_flag = '1' then 'Offer Letter Rejected' end as 'send_email_flag' from  pay_rm_emp_details r4 where comp_code = '"+comp_code+"' and r4.Id=rm.id and send_email_flag = '1' and rejected_reason is not null) as RM_Offer_Letter_Rejected,(select case when send_email_flag != '1' then 'Joining Pending' when send_email_flag != '3' then 'Joining Pending'   end as 'send_email_flag' from  pay_rm_emp_details r5 where comp_code = '"+comp_code+"' and r5.Id=rm.id and (send_email_flag != '1' && send_email_flag != '3')) as RM_Joining_Pending,(select case when send_email_flag = '3' then 'Joining Completed' end as 'send_email_flag' from  pay_rm_emp_details r6 where comp_code = '"+comp_code+"' and r6.Id=rm.id and send_email_flag = '3')as RM_Joining_Completed,(select case when send_email_flag = '1' then 'KYC Rejected' end as 'send_email_flag' from  pay_rm_emp_details r7 where comp_code = '"+comp_code+"' and r7.Id=rm.id and send_email_flag = '1' and rejected_reason is not null) as RM_KYC_Rejected from  pay_rm_emp_details rm where rm.comp_code = '"+comp_code+"' and rm_code='"+emp_code+"' group by rm.Id ";
                //  query = "SELECT rm_name,emp_name,mob_no2,IFNULL((SELECT CASE WHEN r1.send_email_flag = '1' THEN 'Link Send' END AS 'send_email_flag' FROM pay_rm_emp_details r1 WHERE comp_code = '" + comp_code + "' AND r1.Id = rm.Id AND send_email_flag = '1' AND rejected_reason IS NULL),0) AS RM_Total_Link_Send,IFNULL((SELECT CASE WHEN r2.send_email_flag = '4' THEN 'Offer Letter Send' END AS 'send_email_flag' FROM pay_rm_emp_details r2 WHERE comp_code = '" + comp_code + "' AND r2.Id = rm.Id AND send_email_flag = '4' AND rejected_reason IS NULL),0) AS RM_Offer_letter_Send,IFNULL((SELECT CASE WHEN r3.send_email_flag = '3' THEN 'Offer Letter Accepted' END AS 'send_email_flag' FROM pay_rm_emp_details r3 WHERE comp_code = '" + comp_code + "'AND r3.Id = rm.id AND send_email_flag = '3' AND rejected_reason IS NULL),0) AS RM_Offer_Letter_Accepted,IFNULL((SELECT CASE WHEN r4.send_email_flag = '1' THEN 'Offer Letter Rejected' END AS 'send_email_flag' FROM pay_rm_emp_details r4 WHERE comp_code = '" + comp_code + "' AND r4.Id = rm.id AND send_email_flag = '1' AND rejected_reason IS NOT NULL),0) AS RM_Offer_Letter_Rejected,IFNULL((SELECT CASE WHEN send_email_flag != '1' THEN 'Joining Pending' WHEN send_email_flag != '3' THEN 'Joining Pending' END AS 'send_email_flag' FROM pay_rm_emp_details r5 WHERE comp_code = '" + comp_code + "' AND r5.Id = rm.id AND (send_email_flag != '1' && send_email_flag != '3' AND rejected_reason IS NULL)),0)AS RM_Joining_Pending,IFNULL((SELECT CASE WHEN send_email_flag = '3' THEN 'Joining Completed' END AS 'send_email_flag' FROM pay_rm_emp_details r6 WHERE comp_code = '" + comp_code + "' AND r6.Id = rm.id AND send_email_flag = '3' AND rejected_reason IS NULL), 0) AS RM_Joining_Completed,IFNULL((SELECT CASE WHEN send_email_flag = '1' THEN 'KYC Rejected' END AS 'send_email_flag' FROM pay_rm_emp_details r7 WHERE comp_code = '" + comp_code + "' AND r7.Id = rm.id AND send_email_flag = '1' AND rejected_reason IS NOT NULL),0) AS RM_KYC_Rejected FROM pay_rm_emp_details rm WHERE rm.comp_code = '" + comp_code + "' AND rm_code = '" + emp_code + "' GROUP BY rm.Id";

                //query = "SELECT rm_name,emp_name,mob_no2,IFNULL((SELECT CASE WHEN r1.send_email_flag = '1' THEN 'Link Send' END AS 'send_email_flag' FROM pay_rm_emp_details r1 WHERE comp_code = '" + comp_code + "' AND r1.Id = rm.Id AND send_email_flag = '1' AND rejected_reason IS NULL),0) AS RM_Total_Link_Send, IFNULL((SELECT case when rs.send_email_flag = '2' THEN 'Employee Data Uploaded'  END AS 'send_email_flag' FROM  pay_rm_emp_details rs  WHERE comp_code = '" + comp_code + "' AND rs.Id = rm.Id AND send_email_flag = '1' AND rejected_reason IS NULL),0)AS RM_Employee_Data_Upload, IFNULL((SELECT CASE WHEN r2.send_email_flag = '4' THEN 'Offer Letter Send'  END AS 'send_email_flag' FROM pay_rm_emp_details r2 WHERE comp_code = '" + comp_code + "' AND r2.Id = rm.Id AND send_email_flag = '4' AND rejected_reason IS NULL),0) AS RM_Offer_letter_Send,  IFNULL((SELECT CASE WHEN r3.send_email_flag = '3' THEN 'Offer Letter Accepted' END AS 'send_email_flag' FROM pay_rm_emp_details r3 WHERE comp_code = '" + comp_code + "' AND r3.Id = rm.id AND send_email_flag = '3' AND rejected_reason IS NULL),0) AS RM_Offer_Letter_Accepted,IFNULL((SELECT CASE WHEN r4.send_email_flag = '1' THEN 'Offer Letter Rejected' END AS 'send_email_flag' FROM  pay_rm_emp_details r4 WHERE comp_code = '" + comp_code + "' AND r4.Id = rm.id AND send_email_flag = '1' AND rejected_reason IS NOT NULL),0) AS RM_Offer_Letter_Rejected,  IFNULL((SELECT CASE WHEN send_email_flag != '1' THEN 'Joining Pending' WHEN send_email_flag != '3' THEN 'Joining Pending' END AS 'send_email_flag' FROM pay_rm_emp_details r5 WHERE comp_code = '" + comp_code + "' AND r5.Id = rm.id AND (send_email_flag != '1' && send_email_flag != '3' AND rejected_reason IS NULL)),0)AS RM_Joining_Pending, IFNULL((SELECT CASE WHEN send_email_flag = '3' THEN 'Joining Completed' END AS 'send_email_flag' FROM pay_rm_emp_details r6 WHERE comp_code = '" + comp_code + "' AND r6.Id = rm.id AND send_email_flag = '3' AND rejected_reason IS NULL), 0) AS RM_Joining_Completed, IFNULL((SELECT CASE WHEN send_email_flag = '1' THEN 'KYC Rejected' END AS 'send_email_flag' FROM pay_rm_emp_details r7 WHERE comp_code = '" + comp_code + "' AND r7.Id = rm.id AND send_email_flag = '1' AND rejected_reason IS NOT NULL),0) AS RM_KYC_Rejected FROM pay_rm_emp_details rm WHERE rm.comp_code = '" + comp_code + "' AND rm_code = '" + emp_code + "'GROUP BY rm.Id ";
                //List<Rmdetails> details = new List<Rmdetails>();
                Dictionary<string, Rmdetails> rmdetails = new Dictionary<string, Rmdetails>();

                if (emp_code == null)
                {
                    log.Error("emp_code,emp_code must be filled");
                }

                else
                {
                    query = "Select Id, rm_name, emp_name, mob_no2, send_email_flag,'Record Found' as Message from (SELECT Id,rm_name,emp_name,mob_no2,case when send_email_flag = '1' then 'Link Send' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "' and send_email_flag = '1' and rejected_reason is null UNION SELECT Id,rm_name,emp_name,mob_no2, case when send_email_flag = '2' then 'Employee Data Uploaded'  end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "' and send_email_flag = '2' and rejected_reason is not null  UNION SELECT Id,rm_name,emp_name,mob_no2, case when send_email_flag = '4' then 'Offer Letter Send' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "' and send_email_flag = '4' and rejected_reason is not null UNION SELECT Id,rm_name,emp_name,mob_no2, case when send_email_flag = '3' then 'Offer Letter Accepted' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "' and send_email_flag = '3' and rejected_reason is not null UNION SELECT Id,rm_name,emp_name,mob_no2, case when send_email_flag = '1' then 'Offer Letter Rejected' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "' and send_email_flag = '1' and rejected_reason is not null UNION SELECT Id,rm_name,emp_name,mob_no2, case when send_email_flag != '1' then 'Joining Pending' when send_email_flag != '3' then 'Joining Pending'   end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "' and (send_email_flag != '1' && send_email_flag != '3') UNION SELECT Id,rm_name,emp_name,mob_no2, case when send_email_flag = '3' then 'Joining Completed' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "' and send_email_flag = '3' and rejected_reason is not null UNION SELECT Id,rm_name,emp_name,mob_no2, case when send_email_flag = '1' then 'KYC Rejected' end as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "' and send_email_flag = '1' and rejected_reason is not null group by send_email_flag  order by Id desc limit 100 )as t1";
                    //query = " Select Id, rm_name, emp_name, mob_no2, send_email_flag,'Record Found' as Message from (SELECT Id,rm_name,emp_name,mob_no2,IF(send_email_flag='1 ','Link Send','0')  as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "' and send_email_flag = '1' and rejected_reason is null UNION SELECT Id,rm_name,emp_name,mob_no2,   IF(send_email_flag ='2','Employee Data Uploaded','0')as send_email_flag from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "' and send_email_flag = '2' and rejected_reason is not null  UNION SELECT Id,rm_name,emp_name,mob_no2,  IF(send_email_flag='4','Offer Letter Send','0')  as 'send_email_flag'   from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "' and send_email_flag = '4' and rejected_reason is not null UNION SELECT Id,rm_name,emp_name,mob_no2, IF(send_email_flag='3','Offer Letter Accepted','0')  as 'send_email_flag'  from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "' and send_email_flag = '3' and rejected_reason is not null UNION SELECT Id,rm_name,emp_name,mob_no2, IF(send_email_flag='1','Offer Letter Rejected','0')   as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "' and send_email_flag = '1' and rejected_reason is not null UNION SELECT Id,rm_name,emp_name,mob_no2, IF(send_email_flag !='1' && send_email_flag !='1','Joining Pending','0')   as 'send_email_flag'  from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "' and (send_email_flag != '1' && send_email_flag != '3') UNION SELECT Id,rm_name,emp_name,mob_no2, IF(send_email_flag='3','Joining Completed','0')   as 'send_email_flag'  from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "' and send_email_flag = '3' and rejected_reason is not null UNION SELECT Id,rm_name,emp_name,mob_no2,IF(send_email_flag='1','KYC Rejected','0')   as 'send_email_flag'  from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "' and send_email_flag = '1' and rejected_reason is not null group by send_email_flag  order by Id desc limit 100 )as t1";

                   // query = " Select Id, rm_name, emp_name, mob_no2, send_email_flag,'Record Found' as Message from (SELECT Id,rm_name,emp_name,mob_no2,IF(send_email_flag='1 ','Link Send','0')  as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "'  and rejected_reason is null UNION SELECT Id,rm_name,emp_name,mob_no2,   IF(send_email_flag ='2','Employee Data Uploaded','0')as send_email_flag from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "'  and rejected_reason is not null  UNION SELECT Id,rm_name,emp_name,mob_no2,  IF(send_email_flag='4','Offer Letter Send','0')  as 'send_email_flag'   from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "'  and rejected_reason is not null UNION SELECT Id,rm_name,emp_name,mob_no2, IF(send_email_flag='3','Offer Letter Accepted','0')  as 'send_email_flag'  from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "'  and rejected_reason is not null UNION SELECT Id,rm_name,emp_name,mob_no2, IF(send_email_flag='1','Offer Letter Rejected','0')   as 'send_email_flag' from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "'  and rejected_reason is not null UNION SELECT Id,rm_name,emp_name,mob_no2, IF(send_email_flag !='1' && send_email_flag !='1','Joining Pending','0')   as 'send_email_flag'  from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "'  UNION SELECT Id,rm_name,emp_name,mob_no2, IF(send_email_flag='3','Joining Completed','0')   as 'send_email_flag'  from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "'  and rejected_reason is not null UNION SELECT Id,rm_name,emp_name,mob_no2,IF(send_email_flag='1','KYC Rejected','0')   as 'send_email_flag'  from  pay_rm_emp_details where comp_code = '" + comp_code + "' and rm_code='" + emp_code + "'  and rejected_reason is not null group by send_email_flag  order by Id desc limit 100 )as t1";

                    //query1 = "SELECT rm_name,emp_name,mob_no2,send_email_flag,'Record Found' as Message,IFNULL((SELECT CASE WHEN r1.send_email_flag = '1' THEN 'Link Send' END AS 'send_email_flag' FROM pay_rm_emp_details r1 WHERE comp_code = '" + comp_code + "' AND r1.Id = rm.Id AND send_email_flag = '1' AND rejected_reason IS NULL),0) AS RM_Total_Link_Send, IFNULL((SELECT case when rs.send_email_flag = '2' THEN 'Employee Data Uploaded'  END AS 'send_email_flag' FROM  pay_rm_emp_details rs  WHERE comp_code = '" + comp_code + "' AND rs.Id = rm.Id AND send_email_flag = '1' AND rejected_reason IS NULL),0)AS RM_Employee_Data_Upload, IFNULL((SELECT CASE WHEN r2.send_email_flag = '4' THEN 'Offer Letter Send'  END AS 'send_email_flag' FROM pay_rm_emp_details r2 WHERE comp_code = '" + comp_code + "' AND r2.Id = rm.Id AND send_email_flag = '4' AND rejected_reason IS NULL),0) AS RM_Offer_letter_Send,  IFNULL((SELECT CASE WHEN r3.send_email_flag = '3' THEN 'Offer Letter Accepted' END AS 'send_email_flag' FROM pay_rm_emp_details r3 WHERE comp_code = '" + comp_code + "' AND r3.Id = rm.id AND send_email_flag = '3' AND rejected_reason IS NULL),0) AS RM_Offer_Letter_Accepted,IFNULL((SELECT CASE WHEN r4.send_email_flag = '1' THEN 'Offer Letter Rejected' END AS 'send_email_flag' FROM  pay_rm_emp_details r4 WHERE comp_code = '" + comp_code + "' AND r4.Id = rm.id AND send_email_flag = '1' AND rejected_reason IS NOT NULL),0) AS RM_Offer_Letter_Rejected,  IFNULL((SELECT CASE WHEN send_email_flag != '1' THEN 'Joining Pending' WHEN send_email_flag != '3' THEN 'Joining Pending' END AS 'send_email_flag' FROM pay_rm_emp_details r5 WHERE comp_code = '" + comp_code + "' AND r5.Id = rm.id AND (send_email_flag != '1' && send_email_flag != '3' AND rejected_reason IS NULL)),0)AS RM_Joining_Pending, IFNULL((SELECT CASE WHEN send_email_flag = '3' THEN 'Joining Completed' END AS 'send_email_flag' FROM pay_rm_emp_details r6 WHERE comp_code = '" + comp_code + "' AND r6.Id = rm.id AND send_email_flag = '3' AND rejected_reason IS NULL), 0) AS RM_Joining_Completed, IFNULL((SELECT CASE WHEN send_email_flag = '1' THEN 'KYC Rejected' END AS 'send_email_flag' FROM pay_rm_emp_details r7 WHERE comp_code = '" + comp_code + "' AND r7.Id = rm.id AND send_email_flag = '1' AND rejected_reason IS NOT NULL),0) AS RM_KYC_Rejected FROM pay_rm_emp_details rm WHERE rm.comp_code = '" + comp_code + "' AND rm_code = '" + emp_code + "'GROUP BY rm.Id ";
                    //query1 = "SELECT rm_name,emp_name,mob_no2,send_email_flag,'Record Found' as Message,IFNULL((SELECT CASE WHEN r1.send_email_flag = '1' THEN 'Link Send' END AS 'send_email_flag' FROM pay_rm_emp_details r1 WHERE comp_code = '" + comp_code + "' AND r1.Id = rm.Id AND send_email_flag = '1' AND rejected_reason IS NULL),0) AS RM_Total_Link_Send,IFNULL((SELECT CASE WHEN r2.send_email_flag = '4' THEN 'Offer Letter Send' END AS 'send_email_flag' FROM pay_rm_emp_details r2 WHERE comp_code = '" + comp_code + "' AND r2.Id = rm.Id AND send_email_flag = '4' AND rejected_reason IS NULL),0) AS RM_Offer_letter_Send,IFNULL((SELECT CASE WHEN r3.send_email_flag = '3' THEN 'Offer Letter Accepted' END AS 'send_email_flag' FROM pay_rm_emp_details r3 WHERE comp_code = '" + comp_code + "'AND r3.Id = rm.id AND send_email_flag = '3' AND rejected_reason IS NULL),0) AS RM_Offer_Letter_Accepted,IFNULL((SELECT CASE WHEN r4.send_email_flag = '1' THEN 'Offer Letter Rejected' END AS 'send_email_flag' FROM pay_rm_emp_details r4 WHERE comp_code = '" + comp_code + "' AND r4.Id = rm.id AND send_email_flag = '1' AND rejected_reason IS NOT NULL),0) AS RM_Offer_Letter_Rejected,IFNULL((SELECT CASE WHEN send_email_flag != '1' THEN 'Joining Pending' WHEN send_email_flag != '3' THEN 'Joining Pending' END AS 'send_email_flag' FROM pay_rm_emp_details r5 WHERE comp_code = '" + comp_code + "' AND r5.Id = rm.id AND (send_email_flag != '1' && send_email_flag != '3' AND rejected_reason IS NULL)),0)AS RM_Joining_Pending,IFNULL((SELECT CASE WHEN send_email_flag = '3' THEN 'Joining Completed' END AS 'send_email_flag' FROM pay_rm_emp_details r6 WHERE comp_code = '" + comp_code + "' AND r6.Id = rm.id AND send_email_flag = '3' AND rejected_reason IS NULL), 0) AS RM_Joining_Completed,IFNULL((SELECT CASE WHEN send_email_flag = '1' THEN 'KYC Rejected' END AS 'send_email_flag' FROM pay_rm_emp_details r7 WHERE comp_code = '" + comp_code + "' AND r7.Id = rm.id AND send_email_flag = '1' AND rejected_reason IS NOT NULL),0) AS RM_KYC_Rejected FROM pay_rm_emp_details rm WHERE rm.comp_code = '" + comp_code + "' AND rm_code = '" + emp_code + "' GROUP BY rm.Id";
                    log.Info("Android - Inside GetRM_Summary_Report1.." + query);

                    MySqlCommand command = new MySqlCommand(query, d1.con);
                    d1.con.Open();
                    MySqlDataReader reader1 = command.ExecuteReader();
                    if (reader1.HasRows)
                    {

                        while (reader1.Read())
                        {
                            if (rmdetails.ContainsKey(reader1["send_email_flag"].ToString()))
                            {

                                Getdata gd = new Getdata();
                                gd.rm_name = reader1["rm_name"].ToString();
                                gd.emp_name = reader1["emp_name"].ToString();
                                gd.mob_no2 = reader1["mob_no2"].ToString();

                                rmdetails[reader1["send_email_flag"].ToString()].details.Add(gd);
                                rmdetails[reader1["Message"].ToString()].details.Add(gd);

                            }
                            else
                            {
                                //rmdetails.Clear();
                                Rmdetails rm1 = new Rmdetails();
                                rm1.send_email_flag = reader1["send_email_flag"].ToString();
                                rm1.Message = reader1["Message"].ToString();

                                rm1.details = new List<Getdata>();
                                Getdata gd = new Getdata();
                                gd.rm_name = reader1["rm_name"].ToString();
                                gd.emp_name = reader1["emp_name"].ToString();
                                gd.mob_no2 = reader1["mob_no2"].ToString();
                                rm1.details.Add(gd);

                                rmdetails[reader1["send_email_flag"].ToString()] = rm1;
                                rmdetails[reader1["Message"].ToString()] = rm1;

                            }




                            //userDetailsTable.Rows.Add(reader1["rm_name"].ToString(), reader1["emp_name"].ToString(), reader1["mob_no2"].ToString(), reader1["send_email_flag"].ToString());
                            //                       , reader1["RM_Employee_Data_Upload"].ToString(), reader1["RM_Offer_letter_Send"].ToString(), reader1["RM_Offer_Letter_Accepted"].ToString(), reader1["RM_Offer_Letter_Rejected"].ToString(), reader1["RM_Joining_Pending"].ToString(), reader1["RM_Joining_Completed"].ToString(), reader1["RM_KYC_Rejected"].ToString());


                        }

                        if (rmdetails != null)
                        {
                            foreach (var item in rmdetails)
                            {
                                userDetailsTable.Rows.Add(item.Value);


                            }
                        }
                        else
                        {
                            userDetailsTable2.Rows.Add("Record Not Found");

                        }



                    }

                    reader1.Close();
                    d1.con.Close();
                }

            }
            else
            {
                error_msg = "Parameter must be fullfilled";
            }

        }
        catch (Exception error_leave_details)
        {
            if (emp_code == "")
            {
                error_msg = "Parameter must be fullfilled";
            }
            else
            {
                error_msg = "Invalid Parameter";
            }

            log.Error(error_leave_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d1.con.Close();
            //error_msg = "Invalid Parameter";
            if (emp_code == "")
            {
                error_msg = "Parameter must be fullfilled";
            }
            else
            {
                error_msg = "Invalid Parameter";
            }

            log.Error("Android - Finally GetRM_Summary_Report....");
        }


        log.Info("Android - GetRM_Summary_Report1 send " + userDetailsTable);
        DataTable dt = new DataTable();

        if (userDetailsTable.Rows.Count > 0)
        {
            Message = "Records Found";
            dt = userDetailsTable;

            //error_msg = "records found";
        }
        else
        {
            error_msg = "Records not found";
            userDetailsTable2.Rows.Add(error_msg);
            dt = userDetailsTable2;
        }

  






        return dt;


    }

    public class Getdata
    {
        public string rm_name { get; set; }
        public string emp_name { get; set; }
        public string mob_no2 { get; set; }
       // public string Message { get; set; }
        //public string Message { get; set; }
    }

    public class Rmdetails
    {
        public string send_email_flag { get; set; }

        public string Message { get; set; }
        public List<Getdata> details { get; set; }

    }




    //radhika
    public DataTable GETINOUTTIME(string EMP_CODE)
    {
        string Error_Message = "";
        DataTable userDetailsTable = new DataTable();
        DataTable userDetailsTable2 = new DataTable();
        string query1="";
        userDetailsTable.Columns.Add(new DataColumn("Camera_intime", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("Camera_outtime", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("Status", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("Message", typeof(String)));
        
        try
        {

            String Date_Time = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            log.Error("Android - Inside INOUTTIME....");
            if (EMP_CODE == "")
            {

                log.Error("emp_code,emp_code must be filled");


            }
            else
            {
                //string query2 = "select IN_TIME as Attendances_intime ,OUT_Time as 'Attendances_outtime' from pay_android_attendance_logs inner join pay_employee_master on pay_android_attendance_logs.comp_code=pay_employee_master.comp_code where pay_employee_master.emp_code='" + EMP_CODE + "'";
                //string query = "select IN_Time as 'Attendances_intime',OUT_Time as 'Attendances_outtime' from pay_unit_master inner join pay_employee_master on pay_unit_master.comp_code=pay_employee_master.comp_code and pay_unit_master.unit_code=pay_employee_master.unit_code where pay_employee_master.emp_code='" + EMP_CODE + "'"; 
                //string query = "select IN_Time as 'Attendances_intime',OUT_Time as 'Attendances_outtime' from pay_unit_master inner join pay_employee_master on pay_unit_master.comp_code=pay_employee_master.comp_code and pay_unit_master.unit_code=pay_employee_master.unit_code where pay_employee_master.emp_code='" + EMP_CODE + "'";
                // query1 = "select Camera_intime , Camera_outtime,(case when Camera_intime is NULL THEN 'Not Available' when Camera_intime !='' AND Camera_outtime is null  then 'IN' when  Camera_intime !='' AND Camera_outtime!='' then 'OUT' end )as status from pay_android_attendance_logs where emp_code='" + EMP_CODE + "' and Date_Time LIKE Date_Time%  order by Date_Time desc limit 1";
               // DATE_FORMAT(request_date, '%d/%m/%Y') AS 'request_date'
                query1 = "select DATE_FORMAT(Camera_intime,'%Y/%m/%d %H:%i:%s %p')as 'Camera_intime',DATE_FORMAT(Camera_outtime,'%Y/%m/%d %H:%i:%s %p')as 'Camera_outtime',(case when Camera_intime is NULL THEN 'Not Available' when Camera_intime is NOT null AND Camera_outtime IS  null  then 'IN' else 'OUT' end )as status from pay_android_attendance_logs where emp_code='" + EMP_CODE + "' and Date_Time LIKE '" + Date_Time + "%'"; 
 
                MySqlCommand command = new MySqlCommand(query1, d.con);
                d.con.Open();
                MySqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        userDetailsTable.Rows.Add(reader["Camera_intime"].ToString(), reader["Camera_outtime"].ToString(),
                            reader["Status"].ToString(),"Record Found");
                        //Error_Message = "Records not found";

                    }
                   
                }
                else
                {

                    {

                        userDetailsTable.Rows.Add("","","", "Record Not Found");
                        //Error_Message = "Records Not found";
                    }



                }

                reader.Close();
                d.con.Close();

            }
        }

        catch (Exception error_attendance)
        {
            if (EMP_CODE == "")
            {
                log.Error("Parameter must be fullfilled");
            }
            log.Error(error_attendance.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_attendance, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            if (EMP_CODE == "")
            {
                Error_Message="Parameter must be fullfilled";
            }
            d.con.Close();
            log.Error("Android - Finally Getunit_Lattitude_Longtitude_Distance....");
        }
        DataTable dt = new DataTable();

        if (userDetailsTable.Rows.Count > 0)
        {
            dt = userDetailsTable;
        }
        else
        {
            userDetailsTable2.Rows.Add(Error_Message);
            dt = userDetailsTable2;
        }


         return dt;


    }

    //public DataTable Getlanstring(string EMP_CODE)
    //{
    //    string Error_Message = "";
    //    DataTable userDetailsTable = new DataTable();
    //    DataTable userDetailsTable2 = new DataTable();
    //    string query1 = "";
    //    userDetailsTable.Columns.Add(new DataColumn("string_code", typeof(String)));
    //    userDetailsTable.Columns.Add(new DataColumn("string_name", typeof(String)));
    //    userDetailsTable.Columns.Add(new DataColumn("Language_Type", typeof(String)));

    //    userDetailsTable2.Columns.Add(new DataColumn("Message", typeof(String)));

    //    try
    //    {

    //        String Date_Time = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    //        log.Error("Android - Inside Getlanstring....");
    //        if (EMP_CODE == "")
    //        {

    //            log.Error("string_code,string_code must be filled");


    //        }
    //        else
    //        {
    //            //string query2 = "select IN_TIME as Attendances_intime ,OUT_Time as 'Attendances_outtime' from pay_android_attendance_logs inner join pay_employee_master on pay_android_attendance_logs.comp_code=pay_employee_master.comp_code where pay_employee_master.emp_code='" + EMP_CODE + "'";
    //            //string query = "select IN_Time as 'Attendances_intime',OUT_Time as 'Attendances_outtime' from pay_unit_master inner join pay_employee_master on pay_unit_master.comp_code=pay_employee_master.comp_code and pay_unit_master.unit_code=pay_employee_master.unit_code where pay_employee_master.emp_code='" + EMP_CODE + "'"; 
    //            //string query = "select IN_Time as 'Attendances_intime',OUT_Time as 'Attendances_outtime' from pay_unit_master inner join pay_employee_master on pay_unit_master.comp_code=pay_employee_master.comp_code and pay_unit_master.unit_code=pay_employee_master.unit_code where pay_employee_master.emp_code='" + EMP_CODE + "'";
    //            // query1 = "select Camera_intime , Camera_outtime,(case when Camera_intime is NULL THEN 'Not Available' when Camera_intime !='' AND Camera_outtime is null  then 'IN' when  Camera_intime !='' AND Camera_outtime!='' then 'OUT' end )as status from pay_android_attendance_logs where emp_code='" + EMP_CODE + "' and Date_Time LIKE Date_Time%  order by Date_Time desc limit 1";
    //            string state = d.getsinglestring("select client_wise_state AS 'state_name' from pay_employee_master where emp_code ='" + EMP_CODE + "'");
    //            string lan_type = d.getsinglestring("select Language_Type from pay_andriod_language where statelist LIKE '%" + state + "%' group by Language_Type");
      
    //           query1 = "select string_code, string_name,Language_Type from pay_andriod_language where Language_Type='" + lan_type + "'";
    //            //query1 = " select string_code, string_name  from pay_andriod_language where Language_Type='" + lan_type + "' union select lang_type from pay_andriod_language where statelist LIKE '%" + state + "%'" ;
    //            MySqlCommand command = new MySqlCommand(query1, d.con);
    //            d.con.Open();
    //            MySqlDataReader reader = command.ExecuteReader();

    //            if (reader.HasRows)
    //            {
    //                while (reader.Read())
    //                {
    //                    userDetailsTable.Rows.Add(reader["string_code"].ToString(), reader["string_name"].ToString(), reader["Language_Type"].ToString());
    //                }

    //            }




    //            reader.Close();
    //            d.con.Close();

    //        }
    //    }

    //    catch (Exception error_attendance)
    //    {
    //        if (EMP_CODE == "")
    //        {
    //            log.Error("Parameter must be fullfilled");
    //        }
    //        log.Error(error_attendance.Message);
    //        log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_attendance, true).GetFrame(0).GetFileLineNumber());
    //    }
    //    finally
    //    {
    //        if (EMP_CODE == "")
    //        {
    //            Error_Message = "Parameter must be fullfilled";
    //        }
    //        d.con.Close();
    //        log.Error("Android - Finally Getlanstring....");
    //    }
    //    DataTable dt = new DataTable();

    //    if (userDetailsTable.Rows.Count > 0)
    //    {
    //        dt = userDetailsTable;
    //    }
    //    else
    //    {
    //        userDetailsTable2.Rows.Add(Error_Message);
    //        dt = userDetailsTable2;
    //    }


    //    return dt;


    //}

    public DataTable GetVersionUpdate(string version)
    {
        DataTable dr = new DataTable();
        string employeecheck = "";
        try
        {
            log.Error("Android - Inside empl_details");
            dr = d.chk_version_forUpdate(version);
            if (dr.Rows.Count == 0)
            {
                try
                {
                    DataRow nRow = dr.NewRow();
                    nRow["ver_type"] = "Compulsory";
                    nRow["version"] = version;
                    dr.Rows.Add(nRow);


                    String insert = "insert into pay_andriod_version_check(device_version,Type) values ('" + version + "','Compulsory')";
                    log.Error("Android - Inside Employee details send" + insert);
                    MySqlCommand cmd_updates = new MySqlCommand(insert, d.con);
                    d.conopen();
                    cmd_updates.ExecuteNonQuery();
                    d.conclose();
                }
                catch { }
                finally
                {
                    d.conclose();
                }
            }
            else
            {

            }

        }

        catch (Exception error_dept_details)
        {
            log.Error(error_dept_details.Message);
            //log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_dept_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
            log.Error("Android - Finally GetUpdate....");
        }


        return dr;
    }


    //multilanguage apii
    public DataTable Get_multilanguage()
    {

        string notication = "";
        string query = "";
        string error_msg = "";
        DataTable userDetailsTable = new DataTable();
        DataTable userDetailsTable2 = new DataTable();


        //userDetailsTable.Columns.Add(new DataColumn("language_summary1", typeof(Langdetails1)));
        userDetailsTable.Columns.Add(new DataColumn("language_summary", typeof(Langdetails)));
        userDetailsTable2.Columns.Add(new DataColumn("Message", typeof(String)));
        userDetailsTable2.Columns.Add(new DataColumn("Notification", typeof(String)));
        try
        {
            

                int res1;
                log.Info("Android - Inside Get_multilanguage..");

              //string string_code = d.getsinglestring("select string_code, string_name,if(Language_Type='MAR'  ,'MAR','')as lang_MAR,if(Language_Type='HIN'  ,'HIN','')as lang_MAR from pay_andriod_language ");
                string string_code = d.getsinglestring("select string_code, string_name ,Language_Type from pay_andriod_language ");
                // query = "SELECT rm_name,emp_name,mob_no2, IFNULL((SELECT case when r1.send_email_flag = '1' then 'Link Send' end as 'send_email_flag' from  pay_rm_emp_details r1   where comp_code = '"+comp_code+"' and r1.Id=rm.Id and send_email_flag = '1' and rejected_reason is null),0) as RM_Total_Link_Send,(select case when r2.send_email_flag = '4' then 'Offer Letter Send' end as 'send_email_flag' from  pay_rm_emp_details r2 where comp_code = '"+comp_code+"' and r2.Id=rm.Id and send_email_flag = '4') as RM_Offer_letter_Send,(select case when r3.send_email_flag = '3' then 'Offer Letter Accepted' end as 'send_email_flag' from  pay_rm_emp_details r3 where comp_code = '"+comp_code+"' and r3.Id=rm.id and send_email_flag = '3') as RM_Offer_Letter_Accepted,(select case when r4.send_email_flag = '1' then 'Offer Letter Rejected' end as 'send_email_flag' from  pay_rm_emp_details r4 where comp_code = '"+comp_code+"' and r4.Id=rm.id and send_email_flag = '1' and rejected_reason is not null) as RM_Offer_Letter_Rejected,(select case when send_email_flag != '1' then 'Joining Pending' when send_email_flag != '3' then 'Joining Pending'   end as 'send_email_flag' from  pay_rm_emp_details r5 where comp_code = '"+comp_code+"' and r5.Id=rm.id and (send_email_flag != '1' && send_email_flag != '3')) as RM_Joining_Pending,(select case when send_email_flag = '3' then 'Joining Completed' end as 'send_email_flag' from  pay_rm_emp_details r6 where comp_code = '"+comp_code+"' and r6.Id=rm.id and send_email_flag = '3')as RM_Joining_Completed,(select case when send_email_flag = '1' then 'KYC Rejected' end as 'send_email_flag' from  pay_rm_emp_details r7 where comp_code = '"+comp_code+"' and r7.Id=rm.id and send_email_flag = '1' and rejected_reason is not null) as RM_KYC_Rejected from  pay_rm_emp_details rm where rm.comp_code = '"+comp_code+"' and rm_code='"+emp_code+"' group by rm.Id ";
                //  query = "SELECT rm_name,emp_name,mob_no2,IFNULL((SELECT CASE WHEN r1.send_email_flag = '1' THEN 'Link Send' END AS 'send_email_flag' FROM pay_rm_emp_details r1 WHERE comp_code = '" + comp_code + "' AND r1.Id = rm.Id AND send_email_flag = '1' AND rejected_reason IS NULL),0) AS RM_Total_Link_Send,IFNULL((SELECT CASE WHEN r2.send_email_flag = '4' THEN 'Offer Letter Send' END AS 'send_email_flag' FROM pay_rm_emp_details r2 WHERE comp_code = '" + comp_code + "' AND r2.Id = rm.Id AND send_email_flag = '4' AND rejected_reason IS NULL),0) AS RM_Offer_letter_Send,IFNULL((SELECT CASE WHEN r3.send_email_flag = '3' THEN 'Offer Letter Accepted' END AS 'send_email_flag' FROM pay_rm_emp_details r3 WHERE comp_code = '" + comp_code + "'AND r3.Id = rm.id AND send_email_flag = '3' AND rejected_reason IS NULL),0) AS RM_Offer_Letter_Accepted,IFNULL((SELECT CASE WHEN r4.send_email_flag = '1' THEN 'Offer Letter Rejected' END AS 'send_email_flag' FROM pay_rm_emp_details r4 WHERE comp_code = '" + comp_code + "' AND r4.Id = rm.id AND send_email_flag = '1' AND rejected_reason IS NOT NULL),0) AS RM_Offer_Letter_Rejected,IFNULL((SELECT CASE WHEN send_email_flag != '1' THEN 'Joining Pending' WHEN send_email_flag != '3' THEN 'Joining Pending' END AS 'send_email_flag' FROM pay_rm_emp_details r5 WHERE comp_code = '" + comp_code + "' AND r5.Id = rm.id AND (send_email_flag != '1' && send_email_flag != '3' AND rejected_reason IS NULL)),0)AS RM_Joining_Pending,IFNULL((SELECT CASE WHEN send_email_flag = '3' THEN 'Joining Completed' END AS 'send_email_flag' FROM pay_rm_emp_details r6 WHERE comp_code = '" + comp_code + "' AND r6.Id = rm.id AND send_email_flag = '3' AND rejected_reason IS NULL), 0) AS RM_Joining_Completed,IFNULL((SELECT CASE WHEN send_email_flag = '1' THEN 'KYC Rejected' END AS 'send_email_flag' FROM pay_rm_emp_details r7 WHERE comp_code = '" + comp_code + "' AND r7.Id = rm.id AND send_email_flag = '1' AND rejected_reason IS NOT NULL),0) AS RM_KYC_Rejected FROM pay_rm_emp_details rm WHERE rm.comp_code = '" + comp_code + "' AND rm_code = '" + emp_code + "' GROUP BY rm.Id";
                //query = "SELECT rm_name,emp_name,mob_no2,IFNULL((SELECT CASE WHEN r1.send_email_flag = '1' THEN 'Link Send' END AS 'send_email_flag' FROM pay_rm_emp_details r1 WHERE comp_code = '" + comp_code + "' AND r1.Id = rm.Id AND send_email_flag = '1' AND rejected_reason IS NULL),0) AS RM_Total_Link_Send, IFNULL((SELECT case when rs.send_email_flag = '2' THEN 'Employee Data Uploaded'  END AS 'send_email_flag' FROM  pay_rm_emp_details rs  WHERE comp_code = '" + comp_code + "' AND rs.Id = rm.Id AND send_email_flag = '1' AND rejected_reason IS NULL),0)AS RM_Employee_Data_Upload, IFNULL((SELECT CASE WHEN r2.send_email_flag = '4' THEN 'Offer Letter Send'  END AS 'send_email_flag' FROM pay_rm_emp_details r2 WHERE comp_code = '" + comp_code + "' AND r2.Id = rm.Id AND send_email_flag = '4' AND rejected_reason IS NULL),0) AS RM_Offer_letter_Send,  IFNULL((SELECT CASE WHEN r3.send_email_flag = '3' THEN 'Offer Letter Accepted' END AS 'send_email_flag' FROM pay_rm_emp_details r3 WHERE comp_code = '" + comp_code + "' AND r3.Id = rm.id AND send_email_flag = '3' AND rejected_reason IS NULL),0) AS RM_Offer_Letter_Accepted,IFNULL((SELECT CASE WHEN r4.send_email_flag = '1' THEN 'Offer Letter Rejected' END AS 'send_email_flag' FROM  pay_rm_emp_details r4 WHERE comp_code = '" + comp_code + "' AND r4.Id = rm.id AND send_email_flag = '1' AND rejected_reason IS NOT NULL),0) AS RM_Offer_Letter_Rejected,  IFNULL((SELECT CASE WHEN send_email_flag != '1' THEN 'Joining Pending' WHEN send_email_flag != '3' THEN 'Joining Pending' END AS 'send_email_flag' FROM pay_rm_emp_details r5 WHERE comp_code = '" + comp_code + "' AND r5.Id = rm.id AND (send_email_flag != '1' && send_email_flag != '3' AND rejected_reason IS NULL)),0)AS RM_Joining_Pending, IFNULL((SELECT CASE WHEN send_email_flag = '3' THEN 'Joining Completed' END AS 'send_email_flag' FROM pay_rm_emp_details r6 WHERE comp_code = '" + comp_code + "' AND r6.Id = rm.id AND send_email_flag = '3' AND rejected_reason IS NULL), 0) AS RM_Joining_Completed, IFNULL((SELECT CASE WHEN send_email_flag = '1' THEN 'KYC Rejected' END AS 'send_email_flag' FROM pay_rm_emp_details r7 WHERE comp_code = '" + comp_code + "' AND r7.Id = rm.id AND send_email_flag = '1' AND rejected_reason IS NOT NULL),0) AS RM_KYC_Rejected FROM pay_rm_emp_details rm WHERE rm.comp_code = '" + comp_code + "' AND rm_code = '" + emp_code + "'GROUP BY rm.Id ";
                //List<Rmdetails> details = new List<Rmdetails>();
                Dictionary<string, Langdetails> landetails = new Dictionary<string, Langdetails>();
               // Dictionary<string, Langdetails1> landetails1 = new Dictionary<string, Langdetails1>();
                    
                //else
                //{
              query = "select string_code, string_name ,Language_Type from pay_andriod_language ";
               // query = "select string_code,string_name,case when Language_Type='MAR' then 'MAR' end as Language_Type from pay_andriod_language";
                
                //query = "select string_code,string_name,case when Language_Type = 'MAR' then 'MAR' end as Language_Type from pay_andriod_language UNION select string_code,string_name,case when Language_Type ='HIN' then 'HIN' end as Language_Type from pay_andriod_language  ";
                log.Info("Android - Inside Get_multilanguage.." + query);

                    MySqlCommand command = new MySqlCommand(query, d1.con);
                    d1.con.Open();
                    MySqlDataReader reader1 = command.ExecuteReader();
                    if (reader1.HasRows)
                    {

                        while (reader1.Read())
                        {
                            if (landetails.ContainsKey(reader1["Language_type"].ToString()))
                            {

                                GetDATA gd = new GetDATA();
                                gd.string_code = reader1["string_code"].ToString();
                                gd.string_name = reader1["string_name"].ToString();
                                gd.Language_type = reader1["Language_type"].ToString();

                                landetails[reader1["Language_type"].ToString()].details.Add(gd);
                                //landetails[reader1["string_code"].ToString()].details.ad


                            }
                            else 
                            {
                                //landetails.Clear();
                                Langdetails LN = new Langdetails();
                                LN.Language_type = reader1["Language_type"].ToString();
                                LN.details = new List<GetDATA>();
                                GetDATA gd = new GetDATA();
                                gd.string_code = reader1["string_code"].ToString();
                                gd.string_name = reader1["string_name"].ToString();
                                gd.Language_type = reader1["Language_type"].ToString();
                                LN.details.Add(gd);

                                landetails[reader1["Language_type"].ToString()] = LN;
                            }

                          

                        }
                        if (landetails != null )
                        {
                            foreach (var item in landetails)
                            {
                                userDetailsTable.Rows.Add(item.Value);


                            }
                        }
                        else
                        {
                            userDetailsTable2.Rows.Add("Record Not Found");

                        }



                    }

                    reader1.Close();
                    d1.con.Close();
                }

            ////}
            //else
            //{
            //    error_msg = "Parameter must be fullfilled";
            //}

        
        catch (Exception error_leave_details)
        {
            //if (emp_code == "")
            //{
            //    error_msg = "Parameter must be fullfilled";
            //}
            //else
            //{
            //    error_msg = "Invalid Parameter";
            //}

            log.Error(error_leave_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d1.con.Close();
            //error_msg = "Invalid Parameter";
            //if (emp_code == "")
            //{
            //    error_msg = "Parameter must be fullfilled";
            //}
            //else
            //{
            //    error_msg = "Invalid Parameter";
            //}

            log.Error("Android - Finally Get_multilanguage....");
        }


        log.Info("Android - Get_multilanguage send " + userDetailsTable);
        DataTable dt = new DataTable();

        if (userDetailsTable.Rows.Count > 0)
        {
            dt = userDetailsTable;
        }
        else
        {
            userDetailsTable2.Rows.Add(error_msg);
            dt = userDetailsTable2;
        }







        return dt;


    }

    public class GetDATA
    {
        public string string_code { get; set; }
        public string string_name { get; set; }
        public string Language_type { get; set; }

    }

    public class Langdetails
    {
        public string Language_type { get; set; }
        public List<GetDATA> details { get; set; }

    }
    //public class Langdetails1
    //{
    //    public string Language_type { get; set; }
    //    public List<GetDATA> details { get; set; }

    //}
    
    
    //array according employecode language
    public DataTable Getlanstring(string EMP_CODE)
    {

      //  string notication = "";
        string query1 = "";
        string error_msg = "";
        string Message = "";
        DataTable userDetailsTable = new DataTable();
        DataTable userDetailsTable2 = new DataTable();


        //userDetailsTable.Columns.Add(new DataColumn("language_summary1", typeof(Langdetails1)));
        userDetailsTable.Columns.Add(new DataColumn("Language_array", typeof(Langdetails1)));
        userDetailsTable.Columns.Add(new DataColumn("Message", typeof(Langdetails1)));
        userDetailsTable2.Columns.Add(new DataColumn("Message", typeof(String)));
        userDetailsTable2.Columns.Add(new DataColumn("Notification", typeof(String)));
        try
        {

           
            int res1;
            log.Info("Android - Inside Get_multilanguage..");

            //string string_code = d.getsinglestring("select string_code, string_name,if(Language_Type='MAR'  ,'MAR','')as lang_MAR,if(Language_Type='HIN'  ,'HIN','')as lang_MAR from pay_andriod_language ");
            string string_code = d.getsinglestring("select string_code, string_name ,Language_Type ,'Record_Found' as 'Message' from pay_andriod_language ");
           
            Dictionary<string, Langdetails1> landetails1 = new Dictionary<string, Langdetails1>();
            

            //query = "select string_code, string_name ,Language_Type from pay_andriod_language ";
           // string state = d.getsinglestring("select client_wise_state AS 'state_name' from pay_employee_master where emp_code ='" + EMP_CODE + "'");
           // string lan_type = d.getsinglestring("select Language_Type from pay_andriod_language where statelist LIKE '%" + state + "%' group by Language_Type");

            //hindi
           // string hindi = d.getsinglestring("select string_name from pay_andriod_language where language_type ='HINDI'");
            //query = "select string_code, string_name ,Language_Type from pay_andriod_language ";
            string state = d.getsinglestring("select client_wise_state AS 'state_name' from pay_employee_master where emp_code ='" + EMP_CODE + "'");
            string lan_type = d.getsinglestring("select Language_Type from pay_andriod_language where statelist LIKE '%" + state + "%'  group by Language_Type");



            query1 = "select distinct string_code, string_name,Language_Type,'Record_Found' as 'Message' from pay_andriod_language where Language_Type = '" + lan_type + "' ";
            log.Info("Android - Inside Get_multilanguage.." + query1);

            MySqlCommand command = new MySqlCommand(query1, d1.con);
            d1.con.Open();
            MySqlDataReader reader1 = command.ExecuteReader();
            if (reader1.HasRows)
            {

                while (reader1.Read())
                {
                    if (landetails1.ContainsKey(reader1["Language_type"].ToString()))
                    {

                        GetD gd = new GetD();
                        gd.string_code = reader1["string_code"].ToString();
                        gd.string_name = reader1["string_name"].ToString();

                      
                        landetails1[reader1["Language_type"].ToString()].summary.Add(gd);
                       // landetails1[reader1["Message"].ToString()].summary.Add(gd);

                   
                   

                    }
                    else
                    {
                        //landetails.Clear();
                        Langdetails1 LN = new Langdetails1();
                        LN.Language_name = reader1["Language_type"].ToString();
                        LN.Message = reader1["Message"].ToString();
                        LN.summary = new List<GetD>();
                        GetD gd = new GetD();
                        gd.string_code = reader1["string_code"].ToString();
                        gd.string_name = reader1["string_name"].ToString();
                     
                        LN.summary.Add(gd);

                        landetails1[reader1["Language_type"].ToString()] = LN;
                       // landetails1[reader1["Message"].ToString()]=LN;
                    }

                    

                }
                if (landetails1 != null)
                {
                    foreach (var item in landetails1)
                    {
                        userDetailsTable.Rows.Add(item.Value);
                        

                    }
                }
                else
               
                {

                    userDetailsTable2.Rows.Add("", "", "", "Record Not Found");
                    
                }



            }

            reader1.Close();
            d1.con.Close();
        }



        catch (Exception error_leave_details)
        {
            

            log.Error(error_leave_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d1.con.Close();
            //error_msg = "Invalid Parameter";
            //if (emp_code == "")
            //{
            //    error_msg = "Parameter must be fullfilled";
            //}
            //else
            //{
            //    error_msg = "Invalid Parameter";
            //}

            log.Error("Android - Finally Get_multilanguage....");
        }


        log.Info("Android - Get_multilanguage send " + userDetailsTable);
        DataTable dt = new DataTable();

        if (userDetailsTable.Rows.Count > 0)
        {
           Message = "Records Found";
            dt = userDetailsTable;
            
            //error_msg = "records found";
        }
        else
        {
            error_msg = "Records not found";
            userDetailsTable2.Rows.Add(error_msg);
            dt = userDetailsTable2;
        }







        return dt;


    }

    public class GetD
    {
        public string string_code { get; set; }
        public string string_name { get; set; }
        //public string Message { get; set; }
        public string Language_type { get; set; }

    }

    public class Langdetails1
    {
        public string Language_name { get; set; }
        public string Message { get; set; }
        public List<GetD> summary { get; set; }
       
    }

    ///for default language set




    public DataTable get_lan_hindi()
    {

        //  string notication = "";
        string query1 = "";
        string error_msg = "";
        string Message = "";
        DataTable userDetailsTable = new DataTable();
        DataTable userDetailsTable2 = new DataTable();


        //userDetailsTable.Columns.Add(new DataColumn("language_summary1", typeof(Langdetails1)));
        userDetailsTable.Columns.Add(new DataColumn("Language_array", typeof(Hlangdetails1)));
        userDetailsTable.Columns.Add(new DataColumn("Message", typeof(Hlangdetails1)));
        userDetailsTable2.Columns.Add(new DataColumn("Message", typeof(String)));
        userDetailsTable2.Columns.Add(new DataColumn("Notification", typeof(String)));
        try
        {


            int res1;
            log.Info("Android - Inside get_lan_hindi..");

            //string string_code = d.getsinglestring("select string_code, string_name,if(Language_Type='MAR'  ,'MAR','')as lang_MAR,if(Language_Type='HIN'  ,'HIN','')as lang_MAR from pay_andriod_language ");
            string string_code = d.getsinglestring("select string_code, string_name ,Language_Type ,'Record_Found' as 'Message' from pay_andriod_language ");

            Dictionary<string, Hlangdetails1> Hlandetails1 = new Dictionary<string, Hlangdetails1>();


            //query = "select string_code, string_name ,Language_Type from pay_andriod_language ";
            // string state = d.getsinglestring("select client_wise_state AS 'state_name' from pay_employee_master where emp_code ='" + EMP_CODE + "'");
            // string lan_type = d.getsinglestring("select Language_Type from pay_andriod_language where statelist LIKE '%" + state + "%' group by Language_Type");

            //hindi
            // string hindi = d.getsinglestring("select string_name from pay_andriod_language where language_type ='HINDI'");
            //query = "select string_code, string_name ,Language_Type from pay_andriod_language ";
          


            query1 = "select  string_code, string_name,Language_Type,'Record_Found' as 'Message' from pay_andriod_language where Language_Type = 'HINDI' ";
            log.Info("Android - Inside Get_multilanguage.." + query1);

            MySqlCommand command = new MySqlCommand(query1, d1.con);
            d1.con.Open();
            MySqlDataReader reader1 = command.ExecuteReader();
            if (reader1.HasRows)
            {

                while (reader1.Read())
                {
                    if (Hlandetails1.ContainsKey(reader1["Language_type"].ToString()))
                    {

                        GETH gd = new GETH();
                        gd.string_code = reader1["string_code"].ToString();
                        gd.string_name = reader1["string_name"].ToString();


                        Hlandetails1[reader1["Language_type"].ToString()].summary.Add(gd);
                        // landetails1[reader1["Message"].ToString()].summary.Add(gd);




                    }
                    else
                    {
                        //landetails.Clear();
                        Hlangdetails1 LN = new Hlangdetails1();
                        LN.Language_name = reader1["Language_type"].ToString();
                        LN.Message = reader1["Message"].ToString();
                        LN.summary = new List<GETH>();
                        GETH gd = new GETH();
                        gd.string_code = reader1["string_code"].ToString();
                        gd.string_name = reader1["string_name"].ToString();

                        LN.summary.Add(gd);

                        Hlandetails1[reader1["Language_type"].ToString()] = LN;
                        // landetails1[reader1["Message"].ToString()]=LN;
                    }



                }
                if (Hlandetails1 != null)
                {
                    foreach (var item in Hlandetails1)
                    {
                        userDetailsTable.Rows.Add(item.Value);


                    }
                }
                else
                {

                    userDetailsTable2.Rows.Add("", "", "", "Record Not Found");

                }



            }

            reader1.Close();
            d1.con.Close();
        }



        catch (Exception error_leave_details)
        {


            log.Error(error_leave_details.Message);
            log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d1.con.Close();
            //error_msg = "Invalid Parameter";
            //if (emp_code == "")
            //{
            //    error_msg = "Parameter must be fullfilled";
            //}
            //else
            //{
            //    error_msg = "Invalid Parameter";
            //}

            log.Error("Android - Finally Get_multilanguage....");
        }


        log.Info("Android - Get_multilanguage send " + userDetailsTable);
        DataTable dt = new DataTable();

        if (userDetailsTable.Rows.Count > 0)
        {
            Message = "Records Found";
            dt = userDetailsTable;

            //error_msg = "records found";
        }
        else
        {
            error_msg = "Records not found";
            userDetailsTable2.Rows.Add(error_msg);
            dt = userDetailsTable2;
        }







        return dt;


    }

    public class GETH
    {
        public string string_code { get; set; }
        public string string_name { get; set; }
        //public string Message { get; set; }
        public string Language_type { get; set; }

    }

    public class Hlangdetails1
    {
        public string Language_name { get; set; }
        public string Message { get; set; }
        public List<GETH> summary { get; set; }

    }

      
    

}


