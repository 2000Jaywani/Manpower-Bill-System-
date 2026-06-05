using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Days_approval : System.Web.UI.Page
{
    DAL d = new DAL();
    DAL d1 = new DAL();
    public static string month_name = "";
    public string Message = "0", policy = "0", appro_attendannce = "0", reject_attendance = "0", appro_attendannce_finanace = "0", deployment = "0", closed_branch = "0", admin_manager_approve = "0", billing_selection = "", month_list2 = "", year2 = "";
    public string Emp_Message = "0", Emp_reject_attendance = "0", Emp_appro_attendannce = "0", emp_admin_manager_approve = "0", Emp_appro_attendannce_finanace = "0", Emp_deployment = "0", Emp_closed_branch = "0";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["comp_code"] == null || Session["comp_code"].ToString() == "")
        {
            Response.Redirect("Login_Page.aspx");
        }
        if (!IsPostBack)
        {
            ddl_client.Items.Clear();
            client_name_r_m(); // r&m Approval 15-04-2021 komal
            btn_r_m.Visible = false; // r&m approval 15-04-2021 komal
            gv_r_m.Visible = false; // R&M approval 15-04-2021 komal
            pnl_feedback_report.Visible = false;
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CASE WHEN  client_code  = 'BALIK HK' THEN CONCAT( client_name , ' HK') WHEN  client_code  = 'BALIC SG' THEN CONCAT( client_name , ' SG') WHEN  client_code  = 'BAG' THEN CONCAT( client_name , ' HK') WHEN  client_code  = 'BG' THEN CONCAT( client_name , ' SG') ELSE  client_name  END AS 'client_name', client_code from pay_client_master where comp_code='" + Session["comp_code"] + "' and client_active_close='0' ORDER BY client_code", d.con);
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

                    //Attendance approve client
                    ddl_client_attend.DataSource = dt_item;
                    ddl_client_attend.DataTextField = dt_item.Columns[0].ToString();
                    ddl_client_attend.DataValueField = dt_item.Columns[1].ToString();
                    ddl_client_attend.DataBind();
                }
                dt_item.Dispose();
                d.con.Close();
                ddl_client.Items.Insert(0, "Select");
                ddl_client_attend.Items.Insert(0, "Select");
                clear();

            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();
            }
            check_days.Visible = false;


            ViewState["Message"] = 0;
            ViewState["policy"] = 0;
            ViewState["appro_attendannce"] = 0;
            ViewState["reject_attendance"] = 0;
            ViewState["appro_attendannce_finanace"] = 0;
            ViewState["deployment"] = 0;
            ViewState["closed_branch"] = 0;
            ViewState["admin_manager_approve"] = 0;

            ViewState["Emp_Message"] = 0;
            ViewState["Emp_reject_attendance"] = 0;
            ViewState["Emp_appro_attendannce"] = 0;
            ViewState["emp_admin_manager_approve"] = 0;
            ViewState["Emp_appro_attendannce_finanace"] = 0;
            ViewState["Emp_deployment"] = 0;
            ViewState["Emp_closed_branch"] = 0;
            remaining_panel.Visible = false; policy_panel.Visible = false; approval_panel.Visible = false; reject_panel.Visible = false; approval_finance_panel.Visible = false; panel_deployment.Visible = false; Notification_panel.Visible = false; panel_clo_branch.Visible = false;


        }

        Message = ViewState["Message"].ToString();
        policy = ViewState["policy"].ToString();
        appro_attendannce = ViewState["appro_attendannce"].ToString();
        appro_attendannce_finanace = ViewState["appro_attendannce_finanace"].ToString();
        reject_attendance = ViewState["reject_attendance"].ToString();
        deployment = ViewState["deployment"].ToString();
        closed_branch = ViewState["closed_branch"].ToString();
        admin_manager_approve = ViewState["admin_manager_approve"].ToString();

        Emp_Message = ViewState["Emp_Message"].ToString();
        Emp_reject_attendance = ViewState["Emp_reject_attendance"].ToString();
        Emp_appro_attendannce = ViewState["Emp_appro_attendannce"].ToString();
        emp_admin_manager_approve = ViewState["emp_admin_manager_approve"].ToString();
        Emp_appro_attendannce_finanace = ViewState["Emp_appro_attendannce_finanace"].ToString();
        Emp_deployment = ViewState["Emp_deployment"].ToString();
        Emp_closed_branch = ViewState["Emp_closed_branch"].ToString();

    }
    protected void show_gridview()
    {
        MySqlCommand cmd1 = new MySqlCommand("SELECT client,state_name,pay_attendance_muster.unit_code, CONCAT(pay_billing_unit_rate_history.emp_name, '_', pay_employee_master.employee_type) AS 'emp_name' ,pay_attendance_muster.emp_code,pay_attendance_muster.TOT_DAYS_PRESENT,pay_attendance_muster.TOT_DAYS_ABSENT,unit_name,last_day_hold_reason, case when last_days_approval=2 then 'Approved' when last_days_approval=3 then 'Hold' end as 'Status' FROM pay_billing_unit_rate_history inner join pay_attendance_muster on pay_billing_unit_rate_history.unit_code=pay_attendance_muster.unit_code and pay_billing_unit_rate_history.emp_code=pay_attendance_muster.emp_code  and  pay_billing_unit_rate_history.month = pay_attendance_muster.month AND pay_billing_unit_rate_history.year = pay_attendance_muster.year INNER JOIN pay_employee_master ON pay_billing_unit_rate_history.comp_code = pay_employee_master.COMP_CODE AND pay_billing_unit_rate_history.emp_code = pay_employee_master.emp_CODE  where pay_attendance_muster.comp_code='" + Session["comp_code"].ToString() + "' and  pay_billing_unit_rate_history.client_code='" + ddl_client.SelectedValue + "' and pay_attendance_muster.month='" + txt_date.Text.Substring(0, 2) + "' and pay_attendance_muster.year='" + txt_date.Text.Substring(3) + "'  AND last_days_approval != '0' ", d.con);
        d.con.Open();
        try
        {
            MySqlDataReader dr1 = cmd1.ExecuteReader();
            if (dr1.HasRows)
            {
                check_days.Visible = true;
                DataTable dt = new DataTable();
                dt.Load(dr1);
                gv_check_days_record.DataSource = dt;
                gv_check_days_record.DataBind();
                gv_check_days_record.Visible = true;

            }
            else
            {
                DataTable dt = new DataTable();
                dt.Load(dr1);
                gv_check_days_record.DataSource = dt;
                gv_check_days_record.DataBind();

                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No Matching Record!!!');", true);


            }
            dr1.Close();
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }
    protected void btn_process_Click(object sender, EventArgs e)
    {
        show_gridview();
    }
    protected void btn_approve_Click(object sender, EventArgs e)
    {
        //GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
        //string emp_code = grdrow.Cells[5].Text;
        int res = 0;
        string emp_code = "";
        string emp_code_list = "";
        foreach (GridViewRow gvrow in gv_check_days_record.Rows)
        {
            emp_code = (string)gv_check_days_record.DataKeys[gvrow.RowIndex].Value;
            var checkbox = gvrow.FindControl("chk_client_record") as System.Web.UI.WebControls.CheckBox;
            if (checkbox.Checked == true)
            {
                emp_code_list = emp_code_list + "'" + emp_code + "',";
                d.operation(" update pay_billing_unit_rate_history set last_days_approval=2 where comp_code='" + Session["comp_code"].ToString() + "'and client_code='" + ddl_client.SelectedValue + "' and month='" + txt_date.Text.Substring(0, 2) + "' and year='" + txt_date.Text.Substring(3) + "' and emp_code='" + emp_code + "'");
                res = 1;
            }
            //else
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select Atleast One Record');", true);
            //}
        }
        if (emp_code_list == "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select Atleast One Record');", true);
        }
        if (res > 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Approved Successfully');", true);
            show_gridview();
        }

    }
    protected void btn_hold_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
        string emp_code = grdrow.Cells[7].Text;
        string reject_reason = (grdrow.FindControl("txt_reason") as System.Web.UI.WebControls.TextBox).Text;
        if (reject_reason == "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Reason First');", true);
            show_gridview();
        }
        else
        {
            int res = d.operation(" update pay_billing_unit_rate_history set last_days_approval=3, last_day_hold_reason='" + reject_reason + "' where comp_code='" + Session["comp_code"].ToString() + "'and client_code='" + ddl_client.SelectedValue + "' and month='" + txt_date.Text.Substring(0, 2) + "' and year='" + txt_date.Text.Substring(3) + "' and emp_code='" + emp_code + "'");
            if (res > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Payment Hold Successfully');", true);
                show_gridview();
            }

        }
    }
    protected void gv_check_days_record_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_check_days_record.UseAccessibleHeader = false;
            gv_check_days_record.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }
    protected void gv_check_days_record_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
        }


        e.Row.Cells[5].Visible = false;
        e.Row.Cells[7].Visible = false;
    }

    //Attendance Approval 
    protected void ddl_client_attend_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        clear();
        if (ddl_client_attend.SelectedValue != "Select")
        {
            //State
            ddl_state.Items.Clear();
            ddl_unitcode.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("select distinct(STATE_NAME) from pay_client_state_role_grade where comp_code='" + Session["COMP_CODE"].ToString() + "' and client_code = '" + ddl_client_attend.SelectedValue + "' and EMP_CODE in ('" + Session["LOGIN_ID"].ToString() + "') and unit_code in(select unit_code from pay_unit_master where comp_code='" + Session["COMP_CODE"].ToString() + "' and client_code = '" + ddl_client_attend.SelectedValue + "'  AND (branch_close_date is null || branch_close_date = '' ||branch_close_date  >= STR_TO_DATE('01/" + txttodate.Text + "', '%d/%m/%Y'))) order by state_name ", d.con);
            d.con.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_state.DataSource = dt_item;
                    ddl_state.DataTextField = dt_item.Columns[0].ToString();
                    ddl_state.DataValueField = dt_item.Columns[0].ToString();
                    ddl_state.DataBind();

                    validation_flag();
                }
                dt_item.Dispose();
                d.con.Close();
                ddl_state.Items.Insert(0, "Select");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();
                ddl_unitcode.Items.Clear();
            }
        }
        else
        {
            ddl_state.Items.Clear();
            ddl_unitcode.Items.Clear();
        }

    }
    protected void ddl_state_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        ddl_unitcode.Items.Clear();
        clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CONCAT((SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_NAME,'_',UNIT_ADD1) as UNIT_NAME, unit_code,flag from pay_unit_master where state_name = '" + ddl_state.SelectedValue + "' and comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client_attend.SelectedValue + "' AND UNIT_CODE in(select UNIT_CODE from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE in ('" + Session["LOGIN_ID"].ToString() + "') AND client_code='" + ddl_client_attend.SelectedValue + "') AND (branch_close_date is null || branch_close_date = '' ||branch_close_date  >= STR_TO_DATE('01/" + txttodate.Text + "', '%d/%m/%Y'))  ORDER BY 1", d.con);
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
                ddl_unitcode.Items.Insert(0, "ALL");
            }
            dt_item.Dispose();
            d.con.Close();

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }

    protected void btn_attend_show_Click(object sender, EventArgs e)
    {
        gv_attendace_load();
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
            //  dt = d.approve_attendance_download(Session["COMP_CODE"].ToString(), ddl_client_attend.SelectedValue, ddl_state.SelectedValue, ddl_unitcode.SelectedValue, txttodate.Text.Substring(0, 2), txttodate.Text.Substring(3), 1,"", "");

            //   DataTable dt = new DataTable();
            string flag = " AND pay_files_timesheet.invoice_flag = 0  and  pay_files_timesheet.flag = 1 and pay_files_timesheet.status = 'Approve By Admin' and pay_files_timesheet.status is not null   order by pay_files_timesheet . state, pay_unit_master.unit_name";
            string where1 = "pay_files_timesheet.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_files_timesheet.client_code = '" + ddl_client_attend.SelectedValue + "' AND pay_files_timesheet.state = '" + ddl_state.SelectedValue + "' and pay_files_timesheet.unit_code='" + ddl_unitcode.SelectedValue + "' AND   pay_files_timesheet.month = '" + txttodate.Text.Substring(0, 2) + "' AND pay_files_timesheet.year = '" + txttodate.Text.Substring(3) + "' ";

            if (ddl_state.SelectedValue == "ALL")
            {
                where1 = "pay_files_timesheet.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_files_timesheet.client_code = '" + ddl_client_attend.SelectedValue + "'   AND   pay_files_timesheet.month = '" + txttodate.Text.Substring(0, 2) + "' AND pay_files_timesheet.year = '" + txttodate.Text.Substring(3) + "' ";
            }
            else if (ddl_unitcode.SelectedValue == "ALL")
            {
                where1 = "pay_files_timesheet.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_files_timesheet.client_code = '" + ddl_client_attend.SelectedValue + "' AND pay_files_timesheet.state = '" + ddl_state.SelectedValue + "'  AND   pay_files_timesheet.month = '" + txttodate.Text.Substring(0, 2) + "' AND pay_files_timesheet.year = '" + txttodate.Text.Substring(3) + "' ";
            }
            //if (count == 2)
            //{
            where1 = " pay_files_timesheet.flag !=2 and " + where1;
            //}


            d.con.Open();
            MySqlCommand cmd = new MySqlCommand("SELECT  client_name  AS 'client_name',  pay_files_timesheet . state  as 'state_name',  unit_name  as 'branch_name', cast(concat( month ,'/',year) as char) as 'month_year',status,   file_name  as 'Attendance_file', pay_files_timesheet.unit_code as 'unit_code',CASE WHEN reject_status = '0' THEN '' ELSE reject_status END AS 'rejected_reason',pay_files_timesheet.id FROM  pay_files_timesheet  INNER JOIN  pay_client_master  ON  pay_files_timesheet . client_code  =  pay_client_master . client_code  INNER JOIN  pay_unit_master  ON  pay_unit_master . COMP_CODE  =  pay_files_timesheet . COMP_CODE  AND  pay_unit_master . unit_code  =  pay_files_timesheet . unit_code  WHERE " + where1 + " " + flag, d.con);
            MySqlDataAdapter dt_item = new MySqlDataAdapter(cmd);
            dt_item.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                gv_approve_attendace.DataSource = dt;
                gv_approve_attendace.DataBind();
                string feedback_applicable = d.getsinglestring("select feedback_flag from  pay_client_master where comp_code='" + Session["comp_code"].ToString() + "' and client_code='" + ddl_client_attend.SelectedValue + "'");

                if (feedback_applicable == "1")
                {
                    gv_approve_attendace.Columns[9].Visible = true;
                }
                else
                {
                    gv_approve_attendace.Columns[9].Visible = false;

                }



                gv_attendance_panel.Visible = true;
                btn_attend_approve.Visible = true;
                btn_reject_gv.Visible = true;
                btn_client_attend.Visible = true;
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
        e.Row.Cells[6].Visible = false;
        //e.Row.Cells[8].Visible = false;
        //e.Row.Cells[9].Visible = false;
        e.Row.Cells[10].Visible = false;
        e.Row.Cells[11].Visible = false;
        //e.Row.Cells[12].Visible = false;
    }
    protected void zip_download_Click(object sender, EventArgs e)
    {
        string clientdir = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "final_invoice\\" + ddl_client_attend.SelectedValue.Replace(" ", "_") + "_attendance");
        try
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = d.approve_attendance_download(Session["COMP_CODE"].ToString(), ddl_client_attend.SelectedValue, ddl_state.SelectedValue, ddl_unitcode.SelectedValue, txttodate.Text.Substring(0, 2), txttodate.Text.Substring(3), 2, "", "");

            if (dt.Rows.Count > 0)
            {
                string zip_filename = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "final_invoice\\" + ddl_client_attend.SelectedItem.ToString().Replace(" ", "_") + "_ATTENDANCE.zip");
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
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + ddl_client_attend.SelectedItem.ToString().Replace(" ", "_") + "_ATTENDANCE.zip");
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
    protected void downloadfile(string filename, string unit_name)
    {

        var result = filename.Substring(filename.Length - 4);
        if (result.Contains("jpeg"))
        {
            result = ".jpeg";
        }
        try
        {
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

        string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ',' });
        string filename = commandArgs[0];
        string unit_name = commandArgs[1];

        if (filename != "")
        {
            downloadfile(filename, unit_name);
        }

        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attachment File Cannot Be Uploaded !!!')", true);
        }
    }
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
        try { ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true); }
        catch { }
        int result = 0;
        string emp_code = null;
        string unit_code = "", not_approve_unit = "", unit_name = "";
        string feedback_applicable = d.getsinglestring("select feedback_flag from  pay_client_master where comp_code='" + Session["comp_code"].ToString() + "' and client_code='" + ddl_client_attend.SelectedValue + "'");
        if (feedback_applicable == "1")
        {
            foreach (GridViewRow gvrow in gv_approve_attendace.Rows)
            {
                unit_name = gvrow.Cells[3].Text;
                unit_code = "";
                unit_code = (string)gv_approve_attendace.DataKeys[gvrow.RowIndex].Value;
                var checkbox = gvrow.FindControl("chk_client") as System.Web.UI.WebControls.CheckBox;
                string aprove_fb = d.getsinglestring("select flag from feedback_master where comp_code='" + Session["comp_code"].ToString() + "' and client_code='" + ddl_client_attend.SelectedValue + "' and unit_code = '" + unit_code + "' and month = '" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "' and (flag != '2' || flag = '1')");
                if (checkbox.Checked == true && aprove_fb != "4" )
                {
                    if (not_approve_unit == "")
                    {
                        not_approve_unit = unit_name;
                    }
                    else
                    {
                        not_approve_unit += "," + unit_name;
                    }
                }
            }
            if (not_approve_unit != "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Feedback Not Approve " + not_approve_unit + " !!!')", true);
                return;
            }
        }
            foreach (GridViewRow gvrow in gv_approve_attendace.Rows)
            {
                unit_code = null;
                emp_code = null;
                unit_code = (string)gv_approve_attendace.DataKeys[gvrow.RowIndex].Value;


            var checkbox = gvrow.FindControl("chk_client") as System.Web.UI.WebControls.CheckBox;
            if (checkbox.Checked == true)
            {

                try
                {
                    emp_code = d.get_group_concat("select distinct(emp_code) as 'emp_code' from pay_attendance_muster where  COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' and unit_code='" + unit_code + "' and month = '" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "' and flag != 0");


                    emp_code = emp_code.Replace(",", "','");
                    if (!emp_code.Equals(""))
                    {
                        result = d.operation("update pay_files_timesheet set flag = '4', status = 'Approve By Admin Manager', reject_status='0' where COMP_CODE='" + Session["COMP_CODE"].ToString() + "' and unit_code='" + unit_code + "' and month = '" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "' and flag != '2' ");

                        result = d.operation("update pay_attendance_muster set flag = '4' where COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' and  month ='" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "'  and unit_code='" + unit_code + "'");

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
                //string id1 = gv_approve_attendace.Rows[gvrow.RowIndex].Cells[11].Text;
                // string unit_code_rej = gv_approve_attendace.Rows[gvrow.RowIndex].Cells[10].Text;
                string unit_code_rej = (string)gv_approve_attendace.DataKeys[gvrow.RowIndex].Value;
                TextBox txt_returnqty = (TextBox)gvrow.FindControl("reject_reason");
                reject_reason = (txt_returnqty.Text);

                if (reject_reason == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Reject Reason')", true);
                    gv_attendace_load();
                    return;

                }


                // int result = 0;


                string emp_code = d.get_group_concat("select distinct(emp_code) as 'emp_code' from pay_attendance_muster where  COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' and unit_code='" + unit_code_rej + "' and month = '" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "' and flag != 0");

                emp_code = emp_code.Replace(",", "','");

                if (reject_reason != "")
                {
                    if (emp_code != "")
                    {
                        result = d.operation("update pay_files_timesheet set flag = '1', status='Reject By Admin Manager',reject_status='" + reject_reason + "' where COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' and  month ='" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "'  and unit_code='" + unit_code_rej + "'");
                        result = d.operation("update pay_attendance_muster set flag = '0' where COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' and  month ='" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "'  and unit_code='" + unit_code_rej + "' and emp_code in ('" + emp_code + "')");
                        result = d.operation("update feedback_master set flag='3', status = 'Reject By Admin Manager' where COMP_CODE='" + Session["COMP_CODE"].ToString() + "' and unit_code='" + unit_code_rej + "' and month = '" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "' and (flag != '2' && flag = '1') ");

                    }
                }



            }

        }
        if (result > 0)
        {
            gv_attendace_load();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attendace Rejected Successfully !!');", true);
        }
        else
        {
            gv_attendace_load();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attendace Not Rejected !!');", true);

        }
    }

    protected void btn_attend_Click(object sender, EventArgs e)
    {
        try
        {
            string where = "";
            where = " pay_attendance_muster.comp_code = '" + Session["comp_code"].ToString() + "' and pay_attendance_muster.unit_code = '" + ddl_unitcode.SelectedValue + "'   and pay_attendance_muster.month = '" + txttodate.Text.Substring(0, 2) + "' and pay_attendance_muster.Year = '" + txttodate.Text.Substring(3) + "' and pay_attendance_muster.tot_days_present > 0 AND pay_attendance_muster.flag = 1 ORDER BY  pay_unit_master.state_name , pay_unit_master.unit_name ,emp_name";
            if (ddl_state.SelectedValue == "ALL")
            {
                where = " pay_attendance_muster.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.client_code = '" + ddl_client_attend.SelectedValue + "'  and pay_attendance_muster.month = '" + txttodate.Text.Substring(0, 2) + "' and pay_attendance_muster.Year = '" + txttodate.Text.Substring(3) + "' and pay_attendance_muster.tot_days_present > 0  AND pay_attendance_muster.flag = 1 ORDER BY  pay_unit_master.state_name , pay_unit_master.unit_name ,emp_name";
            }
            else if (ddl_unitcode.SelectedValue == "ALL")
            {
                where = " pay_attendance_muster.comp_code = '" + Session["comp_code"].ToString() + "' and pay_unit_master.client_code = '" + ddl_client_attend.SelectedValue + "'  and pay_unit_master.state_name = '" + ddl_state.SelectedValue + "' and pay_attendance_muster.month = '" + txttodate.Text.Substring(0, 2) + "' and pay_attendance_muster.Year = '" + txttodate.Text.Substring(3) + "'  and pay_attendance_muster.tot_days_present > 0 AND pay_attendance_muster.flag = 1 ORDER BY  pay_unit_master.state_name , pay_unit_master.unit_name ,emp_name";
            }

            string getdays = "", sql = "";
            string start_date_common = get_start_date();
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

            sql = "SELECT  pay_unit_master.client_code, pay_unit_master.zone, pay_unit_master.txt_zone, pay_unit_master.state_name, branch_type, pay_unit_master.unit_city, pay_unit_master.unit_name, pay_unit_master.client_branch_code, emp_name, (SELECT  pay_grade_master.GRADE_DESC FROM pay_grade_master WHERE pay_grade_master.GRADE_CODE = pay_employee_master.GRADE_CODE limit 1) AS 'GRADE_DESC', pay_attendance_muster.ot_hours, " + getdays + " pay_attendance_muster.tot_days_present, pay_attendance_muster.tot_days_absent AS absent, pay_attendance_muster.tot_working_days AS 'total days', IF(pay_employee_master.LEFT_DATE IS NULL, 'CONTINUE', 'LEFT') AS 'STATUS' FROM pay_employee_master INNER JOIN pay_attendance_muster ON pay_attendance_muster.emp_code = pay_employee_master.emp_code AND pay_attendance_muster.comp_code = pay_employee_master.comp_code AND pay_attendance_muster.unit_code = pay_employee_master.unit_code INNER JOIN pay_unit_master ON pay_unit_master.COMP_CODE = pay_attendance_muster.COMP_CODE AND pay_unit_master.UNIT_CODE = pay_attendance_muster.UNIT_CODE LEFT JOIN pay_attendance_muster t2 ON t2.year = " + (int.Parse(txttodate.Text.Substring(0, 2)) == 1 ? int.Parse(txttodate.Text.Substring(3)) - 1 : int.Parse(txttodate.Text.Substring(3))) + " AND pay_attendance_muster.COMP_CODE = t2.COMP_CODE AND pay_attendance_muster.UNIT_CODE = t2.UNIT_CODE AND pay_attendance_muster.EMP_CODE = t2.EMP_CODE AND t2.month = " + (int.Parse(txttodate.Text.Substring(0, 2)) == 1 ? 12 : int.Parse(txttodate.Text.Substring(0, 2)) - 1) + " WHERE  " + where;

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

                Response.AddHeader("content-disposition", "attachment;filename=ATTENDANCE_COPY_" + ddl_client.SelectedItem.Text.Replace(" ", "_").Replace(",", "_").Replace(".", "_") + ".xls");

                Repeater Repeater1 = new Repeater();
                Repeater1.DataSource = ds;
                Repeater1.HeaderTemplate = new MyTemplate(ListItemType.Header, ds, start_date_common, cal_days, ddl_state.SelectedValue);
                Repeater1.ItemTemplate = new MyTemplate(ListItemType.Item, ds, start_date_common, "", ddl_state.SelectedValue);
                Repeater1.FooterTemplate = new MyTemplate(ListItemType.Footer, null, start_date_common, "", ddl_state.SelectedValue);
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
                        colspan = 43;
                    }
                    else if (days == 31)
                    {
                        header = header + "<th>29</th><th>30</th><th>31</th>";
                        daysadd = 3;
                        colspan = 44;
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

                    lc = new LiteralControl("<table border=1><tr><th colspan=" + colspan + " bgcolor=yellow align=center>ATTENDANCE COPY FOR " + Days_approval.month_name.ToUpper() + "</th></tr><tr><th>SL. <br style=\"mso-data-placement:same-cell;\">NO.</th><th>ZONE</th><th>REGION</th><th>STATE</th>" + (ds.Tables[0].Rows[ctr]["client_code"].ToString() == "BAGICTM" ? "<th>DISTRICT</th>" : "") + "<th>LOCATION</th><th>BRANCH<br style=\"mso-data-placement:same-cell;\"> CODE</th><th>NAME</th><th>DEG.</th><th>OT <br style=\"mso-data-placement:same-cell;\">HRS.</th>" + header + "<th>TOTAL <br style=\"mso-data-placement:same-cell;\">P/DAY</th><th>ABSENT<br style=\"mso-data-placement:same-cell;\"> DAY</th><th>TOTAL <br style=\"mso-data-placement:same-cell;\">DAYS</th>" + (type_cl == 1 ? "" : "<th>STATUS</th>") + "</tr>");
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

                    lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["txt_zone"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["zone"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["state_name"].ToString().ToUpper() + "</td>" + (ds.Tables[0].Rows[ctr]["client_code"].ToString() == "BAGICTM" ? "<td>" + ds.Tables[0].Rows[ctr]["unit_city"].ToString().ToUpper() + "</td>" : "") + "<td>" + ds.Tables[0].Rows[ctr]["unit_name"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["client_branch_code"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_name"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["grade_desc"].ToString().ToUpper() + "</td><td>" + ds.Tables[0].Rows[ctr]["ot_hours"].ToString().ToUpper() + "</td>" + bodystr + "<td>" + (month_days == 0 ? ds.Tables[0].Rows[ctr]["tot_days_present"] : present_day1) + "</td><td>" + (month_days == 0 ? count.ToString() : absent_day1) + "</td><td>" + (month_days == 0 ? ds.Tables[0].Rows[ctr]["total days"].ToString() : month_days.ToString()) + "</td>" + (type_cl == 1 ? "" : "<td>" + ds.Tables[0].Rows[ctr]["STATUS"].ToString() + "</td>") + "</tr>");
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
                            int col_span = (int.Parse(ds.Tables[0].Rows[ctr]["total days"].ToString()) + 9);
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
        grd_feedback.DataSource = null;
        grd_feedback.DataBind();
        gv_attendance_panel.Visible = false;
        btn_attend_approve.Visible = false;
        btn_reject_gv.Visible = false;
        btn_client_attend.Visible = false;

    }
    protected string get_start_date()
    {
        return d1.getsinglestring("SELECT IFNULL((SELECT start_date_common FROM pay_billing_master_history INNER JOIN pay_unit_master ON pay_billing_master_history.billing_unit_code = pay_unit_master.unit_code AND pay_billing_master_history.comp_code = pay_unit_master.comp_code WHERE pay_billing_master_history.billing_client_code = '" + ddl_client_attend.SelectedValue + "' AND month = '" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "' and  pay_billing_master_history.comp_code = '" + Session["COMP_CODE"].ToString() + "' limit 1),(SELECT start_date_common FROM pay_billing_master INNER JOIN pay_unit_master ON pay_billing_master.billing_unit_code = pay_unit_master.unit_code AND pay_billing_master.comp_code = pay_unit_master.comp_code WHERE pay_billing_master.billing_client_code = '" + ddl_client_attend.SelectedValue + "' AND pay_billing_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' limit 1))");
    }
    protected void btn_report_Click(object sender, EventArgs e)
    {
        attendance_status();
    }
    protected void attendance_status()
    {
        if (d.con1.State == ConnectionState.Open)
        {
            d.con1.Close();
            d.con1.Dispose();
            d.con1.ClearPoolAsync(d.con1);
        }

        try
        {
            ViewState["policy"] = 0;
            ViewState["Message"] = 0;
            ViewState["reject_attendance"] = 0;
            ViewState["appro_attendannce"] = 0;
            ViewState["appro_attendannce_finanace"] = 0;
            ViewState["deployment"] = 0;
            ViewState["closed_branch"] = 0;
            ViewState["admin_manager_approve"] = 0;
            System.Data.DataTable dt_item = new System.Data.DataTable();

            employee_count();
            remaining_panel.Visible = true; policy_panel.Visible = true; approval_panel.Visible = true; reject_panel.Visible = true; approval_finance_panel.Visible = true; panel_deployment.Visible = true; Notification_panel.Visible = true; panel_clo_branch.Visible = true;

            if (txttodate.Text.Length > 0)
            {
                //remaining attendance

                gv_remain_attendance.DataSource = null;
                gv_remain_attendance.DataBind();
                dt_item = d.chk_attendance(Session["COMP_CODE"].ToString(), ddl_client_attend.SelectedValue, txttodate.Text, 0, "");
                Message = "0";
                if (dt_item.Rows.Count > 0)
                {
                    ViewState["Message"] = dt_item.Rows.Count.ToString();
                    Message = ViewState["Message"].ToString();

                    gv_remain_attendance.DataSource = dt_item;
                    gv_remain_attendance.DataBind();
                    remaining_panel.Visible = true;
                }
                dt_item.Dispose();

                //policy attendance
                grd_policy.DataSource = null;
                grd_policy.DataBind();
                dt_item = d.chk_attendance(Session["COMP_CODE"].ToString(), ddl_client_attend.SelectedValue, txttodate.Text, 1, "");
                policy = "0";
                if (dt_item.Rows.Count > 0)
                {
                    ViewState["policy"] = dt_item.Rows.Count.ToString();
                    policy = ViewState["policy"].ToString();

                    grd_policy.DataSource = dt_item;
                    grd_policy.DataBind();
                    policy_panel.Visible = true;
                }
                dt_item.Dispose();

                //approval attendance

                gv_approved_attendance.DataSource = null;
                gv_approved_attendance.DataBind();
                dt_item = d.chk_attendance(Session["COMP_CODE"].ToString(), ddl_client_attend.SelectedValue, txttodate.Text, 2, "");
                appro_attendannce = "0";
                if (dt_item.Rows.Count > 0)
                {
                    ViewState["appro_attendannce"] = dt_item.Rows.Count.ToString();
                    appro_attendannce = ViewState["appro_attendannce"].ToString();

                    gv_approved_attendance.DataSource = dt_item;
                    gv_approved_attendance.DataBind();
                    approval_panel.Visible = true;
                }
                dt_item.Dispose();

                //reject Attendance

                gv_reject_attendance.DataSource = null;
                gv_reject_attendance.DataBind();
                dt_item = d.chk_attendance(Session["COMP_CODE"].ToString(), ddl_client_attend.SelectedValue, txttodate.Text, 3, "");
                reject_attendance = "0";
                if (dt_item.Rows.Count > 0)
                {
                    ViewState["reject_attendance"] = dt_item.Rows.Count.ToString();
                    reject_attendance = ViewState["reject_attendance"].ToString();

                    gv_reject_attendance.DataSource = dt_item;
                    gv_reject_attendance.DataBind();
                    reject_panel.Visible = true;
                }
                dt_item.Dispose();

                //approve by finance


                gv_appr_att_finance.DataSource = null;
                gv_appr_att_finance.DataBind();

                dt_item = d.chk_attendance(Session["COMP_CODE"].ToString(), ddl_client_attend.SelectedValue, txttodate.Text, 4, "");
                appro_attendannce_finanace = "0";
                if (dt_item.Rows.Count > 0)
                {
                    ViewState["appro_attendannce_finanace"] = dt_item.Rows.Count.ToString();
                    appro_attendannce_finanace = ViewState["appro_attendannce_finanace"].ToString();

                    gv_appr_att_finance.DataSource = dt_item;
                    gv_appr_att_finance.DataBind();

                }
                dt_item.Dispose();

                gv_branch_deployment.DataSource = null;
                gv_branch_deployment.DataBind();
                //branch having no deployment
                dt_item = d.chk_attendance(Session["COMP_CODE"].ToString(), ddl_client_attend.SelectedValue, txttodate.Text, 5, "");
                deployment = "0";
                if (dt_item.Rows.Count > 0)
                {
                    ViewState["deployment"] = dt_item.Rows.Count.ToString();
                    deployment = ViewState["deployment"].ToString();
                    gv_branch_deployment.DataSource = dt_item;
                    gv_branch_deployment.DataBind();

                }
                dt_item.Dispose();

                gv_branch_close.DataSource = null;
                gv_branch_close.DataBind();
                //branch have closed
                dt_item = d.chk_attendance(Session["COMP_CODE"].ToString(), ddl_client_attend.SelectedValue, txttodate.Text, 6, "");
                closed_branch = "0";
                if (dt_item.Rows.Count > 0)
                {
                    ViewState["closed_branch"] = dt_item.Rows.Count.ToString();
                    closed_branch = ViewState["closed_branch"].ToString();
                    gv_branch_close.DataSource = dt_item;
                    gv_branch_close.DataBind();

                }
                dt_item.Dispose();


                gv_admin_manager_approve.DataSource = null;
                gv_admin_manager_approve.DataBind();
                //Approve by admin manager
                dt_item = d.chk_attendance(Session["COMP_CODE"].ToString(), ddl_client_attend.SelectedValue, txttodate.Text, 13, "");
                admin_manager_approve = "0";
                if (dt_item.Rows.Count > 0)
                {
                    ViewState["admin_manager_approve"] = dt_item.Rows.Count.ToString();
                    admin_manager_approve = ViewState["admin_manager_approve"].ToString();
                    gv_admin_manager_approve.DataSource = dt_item;
                    gv_admin_manager_approve.DataBind();

                }
                dt_item.Dispose();
            }
            else
            { remaining_panel.Visible = false; grd_policy.Visible = false; approval_panel.Visible = false; gv_reject_attendance.Visible = false; gv_branch_deployment.Visible = false; }
        }
        catch (Exception ex) { throw ex; }
        finally
        {

        }

    }
    protected void employee_count()
    {

        try
        {
            ViewState["Emp_closed_branch"] = d.emp_count(Session["COMP_CODE"].ToString(), ddl_client_attend.SelectedValue, txttodate.Text, 0);
            ViewState["Emp_Message"] = d.emp_count(Session["COMP_CODE"].ToString(), ddl_client_attend.SelectedValue, txttodate.Text, 1);
            ViewState["Emp_appro_attendannce"] = d.emp_count(Session["COMP_CODE"].ToString(), ddl_client_attend.SelectedValue, txttodate.Text, 2);
            ViewState["Emp_reject_attendance"] = d.emp_count(Session["COMP_CODE"].ToString(), ddl_client_attend.SelectedValue, txttodate.Text, 3);
            ViewState["Emp_appro_attendannce_finanace"] = d.emp_count(Session["COMP_CODE"].ToString(), ddl_client_attend.SelectedValue, txttodate.Text, 4);
            ViewState["emp_admin_manager_approve"] = d.emp_count(Session["COMP_CODE"].ToString(), ddl_client_attend.SelectedValue, txttodate.Text, 5);
            ViewState["Emp_deployment"] = 0;


            Emp_Message = ViewState["Emp_Message"].ToString();
            Emp_reject_attendance = ViewState["Emp_reject_attendance"].ToString();
            Emp_appro_attendannce = ViewState["Emp_appro_attendannce"].ToString();
            emp_admin_manager_approve = ViewState["emp_admin_manager_approve"].ToString();
            Emp_appro_attendannce_finanace = ViewState["Emp_appro_attendannce_finanace"].ToString();
            Emp_deployment = ViewState["Emp_deployment"].ToString();
            Emp_closed_branch = ViewState["Emp_closed_branch"].ToString();
        }
        catch (Exception ex)
        {

        }
        finally
        {

        }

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

        }
    }

    // 15-04-2021 r&m approval 
    protected void ddl_client_r_m_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "2";
        if (ddl_client_r_m.SelectedValue != "Select")
        {
            //State
            ddl_state_r_m.Items.Clear();

            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("select distinct(STATE_NAME) from pay_client_state_role_grade where comp_code='" + Session["COMP_CODE"].ToString() + "' and client_code = '" + ddl_client_r_m.SelectedValue + "' and EMP_CODE in ('" + Session["LOGIN_ID"].ToString() + "') and unit_code in(select unit_code from pay_unit_master where comp_code='" + Session["COMP_CODE"].ToString() + "' and client_code = '" + ddl_client_r_m.SelectedValue + "'  AND (branch_close_date is null || branch_close_date = '')) order by state_name ", d.con);
            d.con.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_state_r_m.DataSource = dt_item;
                    ddl_state_r_m.DataTextField = dt_item.Columns[0].ToString();
                    ddl_state_r_m.DataValueField = dt_item.Columns[0].ToString();
                    ddl_state_r_m.DataBind();
                }
                dt_item.Dispose();
                d.con.Close();
                ddl_state_r_m.Items.Insert(0, "All");
                ddl_state_r_m.Items.Insert(0, "Select");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();

            }
        }
        else
        {
            ddl_state_r_m.Items.Clear();

        }
    }

    protected void btn_show_r_m_Click(object sender, EventArgs e)
    {
        hidtab.Value = "2";
        btn_r_m.Visible = true;
        btn_r_m_aprrove.Visible = true;
        string where = "";
        if (ddl_branch_r_m.SelectedValue != "All")
        {
            where = " and pay_r_and_m_service.unit_code = '" + ddl_branch_r_m.SelectedValue + "'";
        }
        else if (ddl_state_r_m.SelectedValue != "All")
        {
            where = " and pay_r_and_m_service.state_name='" + ddl_state_r_m.SelectedValue + "'";
        }

        //string database_service_check = "";
        //database_service_check = d.getsinglestring("select ID,client_code,state_name,unit_code,month,year from pay_r_and_m_service where comp_code='" + Session["comp_code"].ToString() + "'  and client_code='" + ddl_client_r_m.SelectedValue + "' " + where + " and invoice_slot ='" + ddl_invoice_slot.SelectedValue + "' and month='" + txt_date_r_m.Text.Substring(0, 2) + "'  and year='" + txt_date_r_m.Text.Substring(3) + "' and (approve_flag='2' || approve_flag='1')");
        //if (database_service_check != "")
        //{
           // ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Already Approve You Can Not Make Changes ');", true);
           // return;
        ////}
        
            string check_reject_rec = d.getsinglestring("select ID ,approve_flag from pay_r_and_m_service where comp_code='" + Session["comp_code"].ToString() + "'  and client_code='" + ddl_client_r_m.SelectedValue + "' " + where + " and invoice_slot ='" + ddl_invoice_slot.SelectedValue + "' and month='" + txt_date_r_m.Text.Substring(0, 2) + "'  and year='" + txt_date_r_m.Text.Substring(3) + "' ");
            if (check_reject_rec != "")
            {
                r_m_gv();
                gv_r_m.Visible = true;
                btn_r_m.Visible = true;
            }
            r_m_gv();
        
    }
    protected void lnk_R_M_download_gv_Command(object sender, CommandEventArgs e)
    {
        try
        {
            string clientdir = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "final_invoice\\" + ddl_client.SelectedValue.Replace(" ", "_"));
            string zip_filename = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "final_invoice\\" + txt_date_r_m.Text.Replace("/", "_") + "_" + ddl_client_r_m.SelectedItem.ToString().Replace(" ", "_") + ".zip");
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
            if (File.Exists(zip_filename))
            {
                File.Delete(zip_filename);
            }
            d.con1.Open();
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            string id = grdrow.Cells[0].Text;
            DataTable dt = new DataTable();
            MySqlCommand cmd = cmd = new MySqlCommand("select state_name,unit_code,image_name,image_name2,image_name3 from pay_r_and_m_service where Id='" + id + "'", d.con1);
            MySqlDataAdapter dt_item = new MySqlDataAdapter(cmd);
            dt_item.Fill(dt);
            foreach (DataRow row in dt.Rows)
            {
                string file1 = row.Field<string>("image_name");
                string file2 = row.Field<string>("image_name2");
                string file3 = row.Field<string>("image_name3");
                string new_file = (row.Field<string>("state_name")).ToUpper() + "_" + (row.Field<string>("unit_code")).ToUpper() + Path.GetExtension(file1);
                string new_file2 = (row.Field<string>("state_name")).ToUpper() + "_image2" + (row.Field<string>("unit_code")).ToUpper() + Path.GetExtension(file2);
                string new_file3 = (row.Field<string>("state_name")).ToUpper() + "_image3" + (row.Field<string>("unit_code")).ToUpper() + Path.GetExtension(file3);
                try
                {
                    File.Copy(Server.MapPath("~\\r_m_images\\" + file1), clientdir + "\\" + new_file, true);
                }
                catch
                { }
                try
                {
                    File.Copy(Server.MapPath("~\\r_m_images\\" + file2), clientdir + "\\" + new_file2, true);
                }
                catch
                { }
                try
                {
                    File.Copy(Server.MapPath("~\\r_m_images\\" + file3), clientdir + "\\" + new_file3, true);
                }
                catch
                { }
            }
            ZipFile.CreateFromDirectory(clientdir, zip_filename);
            Response.Clear();
            Response.ContentType = "Application/pdf";
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + ddl_state_r_m.SelectedValue + "_" + txt_date_r_m.Text.Replace("/", "_") + "_" + ddl_client_r_m.SelectedItem.ToString().Replace(" ", "_") + ".zip");
            Response.TransmitFile(zip_filename);
            Response.End();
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


    protected void downloadfile_r_m(string filename, string unit_name)
    {
        var result = filename.Substring(filename.Length - 4);
        if (result.Contains("jpeg"))
        {
            result = ".jpeg";
        }
        try
        {
            string path2 = Server.MapPath("~\\r_m_images\\" + filename);
            string unitName = unit_name + "-Billing_type" + result;
            Response.Clear();
            Response.ContentType = "Application/pdf/jpg/jpeg/png/zip";
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + unitName);
            Response.TransmitFile("~\\r_m_images\\" + filename);
            Response.WriteFile(path2);
            HttpContext.Current.ApplicationInstance.CompleteRequest();
            Response.End();
            Response.Close();
        }
        catch (Exception ex) { }
    }

    protected void r_m_gv()
    {
        gv_r_m.Visible = true;

        try
        {

            System.Data.DataTable dt = new System.Data.DataTable();
            gv_rm_approval.DataSource = null;
            gv_rm_approval.DataBind();
            string where = "";
            if (ddl_branch_r_m.SelectedValue != "All")
            {
                where = " and pay_r_and_m_service.unit_code = '" + ddl_branch_r_m.SelectedValue + "'";
            }
            else if (ddl_state_r_m.SelectedValue != "All")
            {
                where = " and pay_r_and_m_service.state_name='" + ddl_state_r_m.SelectedValue + "'";
            }

            d.con.Open();
            MySqlCommand cmd = null;
            cmd = new MySqlCommand("SELECT pay_r_and_m_service.ID, pay_r_and_m_service.state_name, unit_name, party_name, help_req_number, amount, bank_acc_no, bank_holder_name, ifsc_code, image_name, r_m_status, CASE WHEN GST_applicable_rm = 0 THEN 'Not Applicable' WHEN GST_applicable_rm = 1 THEN 'Applicable' END AS 'GST_applicable_rm', gross_amount, vendor_igst, vendor_cgst, vendor_sgst, vendor_invoice_no, DATE_FORMAT(booked_date, '%d/%m/%Y') AS 'booked_date', DATE_FORMAT(vendor_invoice_date, '%d/%m/%Y') AS 'vendor_invoice_date', reject_reason,branch_pc_code FROM pay_r_and_m_service INNER JOIN pay_unit_master ON pay_r_and_m_service.comp_code = pay_unit_master.comp_code AND pay_r_and_m_service.client_code = pay_unit_master.client_code AND pay_r_and_m_service.unit_code = pay_unit_master.unit_code WHERE pay_r_and_m_service.comp_code='" + Session["comp_code"].ToString() + "'  and pay_r_and_m_service.client_code='" + ddl_client_r_m.SelectedValue + "' " + where + " and invoice_slot ='" + ddl_invoice_slot.SelectedValue + "' and month='" + txt_date_r_m.Text.Substring(0, 2) + "'  and year='" + txt_date_r_m.Text.Substring(3) + "' and (approve_flag='4' ||approve_flag='1') ", d.con);
            MySqlDataAdapter dt_item = new MySqlDataAdapter(cmd);
            dt_item.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                gv_rm_approval.DataSource = dt;
                gv_rm_approval.DataBind();
            }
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
    protected void gv_rm_approval_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        Color color = System.Drawing.ColorTranslator.FromHtml("#90EE90");
        Color color1 = System.Drawing.ColorTranslator.FromHtml("#FF0000");

        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
            if (e.Row.Cells[1].Text.ToUpper().Equals("APPROVE BY FINANCE"))
            {

            }
            if (e.Row.Cells[9].Text.ToUpper().Equals("APPROVE BY ADMIN"))
            {
                e.Row.Cells[12].Text = "";
                e.Row.Cells[2].Text = "";

            }

            if (e.Row.Cells[19].Text.ToUpper().Equals("APPROVE BY ADMIN"))
            {
                e.Row.BackColor = color;
            }

            if (e.Row.Cells[19].Text.ToUpper().Equals("Reject By Admin"))
            {
                e.Row.BackColor = color;
            }
        }
        e.Row.Cells[0].Visible = false;
    }

    protected void client_name_r_m()
    {
        //R&M service
        ddl_client_r_m.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select client_name, client_code from pay_client_master where comp_code='" + Session["comp_code"].ToString() + "'  AND  client_code in(select distinct(client_code) from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE in (" + Session["REPORTING_EMP_SERIES"].ToString() + ")) and R_and_M_service = 1 ORDER BY client_code", d.con);
        d.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_client_r_m.DataSource = dt_item;
                ddl_client_r_m.DataTextField = dt_item.Columns[0].ToString();
                ddl_client_r_m.DataValueField = dt_item.Columns[1].ToString();
                ddl_client_r_m.DataBind();
            }
            dt_item.Dispose();

            d.con.Close();
            ddl_client_r_m.Items.Insert(0, "Select");
            ddl_state_r_m.Items.Insert(0, "Select");
            ddl_branch_r_m.Items.Insert(0, "Select");
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }

    }

    protected void btn_r_m_aprrove_Click(object sender, EventArgs e)
    {
        hidtab.Value = "2";

        try { ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true); }
        catch { }
        int result = 0;
      //  foreach (GridViewRow gvrow_check in gv_rm_approval.Rows)
        //{
          //  var checkbox = gvrow_check.FindControl("chk_client") as System.Web.UI.WebControls.CheckBox;
            //if (checkbox.Checked == true)
            //{

            //}
            //else
            //{
              //  ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Please Select All Record !!');", true);
                //return;
            //}
        //}

        // string where = "";
        //if (ddl_branch_r_m.SelectedValue != "All")
        //{
        //    where = " and pay_r_and_m_service.unit_code = '" + ddl_branch_r_m.SelectedValue + "'";
        //}
        //else if (ddl_state_r_m.SelectedValue != "All")
        //{
        //    where = " and pay_r_and_m_service.state_name='" + ddl_state_r_m.SelectedValue + "'";
        //}  


        foreach (GridViewRow gvrow in gv_rm_approval.Rows)
        {
            var checkbox = gvrow.FindControl("chk_client") as System.Web.UI.WebControls.CheckBox;
            if (checkbox.Checked == true)
            {
                string id = gv_rm_approval.Rows[gvrow.RowIndex].Cells[0].Text;

                string database_service_check = "";
                database_service_check = d.getsinglestring("select ID,client_code,state_name,unit_code,month,year from pay_r_and_m_service where comp_code='" + Session["comp_code"].ToString() + "'  and client_code='" + ddl_client_r_m.SelectedValue + "' and state_name = '" + ddl_state_r_m.SelectedValue + "' and unit_code = '" + ddl_branch_r_m.SelectedValue + "' and  invoice_slot ='" + ddl_invoice_slot.SelectedValue + "' and month='" + txt_date_r_m.Text.Substring(0, 2) + "' and id='" + id + "'  and year='" + txt_date_r_m.Text.Substring(3) + "' and (approve_flag='2' || approve_flag='1')");
                if (database_service_check != "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Already Approve You Can Not Make Changes ');", true);
                    return;
                }
            }
        }
        foreach (GridViewRow gvrow in gv_rm_approval.Rows)
        {
            var checkbox = gvrow.FindControl("chk_client") as System.Web.UI.WebControls.CheckBox;
            if (checkbox.Checked == true)
            {

                string cell_1_Value = gv_rm_approval.Rows[gvrow.RowIndex].Cells[0].Text;
                string cell_2_Value = gv_rm_approval.Rows[gvrow.RowIndex].Cells[5].Text;
                string cell_3_Value = gv_rm_approval.Rows[gvrow.RowIndex].Cells[6].Text;
                string cell_4_Value = gv_rm_approval.Rows[gvrow.RowIndex].Cells[15].Text;
                string cell_5_Value = gv_rm_approval.Rows[gvrow.RowIndex].Cells[17].Text;
                string cell_6_Value = gv_rm_approval.Rows[gvrow.RowIndex].Cells[18].Text;
                string cell_7_Value = gv_rm_approval.Rows[gvrow.RowIndex].Cells[3].Text;
                string cell_8_Value = gv_rm_approval.Rows[gvrow.RowIndex].Cells[4].Text;


                result = d.operation("update pay_r_and_m_service INNER JOIN pay_unit_master ON pay_r_and_m_service.comp_code = pay_unit_master.comp_code AND pay_r_and_m_service.client_code = pay_unit_master.client_code AND pay_r_and_m_service.unit_code = pay_unit_master.unit_code  set approve_flag = '1', r_m_status = 'Approve By Admin',reject_reason='' where pay_r_and_m_service.COMP_CODE='" + Session["COMP_CODE"].ToString() + "' and pay_r_and_m_service.state_name='" + cell_7_Value + "' and pay_r_and_m_service.client_code='" + ddl_client_r_m.SelectedValue + "' and unit_name='" + cell_8_Value + "' and invoice_slot = '" + ddl_invoice_slot.SelectedValue + "'  and month = '" + txt_date_r_m.Text.Substring(0, 2) + "' and year = '" + txt_date_r_m.Text.Substring(3) + "'  and pay_r_and_m_service.ID='" + cell_1_Value + "'  and amount='" + cell_4_Value + "' and bank_acc_no='" + cell_5_Value + "' and ifsc_code='" + cell_6_Value + "' ");
                //result = d.operation("update pay_r_and_m_service set approve_flag = '4', r_m_status = 'Approve By HO',reject_reason='' where COMP_CODE='" + Session["COMP_CODE"].ToString() + "' and state_name='" + ddl_state_service.SelectedValue + "' and client_code='" + ddl_client_service.SelectedValue + "' and unit_code='" + ddl_branch_service.SelectedValue + "' and month = '" + txt_date.Text.Substring(0, 2) + "' and year = '" + txt_date.Text.Substring(3) + "' and invoice_slot = '" + ddl_invoice_slot.SelectedValue + "' and ID='" + cell_1_Value + "'  and amount='" + cell_4_Value + "' and bank_acc_no='" + cell_5_Value + "' and ifsc_code='" + cell_6_Value + "' ");
            }

        }
        if (result > 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' R&M Approved Successfully !!');", true);
            //process_r_m_gv();
            // r_m_gv();



            r_m_gv();
        }




    }

    protected void btn_r_m_reject_Click(object sender, EventArgs e)
    {
        try { ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true); }
        catch { }
        int result = 0;

       // foreach (GridViewRow gvrow_check in gv_rm_approval.Rows)
        //{
          //  var checkbox = gvrow_check.FindControl("chk_client") as System.Web.UI.WebControls.CheckBox;
            //if (checkbox.Checked == true)
            //{

            //}
            //else
            //{
              //  ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Please Select All Record !!');", true);
                //return;
            //}
        //}

        //string where = "";
        //if (ddl_branch_r_m.SelectedValue != "All")
        //{
        //    where = " and pay_r_and_m_service.unit_code = '" + ddl_branch_r_m.SelectedValue + "'";
        //}
        //else if (ddl_state_r_m.SelectedValue != "All")
        //{
        //    where = " and pay_r_and_m_service.state_name='" + ddl_state_r_m.SelectedValue + "'";
        //}

        foreach (GridViewRow gvrow in gv_rm_approval.Rows)
        {
            var checkbox = gvrow.FindControl("chk_client") as System.Web.UI.WebControls.CheckBox;
            if (checkbox.Checked == true)
            {
                string database_service_check = "";
                database_service_check = d.getsinglestring("select ID,client_code,state_name,unit_code,month,year from pay_r_and_m_service where comp_code='" + Session["comp_code"].ToString() + "'  and client_code='" + ddl_client_r_m.SelectedValue + "' and state_name = '" + ddl_state_r_m.SelectedValue + "' and unit_code = '" + ddl_branch_r_m.SelectedValue + "' and invoice_slot ='" + ddl_invoice_slot.SelectedValue + "' and month='" + txt_date_r_m.Text.Substring(0, 2) + "'  and year='" + txt_date_r_m.Text.Substring(3) + "' and approve_flag='3' and reject_reason is not null");
                if (database_service_check != "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Already Approve You Can Not Make Changes ');", true);
                    return;
                }
            }
        }


        foreach (GridViewRow gvrow in gv_rm_approval.Rows)
        {
            var checkbox = gvrow.FindControl("chk_client") as System.Web.UI.WebControls.CheckBox;
            if (checkbox.Checked == true)
            {
                string cell_21_Value = gv_rm_approval.Rows[gvrow.RowIndex].Cells[22].Text;
                TextBox txt_reject = (TextBox)gvrow.FindControl("reject_reason");
                string reject_rea_txt = (txt_reject.Text);

                if (checkbox.Checked == true)
                {
                    string chk_payment = d.getsinglestring("Select unit_code from pay_pro_r_m where COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' and  month ='" + txt_date_r_m.Text.Substring(0, 2) + "' and year = '" + txt_date_r_m.Text.Substring(3) + "'  and unit_code='" + cell_21_Value + "' and invoice_slot ='" + ddl_invoice_slot.SelectedValue + "' and payment_status=1 ");
                    if (chk_payment != "")
                    { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Branch Payment Done You Can Not Reject  !!');", true); return; }

                    if (reject_rea_txt != "")
                    {
                        string cell_1_Value = gv_rm_approval.Rows[gvrow.RowIndex].Cells[0].Text;
                        string cell_2_Value = gv_rm_approval.Rows[gvrow.RowIndex].Cells[5].Text;
                        string cell_3_Value = gv_rm_approval.Rows[gvrow.RowIndex].Cells[6].Text;
                        string cell_4_Value = gv_rm_approval.Rows[gvrow.RowIndex].Cells[15].Text;
                        string cell_5_Value = gv_rm_approval.Rows[gvrow.RowIndex].Cells[17].Text;
                        string cell_6_Value = gv_rm_approval.Rows[gvrow.RowIndex].Cells[18].Text;
                        string cell_7_Value = gv_rm_approval.Rows[gvrow.RowIndex].Cells[3].Text;
                        string cell_8_Value = gv_rm_approval.Rows[gvrow.RowIndex].Cells[4].Text;


                        result = d.operation("update pay_r_and_m_service INNER JOIN pay_unit_master ON pay_r_and_m_service.comp_code = pay_unit_master.comp_code AND pay_r_and_m_service.client_code = pay_unit_master.client_code AND pay_r_and_m_service.unit_code = pay_unit_master.unit_code  set approve_flag = '3', r_m_status = 'Reject By Admin', reject_reason='" + reject_rea_txt + "' where pay_r_and_m_service.COMP_CODE='" + Session["COMP_CODE"].ToString() + "' and pay_r_and_m_service.state_name='" + cell_7_Value + "' and pay_r_and_m_service.client_code='" + ddl_client_r_m.SelectedValue + "' and unit_name='" + cell_8_Value + "' and invoice_slot = '" + ddl_invoice_slot.SelectedValue + "'  and month = '" + txt_date_r_m.Text.Substring(0, 2) + "' and year = '" + txt_date_r_m.Text.Substring(3) + "'  and pay_r_and_m_service.ID='" + cell_1_Value + "'  and amount='" + cell_4_Value + "' and bank_acc_no='" + cell_5_Value + "' and ifsc_code='" + cell_6_Value + "' ");
                        //result = d.operation("update pay_r_and_m_service INNER JOIN pay_unit_master ON pay_r_and_m_service.comp_code = pay_unit_master.comp_code AND pay_r_and_m_service.client_code = pay_unit_master.client_code AND pay_r_and_m_service.unit_code = pay_unit_master.unit_code  set approve_flag = '1', r_m_status = 'Approve By Admin',reject_reason='' where pay_r_and_m_service.COMP_CODE='" + Session["COMP_CODE"].ToString() + "' and pay_r_and_m_service.state_name='" + cell_7_Value + "' and pay_r_and_m_service.client_code='" + ddl_client_r_m.SelectedValue + "' and unit_name='" + cell_8_Value + "' and invoice_slot = '" + ddl_invoice_slot.SelectedValue + "'  and month = '" + txt_date_r_m.Text.Substring(0, 2) + "' and year = '" + txt_date_r_m.Text.Substring(3) + "'  and pay_r_and_m_service.ID='" + cell_1_Value + "'  and amount='" + cell_4_Value + "' and bank_acc_no='" + cell_5_Value + "' and ifsc_code='" + cell_6_Value + "' ");
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Reject Reason');", true);
                        r_m_gv();
                        return;
                    }
                }

            }
            else if (checkbox.Checked == true)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select Atleast One Record');", true);
                r_m_gv();
                return;

            }
        }

        if (result > 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' R&M Record Rejected Successfully !!');", true);
            r_m_gv();
        }
        r_m_gv();

    }
    protected void ddl_state_r_m_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "2";
        ddl_branch_r_m.Items.Clear();
        string state = "";
        if (ddl_state_r_m.SelectedValue != "All")
        {
            state = " state_name = '" + ddl_state_r_m.SelectedValue + "' and ";
        }
        System.Data.DataTable dt_item = new System.Data.DataTable();
        //comment 30/09 branch_closing  MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CONCAT((SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_NAME,'_',UNIT_ADD1) as UNIT_NAME, unit_code,flag from pay_unit_master where state_name = '" + ddl_state.SelectedValue + "' and comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client.SelectedValue + "' AND UNIT_CODE in(select UNIT_CODE from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE in (" + Session["REPORTING_EMP_SERIES"].ToString() + ") AND client_code='" + ddl_client.SelectedValue + "') AND branch_status = 0  ORDER BY 1", d.con);
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CONCAT((SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_NAME,'_',UNIT_ADD1) as UNIT_NAME, unit_code,flag from pay_unit_master where " + state + " comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client_r_m.SelectedValue + "' AND branch_status = 0 AND UNIT_CODE in(select UNIT_CODE from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE in (" + Session["REPORTING_EMP_SERIES"].ToString() + ") AND client_code='" + ddl_client_r_m.SelectedValue + "') AND (branch_close_date is null || branch_close_date = '' ||branch_close_date  >= STR_TO_DATE('01/" + txt_date_r_m.Text + "', '%d/%m/%Y')) and r_m_applicable = 1   ORDER BY 1", d.con);
        d.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_branch_r_m.DataSource = dt_item;
                ddl_branch_r_m.DataTextField = dt_item.Columns[0].ToString();
                ddl_branch_r_m.DataValueField = dt_item.Columns[1].ToString();
                ddl_branch_r_m.DataBind();
                ddl_branch_r_m.Items.Insert(0, "Select");
				ddl_branch_r_m.Items.Insert(1, "All");
            }
            dt_item.Dispose();
            d.con.Close();
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);

        }
    }
    protected void gv_rm_approval_PreRender(object sender, EventArgs e)
    {
        gv_r_m.Visible = true;
        try
        {
            gv_rm_approval.UseAccessibleHeader = false;
            gv_rm_approval.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }
    protected void lbtn_fb_Click(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        LinkButton lnk_btn = (LinkButton)sender;
        string commandArgs = lnk_btn.CommandArgument.ToString();
        string unit_code = commandArgs;
        ViewState["unit_code"] = unit_code;
        if (pnl_feedback_report.Visible == true)
        {
            pnl_feedback_report.Visible = false;
            btn_fb_approve.Visible = false;
            btn_fb_reject.Visible = false;

        }
        else
        {
            pnl_feedback_report.Visible = true;
            btn_fb_approve.Visible = true;
            btn_fb_reject.Visible = true;
            grd_feedback_bind(unit_code);
        }

    }
    protected void grd_feedback_bind(string unit_code)
    {
        //string unit_code = "";
        //foreach (GridViewRow row in gv_approve_attendace.Rows)
        //{
        //    unit_code = row.Cells[10].Text;
        //}
        string feedback_applicable = d.getsinglestring("select feedback_flag from  pay_client_master where comp_code='" + Session["comp_code"].ToString() + "' and client_code='" + ddl_client_attend.SelectedValue + "'");
        if (feedback_applicable == "1")
        {

            try
            {
                System.Data.DataTable dt = new System.Data.DataTable();
                grd_feedback.DataSource = null;
                grd_feedback.DataBind();

                d.con.Open();
                MySqlCommand cmd = null;
                cmd = new MySqlCommand("SELECT unit_code,state_name,unit_name,feedback,good,satisfactory,need_improvement,any_other_remark FROM  feedback_master where comp_code='" + Session["comp_code"].ToString() + "' and client_code='" + ddl_client_attend.SelectedValue + "' and unit_code='" + unit_code + "' and month='" + txttodate.Text.Substring(0, 2) + "' and year='" + txttodate.Text.Substring(3) + "' and flag ='1'", d.con);

                MySqlDataAdapter dt_item = new MySqlDataAdapter(cmd);
                dt_item.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    grd_feedback.DataSource = dt;
                    grd_feedback.DataBind();


                }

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
        else { return; }

    }
    protected void grd_feedback_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        grd_feedback.Columns[6].Visible = false;
        var checkbox = e.Row.FindControl("chk_good") as System.Web.UI.WebControls.CheckBox;
        var checkbox1 = e.Row.FindControl("chk_satisfactory") as System.Web.UI.WebControls.CheckBox;
        var checkbox2 = e.Row.FindControl("chk_need_improvement") as System.Web.UI.WebControls.CheckBox;
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string status = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "good"));
            if (status == "Yes")
            {
                checkbox.Checked = true;
                checkbox1.Enabled = false;
                checkbox2.Enabled = false;
            }
            else
            {
                checkbox.Enabled = false;
            }
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string status1 = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "satisfactory"));
            if (status1 == "Yes")
            {
                checkbox1.Checked = true;
                checkbox.Enabled = false;
                checkbox2.Enabled = false;
            }
            else
            {
                checkbox1.Enabled = false;
            }
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string status2 = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "need_improvement"));
            if (status2 == "Yes")
            {
                checkbox2.Checked = true;
                checkbox.Enabled = false;
                checkbox1.Enabled = false;
            }
            else
            {
                checkbox2.Enabled = false;
            }
        }
    }

    public string atten_feed_flag = "";

    protected void validation_flag()
    {
        atten_feed_flag = d.getsinglestring("select feedback_flag from  pay_client_master where comp_code='" + Session["comp_code"].ToString() + "' and client_code='" + ddl_client_attend.SelectedValue + "'");
    }
    protected void btn_fb_approve_Click(object sender, EventArgs e)
    {     
        string unit_code = ViewState["unit_code"].ToString();
        int result = 0;
        result = d.operation("update feedback_master set flag='4' , status = 'Approve By Admin Manager' where COMP_CODE='" + Session["COMP_CODE"].ToString() + "' and client_code='" + ddl_client_attend.SelectedValue + "' and unit_code='" + unit_code + "' and month = '" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "' and (flag != '2' && flag ='1')");
        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Feedback Approve Successfully !!');", true);
        pnl_feedback_report.Visible = false;
        return;

    }
    protected void btn_fb_reject_Click(object sender, EventArgs e)
    {
        string unit_code = ViewState["unit_code"].ToString();
        int result = 0;
        result = d.operation("update feedback_master set flag='3', status = 'Reject By Admin Manager' where COMP_CODE='" + Session["COMP_CODE"].ToString() + "' and client_code='" + ddl_client_attend.SelectedValue + "' and unit_code='" + unit_code + "' and month = '" + txttodate.Text.Substring(0, 2) + "' and year = '" + txttodate.Text.Substring(3) + "' and (flag != '2' && flag ='1')");
        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Feedback Rejected Successfully !!');", true);
        pnl_feedback_report.Visible = false;
        return;

    }
}