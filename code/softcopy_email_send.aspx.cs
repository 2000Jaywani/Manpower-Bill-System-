using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.IO;
using System.Configuration;
using System.Data.OleDb;
using System.Globalization;
using System.Data;
using System.Net.Mail;
using System.Text.RegularExpressions;
public partial class softcopy_email_send : System.Web.UI.Page
{

    DAL d = new DAL();
    DAL d1 = new DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        Panel20.Visible = false;
        if (Session["COMP_CODE"] == null || Session["COMP_CODE"].ToString() == "")
        {
            Response.Redirect("Login_Page.aspx");
            send_mail();
        }
        if (!IsPostBack)
        {

            div_region.Visible = false;
            div_branch.Visible = false;
            div_designation.Visible = false;
            ddl_client_name.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            //MySqlDataAdapter cmd_item = new MySqlDataAdapter("select pay_minibank_master.client_name,pay_minibank_master.client_code from pay_minibank_master where pay_minibank_master.comp_code = '" + Session["comp_code"] + "'  AND `receipt_approve` != '0'  GROUP BY pay_minibank_master.client_code", d.con);
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CASE WHEN  pay_client_master.client_code  = 'BALIK HK' THEN CONCAT( client_name , ' HK') WHEN  pay_client_master.client_code  = 'BALIC SG' THEN CONCAT( client_name , ' SG') WHEN  pay_client_master.client_code  = 'BAG' THEN CONCAT( client_name , ' HK') WHEN  pay_client_master.client_code  = 'BG' THEN CONCAT( client_name , ' SG') ELSE  client_name  END AS 'client_name', pay_client_master.client_code from pay_client_master INNER JOIN pay_client_state_role_grade ON pay_client_master.COMP_CODE = pay_client_state_role_grade.COMP_CODE and pay_client_master.client_code = pay_client_state_role_grade.client_code WHERE pay_client_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.emp_code IN ('" + Session["LOGIN_ID"] + "') and client_active_close='0' group by pay_client_master.client_code ORDER BY client_code", d.con);
            d.con.Close();
            d.con.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_client_name.DataSource = dt_item;
                    ddl_client_name.DataTextField = dt_item.Columns[0].ToString();
                    ddl_client_name.DataValueField = dt_item.Columns[1].ToString();
                    ddl_client_name.DataBind();

                    ddl_client.DataSource = dt_item;
                    ddl_client.DataTextField = dt_item.Columns[0].ToString();
                    ddl_client.DataValueField = dt_item.Columns[1].ToString();
                    ddl_client.DataBind();



                }
                dt_item.Dispose();
                d.con.Close();
                ddl_client_name.Items.Insert(0, "ALL");
                ddl_client_name.Items.Insert(0, "Select");

                ddl_client.Items.Insert(0, "ALL");
                ddl_client.Items.Insert(0, "Select");

                ddl_state_name.Items.Insert(0, "Select");
                if (ddl_client.SelectedValue == "Select" || ddl_client.SelectedValue == "ALL")
                {
                    email_bill_gv_bind();
                }
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();
            }

        }
    }
    private void bind_branch()
    {
        ddl_unitcode.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        //MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client_name.SelectedValue + "' and pay_unit_master.state_name = '" + ddl_state_name.SelectedValue + "' and  pay_unit_master.UNIT_CODE  in ( select UNIT_CODE from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE in(" + Session["REPORTING_EMP_SERIES"].ToString() + ") AND client_code='" + ddl_client_name.SelectedValue + "' AND state_name='" + ddl_state_name.SelectedValue + "')   ORDER BY pay_unit_master.state_name", d.con);
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("select unit_name,unit_code from pay_unit_master WHERE client_code='" + ddl_client_name.SelectedValue + "' AND state_name='" + ddl_state_name.SelectedValue + "'", d.con);
        d.con.Close();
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
            ddl_unitcode.Items.Insert(0, "Select");
            ddl_unitcode.SelectedIndex = 0;
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }
    private void bind_state()
    {

        d1.con1.Close();
        d1.con1.Open();
        ddl_state_name.Items.Clear();
        try
        {
            MySqlDataAdapter MySqlDataAdapter = new MySqlDataAdapter("SELECT distinct state FROM pay_designation_count where CLIENT_CODE = '" + ddl_client_name.SelectedValue + "' and state in (select state_name from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE in(" + Session["REPORTING_EMP_SERIES"].ToString() + ") AND client_code='" + ddl_client_name.SelectedValue + "')  ORDER BY STATE", d1.con1);
            DataSet DS = new DataSet();
            MySqlDataAdapter.Fill(DS);
            ddl_state_name.DataSource = DS;
            ddl_state_name.DataBind();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
            ddl_state_name.Items.Insert(0, "Select");
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con1.Close();
        }
    }
    private void bind_bill_type()
    {
        ddl_Bill_type.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("select billing_name from pay_client_billing_details where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client_name.SelectedValue + "' group by billing_name", d.con);
        d.con.Close();
        d.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_Bill_type.DataSource = dt_item;
                ddl_Bill_type.DataTextField = dt_item.Columns[0].ToString();
                ddl_Bill_type.DataBind();
            }
            dt_item.Dispose();
            d.con.Close();
            ddl_Bill_type.Items.Insert(0, "Select");
            ddl_Bill_type.SelectedIndex = 0;
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }
    private void bind_billing()
    {
        ddl_checklist_billing.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("select billing_wise from pay_client_billing_details where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client_name.SelectedValue + "' group by billing_wise", d.con);
        d.con.Close();
        d.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_checklist_billing.DataSource = dt_item;
                ddl_checklist_billing.DataTextField = dt_item.Columns[0].ToString();
                ddl_checklist_billing.DataBind();
            }
            dt_item.Dispose();
            d.con.Close();
            ddl_checklist_billing.Items.Insert(0, "Select");
            //ddl_checklist_billing.SelectedIndex = 0;
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }
    private void bind_statewisedesignation()
    {
        ddl_designation.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("select GRADE_CODE from pay_billing_unit_rate_history where client_code='" + ddl_client_name.SelectedValue + "' AND state_name='" + ddl_state_name.SelectedValue + "' and GRADE_CODE is not null group by GRADE_CODE ", d.con);
        d.con.Close();
        d.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_designation.DataSource = dt_item;
                ddl_designation.DataTextField = dt_item.Columns[0].ToString();
                ddl_designation.DataValueField = dt_item.Columns[0].ToString();
                ddl_designation.DataBind();
            }
            dt_item.Dispose();
            d.con.Close();
            ddl_designation.Items.Insert(0, "ALL");
            ddl_designation.SelectedIndex = 0;

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }
    private void bind_region()
    {
        ddlregion.Items.Clear();
        System.Data.DataTable dt_item2 = new System.Data.DataTable();

        MySqlDataAdapter cmd_item2 = new MySqlDataAdapter("SELECT DISTINCT  pay_zone_master.region FROM pay_client_billing_details INNER JOIN pay_zone_master  ON  pay_client_billing_details . comp_code  =  pay_zone_master . comp_code  AND  pay_client_billing_details . client_code  =  pay_zone_master . client_code  WHERE  pay_client_billing_details . client_code  = '" + ddl_client_name.SelectedValue + "' and type = 'Region' ", d.con);
        //MySqlDataAdapter cmd_item1 = new MySqlDataAdapter(" Select DISTINCT region from pay_zone_master where comp_code ='" + Session["comp_code"].ToString() + "' and client_code='" + ddl_client.SelectedValue + "' ", d.con);
        d.con.Close();
        d.con.Open();
        try
        {
            cmd_item2.Fill(dt_item2);
            if (dt_item2.Rows.Count > 0)
            {
                ddlregion.DataSource = dt_item2;
                ddlregion.DataTextField = dt_item2.Columns[0].ToString();
                ddlregion.DataValueField = dt_item2.Columns[0].ToString();
                ddlregion.DataBind();
            }
            dt_item2.Dispose();
            d.con.Close();
            ddlregion.Items.Insert(0, "Select");
            ddl_unitcode.Items.Clear();
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }
    protected void ddl_checklist_billing_SelectedIndexChanged(object sender, EventArgs e)
    {
        Panel20.Visible = true;
        if (ddl_checklist_billing.SelectedValue == "Regionwise")
        {
            div_region.Visible = true;
            div_branch.Visible = false;
            bind_region();
        }
        else if (ddl_checklist_billing.SelectedValue == "Branchwise")
        {
            div_region.Visible = false;
            div_branch.Visible = true;
        }
        else
        {
            div_region.Visible = false;
            div_branch.Visible = false;
        }
        if (ddl_checklist_billing.SelectedValue == "Statewisedesignation")
        {
            div_designation.Visible = true;
        }
        else
        {
            div_designation.Visible = false;
        }
    }
    protected void ddlregion_SelectedIndexChanged(object sender, EventArgs e)
    {
        Panel20.Visible = true;
        if (ddlregion.SelectedValue != "Select")
        {
            ddl_state_name.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = null;
            if (ddlregion.SelectedValue != "ALL")
            {
                cmd_item = new MySqlDataAdapter("SELECT DISTINCT (STATE_NAME) FROM pay_unit_master WHERE comp_code = '" + Session["comp_code"] + "' AND client_code = '" + ddl_client_name.SelectedValue + "' AND ZONE = '" + ddlregion.SelectedValue + "' ORDER BY 1", d.con);
            }
            else
            {
                cmd_item = new MySqlDataAdapter("SELECT DISTINCT (STATE_NAME) FROM pay_unit_master WHERE comp_code = '" + Session["comp_code"] + "' AND client_code = '" + ddl_client_name.SelectedValue + "' ORDER BY 1", d.con);
            }
            d.con.Open();
            try
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_state_name.DataSource = dt_item;
                    ddl_state_name.DataTextField = dt_item.Columns[0].ToString();
                    ddl_state_name.DataValueField = dt_item.Columns[0].ToString();
                    ddl_state_name.DataBind();
                }
                dt_item.Dispose();
                d.con.Close();
                ddl_state_name.Items.Insert(0, "Select");
                ddl_state_name.Items.Insert(1, "ALL");
                ddl_unitcode.Items.Clear();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                d.con.Close();
            }

        }

    }
    protected void ddl_state_name_SelectedIndexChanged(object sender, EventArgs e)
    {
        Panel20.Visible = true;
        if (ddl_client_name.SelectedValue != "ALL")
        {
            ddl_unitcode.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            // MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client_name.SelectedValue + "' and pay_unit_master.state_name = '" + ddl_state_name.SelectedValue + "' and  pay_unit_master.UNIT_CODE  in ( select UNIT_CODE from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE in(" + Session["REPORTING_EMP_SERIES"].ToString() + ") AND client_code='" + ddl_client_name.SelectedValue + "' AND state_name='" + ddl_state_name.SelectedValue + "')   ORDER BY pay_unit_master.state_name", d.con);
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("select unit_name,unit_code from pay_unit_master WHERE client_code='" + ddl_client_name.SelectedValue + "' AND state_name='" + ddl_state_name.SelectedValue + "'", d.con);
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
                ddl_unitcode.Items.Insert(0, "Select");
                ddl_unitcode.SelectedIndex = 0;

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();
            }
        }
        if (ddl_checklist_billing.SelectedItem.Text == "Statewisedesignation")
        {
            bind_statewisedesignation();
        }
    }
    protected void ddl_client_name_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "0";
        Panel20.Visible = true;
        bind_bill_type();
        bind_state();
        send_mail();
        txtbox_clear();
    }
    protected void ddl_Bill_type_SelectedIndexChanged(object sender, EventArgs e)
    {
        Panel20.Visible = true;
        bind_billing();
    }
    public void send_mail()
    {

        try
        {
            if (ddl_client_name.SelectedValue != "Select" && ddl_client_name.SelectedValue != "ALL")
            {
                gv_send_mail.DataSource = null;
                gv_send_mail.DataBind();
                d.con.Open();
                //MySqlDataAdapter adp_grid = new MySqlDataAdapter(" select id, case when status = '0' then 'Waiting For Approval' when status = '1' then 'Self Approved' when status ='2' then 'Approved By HOD' when status ='3' then 'Approved By Authorised Signatory' when status ='4' then 'Paid' when status ='4' then 'Paid' when status ='5' then 'Rejected By HOD' when status='6' then 'Rejected By Authorised Signatory' end as 'status', cash_rs,receiver_name,debited_to,DATE_FORMAT(request_date, '%d/%m/%Y') AS 'request_date',narration,soft_copy_file,Rejection_Reason,status from pay_cash_voucher where comp_code= '" + Session["comp_code"].ToString() + "'" AND status in "(0,1,2,3,4,5,6)", d.con);
                // MySqlDataAdapter adp_grid = new MySqlDataAdapter("select id, case when status = '0' then 'Waiting For Approval' when status = '1' then 'Record Approved Successfully' when status ='2' then 'Approved By Accounts' when status ='3' then 'Rejected By Accounts' when status ='4' then 'Approved By HOD'  when status ='5' then 'Rejected By HOD' when status ='6' then 'Approved By Authorised Signatory' when status=7 then 'Rejected By Authorised Signatory' when status=8 then 'Paid' end as 'status', cash_rs,receiver_name,debited_to,DATE_FORMAT(request_date, '%d/%m/%Y') AS 'request_date',narration,soft_copy_file, Rejection_Reason ,status from pay_cash_voucher where comp_code= '" + Session["comp_code"].ToString() + "' and cash_login_id = '" + Session["LOGIN_ID"].ToString() + "'  AND status in (0,1,2,3,4,5,6,7,8)", d.con);

                MySqlDataAdapter adp_grid = new MySqlDataAdapter("select id, client_code,client_name,billing_wise,billing_type,region,state_name,grade_code,unit_code,branch_name,from_email_id,password,to_email_id,cc_mail_id,subject,mail_body from pay_billing_email_details where client_code= '" + ddl_client_name.SelectedValue + "'", d.con);
                DataSet ds = new DataSet();
                adp_grid.Fill(ds);
                gv_send_mail.DataSource = ds;
                gv_send_mail.DataBind();
                d.con.Close();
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
    private void save_update()
    {
        string unit_code = "", branch_name = "";
        string mail_body = "We hope that you are doing well and keeping healthy. We at IH&MS have taken the initiative to go paperless from this month and provide you with Digitally Signed Invoices along with all necessary supporting documents for enabling you to process the bills smoothly from your end. This will enable you to get the necessary data access at any point of time along with the invoices for further smooth processing. Hence we are attaching the following bill details in the tabular format below for your kind reference and perusal. Additionally the link shared will enable you to download the stamped attendance sheet as received from the branches. Incase of any further query please feel free to get back to us. Assuring you of our best of services at all times.";
        try
        {
            if (ddl_unitcode.SelectedItem.Text != "ALL" && ddl_unitcode.SelectedValue != "Select")
            {
                unit_code = ddl_unitcode.SelectedValue;
                branch_name = ddl_unitcode.SelectedItem.Text;
            }
        }
        catch { }

        if (btn_Save.Text == "Save")
        {
            int cash_v = d.operation("insert into pay_billing_email_details (comp_code,client_code,client_name,billing_type,billing_wise,region,state_name,grade_code,unit_code,branch_name,from_email_id,password,to_email_id,cc_mail_id,subject,mail_body)values('" + Session["comp_code"].ToString() + "','" + ddl_client_name.SelectedValue + "','" + ddl_client_name.SelectedItem.Text + "','" + ddl_Bill_type.SelectedValue + "','" + ddl_checklist_billing.SelectedItem.Text + "' ,'" + ddlregion.SelectedValue + "','" + ddl_state_name.SelectedValue + "','" + ddl_designation.SelectedValue + "','" + unit_code + "','" + branch_name + "','" + txt_frmmail.Text + "','" + txt_passwrd.Text + "','" + txt_tomail.Text + "','" + txt_cc_mail.Text + "','" + txt_sub_mail.Text + "','" + mail_body + "')");

            if (cash_v > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Record  Added Successfully... !!!');", true);
            }
            send_mail();
            txtbox_clear();
        }
        else if (btn_Save.Text == "Update")
        {
            int id = Convert.ToInt32(ViewState["pk"].ToString());

            //int cash_v = d.operation("update pay_billing_email_details set billing_type='" + ddl_Bill_type.SelectedValue + "', billing_wise='" + ddl_checklist_billing.SelectedValue + "' ,region='" + ddlregion.SelectedValue + "',state_name='" + ddl_state_name.SelectedValue + "',grade_code='" + ddl_designation.SelectedValue + "',unit_code='" + unit_code + "',branch_name='" + branch_name + "',from_email_id ='" + txt_frmmail.Text + "',password = '" + txt_passwrd.Text + "', to_email_id = '" + txt_tomail.Text + "',cc_mail_id ='" + txt_cc_mail.Text + "', subject = '" + txt_sub_mail.Text + "', mail_body = '" + txt_mail_body.Text + "' where id=" + id + "");
            int cash_v = d.operation("update pay_billing_email_details set billing_type='" + ddl_Bill_type.SelectedValue + "', billing_wise='" + ddl_checklist_billing.SelectedValue + "' ,region='" + ddlregion.SelectedValue + "',state_name='" + ddl_state_name.SelectedValue + "',grade_code='" + ddl_designation.SelectedValue + "',unit_code='" + unit_code + "',branch_name='" + branch_name + "',from_email_id ='" + txt_frmmail.Text + "',password = '" + txt_passwrd.Text + "', to_email_id = '" + txt_tomail.Text + "',cc_mail_id ='" + txt_cc_mail.Text + "' where id=" + id + "");

            if (cash_v > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Record  Updated Successfully... !!!');", true);
            }
            send_mail();
            txtbox_clear();
            btn_Save.Text = "Save";
        }
    }
    protected void btn_Save_Click(object sender, EventArgs e)
    {
        if (btn_Save.Text == "Save")
        {
            if (ddl_checklist_billing.SelectedValue == "Regionwise")
            {

                if (txt_tomail.Text != "")
                {

                    MySqlCommand cmd_mail = new MySqlCommand("SELECT * FROM pay_billing_email_details WHERE comp_code = '" + Session["comp_code"] + "' AND client_code = '" + ddl_client_name.SelectedValue + "' AND billing_type = '" + ddl_Bill_type.SelectedValue + "' AND billing_wise = '" + ddl_checklist_billing.SelectedValue + "' AND region != '" + ddlregion.SelectedValue + "' AND to_email_id = '" + txt_tomail.Text + "'", d.con);
                    MySqlDataAdapter cmd_item_1 = new MySqlDataAdapter(cmd_mail);
                    DataSet ds_1 = new DataSet();
                    cmd_item_1.Fill(ds_1);
                    
                    if (ds_1.Tables[0].Rows.Count > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Mail is Already use for another region.....!!!! ');", true);
                        return;
                    }
                }

                MySqlCommand cmd2 = new MySqlCommand("SELECT * FROM pay_billing_email_details WHERE comp_code = '" + Session["comp_code"] + "' AND client_code = '" + ddl_client_name.SelectedValue + "' AND billing_type = '" + ddl_Bill_type.SelectedValue + "' AND billing_wise = '" + ddl_checklist_billing.SelectedValue + "' AND region = '" + ddlregion.SelectedValue + "' AND state_name = '" + ddl_state_name.SelectedValue + "'", d.con);
                MySqlDataAdapter cmd_item = new MySqlDataAdapter(cmd2);
                DataSet ds1 = new DataSet();
                cmd_item.Fill(ds1);
                int i = ds1.Tables[0].Rows.Count;

                if (i > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Record Is Already Exist... !!!');", true);
                }
                else
                {
                    save_update();
                }

            }
            else if (ddl_checklist_billing.SelectedValue == "Branchwise")
            {
                MySqlCommand cmd2 = new MySqlCommand("SELECT * FROM pay_billing_email_details WHERE comp_code = '" + Session["comp_code"] + "' AND client_code = '" + ddl_client_name.SelectedValue + "' AND billing_type = '" + ddl_Bill_type.SelectedValue + "' AND billing_wise = '" + ddl_checklist_billing.SelectedValue + "' AND state_name = '" + ddl_state_name.SelectedValue + "' AND unit_code = '" + ddl_unitcode.SelectedValue + "' AND branch_name = '" + ddl_unitcode.SelectedItem.Text + "'", d.con);
                MySqlDataAdapter cmd_item = new MySqlDataAdapter(cmd2);
                DataSet ds1 = new DataSet();
                cmd_item.Fill(ds1);
                int i = ds1.Tables[0].Rows.Count;
                if (i > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Record Is Already Exist... !!!');", true);
                }
                else
                {
                    save_update();
                }
            }
            else if (ddl_checklist_billing.SelectedValue == "Statewisedesignation")
            {
                MySqlCommand cmd2 = new MySqlCommand("SELECT * FROM pay_billing_email_details WHERE comp_code = '" + Session["comp_code"] + "' AND client_code = '" + ddl_client_name.SelectedValue + "' AND billing_type = '" + ddl_Bill_type.SelectedValue + "' AND billing_wise = '" + ddl_checklist_billing.SelectedValue + "' AND state_name = '" + ddl_state_name.SelectedValue + "' AND grade_code = '" + ddl_designation.SelectedValue + "'", d.con);
                MySqlDataAdapter cmd_item = new MySqlDataAdapter(cmd2);
                DataSet ds1 = new DataSet();
                cmd_item.Fill(ds1);
                int i = ds1.Tables[0].Rows.Count;
                if (i > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Record Is Already Exist... !!!');", true);
                }
                else
                {
                    save_update();
                }
            }
            else if (ddl_checklist_billing.SelectedValue == "Statewise")
            {
                MySqlCommand cmd2 = new MySqlCommand("SELECT * FROM pay_billing_email_details WHERE comp_code = '" + Session["comp_code"] + "' AND client_code = '" + ddl_client_name.SelectedValue + "' AND billing_type = '" + ddl_Bill_type.SelectedValue + "' AND billing_wise = '" + ddl_checklist_billing.SelectedValue + "' AND state_name = '" + ddl_state_name.SelectedValue + "'", d.con);
                MySqlDataAdapter cmd_item = new MySqlDataAdapter(cmd2);
                DataSet ds1 = new DataSet();
                cmd_item.Fill(ds1);
                int i = ds1.Tables[0].Rows.Count;
                if (i > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Record Is Already Exist... !!!');", true);
                }
                else
                {
                    save_update();
                }
            }
            Panel20.Visible = true;

            ////jay code for to mail validation !!!!
            //if (txt_tomail.Text != "" && ddl_checklist_billing.SelectedValue == "Regionwise")
            //{
            //    MySqlCommand cmd_mail = new MySqlCommand("SELECT * FROM pay_billing_email_details WHERE comp_code = '" + Session["comp_code"] + "' AND client_code = '" + ddl_client_name.SelectedValue + "' AND billing_type = '" + ddl_Bill_type.SelectedValue + "' AND billing_wise = '" + ddl_checklist_billing.SelectedValue + "' AND region = '" + ddlregion.SelectedValue + "' AND state_name = '" + ddl_state_name.SelectedValue + "'  AND to_email_id = '" + txt_tomail.Text + "'", d.con);
            //    MySqlDataAdapter cmd_item = new MySqlDataAdapter(cmd_mail);
            //    DataSet ds_1 = new DataSet();
            //    cmd_item.Fill(ds_1);
            //    int i = ds_1.Tables[0].Rows.Count;
            //    if (i > 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Mail is Already use for this another Client.....!!!! ');", true);
            //    }
            //}
        }

        else
        {
            if (ddl_checklist_billing.SelectedValue == "Regionwise")
            {
                MySqlCommand cmd2 = new MySqlCommand("SELECT * FROM pay_billing_email_details WHERE comp_code = '" + Session["comp_code"] + "' AND client_code = '" + ddl_client_name.SelectedValue + "' AND billing_type = '" + ddl_Bill_type.SelectedValue + "' AND billing_wise = '" + ddl_checklist_billing.SelectedValue + "' AND region = '" + ddlregion.SelectedValue + "' AND state_name = '" + ddl_state_name.SelectedValue + "' and from_email_id='" + txt_frmmail.Text + "' and password='" + txt_passwrd.Text + "' and to_email_id='" + txt_tomail.Text + "' and cc_mail_id='" + txt_cc_mail.Text + "' ", d.con);
                MySqlDataAdapter cmd_item = new MySqlDataAdapter(cmd2);
                DataSet ds1 = new DataSet();
                cmd_item.Fill(ds1);
                int i = ds1.Tables[0].Rows.Count;
                if (i > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Record Is Already Exist... !!!');", true);
                }
                else
                {
                    save_update();
                }

            }
            else if (ddl_checklist_billing.SelectedValue == "Branchwise")
            {
                MySqlCommand cmd2 = new MySqlCommand("SELECT * FROM pay_billing_email_details WHERE comp_code = '" + Session["comp_code"] + "' AND client_code = '" + ddl_client_name.SelectedValue + "' AND billing_type = '" + ddl_Bill_type.SelectedValue + "' AND billing_wise = '" + ddl_checklist_billing.SelectedValue + "' AND state_name = '" + ddl_state_name.SelectedValue + "' AND unit_code = '" + ddl_unitcode.SelectedValue + "' AND branch_name = '" + ddl_unitcode.SelectedItem.Text + "' and from_email_id='" + txt_frmmail.Text + "' and password='" + txt_passwrd.Text + "' and to_email_id='" + txt_tomail.Text + "' and cc_mail_id='" + txt_cc_mail.Text + "' ", d.con);
                MySqlDataAdapter cmd_item = new MySqlDataAdapter(cmd2);
                DataSet ds1 = new DataSet();
                cmd_item.Fill(ds1);
                int i = ds1.Tables[0].Rows.Count;
                if (i > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Record Is Already Exist... !!!');", true);
                }
                else
                {
                    save_update();
                }
            }
            else if (ddl_checklist_billing.SelectedValue == "Statewisedesignation")
            {
                MySqlCommand cmd2 = new MySqlCommand("SELECT * FROM pay_billing_email_details WHERE comp_code = '" + Session["comp_code"] + "' AND client_code = '" + ddl_client_name.SelectedValue + "' AND billing_type = '" + ddl_Bill_type.SelectedValue + "' AND billing_wise = '" + ddl_checklist_billing.SelectedValue + "' AND state_name = '" + ddl_state_name.SelectedValue + "' AND grade_code = '" + ddl_designation.SelectedValue + "' and from_email_id='" + txt_frmmail.Text + "' and password='" + txt_passwrd.Text + "' and to_email_id='" + txt_tomail.Text + "' and cc_mail_id='" + txt_cc_mail.Text + "' ", d.con);
                MySqlDataAdapter cmd_item = new MySqlDataAdapter(cmd2);
                DataSet ds1 = new DataSet();
                cmd_item.Fill(ds1);
                int i = ds1.Tables[0].Rows.Count;
                if (i > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Record Is Already Exist... !!!');", true);
                }
                else
                {
                    save_update();
                }
            }
            else if (ddl_checklist_billing.SelectedValue == "Statewise")
            {
                MySqlCommand cmd2 = new MySqlCommand("SELECT * FROM pay_billing_email_details WHERE comp_code = '" + Session["comp_code"] + "' AND client_code = '" + ddl_client_name.SelectedValue + "' AND billing_type = '" + ddl_Bill_type.SelectedValue + "' AND billing_wise = '" + ddl_checklist_billing.SelectedValue + "' AND state_name = '" + ddl_state_name.SelectedValue + "' and from_email_id='" + txt_frmmail.Text + "' and password='" + txt_passwrd.Text + "' and to_email_id='" + txt_tomail.Text + "' and cc_mail_id='" + txt_cc_mail.Text + "' ", d.con);
                MySqlDataAdapter cmd_item = new MySqlDataAdapter(cmd2);
                DataSet ds1 = new DataSet();
                cmd_item.Fill(ds1);
                int i = ds1.Tables[0].Rows.Count;
                if (i > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Record Is Already Exist... !!!');", true);
                }
                else
                {
                    save_update();
                }
            }
            Panel20.Visible = true;
        }
    }
    protected void btn_edit_Click(object sender, EventArgs e)
    {
        Panel20.Visible = true;
        btn_Save.Text = "Update";
        //GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
        //int userid = Convert.ToInt32(grdrow.DataKeys[e.RowIndex].Value.ToString());
        //  Button btn = sender as Button;
        LinkButton btn = (LinkButton)sender;

        GridViewRow row = btn.NamingContainer as GridViewRow;
        string pk = gv_send_mail.DataKeys[row.RowIndex].Values[0].ToString();
        System.Diagnostics.Debug.WriteLine(pk);
        ViewState["pk"] = pk;
        // string id = grdrow.Cells[0].Text;
        MySqlCommand cmd2 = new MySqlCommand("select client_code,client_name,billing_wise,billing_type,region,state_name,grade_code,unit_code,branch_name,from_email_id,password,to_email_id,cc_mail_id,subject,mail_body from pay_billing_email_details where id= '" + pk + "' ", d.con);
        d.con.Open();
        try
        {
            MySqlDataReader dr2 = cmd2.ExecuteReader();
            if (dr2.Read())
            {

                try { ddl_client_name.SelectedValue = dr2["client_code"].ToString(); }
                catch { }
                try { ddl_client_name.SelectedItem.Text = dr2["client_name"].ToString(); }
                catch { }
                //Bill Type
                try { ddl_Bill_type.SelectedValue = dr2["billing_type"].ToString(); }
                catch { }
                //Billing
                string billing_wise = dr2["billing_wise"].ToString();
                try { ddl_checklist_billing.SelectedValue = billing_wise; }
                catch { }

                string region_wise = dr2["region"].ToString();
                try { ddlregion.SelectedValue = region_wise; }
                catch { }

                try { ddl_state_name.SelectedValue = dr2["state_name"].ToString(); }
                catch { }

                string statewise_designation = dr2["grade_code"].ToString();
                try { ddl_designation.SelectedValue = statewise_designation; }
                catch { }

                string unitcode = "", branchName = "";
                try
                {
                    unitcode = dr2["unit_code"].ToString();
                }
                catch { }
                try { branchName = dr2["branch_name"].ToString(); }
                catch { }
                try
                {
                    txt_frmmail.Text = dr2["from_email_id"].ToString();
                    txt_passwrd.Text = dr2["password"].ToString();
                    txt_tomail.Text = dr2["to_email_id"].ToString();
                    txt_cc_mail.Text = dr2["cc_mail_id"].ToString();
                    txt_sub_mail.Text = dr2["subject"].ToString();
                    txt_mail_body.Text = dr2["mail_body"].ToString();
                }
                catch { }
                if (billing_wise == "Regionwise")
                {
                    bind_billing();
                    bind_region();
                    ddlregion.SelectedValue = region_wise;
                    div_region.Visible = true;
                    div_branch.Visible = false;
                }
                else if (billing_wise == "Branchwise")
                {
                    bind_branch();
                    bind_billing();
                    ddl_unitcode.SelectedValue = unitcode;
                    ddl_unitcode.SelectedItem.Text = branchName;
                    div_region.Visible = false;
                    div_branch.Visible = true;
                }
                else
                {
                    div_region.Visible = false;
                    div_branch.Visible = false;
                }
                if (billing_wise == "Statewisedesignation")
                {
                    bind_billing();
                    bind_statewisedesignation();
                    ddl_designation.SelectedValue = statewise_designation;
                    div_designation.Visible = true;
                }
                else
                {
                    div_designation.Visible = false;
                }

                if (billing_wise == "Statewise")
                {
                    bind_billing();
                }
            }

            dr2.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }
    public void txtbox_clear()
    {
        ddl_Bill_type.SelectedValue = "Select";
        ddl_checklist_billing.SelectedValue = "Select";
        ddl_state_name.SelectedValue = "Select";
        ddl_designation.SelectedValue = "ALL";
        ddl_unitcode.SelectedValue = "Select";
        ddlregion.SelectedValue = "Select";
        txt_cc_mail.Text = "";
        txt_frmmail.Text = "";
        txt_mail_body.Text = "";
        txt_sub_mail.Text = "";
        txt_tomail.Text = "";
        txt_passwrd.Text = "";
    }
    protected void btn_clear_Click(object sender, EventArgs e)
    {
        //ddl_client_name.SelectedValue = "Select";
        //txtbox_clear();
        // btn_Save.Text = "Save";
        // gv_send_mail.DataSource = null;
        // gv_send_mail.DataBind();
        Response.Redirect("softcopy_email_send.aspx");
    }
    protected void gv_send_mail_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_send_mail.UseAccessibleHeader = false;
            gv_send_mail.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }

    //=========================We created method for save the data menu2===========================
    protected void btn_save_click11(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        string client_code = "", data_u = "";

        if (Button_save.Text == "Save")
        {

            data_u = d.getsinglestring("select client_code from pay_outstanding_email_details  where comp_code='" + Session["comp_code"].ToString() + "' and client_code='" + ddl_client.SelectedValue + "'and active='1'");

            //data_u = d.getsinglestring("select client_code from pay_outstanding_email_details  where comp_code='" + Session["comp_code"].ToString() + "' and client_code='" + ddl_client.SelectedValue + "'");
            if (data_u != "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Record Is Already Exist... !!!');", true);
                return;
            }

        }



        if (ddl_client.SelectedValue != "Select" && ddl_client.SelectedValue != "ALL")
        {
            client_code = ddl_client.SelectedValue;
        }
        else
        {
            client_code = email_bill.SelectedRow.Cells[1].Text;
        }


        if (Button_save.Text == "Save")
        {
            int query_s = d.operation("insert into  pay_outstanding_email_details(comp_code,client_code,client_name,from_mail,from_mail_pw,to_mail,cc_mail,bcc_mail,thanks_n_reguards,contact,designation,comp_name,billing_cycle,billing_tag_line,attendance_tag_line) values('" + Session["comp_code"].ToString() + "','" + ddl_client.SelectedValue + "','" + ddl_client.SelectedItem.Text + "','" + txt_from_mail_1.Text.Trim() + "','" + txt_mail_pass_2.Text.Trim() + "','" + txt_to_mail_3.Text.Trim() + "','" + txt_ccmail_4.Text.Trim() + "','" + txt_bcmail_5.Text.Trim() + "','" + txt_thanksregards_6.Text + "','" + txt_contact_7.Text + "','" + txt_designation_8.Text + "','" + txt_companyname_9.Text + "','" + txt_biling_10.Text + "','" + txt_billtagline_11.Text + "','" + txt_attendencetagline_12.Text + "')");

            if (query_s > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('RECORD INSERTED SUCCESFULLY...!!!;');", true);
                txt_clear2();
            }
        }

        else if (Button_save.Text == "UPDATE")
        {
            //int cash_v = d.operation("update pay_billing_email_details set billing_type='" + ddl_Bill_type.SelectedValue + "', billing_wise='" + ddl_checklist_billing.SelectedValue + "' ,region='" + ddlregion.SelectedValue + "',state_name='" + ddl_state_name.SelectedValue + "',grade_code='" + ddl_designation.SelectedValue + "',unit_code='" + unit_code + "',branch_name='" + branch_name + "',from_email_id ='" + txt_frmmail.Text + "',password = '" + txt_passwrd.Text + "', to_email_id = '" + txt_tomail.Text + "',cc_mail_id ='" + txt_cc_mail.Text + "' where id=" + id + "");
            //int query_u = d.operation("update pay_outstanding_email_details set client_name='" + ddl_client.SelectedItem.Text + "', client_code='" + ddl_client.SelectedValue + "', from_mail='" + txt_from_mail_1.Text + "',from_mail_pw='" + txt_mail_pass_2.Text + "',to_mail='" + txt_to_mail_3.Text + "',cc_mail='" + txt_ccmail_4.Text + "', bcc_mail='" + txt_bcmail_5.Text + "',thanks_n_reguards='" + txt_thanksregards_6.Text + "', contact='" + txt_contact_7.Text + "',designation='" + txt_designation_8.Text + "',comp_name='" + txt_companyname_9.Text + "',billing_cycle='" + txt_biling_10.Text + "',billing_tag_line='" + txt_billtagline_11.Text + "',attendance_tag_line='" + txt_attendencetagline_12.Text + "' where client_code= " + ddl_client.SelectedValue + "'");
            int query_u = d.operation("update pay_outstanding_email_details set client_name='" + ddl_client.SelectedItem.Text + "', client_code='" + ddl_client.SelectedValue + "', from_mail='" + txt_from_mail_1.Text + "',from_mail_pw='" + txt_mail_pass_2.Text + "',to_mail='" + txt_to_mail_3.Text + "',cc_mail='" + txt_ccmail_4.Text + "', bcc_mail='" + txt_bcmail_5.Text + "',thanks_n_reguards='" + txt_thanksregards_6.Text + "', contact='" + txt_contact_7.Text + "',designation='" + txt_designation_8.Text + "',comp_name='" + txt_companyname_9.Text + "',billing_cycle='" + txt_biling_10.Text + "',billing_tag_line='" + txt_billtagline_11.Text + "',attendance_tag_line='" + txt_attendencetagline_12.Text + "' where client_code='" + client_code + "'");

            if (query_u > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('RECORD UPDATED SUCCESFULLY ...!!!');", true);
                txt_clear2();
            }

            Button_save.Text = "Save";

        }
        email_bill_gv_bind();

    }
    protected void Button_clear_Click(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        txt_clear2();
    }
    protected void txt_clear2()
    {
        ddl_client.SelectedValue = "Select";
        txt_from_mail_1.Text = "";
        txt_mail_pass_2.Text = "";
        txt_to_mail_3.Text = "";
        txt_ccmail_4.Text = "";
        txt_bcmail_5.Text = "";
        txt_thanksregards_6.Text = "";
        txt_contact_7.Text = "";
        txt_designation_8.Text = "";
        txt_companyname_9.Text = "";
        txt_biling_10.Text = "";
        txt_billtagline_11.Text = "";
        txt_attendencetagline_12.Text = "";
    }
    protected void ddl_client_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        try
        {
            if (ddl_client.SelectedValue != "Select" && ddl_client.SelectedValue != "ALL")
            {
                txt_biling_10.Text = d.getsinglestring("select concat(start_date_common,' TO ',end_date_common) as 'billing_cycle' from pay_billing_master where comp_code='" + Session["comp_code"].ToString() + "' and billing_client_code= '" + ddl_client.SelectedValue + "' group by billing_client_code");
            }
        }
        catch { }
        // email_bill_gv_bind();
    }
    protected void email_bill_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes["onmouseover"] = "this.style.cursor='pointer';this.style.textDecoration='underline';";
            e.Row.Attributes["onmouseout"] = "this.style.textDecoration='none';";
            e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.email_bill, "Select$" + e.Row.RowIndex);

        }
    }
    protected void email_bill_SelectedIndexChanged1(object sender, EventArgs e)
    {
        //menu 2 gridbind and fetch method
        hidtab.Value = "1";
        try
        {
            Button_save.Text = "UPDATE";
            d.con.Open();


            string client_code = email_bill.SelectedRow.Cells[1].Text;
            MySqlCommand cimd = new MySqlCommand("select client_code,from_mail,from_mail_pw,to_mail,cc_mail,bcc_mail,thanks_n_reguards,contact,designation,comp_name,billing_cycle,billing_tag_line,attendance_tag_line from pay_outstanding_email_details where client_code='" + client_code + "'", d.con);

            MySqlDataReader Dr_1 = cimd.ExecuteReader();
            if (Dr_1.Read())
            {

                ddl_client.SelectedValue = Dr_1.GetValue(0).ToString();
                txt_from_mail_1.Text = Dr_1.GetValue(1).ToString();
                txt_mail_pass_2.Text = Dr_1.GetValue(2).ToString();
                txt_to_mail_3.Text = Dr_1.GetValue(3).ToString();
                txt_ccmail_4.Text = Dr_1.GetValue(4).ToString();
                txt_bcmail_5.Text = Dr_1.GetValue(5).ToString();
                txt_thanksregards_6.Text = Dr_1.GetValue(6).ToString();
                txt_contact_7.Text = Dr_1.GetValue(7).ToString();
                txt_designation_8.Text = Dr_1.GetValue(8).ToString();
                txt_companyname_9.Text = Dr_1.GetValue(9).ToString();
                txt_biling_10.Text = Dr_1.GetValue(10).ToString();
                txt_billtagline_11.Text = Dr_1.GetValue(11).ToString();
                txt_attendencetagline_12.Text = Dr_1.GetValue(12).ToString();


            }
            Dr_1.Dispose();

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
    protected void email_bill_PreRender(object sender, EventArgs e)
    {

        try
        {
            email_bill.UseAccessibleHeader = false;
            email_bill.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }
    protected void email_bill_gv_bind()
    {
        try
        {
            string where_client = "";
            if (ddl_client.SelectedValue != "Select")
            {
                where_client = "and client_code= '" + ddl_client.SelectedValue + "'";
            }
            email_bill.DataSource = null;
            email_bill.DataBind();
            d.con.Open();

            MySqlDataAdapter adp_grid = new MySqlDataAdapter("select id,comp_code,client_code,client_name,from_mail,from_mail_pw,to_mail,cc_mail,bcc_mail,thanks_n_reguards,contact,designation,comp_name,billing_cycle,billing_tag_line,attendance_tag_line from pay_outstanding_email_details where comp_code='" + Session["comp_code"].ToString() + "' " + where_client + "", d.con);
            DataSet ds = new DataSet();
            adp_grid.Fill(ds);
            email_bill.DataSource = ds;
            email_bill.DataBind();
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




