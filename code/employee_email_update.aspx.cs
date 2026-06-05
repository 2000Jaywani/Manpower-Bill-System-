using System;
using System.Collections.Generic;
using System.Linq;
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
using System.Text.RegularExpressions;

public partial class employee_email_update : System.Web.UI.Page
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
            client_code_2(); 
            //gvd_emp_detil_email.Visible = true;
        }
       
    }
    //menu 1 tab 
    protected void client_code()
    {
        ddl_client_name_email.Items.Clear();
        ddl_state_name_email.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
       //MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CASE WHEN  pay_client_master.client_code  = 'BALIK HK' THEN CONCAT( client_name , ' HK') WHEN  pay_client_master.client_code  = 'BALIC SG' THEN CONCAT( client_name , ' SG') WHEN  pay_client_master.client_code  = 'BAG' THEN CONCAT( client_name , ' HK') WHEN  pay_client_master.client_code  = 'BG' THEN CONCAT( client_name , ' SG') ELSE  client_name  END AS 'client_name', pay_client_master.client_code from pay_client_master INNER JOIN pay_client_state_role_grade ON pay_client_master.COMP_CODE = pay_client_state_role_grade.COMP_CODE and pay_client_master.client_code = pay_client_state_role_grade.client_code WHERE pay_client_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.emp_code IN ('" + Session["LOGIN_ID"] + "') and client_active_close='0' group by pay_client_master.client_code ORDER BY client_code", d.con);

        MySqlDataAdapter cmd_item = new MySqlDataAdapter("SELECT DISTINCT  client_NAME, pay_client_master.client_code  FROM pay_client_master INNER JOIN pay_client_state_role_grade ON pay_client_master.COMP_CODE = pay_client_state_role_grade.COMP_CODE and pay_client_master.client_code = pay_client_state_role_grade.client_code WHERE pay_client_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.emp_code IN ('" + Session["LOGIN_ID"] + "') and client_active_close='0' order by client_NAME", d.con1);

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

     //   MySqlCommand cmd_item = new MySqlCommand("Select distinct EMP_CURRENT_STATE from pay_employee_master where COMP_CODE='" + Session["COMP_CODE"].ToString() + "' and client_code='" + ddl_client_name_email.SelectedValue + "' order by  EMP_CURRENT_STATE");

        d.con.Open();
        try
        {
            MySqlDataReader dr_item1 = cmd_item.ExecuteReader();
            while (dr_item1.Read())
            {
                ddl_state_name_email.Items.Add(dr_item1[0].ToString());

            }
            dr_item1.Close();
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
       // MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client_name_email.SelectedValue + "' and state_name = '" + ddl_state_name_email.SelectedValue + "' AND  UNIT_CODE in(SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name_email.SelectedValue + "' AND pay_client_state_role_grade.state_name = '" + ddl_state_name_email.SelectedValue + "' AND (pay_client_state_role_grade.emp_code IN (" + Session["REPORTING_EMP_SERIES"].ToString() + ") OR pay_client_state_role_grade.emp_code = '" + Session["LOGIN_ID"].ToString() + "')) and branch_status = 0  ORDER BY UNIT_CODE", d.con);

        MySqlDataAdapter cmd_item = new MySqlDataAdapter("select UNIT_CODE, unit_name from pay_unit_master  where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client_name_email.SelectedValue + "' and state_name = '" + ddl_state_name_email.SelectedValue + "' AND branch_close_date is null ORDER BY UNIT_NAME", d.con);

        d.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_unitcode_email.DataSource = dt_item;
                ddl_unitcode_email.DataTextField = dt_item.Columns[1].ToString();
                ddl_unitcode_email.DataValueField = dt_item.Columns[0].ToString();
                ddl_unitcode_email.DataBind();
            }
            dt_item.Dispose();
            d.con.Close();
            ddl_unitcode_email.Items.Insert(0, "Select");

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();

        }

    }

    //menu 2 tab 
    protected void client_code_2() 
    {
        hidtab.Value = "1";

      try
        {
            ddl_client_name_2.Items.Clear();
            ddl_state_name_2.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            //MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CASE WHEN  pay_client_master.client_code  = 'BALIK HK' THEN CONCAT( client_name , ' HK') WHEN  pay_client_master.client_code  = 'BALIC SG' THEN CONCAT( client_name , ' SG') WHEN  pay_client_master.client_code  = 'BAG' THEN CONCAT( client_name , ' HK') WHEN  pay_client_master.client_code  = 'BG' THEN CONCAT( client_name , ' SG') ELSE  client_name  END AS 'client_name', pay_client_master.client_code from pay_client_master INNER JOIN pay_client_state_role_grade ON pay_client_master.COMP_CODE = pay_client_state_role_grade.COMP_CODE and pay_client_master.client_code = pay_client_state_role_grade.client_code WHERE pay_client_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.emp_code IN ('" + Session["LOGIN_ID"] + "') and client_active_close='0' group by pay_client_master.client_code ORDER BY client_code", d.con);

            MySqlDataAdapter cmd_item = new MySqlDataAdapter("SELECT DISTINCT  client_NAME, pay_client_master.client_code  FROM pay_client_master INNER JOIN pay_client_state_role_grade ON pay_client_master.COMP_CODE = pay_client_state_role_grade.COMP_CODE and pay_client_master.client_code = pay_client_state_role_grade.client_code WHERE pay_client_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.emp_code IN ('" + Session["LOGIN_ID"] + "') and client_active_close='0' order by client_NAME", d.con1);

            d.con.Open();
           
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_client_name_2.DataSource = dt_item;
                    ddl_client_name_2.DataTextField = dt_item.Columns[0].ToString();
                    ddl_client_name_2.DataValueField = dt_item.Columns[1].ToString();
                    ddl_client_name_2.DataBind();
                }
                dt_item.Dispose();
                d.con.Close();
                ddl_client_name_2.Items.Insert(0, "Select");
    }
        catch {}

    }

    protected void state_code_2() 
    {
        hidtab.Value = "1";

        ddl_branch_name_2.Items.Clear();
        ddl_state_name_2.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlCommand cmd_item = new MySqlCommand(" select  distinct(state_name) from pay_rm_emp_details where comp_code='" + Session["comp_code"] + "' and client_code='" + ddl_client_name_2.SelectedValue + "' group by client_code,  state_name order by state_name ", d.con);

        d.con.Open();
        try
        {
            MySqlDataReader dr_item1 = cmd_item.ExecuteReader();
            while (dr_item1.Read())
            {
                ddl_state_name_2.Items.Add(dr_item1[0].ToString());

            }
            dr_item1.Close();
            d.con.Close();
            ddl_state_name_2.Items.Insert(0, "Select");

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }

    }

    protected void branch_code_2()
    {
        hidtab.Value = "1";

        ddl_branch_name_2.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
       
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("select UNIT_CODE, unit_name from pay_unit_master  where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client_name_email.SelectedValue + "' and state_name = '" + ddl_state_name_email.SelectedValue + "' AND branch_close_date is null ORDER BY UNIT_NAME", d.con);

        d.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_branch_name_2.DataSource = dt_item;
                ddl_branch_name_2.DataTextField = dt_item.Columns[1].ToString();
                ddl_branch_name_2.DataValueField = dt_item.Columns[0].ToString();
                ddl_branch_name_2.DataBind();
            }
            dt_item.Dispose();
            d.con.Close();
            ddl_branch_name_2.Items.Insert(0, "Select");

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
        try
        {
            gv_emploee_email_bind();
            gvd_emp_detil_email.Visible = true;
        }
        catch (Exception)
        {
            
            throw;
        }
      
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

            string where="";


            if (ddl_state_name_email.SelectedValue !="Select")
            {
                where = "and u.STATE_NAME='" + ddl_state_name_email.SelectedValue + "'";
            }


            if (ddl_unitcode_email.SelectedValue != "Select")
            {
                where += "and e.UNIT_CODE='" + ddl_unitcode_email.SelectedValue + "'  ";
            }

        //    adp_1 = new MySqlDataAdapter("select EMP_CODE,UNIT_CODE,EMP_CURRENT_STATE,EMP_NAME,GRADE_CODE,DATE_FORMAT(JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE',LOCATION,EMP_EMAIL_ID  from pay_employee_master where COMP_CODE='" + Session["comp_code"].ToString() + "' and client_code='" + ddl_client_name_email.SelectedValue + "' " + where + " ", d.con);

              adp_1 = new MySqlDataAdapter("select e.EMP_CODE,e.UNIT_CODE,u.UNIT_NAME,u.STATE_NAME,e.EMP_NAME,GRADE_CODE,DATE_FORMAT(e.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE',e.LOCATION,e.EMP_EMAIL_ID  from pay_employee_master e inner join pay_unit_master u on e.comp_code=u.comp_code and e.client_code=u.client_code and e.UNIT_CODE=u.UNIT_CODE where e.COMP_CODE='" + Session["comp_code"].ToString() + "' and e.client_code='" + ddl_client_name_email.SelectedValue + "' " + where + "   ", d.con);
            
            adp_1.SelectCommand.CommandTimeout = 200;                                                  
            adp_1.Fill(ds1);
            if (ds1.Tables[0].Rows.Count > 0)
            {
                gvd_emp_detil_email.DataSource = ds1.Tables[0];
                gvd_emp_detil_email.DataBind();
                div_gdv_emp_email_dtil_1.Visible = true;
                gvd_emp_detil_email.Visible = true;

            //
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

    protected void gvd_emp_detil_email_PreRender(object sender, EventArgs e)
    {
       
        try
        {
            gvd_emp_detil_email.UseAccessibleHeader = false;
            gvd_emp_detil_email.HeaderRow.TableSection = TableRowSection.TableHeader;
            pnl_gvd_emp_email_1.Visible = gvd_emp_detil_email.Rows.Count > 0;
        }
        catch { }

    }

 
    protected void lnk_employee_email_details_1_Command(object sender, CommandEventArgs e)
    {
        try
        {
            int i = 0;
            GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
            TextBox emp_email_id = row.Cells[7].FindControl("txt_emplyee_id_email") as TextBox;
            string emp_code = row.Cells[1].Text;
           
          
            if (emp_email_id.Text != "")
            {
                i = d.operation("update pay_employee_master set  EMP_EMAIL_ID='" + emp_email_id.Text + "' where EMP_CODE='" + emp_code + "'");

                if (i > 0)
                {
                   gv_emploee_email_bind();
                   gvd_emp_detil_email.Visible = true;
                    
                   ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Update successfully!!');", true);
                  
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Not Updated!!');", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Please Enter Valid Email Id  !!');", true);
                return;
            }
        }
        catch (Exception)
        {

            throw;
        }

    }

    protected void ddl_client_name_2_SelectedIndexChanged(object sender, EventArgs e)
    {
        state_code_2();
    }
    protected void ddl_state_name_2_SelectedIndexChanged(object sender, EventArgs e)
    {
        branch_code_2();
    }
    protected void btn_save_menu_2_Click(object sender, EventArgs e)
    {
        gv_rm_emil_details();
        gv_rm_email_details.Visible = true;
    }

    protected void gv_rm_emil_details() 
    {
        try
        {

            d.con1.Close();
            d.con1.Open();

            DataSet ds1 = new DataSet();
            MySqlDataAdapter adp_1 = null;

            adp_1 = new MySqlDataAdapter("select Id, client_name,state_name,unit_code, emp_name, designation ,rm_code from pay_rm_emp_details where comp_code='" + Session["comp_code"].ToString() + "' and client_code='" + ddl_client_name_2.SelectedValue + "' ", d.con);

            adp_1.SelectCommand.CommandTimeout = 200;
            adp_1.Fill(ds1);
            if (ds1.Tables[0].Rows.Count > 0)
            {
                gv_rm_email_details.DataSource = ds1.Tables[0];
                gv_rm_email_details.DataBind();
                div_gv_rm_email_details.Visible = true;
                gv_rm_email_details.Visible = true;

                //
            }
            else
            {
                gv_rm_email_details.DataSource = null;
                gv_rm_email_details.DataBind();
                gv_rm_email_details.Visible = false;

            }

        }
        catch (Exception)
        {

            throw;
        }

    }

    protected void gv_rm_email_details_PreRender(object sender, EventArgs e)
    {

        try
        {
            gv_rm_email_details.UseAccessibleHeader = false;
            gv_rm_email_details.HeaderRow.TableSection = TableRowSection.TableHeader;
            pnl_rm_email_details.Visible = gv_rm_email_details.Rows.Count > 0;
        }
        catch { }

    }
    protected void lnk_rm_email_details_2_Command(object sender, CommandEventArgs e)
    {
        try
        {
            int i = 0;
            GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
            TextBox rm_email_id = row.Cells[7].FindControl("txt_emplyee_rm_details") as TextBox;
            string Id_no = row.Cells[1].Text;


            if (rm_email_id.Text != "")
            {
               
                i = d.operation("update pay_rm_emp_details set  email_id='" + rm_email_id.Text + "' where Id='" + Id_no + "'");


                if (i > 0)
                {
                    gv_rm_emil_details();
                    gv_rm_email_details.Visible = true;

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Update successfully!!');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Not Updated!!');", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Please Enter Valid Email Id  !!');", true);
                return;
            }
        }
        catch (Exception)
        {

            throw;
        }



    }
}