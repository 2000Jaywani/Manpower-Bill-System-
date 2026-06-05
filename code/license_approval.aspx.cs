using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Data;
using System.IO;
using System.Drawing;

public partial class license_approval : System.Web.UI.Page
{
    DAL d = new DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["comp_code"] == null || Session["comp_code"].ToString() == "")
        {
            Response.Redirect("Home.aspx");
        }
        if (!IsPostBack)
        {
            gv_license_panel.Visible = false;
            search_key.Visible = false;
            btn_integration_report.Visible = false;
            Div1.Visible = false;

        }
    }
    protected void fill_gv_license_load()
    {

        try
        {
            hidtab.Value = "0";
            string where = "";
            gv_license.DataSource = null;
            gv_license.DataBind();

            if (ddl_type.SelectedValue == "ALL")
            {
                where = "AND send_email_flag IN (3 , 15, 16)";
            }
            else if (ddl_type.SelectedValue == "Approved")
            {
                where = "AND send_email_flag IN (15)";
            }
            else if (ddl_type.SelectedValue == "Pending")
            {
                where = "AND send_email_flag IN (3)";
            }
            else if (ddl_type.SelectedValue == "Rejected")
            {
                where = "AND send_email_flag IN (16)";
            }

            DataSet ds = new DataSet();

            ds = d.select_data("SELECT  pay_rm_emp_details.id as 'emp_code',emp_code as 'employee_code',user_name as 'zm_name', cluster_name, rm_name, CONCAT(COALESCE(pay_rm_emp_details.`emp_name`,''),' ',COALESCE(`middle_name`,''),' ',COALESCE(`last_name`,'')) as 'emp_name',designation, pan_number,(case when send_email_flag = 15 then 'Approved By Licensing Team' when send_email_flag = 16 then 'Rejected By Licensing Team' else 'IHMS APPROVED' end) as 'status', EMP_ADHAR_PAN AS 'pan_card', admin_upload,rejected_reason as 'license_reject_reason',email_id,licensing_approve_date, CASE WHEN send_email_flag = '0' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '1' THEN 'In Bucket of Employee' WHEN send_email_flag = '2' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '3' THEN 'In Bucket of Licesing Team' WHEN send_email_flag = '4' THEN 'In Bucket of Employee' WHEN send_email_flag = '5' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '6' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '7' THEN 'In Bucket of ZM' WHEN send_email_flag = '8' THEN 'In Bucket of BM' WHEN send_email_flag = '9' THEN 'In Bucket of Employee' WHEN send_email_flag = '10' THEN 'In Bucket of Employee' WHEN send_email_flag = '11' THEN 'Employee Joined' WHEN send_email_flag = '12' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '13' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '14' THEN 'In Bucket of Employee' WHEN send_email_flag = '15' THEN 'In Bucket of ZM' WHEN send_email_flag = '16' THEN 'In Bucket of IHMS Admin' END AS 'In_Bucket'  FROM pay_rm_emp_details INNER JOIN pay_cluster_details ON pay_cluster_details.comp_code = pay_rm_emp_details.comp_code AND pay_cluster_details.client_code = pay_rm_emp_details.client_code AND pay_cluster_details.cluster_code = pay_rm_emp_details.cluster_code INNER JOIN pay_user_master ON pay_user_master.comp_code = pay_rm_emp_details.comp_code AND pay_user_master.client_code = pay_rm_emp_details.client_code AND pay_user_master.client_zone = pay_cluster_details.zone_name and login_id like 'ICZ%' where pay_rm_emp_details.comp_code = '" + Session["comp_code"].ToString() + "' " + where + " order by send_email_flag ");

            if (ds.Tables[0].Rows.Count > 0)
            {
                gv_license.DataSource = ds.Tables[0];
                gv_license.DataBind();
                gv_license.Visible = true;
                gv_license_panel.Visible = true;
                search_key.Visible = true;
            }
            else
            {
                gv_license.Visible = false;
                gv_license_panel.Visible = false;
                search_key.Visible = false;
            }
            ds.Dispose();

        }
        catch (Exception ex)
        { throw ex; }
    }
    protected void gv_license_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        Color color = System.Drawing.ColorTranslator.FromHtml("#90EE90");
        Color color1 = System.Drawing.ColorTranslator.FromHtml("#FF4C4C");
        Color color2 = System.Drawing.ColorTranslator.FromHtml("#FACC2E");


        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            for (int i = 0; i < e.Row.Cells.Count; i++)
            {
                if (e.Row.Cells[i].Text == "&nbsp;")
                {
                    e.Row.Cells[i].Text = "";
                }
                if (e.Row.Cells[8].Text.Equals("Approved By Licensing Team"))
                {
                    e.Row.BackColor = color;
                }
                if (e.Row.Cells[8].Text.Equals("Rejected By Licensing Team"))
                {
                    e.Row.BackColor = color1;
                }

            }
        }

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataRowView dr = (DataRowView)e.Row.DataItem;
            string imageUrl = "";
            LinkButton lb4 = e.Row.FindControl("link_dwn") as LinkButton;
            lb4.Visible = false;
            if (dr["pan_card"].ToString() != "")
            {
                imageUrl = "~/EMP_Images/" + dr["pan_card"];
                (e.Row.FindControl("pan_card") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;

                var result = dr["pan_card"].ToString().Substring(dr["pan_card"].ToString().Length - 4);
                if (result.ToUpper() == ".PDF")
                {
                    lb4.Visible = true;
                    imageUrl = "~/Images/pdf_format.jpg";
                    (e.Row.FindControl("pan_card") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                }

            }
            else
            {
                imageUrl = "~/Images/placeholder.png";
                (e.Row.FindControl("pan_card") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
            }
            LinkButton lb2 = e.Row.FindControl("link_admin_dwn") as LinkButton;
            lb2.Visible = false;
            if (dr["admin_upload"].ToString() != "")
            {
                imageUrl = "~/EMP_Images/" + dr["admin_upload"];
                (e.Row.FindControl("admin_upload") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;

                var result = dr["admin_upload"].ToString().Substring(dr["admin_upload"].ToString().Length - 4);
                if (result.ToUpper() == ".PDF")
                {
                    lb2.Visible = true;
                    imageUrl = "~/Images/pdf_format.jpg";
                    (e.Row.FindControl("admin_upload") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                }

            }
            else
            {
                imageUrl = "~/Images/placeholder.png";
                (e.Row.FindControl("admin_upload") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
            }
        }
        e.Row.Cells[15].Visible = false;
    }
    protected void link_dwn_Command(object sender, CommandEventArgs e)
    {
        string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ',' });
        string image_id = commandArgs[0];

        downloadfile(image_id);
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
    protected void btn_bk_aprrove_Click(object sender, EventArgs e)
    {
        int result = 0;
        int emp_code = 0;

        foreach (GridViewRow gvrow in gv_license.Rows)
        {
            emp_code = 0;
            emp_code = (Int32)gv_license.DataKeys[gvrow.RowIndex].Values[0];
            string empMailId = gv_license.DataKeys[gvrow.RowIndex].Values[1].ToString();
            string empName = gv_license.DataKeys[gvrow.RowIndex].Values[2].ToString();
            string designation = gv_license.DataKeys[gvrow.RowIndex].Values[3].ToString();
            var checkbox = gvrow.FindControl("chk_emp") as System.Web.UI.WebControls.CheckBox;
            if (checkbox.Checked == true)
            {
                string check_file = d.getsinglestring("select admin_upload from pay_rm_emp_details where comp_code='" + Session["comp_code"].ToString() + "' and id='" + emp_code + "'");
                if (check_file != "")
                {
                    try
                    {
                        if (!emp_code.Equals(0))
                        {
                            RM_Email_Format rm_email = new RM_Email_Format();
                            //added for HA Offer Letter
                            if (designation.Equals("HA"))
                            {
                                string err_msge = rm_email.send_offer_letter(emp_code.ToString(), empName, empMailId, designation, "", Session["comp_code"].ToString(), Session["client_code"].ToString(), HttpContext.Current.Server.MapPath("~/."), HttpContext.Current.Server.MapPath("~/Offerletter_new_" + designation + ".rpt"));
                                if (err_msge == "M0001")
                                {
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Sending Mail Id.');", true);
                                    return;
                                }
                                else
                                {
                                    result = d.operation("update pay_rm_emp_details set send_email_flag ='4', last_updated = now(),licensing_approve_date=NOW(),Approved_by_Licensing_Team_datetime=NOW() where id=" + emp_code);
                                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Offer Letter Sent Successfully');", true);
                                }
                            }
                            else
                            {
                                result = d.operation("update pay_rm_emp_details set send_email_flag = 15,licensing_approve_date=NOW(),Approved_by_Licensing_Team_datetime=NOW(),last_updated = now() where comp_code='" + Session["Comp_code"].ToString() + "'  AND id='" + emp_code + "'");
                            }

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
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('File Not Uploaded From Admin');", true);
                    return;
                }
            }

        }
        if (result > 0)
        {

            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Record Approved Successfully !!');", true);
            fill_gv_license_load();
        }

    }
    protected void btn_bk_reject_Click(object sender, EventArgs e)
    {
        int result = 0;
        int emp_code = 0;

        foreach (GridViewRow gvrow in gv_license.Rows)
        {
            emp_code = 0;
            emp_code = (Int32)gv_license.DataKeys[gvrow.RowIndex].Value;
            var checkbox = gvrow.FindControl("chk_emp") as System.Web.UI.WebControls.CheckBox;
            if (checkbox.Checked == true)
            {

                try
                {
                    TextBox txt_reject = (TextBox)gvrow.FindControl("reject_reason");
                    string reject_rea_txt = (txt_reject.Text);
                    if (reject_rea_txt != "")
                    {
                        if (!emp_code.Equals(0))
                        {
                            result = d.operation("update pay_rm_emp_details set send_email_flag = 16,rejected_reason ='" + reject_rea_txt + "',Rejected_by_Licensing_Team_datetime=now() where comp_code='" + Session["Comp_code"].ToString() + "'  AND id='" + emp_code + "'");

                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Reject Reason');", true);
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

            fill_gv_license_load();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Record Reject Successfully !!');", true);
        }


    }
    protected void link_admin_dwn_Command(object sender, CommandEventArgs e)
    {
        string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ',' });
        string image_id = commandArgs[0];

        downloadfile(image_id);
    }

    protected void ddl_type_SelectedIndexChanged(object sender, EventArgs e)
    {
        fill_gv_license_load();
    }
    protected void gv_license_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_license.UseAccessibleHeader = false;
            gv_license.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }
    protected void btn_download_excel_Click(object sender, EventArgs e)
    {
        try
        {
            string sql = "";
            string where = "";
            if (ddl_type.SelectedValue == "ALL")
            {
                where = "AND send_email_flag IN (3 , 15, 16)";
            }
            else if (ddl_type.SelectedValue == "Approved")
            {
                where = "AND send_email_flag IN (15)";
            }
            else if (ddl_type.SelectedValue == "Pending")
            {
                where = "AND send_email_flag IN (3)";
            }
            else if (ddl_type.SelectedValue == "Rejected")
            {
                where = "AND send_email_flag IN (16)";
            }
            sql = "SELECT pay_rm_emp_details.id AS 'emp_code',CONCAT(COALESCE(pay_rm_emp_details.`emp_name`, ''),' ', COALESCE(`middle_name`, ''), ' ', COALESCE(`last_name`, '')) AS 'emp_name',designation,pan_number FROM pay_rm_emp_details WHERE pay_rm_emp_details.comp_code = '" + Session["comp_code"].ToString() + "' " + where + " ORDER BY send_email_flag";

            MySqlDataAdapter adp1 = new MySqlDataAdapter(sql, d.con);
            DataSet ds = new DataSet();
            adp1.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {
                Response.Clear();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", "attachment;filename=License_cases_" + ".xls");
                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                Repeater Repeater1 = new Repeater();
                Repeater1.DataSource = ds;
                Repeater1.HeaderTemplate = new MyTemplate1(ListItemType.Header, ds);
                Repeater1.ItemTemplate = new MyTemplate1(ListItemType.Item, ds);
                Repeater1.FooterTemplate = new MyTemplate1(ListItemType.Footer, null);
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
    public class MyTemplate1 : ITemplate
    {

        ListItemType type;
        LiteralControl lc;
        DataSet ds;
        //string status;
        //string manual_invoice_type;
        int i = 0;
        static int ctr;
        public MyTemplate1(ListItemType type, DataSet ds)
        {
            this.type = type;
            this.ds = ds;
            //this.status = status;
            ctr = 0;
        }
        public void InstantiateIn(Control container)
        {

            switch (type)
            {
                case ListItemType.Header:
                    lc = new LiteralControl("<table border=1><table border=1><th bgcolor=yellow colspan=4 align=center> License Cases </th><tr><th>SR. NO.</th><th>Employee Name</th><th>Employee Designation</th><th>Pan Number</th></tr>");
                    break;
                case ListItemType.Item:
                    lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["designation"] + "</td><td>" + ds.Tables[0].Rows[ctr]["pan_number"] + "</td></tr>");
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
    protected void lnkView_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
        Session["Emp_code"] = grdrow.Cells[15].Text;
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
    }
    protected void fill_gv_integration()
    {

        try
        {
            string where = "";
            GridView_integration_report.DataSource = null;
            GridView_integration_report.DataBind();
            btn_integration_report.Visible = false;
            Div1.Visible = false;

            DataSet ds = new DataSet();
            if (ddl_type_dl.SelectedValue == "1")
            {
                btn_integration_report.Visible = true;
                Div1.Visible = true;
                where = " and designation !='HA'";
            }
            else if (ddl_type_dl.SelectedValue == "2")
            {
                btn_integration_report.Visible = true;
                Div1.Visible = true;
                where = "and designation ='HA'";
            }
            ds = d.select_data("SELECT pay_employee_master.emp_code,pay_employee_master.emp_name,designation,pay_rm_emp_details.PAN_NUMBER,state_name,CASE WHEN integration_report_flag = 1 THEN 'Report_generated' END AS 'status' FROM pay_rm_emp_details left JOIN pay_employee_master ON pay_rm_emp_details.comp_code = pay_employee_master.comp_code AND pay_rm_emp_details.emp_code = pay_employee_master.emp_code where pay_rm_emp_details.comp_code = '" + Session["comp_code"].ToString() + "' " + where + "");
            if (ds.Tables[0].Rows.Count > 0)
            {
                GridView_integration_report.DataSource = ds.Tables[0];
                GridView_integration_report.DataBind();
                
            }
            else
            {
                GridView_integration_report.DataSource = null;
                GridView_integration_report.DataBind();
                btn_integration_report.Visible = false;
                Div1.Visible = false;
            }
            ds.Dispose();

        }
        catch (Exception ex)
        { throw ex; }
    }
    protected void btn_integration_report_Click(object sender, EventArgs e)
    {
        try
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
            string sql = "";
            string where = "";
            string inlist = "";
            string emp_code = "";
            string designation_type = "" + ddl_type_dl.SelectedValue + "";
            if (designation_type != "" && designation_type != "Select")
            {
                foreach (GridViewRow gvrow in GridView_integration_report.Rows)
                {
                    var checkbox = gvrow.FindControl("chk_emp_report") as System.Web.UI.WebControls.CheckBox;
                    if (checkbox.Checked == true)
                    {
                        emp_code = (string)GridView_integration_report.DataKeys[gvrow.RowIndex].Value;
                        inlist = inlist + "'" + emp_code + "',";
                    }

                }
                if (inlist == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select Atleast One Record.');", true);
                    return;
                }
                if (inlist.Length > 0)
                {
                    inlist = inlist.Substring(0, inlist.Length - 1);
                }
                else { inlist = "''"; }
                if (designation_type == "1")
                {
                    sql = "SELECT  pay_employee_master.emp_code, pay_employee_master.emp_name as 'emp_name1','' as 'Parent IMD Code','Default - ML' as 'New Business Channel',pay_rm_emp_details.PAN_NUMBER,pay_rm_emp_details.designation,zonal_code,'' as 'License Number','' as 'License  type',appo_letter_sent_datetime, DATE_FORMAT(DATE_ADD(Employee_Joined_datetime,INTERVAL 1 YEAR),'%d-%m-%Y') as 'License_Expire_Date',pay_rm_details.b_rm_code as 'rm_code',appo_letter_sent_datetime,'Default - N' as 'Special Rate Indicator','Default-O' as 'Special Rate ','Default - N' as 'Sub Intermediary','Default - A' as 'Intermediary Status ','Default - A' as 'Agent Float Assess','Default - A' as 'Appicble For Reward','Default - P' as 'Partner Type',present_address,present_address,city,pay_rm_emp_details.state_name,'' as 'Landmark','' as 'Area', Pin_code,'' as 'Telephone','' as 'Telephone1',Mob_no1,Email_id,'' as 'Before Tital',pay_rm_emp_details.emp_name,pay_rm_emp_details.gender,date_of_birth,'' as 'Instituation Name ','' as 'Address e','Default - 37' as 'Sub channel',appo_letter_sent_datetime,title,middle_name,last_name,Client_branch_code FROM pay_rm_emp_details INNER JOIN pay_employee_master ON pay_rm_emp_details.comp_code = pay_employee_master.comp_code AND pay_rm_emp_details.emp_code = pay_employee_master.emp_code INNER JOIN pay_rm_details ON pay_rm_emp_details.comp_code = pay_rm_details.comp_code AND pay_rm_emp_details.rm_code = pay_rm_details.emp_code  INNER JOIN pay_unit_master ON pay_rm_emp_details.comp_code = pay_unit_master.comp_code AND pay_rm_emp_details.unit_code = pay_unit_master.unit_code where pay_rm_emp_details.comp_code = '" + Session["comp_code"].ToString() + "' and pay_rm_emp_details.designation !='HA' and pay_employee_master.emp_code in (" + inlist + ")";
                }
                else if (designation_type == "2")
                {
                    sql = "SELECT pay_employee_master.emp_code,pay_employee_master.emp_name as 'emp_name1',so_jso_code,appo_letter_sent_datetime,zonal_code,pay_rm_details.b_rm_code as 'rm_code',pay_rm_emp_details.PAN_NUMBER,email_id,mob_no1,appo_letter_sent_datetime, DATE_FORMAT(DATE_ADD(Employee_Joined_datetime,INTERVAL 1 YEAR),'%d-%m-%Y') as 'License_Expire_Date',Client_branch_code FROM pay_rm_emp_details INNER JOIN pay_employee_master ON pay_rm_emp_details.comp_code = pay_employee_master.comp_code AND pay_rm_emp_details.emp_code = pay_employee_master.emp_code INNER JOIN pay_rm_details ON pay_rm_emp_details.comp_code = pay_rm_details.comp_code AND pay_rm_emp_details.rm_code = pay_rm_details.emp_code  INNER JOIN pay_unit_master ON pay_rm_emp_details.comp_code = pay_unit_master.comp_code AND pay_rm_emp_details.unit_code = pay_unit_master.unit_code where pay_rm_emp_details.comp_code = '" + Session["comp_code"].ToString() + "' and pay_rm_emp_details.designation='HA' and pay_employee_master.emp_code in (" + inlist + ")";
                }
                if (inlist != "")
                {
                    d.operation("update pay_rm_emp_details set integration_report_flag=1 where emp_code in (" + inlist + ")");
                    fill_gv_integration();
                }
                MySqlDataAdapter adp1 = new MySqlDataAdapter(sql, d.con);
                DataSet ds = new DataSet();
                adp1.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    Response.Clear();
                    Response.Buffer = true;
                    if (designation_type == "1")
                    {
                        Response.AddHeader("content-disposition", "attachment;filename=Integration_Report_For_SO/JSO" + ".xls");
                    }
                    else if (designation_type == "2")
                    {
                        Response.AddHeader("content-disposition", "attachment;filename=Integration_Report_for_HA" + ".xls");
                    }
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.ms-excel";
                    Repeater Repeater1 = new Repeater();
                    Repeater1.DataSource = ds;
                    Repeater1.HeaderTemplate = new MyTemplate2(ListItemType.Header, ds, designation_type);
                    Repeater1.ItemTemplate = new MyTemplate2(ListItemType.Item, ds, designation_type);
                    Repeater1.FooterTemplate = new MyTemplate2(ListItemType.Footer, null, designation_type);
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
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select Designation Type.');", true);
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
            fill_gv_integration();
        }
    }
    public class MyTemplate2 : ITemplate
    {

        ListItemType type;
        LiteralControl lc;
        DataSet ds;
        //string status;
        //string manual_invoice_type;
        int i = 0;
        static int ctr;
        string designation_type;
        public MyTemplate2(ListItemType type, DataSet ds, string designation_type)
        {
            this.type = type;
            this.ds = ds;
            this.designation_type = designation_type;
            ctr = 0;
        }
        public void InstantiateIn(Control container)
        {

            switch (type)
            {
                case ListItemType.Header:
                    if (designation_type == "1")
                    {
                        lc = new LiteralControl("<table border=1><table border=1><th bgcolor=yellow colspan=42 align=center> Integration Report for SO/JSO</th><tr><th bgcolor=lightgreen>SR. NO.</th><th bgcolor=lightgreen>Intermediary Id</th><th bgcolor=lightgreen>Intermediary name </th><th bgcolor=lightgreen>Parent IMD Code</th><th bgcolor=lightgreen>New Business Channel</th><th bgcolor=lightgreen>PAN No</th><th bgcolor=lightgreen>Intermediary Type</th><th bgcolor=lightgreen>Region Code</th><th bgcolor=lightgreen>License Number</th><th bgcolor=lightgreen>License  type</th><th bgcolor=lightgreen>License Issue Date</th><th bgcolor=lightgreen>License Expire Date </th><th bgcolor=lightgreen>Employee Code</th><th bgcolor=lightgreen>Responsible From</th><th bgcolor=lightgreen>Special Rate Indicator</th><th bgcolor=lightgreen>Special Rate </th><th bgcolor=lightgreen>Sub Intermediary</th><th bgcolor=lightgreen>Intermediary Status </th><th bgcolor=lightgreen>Agent Float Assess</th><th bgcolor=lightgreen>Applicable For Reward</th><th bgcolor=lightgreen>Partner Type</th><th bgcolor=lightgreen>Address Line 1</th><th bgcolor=lightgreen>Address Line 2</th><th bgcolor=lightgreen>City</th><th bgcolor=lightgreen>State</th><th bgcolor=lightgreen>Landmark</th><th bgcolor=lightgreen>Area</th><th bgcolor=lightgreen>Pincode</th><th bgcolor=lightgreen>Telephone</th><th bgcolor=lightgreen>Telephone 1</th><th bgcolor=lightgreen>Mobile</th><th bgcolor=lightgreen>Email </th><th bgcolor=lightgreen>Before Title</th><th bgcolor=lightgreen>First Name</th><th bgcolor=lightgreen>Middle Name</th><th bgcolor=lightgreen>Surname</th><th bgcolor=lightgreen>Sex</th><th bgcolor=lightgreen>Date Of Birth</th><th bgcolor=lightgreen>Instituation Name </th><th bgcolor=lightgreen>Address e</th><th bgcolor=lightgreen>Sub channel</th><th bgcolor=lightgreen>Sub Channel EFF Date</th></tr>");
                    }
                    else if (designation_type == "2")
                    {
                        lc = new LiteralControl("<table border=1><table border=1><th bgcolor=yellow colspan=22 align=center> Integration Report For HA </th><tr><th bgcolor=lightgreen>SR. NO.</th><th bgcolor=lightgreen>Sub Imd id</th><th bgcolor=lightgreen>Sub imd Name</th><th bgcolor=lightgreen>Imd Code</th><th bgcolor=lightgreen>valid Form(DD-MM-YYYY)</th><th bgcolor=lightgreen>valid To (DD-MM-YYYY)</th><th bgcolor=lightgreen>Region Code</th><th bgcolor=lightgreen>Employee Code</th><th bgcolor=lightgreen>Responsible From(dd-mm-yyyy)</th><th bgcolor=lightgreen>Sub IMD Status</th><th bgcolor=lightgreen>PAN Number</th><th bgcolor=lightgreen>Email ID </th><th bgcolor=lightgreen>Channel Code</th><th bgcolor=lightgreen>Mobile Nu</th><th bgcolor=lightgreen>SP Code</th><th bgcolor=lightgreen>SP Name</th><th bgcolor=lightgreen>Partner Type</th><th bgcolor=lightgreen>Sub IMD Type</th><th bgcolor=lightgreen>Sub channel</th><th bgcolor=lightgreen>Sub Channel EFF Date</th><th bgcolor=lightgreen>Nature Of Agreement</th><th bgcolor=lightgreen>NOA</th></tr>");
                    }
                    break;
                case ListItemType.Item:
                    if (designation_type == "1")
                    {
                        lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_name1"] + "</td><td></td><td>ML</td><td>" + ds.Tables[0].Rows[ctr]["pan_number"] + "</td><td>" + ds.Tables[0].Rows[ctr]["designation"] + "</td><td>" + ds.Tables[0].Rows[ctr]["Client_branch_code"] + "</td><td></td><td></td><td>'" + ds.Tables[0].Rows[ctr]["appo_letter_sent_datetime"] + "</td><td>'" + ds.Tables[0].Rows[ctr]["License_Expire_Date"] + "</td><td>" + ds.Tables[0].Rows[ctr]["rm_code"] + "</td><td></td><td>N</td><td>O</td><td>N</td><td>A</td><td>A</td><td>N</td><td>P</td><td>" + ds.Tables[0].Rows[ctr]["present_address"] + "</td><td>" + ds.Tables[0].Rows[ctr]["present_address"] + "</td><td>" + ds.Tables[0].Rows[ctr]["city"] + "</td><td>" + ds.Tables[0].Rows[ctr]["state_name"] + "</td><td></td><td></td><td>" + ds.Tables[0].Rows[ctr]["Pin_code"] + "</td><td>'0" + ds.Tables[0].Rows[ctr]["Mob_no1"] + "</td><td>'0" + ds.Tables[0].Rows[ctr]["Mob_no1"] + "</td><td>" + ds.Tables[0].Rows[ctr]["Mob_no1"] + "</td><td>" + ds.Tables[0].Rows[ctr]["Email_id"] + "</td><td>" + ds.Tables[0].Rows[ctr]["title"] + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["middle_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["last_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["gender"] + "</td><td>'" + ds.Tables[0].Rows[ctr]["date_of_birth"] + "</td><td></td><td>" + ds.Tables[0].Rows[ctr]["present_address"] + "</td><td>37</td><td>" + ds.Tables[0].Rows[ctr]["appo_letter_sent_datetime"] + "</td></tr>");
                    }
                    else if (designation_type == "2")
                    {
                        lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_name1"] + "</td><td>" + ds.Tables[0].Rows[ctr]["so_jso_code"] + "</td><td>'" + ds.Tables[0].Rows[ctr]["appo_letter_sent_datetime"] + "</td><td>'" + ds.Tables[0].Rows[ctr]["License_Expire_Date"] + "</td><td>" + ds.Tables[0].Rows[ctr]["Client_branch_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["rm_code"] + "</td><td><td>A</td><td>" + ds.Tables[0].Rows[ctr]["pan_number"] + "</td><td>" + ds.Tables[0].Rows[ctr]["email_id"] + "</td><td>ML</td><td>" + ds.Tables[0].Rows[ctr]["mob_no1"] + "</td><td></td><td></td><td>P</td><td>S</td><td>37</td><td></td><td></td><td></td></tr>");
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
    protected void GridView_integration_report_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        Color color = System.Drawing.ColorTranslator.FromHtml("#90EE90");
      
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            for (int i = 0; i < e.Row.Cells.Count; i++)
            {
                if (e.Row.Cells[i].Text == "&nbsp;")
                {
                    e.Row.Cells[i].Text = "";
                }
                if (e.Row.Cells[6].Text.Equals("Report_generated"))
                {
                    ((CheckBox)e.Row.Cells[0].FindControl("chk_emp_report")).Visible = false;
                    //chk_emp_report.Visible = false;
                    e.Row.BackColor = color;
                }
               
            }
        }
    }
    protected void ddl_type_dl_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        fill_gv_integration();
    }
}