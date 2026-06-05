using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Deployement_Count : System.Web.UI.Page
{
    string emp_count = "";
    DAL d = new DAL();
    DAL d_head = new DAL();
    DAL d_client = new DAL();
    DAL d_unit = new DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Gv_pending.Visible = true;
            d.con1.Open();
            // employee_list();
            client_list();
            employee_deployment_count();

        }
    }


    public void client_list()
    {
    //    d.con1.Open();
        try
        {
            DataTable dt_item = new DataTable();
            MySqlDataAdapter grd = new MySqlDataAdapter("select client_code,client_name from pay_client_master where  COMP_CODE ='" + Session["COMP_CODE"].ToString() + "' ", d.con1);
            grd.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_client.DataSource = dt_item;
                ddl_client.DataTextField = dt_item.Columns[1].ToString();
                ddl_client.DataValueField = dt_item.Columns[0].ToString();
                ddl_client.DataBind();
            }
            dt_item.Dispose();
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            ddl_client.Items.Insert(0, new ListItem("Select"));
            d.con1.Close();
        }
        employee_deployment_count();
    }
    protected void ddl_client_SelectedIndexChanged(object sender, EventArgs e)
    {

        ddl_state.Items.Clear();
        ddl_unit.Items.Clear();
        MySqlDataAdapter cmd_item = null;
        System.Data.DataTable dt_item = new System.Data.DataTable();
        if (ddl_client.SelectedValue != "ALL")
        {
            cmd_item = new MySqlDataAdapter("SELECT DISTINCT (`STATE_NAME`) FROM `pay_client_state_role_grade` WHERE `comp_code` = '" + Session["COMP_CODE"].ToString() + "' AND `client_code` = '" + ddl_client.SelectedValue + "' AND `pay_client_state_role_grade`.`emp_code` IN (" + Session["REPORTING_EMP_SERIES"].ToString() + ") order by 1", d.con);
        }
        else
        {
            cmd_item = new MySqlDataAdapter("SELECT DISTINCT (`STATE_NAME`) FROM `pay_client_state_role_grade` WHERE `comp_code` = '" + Session["COMP_CODE"].ToString() + "'  AND `pay_client_state_role_grade`.`emp_code` IN (" + Session["REPORTING_EMP_SERIES"].ToString() + ") order by 1", d.con);
        }
        d.con.Open();
        try
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_state.DataSource = dt_item;
                ddl_state.DataTextField = dt_item.Columns[0].ToString();
                ddl_state.DataValueField = dt_item.Columns[0].ToString();
                ddl_state.DataBind();
            }
            dt_item.Dispose();
            d.con.Close();
            ddl_state.Items.Insert(0, "Select");
            ddl_state.Items.Insert(1, "ALL");

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
        employee_deployment_count();
    }

    protected void ddl_state_SelectedIndexChanged(object sender, EventArgs e)
    {
        string client_code = "";
        if (ddl_state.SelectedValue == "ALL")
        {
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "'  and branch_status = 0   ORDER BY UNIT_CODE", d.con);//and UNIT_CODE in(select UNIT_CODE from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE='" + Session["LOGIN_ID"].ToString() + "' AND client_code='" + ddl_client.SelectedValue + "' AND state_name='" +ddl_billing_state.SelectedValue + "') 
            //MySqlDataAdapter cmd_item = new MySqlDataAdapter("select CONCAT((SELECT DISTINCT (`STATE_CODE`) FROM `pay_state_master` WHERE `STATE_NAME` = `pay_unit_master`.`STATE_NAME`), '_', `UNIT_CITY`, '_', `UNIT_ADD1`, '_', `UNIT_NAME`) AS 'UNIT_NAME', `unit_code` FROM `pay_state_master` WHERE `STATE_NAME` = `pay_unit_master`.`STATE_NAME`), '_', `UNIT_CITY`, '_', `UNIT_ADD1`, '_', `UNIT_NAME`) AS 'UNIT_NAME' , `unit_code` from pay_unit_master where comp_code='" + Session["comp_code"] + "'  and branch_status = 0 ORDER BY UNIT_NAME", d.con);
            d.con.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_unit.DataSource = dt_item;
                    ddl_unit.DataTextField = dt_item.Columns[0].ToString();
                    ddl_unit.DataValueField = dt_item.Columns[1].ToString();
                    ddl_unit.DataBind();
                }
                dt_item.Dispose();
                d.con.Close();
                //ddl_branch_increment.Items.Insert(0, "Select");
                ddl_unit.Items.Insert(0, "ALL");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();
            }

            employee_deployment_count();

        }
        else
        {
            MySqlDataAdapter cmd_item = null;
            ddl_unit.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            if (ddl_client.SelectedValue != "ALL")
            {
                client_code = "" + ddl_client.SelectedValue + "";
                cmd_item = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and UNIT_CODE in(select UNIT_CODE from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE IN (" + Session["REPORTING_EMP_SERIES"].ToString() + ") ) AND state_name='" + ddl_state.SelectedValue + "' and  branch_status = 0  and client_code='" + client_code + "' ORDER BY UNIT_NAME", d.con);
            }
            else
            {
                cmd_item = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and UNIT_CODE in(select UNIT_CODE from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE IN (" + Session["REPORTING_EMP_SERIES"].ToString() + ") ) AND state_name='" + ddl_state.SelectedValue + "' and  branch_status = 0   ORDER BY UNIT_NAME", d.con);
            }
            d.con.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_unit.DataSource = dt_item;
                    ddl_unit.DataTextField = dt_item.Columns[0].ToString();
                    ddl_unit.DataValueField = dt_item.Columns[1].ToString();
                    ddl_unit.DataBind();
                }
                dt_item.Dispose();
                d.con.Close();
                //ddl_branch_increment.Items.Insert(0, "Select");
                ddl_unit.Items.Insert(0, "ALL");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();
            }

            employee_deployment_count();

        }
    }

    protected void btn_show_click(object sender, EventArgs e)
    {
        Gv_pending.DataSource = null;
        Gv_pending.DataBind();
        // MySqlDataAdapter dr = new MySqlDataAdapter("select leave_id ,pay_client_master.client_name as 'Client Name',pay_unit_master.unit_name as 'Unit Name',emp_name as 'Employee Name',GRADE_DESC as 'Grade Name',date_format(from_date,'%d/%m/%Y') as 'From Date',date_format(to_date,'%d/%m/%Y') as 'To Date',no_of_days as 'No of days Leave',leave_reason as 'Leave Reason',date_format(leave_apply_date,'%d/%m/%Y') as 'Leave apply date' from pay_leave_transaction inner join pay_unit_master on pay_leave_transaction.unit_code=pay_unit_master.unit_code and  pay_leave_transaction.comp_code=pay_unit_master.comp_code inner join pay_client_master  on pay_leave_transaction.client_code=pay_client_master.client_code and pay_leave_transaction.comp_code=pay_client_master.comp_code inner join pay_grade_master on pay_leave_transaction.Grade_code=pay_grade_master.grade_code and pay_leave_transaction.comp_code=pay_grade_master.comp_code where pay_leave_transaction.comp_code='" + Session["COMP_CODE"].ToString() + "' and pay_leave_transaction.client_code='" + ddl_client.SelectedValue + "' and pay_leave_transaction.unit_code='" + ddl_unit.SelectedValue + "' and from_date >=  str_to_date('" + txt_satrtdate.Text.ToString() + "','%d/%m/%Y') and to_date <=  str_to_date('" + txt_enddate.Text.ToString() + "','%d/%m/%Y') order by leave_id desc", d.con);
       // MySqlDataAdapter dr = new MySqlDataAdapter("SELECT comp_code,client_code as client_name,STATE_NAME,UNIT_NAME, IFNULL(Emp_count, 0) AS 'Emp_count', IFNULL((Emp_count - employee_assign), 0) AS 'File_No',branch_status FROM (SELECT pay_unit_master.comp_code, pay_unit_master.UNIT_CODE, (pay_client_master.CLIENT_NAME) AS 'client_code', pay_unit_master.STATE_NAME AS 'STATE_NAME', CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME', UNIT_ADD1, UNIT_ADD2, UNIT_CITY, Emp_count, total_employee, (total_employee - SUM(emp_count)) AS 'diff',   CASE WHEN `branch_status` = 0 THEN 'Active' ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE) FROM pay_employee_master WHERE  `pay_unit_master`.`branch_status` = '0' and unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["COMP_CODE"].ToString() + "' AND Employee_type != 'Reliever' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE  WHERE pay_client_master.client_code ='" + ddl_client.SelectedValue + "' and pay_unit_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.emp_code IN ('" + Session["LOGIN_ID"].ToString() + "') GROUP BY pay_unit_master.unit_code) AS branch_grid", d.con);
        MySqlDataAdapter dr = new MySqlDataAdapter("select  comp_code, client_name,STATE_NAME,UNIT_NAME,Emp_count,File_No,branch_status from (SELECT comp_code,client_code as client_name,STATE_NAME,UNIT_NAME, IFNULL(Emp_count, 0) AS 'Emp_count', IFNULL((Emp_count - employee_assign), 0) AS 'File_No',branch_status FROM (SELECT pay_unit_master.comp_code, pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code', pay_unit_master.STATE_NAME AS 'STATE_NAME', CONCAT(pay_unit_master.STATE_NAME, '-',pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME', UNIT_ADD1, UNIT_ADD2, UNIT_CITY, Emp_count, total_employee, (total_employee - SUM(emp_count)) AS 'diff',   CASE WHEN `branch_status` = 0 THEN 'Active' ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE) FROM pay_employee_master WHERE  `pay_unit_master`.`branch_status` = '0' and unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["COMP_CODE"].ToString() + "'  AND Employee_type != 'Reliever' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE  WHERE pay_unit_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.emp_code IN ('" + Session["LOGIN_ID"].ToString() + "') AND pay_client_master.client_code='" + ddl_client.SelectedValue + "' GROUP BY pay_unit_master.unit_code) AS branch_grid ) as emp_count where File_No>0 and branch_status='Active'", d.con);
        d.con.Open();
        DataTable dt = new DataTable();
        //DataSet DS1 = new DataSet();
        dr.Fill(dt);

        Gv_pending.DataSource = dt;
        Gv_pending.DataBind();
        d.con.Close();
        employee_deployment_count();
    }


    protected void btnclose_Click(object sender, EventArgs e)
    {
        // string newdate = txt_dhead10.Text.Replace(@"/", @"");
        Response.Redirect("Home.aspx");
    }



    protected void Gv_pending_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
        }
        //e.Row.Cells[1].Visible = false;
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    e.Row.Attributes["onmouseover"] = "this.style.cursor='pointer';this.style.textDecoration='underline';";
        //    e.Row.Attributes["onmouseout"] = "this.style.textDecoration='none';";
        //    e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(Gv_pending, "Select$" + e.Row.RowIndex);
        //}
    }
    protected void Gv_pending_PreRender(object sender, EventArgs e)
    {
        try
        {
            // UnitGridView.UseAccessibleHeader = false;
            Gv_pending.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }//vinod dont apply catch

    }
    protected void Gv_pending_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
     protected void employee_deployment_count()
    
     {
        //d.con.Open();
        try
        {

            Gv_pending.DataSource = null;
            Gv_pending.DataBind();
            d.con.Open();
            //MySqlDataAdapter adp_grid = new MySqlDataAdapter(" select id, case when status = '0' then 'Waiting For Approval' when status = '1' then 'Self Approved' when status ='2' then 'Approved By HOD' when status ='3' then 'Approved By Authorised Signatory' when status ='4' then 'Paid' when status ='4' then 'Paid' when status ='5' then 'Rejected By HOD' when status='6' then 'Rejected By Authorised Signatory' end as 'status', cash_rs,receiver_name,debited_to,DATE_FORMAT(request_date, '%d/%m/%Y') AS 'request_date',narration,soft_copy_file,Rejection_Reason,status from pay_cash_voucher where comp_code= '" + Session["comp_code"].ToString() + "'" AND status in "(0,1,2,3,4,5,6)", d.con);
          // MySqlDataAdapter adp_grid = new MySqlDataAdapter("SELECT comp_code,client_code as client_name,STATE_NAME,UNIT_NAME, IFNULL(Emp_count, 0) AS 'Emp_count', IFNULL((Emp_count - employee_assign), 0) AS 'File_No',branch_status FROM (SELECT pay_unit_master.comp_code, pay_unit_master.UNIT_CODE, (pay_client_master.CLIENT_NAME) AS 'client_code', pay_unit_master.STATE_NAME AS 'STATE_NAME', CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME', UNIT_ADD1, UNIT_ADD2, UNIT_CITY, Emp_count, total_employee, (total_employee - SUM(emp_count)) AS 'diff',   CASE WHEN `branch_status` = 0 THEN 'Active' ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE) FROM pay_employee_master WHERE  `pay_unit_master`.`branch_status` = '0' and unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["COMP_CODE"].ToString() + "' AND Employee_type != 'Reliever' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE  WHERE pay_unit_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.emp_code IN ('" + Session["LOGIN_ID"].ToString() + "') GROUP BY pay_unit_master.unit_code) AS branch_grid", d.con);
            MySqlDataAdapter adp_grid = new MySqlDataAdapter("select  comp_code, client_name,STATE_NAME,UNIT_NAME,Emp_count,File_No,branch_status from (SELECT comp_code,client_code as client_name,STATE_NAME,UNIT_NAME, IFNULL(Emp_count, 0) AS 'Emp_count', IFNULL((Emp_count - employee_assign), 0) AS 'File_No',branch_status FROM (SELECT pay_unit_master.comp_code, pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code', pay_unit_master.STATE_NAME AS 'STATE_NAME', CONCAT(pay_unit_master.STATE_NAME, '-',pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME', UNIT_ADD1, UNIT_ADD2, UNIT_CITY, Emp_count, total_employee, (total_employee - SUM(emp_count)) AS 'diff',   CASE WHEN `branch_status` = 0 THEN 'Active' ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE) FROM pay_employee_master WHERE  `pay_unit_master`.`branch_status` = '0' and unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["COMP_CODE"].ToString() + "'  AND Employee_type != 'Reliever' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE  WHERE pay_unit_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.emp_code IN ('" + Session["LOGIN_ID"].ToString() + "') AND pay_client_master.client_code='" + ddl_client.SelectedValue + "' GROUP BY pay_unit_master.unit_code) AS branch_grid ) as emp_count where File_No>0 and branch_status='Active'", d.con);
            DataSet ds = new DataSet();
            adp_grid.Fill(ds);
            Gv_pending.DataSource = ds.Tables[0];
            Gv_pending.DataBind();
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
}