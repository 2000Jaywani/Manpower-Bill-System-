using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using MySql.Data.MySqlClient;
using System.IO;
using System.Configuration;
using System.Data.OleDb;
using System.Globalization;
using System.Collections.Generic;
using System.Net.Mail;
using System.Data.SqlTypes;
using System.Data.SqlClient;

public partial class emp_details_update : System.Web.UI.Page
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
            client_code();
        }
         
    }

    protected void client_code()
    {
        ddl_client_name_email.Items.Clear();
        ddl_state_name_email.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CASE WHEN  pay_client_master.client_code  = 'BALIK HK' THEN CONCAT( client_name , ' HK') WHEN  pay_client_master.client_code  = 'BALIC SG' THEN CONCAT( client_name , ' SG') WHEN  pay_client_master.client_code  = 'BAG' THEN CONCAT( client_name , ' HK') WHEN  pay_client_master.client_code  = 'BG' THEN CONCAT( client_name , ' SG') ELSE  client_name  END AS 'client_name', pay_client_master.client_code from pay_client_master INNER JOIN pay_client_state_role_grade ON pay_client_master.COMP_CODE = pay_client_state_role_grade.COMP_CODE and pay_client_master.client_code = pay_client_state_role_grade.client_code WHERE pay_client_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.emp_code IN ('" + Session["LOGIN_ID"] + "') and client_active_close='0' group by pay_client_master.client_code ORDER BY client_code", d.con);

        d.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_client_name_email.DataSource = dt_item;
                ddl_client_name_email.DataTextField = dt_item.Columns[0].ToString();
                ddl_client_name_email.DataValueField = dt_item.Columns[1].ToString();
                ddl_client_name_email.DataBind();

            }
            dt_item.Dispose();
            d.con.Close();
            ddl_client_name_email.Items.Insert(0, "Select");
        

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }

    protected void state_code()
    {
        ddl_unitcode_email.Items.Clear();
        ddl_state_name_email.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlCommand cmd_item = new MySqlCommand("SELECT distinct LOCATION FROM pay_employee_master where COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  CLIENT_CODE = '" + ddl_client_name_email.SelectedValue + "'  AND LOCATION in(SELECT DISTINCT  (pay_client_state_role_grade.state_name)  FROM  pay_client_state_role_grade  INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code  WHERE  pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND  pay_client_state_role_grade.client_code='" + ddl_client_name_email.SelectedValue + "' AND (REPORTING_TO IN (" + Session["REPORTING_EMP_SERIES"].ToString() + ") OR pay_client_state_role_grade.emp_code = '" + Session["LOGIN_ID"].ToString() + "')) ORDER BY EMP_CURRENT_STATE", d.con);
     
        d.con.Open();
        try
        {
           cmd_item.Fill(dt_item);
           if (dt_item.Rows.Count > 0)
            {
                ddl_state_name_email.DataSource = dt_item;
                ddl_state_name_email.DataTextField = dt_item.Columns[0].ToString();
                ddl_state_name_email.DataValueField = dt_item.Columns[1].ToString();
                ddl_state_name_email.DataBind();
             }
            dt_item.Dispose();
            d.con.Close();
            ddl_state_name_email.Items.Insert(0, "Select");
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }

    }

    protected void branch_code() 
    {

        ddl_unitcode_email.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client_name_email.SelectedValue + "' and state_name = '" + ddl_state_name_email.SelectedValue + "' AND  UNIT_CODE in(SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name_email.SelectedValue + "' AND pay_client_state_role_grade.state_name = '" + ddl_state_name_email.SelectedValue + "' AND (pay_client_state_role_grade.emp_code IN (" + Session["REPORTING_EMP_SERIES"].ToString() + ") OR pay_client_state_role_grade.emp_code = '" + Session["LOGIN_ID"].ToString() + "')) and branch_status = 0  ORDER BY UNIT_CODE", d.con);
        d.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_unitcode_email.DataSource = dt_item;
                ddl_unitcode_email.DataTextField = dt_item.Columns[0].ToString();
                ddl_unitcode_email.DataValueField = dt_item.Columns[1].ToString();
                ddl_unitcode_email.DataBind();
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

    protected void ddl_client_name_email_SelectedIndexChanged(object sender, EventArgs e)
    {
        state_code();
    }

    protected void ddl_state_name_email_SelectedIndexChanged(object sender, EventArgs e)
    {
        branch_code();
    }

    protected void btn_Save_email_Click(object sender, EventArgs e) 
    {
        gv_emploee_email_bind();
    }

    protected void gv_emploee_email_bind()
    {
        hidtab.Value = "0";

        try
        {

            d.con1.Close();
            d.con1.Open();

            DataSet ds1 = new DataSet();
            MySqlDataAdapter adp_1 = null;
          
            adp_1 = new MySqlDataAdapter("select EMP_CODE,UNIT_CODE,EMP_CURRENT_STATE,DESIGNATION_CODE,JOINING_DATE,LOCATION,EMP_EMAIL_ID  from pay_employee_master where COMP_CODE='" + Session["comp_code"].ToString() + "' and client_code='" + ddl_client_name_email.SelectedValue + "' ", d.con);
            adp_1.SelectCommand.CommandTimeout = 200;
            adp_1.Fill(ds1);
            if (ds1.Tables[0].Rows.Count > 0)
            {
                gvd_emp_detil_email.DataSource = ds1.Tables[0];
                gvd_emp_detil_email.DataBind();
                gvd_emp_detil_email.Visible = true;
            }
            else
            {
                gvd_emp_detil_email.DataSource = null;
                gvd_emp_detil_email.DataBind();
                gvd_emp_detil_email.Visible = false;
            }

        }
        catch (Exception)
        {

            throw;
        }
    }

    protected void btn_update_employe_email_Click(object sender, EventArgs e)
    {
        try
        {
            int i = 0;

            i = d.operation("update pay_employee_master set EMP_EMAIL_ID='' where EMP_CODE=''");
            if (i > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Updated Employee Email successfully!!');", true);
                return;
            }

        }
        catch (Exception)
        {
            
            throw;
        }


    }
}