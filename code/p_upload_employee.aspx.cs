using System;
using MySql.Data.MySqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Configuration;
using System.Data.OleDb;
using System.Data;
using System.Web;
using System.Text.RegularExpressions;
using System.Text;
using System.Security.Cryptography;
using System.Globalization;
using System.Linq;

public partial class Default2 : System.Web.UI.Page
{
    DAL d = new DAL();
    DAL d1 = new DAL();
    DAL d2 = new DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["COMP_CODE"] == null || Session["COMP_CODE"].ToString() == "")
        {
            ClientScript.RegisterStartupScript(typeof(Page), "closePage", "window.close();", true);
        }
        if (!IsPostBack)
        {
            load_ddl();
        }

    }

    private void load_ddl()
    {
        //load client ddl

        if (Session["REPORTING_EMP_SERIES"]!="")
        {
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("SELECT DISTINCT pay_client_master.client_code, client_NAME FROM pay_client_master INNER JOIN pay_client_state_role_grade ON pay_client_master.COMP_CODE = pay_client_state_role_grade.COMP_CODE and pay_client_master.client_code = pay_client_state_role_grade.client_code WHERE pay_client_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.emp_code IN (" + Session["REPORTING_EMP_SERIES"] + ") and client_active_close='0'", d.con1);
            d.con1.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddlunitclient1.DataSource = dt_item;
                    ddlunitclient1.DataTextField = dt_item.Columns[1].ToString();
                    ddlunitclient1.DataValueField = dt_item.Columns[0].ToString();
                    ddlunitclient1.DataBind();
                }
                ddlunitclient1.Items.Insert(0, new ListItem("Select"));
                d.con1.Close();
                dt_item.Dispose();
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con1.Close();
            }
        }
       
    }

    protected void ddlunitclient1_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddl_gv_statewise.Items.Clear();
        MySqlCommand cmd_item1 = new MySqlCommand("SELECT distinct LOCATION FROM pay_employee_master where COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  CLIENT_CODE = '" + ddlunitclient1.SelectedValue + "'  AND LOCATION in(SELECT DISTINCT  (pay_client_state_role_grade.state_name)  FROM  pay_client_state_role_grade  INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code  WHERE  pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND  pay_client_state_role_grade.client_code='" + ddlunitclient1.SelectedValue + "' AND (REPORTING_TO IN (" + Session["REPORTING_EMP_SERIES"].ToString() + ") OR pay_client_state_role_grade.emp_code = '" + Session["LOGIN_ID"].ToString() + "')) ORDER BY EMP_CURRENT_STATE", d.con);
        d.con.Open();
        try
        {
            MySqlDataReader dr_item1 = cmd_item1.ExecuteReader();
            while (dr_item1.Read())
            {
                ddl_gv_statewise.Items.Add(dr_item1[0].ToString());

            }
            dr_item1.Close();
            d.con.Close();
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
        ddl_gv_statewise.Items.Insert(0, new ListItem("Select"));
    }

    protected void ddl_gv_statewise_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddl_gv_branchwise.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddlunitclient1.SelectedValue + "' and state_name = '" + ddl_gv_statewise.SelectedValue + "' AND  UNIT_CODE in(SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddlunitclient1.SelectedValue + "' AND pay_client_state_role_grade.state_name = '" + ddl_gv_statewise.SelectedValue + "' AND (pay_client_state_role_grade.emp_code IN (" + Session["REPORTING_EMP_SERIES"].ToString() + ") OR pay_client_state_role_grade.emp_code = '" + Session["LOGIN_ID"].ToString() + "')) and branch_status = 0  ORDER BY UNIT_CODE", d.con);
        d.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_gv_branchwise.DataSource = dt_item;
                ddl_gv_branchwise.DataTextField = dt_item.Columns[0].ToString();
                ddl_gv_branchwise.DataValueField = dt_item.Columns[1].ToString();
                ddl_gv_branchwise.DataBind();
            }
            ddl_gv_branchwise.Items.Insert(0, new ListItem("Select"));
            dt_item.Dispose();
            d.con.Close();
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }
    protected void btn_upload_Click(object sender, EventArgs e)
    {
        upload_emp();

    }

    private void upload_emp()
    {

        string fname = null;

        string csvPath = "";
        if (FileUpload1.HasFile)
        {
            try
            {
                string FileName = Path.GetFileName(FileUpload1.PostedFile.FileName);
                string Extension = Path.GetExtension(FileUpload1.PostedFile.FileName);
                if (Extension.ToUpper() == ".CSV")
                {
                    csvPath = "~/employee_upload/";
                    csvPath = Server.MapPath(csvPath + FileName);
                    FileUpload1.SaveAs(csvPath);
                    btn_Import_Click(csvPath, Extension, "Yes", FileName, fname);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('File Uploaded Successfully...');", true);
                    File.Delete(csvPath);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload a valid csv file.');", true);
                }
            }
            catch (Exception ee)
            {
                throw ee;
                // ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('System Error - Please Try again....');", true);
            }
        }


    }


    public void btn_Import_Click(string csvPath, string Extension, string IsHDR, string filename, string fname)
    {


        FileUpload1.SaveAs(csvPath);

        //Create a DataTable.  
        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[12] 
        { 
        new DataColumn("Employee Name", typeof(string)), 
        new DataColumn("Father Name", typeof(string)),  
        new DataColumn("Employee Type", typeof(string)),  
        new DataColumn("DATE_OF_BIRTH", typeof(string)),  
        new DataColumn("GENDER",typeof(string)),
        new DataColumn("designation",typeof(string)),
        new DataColumn("Address",typeof(string)),
        new DataColumn("State",typeof(string)),
        new DataColumn("Present city",typeof(string)),
        new DataColumn("MOBILE_NO",typeof(string)),
        new DataColumn("joining date",typeof(string)),
        new DataColumn("Aadhar No",typeof(string))
         
        });

        //Read the contents of CSV file.  
        string csvData = File.ReadAllText(csvPath);

        //Execute a loop over the rows.  
        foreach (string row in csvData.Split('\n'))
        {
            if (!string.IsNullOrEmpty(row) && !string.IsNullOrEmpty(row))
            {
                dt.Rows.Add();
                int i = 0;
                string row1 = row.Replace("\r", "");
                //Execute a loop over the columns.  
                foreach (string cell in row1.Split(','))
                {
                    dt.Rows[dt.Rows.Count - 1][i] = cell;
                    i++;
                }
            }
        }

        DataTable table2 = new DataTable("emp");

        table2.Columns.Add("Emloyee_Name");
        table2.Columns.Add("MIDDLE_NAME");
        table2.Columns.Add("Comments");

        try
        {

            // foreach for new employee code

            foreach (DataRow r in dt.Rows)
            {
                string initcode = "";
                //if (dt.Rows.Count>0)
                //{
                // for new employee code genarated
                d2.con.Open();
                string new_employee_code = "";
                int max_empcode = 0;
                MySqlCommand cmdmax = new MySqlCommand("SELECT MAX(CAST(SUBSTRING(EMP_CODE, 2, 5) AS UNSIGNED))+1 FROM  pay_employee_master WHERE comp_code='" + Session["comp_code"].ToString() + "'", d2.con);
                MySqlDataReader drmax = cmdmax.ExecuteReader();
                if (!drmax.HasRows)
                {

                }
                else if (drmax.Read())
                {
                    d1.con.Open();
                    try
                    {
                        MySqlCommand cmdinit = new MySqlCommand("SELECT EMP_SERIES_INIT FROM pay_company_master WHERE comp_code='" + Session["comp_code"].ToString() + "'", d1.con);
                        MySqlDataReader drinit = cmdinit.ExecuteReader();
                        if (!drinit.HasRows)
                        {
                        }
                        else if (drinit.Read())
                        {
                            string stinit = drinit.GetValue(0).ToString();

                            if (stinit != "")
                            {
                                initcode = stinit.ToString();
                                string str = drmax.GetValue(0).ToString();
                                drmax.GetValue(0).ToString();
                                if (str == "")
                                {
                                    max_empcode = int.Parse(drmax.GetValue(0).ToString());
                                }
                                else
                                {
                                    max_empcode = int.Parse(drmax.GetValue(0).ToString());



                                    if (max_empcode < 10)
                                    {
                                        new_employee_code = initcode.ToString() + "0000" + max_empcode;
                                    }
                                    else if (max_empcode >= 10 && max_empcode < 100)
                                    {
                                        new_employee_code = initcode.ToString() + "000" + max_empcode;
                                    }
                                    else if (max_empcode >= 100 && max_empcode < 1000)
                                    {
                                        new_employee_code = initcode.ToString() + "00" + max_empcode;
                                    }
                                    else if (max_empcode >= 1000 && max_empcode < 10000)
                                    {
                                        new_employee_code = initcode.ToString() + "0" + max_empcode;
                                    }
                                    else if (max_empcode == 10000)
                                    {
                                        new_employee_code = initcode.ToString() + "" + max_empcode;
                                    }

                                }
                            }
                        }
                        drinit.Close();
                        //  d1.con1.Close();
                        d1.con.Close();

                        if (r[0].ToString().Trim() != "" && r[1].ToString().Trim() != "" && r[2].ToString().Trim() != "" && r[3].ToString().Trim() != "" && r[4].ToString().Trim() != "" && r[5].ToString().Trim() != "" && r[6].ToString().Trim() != "" && r[7].ToString().Trim() != "" && r[8].ToString().Trim() != "" && r[9].ToString().Trim() != "" && r[10].ToString().Trim() != "")
                        {
                            string days = "", month = "", year = "", pass = "", days1 = "", month1 = "", year1 = "";
                            string b_date = r[3].ToString();
                            if (b_date.Length > 10) { b_date = b_date.Substring(0, 10); }
                            string j_date = r[10].ToString();
                            if (j_date.Length > 10) { j_date = j_date.Substring(0, 10); }
                            if (j_date != "" && b_date != "")
                            {
                                days = b_date.Substring(0, 2);
                                month = b_date.Substring(3, 2);
                                year = b_date.Substring(6, 4);
                                days1 = j_date.Substring(0, 2);
                                month1 = j_date.Substring(3, 2);
                                year1 = j_date.Substring(6, 4);
                                pass = "" + days + "" + month + "" + year + "";
                            }
                            int res = 0;
                            int age = 0;
                            DateTime current_date = DateTime.ParseExact(r[10].ToString().Trim(), "dd/MM/yyyy", null);
                            DateTime birth = DateTime.ParseExact(r[3].ToString().Trim(), "dd/MM/yyyy", null);
                            age = current_date.Year - birth.Year;
                            if (age >= 18)
                            {

                                string unit_code = "", designation = "", GRADE_CODE = "", emp_name = "", emp_count = "", des_count = "", state_name = "";
                                state_name = d.getsinglestring("SELECT DISTINCT (STATE_NAME) FROM pay_state_master where city  = '" + r[8].ToString() + "' and STATE_NAME = '" + r[7].ToString() + "'");
                                if (state_name != "")
                                {
                                    designation = d.getsinglestring("SELECT DISTINCT (DESIGNATION) FROM pay_designation_count where comp_code= '" + Session["COMP_CODE"].ToString() + "' and unit_code='" + ddl_gv_branchwise.SelectedValue + "' and DESIGNATION = '" + r[5].ToString() + "'");
                                    if (designation != "")
                                    {
                                        GRADE_CODE = d.getsinglestring("SELECT DISTINCT (GRADE_CODE) FROM pay_grade_master where comp_code= '" + Session["COMP_CODE"].ToString() + "' and GRADE_DESC = '" + designation + "'");

                                    des_count = d.getsinglestring("SELECT DISTINCT sum(count) FROM pay_designation_count where comp_code= '" + Session["COMP_CODE"].ToString() + "' and unit_code='" + ddl_gv_branchwise.SelectedValue + "' and DESIGNATION = '" + r[5].ToString() + "'");
                                    emp_count = d.getsinglestring("SELECT DISTINCT count(emp_code) FROM pay_employee_master where comp_code= '" + Session["COMP_CODE"].ToString() + "' and unit_code='" + ddl_gv_branchwise.SelectedValue + "' and GRADE_CODE = '" + GRADE_CODE + "' and  LEFT_DATE is null");
                                    int i = 0, j = 0;
                                    i = int.Parse(des_count); j = int.Parse(emp_count);
                                    if (i > j)
                                    {
                                        if (r[9].ToString().Length == 10)
                                        {

                                            if (r[11].ToString().Length == 12)
                                            {

                                                    emp_name = d.getsinglestring("SELECT DISTINCT (emp_code) FROM pay_employee_master where comp_code= '" + Session["COMP_CODE"].ToString() + "' and P_TAX_NUMBER= '" + r[11].ToString() + "' ");
                                                    if (emp_name == "")
                                                    {
                                                        // res = d.operation("insert into pay_employee_master (comp_code,client_code,`client_wise_state`,unit_code,emp_code,EMP_NAME,GRADE_CODE,Employee_type,JOINING_DATE,BANK_EMP_AC_CODE,PF_IFSC_CODE,employee_upload)values('" + Session["comp_code"].ToString() + "','" + ddlunitclient1.SelectedValue + "','" + ddl_gv_statewise.SelectedValue + "','" + ddl_gv_branchwise.SelectedValue + "', '" + new_employee_code + "','" + r[0].ToString() + " ','" + r[1].ToString() + " ','" + r[2].ToString() + " ',str_to_date('" + payment_date + "','%d/%m/%Y'),'" + r[4].ToString() + "' ,'" + r[5].ToString() + "','" + fname + "')");
                                                        res = d.operation("insert into pay_employee_master (comp_code,client_code,client_wise_state,unit_code,GRADE_CODE,emp_code,EMP_NAME,EMP_FATHER_NAME,Employee_type,BIRTH_DATE,GENDER,EMP_CURRENT_ADDRESS,EMP_CURRENT_STATE,EMP_CURRENT_CITY,EMP_MOBILE_NO,JOINING_DATE,P_TAX_NUMBER,attendance_id,EMP_PERM_STATE,EMP_BLOOD_GROUP,NFD_CODE,department_type,EMP_NATIONALITY)values('" + Session["comp_code"].ToString() + "','" + ddlunitclient1.SelectedValue + "','" + ddl_gv_statewise.SelectedValue + "','" + ddl_gv_branchwise.SelectedValue + "','" + GRADE_CODE + "','" + new_employee_code + "','" + PropCase(r[0].ToString().Trim()) + "','" + PropCase(r[1].ToString().Trim()) + "','" + PropCase(r[2].ToString().Trim()) + "',str_to_date('" + month + "-" + days + "-" + year + "','%m-%d-%Y'),'" + PropCase(r[4].ToString().Trim()) + "' ,'" + PropCase(r[6].ToString().Trim()) + "','" + PropCase(r[7].ToString().Trim()) + "','" + PropCase(r[8].ToString().Trim()) + "','" + PropCase(r[9].ToString().Trim()) + "',str_to_date('" + month1 + "-" + days1 + "-" + year1 + "','%m-%d-%Y'),'" + PropCase(r[11].ToString().Trim()) + "','8','Select','Select','Select','Select','INDIAN')");
                                                        d.operation("INSERT INTO pay_user_master(LOGIN_ID,USER_NAME,USER_PASSWORD,ROLE,flag,create_user, create_date,first_login,comp_code) VALUES('" + new_employee_code + "','" + PropCase(r[0].ToString().Trim()) + " ','" + GetSha256FromString(pass) + "','HR Department','A','" + Session["USERID"].ToString() + "',now(),'0','" + Session["comp_code"].ToString() + "')");
                                                        d.operation("INSERT INTO pay_images_master(comp_code,EMP_CODE,EMP_NAME,MODIF_DATE) VALUES('" + Session["comp_code"].ToString() + "','" + new_employee_code + "','" + PropCase(r[0].ToString().Trim()) + " ',now())");
                                                        // d.operation("insert into pay_taluka_assign (comp_code,client_code,state_name,district,unit_code,unit_name,emp_name,emp_code,assign_taluka_name,assign_unit_code,taluka_assign_flag)values('" + Session["comp_code"].ToString() + "','" + client_code + "','" + PropCase(r[6].ToString().Trim()) + "','" + PropCase(r[7].ToString().Trim()) + "','" + unit_code + "','" + PropCase(r[8].ToString().Trim()) + "','" + PropCase(r[1].ToString().Trim()) + "','" + new_employee_code + "','" + PropCase(r[8].ToString().Trim()) + "','" + unit_code + "','1')");
                                                        if (res > 0)
                                                        {
                                                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('New Employee Added Successfully... !!!');", true);
                                                        }
                                                        unit_code = ""; designation = ""; GRADE_CODE = ""; emp_name = "";
                                                    }
                                                    else { table2.Rows.Add(r[0].ToString(), r[1].ToString(), "This Employee Aready Present"); }
                                                }
                                                else { table2.Rows.Add(r[0].ToString(), r[1].ToString(), "Aadhar Number Not Correct"); }
                                            }
                                            else { table2.Rows.Add(r[0].ToString(), r[1].ToString(), "Mobile Number Not Correct"); }
                                        }
                                        else { table2.Rows.Add(r[0].ToString(), r[1].ToString(), "Check Employee Count In Branch Master "); }
                                    }
                                    else { table2.Rows.Add(r[0].ToString(), r[1].ToString(), "Designation Not Correct"); }
                                }
                                else { table2.Rows.Add(r[0].ToString(), r[1].ToString(), ""); }
                            }
                            else { table2.Rows.Add(r[0].ToString(), r[1].ToString(), "Employee less than 18 years."); }
                        }
                        else
                        {
                            table2.Rows.Add(r[0].ToString(), r[1].ToString(), "Fill All Employee Details");

                            //  ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('New Employee Added1111 Successfully... !!!');", true); }
                        }

                    }
                    catch (Exception ex) { throw ex; }
                    finally
                    {
                        d2.con.Close();
                        // d1.con1.Close();
                    }


                }


            }
        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
        if (table2.Rows.Count > 0)
        {
            DataSet ds = new DataSet("emp");
            ds.Tables.Add(table2);
            send_file(ds);
        }

    }

    public static string PropCase(string strText)
    {
        return new CultureInfo("en").TextInfo.ToTitleCase(strText.ToLower());
    }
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
    private void send_file(DataSet ds)
    {
        if (ds.Tables[0].Rows.Count > 0)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=Employee_upload_issues.xls");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            Repeater Repeater1 = new Repeater();
            Repeater1.DataSource = ds;
            Repeater1.HeaderTemplate = new MyTemplate(ListItemType.Header, ds);
            Repeater1.ItemTemplate = new MyTemplate(ListItemType.Item, ds);
            Repeater1.FooterTemplate = new MyTemplate(ListItemType.Footer, null);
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
    public class MyTemplate : ITemplate
    {

        ListItemType type;
        LiteralControl lc;
        DataSet ds;
        static int ctr;
        public MyTemplate(ListItemType type, DataSet ds)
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

                    lc = new LiteralControl("<table border=1><tr><th>SR. NO.</th><th> EMPLOYEE NAME </th><th> FATHER/HUSBAND NAME</th><th>COMMENT</th>");

                    break;
                case ListItemType.Item:

                    lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["Emloyee_Name"] + " </td><td>" + ds.Tables[0].Rows[ctr]["MIDDLE_NAME"] + " </td><td>" + ds.Tables[0].Rows[ctr]["Comments"] + " </td>");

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


    protected void lnk_download_Command(object sender, CommandEventArgs e)
    {
        string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ',' });

        string ee_code = d.getsinglestring("SELECT MAX(emp_code) FROM  `pay_employee_master`WHERE comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddlunitclient1.SelectedValue + "' and EMP_CURRENT_STATE = '" + ddl_gv_statewise.SelectedValue + "' and unit_code = '" + ddl_gv_branchwise.SelectedValue + "'");

        string data = d.getsinglestring(" select employee_upload from pay_employee_master where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddlunitclient1.SelectedValue + "' and EMP_CURRENT_STATE = '" + ddl_gv_statewise.SelectedValue + "' and unit_code = '" + ddl_gv_branchwise.SelectedValue + "' and emp_code = '" + ee_code + "' and employee_upload is not null  ");
        string filename = data;

        if (filename != "")
        {
            downloadfile(filename);

        }

        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attachment File Cannot Be Uploaded !!!')", true);
        }


    }


    protected void downloadfile(string filename)
    {

        //I03526_25.jpg
        //I03118_25
        try
        {
            var result = filename.Substring(filename.Length - 4);
            if (result.Contains("jpeg"))
            {
                result = ".jpeg";
            }

            string path2 = Server.MapPath("~\\employee_upload\\" + filename);
            //  string unitName = stamp_copy + "-Attendance" + result;
            Response.Clear();
            Response.ContentType = "Application/xls/xlsx";
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + filename);
            Response.TransmitFile("~\\employee_upload\\" + filename);
            Response.WriteFile(path2);
            HttpContext.Current.ApplicationInstance.CompleteRequest();
            Response.End();
            Response.Close();


        }
        catch (Exception ex) { }
    }


}