using System;
using System.Web.UI;
using MySql.Data.MySqlClient;
using System.Data;
using System.IO;
using System.Web.UI.WebControls;
using System.Threading;
using System.Net.Mail;
using System.Collections.Generic;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Web;

public partial class Employee_salary_details : System.Web.UI.Page
{
    ReportDocument crystalReport = new ReportDocument();
    DAL d = new DAL();
    DAL d1 = new DAL();
    DAL d2 = new DAL();
    DAL d3 = new DAL();
    DAL d4 = new DAL();
    string where11 = "";

    public MySqlDataReader drmax = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        btn_download.Visible = false;
        if (Session["COMP_CODE"] == null || Session["COMP_CODE"].ToString() == "")
        {
            Response.Redirect("Login_Page.aspx");
        }
        if (!IsPostBack)
        {


            send_joining_letter_panel.Visible = false;
            send_relieving_letter_panel.Visible = false;
            ddl_client.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select client_name, client_code from pay_client_master where comp_code='" + Session["comp_code"] + "'  AND  client_code in(select distinct(client_code) from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE in (" + Session["REPORTING_EMP_SERIES"].ToString() + ")) ORDER BY client_code", d.con);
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
                }
                dt_item.Dispose();
                d.con.Close();
                ddl_client.Items.Insert(0, "Select");
                ddl_state.Items.Insert(0, "ALL");
                ddl_unitcode.Items.Insert(0, "Select");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();
            }
            hide_dropdown.Visible = false;
            // termination letter
            btn_new_terminal_Click(null, null);
            //

            //  termination_gv();

        }




    }
    protected void ddl_client_SelectedIndexChanged(object sender, EventArgs e)
    {
        send_joining_letter_panel.Visible = true;
        send_relieving_letter_panel.Visible = true;
        if (ddl_client.SelectedValue != "ALL")
        {

            d1.con1.Open();
            ddl_state.Items.Clear();
            try
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
                MySqlDataAdapter MySqlDataAdapter = new MySqlDataAdapter("SELECT distinct state FROM pay_designation_count where CLIENT_CODE = '" + ddl_client.SelectedValue + "' and state in (select state_name from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE in(" + Session["REPORTING_EMP_SERIES"].ToString() + ") AND client_code='" + ddl_client.SelectedValue + "')  ORDER BY STATE", d1.con1);
                DataSet DS = new DataSet();
                MySqlDataAdapter.Fill(DS);
                ddl_state.DataSource = DS;
                ddl_state.DataBind();
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
                ddl_state.Items.Insert(0, "ALL");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con1.Close();
            }


            ddl_unitcode.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client.SelectedValue + "' AND state_name ='" + ddl_state.SelectedValue + "' and UNIT_CODE in(select UNIT_CODE from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE='" + Session["LOGIN_ID"].ToString() + "' AND client_code='" + ddl_client.SelectedValue + "' AND state_name='" + ddl_state.SelectedValue + "') ORDER BY UNIT_CODE", d.con);
            d.con.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_unitcode.DataSource = dt_item;
                    ddl_unitcode.DataTextField = dt_item.Columns[0].ToString();
                    ddl_unitcode.DataValueField = dt_item.Columns[1].ToString();
                    ddl_unitcode.DataBind();
                }
                dt_item.Dispose();
                d.con.Close();
                ddl_unitcode.Items.Insert(0, "ALL");
                ddl_unitcode.SelectedIndex = 0;
                ddl_state_SelectedIndexChanged(null, null);
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();
                left_employee_reliving_latter(1);
            }

        }
        display_gv_for_download();
        display_gv_relieving_download();
        display_gv_offer_letter();


    }
    protected void btnclose_Click(object sender, EventArgs e)
    {
        Response.Redirect("Home.aspx");
    }
    protected void ddl_state_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_client.SelectedValue != "ALL")
        {
            ddl_unitcode.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client.SelectedValue + "' and pay_unit_master.state_name = '" + ddl_state.SelectedValue + "' and  pay_unit_master.UNIT_CODE  in ( select UNIT_CODE from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE in(" + Session["REPORTING_EMP_SERIES"].ToString() + ") AND client_code='" + ddl_client.SelectedValue + "' AND state_name='" + ddl_state.SelectedValue + "')   ORDER BY pay_unit_master.state_name", d.con);
            d.con.Open();
            try
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_unitcode.DataSource = dt_item;
                    ddl_unitcode.DataTextField = dt_item.Columns[0].ToString();
                    ddl_unitcode.DataValueField = dt_item.Columns[1].ToString();
                    ddl_unitcode.DataBind();
                }
                dt_item.Dispose();
                d.con.Close();
                ddl_unitcode.Items.Insert(0, "Select");
                ddl_unitcode.Items.Insert(1, "ALL");
                ddl_unitcode.SelectedIndex = 0;
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();
                left_employee_reliving_latter(2);
                display_gv_for_download();
                display_gv_relieving_download();
            }
        }
    }
    protected void btn_send_email_Click(object sender, EventArgs e)
    {
        try { ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true); }
        catch { }
        create_letter_pdf("", 1);
        display_gv_for_download();
    }
    private void create_letter_pdf(string unit_code, int counter1)
    {
        string joining_letter_list = "";
        string inlist = null, duplicate_unit = null;
        try
        {
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);

            //string unit_code_join1 = null;
            //string unit_code1 = "";
            //string where1 = " client_code = '" + ddl_client.SelectedValue + "' and state_name = '" + ddl_state.SelectedValue + "'";
            //if (ddl_unitcode.SelectedValue != "ALL")
            //{
            //    unit_code_join1 = "" + ddl_unitcode.SelectedValue + "";
            //}
            //else
            //{
            //    unit_code_join1 = d.getsinglestring("select group_concat( unit_code) from pay_unit_master where " + where1 + " ");
            //    unit_code_join1 = unit_code_join1.Replace(",", "','");
            //    //where = where + " and unit_code in('" + unit + "')";
            //}

            ////string emp1 = d.getsinglestring("select count(emp_code) from pay_employee_master where comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code in('" + unit_code_join1 + "') AND (`left_date` IS NULL) and joining_letter_email='1' and legal_flag='2'");

            ////string emp2 = d.getsinglestring("select count(emp_code) from pay_employee_master where comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code in('" + unit_code_join1 + "')  AND (`left_date` IS NULL)");

            ////if (emp1 == emp2)
            ////{
            ////    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('joining Letter is Already Send!!');", true);
            ////    return;
            ////}

            //string where = "client_code = '" + ddl_client.SelectedValue + "'";
            //if (unit_code == "")
            //{
            //    if (ddl_state.SelectedValue != "ALL") { where = where + " and state_name = '" + ddl_state.SelectedValue + "'"; }
            //    if (ddl_unitcode.SelectedValue != "ALL") 
            //    { 
            //        //where = where + " and unit_code = '" + ddl_unitcode.SelectedValue + "'"; 
            //        unit_code1= "'" + ddl_unitcode.SelectedValue + "'";

            //    }

            //    if (ddl_unitcode.SelectedValue == "ALL")
            //    {
            //        string unit = null;
            //        unit = d.getsinglestring("select group_concat( unit_code) from pay_unit_master where " + where + " ");
            //        unit = unit.Replace(",", "','");

            //        // comment 24/12 where = where + " and unit_code in('" + unit + "')";
            //        unit_code1 = "'" + unit + "'";
            //    }

            //}
            //else
            //{
            //   // comment 24/12  where = "comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code = '" + unit_code + "'";
            //    where = "comp_code = '" + Session["COMP_CODE"].ToString() + "'";
            //    unit_code1 = "'" + unit_code + "'";
            //}
            // var foos = "Foo1,Foo2,Foo3";

            //string[] all_unit = unit_code1;
            //all_unit = all_unit.splite(',');



            foreach (GridViewRow gvrow in download_gv.Rows)
            {
                string Record_no = (string)download_gv.DataKeys[gvrow.RowIndex].Value;
                unit_code = download_gv.Rows[gvrow.RowIndex].Cells[7].Text;
                var checkbox = gvrow.FindControl("chk_record") as CheckBox;


                if (checkbox.Checked == true)
                {
                    if (unit_code != duplicate_unit)
                    {
                        inlist = inlist + "'" + unit_code + "',";
                        duplicate_unit = unit_code;
                    }
                    joining_letter_list = joining_letter_list + "'" + Record_no + "',";
                }
                else
                {
                    Record_no = "";
                }
            }

            if (joining_letter_list == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please Select Atleast One Record !!!')", true);
                return;
            }
            if (joining_letter_list.Length > 0)
            {
                joining_letter_list = joining_letter_list.Substring(0, joining_letter_list.Length - 1);
            }
            else { joining_letter_list = "''"; }

            string[] invoice_no = joining_letter_list.Split(',');

            if (inlist.Length > 0)
            {
                inlist = inlist.Substring(0, inlist.Length - 1);
            }
            else { inlist = "''"; }



            var unit_Array = inlist.Split(',');
            foreach (string obj in unit_Array)
            {
                d.con1.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT comp_code, unit_code FROM pay_unit_master WHERE branch_status = 0 and   unit_code=" + obj + " and comp_code='" + Session["comp_code"].ToString() + "'", d.con1);
                MySqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ReportDocument crystalReport = new ReportDocument();
                    string query = null;

                    string leftfooterpath = null;
                    string stamppath = null;
                    if (Session["COMP_CODE"].ToString() == "C02")
                    {
                        crystalReport.Load(Server.MapPath("~/joining_letter.rpt"));
                        leftfooterpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_footer1.png");
                        stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_stamp.png");
                    }
                    else
                    {
                        if (ddl_client.SelectedValue == "BAGIC_OC")
                        {
                            crystalReport.Load(Server.MapPath("~/joining_letter_oc1.rpt"));
                            leftfooterpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer1.png");
                            stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_stamp.jpg");
                        }
                        else
                        {
                            crystalReport.Load(Server.MapPath("~/joining_letter1.rpt"));
                            leftfooterpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer1.png");
                            stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_stamp.jpg");
                        }
                    }
                    leftfooterpath = leftfooterpath.Replace("\\", "\\\\");
                    stamppath = stamppath.Replace("\\", "\\\\");
                    string companyimagepath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\") + d.getsinglestring("SELECT comp_logo from pay_company_master where comp_code = '" + dr.GetValue(0).ToString() + "'");
                    crystalReport.DataDefinition.FormulaFields["company_image_path"].Text = @"'" + companyimagepath + "'";
                    //comment 24/12
                    //string unit_code_join = null;
                    //if (ddl_unitcode.SelectedValue != "ALL")
                    //{
                    //    unit_code_join = "" + ddl_unitcode.SelectedValue + "";
                    //}
                    //else
                    //{
                    //    unit_code_join = d.getsinglestring("select group_concat( unit_code) from pay_unit_master where " + where + " ");
                    //    unit_code_join = unit_code_join.Replace(",", "','");
                    //    //where = where + " and unit_code in('" + unit + "')";
                    //}



                    string emp = d.getsinglestring("select count(emp_code) from pay_employee_master where comp_code = '" + Session["COMP_CODE"].ToString() + "' and emp_code in(" + joining_letter_list + ") AND (`left_date` IS NULL) and joining_letter_email='1' and legal_flag='2'");

                    string emp_code = d.getsinglestring("select count(emp_code) from pay_employee_master where comp_code = '" + Session["COMP_CODE"].ToString() + "' and emp_code in(" + joining_letter_list + ")  AND (`left_date` IS NULL)");

                    if (emp == emp_code)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('joining Letter is Already Send!!');", true);
                        return;
                    }

                    query = "SELECT concat('THIS IS TO BE INFORM YOU THAT WE ARE ',pay_company_master.company_name,', @@@@@@@@EMPLOYEE NAME - ',pay_employee_master.emp_name,'  @@@@@@@@EMPLOYEE ID - ',pay_employee_master.id_as_per_dob,' @@@@@@@@DESIGNATION - ',pay_grade_master.grade_desc,' @@@@@@@@DEPLOYED CLIENT & ADDRESS - ',pay_client_master.client_name,' ',pay_unit_master.unit_add2,'. @@@@@@@@JOINING DATE -  ',upper(DATE_FORMAT(pay_employee_master.joining_date, '%D %b %Y'))) as 'rightfooterpath', pay_employee_master.emp_name,pay_grade_master.grade_desc, pay_client_master.client_name, pay_unit_master.unit_name, pay_unit_master.unit_add2, pay_employee_master.id_as_per_dob AS 'ihmscode', DATE_FORMAT(pay_employee_master.joining_date, '%d-%m-%Y') AS 'joining_date', upper(pay_company_master.company_name) as company_name, upper(pay_company_master.address1) as address1, pay_company_master.city,  pay_company_master.state, pay_unit_master.state_name, pay_company_master.company_contact_no, pay_company_master . address1  as  address ,'" + leftfooterpath + "' as 'leftfooterpath' ,'" + stamppath + "' as 'stappath',CONCAT(UPPER( pay_company_master . company_name ), ',',  pay_company_master . address1 , ',',  pay_company_master . city , ',',  pay_company_master . state ) AS 'emp_name' FROM pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_company_master ON pay_employee_master.comp_code = pay_company_master.comp_code INNER JOIN pay_grade_master ON pay_employee_master.comp_code = pay_grade_master.comp_code AND pay_employee_master.grade_code = pay_grade_master.grade_code where  pay_unit_master.unit_code in(" + obj + ") and pay_employee_master.comp_code='" + dr.GetValue(0).ToString() + "' and emp_code in(" + joining_letter_list + ") and pay_employee_master.employee_type IN ('Permanent') and joining_letter_email = 0 and left_date is null and pay_employee_master.legal_flag=2";

                    System.Data.DataTable dt = new System.Data.DataTable();
                    MySqlCommand cmd1 = new MySqlCommand(query);
                    MySqlDataReader sda = null;
                    cmd1.Connection = d.con;
                    d.con.Open();
                    sda = cmd1.ExecuteReader();
                    dt.Load(sda);
                    d.con.Close();
                    string body = "";
                    if (dt.Rows.Count > 0)
                    {
                        int i = 0;
                        body = "<B><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>Hi, <p>Please find the attached Joining Letter for the following employees. </FONT></FONT></FONT></B><p><Table border =1><tr><th><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>SR. No.</FONT></FONT></FONT></th><th><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>Client Name.</FONT></FONT></FONT></th><th><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>state Name.</FONT></FONT></FONT></th><th><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>Location Name.</FONT></FONT></FONT></th><th><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>EMPLOYEE NAME</FONT></FONT></FONT></th><th><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>DESIGNATION</FONT></FONT></FONT></th></tr>";
                        foreach (DataRow row in dt.Rows)
                        {
                            body = body + "<tr><td><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>" + ++i + "</FONT></FONT></FONT></td><td><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>" + row["client_name"].ToString() + "</FONT></FONT></FONT></td><td><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>" + row["state_name"].ToString() + "</FONT></FONT></FONT></td><td><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>" + row["unit_name"].ToString() + "</FONT></FONT></FONT></td><td><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>" + row["EMP_NAME"].ToString() + "</FONT></FONT></FONT></td><td><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>" + row["grade_desc"].ToString() + "</FONT></FONT></FONT></td></tr>";
                        }
                        body = body + "</Table> <p>";
                        crystalReport.Refresh();
                        crystalReport.SetDataSource(dt);
                        if (ddl_client.SelectedValue == "BAGIC_OC")
                        {
                            crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Joining_letter_oc.pdf");

                        }
                        else
                        {
                            crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Joining_letter.pdf");

                        }

                        crystalReport.Close();
                        crystalReport.Clone();
                        crystalReport.Dispose();
                        GC.Collect();
                        GC.WaitForPendingFinalizers();

                        try
                        {
                            string chk_client_mailid = "";
                            chk_client_mailid = d.getsinglestring("select email_id,password from pay_client_master where client_code = '" + ddl_client.SelectedValue + "'");
                            if (chk_client_mailid == "")
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Check Client Email ID');", true);
                                return;
                            }
                            d.con.Open();
                            MySqlCommand cmdnew = new MySqlCommand("SET SESSION group_concat_max_len = 100000;SELECT cast(group_concat(distinct head_email_id) as char), head_name, pay_branch_mail_details.client_code, pay_branch_mail_details.comp_code, pay_branch_mail_details.state,pay_unit_master.zone,pay_zone_master.field5 FROM pay_branch_mail_details inner join pay_unit_master on pay_unit_master.comp_code = pay_branch_mail_details.comp_code and pay_unit_master.unit_code = pay_branch_mail_details.unit_code left outer join pay_zone_master on pay_zone_master.comp_code = pay_unit_master.comp_code and pay_zone_master.client_code = pay_unit_master.client_code and pay_zone_master.Region = pay_unit_master.zone and type = 'REGION' where pay_branch_mail_details.comp_code = '" + dr.GetValue(0).ToString() + "' and pay_branch_mail_details.unit_code = '" + dr.GetValue(1).ToString() + "'", d.con);
                            MySqlDataReader drnew = cmdnew.ExecuteReader();
                            System.Data.DataTable DataTable1 = new System.Data.DataTable();
                            DataTable1.Load(drnew);
                            d.con.Close();
                            foreach (DataRow row in DataTable1.Rows)
                            {
                                mail_send(row[0].ToString(), row[1].ToString(), row[2].ToString(), row[3].ToString(), 3, "IH&MS - Joining Letters", ddl_state.SelectedValue, dr.GetValue(1).ToString(), counter1, body, row[6].ToString(), joining_letter_list);
                            }
                            //if (!IsEmptyGrid(DataTable1))
                            //{

                            //}
                            //else
                            //{
                            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Branch Head Email ID');", true);
                            //    return;
                            //}
                        }
                        catch (Exception ex) { throw ex; }
                        finally { d.con.Close(); }
                    }
                }
                d.con1.Close();
            }


            string select_not_sendemail = d.getsinglestring("select group_concat(distinct  pay_unit_master.unit_name) FROM pay_employee_master INNER JOIN pay_unit_master ON pay_unit_master.unit_code = pay_employee_master.unit_code AND pay_unit_master.comp_code = pay_employee_master.comp_code WHERE pay_employee_master.client_code = '" + ddl_client.SelectedValue + "' AND pay_employee_master.UNIT_CODE IN (" + inlist + ") and emp_code in(" + joining_letter_list + ") AND joining_letter_email = 0 AND left_date IS NULL AND pay_employee_master.legal_flag = 2 AND `employee_type` IN ('Permanent')");
            if (select_not_sendemail != "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Check Internet Connection or  Branch Mail ID For " + select_not_sendemail + "  ');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Email Sent successfully!!');", true);
            }

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
            d.con1.Close();

            if (ddl_client.SelectedValue == "BAGIC_OC")
            {
                File.Delete(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Joining_letter_oc.pdf");
            }
            else
            {
                File.Delete(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Joining_letter.pdf");
            }
        }
    }
    private Boolean IsEmptyGrid(DataTable datatable)
    {
        for (int i = 0; i < datatable.Rows.Count; i++)
        {
            for (int j = 0; j < datatable.Columns.Count; j++)
            {
                if (!string.IsNullOrEmpty(datatable.Rows[i][j].ToString()))
                    return false;
            }
        }
        return true;
    }
    protected void mail_send(string head_email_id, string head_email_name, string client_name, string comp_code, int counter, string subject, string state_name, string unit_code, int counter1, string body1, string h_email_id, string emp_code)
    {
        List<string> list1 = new List<string>();
        string from_emailid = "", password = "";
        try
        {

            where11 = "";
            int result = 0;
            d.con.Open();
            MySqlCommand cmd = new MySqlCommand("select email_id,password from pay_client_master where client_code = '" + client_name + "' ", d.con);
            MySqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                from_emailid = dr.GetValue(0).ToString();
                password = dr.GetValue(1).ToString();
            }
            dr.Close();
            d.con.Close();
            if (!(from_emailid == "") || !(password == ""))
            {
                string body = body1;
                string name = d.getsinglestring("select group_concat( Field4 ,'<br />', Field5 ,'<br />Mobile - ', Field6 , '<br />Immediate Manager - Nisha Dave(manager@ihmsindia.com)</FONT></FONT></FONT></B>') as 'ss' from pay_zone_master where type='client_Email' and  Field1 = 'Admin' and client_code='" + client_name + "' and comp_code='" + Session["comp_code"].ToString() + "'");
                body = body + "<B><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2><br />Thanks & Regards,<br />" + name + "";

                //if (client_name == "BALIC")
                //{
                //    body = body + "<B><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2><br />Thanks & Regards,<br />Santosh Ghurade<br />Admin and OPS<br />Mobile - 9325431471<br />Immediate Manager - Jayati Roy(jayatiroy@ihmsindia.com)</FONT></FONT></FONT></B>";
                //}
                //else if (client_name == "BAGIC")
                //{
                //    body = body + "<B><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2><br />Thanks & Regards,<br />Samiksha<br />Admin and OPS<br />Mobile - 9067159872<br />Immediate Manager - Jayati Roy(jayatiroy@ihmsindia.com)</FONT></FONT></FONT></B>";
                //}
                //else if (client_name == "MAX" || client_name == "AEG" || client_name == "5" || client_name == "7" || client_name == "8" || client_name == "ICICI HK" || client_name == "ESFB" || client_name == "TBZ")
                //{
                //    body = body + "<B><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2><br />Thanks & Regards,<br />SNEHAL GHADGE<br />Admin and OPS<br />Mobile - 8308925811<br />Immediate Manager - Jayati Roy(jayatiroy@ihmsindia.com)</FONT></FONT></FONT></B>";
                //}
                //else if (client_name == "RLIC HK" || client_name == "RCFL" || client_name == "RCPL")
                //{
                //    body = body + "<B><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2><br />Thanks & Regards,<br />CHAITALI<br />Admin and OPS<br />Mobile - 8805814003<br />Immediate Manager - Jayati Roy(jayatiroy@ihmsindia.com)</FONT></FONT></FONT></B>";
                //}
                //else if (client_name == "SUD" || client_name == "UTKARSH" || client_name == "HDFC" || client_name == "TAVISKA" || client_name == "SUN" || client_name == "DAF" || client_name == "TBML" || client_name == "BRLI")
                //{
                //    body = body + "<B><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2><br />Thanks & Regards,<br />SNEHAL GHADGE<br />Admin and OPS<br />Mobile - 8308925811<br />Immediate Manager - Jayati Roy(jayatiroy@ihmsindia.com)</FONT></FONT></FONT></B>";
                //}
                //else if (client_name == "4" || client_name == "RBL")
                //{
                //    body = body + "<B><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2><br />Thanks & Regards,<br />RAHUL<br />Admin and OPS<br />Mobile - 7057919614<br />Immediate Manager - Jayati Roy(jayatiroy@ihmsindia.com)</FONT></FONT></FONT></B>";
                //}
                using (MailMessage mailMessage = new MailMessage())
                {
                    SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com");
                    mailMessage.From = new MailAddress(from_emailid);

                    if (head_email_id != "")
                    {

                        mailMessage.To.Add(head_email_id);

                        if (!h_email_id.Equals(""))
                        {
                            mailMessage.CC.Add(h_email_id);
                        }
                        //mailMessage.CC.Add("kpatel@ihms.co.in");
                        mailMessage.Subject = subject;
                        mailMessage.Body = body;
                        if (counter1 == 1)
                        {
                            if (ddl_client.SelectedValue == "BAGIC_OC")
                            {
                                mailMessage.Attachments.Add(new Attachment(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Joining_letter_oc.pdf"));
                            }
                            else
                            {
                                mailMessage.Attachments.Add(new Attachment(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Joining_letter.pdf"));
                            }
                        }

                        if (counter1 == 5)
                        {
                            if (ddl_client.SelectedValue == "Staff" || ddl_client.SelectedValue == "IHMS")
                            {
                                mailMessage.Attachments.Add(new Attachment(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "offer_letter.pdf"));
                            }
                        
                        }
                        mailMessage.IsBodyHtml = true;
                        SmtpServer.Port = 587;
                        SmtpServer.Credentials = new System.Net.NetworkCredential(from_emailid, password);
                        SmtpServer.EnableSsl = true;
                        SmtpServer.Send(mailMessage);
                        string emp_in = "";
                        if (emp_code != "")
                        {
                            emp_in = "  and emp_code in(" + emp_code + ")";
                        }
                        if (counter1 == 1)
                        {
                            result = d.operation("update pay_employee_master set joining_letter_email =1, joining_letter_sent_date = now() where comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code='" + unit_code + "' " + emp_in + "  AND employee_type IN ('Permanent') AND `pay_employee_master`.`legal_flag` = '2' and left_date is null ");

                        }
                        else if (counter1 == 2)
                        {
                            d.operation("insert into client_feedback (comp_code, client_code, unit_code, month, year) values ('" + Session["COMP_CODE"].ToString() + "','" + ddl_client.SelectedValue + "','" + unit_code + "','" + txt_monthyear.Text.Substring(0, 2) + "','" + txt_monthyear.Text.Substring(3) + "')");
                        }
                        if (counter1 == 5) 
                        {
                            string where_client_code = "";
                            if (Session["comp_code"].ToString() == "C01")
                            {

                                where_client_code = "Staff";

                            }
                            else
                                if (Session["comp_code"].ToString() == "C02")
                                {

                                    where_client_code = "IHMS";
                                }

                            result = d.operation("update pay_employee_master set offer_letter_email =1 where comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code='" + unit_code + "' " + emp_in + "    and left_date is null and pay_employee_master.client_code = '" + where_client_code + "' ");
                        
                        }
                        try
                        {
                            //if (result > 0)
                            //{
                            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Email Sent successfully!!');", true);
                            //}

                        }
                        catch
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error in Sending Email !!');", true);
                            return;

                        }
                        Thread.Sleep(500);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter  Email ID For " + head_email_name + "');", true);
                        return;
                    }
                }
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

    protected void btn_emails_not_sent_Click(object sender, EventArgs e)
    {

        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
        string where = "pay_unit_master.client_code = '" + ddl_client.SelectedValue + "'";
        string unit_code1 = "";
        if (ddl_state.SelectedValue != "ALL") { where = where + " and pay_unit_master.state_name = '" + ddl_state.SelectedValue + "'"; }
        //if (ddl_unitcode.SelectedValue != "ALL") { where = where + " and pay_unit_master.unit_code = '" + ddl_unitcode.SelectedValue + "'"; }

        if (ddl_unitcode.SelectedValue == "ALL")
        {
            string unit = null;
            unit = d.getsinglestring("select group_concat( unit_code) from pay_unit_master where " + where + " ");
            unit = unit.Replace(",", "','");

            // comment 24/12 where = where + " and unit_code in('" + unit + "')";
            unit_code1 = "" + unit + "";
        }
        else
        {
            unit_code1 = "" + ddl_unitcode.SelectedValue + "";
            //unit_code1 = where;
        }
        MySqlDataAdapter MySqlDataAdapter1 = new MySqlDataAdapter("SELECT (SELECT client_name FROM pay_client_master WHERE pay_client_master.client_code = pay_employee_master.client_code ) as 'client_code', pay_unit_master.state_name, unit_name, emp_name , IF( joining_letter_email = 0, 'NO', 'YES') AS 'joining_letter_email', DATE_FORMAT( joining_letter_sent_date , '%d/%m/%Y') AS 'joining_letter_sent_date' FROM pay_employee_master inner join pay_unit_master on pay_unit_master.unit_code = pay_employee_master.unit_code and pay_unit_master.comp_code = pay_employee_master.comp_code WHERE " + where + "   AND `pay_employee_master`.`unit_code` IN ('" + unit_code1 + "') and left_date is null and pay_employee_master.legal_flag=2  AND `employee_type` IN ('Permanent') order by 1,2,3,4", d.con1);
        try
        {
            DataTable DS1 = new DataTable();
            d.con1.Open();
            MySqlDataAdapter1.Fill(DS1);
            gv_itemslist.DataSource = DS1;
            gv_itemslist.DataBind();
            d.con1.Close();
        }
        catch (Exception ex) { throw ex; }
        finally { d.con1.Close(); }
    }

    protected void gv_itemslist_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
        }
    }
    protected void gv_itemslist_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_itemslist.UseAccessibleHeader = false;
            gv_itemslist.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }//vinod dont apply catch
    }

    protected void btn_send_feedback_link_Click(object sender, System.EventArgs e)
    {
        try
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);

            string where = "client_code = '" + ddl_client.SelectedValue + "'";
            string where1 = where;
            if (ddl_state.SelectedValue != "ALL") { where = where + " and state_name = '" + ddl_state.SelectedValue + "'"; }
            if (ddl_unitcode.SelectedValue != "ALL")
            {
                where = where + " and unit_code = '" + ddl_unitcode.SelectedValue + "'";
                where1 = where1 + " and unit_code = '" + ddl_unitcode.SelectedValue + "'";
            }
            d.con1.Open();
            MySqlCommand cmd = new MySqlCommand("SELECT comp_code, unit_code FROM pay_unit_master WHERE unit_code not in (select unit_code from client_feedback where " + where1 + " and month=" + txt_monthyear.Text.Substring(0, 2) + " and year='" + txt_monthyear.Text.Substring(3) + "' ) and " + where, d.con1);
            MySqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                try
                {
                    string chk_client_mailid = "";
                    chk_client_mailid = d.getsinglestring("select email_id,password from pay_client_master where client_code = '" + ddl_client.SelectedValue + "'");
                    if (chk_client_mailid == "")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Check Client Email ID');", true);
                        return;
                    }
                    string body = "";

                    d.con.Open();
                    MySqlCommand cmdnew = new MySqlCommand("SET SESSION group_concat_max_len = 100000;select cast(group_concat(distinct head_email_id) as char), head_name, client_code,comp_code,state from pay_branch_mail_details where comp_code = '" + dr.GetValue(0).ToString() + "' and unit_code = '" + dr.GetValue(1).ToString() + "'", d.con);
                    MySqlDataReader drnew = cmdnew.ExecuteReader();
                    System.Data.DataTable DataTable1 = new System.Data.DataTable();
                    DataTable1.Load(drnew);
                    d.con.Close();
                    if (!IsEmptyGrid(DataTable1))
                    {
                        foreach (DataRow row in DataTable1.Rows)
                        {
                            //body = "Respected <b>" + row[1].ToString() + "</b>,<p>Thank you for using our services. We would like it if you could take two minutes to give us some feedback and share your input. <p>Please click <b><button><a href=http://ihms.biz/branch_feedback.aspx?A=" + dr.GetValue(0).ToString() + "&B=" + dr.GetValue(1).ToString() + "><span>here</span></a></button></b> for feedback.<p>";
                            body = "Respected <b>" + row[1].ToString() + "</b>,<p>Thank you for using our services. We would like it if you could take two minutes to give us some feedback and share your input. <p>Please click <b><button><a href=http://ihms.biz/branch_feedback.aspx?A=" + dr.GetValue(0).ToString() + "&B=" + dr.GetValue(1).ToString() + "&C=" + txt_monthyear.Text.Substring(0, 2) + "&D=" + txt_monthyear.Text.Substring(3) + "><span>here</span></a></button></b> for feedback.<p>";
                            //body = "Respected <b>" + row[1].ToString() + "</b>,<p>Thank you for using our services. We would like it if you could take two minutes to give us some feedback and share your input. <p>Please click <b><button><a href=http://localhost:52207/CeltPayroll/branch_feedback.aspx?A=" + dr.GetValue(0).ToString() + "&B=" + dr.GetValue(1).ToString() + "&C=" + txt_monthyear.Text.Substring(0, 2) + "&D=" + txt_monthyear.Text.Substring(3) + "><span>here</span></a></button></b> for feedback.<p>";

                            mail_send(row[0].ToString(), row[1].ToString(), row[2].ToString(), row[3].ToString(), 3, "IH&MS - Feedback Request", ddl_state.SelectedValue, dr.GetValue(1).ToString(), 2, body, "","");
                        }
                    }
                }
                catch (Exception ex) { throw ex; }
                finally { d.con.Close(); }

            }
            d.con1.Close();
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
            d.con1.Close();
        }

    }
    protected void btn_get_report_Click(object sender, System.EventArgs e)
    {
        hidtab.Value = "1";
        btn_download.Visible = true;
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
        string where = " and pay_unit_master.client_code = '" + ddl_client.SelectedValue + "'";
        if (ddl_state.SelectedValue != "ALL") { where = where + " and pay_unit_master.state_name = '" + ddl_state.SelectedValue + "'"; }
        if (ddl_unitcode.SelectedValue != "ALL") { where = where + " and pay_unit_master.unit_code = '" + ddl_unitcode.SelectedValue + "'"; }

        MySqlDataAdapter MySqlDataAdapter1 = new MySqlDataAdapter("select pay_unit_master.state_name, client_feedback.month,client_feedback.year, pay_unit_master.unit_name, if(client_feedback.unit_code is null,'NO','YES') as email_sent, round((feedback1+ feedback2+ feedback3+ feedback4+ feedback5)/5,0) as percent from pay_unit_master left join client_feedback on pay_unit_master.unit_code = client_feedback.unit_code and pay_unit_master.comp_code = client_feedback.comp_code where client_feedback.month = '" + txt_monthyear.Text + "'" + where, d.con1);
        try
        {
            DataTable DS1 = new DataTable();
            d.con1.Open();
            MySqlDataAdapter1.Fill(DS1);
            grd_feedback.DataSource = DS1;
            grd_feedback.DataBind();
            d.con1.Close();
        }
        catch (Exception ex) { throw ex; }
        finally { d.con1.Close(); }
    }
    protected void grd_feedback_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
        }
        e.Row.Cells[2].Text = getmonth(e.Row.Cells[2].Text);

    }
    protected void grd_feedback_PreRender(object sender, System.EventArgs e)
    {
        try
        {
            grd_feedback.UseAccessibleHeader = false;
            grd_feedback.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }//vinod dont apply catch
    }
    private string getmonth(string month)
    {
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
        return month;

    }
    protected void left_employee_reliving_latter(int i)
    {
        // hidtab.Value = "2";
        d1.con1.Open();
        ddl_left_employee.Items.Clear();
        //     ddl_left_emp_termination.Items.Clear();

        System.Data.DataTable dt_item = new System.Data.DataTable();

        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
        MySqlDataAdapter cmd_item = null;
        if (i == 1)
        {
            cmd_item = new MySqlDataAdapter("select  emp_code,emp_name  from pay_employee_master where comp_code='" + Session["comp_code"].ToString() + "' and client_code='" + ddl_client.SelectedValue + "' and ( LEFT_DATE  !='' or  LEFT_DATE  is not null) and employee_type='Permanent'  ", d1.con1);
        }
        else if (i == 2)
        {
            cmd_item = new MySqlDataAdapter("select  emp_code,emp_name  from pay_employee_master where comp_code='" + Session["comp_code"].ToString() + "' and client_code='" + ddl_client.SelectedValue + "' and ( LEFT_DATE  !='' or  LEFT_DATE  is not null) and client_wise_state='" + ddl_state.SelectedValue + "' and employee_type='Permanent'  ", d1.con1);
        }
        else if (i == 3)
        {
            cmd_item = new MySqlDataAdapter("select  emp_code,emp_name  from pay_employee_master where comp_code='" + Session["comp_code"].ToString() + "' and client_code='" + ddl_client.SelectedValue + "' and ( LEFT_DATE  !='' or  LEFT_DATE  is not null) and client_wise_state='" + ddl_state.SelectedValue + "' and unit_code='" + ddl_unitcode.SelectedValue + "' and employee_type='Permanent'  ", d1.con1);
        }

        try
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_left_employee.DataSource = dt_item;
                ddl_left_employee.DataTextField = dt_item.Columns[1].ToString();
                ddl_left_employee.DataValueField = dt_item.Columns[0].ToString();
                ddl_left_employee.DataBind();


            }
            dt_item.Dispose();
            d1.con1.Close();
            ddl_left_employee.Items.Insert(0, "Select");



            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con1.Close();

        }

    }
    protected void ddl_left_employee_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void ddl_unitcode_SelectedIndexChanged(object sender, EventArgs e)
    {
        left_employee_reliving_latter(3);

        termination_gv();
        display_gv_for_download();
        display_gv_relieving_download();
    }
    protected void btn_releiving_letter_Click(object sender, EventArgs e)
    {
        hidtab.Value = "2";
        try
        {

            string unit_code1 = null;
            string reliving_letter_list = "";
            foreach (GridViewRow gv_row in download_reliving.Rows)
            {
                string Record_no = (string)download_reliving.DataKeys[gv_row.RowIndex].Value;
                var checkbox = gv_row.FindControl("chk_record_reliving") as CheckBox;

                if (checkbox.Checked == true)
                {
                    reliving_letter_list = reliving_letter_list + "'" + Record_no + "',";

                }
                else
                {
                    Record_no = "";
                }

            }

            if (reliving_letter_list == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please Select Atleast One Record !!!')", true);
                return;
            }
            if (reliving_letter_list.Length > 0)
            {
                reliving_letter_list = reliving_letter_list.Substring(0, reliving_letter_list.Length - 1);
            }
            else { reliving_letter_list = "''"; }

            string[] invoice_no = reliving_letter_list.Split(',');

            string downloadname = "Relieving_Letter_" + ddl_client.SelectedItem;
            crystalReport.Load(Server.MapPath("~/relive_letter.rpt"));
            string headerimagepath1 = null;
            string footerimagepath1 = null;
            string footerimagepath2 = null;
            // string stamppath = null;
            if (Session["COMP_CODE"].ToString() == "C02")
            {
                // crystalReport.Load(Server.MapPath("~/relive_letter.rpt"));  C02_stamp.png
                headerimagepath1 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_header.png");
                footerimagepath1 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_stamp.png");
                footerimagepath2 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_footer.png");
                crystalReport.DataDefinition.FormulaFields["headerimagepath1"].Text = @"'" + headerimagepath1 + "'";
                crystalReport.DataDefinition.FormulaFields["footerimagepath1"].Text = @"'" + footerimagepath1 + "'";
                crystalReport.DataDefinition.FormulaFields["footerimagepath2"].Text = @"'" + footerimagepath2 + "'";
            }
            else
            {
                // crystalReport.Load(Server.MapPath("~/relive_letter.rpt")); C01_stamp.JPG 
                headerimagepath1 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_header.png");
                footerimagepath1 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_stamp.JPG");
                footerimagepath2 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer.png");
                crystalReport.DataDefinition.FormulaFields["headerimagepath1"].Text = @"'" + headerimagepath1 + "'";
                crystalReport.DataDefinition.FormulaFields["footerimagepath1"].Text = @"'" + footerimagepath1 + "'";
                crystalReport.DataDefinition.FormulaFields["footerimagepath2"].Text = @"'" + footerimagepath2 + "'";
            }
            string emp = d.getsinglestring("select count(emp_code) from pay_employee_master where comp_code = '" + Session["COMP_CODE"].ToString() + "' and emp_code in(" + reliving_letter_list + ") AND reliving_letter_mail_flag='1' ");

            string emp_code = d.getsinglestring("select count(emp_code) from pay_employee_master where comp_code = '" + Session["COMP_CODE"].ToString() + "' and emp_code in(" + reliving_letter_list + ")  ");

            if (emp == emp_code)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Reliving Letter is Already Send!!');", true);
                return;
            }
            System.Data.DataTable dt = new System.Data.DataTable();
            MySqlCommand cmd = new MySqlCommand("SELECT distinct CLIENT_NAME,a.comp_code,a.EMP_NAME,date_format(a.JOINING_DATE,'%d/%m/%Y') as 'JOINING_DATE',a.EMP_CODE,pay_grade_master.GRADE_DESC AS GRADE_DESC, date_format(a.LEFT_DATE,'%d/%m/%Y') as 'LEFT_DATE',(select emp_name from pay_employee_master b where b.emp_code = a.REPORTING_TO) as REPORTING_TO, pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2,pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE,pay_company_master.COMPANY_CONTACT_NO as COMPANY_CONTACT_NO FROM pay_employee_master a INNER JOIN pay_company_master ON a.comp_code = pay_company_master.comp_code INNER JOIN pay_grade_master ON a.GRADE_CODE =pay_grade_master.GRADE_CODE  inner join pay_client_master on  a.CLIENT_CODE=pay_client_master.CLIENT_CODE WHERE a.EMP_CODE in (" + reliving_letter_list + ") AND a.comp_code='" + Session["comp_code"].ToString() + "' and a.employee_type = 'Permanent'");
            MySqlDataReader sda = null;
            cmd.Connection = d.con;
            d.con.Open();
            try
            {
                sda = cmd.ExecuteReader();
                dt.Load(sda);
                d.con.Close();
            }
            catch (Exception ex) { throw ex; }
            finally { d.con.Close(); }
            if (dt.Rows.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Employee Should be Permanent!!');", true);
                return;
            }
            string body = "";
            int i = 0;
            body = "<B><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>Hi, <p>Please find the attached Releiving Letter for the following employees. </FONT></FONT></FONT></B><p><Table border =1><tr><th><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>SR. No.</FONT></FONT></FONT></th><th><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>Client Name.</FONT></FONT></FONT></th><th><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>state Name.</FONT></FONT></FONT></th><th><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>EMPLOYEE NAME</FONT></FONT></FONT></th><th><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>DESIGNATION</FONT></FONT></FONT></th></tr>";
            foreach (DataRow row in dt.Rows)
            {
                body = body + "<tr><td><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>" + ++i + "</FONT></FONT></FONT></td><td><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>" + row["client_name"].ToString() + "</FONT></FONT></FONT></td><td><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>" + row["state"].ToString() + "</FONT></FONT></FONT></td><td><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>" + row["EMP_NAME"].ToString() + "</FONT></FONT></FONT></td><td><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>" + row["grade_desc"].ToString() + "</FONT></FONT></FONT></td></tr>";
            }
            body = body + "</Table> <p>";
            crystalReport.SetDataSource(dt);
            crystalReport.Refresh();
            crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + downloadname + ".pdf");
            crystalReport.Close();
            crystalReport.Clone();
            crystalReport.Dispose();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            //string body = "<B><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>Dear Sir/Madam, <p>Please find the attached Releiving letter of " + ddl_left_employee.SelectedItem.Text + ". </FONT></FONT></FONT></B><p>";
            try
            {
                d.con.Open();
                MySqlCommand cmdnew = new MySqlCommand("SET SESSION group_concat_max_len = 100000;select cast(group_concat(distinct head_email_id) as char), head_name, pay_branch_mail_details.client_code,pay_branch_mail_details.comp_code,state ,emp_name from pay_branch_mail_details  inner JOIN pay_employee_master ON pay_branch_mail_details.unit_code = pay_employee_master.unit_code AND pay_branch_mail_details.comp_code = pay_employee_master.comp_code where pay_branch_mail_details.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND emp_code IN (" + reliving_letter_list + ")", d.con);
                MySqlDataReader drnew = cmdnew.ExecuteReader();
                System.Data.DataTable DataTable1 = new System.Data.DataTable();
                DataTable1.Load(drnew);
                d.con.Close();
                if (!IsEmptyGrid(DataTable1))
                {
                    foreach (DataRow row in DataTable1.Rows)
                    {
                        if (!row[0].ToString().Equals(""))
                        {

                            string from_emailid = "";
                            string password = "";
                            d.con.Open();
                            try
                            {
                                cmd = new MySqlCommand("select email_id,password from pay_client_master where client_code = '" + row[2].ToString() + "' ", d.con);
                                MySqlDataReader dr = cmd.ExecuteReader();
                                if (dr.Read())
                                {
                                    from_emailid = dr.GetValue(0).ToString();
                                    password = dr.GetValue(1).ToString();
                                }
                                dr.Close();
                                d.con.Close();
                            }
                            catch (Exception ex) { throw ex; }
                            finally { d.con.Close(); }
                            if (!(from_emailid == "") || !(password == ""))
                            {
                                string name = d.getsinglestring("select group_concat( Field4 ,'<br />', Field5 ,'<br />Mobile - ', Field6 , '<br />Immediate Manager - Nisha Dave(manager@ihmsindia.com)</FONT></FONT></FONT></B>') as 'ss' from pay_zone_master where type='client_Email' and  Field1 = 'Admin' and client_code='" + row[2].ToString() + "' and comp_code='" + Session["comp_code"].ToString() + "'");
                                body = body + "<B><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2><br />Thanks & Regards,<br />" + name + "";


                                using (MailMessage mailMessage = new MailMessage())
                                {
                                    SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com");
                                    mailMessage.From = new MailAddress(from_emailid);

                                    if (row[0].ToString() != "")
                                    {
                                        mailMessage.To.Add(row[0].ToString());
                                        mailMessage.Subject = "IH&MS - Relieving Letters";
                                        mailMessage.Body = body;
                                        mailMessage.Attachments.Add(new Attachment(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + downloadname + ".pdf"));
                                        mailMessage.IsBodyHtml = true;
                                        SmtpServer.Port = 587;
                                        SmtpServer.Credentials = new System.Net.NetworkCredential(from_emailid, password);
                                        SmtpServer.EnableSsl = true;
                                        try
                                        {
                                            SmtpServer.Send(mailMessage);
                                            d.operation("update pay_employee_master set reliving_letter_mail_flag =1  where EMP_CODE in( " + reliving_letter_list + ")  AND comp_code = '" + Session["comp_code"].ToString() + "'  AND employee_type = 'Permanent'");
                                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Relieving Email Sent successfully!!');", true);
                                            //reason_panel.Visible = false;
                                        }
                                        catch
                                        {
                                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Relieving Email Not Sent!!');", true);
                                        }
                                        // File.Delete(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + downloadname + ".pdf");
                                    }
                                }
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Email ID');", true);
                        }
                    }
                }
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();
            }
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }
    protected void btn_download_Click(object sender, EventArgs e)
    {
        try
        {

            MySqlDataAdapter MySqlDataAdapter1 = new MySqlDataAdapter("SELECT `pay_client_master`.`client_name`,`pay_unit_master`.`state_name`,CONCAT(`client_feedback`.`month`, '/', `client_feedback`.`year`) AS 'Month',CONCAT(`pay_unit_master`.`unit_add1`, ',', `pay_unit_master`.`unit_city`, ',', `pay_unit_master`.`state_name`) AS 'location',ROUND((`feedback1`+`feedback2`+`feedback3`+`feedback4`+`feedback5`) / 5, 0) AS 'percent' FROM `pay_unit_master` LEFT JOIN `client_feedback` ON `pay_unit_master`.`unit_code` = `client_feedback`.`unit_code` AND `pay_unit_master`.`comp_code` = `client_feedback`.`comp_code` INNER JOIN `pay_client_master` ON `pay_unit_master`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_unit_master`.`client_code` = `pay_client_master`.`client_code` WHERE `pay_unit_master`.`client_code` = '" + ddl_client.SelectedValue + "' AND `month` = '" + txt_monthyear.Text + "' AND `pay_unit_master`.`state_name` = '" + ddl_state.SelectedValue + "' AND `feedback1` IS NOT NULL AND `feedback2` IS NOT NULL AND `feedback3` IS NOT NULL AND `feedback4` IS NOT NULL AND `feedback5` IS NOT NULL", d.con1);
            DataTable ds1 = new DataTable();
            DataSet ds = new DataSet();
            d.con1.Open();
            MySqlDataAdapter1.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                Response.Clear();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", "attachment;filename=Feedback" + ddl_unitcode.SelectedItem.Text.Replace(" ", "_") + ".xls");

                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                Repeater Repeater1 = new Repeater();
                Repeater1.DataSource = ds;
                Repeater1.HeaderTemplate = new MyTemplate(ListItemType.Header, ds, 1);
                Repeater1.ItemTemplate = new MyTemplate(ListItemType.Item, ds, 1);
                Repeater1.FooterTemplate = new MyTemplate(ListItemType.Footer, null, 1);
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
        catch (Exception ex)
        { }
        finally
        {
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

            ctr = 0;
            //paid_days = 0;
            //rate = 0;
        }

        public void InstantiateIn(Control container)
        {

            switch (type)
            {
                case ListItemType.Header:

                    lc = new LiteralControl("<table border=1><tr><th>SR No.</th><th>CLIENT NAME</th><th>STATE NAME</th><th>LOCATION</th><th>Month</th><th>percent</th></tr>");
                    break;
                case ListItemType.Item:



                    //  lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["CLIENT_NAME"] + "</td><td>" + ds.Tables[0].Rows[ctr]["STATE"] + "</td><td>" + ds.Tables[0].Rows[ctr]["ADDRESS1"] + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_name"] + ds.Tables[0].Rows[ctr][""] + "</td><td>" + ds.Tables[0].Rows[ctr][""] + "</td><td>" + ds.Tables[0].Rows[ctr]["item_type"] + "</td><td>" + ds.Tables[0].Rows[ctr][""] + "</td><td>" + ds.Tables[0].Rows[ctr]["QUANTITY"] + "</td><td>" + ds.Tables[0].Rows[ctr][""] + "</td><td>" + ds.Tables[0].Rows[ctr]["p_o_no"] + "</td><td>" + "</td><td>" + ds.Tables[0].Rows[ctr]["DESCRIPTION"] + "</td><td>" + "</td></tr>");
                    lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["client_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["state_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["location"] + "</td><td>" + ds.Tables[0].Rows[ctr]["Month"] + "</td><td>" + ds.Tables[0].Rows[ctr]["percent"] + "</td></tr>");

                    if (ds.Tables[0].Rows.Count == ctr + 1)
                    {
                        lc.Text = lc.Text + "<tr><b><td align=center colspan= 5>Total</td><td>=SUM(F2:F" + (ctr + 2) + ")</td></tr>";
                    }

                    if (ds.Tables[0].Rows.Count == ctr + 1)
                    {
                        lc.Text = lc.Text + "<tr><b><td align=center colspan= 5>Average</td><td>=(SUM(F2:F" + (ctr + 2) + "))/" + ds.Tables[0].Rows.Count + "</td></tr>";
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


    // termination letter 02-10-2020 komal

    protected void btn_new_terminal_Click(object sender, EventArgs e)
    {


        //-----------------------------------------------
        try
        {
            string max_id = null;
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
            d.con1.Open();
            MySqlCommand cmdmax = new MySqlCommand("SELECT MAX(CAST(SUBSTRING(Id, 2, 4) AS UNSIGNED))+1 FROM  pay_terminate_letter ", d.con1);
            drmax = cmdmax.ExecuteReader();
            if (!drmax.HasRows)
            {
            }
            else if (drmax.Read())
            {
                string str = drmax.GetValue(0).ToString();
                if (str == "")
                {
                    txt_id_term.Text = "T0001";

                }
                else
                {
                    int max_srno = int.Parse(drmax.GetValue(0).ToString());
                    if (max_srno < 10)
                    {
                        txt_id_term.Text = "T000" + max_srno;


                    }
                    else if (max_srno > 9 && max_srno < 100)
                    {
                        txt_id_term.Text = "T00" + max_srno;

                    }
                    else if (max_srno > 99 && max_srno < 1000)
                    {
                        txt_id_term.Text = "T0" + max_srno;

                    }

                    else
                    {
                    }
                }
            }
            drmax.Close();
        }
        catch (Exception ex) { }
        finally { d.con1.Close(); }
    }

    //protected void btn_save_termination_Click(object sender, EventArgs e)
    //{
    //    hidtab.Value = "3";
    //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);

    //    MySqlCommand cmd = new MySqlCommand("select EMP_CODE from pay_terminate_letter where COMP_CODE='" + Session["COMP_CODE"].ToString() + "' and emp_code='" + ddl_left_emp_termination.SelectedValue + "' and client_code = '" + ddl_client.SelectedValue + "' ", d.con);
    //    d.con.Open();
    //    MySqlDataReader dr = cmd.ExecuteReader();
    //    if (dr.Read())
    //    {
    //        string emp_code = dr.GetValue(0).ToString();
    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Employee Is AlReady Terminated.');", true);
    //        return;
    //    }
    //    else
    //    {
    //         d1.con.Open();
    //        try
    //        {
    //            int res = 0;
    //            //   string date= str_to_date('" + txt_date_term.Text + "','%d/%m/%Y') ;
    //            res = d.operation("insert into pay_terminate_letter (Id,EMP_CODE,terminate_date,Reason,comp_code,client_code,unit_code,state_name ) values('" + txt_id_term.Text + "','" + ddl_left_emp_termination.SelectedValue + "' ,'" + txt_date_term.Text + "','" + txt_resion_term.Text + "','" + Session["comp_code"].ToString() + "','" + ddl_client.SelectedValue + "','" + ddl_unitcode.SelectedValue + "','" + ddl_state.SelectedValue + "')");
    //            //  res = d.operation ("insert into pay_warring_letter ID = '" + txt_emp_id_warn.Text+ "', Emp_Name='" + ddl_emp_warn.SelectedValue + "',warring_date='" + txt_warn_date.Text + "',count='" + txt_count.Text + "',Reason='" + txt_resion_warn.Text + "''");
    //            if (res > 0)
    //            {
    //                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Save successfully !!');", true);

    //            }
    //            else
    //            {
    //                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Save failed!!');", true);
    //            }
    //        }
    //        catch (Exception ex) { throw ex; }
    //        finally
    //        {
    //            string dowmloadname = "Termination Letter";
    //            string query = null;
    //            string UnitList = "";
    //            crystalReport.Load(Server.MapPath("~/termination_letter.rpt"));
    //            query = "SELECT  Emp_Name,  EMP_CURRENT_ADDRESS,  EMP_CURRENT_CITY,  EMP_CURRENT_STATE,   `terminate_date` as 'count',  Reason, (Select GRADE_DESC from pay_grade_master WHERE pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE and `pay_employee_master`.`COMP_CODE` = `pay_grade_master`.`COMP_CODE` ) as 'GRADE_CODE' FROM  pay_employee_master  INNER JOIN pay_terminate_letter ON pay_employee_master.EMP_CODE = pay_terminate_letter.EMP_CODE WHERE  pay_terminate_letter.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_employee_master.EMP_CODE = '" + ddl_left_emp_termination.SelectedValue + "' ORDER BY pay_terminate_letter.id ";
    //            //Session["ReportMonthNo"] = "01";
    //          //  ReportLoad(query, dowmloadname);
    //            d1.con.Close();
    //            btn_new_terminal_Click(null, null);
    //          //  fill_termination_gv();
    //           termination_gv();

    //        }

    //    }
    //}



    private void ReportLoad(string query, string downloadfilename)
    {


        try
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);

            //btnsendemail.Visible = true;
            // text_clear();
            //string downloadname = downloadfilename;
            System.Data.DataTable dt = new System.Data.DataTable();
            MySqlCommand cmd = new MySqlCommand(query, d.con);
            d.con.Open();
            MySqlDataReader sda = cmd.ExecuteReader();
            dt.Constraints.Clear();
            dt.Load(sda);
            d.con.Close();

            crystalReport.SetDataSource(dt);
            crystalReport.Refresh();

            crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, this.Response, true, downloadfilename);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);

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

    protected void termination_letter_insert()
    {
        string termi_reason = null;
        string termi_date = null;


        string max_id = null;

        try
        {
            d4.con1.Open();




            // foreach for insert into table

            foreach (GridViewRow gvrow in gv_termination_letter.Rows)
            {

                // string emp_code = (string)gv_checklist_uniform.DataKeys[gvrow.RowIndex].Value;

                string client_code = null; string unit_code = null; string emp_code = null; string emp_name = null;

                var checkbox = gvrow.FindControl("chk_client") as System.Web.UI.WebControls.CheckBox;
                if (checkbox.Checked == true)
                {



                    client_code = gv_termination_letter.Rows[gvrow.RowIndex].Cells[3].Text;
                    unit_code = gv_termination_letter.Rows[gvrow.RowIndex].Cells[5].Text;
                    emp_code = gv_termination_letter.Rows[gvrow.RowIndex].Cells[7].Text;
                    emp_name = gv_termination_letter.Rows[gvrow.RowIndex].Cells[6].Text;


                    TextBox txt_date = (TextBox)gvrow.FindControl("terminate_date");
                    termi_date = (txt_date.Text);

                    TextBox txt_reason = (TextBox)gvrow.FindControl("txt_termi_reason");
                    termi_reason = (txt_reason.Text);



                    int result = 0;
                    if (termi_reason != "")
                    {
                        // result = d.operation("insert into pay_terminate_letter (comp_code,client_code,unit_code, emp_code,`terminate_date`,reason,Id)values('" + Session["comp_code"].ToString() + "','" + client_code + "','" + unit_code + "','" + emp_code + "','" + termi_date + "','" + termi_reason + "','" + max_id + "')");


                        result = d.operation("update pay_employee_master set terminate_date = '" + termi_date + "', reason = '" + termi_reason + "' where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + client_code + "' and unit_code = '" + unit_code + "' and emp_code = '" + emp_code + "'");


                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('  Successfully !!!')", true);
                    }


                }




            }
        }

        catch (Exception ex) { throw ex; }
        finally { d4.con1.Close(); }

    }


    protected void btn_send_term_letter_Click(object sender, EventArgs e)
    {
        hidtab.Value = "3";
        try
        {
            string termi_reason1 = null;
            string termi_date1 = null;
            string emp_name_termination = null;
            string emp_name_termination1 = null;
            string emp_name2 = null;


            /// foreach for reason and terminate date
            /// 
            foreach (GridViewRow gvrow in gv_termination_letter.Rows)
            {

                // string emp_code = (string)gv_checklist_uniform.DataKeys[gvrow.RowIndex].Value;

                string client_code = null; string unit_code = null; string emp_code = null; string emp_name = null;

                string client_code1 = null; string unit_code1 = null; string emp_code1 = null; string emp_name1 = null;

                var checkbox = gvrow.FindControl("chk_client") as System.Web.UI.WebControls.CheckBox;
                if (checkbox.Checked == true)
                {


                    client_code1 = gv_termination_letter.Rows[gvrow.RowIndex].Cells[3].Text;
                    unit_code1 = gv_termination_letter.Rows[gvrow.RowIndex].Cells[5].Text;
                    emp_code1 = gv_termination_letter.Rows[gvrow.RowIndex].Cells[7].Text;
                    emp_name1 = gv_termination_letter.Rows[gvrow.RowIndex].Cells[6].Text;


                    TextBox txt_date = (TextBox)gvrow.FindControl("terminate_date");
                    termi_date1 = (txt_date.Text);

                    TextBox txt_reason = (TextBox)gvrow.FindControl("txt_termi_reason");
                    termi_reason1 = (txt_reason.Text);







                    if (emp_code1 != "")
                    {

                        string terminated_emp = d.getsinglestring("select emp_code from pay_employee_master where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + client_code1 + "' and emp_code = '" + emp_code1 + "' and `terminate_flag` != 0 and `terminate_date` is not null and reason is not null ");
                        if (terminated_emp != "")
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Employee All Ready Terminated  " + emp_name_termination + ".')", true);

                            return;

                        }

                    }


                    if (termi_reason1 == "")
                    {
                        emp_name2 = gv_termination_letter.Rows[gvrow.RowIndex].Cells[6].Text;
                        emp_name_termination = emp_name_termination + "" + emp_name2 + ",";

                    }

                    if (termi_date1 == "")
                    {
                        emp_name2 = gv_termination_letter.Rows[gvrow.RowIndex].Cells[6].Text;
                        emp_name_termination1 = emp_name_termination + "" + emp_name2 + ",";
                    }



                }

            }



            if (termi_reason1 == "")
            {

                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Termination Reason for " + emp_name_termination + ".')", true);

                return;


            }


            if (termi_date1 == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Termination Date For Employee  " + emp_name_termination1 + ".')", true);

                return;

            }




            termination_letter_insert();
            //string termi_letter = d.getsinglestring("select client_code , emp_code ,unit_code from pay_terminate_letter where COMP_CODE='" + Session["COMP_CODE"].ToString() + "' and emp_code='" + ddl_left_emp_termination.SelectedValue + "' and client_code = '" + ddl_client.SelectedValue + "' and state_name = '" + ddl_state.SelectedValue + "' and unit_code = '" + ddl_unitcode.SelectedValue + "'");
            //if (termi_letter == "")
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please First Save THis Record.');", true);
            //    return;

            //}


            //string unit_code1 = null;

            System.Data.DataTable dt = new System.Data.DataTable();
            //  MySqlCommand cmd = new MySqlCommand("SELECT a.comp_code,a.EMP_NAME,date_format(a.JOINING_DATE,'%d/%m/%Y') as 'JOINING_DATE',a.EMP_CODE,pay_grade_master.GRADE_DESC AS GRADE_CODE, date_format(a.LEFT_DATE,'%d/%m/%Y') as 'LEFT_DATE',(select emp_name from pay_employee_master b where b.emp_code = a.REPORTING_TO) as REPORTING_TO, pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2,pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE,pay_company_master.COMPANY_CONTACT_NO as COMPANY_CONTACT_NO FROM pay_employee_master a INNER JOIN pay_company_master ON a.comp_code = pay_company_master.comp_code INNER JOIN pay_grade_master ON a.GRADE_CODE =pay_grade_master.GRADE_CODE WHERE a.EMP_CODE='" + ddl_left_employee.SelectedValue + "'AND a.comp_code='" + Session["comp_code"].ToString() + "' and a.employee_type = 'Permanent'");

            string emp_code_ter = null;
            string emp_code_ter1 = null;
            string inlist = null;
            System.Data.DataTable DataTable1 = new System.Data.DataTable();
            string body = null;


            //Creating PDF

            crystalReport.Load(Server.MapPath("~/termination_letter.rpt"));
            string headerimagepath1 = null;
            string footerimagepath1 = null;
            string footerimagepath2 = null;
            // string stamppath = null;
            if (Session["COMP_CODE"].ToString() == "C02")
            {
                // crystalReport.Load(Server.MapPath("~/relive_letter.rpt"));  C02_stamp.png
                headerimagepath1 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_header.png");
                footerimagepath1 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_stamp.png");
                footerimagepath2 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_footer.png");
                //crystalReport.DataDefinition.FormulaFields["headerimagepath1"].Text = @"'" + headerimagepath1 + "'";
                //crystalReport.DataDefinition.FormulaFields["footerimagepath1"].Text = @"'" + footerimagepath1 + "'";
                //crystalReport.DataDefinition.FormulaFields["footerimagepath2"].Text = @"'" + footerimagepath2 + "'";
            }
            else
            {
                // crystalReport.Load(Server.MapPath("~/relive_letter.rpt")); C01_stamp.JPG 
                headerimagepath1 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_header.png");
                footerimagepath1 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_stamp.JPG");
                footerimagepath2 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer.png");
                //crystalReport.DataDefinition.FormulaFields["headerimagepath1"].Text = @"'" + headerimagepath1 + "'";
                //crystalReport.DataDefinition.FormulaFields["footerimagepath1"].Text = @"'" + footerimagepath1 + "'";
                //crystalReport.DataDefinition.FormulaFields["footerimagepath2"].Text = @"'" + footerimagepath2 + "'";
            }


            foreach (GridViewRow gvrow in gv_termination_letter.Rows)
            {
                string emp_code = gv_termination_letter.Rows[gvrow.RowIndex].Cells[7].Text;
                string emp_code_name = gv_termination_letter.Rows[gvrow.RowIndex].Cells[6].Text;
                string unit_code = gv_termination_letter.Rows[gvrow.RowIndex].Cells[5].Text;

                var checkbox = gvrow.FindControl("chk_client") as System.Web.UI.WebControls.CheckBox;
                if (checkbox.Checked == true)
                {
                    inlist = inlist + "'" + unit_code + "',";
                    emp_code_ter = emp_code_ter + "'" + emp_code + "',";

                    emp_code_ter1 = emp_code_ter1 + "'" + emp_code_name + "',";

                } // for each for first

            }

            if (emp_code_ter.Length > 0)
            {
                emp_code_ter = emp_code_ter.Substring(0, emp_code_ter.Length - 1);
            }
            else { emp_code_ter = "''"; }



            if (emp_code_ter1.Length > 0)
            {
                emp_code_ter1 = emp_code_ter1.Substring(0, emp_code_ter1.Length - 1);
            }
            else { emp_code_ter1 = "''"; }



            string downloadname = "termination_letter";
            MySqlCommand cmd = new MySqlCommand("SELECT  Emp_Name,  EMP_CURRENT_ADDRESS,  EMP_CURRENT_CITY,  EMP_CURRENT_STATE, terminate_date as count,  Reason, (Select GRADE_DESC from pay_grade_master WHERE pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE and `pay_employee_master`.`COMP_CODE` = `pay_grade_master`.`COMP_CODE` ) as 'GRADE_CODE' FROM  pay_employee_master   WHERE  pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_employee_master.EMP_CODE in ( " + emp_code_ter + ") ");
            MySqlDataReader sda = null;
            cmd.Connection = d.con;
            d.con.Open();
            try
            {
                sda = cmd.ExecuteReader();
                dt.Load(sda);
                d.con.Close();
            }
            catch (Exception ex) { throw ex; }
            finally { d.con.Close(); }
            if (dt.Rows.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Employee Should be Permanent!!');", true);
                return;
            }

            crystalReport.SetDataSource(dt);
            crystalReport.Refresh();
            crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + downloadname + ".pdf");
            crystalReport.Close();
            crystalReport.Clone();
            crystalReport.Dispose();
            GC.Collect();
            GC.WaitForPendingFinalizers();

            //  }



            //Sending Email
            body = "<B><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>Dear Sir/Madam, <p>Please find the attached Termination letter of " + emp_code_ter1 + ". </FONT></FONT></FONT></B><p>";


            try
            {

                d2.con.Open();

                //if (ddl_unitcode.SelectedValue == "ALL")
                //{
                //    unit_code1 = d.getsinglestring("select group_concat(UNIT_CODE) from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE='" + Session["LOGIN_ID"].ToString() + "' AND client_code='" + ddl_client.SelectedValue + "' AND state_name='" + ddl_state.SelectedValue + "'");
                //}
                //else
                //    if (ddl_unitcode.SelectedValue != "ALL")
                //    {

                //        unit_code1 = ddl_unitcode.SelectedValue;
                //    }

                //unit_code1 = "'" + unit_code1 + "'";
                //unit_code1 = unit_code1.Replace(",", "','");


                //foreach (GridViewRow gvrow in gv_termination_letter.Rows)
                //{

                // string emp_code = (string)gv_checklist_uniform.DataKeys[gvrow.RowIndex].Value;
                //string unit_code = gv_termination_letter.Rows[gvrow.RowIndex].Cells[5].Text;

                //var checkbox = gvrow.FindControl("chk_client") as System.Web.UI.WebControls.CheckBox;
                //if (checkbox.Checked == true)
                //{

                //    inlist = inlist + "'" + unit_code + "',";


                //}


                if (inlist.Length > 0)
                {
                    inlist = inlist.Substring(0, inlist.Length - 1);
                }
                else { inlist = "''"; }



                MySqlCommand cmdnew = new MySqlCommand("SET SESSION group_concat_max_len = 100000;select cast(group_concat(distinct head_email_id) as char), head_name, client_code,comp_code,state from pay_branch_mail_details where comp_code = '" + Session["COMP_CODE"].ToString() + "' and unit_code IN (" + inlist + ")", d2.con);
                MySqlDataReader drnew = cmdnew.ExecuteReader();
                DataTable1.Load(drnew);


                //  }
                d2.con.Close();
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d2.con.Close();
            }



            foreach (DataRow row in DataTable1.Rows)
            {
                string emp_code_up = "" + emp_code_ter + "";
                string emp_name1 = "" + emp_code_ter1 + "";


                if (inlist.Length > 0)
                {
                    inlist = inlist.Substring(0, inlist.Length);
                }
                else { inlist = "''"; }




                string downloadname1 = "termination_letter";

                if (!row[0].ToString().Equals(""))
                {
                    //  mail_send(row[0].ToString(), row[1].ToString(), row[2].ToString(), row[3].ToString(), 3, "IH&MS - Salary Slip of " + dr.GetValue(4).ToString() + " for the month of " + month_year, dr.GetValue(5).ToString(), dr.GetValue(1).ToString(), month, year, counter1, body);
                    string from_emailid = "";
                    string password = "";
                    d.con.Open();
                    try
                    {
                        // MySqlCommand cmd = null;
                        cmd = new MySqlCommand("select email_id,password from pay_client_master where client_code = '" + row[2].ToString() + "' ", d.con);
                        MySqlDataReader dr = cmd.ExecuteReader();
                        if (dr.Read())
                        {
                            from_emailid = dr.GetValue(0).ToString();
                            password = dr.GetValue(1).ToString();
                        }
                        dr.Close();
                        d.con.Close();
                    }
                    catch (Exception ex) { throw ex; }
                    finally { d.con.Close(); }
                    if (!(from_emailid == "") || !(password == ""))
                    {
                        string name = d.getsinglestring("select group_concat( Field4 ,'<br />', Field5 ,'<br />Mobile - ', Field6 , '<br />Immediate Manager - Nisha Dave(manager@ihmsindia.com)</FONT></FONT></FONT></B>') as 'ss' from pay_zone_master where type='client_Email' and  Field1 = 'Admin' and client_code='" + row[2].ToString() + "' and comp_code='" + Session["comp_code"].ToString() + "'");
                        body = body + "<B><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2><br />Thanks & Regards,<br />" + name + "";


                        using (MailMessage mailMessage = new MailMessage())
                        {
                            SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com");
                            mailMessage.From = new MailAddress(from_emailid);

                            if (row[0].ToString() != "")
                            {
                                mailMessage.To.Add(row[0].ToString());
                                mailMessage.Subject = "IH&MS - Termination Letter of " + emp_name1;
                                mailMessage.Body = body;
                                mailMessage.Attachments.Add(new Attachment(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + downloadname + ".pdf"));
                                mailMessage.IsBodyHtml = true;
                                SmtpServer.Port = 587;
                                SmtpServer.Credentials = new System.Net.NetworkCredential(from_emailid, password);
                                SmtpServer.EnableSsl = true;
                                try
                                {
                                    SmtpServer.Send(mailMessage);


                                    d.operation("update pay_employee_master set terminate_flag = '1' where COMP_CODE='" + Session["COMP_CODE"].ToString() + "' and emp_code in(" + emp_code_up + ") and client_code = '" + ddl_client.SelectedValue + "'  and unit_code IN (" + inlist + ") ");

                                    termination_gv();
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Termination Email Sent successfully!!');", true);


                                    //reason_panel.Visible = false;
                                }
                                catch
                                {
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Termination Email Not Sent!!');", true);
                                }
                                // File.Delete(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + downloadname + ".pdf");
                            }
                        }
                    }
                }
            }

        }



        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }

    }

    protected void termination_gv()
    {
        try
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
            MySqlDataAdapter termination = null;
            if (ddl_unitcode.SelectedValue == "ALL")
            {
                termination = new MySqlDataAdapter("SELECT `pay_client_master`.`client_code`, client_name, `pay_employee_master`.`emp_code`, `emp_name`, `pay_employee_master`.`unit_code`, `unit_name`,`terminate_date`,reason,case when terminate_flag = '0' then 'Pending' when terminate_flag = '1' then 'Mail Send' end as 'terminate_flag' FROM  `pay_employee_master` INNER JOIN `pay_client_master` ON `pay_employee_master`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_employee_master`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_employee_master`.`unit_code` = `pay_unit_master`.`unit_code`   WHERE `pay_employee_master`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND `pay_employee_master`.`client_code` = '" + ddl_client.SelectedValue + "' and location = '" + ddl_state.SelectedValue + "'   AND `left_date` IS NOT NULL ", d.con);
            }

            else

                if (ddl_unitcode.SelectedValue != "ALL")
                {
                    termination = new MySqlDataAdapter("SELECT `pay_client_master`.`client_code`, client_name, `pay_employee_master`.`emp_code`, `emp_name`, `pay_employee_master`.`unit_code`, `unit_name`,`terminate_date`,reason,case when terminate_flag = '0' then 'Pending' when terminate_flag = '1' then 'Mail Send' end as 'terminate_flag' FROM  `pay_employee_master` INNER JOIN `pay_client_master` ON `pay_employee_master`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_employee_master`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_employee_master`.`unit_code` = `pay_unit_master`.`unit_code`   WHERE `pay_employee_master`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND `pay_employee_master`.`client_code` = '" + ddl_client.SelectedValue + "' AND `pay_employee_master`.`unit_code` = '" + ddl_unitcode.SelectedValue + "'   AND `left_date` IS NOT NULL ", d.con);
                }
            //if (ddl_branch_name.SelectedValue != "ALL" && ddl_emp_name.SelectedValue != "ALL")

            //   uniform = new MySqlDataAdapter("SELECT pay_dispatch_billing.id, client_name,state_dispatch,unit_code,emp_code, pay_dispatch_billing.designation, case  dispatch_by when'0' then 'By Curier' when'1' then 'By Postal' when'2' then 'By Hand'ELSE '' END AS 'dispatch_by' ,case  receiver_type when'1' then 'Material'  ELSE '' END AS 'receiver_type' , dispatch_date, receiving_date,receiver_name_invoice, pod_no, shipping_address,stamp_copy  FROM pay_dispatch_billing  INNER JOIN pay_client_master ON pay_dispatch_billing.comp_code = pay_client_master.comp_code AND pay_dispatch_billing.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_dispatch_billing.comp_code = pay_unit_master.comp_code AND pay_dispatch_billing.unit_code = pay_unit_master.unit_code INNER JOIN pay_employee_master ON pay_dispatch_billing.comp_code = pay_employee_master.comp_code AND pay_dispatch_billing.emp_code = pay_employee_master.emp_code  ", d4.con);


            d.con.Open();
            DataTable dt_ter = new DataTable();
            termination.Fill(dt_ter);
            if (dt_ter.Rows.Count > 0)
            {

                gv_termination_letter.DataSource = dt_ter;
                gv_termination_letter.DataBind();


            }
        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }


    }

    // termination letter select query 07-10-2020
    //SELECT client_name, unit_name,pay_terminate_letter. state_name, emp_name, `terminate_date`, `Reason`, FROM `pay_terminate_letter`  INNER JOIN `pay_employee_master` ON `pay_terminate_letter`.`comp_code` = `pay_employee_master`.`comp_code` AND `pay_terminate_letter`.`emp_code` = `pay_employee_master`.`emp_code` inner join pay_unit_master on `pay_terminate_letter`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_terminate_letter`.`unit_code` = `pay_unit_master`.`unit_code` inner join pay_client_master on `pay_terminate_letter`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_terminate_letter`.`client_code` = `pay_client_master`.`client_code` WHERE  pay_terminate_letter.`comp_code` = 'c01'

    protected void btn_termi_rpt_Click(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        try
        {

            string sql = null;
            string status = " ";


            sql = " SELECT  client_name,`emp_name`,`unit_name`,`terminate_date`,reason FROM  `pay_employee_master` INNER JOIN `pay_client_master` ON `pay_employee_master`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_employee_master`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_employee_master`.`unit_code` = `pay_unit_master`.`unit_code`   WHERE `pay_employee_master`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND `pay_employee_master`.`client_code` = '" + ddl_client.SelectedValue + "' AND `pay_employee_master`.`unit_code` = '" + ddl_unitcode.SelectedValue + "'   AND `left_date` IS NOT NULL  and `terminate_date` is not null  and reason is not null and `terminate_flag` != 0 ";


            MySqlDataAdapter adp1 = new MySqlDataAdapter(sql, d.con);
            DataSet ds = new DataSet();
            adp1.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {
                Response.Clear();
                Response.Buffer = true;

                Response.AddHeader("content-disposition", "attachment;filename=TERMINATION_LETTER_EXCEL_" + ddl_unitcode.SelectedItem.Text.Replace(" ", "_") + ".xls");



                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                Repeater Repeater1 = new Repeater();
                Repeater1.DataSource = ds;
                Repeater1.HeaderTemplate = new MyTemplate1(ListItemType.Header, ds, status);
                Repeater1.ItemTemplate = new MyTemplate1(ListItemType.Item, ds, status);
                Repeater1.FooterTemplate = new MyTemplate1(ListItemType.Footer, null, status);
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
            }

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con1.Close();
        }

    }

    // for termination excel

    public class MyTemplate1 : ITemplate
    {

        ListItemType type;
        LiteralControl lc;
        DataSet ds;
        string status;

        int i = 0;
        //    double txt_amt = 0, cgst = 0, sgst = 0, igst = 0, manual_grand_total = 0, Total = 0;
        static int ctr;
        public MyTemplate1(ListItemType type, DataSet ds, string status)
        {
            this.type = type;
            this.ds = ds;
            this.status = status;

            ctr = 0;
        }
        public void InstantiateIn(Control container)
        {

            switch (type)
            {
                case ListItemType.Header:


                    lc = new LiteralControl("<table border=1><table border=1><th bgcolor=yellow colspan=6 align=center> Termination Letter Report </th><tr><th>SR. NO.</th><th>CLIENT NAME</th><th>BRANCH NAME</th><th> TERMINATE EMPLOYEE NAME</th><th>TERMINATE DATE</th><th>REASON</th></tr>");

                    break;
                case ListItemType.Item:


                    lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["client_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["unit_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["terminate_date"] + "</td><td>" + ds.Tables[0].Rows[ctr]["reason"] + "</td></tr>");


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




    // end
    protected void gv_termination_letter_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
        }

        e.Row.Cells[3].Visible = false;
        e.Row.Cells[5].Visible = false;
        e.Row.Cells[7].Visible = false;

    }
    protected void gv_termination_letter_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_termination_letter.UseAccessibleHeader = false;
            gv_termination_letter.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }//vinod dont apply catch
    }
    protected void display_gv_for_download()
    {
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
        string where = "pay_unit_master.client_code = '" + ddl_client.SelectedValue + "'";
        string unit_code1 = "";
        send_joining_letter_panel.Visible = true;
        if (ddl_state.SelectedValue != "ALL")
        {
            where = where + " and pay_unit_master.state_name = '" + ddl_state.SelectedValue + "'";
        }


        if (ddl_unitcode.SelectedValue == "ALL" || ddl_unitcode.SelectedValue == "Select")
        {
            string unit = null;
            unit = d.getsinglestring("select group_concat( unit_code) from pay_unit_master where " + where + " ");
            unit = unit.Replace(",", "','");
            unit_code1 = "" + unit + "";
        }
        else
        {
            unit_code1 = "" + ddl_unitcode.SelectedValue + "";

        }
        string sql = "SELECT  pay_unit_master.state_name,unit_name,emp_name,IF(joining_letter_email = 0,'Pending','Sent') AS 'joining_letter_email',emp_code,pay_unit_master.unit_code FROM pay_employee_master inner join pay_unit_master on pay_unit_master.unit_code = pay_employee_master.unit_code and pay_unit_master.comp_code = pay_employee_master.comp_code WHERE " + where + "   AND `pay_employee_master`.`unit_code` IN ('" + unit_code1 + "') and left_date is null and pay_employee_master.legal_flag=2  AND `employee_type` IN ('Permanent') order by 1,2,3,4";
        try
        {
            MySqlDataAdapter adp1 = new MySqlDataAdapter(sql, d.con);
            DataSet ds = new DataSet();
            adp1.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {


                download_gv.DataSource = ds;
                download_gv.DataBind();
            }
            else
            {
                send_joining_letter_panel.Visible = false;
            }

        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }
    protected void download_gv_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
        }
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[6].Text == "Pending")
            {
                e.Row.Cells[6].Text = "Pending";
            }
            if (e.Row.Cells[6].Text == "Sent")
            {
                e.Row.Cells[6].Text = "Sent";
            }

        }
        e.Row.Cells[7].Visible = false;

        try
        {
            GridViewRow Travelling_Gridview = e.Row;
            if (Travelling_Gridview.Cells[6].Text.Equals("Sent"))
            {
                e.Row.BackColor = System.Drawing.Color.Green;
            }
            if (Travelling_Gridview.Cells[6].Text.Equals("Pending"))
            {
                e.Row.BackColor = System.Drawing.Color.Red;
            }
        }
        catch (Exception ex)
        { }
    }
    protected void download_gv_PreRender(object sender, EventArgs e)
    {
        try
        {
            download_gv.UseAccessibleHeader = false;
            download_gv.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }
    protected void display_gv_relieving_download()
    {
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
        string where = "pay_unit_master.client_code = '" + ddl_client.SelectedValue + "'";
        string unit_code1 = "";
        send_relieving_letter_panel.Visible = true;
        if (ddl_state.SelectedValue != "ALL")
        {
            where = where + " and pay_unit_master.state_name = '" + ddl_state.SelectedValue + "'";
        }


        if (ddl_unitcode.SelectedValue == "ALL" || ddl_unitcode.SelectedValue == "Select")
        {
            string unit = null;
            unit = d.getsinglestring("select group_concat( unit_code) from pay_unit_master where " + where + " ");
            unit = unit.Replace(",", "','");
            unit_code1 = "" + unit + "";
        }
        else
        {
            unit_code1 = "" + ddl_unitcode.SelectedValue + "";

        }
        string sql = "SELECT  pay_unit_master.state_name,unit_name,emp_name,IF(reliving_letter_mail_flag = 0,'Pending','Sent') AS 'reliving_letter_mail_flag',emp_code FROM pay_employee_master inner join pay_unit_master on pay_unit_master.unit_code = pay_employee_master.unit_code and pay_unit_master.comp_code = pay_employee_master.comp_code WHERE " + where + "   AND `pay_employee_master`.`unit_code` IN ('" + unit_code1 + "')    AND (LEFT_DATE != '' OR LEFT_DATE IS NOT NULL) and pay_employee_master.legal_flag=2  AND `employee_type` IN ('Permanent') order by 1,2,3,4";
        try
        {
            MySqlDataAdapter adp1 = new MySqlDataAdapter(sql, d.con);
            DataSet ds = new DataSet();
            adp1.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {


                download_reliving.DataSource = ds;
                download_reliving.DataBind();
            }
            else
            {
                send_relieving_letter_panel.Visible = false;
            }

        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }

    }
    protected void download_reliving_RowDataBound(object sender, GridViewRowEventArgs e)
    {

    }
    protected void download_reliving_PreRender(object sender, EventArgs e)
    {
        try
        {
            download_reliving.UseAccessibleHeader = false;
            download_reliving.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }//vinod dont apply catch
    }
    protected void btn_download_sendmail_Click(object sender, EventArgs e)
    {
        try
        {
            hidtab.Value = "0";
            print_rpt(1);
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
            d.con1.Close();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            // File.Delete(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "client_bill_invoice_club_bajaj.pdf");
        }
    }
    protected void btn_download_reliving_Click(object sender, EventArgs e)
    {
        try
        {
            hidtab.Value = "2";
            print_rpt(2);
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
            d.con1.Close();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            // File.Delete(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "client_bill_invoice_club_bajaj.pdf");
        }
    }
    protected void print_rpt(int counter)
    {
        if (counter == 1)
        {
            try
            {

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
                MySqlDataAdapter cmd_item = null;

                //d.con.Open();
                string joining_letter_list = "";
                foreach (GridViewRow gvrow in download_gv.Rows)
                {
                    string Record_no = (string)download_gv.DataKeys[gvrow.RowIndex].Value;
                    var checkbox = gvrow.FindControl("chk_record") as CheckBox;

                    if (checkbox.Checked == true)
                    {
                        joining_letter_list = joining_letter_list + "'" + Record_no + "',";

                    }
                    else
                    {
                        Record_no = "";
                    }

                }
                if (joining_letter_list == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please Select Atleast One Record !!!')", true);
                    return;
                }
                if (joining_letter_list.Length > 0)
                {
                    joining_letter_list = joining_letter_list.Substring(0, joining_letter_list.Length - 1);
                }
                else { joining_letter_list = "''"; }

                string[] invoice_no = joining_letter_list.Split(',');
                d.con1.Open();
                ReportDocument crystalReport = new ReportDocument();
                string query = null;


                string leftfooterpath = null;
                string stamppath = null;


                query = "(SELECT concat('THIS IS TO BE INFORM YOU THAT WE ARE ',pay_company_master.company_name,', @@@@@@@@EMPLOYEE NAME - ',pay_employee_master.emp_name,'  @@@@@@@@EMPLOYEE ID - ',pay_employee_master.id_as_per_dob,' @@@@@@@@DESIGNATION - ',pay_grade_master.grade_desc,' @@@@@@@@DEPLOYED CLIENT & ADDRESS - ',pay_client_master.client_name,' ',pay_unit_master.unit_add2,'. @@@@@@@@JOINING DATE -  ',upper(DATE_FORMAT(pay_employee_master.joining_date, '%D %b %Y'))) as 'rightfooterpath', pay_employee_master.emp_name,pay_grade_master.grade_desc, pay_client_master.client_name,pay_unit_master.`UNIT_CITY` as 'unit_name' ,pay_unit_master.unit_name, pay_unit_master.unit_add2, pay_employee_master.id_as_per_dob AS 'ihmscode', DATE_FORMAT(pay_employee_master.joining_date, '%d-%m-%Y') AS 'joining_date', upper(pay_company_master.company_name) as company_name, upper(pay_company_master.address1) as address1, pay_company_master.city, pay_company_master.state, pay_company_master.company_contact_no, pay_company_master . address1  as  address ,'" + leftfooterpath + "' as 'leftfooterpath' ,'" + stamppath + "' as 'stappath',CONCAT(UPPER( pay_company_master . company_name ), ',',  pay_company_master . address1 , ',',  pay_company_master . city , ',',  pay_company_master . state ) AS 'emp_name' FROM pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_company_master ON pay_employee_master.comp_code = pay_company_master.comp_code INNER JOIN pay_grade_master ON pay_employee_master.comp_code = pay_grade_master.comp_code AND pay_employee_master.grade_code = pay_grade_master.grade_code where  pay_employee_master.emp_code in(" + joining_letter_list + ") and pay_employee_master.comp_code='" + Session["COMP_CODE"].ToString() + "' and pay_employee_master.employee_type IN ('Permanent') and joining_letter_email =1 and left_date is null and pay_employee_master.legal_flag=2)";

                DataTable dt = new DataTable();
                MySqlCommand cmd = new MySqlCommand(query);
                MySqlDataReader sda = null;
                cmd.Connection = d.con;
                d.con.Open();
                sda = cmd.ExecuteReader();
                dt.Load(sda);
                PageMargins margins;
                if (dt.Rows.Count > 0)
                {
                    if (Session["COMP_CODE"].ToString() == "C02")
                    {
                        crystalReport.Load(Server.MapPath("~/joining_letter.rpt"));
                        leftfooterpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_footer1.png");
                        stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_stamp.png");
                    }
                    else
                    {
                        if (ddl_client.SelectedValue == "BAGIC_OC")
                        {
                            crystalReport.Load(Server.MapPath("~/joining_letter_oc1.rpt"));
                            leftfooterpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer1.png");
                            stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_stamp.jpg");
                        }
                        else
                        {
                            crystalReport.Load(Server.MapPath("~/joining_letter1.rpt"));
                            leftfooterpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer1.png");
                            stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_stamp.jpg");
                        }
                    }
                    leftfooterpath = leftfooterpath.Replace("\\", "\\\\");
                    stamppath = stamppath.Replace("\\", "\\\\");
                    string companyimagepath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\") + d.getsinglestring("SELECT comp_logo from pay_company_master where comp_code = '" + Session["COMP_CODE"].ToString() + "'");
                    crystalReport.DataDefinition.FormulaFields["company_image_path"].Text = @"'" + companyimagepath + "'";



                    //Get the PageMargins structure and set the 
                    //margins for the report.
                    margins = crystalReport.PrintOptions.PageMargins;
                    margins.bottomMargin = 0;
                    margins.leftMargin = 350;
                    margins.rightMargin = 0;
                    margins.topMargin = 0;
                    //Apply the page margins.
                    crystalReport.PrintOptions.ApplyPageMargins(margins);
                    crystalReport.SetDataSource(dt);
                    crystalReport.Refresh();
                    if (ddl_client.SelectedValue == "BAGIC_OC")
                    {
                        //crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Joining_letter_oc.pdf");
                        crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, this.Response, false, "Joining_letter_oc");
                    }
                    else
                    {

                        crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, this.Response, false, "joining_letter1");
                    }

                    crystalReport.Close();
                    crystalReport.Clone();
                    crystalReport.Dispose();
                    Response.End();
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

                d.con.Close();

                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }
            else
            if(counter == 5)
            {

                try
                {

                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
                    MySqlDataAdapter cmd_item = null;

                    //d.con.Open();
                    string offer_letter_list = ""; string amount = ""; string emp_name = ""; string emp_code = "";
                    foreach (GridViewRow gvrow in gv_offer_letter.Rows)
                    {
                        string Record_no = (string)gv_offer_letter.DataKeys[gvrow.RowIndex].Value;
                        var checkbox = gvrow.FindControl("chk_record_offer") as CheckBox;

                        if (checkbox.Checked == true)
                        {
                            offer_letter_list = offer_letter_list + "'" + Record_no + "',";

                            emp_name = gv_offer_letter.Rows[gvrow.RowIndex].Cells[4].Text;
                            emp_code = gv_offer_letter.Rows[gvrow.RowIndex].Cells[5].Text;

                            TextBox txt_amount = (TextBox)gvrow.FindControl("txt_offer_amount");
                            amount = (txt_amount.Text);


                            if (amount == "")
                            {

                                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Offer Letter Amount for " + emp_name + ".')", true);

                                return;

                            }


                            string where_client_code = "";
                            if (Session["comp_code"].ToString() == "C01")
                            {

                                where_client_code = "Staff";

                            }
                            else
                                if (Session["comp_code"].ToString() == "C02")
                                {

                                    where_client_code = "IHMS";
                                }



                            d.operation("update pay_employee_master set  offer_letter_amount = '" + amount + "' , offer_letter_send_date = now() where comp_code = '" + Session["comp_code"] + "' and emp_code = '" + emp_code + "' and offer_letter_email = 0 and left_date is null and pay_employee_master.client_code = '" + where_client_code + "' ");
                   

                        }
                        else
                        {
                            Record_no = "";
                        }

                    }
                    if (offer_letter_list == "")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please Select Atleast One Record !!!')", true);
                        return;
                    }
                    if (offer_letter_list.Length > 0)
                    {
                        offer_letter_list = offer_letter_list.Substring(0, offer_letter_list.Length - 1);
                    }
                    else { offer_letter_list = "''"; }

                    string[] invoice_no = offer_letter_list.Split(',');
                    d.con1.Open();
                    ReportDocument crystalReport = new ReportDocument();
                    string query = null;


                    string leftfooterpath = null;
                    string stamppath = null;


                   string where_client_code1 = "";
                    if (Session["comp_code"].ToString() == "C01")
                    {

                        where_client_code1 = "Staff";

                    }
                    else
                        if (Session["comp_code"].ToString() == "C02")
                        {

                            where_client_code1 = "IHMS";
                        }

                    //query = "SELECT concat('THIS IS TO BE INFORM YOU THAT WE ARE ',pay_company_master.company_name,', @@@@@@@@EMPLOYEE NAME - ',pay_employee_master.emp_name,'  @@@@@@@@EMPLOYEE ID - ',pay_employee_master.id_as_per_dob,' @@@@@@@@DESIGNATION - ',pay_grade_master.grade_desc,' @@@@@@@@DEPLOYED CLIENT & ADDRESS - ',pay_client_master.client_name,' ',pay_unit_master.unit_add2,'. @@@@@@@@JOINING DATE -  ',upper(DATE_FORMAT(pay_employee_master.joining_date, '%D %b %Y'))) as 'rightfooterpath', pay_employee_master.emp_name,pay_grade_master.grade_desc, pay_client_master.client_name, pay_unit_master.`UNIT_CITY` as 'unit_name', pay_unit_master.unit_add2, pay_employee_master.id_as_per_dob AS 'ihmscode', DATE_FORMAT(pay_employee_master.offer_letter_send_date, '%d-%m-%Y') AS 'joining_date',DATE_FORMAT(pay_employee_master.joining_date, '%d-%m-%Y') AS 'company_contact_no', upper(pay_company_master.company_name) as company_name, upper(pay_company_master.address1) as address1, pay_company_master.city,  pay_company_master.state, pay_unit_master.state_name, pay_company_master.company_contact_no, pay_company_master . address1  as  address1 ,'" + leftfooterpath + "' as 'leftfooterpath' ,'" + stamppath + "' as 'stappath',CONCAT(UPPER( pay_company_master . company_name ), ',',  pay_company_master . address1 , ',',  pay_company_master . city , ',',  pay_company_master . state ) AS 'emp_name',offer_letter_amount as 'emp_code' FROM pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_company_master ON pay_employee_master.comp_code = pay_company_master.comp_code INNER JOIN pay_grade_master ON pay_employee_master.comp_code = pay_grade_master.comp_code AND pay_employee_master.grade_code = pay_grade_master.grade_code where  pay_unit_master.unit_code in(" + obj + ") and pay_employee_master.comp_code='" + dr.GetValue(0).ToString() + "' and emp_code in(" + offer_letter_list + ")  and offer_letter_email = 0 and left_date is null  and pay_employee_master.client_code = '" + where_client_code + "'";

                    query = "(SELECT concat('THIS IS TO BE INFORM YOU THAT WE ARE ',pay_company_master.company_name,', @@@@@@@@EMPLOYEE NAME - ',pay_employee_master.emp_name,'  @@@@@@@@EMPLOYEE ID - ',pay_employee_master.id_as_per_dob,' @@@@@@@@DESIGNATION - ',pay_grade_master.grade_desc,' @@@@@@@@DEPLOYED CLIENT & ADDRESS - ',pay_client_master.client_name,' ',pay_unit_master.unit_add2,'. @@@@@@@@JOINING DATE -  ',upper(DATE_FORMAT(pay_employee_master.joining_date, '%D %b %Y'))) as 'rightfooterpath', pay_employee_master.emp_name,pay_grade_master.grade_desc, pay_client_master.client_name, pay_unit_master.UNIT_CITY as 'unit_name', pay_unit_master.unit_add2, pay_employee_master.id_as_per_dob AS 'ihmscode', DATE_FORMAT(pay_employee_master.offer_letter_send_date, '%d-%m-%Y') AS 'joining_date', DATE_FORMAT(pay_employee_master.joining_date, '%d-%m-%Y') AS 'company_contact_no',upper(pay_company_master.company_name) as company_name, upper(pay_company_master.address1) as address1, pay_company_master.city, pay_company_master.state, pay_company_master.company_contact_no, pay_company_master . address1  as  address ,'" + leftfooterpath + "' as 'leftfooterpath' ,'" + stamppath + "' as 'stappath',CONCAT(UPPER( pay_company_master . company_name ), ',',  pay_company_master . address1 , ',',  pay_company_master . city , ',',  pay_company_master . state ) AS 'emp_name',`offer_letter_amount` AS 'emp_code' FROM pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_company_master ON pay_employee_master.comp_code = pay_company_master.comp_code INNER JOIN pay_grade_master ON pay_employee_master.comp_code = pay_grade_master.comp_code AND pay_employee_master.grade_code = pay_grade_master.grade_code where  pay_employee_master.emp_code in(" + offer_letter_list + ") and pay_employee_master.comp_code='" + Session["COMP_CODE"].ToString() + "'   and left_date is null  and pay_employee_master.client_code = '" + where_client_code1 + "')";

                    DataTable dt = new DataTable();
                    MySqlCommand cmd = new MySqlCommand(query);
                    MySqlDataReader sda = null;
                    cmd.Connection = d.con;
                    d.con.Open();
                    sda = cmd.ExecuteReader();
                    dt.Load(sda);
                    PageMargins margins;
                    if (dt.Rows.Count > 0)
                    {
                        if (Session["COMP_CODE"].ToString() == "C02")
                        {
                            crystalReport.Load(Server.MapPath("~/offer_letter.rpt"));
                            leftfooterpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_footer1.png");
                            stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_stamp.png");
                        }
                        else
                        {
                            if (ddl_client.SelectedValue == "Staff" || ddl_client.SelectedValue == "IHMS")
                            {
                                crystalReport.Load(Server.MapPath("~/offer_letter.rpt"));
                                leftfooterpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer1.png");
                                stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_stamp.jpg");
                            }
                            
                        }
                        leftfooterpath = leftfooterpath.Replace("\\", "\\\\");
                        stamppath = stamppath.Replace("\\", "\\\\");
                        string companyimagepath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\") + d.getsinglestring("SELECT comp_logo from pay_company_master where comp_code = '" + Session["COMP_CODE"].ToString() + "'");
                        crystalReport.DataDefinition.FormulaFields["company_image_path"].Text = @"'" + companyimagepath + "'";



                        //Get the PageMargins structure and set the 
                        //margins for the report.
                        margins = crystalReport.PrintOptions.PageMargins;
                        margins.bottomMargin = 0;
                        margins.leftMargin = 350;
                        margins.rightMargin = 0;
                        margins.topMargin = 0;
                        //Apply the page margins.
                        crystalReport.PrintOptions.ApplyPageMargins(margins);
                        crystalReport.SetDataSource(dt);
                        crystalReport.Refresh();
                        if (ddl_client.SelectedValue == "Staff" || ddl_client.SelectedValue == "IHMS")
                        {
                            //crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Joining_letter_oc.pdf");
                            crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, this.Response, false, "offer_letter");
                        }
                       
                        crystalReport.Close();
                        crystalReport.Clone();
                        crystalReport.Dispose();
                        Response.End();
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

                    d.con.Close();

                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                }
            
            }
        else
        {
            string unit_code1 = null;
            string reliving_letter_list = "";
            foreach (GridViewRow gvrow in download_reliving.Rows)
            {
                string Record_no = (string)download_reliving.DataKeys[gvrow.RowIndex].Value;
                var checkbox = gvrow.FindControl("chk_record_reliving") as CheckBox;

                if (checkbox.Checked == true)
                {
                    reliving_letter_list = reliving_letter_list + "'" + Record_no + "',";

                }
                else
                {
                    Record_no = "";
                }

            }
            if (reliving_letter_list == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please Select Atleast One Record !!!')", true);
                return;
            }
            if (reliving_letter_list.Length > 0)
            {
                reliving_letter_list = reliving_letter_list.Substring(0, reliving_letter_list.Length - 1);
            }
            else { reliving_letter_list = "''"; }

            string[] reliving_no = reliving_letter_list.Split(',');
            d.con1.Open();
            ReportDocument crystalReport = new ReportDocument();
            string query = null;
            //Creating PDF
            string downloadname = "Relieving_Letter_" + reliving_letter_list;
            crystalReport.Load(Server.MapPath("~/relive_letter.rpt"));
            string headerimagepath1 = null;
            string footerimagepath1 = null;
            string footerimagepath2 = null;
            // string stamppath = null;
            if (Session["COMP_CODE"].ToString() == "C02")
            {
                // crystalReport.Load(Server.MapPath("~/relive_letter.rpt"));  C02_stamp.png
                headerimagepath1 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_header.png");
                footerimagepath1 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_stamp.png");
                footerimagepath2 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_footer.png");
                crystalReport.DataDefinition.FormulaFields["headerimagepath1"].Text = @"'" + headerimagepath1 + "'";
                crystalReport.DataDefinition.FormulaFields["footerimagepath1"].Text = @"'" + footerimagepath1 + "'";
                crystalReport.DataDefinition.FormulaFields["footerimagepath2"].Text = @"'" + footerimagepath2 + "'";
            }
            else
            {
                // crystalReport.Load(Server.MapPath("~/relive_letter.rpt")); C01_stamp.JPG 
                headerimagepath1 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_header.png");
                footerimagepath1 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_stamp.JPG");
                footerimagepath2 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer.png");
                crystalReport.DataDefinition.FormulaFields["headerimagepath1"].Text = @"'" + headerimagepath1 + "'";
                crystalReport.DataDefinition.FormulaFields["footerimagepath1"].Text = @"'" + footerimagepath1 + "'";
                crystalReport.DataDefinition.FormulaFields["footerimagepath2"].Text = @"'" + footerimagepath2 + "'";
            }
            System.Data.DataTable dt = new System.Data.DataTable();
            MySqlCommand cmd = new MySqlCommand("SELECT a.comp_code,a.EMP_NAME,date_format(a.JOINING_DATE,'%d/%m/%Y') as 'JOINING_DATE',a.EMP_CODE,pay_grade_master.GRADE_DESC AS GRADE_CODE, date_format(a.LEFT_DATE,'%d/%m/%Y') as 'LEFT_DATE',(select emp_name from pay_employee_master b where b.emp_code = a.REPORTING_TO) as REPORTING_TO, pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2,pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE,pay_company_master.COMPANY_CONTACT_NO as COMPANY_CONTACT_NO FROM pay_employee_master a INNER JOIN pay_company_master ON a.comp_code = pay_company_master.comp_code INNER JOIN pay_grade_master ON a.GRADE_CODE =pay_grade_master.GRADE_CODE WHERE a.EMP_CODE in (" + reliving_letter_list + ") AND a.comp_code='" + Session["comp_code"].ToString() + "' and a.employee_type = 'Permanent' and a.reliving_letter_mail_flag='1'");
            MySqlDataReader sda = null;
            cmd.Connection = d.con;
            d.con.Open();

            try
            {
                sda = cmd.ExecuteReader();
                dt.Load(sda);
                d.con.Close();
            }

            catch (Exception ex) { throw ex; }
            finally { d.con.Close(); }

            if (dt.Rows.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Employee Should be Permanent!!');", true);
                return;
            }
            crystalReport.SetDataSource(dt);
            crystalReport.Refresh();
            crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, this.Response, false, "Relieving_Letter");
            crystalReport.Close();
            crystalReport.Clone();
            crystalReport.Dispose();
            GC.Collect();
            GC.WaitForPendingFinalizers();

        }
    }

    // offer letter code komal 15-01-2021

    protected void gv_offer_letter_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
        }

        //e.Row.Cells[7].Visible = false;
        //e.Row.Cells[5].Visible = false;

        try
        {
            GridViewRow Travelling_Gridview = e.Row;
            if (Travelling_Gridview.Cells[6].Text.Equals("Sent"))
            {
                e.Row.BackColor = System.Drawing.Color.Green;
            }
            if (Travelling_Gridview.Cells[6].Text.Equals("Pending"))
            {
                e.Row.BackColor = System.Drawing.Color.Red;
            }
        }
        catch (Exception ex)
        { }
    }
    protected void gv_offer_letter_PreRender(object sender, EventArgs e)
    {

    }
    protected void btn_download_offer_Click(object sender, EventArgs e)
    {
        try
        {
            hidtab.Value = "4";
            print_rpt(5);
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
            d.con1.Close();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            // File.Delete(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "client_bill_invoice_club_bajaj.pdf");
        }


    }

    protected void display_gv_offer_letter() 
    {
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
        string where = "pay_unit_master.client_code = '" + ddl_client.SelectedValue + "'";
        string unit_code1 = "";
        send_offer_letter_panel.Visible = true;
        if (ddl_state.SelectedValue != "ALL")
        {
            where = where + " and pay_unit_master.state_name = '" + ddl_state.SelectedValue + "'";
        }


        if (ddl_unitcode.SelectedValue == "ALL" || ddl_unitcode.SelectedValue == "Select")
        {
            string unit = null;
            unit = d.getsinglestring("select group_concat( unit_code) from pay_unit_master where " + where + " ");
            unit = unit.Replace(",", "','");
            unit_code1 = "" + unit + "";
        }
        else
        {
            unit_code1 = "" + ddl_unitcode.SelectedValue + "";

        }

        string where_client_code = "";  
        if(Session["comp_code"].ToString() =="C01")
        {
        
            where_client_code = "Staff";
        
        }
        else
            if (Session["comp_code"].ToString() == "C02")
            {

                where_client_code = "IHMS";
            }

        string sql = "SELECT  pay_unit_master.state_name,unit_name,emp_name,IF(offer_letter_email = 0,'Pending','Sent') AS 'offer_letter_email',emp_code,pay_unit_master.unit_code,`offer_letter_amount` FROM pay_employee_master inner join pay_unit_master on pay_unit_master.unit_code = pay_employee_master.unit_code and pay_unit_master.comp_code = pay_employee_master.comp_code WHERE " + where + "   AND `pay_employee_master`.`unit_code` IN ('" + unit_code1 + "') and left_date is null  and pay_employee_master.client_code = '" + where_client_code + "' order by 1,2,3,4";
        try
        {
            MySqlDataAdapter adp1 = new MySqlDataAdapter(sql, d.con);
            DataSet ds = new DataSet();
            adp1.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {
                gv_offer_letter.DataSource = ds;
                gv_offer_letter.DataBind();
            }
            else
            {
                send_offer_letter_panel.Visible = false;
            }

        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }

    }
    protected void btn_offer_report_Click(object sender, EventArgs e)
    {
        gv_offer_letter.DataSource = null;
        gv_offer_letter.DataBind();


        hidtab.Value = "4";
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
        string where = "pay_unit_master.client_code = '" + ddl_client.SelectedValue + "'";
        string unit_code1 = "";
        if (ddl_state.SelectedValue != "ALL") { where = where + " and pay_unit_master.state_name = '" + ddl_state.SelectedValue + "'"; }
        //if (ddl_unitcode.SelectedValue != "ALL") { where = where + " and pay_unit_master.unit_code = '" + ddl_unitcode.SelectedValue + "'"; }

        if (ddl_unitcode.SelectedValue == "ALL" || ddl_unitcode.SelectedValue == "Select")
        {
            string unit = null;
            unit = d.getsinglestring("select group_concat( unit_code) from pay_unit_master where " + where + " ");
            unit = unit.Replace(",", "','");

            // comment 24/12 where = where + " and unit_code in('" + unit + "')";
            unit_code1 = "" + unit + "";
        }
        else
        {
            unit_code1 = "" + ddl_unitcode.SelectedValue + "";
            //unit_code1 = where;
        }

        string where_client_code = "";
        if (Session["comp_code"].ToString() == "C01")
        {

            where_client_code = "Staff";

        }
        else
            if (Session["comp_code"].ToString() == "C02")
            {

                where_client_code = "IHMS";
            }


        MySqlDataAdapter MySqlDataAdapter1 = new MySqlDataAdapter("SELECT (SELECT client_name FROM pay_client_master WHERE pay_client_master.client_code = pay_employee_master.client_code ) as 'client_code', pay_unit_master.state_name, unit_name, emp_name , IF( offer_letter_email = 0, 'NO', 'YES') AS 'offer_letter_email' FROM pay_employee_master inner join pay_unit_master on pay_unit_master.unit_code = pay_employee_master.unit_code and pay_unit_master.comp_code = pay_employee_master.comp_code WHERE " + where + "   AND `pay_employee_master`.`unit_code` IN ('" + unit_code1 + "') and left_date is null and pay_employee_master.client_code = '" + where_client_code + "' order by 1,2,3,4", d.con1);
        try
        {
            DataTable DS1 = new DataTable();
            d.con1.Open();
            MySqlDataAdapter1.Fill(DS1);
            gv_offer_letter_report.DataSource = DS1;
            gv_offer_letter_report.DataBind();
            d.con1.Close();
        }
        catch (Exception ex) { throw ex; }
        finally { d.con1.Close(); }

    }
    protected void btn_offer_letter_send_Click(object sender, EventArgs e)
    {
        hidtab.Value = "4";

        try { ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true); }
        catch { }
        offer_letter_mail_send("", 5);
       // display_gv_for_download();
    }

    private void offer_letter_mail_send(string unit_code, int counter1)
    {
        string offer_letter_list = ""; string offer_letter_list1 = ""; 
        string inlist = null, duplicate_unit = null; string amount = ""; string emp_name = "";
        try
        {



            foreach (GridViewRow gvrow in gv_offer_letter.Rows)
            {
                string Record_no = (string)gv_offer_letter.DataKeys[gvrow.RowIndex].Value;
                string emp_code_update = gv_offer_letter.Rows[gvrow.RowIndex].Cells[5].Text;
                unit_code = gv_offer_letter.Rows[gvrow.RowIndex].Cells[7].Text;
                var checkbox = gvrow.FindControl("chk_record_offer") as CheckBox;


                if (checkbox.Checked == true)
                {
                    if (unit_code != duplicate_unit)
                    {
                        inlist = inlist + "'" + unit_code + "',";
                        duplicate_unit = unit_code;
                    }
                    offer_letter_list = offer_letter_list + "'" + Record_no + "',";

                    offer_letter_list1 = offer_letter_list1 + "'" + Record_no + "',";

                    if (offer_letter_list1.Length > 0)
                    {
                        offer_letter_list1 = offer_letter_list1.Substring(0, offer_letter_list1.Length - 1);
                    }

                    emp_name = gv_offer_letter.Rows[gvrow.RowIndex].Cells[4].Text;

                    TextBox txt_amount = (TextBox)gvrow.FindControl("txt_offer_amount");
                    amount = (txt_amount.Text);


                    if (amount == "")
                    {

                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Offer Letter Amount for " + emp_name + ".')", true);

                        return;

                    }

                    string where_client_code = "";
                    if (Session["comp_code"].ToString() == "C01")
                    {

                        where_client_code = "Staff";

                    }
                    else
                        if (Session["comp_code"].ToString() == "C02")
                        {

                            where_client_code = "IHMS";
                        }



                    d.operation("update pay_employee_master set  offer_letter_amount = '" + amount + "' , offer_letter_send_date = now() where comp_code = '" + Session["comp_code"] + "' and emp_code = '" + emp_code_update + "' and offer_letter_email = 0 and left_date is null and pay_employee_master.client_code = '" + where_client_code + "' ");
                   

                }
                else
                {
                    Record_no = "";
                }
            }

            if (offer_letter_list == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please Select Atleast One Record !!!')", true);
                return;
            }
            if (offer_letter_list.Length > 0)
            {
                offer_letter_list = offer_letter_list.Substring(0, offer_letter_list.Length - 1);
            }
            else { offer_letter_list = "''"; }

            string[] invoice_no = offer_letter_list.Split(',');

            if (inlist.Length > 0)
            {
                inlist = inlist.Substring(0, inlist.Length - 1);
            }
            else { inlist = "''"; }



            var unit_Array = inlist.Split(',');
            foreach (string obj in unit_Array)
            {
                d.con1.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT comp_code, unit_code FROM pay_unit_master WHERE branch_status = 0 and   unit_code=" + obj + " and comp_code='" + Session["comp_code"].ToString() + "'", d.con1);
                MySqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ReportDocument crystalReport = new ReportDocument();
                    string query = null;

                    string leftfooterpath = null;
                    string stamppath = null;
                    if (Session["COMP_CODE"].ToString() == "C02")
                    {
                        crystalReport.Load(Server.MapPath("~/offer_letter.rpt"));
                        leftfooterpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_footer1.png");
                        stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_stamp.png");
                    }
                    else
                    {
                        //if (ddl_client.SelectedValue == "BAGIC_OC")
                        //{
                        //    crystalReport.Load(Server.MapPath("~/joining_letter_oc1.rpt"));
                        //    leftfooterpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer1.png");
                        //    stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_stamp.jpg");
                        //}

                        
                    if (ddl_client.SelectedValue == "Staff" || ddl_client.SelectedValue == "IHMS")
                        {
                            crystalReport.Load(Server.MapPath("~/offer_letter.rpt"));
                            leftfooterpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer1.png");
                            stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_stamp.jpg");
                        }
                    }
                    leftfooterpath = leftfooterpath.Replace("\\", "\\\\");
                    stamppath = stamppath.Replace("\\", "\\\\");
                    string companyimagepath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\") + d.getsinglestring("SELECT comp_logo from pay_company_master where comp_code = '" + dr.GetValue(0).ToString() + "'");
                    crystalReport.DataDefinition.FormulaFields["company_image_path"].Text = @"'" + companyimagepath + "'";

                    string where_client_code = "";
                    if (Session["comp_code"].ToString() == "C01")
                    {

                        where_client_code = "Staff";

                    }
                    else
                        if (Session["comp_code"].ToString() == "C02")
                        {

                            where_client_code = "IHMS";
                        }


                    string emp = d.getsinglestring("select count(emp_code) from pay_employee_master where comp_code = '" + Session["COMP_CODE"].ToString() + "' and emp_code in(" + offer_letter_list + ") AND (`left_date` IS NULL) and offer_letter_email='1' and client_code = '" + where_client_code + "' ");

                    string emp_code = d.getsinglestring("select count(emp_code) from pay_employee_master where comp_code = '" + Session["COMP_CODE"].ToString() + "' and emp_code in(" + offer_letter_list + ")  AND (`left_date` IS NULL) and client_code = '" + where_client_code + "'");

                    if (emp == emp_code)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Offer Letter is Already Send!!');", true);
                        return;
                    }

                    query = "SELECT concat('THIS IS TO BE INFORM YOU THAT WE ARE ',pay_company_master.company_name,', @@@@@@@@EMPLOYEE NAME - ',pay_employee_master.emp_name,'  @@@@@@@@EMPLOYEE ID - ',pay_employee_master.id_as_per_dob,' @@@@@@@@DESIGNATION - ',pay_grade_master.grade_desc,' @@@@@@@@DEPLOYED CLIENT & ADDRESS - ',pay_client_master.client_name,' ',pay_unit_master.unit_add2,'. @@@@@@@@JOINING DATE -  ',upper(DATE_FORMAT(pay_employee_master.joining_date, '%D %b %Y'))) as 'rightfooterpath', pay_employee_master.emp_name,pay_grade_master.grade_desc, pay_client_master.client_name, pay_unit_master.`UNIT_CITY` as 'unit_name', pay_unit_master.unit_add2, pay_employee_master.id_as_per_dob AS 'ihmscode', DATE_FORMAT(pay_employee_master.offer_letter_send_date, '%d-%m-%Y') AS 'joining_date',DATE_FORMAT(pay_employee_master.joining_date, '%d-%m-%Y') AS 'company_contact_no', upper(pay_company_master.company_name) as company_name, upper(pay_company_master.address1) as address1, pay_company_master.city,  pay_company_master.state, pay_unit_master.state_name, pay_company_master.company_contact_no, pay_company_master . address1  as  address1 ,'" + leftfooterpath + "' as 'leftfooterpath' ,'" + stamppath + "' as 'stappath',CONCAT(UPPER( pay_company_master . company_name ), ',',  pay_company_master . address1 , ',',  pay_company_master . city , ',',  pay_company_master . state ) AS 'emp_name',offer_letter_amount as 'emp_code' FROM pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_company_master ON pay_employee_master.comp_code = pay_company_master.comp_code INNER JOIN pay_grade_master ON pay_employee_master.comp_code = pay_grade_master.comp_code AND pay_employee_master.grade_code = pay_grade_master.grade_code where  pay_unit_master.unit_code in(" + obj + ") and pay_employee_master.comp_code='" + dr.GetValue(0).ToString() + "' and emp_code in(" + offer_letter_list + ")  and offer_letter_email = 0 and left_date is null  and pay_employee_master.client_code = '" + where_client_code + "'";

                    System.Data.DataTable dt = new System.Data.DataTable();
                    MySqlCommand cmd1 = new MySqlCommand(query);
                    MySqlDataReader sda = null;
                    cmd1.Connection = d.con;
                    d.con.Open();
                    sda = cmd1.ExecuteReader();
                    dt.Load(sda);
                    d.con.Close();
                    string body = "";
                    if (dt.Rows.Count > 0)
                    {
                        int i = 0;
                        body = "<B><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>Hi, <p>Please find the attached Offer Letter for the following employees. </FONT></FONT></FONT></B><p><Table border =1><tr><th><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>SR. No.</FONT></FONT></FONT></th><th><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>Client Name.</FONT></FONT></FONT></th><th><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>state Name.</FONT></FONT></FONT></th><th><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>Location Name.</FONT></FONT></FONT></th><th><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>EMPLOYEE NAME</FONT></FONT></FONT></th><th><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>DESIGNATION</FONT></FONT></FONT></th></tr>";
                        foreach (DataRow row in dt.Rows)
                        {
                            body = body + "<tr><td><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>" + ++i + "</FONT></FONT></FONT></td><td><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>" + row["client_name"].ToString() + "</FONT></FONT></FONT></td><td><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>" + row["state_name"].ToString() + "</FONT></FONT></FONT></td><td><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>" + row["unit_name"].ToString() + "</FONT></FONT></FONT></td><td><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>" + row["EMP_NAME"].ToString() + "</FONT></FONT></FONT></td><td><FONT COLOR=\"#17365d\"><FONT FACE=\"Verdana, serif\"><FONT SIZE=2>" + row["grade_desc"].ToString() + "</FONT></FONT></FONT></td></tr>";
                        }
                        body = body + "</Table> <p>";
                        crystalReport.Refresh();
                        crystalReport.SetDataSource(dt);
                        //if (ddl_client.SelectedValue == "BAGIC_OC")
                        //{
                        //    crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Joining_letter_oc.pdf");

                        //}
                        //else

                        
                        if (ddl_client.SelectedValue == "Staff" || ddl_client.SelectedValue == "IHMS")
                        {
                            crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "offer_letter.pdf");

                        }

                        crystalReport.Close();
                        crystalReport.Clone();
                        crystalReport.Dispose();
                        GC.Collect();
                        GC.WaitForPendingFinalizers();

                        try
                        {
                            string chk_client_mailid = "";
                            chk_client_mailid = d.getsinglestring("select email_id,password from pay_client_master where client_code = '" + ddl_client.SelectedValue + "'");
                            if (chk_client_mailid == "")
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Check Client Email ID');", true);
                                return;
                            }
                            string chk_client_pass = "";
                            chk_client_pass = d.getsinglestring("select password from pay_client_master where client_code = '" + ddl_client.SelectedValue + "'");
                            if (chk_client_pass == "")
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Check Client Email ID Password');", true);
                                return;
                            }

                            d.con.Open();

                            string where_client_code1 = "";
                            if (Session["comp_code"].ToString() == "C01")
                            {

                                where_client_code = "Staff";

                            }
                            else
                                if (Session["comp_code"].ToString() == "C02")
                                {

                                    where_client_code = "IHMS";
                                }



                            MySqlCommand cmdnew = new MySqlCommand("SET SESSION group_concat_max_len = 100000;SELECT cast(group_concat(distinct EMP_EMAIL_ID) as char),emp_name , pay_employee_master.client_code, pay_employee_master.comp_code, pay_employee_master.location,pay_unit_master.zone,cast(group_concat(distinct EMP_EMAIL_ID) as char) FROM pay_employee_master inner join pay_unit_master on pay_unit_master.comp_code = pay_employee_master.comp_code and pay_unit_master.unit_code = pay_employee_master.unit_code  where pay_employee_master.comp_code = '" + dr.GetValue(0).ToString() + "' and pay_employee_master.unit_code = '" + dr.GetValue(1).ToString() + "' and pay_employee_master.client_code = '" + where_client_code + "' AND `left_date` IS NULL and emp_code in(" + offer_letter_list + ") ", d.con);
                            MySqlDataReader drnew = cmdnew.ExecuteReader();
                            System.Data.DataTable DataTable1 = new System.Data.DataTable();
                            DataTable1.Load(drnew);
                            d.con.Close();
                            foreach (DataRow row in DataTable1.Rows)
                            {
                                mail_send(row[0].ToString(), row[1].ToString(), row[2].ToString(), row[3].ToString(), 3, "IH&MS - Offer Letters", ddl_state.SelectedValue, dr.GetValue(1).ToString(), counter1, body, row[6].ToString(), offer_letter_list);
                            }
                           
                        }
                        catch (Exception ex) { throw ex; }
                        finally { d.con.Close(); }
                    }
                }
                d.con1.Close();
            }

            string where_client1 = "";
            if (Session["comp_code"].ToString() == "C01")
            {

                where_client1 = "Staff";

            }
            else
                if (Session["comp_code"].ToString() == "C02")
                {

                    where_client1 = "IHMS";
                }


            string select_not_sendemail = d.getsinglestring("select group_concat(distinct  pay_unit_master.unit_name) FROM pay_employee_master INNER JOIN pay_unit_master ON pay_unit_master.unit_code = pay_employee_master.unit_code AND pay_unit_master.comp_code = pay_employee_master.comp_code WHERE pay_employee_master.client_code = '" + ddl_client.SelectedValue + "' AND pay_employee_master.UNIT_CODE IN (" + inlist + ") and emp_code in(" + offer_letter_list + ") AND offer_letter_email = 0 AND left_date IS NULL  and pay_employee_master.client_code = '" + where_client1 + "'");
            if (select_not_sendemail != "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Check Internet Connection or  Branch Mail ID For " + select_not_sendemail + "  ');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Email Sent successfully!!');", true);
            }

            display_gv_offer_letter();

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
            d.con1.Close();

            if (ddl_client.SelectedValue == "Staff" || ddl_client.SelectedValue == "IHMS")
            {
                File.Delete(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "offer_letter.pdf");
            }
            //else
            //{
            //    File.Delete(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Joining_letter.pdf");
            //}
        }
    }
    protected void gv_offer_letter_report_PreRender(object sender, EventArgs e)
    {

    }
    protected void gv_offer_letter_report_RowDataBound(object sender, GridViewRowEventArgs e)
    {

    }
}