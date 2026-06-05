using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Data;
using System.IO;
using System.Globalization;

public partial class pay_billing_history : System.Web.UI.Page
{
    DAL d = new DAL();
    DAL d1 = new DAL();
    int counter = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        // Panel3.Visible = false;
        //  Panel4.Visible = false;

        if (!IsPostBack)
        {



            //no_deployment_search.Visible = false; // no deployment search gv 24-02-2021

            //gv_billing_status.Visible = false;
            //gv_billing_previous_status.Visible = false;

            panel_billing_status.Visible = false;
            Panel_billing_previous_status.Visible = false;
            Panel5.Visible = false;
            Panel4.Visible = false;
            Panel2.Visible = false;
            ViewState["ALL_STATE"] = "0";
            //arrears_invoice = 0;
            ddl_client.Items.Clear();
            clinet_bind();
            clinet1_bind();
        }
    }

    private void clinet1_bind()
    {
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item1 = new MySqlDataAdapter("Select CASE WHEN  pay_client_master.client_code  = 'BALIK HK' THEN CONCAT( client_name , ' HK') WHEN  pay_client_master.client_code  = 'BALIC SG' THEN CONCAT( client_name , ' SG') WHEN  pay_client_master.client_code  = 'BAG' THEN CONCAT( client_name , ' HK') WHEN  pay_client_master.client_code  = 'BG' THEN CONCAT( client_name , ' SG') ELSE  client_name  END AS 'client_name', pay_client_master.client_code from pay_client_master INNER JOIN pay_client_state_role_grade ON pay_client_master.COMP_CODE = pay_client_state_role_grade.COMP_CODE and pay_client_master.client_code = pay_client_state_role_grade.client_code WHERE pay_client_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.emp_code IN ('" + Session["LOGIN_ID"] + "') and client_active_close='0' group by pay_client_master.client_code ORDER BY client_code", d.con);//AND client_code in(select distinct(client_code) from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE='" + Session["LOGIN_ID"].ToString() + "')
        d.con.Open();
        try
        {
            cmd_item1.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_client1.DataSource = dt_item;
                ddl_client1.DataTextField = dt_item.Columns[0].ToString();
                ddl_client1.DataValueField = dt_item.Columns[1].ToString();
                ddl_client1.DataBind();
            }
            dt_item.Dispose();
            //hide_controls();
            d.con.Close();
            ddl_client1.Items.Insert(0, "Select");
            ddl_client1.Items.Insert(1, "ALL");
            //desigpanel.Visible = false;
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }

    }

    private void clinet_bind()
    {
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CASE WHEN  pay_client_master.client_code  = 'BALIK HK' THEN CONCAT( client_name , ' HK') WHEN  pay_client_master.client_code  = 'BALIC SG' THEN CONCAT( client_name , ' SG') WHEN  pay_client_master.client_code  = 'BAG' THEN CONCAT( client_name , ' HK') WHEN  pay_client_master.client_code  = 'BG' THEN CONCAT( client_name , ' SG') ELSE  client_name  END AS 'client_name', pay_client_master.client_code from pay_client_master INNER JOIN pay_client_state_role_grade ON pay_client_master.COMP_CODE = pay_client_state_role_grade.COMP_CODE and pay_client_master.client_code = pay_client_state_role_grade.client_code WHERE pay_client_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.emp_code IN ('" + Session["LOGIN_ID"] + "') and client_active_close='0' group by pay_client_master.client_code ORDER BY client_code", d.con);//AND client_code in(select distinct(client_code) from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE='" + Session["LOGIN_ID"].ToString() + "')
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
            //hide_controls();
            d.con.Close();
            ddl_client.Items.Insert(0, "Select");
            ddl_client.Items.Insert(1, "ALL");
            //desigpanel.Visible = false;
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }

    protected void ddl_client_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "0";
        if (ddl_client.SelectedValue != "ALL")
        {

            d1.con1.Open();

            try
            {
                MySqlDataAdapter item_cmd = new MySqlDataAdapter("SELECT distinct state FROM pay_designation_count where CLIENT_CODE = '" + ddl_client.SelectedValue + "' and state in (select state_name from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE in(" + Session["REPORTING_EMP_SERIES"].ToString() + ") AND client_code='" + ddl_client.SelectedValue + "')  ORDER BY STATE", d1.con1);
                DataSet DS = new DataSet();
                item_cmd.Fill(DS);

                display_ClientBilling();
                display_ClientBilling1();
                client_gv_code();
                billing_Cycle();
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
               
                
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con1.Close();
            }
            //System.Data.DataTable dt_item = new System.Data.DataTable();
            //MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client.SelectedValue + "' AND state_name ='" + ddl_state.SelectedValue + "' and UNIT_CODE in(select UNIT_CODE from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE='" + Session["LOGIN_ID"].ToString() + "' AND client_code='" + ddl_client.SelectedValue + "' AND state_name='" + ddl_state.SelectedValue + "') ORDER BY UNIT_CODE", d.con);
            //d.con.Open();
            //gv_billing_status.Visible = false;
        }
    }
    protected void ddl_client1_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        if (ddl_client.SelectedValue != "ALL")
        {

            d1.con1.Open();

            try
            {
                MySqlDataAdapter item_cmd1 = new MySqlDataAdapter("SELECT distinct state FROM pay_designation_count where CLIENT_CODE = '" + ddl_client.SelectedValue + "' and state in (select state_name from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE in(" + Session["REPORTING_EMP_SERIES"].ToString() + ") AND client_code='" + ddl_client.SelectedValue + "')  ORDER BY STATE", d1.con1);
                DataSet DS = new DataSet();
                item_cmd1.Fill(DS);
                client_gv_code1();
                billing_Cycle1();
                display_actal_bills();
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
                
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con1.Close();
            }
            //System.Data.DataTable dt_item = new System.Data.DataTable();
            //MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client.SelectedValue + "' AND state_name ='" + ddl_state.SelectedValue + "' and UNIT_CODE in(select UNIT_CODE from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE='" + Session["LOGIN_ID"].ToString() + "' AND client_code='" + ddl_client.SelectedValue + "' AND state_name='" + ddl_state.SelectedValue + "') ORDER BY UNIT_CODE", d.con);
            //d.con.Open();
            //gv_billing_status.Visible = false;
        }
    }
    public void client_gv_code()
    {

        try
        {
            Panel2.Visible = true;
            gv_client_billing.DataSource = null;
            gv_client_billing.DataBind();
            d.con.Open();
            MySqlDataAdapter adp_grid = new MySqlDataAdapter("SELECT * FROM ((SELECT COUNT(billing_name) AS 'Manpower' FROM pay_client_billing_details WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' AND client_code = '" + ddl_client.SelectedValue + "' AND billing_id = '1') Manpower, (SELECT COUNT(billing_name) AS 'Material' FROM pay_client_billing_details WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' AND client_code = '" + ddl_client.SelectedValue + "' AND billing_id = '2') Material, (SELECT COUNT(billing_name) AS 'Conveyance' FROM pay_client_billing_details WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' AND client_code = '" + ddl_client.SelectedValue + "' AND billing_id = '3') Conveyance, (SELECT COUNT(billing_name) AS 'DeepClean' FROM pay_client_billing_details WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' AND client_code = '" + ddl_client.SelectedValue + "' AND billing_id = '4') DeepClean, (SELECT COUNT(billing_name) AS 'PestControl' FROM pay_client_billing_details WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' AND client_code = '" + ddl_client.SelectedValue + "' AND billing_id = '5') PestControl,(SELECT COUNT(billing_name) AS 'Arrears' FROM pay_client_billing_details WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' AND client_code = '" + ddl_client.SelectedValue + "' AND billing_id = '6') Arrears, (SELECT COUNT(billing_name) AS 'MachineRental' FROM pay_client_billing_details WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' AND client_code = '" + ddl_client.SelectedValue + "' AND billing_id = '7') MachineRental, (SELECT COUNT(billing_name) AS 'RMService' FROM pay_client_billing_details WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' AND client_code = '" + ddl_client.SelectedValue + "' AND billing_id = '8') RMService, (SELECT COUNT(billing_name) AS 'AdministrativeExpense' FROM pay_client_billing_details WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' AND client_code = '" + ddl_client.SelectedValue + "' AND billing_id = '9') AdministrativeExpense, (SELECT COUNT(billing_name) AS 'OTBilling' FROM pay_client_billing_details WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' AND client_code = '" + ddl_client.SelectedValue + "' AND billing_id = '10') OTBilling, (SELECT COUNT(billing_name) AS 'ShiftwiseBilling' FROM pay_client_billing_details WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' AND client_code = '" + ddl_client.SelectedValue + "' AND billing_id = '11') ShiftwiseBilling) ", d.con);
            DataSet ds = new DataSet();
            adp_grid.Fill(ds);
            gv_client_billing.DataSource = ds;
            gv_client_billing.DataBind();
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
    public void client_gv_code1()
    {

        try
        {
            gv_client_billing1.DataSource = null;
            gv_client_billing1.DataBind();
            d.con.Open();
            int month = int.Parse(txt_month_year1.Text.Substring(0, 2));
            int year = int.Parse(txt_month_year1.Text.Substring(3));
            string month1 = month.ToString();
            string year1 = year.ToString();
            MySqlDataAdapter adp_grid = new MySqlDataAdapter("SELECT (SELECT COUNT(DISTINCT (pay_billing_unit_rate_history.auto_invoice_no)) AS 'Manpower' FROM pay_billing_unit_rate_history WHERE pay_billing_unit_rate_history.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_billing_unit_rate_history.client_code = '" + ddl_client1.SelectedValue + "' AND month = '" + month1 + "' AND year = '" + year1 + "') Manpower, (SELECT COUNT(DISTINCT (pay_billing_material_history.invoice_no)) AS 'Material' FROM pay_billing_material_history WHERE pay_billing_material_history.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_billing_material_history.client_code = '" + ddl_client1.SelectedValue + "' AND month = '" + month1 + "' AND year = '" + year1 + "' AND Type = 'Material') Material, (SELECT COUNT(DISTINCT (pay_billing_material_history.auto_invoice_no)) AS 'Conveyance' FROM pay_billing_material_history WHERE pay_billing_material_history.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_billing_material_history.client_code = '" + ddl_client1.SelectedValue + "' AND month = '" + month1 + "' AND Type = 'Conveyance' AND year = '" + year1 + "') Conveyance, (SELECT COUNT(DISTINCT (pay_billing_material_history.auto_invoice_no)) AS 'Deep Clean' FROM pay_billing_material_history WHERE pay_billing_material_history.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_billing_material_history.client_code = '" + ddl_client1.SelectedValue + "' AND month = '" + month1 + "' AND Type = 'DeepClean' AND year = '" + year1 + "') DeepClean, (SELECT COUNT(DISTINCT (pay_billing_material_history.auto_invoice_no)) AS 'Pest Control' FROM pay_billing_material_history WHERE pay_billing_material_history.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_billing_material_history.client_code = '" + ddl_client1.SelectedValue + "' AND month = '" + month1 + "' AND Type = 'PestControl' AND year = '" + year1 + "') PestControl, (SELECT COUNT(DISTINCT (pay_billing_unit_rate_history_arrears.auto_invoice_no)) AS 'Arrears' FROM pay_billing_unit_rate_history_arrears WHERE pay_billing_unit_rate_history_arrears.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_billing_unit_rate_history_arrears.client_code = '" + ddl_client1.SelectedValue + "' AND month = '" + month1 + "' AND year = '" + year1 + "') Arrears, (SELECT COUNT(DISTINCT (pay_billing_rental_machine.auto_invoice_no)) AS 'Machine Rental' FROM pay_billing_rental_machine WHERE pay_billing_rental_machine.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_billing_rental_machine.client_code = '" + ddl_client1.SelectedValue + "' AND month = '" + month1 + "' AND year = '" + year1 + "') MachineRental, (SELECT COUNT(DISTINCT (pay_billing_r_m.auto_invoice_no)) AS 'R M Service' FROM pay_billing_r_m WHERE pay_billing_r_m.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_billing_r_m.client_code = '" + ddl_client1.SelectedValue + "' AND month = '" + month1 + "' AND year = '" + year1 + "') RMService, (SELECT COUNT(DISTINCT (pay_billing_admini_expense.auto_invoice_no)) AS 'Administrative Expense' FROM pay_billing_admini_expense WHERE pay_billing_admini_expense.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_billing_admini_expense.client_code = '" + ddl_client1.SelectedValue + "' AND month = '" + month1 + "' AND year = '" + year1 + "') AdministrativeExpense, (SELECT COUNT(DISTINCT (pay_billing_unit_rate_history.auto_invoice_no)) AS 'OT Billing' FROM pay_billing_unit_rate_history WHERE pay_billing_unit_rate_history.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_billing_unit_rate_history.client_code = '" + ddl_client1.SelectedValue + "' AND month = '" + month1 + "' AND year = '" + year1 + "' AND hdfc_type = 'ot_bill') OTBilling, (SELECT COUNT(DISTINCT (pay_billing_shiftwise.auto_invoice_no)) AS 'Shiftwise' FROM pay_billing_shiftwise WHERE pay_billing_shiftwise.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_billing_shiftwise.client_code = '" + ddl_client1.SelectedValue + "' AND month = '" + month1 + "' AND year = '" + year1 + "') ShiftwiseBilling", d.con);
            DataSet ds = new DataSet();
            adp_grid.Fill(ds);
            gv_client_billing1.DataSource = ds;
            gv_client_billing1.DataBind();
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

    protected void gv_client_billing_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
            //if (count == 0)
            //{
            //    e.Row.Cells[i].Visible = false;
            //}
        }

        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    DataRowView dr = (DataRowView)e.Row.DataItem;
        //    if (dr["Manpower"].ToString() == "0")
        //    {
        //        e.Row.Cells[0].Visible = false;

        //    }
        //    if (dr["Material"].ToString() == "0")
        //    {
        //        e.Row.Cells[1].Visible = false;

        //    }
        //    if (dr["Conveyance"].ToString() == "0")
        //    {
        //        e.Row.Cells[2].Visible = false;

        //    }

        //    if (dr["DeepClean"].ToString() == "0")
        //    {
        //        e.Row.Cells[3].Visible = false;

        //    }
        //    if (dr["PestControl"].ToString() == "0")
        //    {
        //        e.Row.Cells[4].Visible = false;

        //    }
        //    if (dr["MachineRental"].ToString() == "0")
        //    {
        //        e.Row.Cells[5].Visible = false;

        //    }
        //    if (dr["Arrears"].ToString() == "0")
        //    {
        //        e.Row.Cells[6].Visible = false;

        //    }
        //    if (dr["RMService"].ToString() == "0")
        //    {
        //        e.Row.Cells[7].Visible = false;

        //    }
        //    if (dr["AdministrativeExpenses"].ToString() == "0")
        //    {
        //        e.Row.Cells[8].Visible = false;

        //    }
        //    if (dr["OTBilling"].ToString() == "0")
        //    {
        //        e.Row.Cells[9].Visible = false;

        //    }
        //    if (dr["ShiftwiseBilling"].ToString() == "0")
        //    {
        //        e.Row.Cells[10].Visible = false;

        //    }
    //}


    }
    protected void gv_client_billing1_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
            // Hide gridview column
            //try
            //{
            //    bool makeVisible = false;
            //    if (e.Row.RowType == DataControlRowType.DataRow)
            //    {
            //        string val = e.Row.Cells[1].Text;

            //        if (val != "0")
            //        {
            //            makeVisible = true;
            //        }
            //    }
            //    if (makeVisible)
            //    {
            //        gv_client_billing1.HeaderRow.Cells[1].CssClass = "showGridColumn";
            //        gv_client_billing1.Columns[1].ItemStyle.CssClass = "showGridColumn";
            //    }

            //    bool makeVisible1 = false;
            //    if (e.Row.RowType == DataControlRowType.DataRow)
            //    {
            //        string val = e.Row.Cells[2].Text;

            //        if (val != "0")
            //        {
            //            makeVisible1 = true;
            //        }
            //    }
            //    if (makeVisible1)
            //    {
            //        gv_client_billing1.HeaderRow.Cells[2].CssClass = "showGridColumn";
            //        gv_client_billing1.Columns[2].ItemStyle.CssClass = "showGridColumn";
            //    }

            //    bool makeVisible2 = false;
            //    if (e.Row.RowType == DataControlRowType.DataRow)
            //    {
            //        string val = e.Row.Cells[0].Text;

            //        if (val != "0")
            //        {
            //            makeVisible2 = true;
            //        }
            //    }
            //    if (makeVisible2)
            //    {
            //        gv_client_billing1.HeaderRow.Cells[0].CssClass = "showGridColumn";
            //        gv_client_billing1.Columns[0].ItemStyle.CssClass = "showGridColumn";
            //    }

            //    bool makeVisible3 = false;
            //    if (e.Row.RowType == DataControlRowType.DataRow)
            //    {
            //        string val = e.Row.Cells[3].Text;

            //        if (val != "0")
            //        {
            //            makeVisible3 = true;
            //        }
            //    }
            //    if (makeVisible3)
            //    {
            //        gv_client_billing1.HeaderRow.Cells[3].CssClass = "showGridColumn";
            //        gv_client_billing1.Columns[3].ItemStyle.CssClass = "showGridColumn";
            //    }

            //    bool makeVisible4 = false;
            //    if (e.Row.RowType == DataControlRowType.DataRow)
            //    {
            //        string val = e.Row.Cells[4].Text;

            //        if (val != "0")
            //        {
            //            makeVisible4 = true;
            //        }
            //    }
            //    if (makeVisible4)
            //    {
            //        gv_client_billing1.HeaderRow.Cells[4].CssClass = "showGridColumn";
            //        gv_client_billing1.Columns[4].ItemStyle.CssClass = "showGridColumn";
            //    }

            //    bool makeVisible5 = false;
            //    if (e.Row.RowType == DataControlRowType.DataRow)
            //    {
            //        string val = e.Row.Cells[5].Text;

            //        if (val != "0")
            //        {
            //            makeVisible5 = true;
            //        }
            //    }
            //    if (makeVisible5)
            //    {
            //        gv_client_billing1.HeaderRow.Cells[5].CssClass = "showGridColumn";
            //        gv_client_billing1.Columns[5].ItemStyle.CssClass = "showGridColumn";
            //    }

            //    bool makeVisible6 = false;
            //    if (e.Row.RowType == DataControlRowType.DataRow)
            //    {
            //        string val = e.Row.Cells[6].Text;

            //        if (val != "0")
            //        {
            //            makeVisible6 = true;
            //        }
            //    }
            //    if (makeVisible6)
            //    {
            //        gv_client_billing1.HeaderRow.Cells[6].CssClass = "showGridColumn";
            //        gv_client_billing1.Columns[6].ItemStyle.CssClass = "showGridColumn";
            //    }

            //    bool makeVisible7 = false;
            //    if (e.Row.RowType == DataControlRowType.DataRow)
            //    {
            //        string val = e.Row.Cells[7].Text;

            //        if (val != "0")
            //        {
            //            makeVisible7 = true;
            //        }
            //    }
            //    if (makeVisible7)
            //    {
            //        gv_client_billing1.HeaderRow.Cells[7].CssClass = "showGridColumn";
            //        gv_client_billing1.Columns[7].ItemStyle.CssClass = "showGridColumn";
            //    }

            //    bool makeVisible8 = false;
            //    if (e.Row.RowType == DataControlRowType.DataRow)
            //    {
            //        string val = e.Row.Cells[8].Text;

            //        if (val != "0")
            //        {
            //            makeVisible8 = true;
            //        }
            //    }
            //    if (makeVisible8)
            //    {
            //        gv_client_billing1.HeaderRow.Cells[8].CssClass = "showGridColumn";
            //        gv_client_billing1.Columns[8].ItemStyle.CssClass = "showGridColumn";
            //    }
            //    bool makeVisible9 = false;
            //    if (e.Row.RowType == DataControlRowType.DataRow)
            //    {
            //        string val = e.Row.Cells[9].Text;

            //        if (val != "0")
            //        {
            //            makeVisible9 = true;
            //        }
            //    }
            //    if (makeVisible9)
            //    {
            //        gv_client_billing1.HeaderRow.Cells[9].CssClass = "showGridColumn";
            //        gv_client_billing1.Columns[9].ItemStyle.CssClass = "showGridColumn";
            //    }

            //    bool makeVisible10 = false;
            //    if (e.Row.RowType == DataControlRowType.DataRow)
            //    {
            //        string val = e.Row.Cells[10].Text;

            //        if (val != "0")
            //        {
            //            makeVisible10 = true;
            //        }
            //    }
            //    if (makeVisible10)
            //    {
            //        gv_client_billing1.HeaderRow.Cells[10].CssClass = "showGridColumn";
            //        gv_client_billing1.Columns[10].ItemStyle.CssClass = "showGridColumn";
            //    }

            //}
            //catch (Exception ex)
            //{
            //    string msg = ex.Message;
            //}
            
        }

       
    }
    protected void gv_actual_bills_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }

            

        }


    }
    protected void gv_client_billing_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_client_billing.UseAccessibleHeader = false;
            gv_client_billing.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }//vinod dont apply catch
    }
    protected void gv_client_billing1_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_client_billing1.UseAccessibleHeader = false;
            gv_client_billing1.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }//vinod dont apply catch
    }
    protected void gv_actual_bills_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_actual_bills.UseAccessibleHeader = false;
            gv_actual_bills.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }//vinod dont apply catch
    }
    protected void gv_billing_previous_status_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
        }
    }
    protected void gv_billing_status_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
        }
    }
    protected void gv_billing_previous_status_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_billing_previous_status.UseAccessibleHeader = false;
            gv_billing_previous_status.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }//vinod dont apply catch
    }
    protected void gv_billing_status_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_billing_status.UseAccessibleHeader = false;
            gv_billing_status.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }//vinod dont apply catch
    }
    //protected void billing_type1()
    //{
    //    billing_type.Items.Clear();
    //    System.Data.DataTable dt_item = new System.Data.DataTable();
    //    MySqlDataAdapter cmd_item = new MySqlDataAdapter("select distinct billing_id,billing_name from pay_client_billing_details  where pay_client_billing_details.client_code='" + ddl_client.SelectedValue + "'", d.con);


    //    d.con.Open();
    //    try
    //    {
    //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
    //        cmd_item.Fill(dt_item);
    //        if (dt_item.Rows.Count > 0)
    //        {
    //            billing_type.DataSource = dt_item;

    //            billing_type.DataValueField = dt_item.Columns[0].ToString();
    //            billing_type.DataTextField = dt_item.Columns[1].ToString();
    //            billing_type.DataBind();
    //        }
    //        dt_item.Dispose();
    //        d.con.Close();
    //        billing_type.Items.Insert(0, "Select");

    //    }
    //    catch (Exception ex) { throw ex; }
    //    finally
    //    {
    //        d.con.Close();
    //    }

    //}
    //protected void billing_type_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    display_ClientBilling();
    //}
    public void display_ClientBilling1()
    {

        try
        {

            Panel_billing_previous_status.Visible = true;
            gv_billing_previous_status.DataSource = null;
            gv_billing_previous_status.DataBind();
            d.con.Open();
            int month = int.Parse(txt_month_year.Text.Substring(0, 2));
            int year = int.Parse(txt_month_year.Text.Substring(3));
            int prev_month = month - 1;
            if (prev_month == 0)
            {
                prev_month = 12;
                year = year - 1;
            }
            string prev_month1 = prev_month.ToString();
            string year1 = year.ToString();
            // MySqlDataAdapter adp_grid = new MySqlDataAdapter("SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status', 'manpower' AS 'type' FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history ON pay_billing_unit_rate_history.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history.state_name = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 1 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','conveyance' AS 'type' FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Conveyance' AND month = '" + prev_month1 + "' AND year = '" + year1 + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 3 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Material' AS 'type' FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Material' AND  month = '" + prev_month1 + "' AND year = '" + year1 + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 2 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Deep Clean' AS 'type' FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'DeepClean' AND month = '" + prev_month1 + "' AND year = '" + year1 + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 4 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Pest Control' AS 'type' FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Pest Control' AND month = '" + prev_month1 + "' AND year = '" + year1 + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 5 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Arrears' AS 'type' FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history_arrears ON pay_billing_unit_rate_history_arrears.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history_arrears.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history_arrears.state_name = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 6 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,'' as zone,billing_wise,pay_client_billing_details.state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Machine Rental' AS 'type' FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_rental_machine ON pay_billing_rental_machine.client_code = pay_client_billing_details.client_code AND pay_billing_rental_machine.comp_code = pay_client_billing_details.comp_code AND pay_billing_rental_machine.state = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 7 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','R & M Service' AS 'type' FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_r_m ON pay_billing_r_m.client_code = pay_client_billing_details.client_code AND pay_billing_r_m.comp_code = pay_client_billing_details.comp_code AND pay_billing_r_m.state_name = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 8 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Administrative Expenses' AS 'type' FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_admini_expense ON pay_billing_admini_expense.client_code = pay_client_billing_details.client_code AND pay_billing_admini_expense.comp_code = pay_client_billing_details.comp_code AND pay_billing_admini_expense.state_name = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 9 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','OT Billing' AS 'type' FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history ON pay_billing_unit_rate_history.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history.state_name = pay_client_billing_details.state AND hdfc_type = 'ot_bill' AND month = '" + prev_month1 + "' AND year = '" + year1 + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 10 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Shiftwise Billing' AS 'type' FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_shiftwise ON pay_billing_shiftwise.client_code = pay_client_billing_details.client_code AND pay_billing_shiftwise.comp_code = pay_client_billing_details.comp_code AND pay_billing_shiftwise.state_name = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 11 GROUP BY state , invoice_no order by status", d.con);
           // MySqlDataAdapter adp_grid = new MySqlDataAdapter("SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status', 'manpower' AS 'type',remark_history FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history ON pay_billing_unit_rate_history.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history.state_name = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 1 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','conveyance' AS 'type',remark_history FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Conveyance' AND month = '" + prev_month1 + "' AND year = '" + year1 + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 3 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Material' AS 'type',remark_history FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Material' AND  month = '" + prev_month1 + "' AND year = '" + year1 + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 2 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Deep Clean' AS 'type',remark_history FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'DeepClean' AND month = '" + prev_month1 + "' AND year = '" + year1 + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 4 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Pest Control' AS 'type',remark_history FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Pest Control' AND month = '" + prev_month1 + "' AND year = '" + year1 + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 5 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Arrears' AS 'type',remark_history FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history_arrears ON pay_billing_unit_rate_history_arrears.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history_arrears.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history_arrears.state_name = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 6 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,'' as zone,billing_wise,pay_client_billing_details.state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Machine Rental' AS 'type',remark_history FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_rental_machine ON pay_billing_rental_machine.client_code = pay_client_billing_details.client_code AND pay_billing_rental_machine.comp_code = pay_client_billing_details.comp_code AND pay_billing_rental_machine.state = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 7 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','R & M Service' AS 'type',remark_history FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_r_m ON pay_billing_r_m.client_code = pay_client_billing_details.client_code AND pay_billing_r_m.comp_code = pay_client_billing_details.comp_code AND pay_billing_r_m.state_name = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 8 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Administrative Expenses' AS 'type',remark_history FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_admini_expense ON pay_billing_admini_expense.client_code = pay_client_billing_details.client_code AND pay_billing_admini_expense.comp_code = pay_client_billing_details.comp_code AND pay_billing_admini_expense.state_name = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 9 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','OT Billing' AS 'type',remark_history FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history ON pay_billing_unit_rate_history.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history.state_name = pay_client_billing_details.state AND hdfc_type = 'ot_bill' AND month = '" + prev_month1 + "' AND year = '" + year1 + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 10 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Shiftwise Billing' AS 'type',remark_history FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_shiftwise ON pay_billing_shiftwise.client_code = pay_client_billing_details.client_code AND pay_billing_shiftwise.comp_code = pay_client_billing_details.comp_code AND pay_billing_shiftwise.state_name = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 11 GROUP BY state , invoice_no order by status", d.con);

           // MySqlDataAdapter adp_grid = new MySqlDataAdapter("SELECT concat(pay_billing_unit_rate_history.month, '/',pay_billing_unit_rate_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status', 'manpower' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history ON pay_billing_unit_rate_history.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history.state_name = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "' LEFT OUTER JOIN pay_billing_remark_history ON pay_billing_unit_rate_history.client_code = pay_billing_remark_history.client_code AND pay_billing_unit_rate_history.comp_code = pay_billing_remark_history.comp_code AND pay_billing_unit_rate_history.state_name = pay_billing_remark_history.state_name AND pay_billing_unit_rate_history.month = pay_billing_remark_history.month AND pay_billing_unit_rate_history.year = pay_billing_remark_history.year AND pay_billing_unit_rate_history.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 1 GROUP BY state , invoice_no UNION SELECT concat(pay_billing_material_history.month, '/',pay_billing_material_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Material' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Material' AND  month = '" + prev_month1 + "' AND year = '" + year1 + "' LEFT OUTER JOIN pay_billing_remark_history ON pay_billing_material_history.client_code = pay_billing_remark_history.client_code AND pay_billing_material_history.comp_code = pay_billing_remark_history.comp_code AND pay_billing_material_history.state_name = pay_billing_remark_history.state_name AND pay_billing_material_history.month = pay_billing_remark_history.month and pay_billing_material_history.year = pay_billing_remark_history.year AND pay_billing_material_history.Id = pay_billing_remark_history.Id  AND Type = 'Material' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 2 GROUP BY state , invoice_no UNION SELECT concat(pay_billing_material_history.month, '/',pay_billing_material_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Conveyance' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Conveyance' AND  month = '" + prev_month1 + "' AND year = '" + year1 + "' LEFT OUTER JOIN pay_billing_remark_history ON pay_billing_material_history.client_code = pay_billing_remark_history.client_code AND pay_billing_material_history.comp_code = pay_billing_remark_history.comp_code AND pay_billing_material_history.state_name = pay_billing_remark_history.state_name AND pay_billing_material_history.month = pay_billing_remark_history.month and pay_billing_material_history.year = pay_billing_remark_history.year and pay_billing_material_history.Id = pay_billing_remark_history.Id AND Type = 'Material' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 2 GROUP BY state , invoice_no UNION SELECT concat(pay_billing_material_history.month, '/', pay_billing_material_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Deep Clean' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'DeepClean' AND month = '" + prev_month1 + "' AND year = '" + year1 + "' LEFT OUTER JOIN pay_billing_remark_history ON pay_billing_material_history.client_code = pay_billing_remark_history.client_code AND pay_billing_material_history.comp_code = pay_billing_remark_history.comp_code AND pay_billing_material_history.state_name = pay_billing_remark_history.state_name and pay_billing_material_history.month = pay_billing_remark_history.month and pay_billing_material_history.year = pay_billing_remark_history.year and pay_billing_material_history.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 4 GROUP BY state , invoice_no UNION SELECT concat(pay_billing_material_history.month, '/',pay_billing_material_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Pest Control' AS 'type' ,remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Pest Control' AND month = '" + prev_month1 + "' AND year = '" + year1 + "' LEFT OUTER JOIN pay_billing_remark_history ON pay_billing_material_history.client_code = pay_billing_remark_history.client_code AND pay_billing_material_history.comp_code = pay_billing_remark_history.comp_code AND pay_billing_material_history.state_name = pay_billing_remark_history.state_name and pay_billing_material_history.month = pay_billing_remark_history.month and pay_billing_material_history.year = pay_billing_remark_history.year and pay_billing_material_history.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 5 GROUP BY state , invoice_no UNION SELECT concat(pay_billing_unit_rate_history_arrears.month, '/',pay_billing_unit_rate_history_arrears.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Arrears' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history_arrears ON pay_billing_unit_rate_history_arrears.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history_arrears.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history_arrears.state_name = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "' LEFT OUTER JOIN pay_billing_remark_history ON pay_billing_unit_rate_history_arrears.client_code = pay_billing_remark_history.client_code AND pay_billing_unit_rate_history_arrears.comp_code = pay_billing_remark_history.comp_code AND pay_billing_unit_rate_history_arrears.state_name = pay_billing_remark_history.state_name  AND pay_billing_unit_rate_history_arrears.month = pay_billing_remark_history.month  AND pay_billing_unit_rate_history_arrears.year = pay_billing_remark_history.year AND pay_billing_unit_rate_history_arrears.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 6 GROUP BY state , invoice_no  UNION SELECT concat(pay_billing_rental_machine.month, '/',pay_billing_rental_machine.year) AS Month,billing_name,'' as zone,billing_wise,pay_client_billing_details.state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Machine Rental' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_rental_machine ON pay_billing_rental_machine.client_code = pay_client_billing_details.client_code AND pay_billing_rental_machine.comp_code = pay_client_billing_details.comp_code AND pay_billing_rental_machine.state = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "' LEFT OUTER JOIN pay_billing_remark_history ON pay_billing_rental_machine.client_code = pay_billing_remark_history.client_code AND pay_billing_rental_machine.comp_code = pay_billing_remark_history.comp_code AND pay_billing_rental_machine.state = pay_billing_remark_history.state_name AND pay_billing_rental_machine.month = pay_billing_remark_history.month  AND pay_billing_rental_machine.year = pay_billing_remark_history.year AND pay_billing_rental_machine.Id = pay_billing_remark_history.Id  WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 7 GROUP BY state , invoice_no  UNION SELECT concat(pay_billing_r_m.month, '/',pay_billing_r_m.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','R & M Service' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_r_m ON pay_billing_r_m.client_code = pay_client_billing_details.client_code AND pay_billing_r_m.comp_code = pay_client_billing_details.comp_code AND pay_billing_r_m.state_name = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "' LEFT OUTER JOIN pay_billing_remark_history ON pay_billing_r_m.client_code = pay_billing_remark_history.client_code AND pay_billing_r_m.comp_code = pay_billing_remark_history.comp_code AND pay_billing_r_m.state_name = pay_billing_remark_history.state_name   AND pay_billing_r_m.month = pay_billing_remark_history.month AND pay_billing_r_m.year = pay_billing_remark_history.year AND pay_billing_r_m.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 8 GROUP BY state , invoice_no            UNION SELECT concat(pay_billing_admini_expense.month, '/',pay_billing_admini_expense.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Administrative Expenses' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_admini_expense ON pay_billing_admini_expense.client_code = pay_client_billing_details.client_code AND pay_billing_admini_expense.comp_code = pay_client_billing_details.comp_code AND pay_billing_admini_expense.state_name = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "'  LEFT OUTER JOIN pay_billing_remark_history ON pay_billing_admini_expense.client_code = pay_billing_remark_history.client_code AND pay_billing_admini_expense.comp_code = pay_billing_remark_history.comp_code AND pay_billing_admini_expense.state_name = pay_billing_remark_history.state_name AND pay_billing_admini_expense.month = pay_billing_remark_history.month AND pay_billing_admini_expense.year = pay_billing_remark_history.year and pay_billing_admini_expense.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 9 GROUP BY state , invoice_no UNION SELECT concat(pay_billing_unit_rate_history.month, '/',pay_billing_unit_rate_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','OT Billing' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history ON pay_billing_unit_rate_history.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history.state_name = pay_client_billing_details.state AND hdfc_type = 'ot_bill' AND month = '" + prev_month1 + "' AND year = '" + year1 + "' LEFT OUTER JOIN pay_billing_remark_history ON pay_billing_unit_rate_history.client_code = pay_billing_remark_history.client_code AND pay_billing_unit_rate_history.comp_code = pay_billing_remark_history.comp_code AND pay_billing_unit_rate_history.state_name = pay_billing_remark_history.state_name  AND pay_billing_unit_rate_history.month = pay_billing_remark_history.month  AND pay_billing_unit_rate_history.year = pay_billing_remark_history.year WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 10 GROUP BY state,invoice_no UNION SELECT concat(pay_billing_shiftwise.month, '/',pay_billing_shiftwise.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Shiftwise Billing' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_shiftwise ON pay_billing_shiftwise.client_code = pay_client_billing_details.client_code AND pay_billing_shiftwise.comp_code = pay_client_billing_details.comp_code AND pay_billing_shiftwise.state_name = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "' LEFT OUTER JOIN pay_billing_remark_history ON pay_billing_shiftwise.client_code = pay_billing_remark_history.client_code AND pay_billing_shiftwise.comp_code = pay_billing_remark_history.comp_code AND pay_billing_shiftwise.state_name = pay_billing_remark_history.state_name AND pay_billing_shiftwise.month = pay_billing_remark_history.month AND pay_billing_shiftwise.year = pay_billing_remark_history.year AND pay_billing_shiftwise.Id = pay_billing_remark_history.Id  WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 11 GROUP BY state , invoice_no order by status", d.con);
            MySqlDataAdapter adp_grid = new MySqlDataAdapter("SELECT concat(pay_billing_unit_rate_history.month, '/',pay_billing_unit_rate_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status', 'manpower' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history ON pay_billing_unit_rate_history.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history.state_name = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "' LEFT OUTER JOIN pay_billing_remark_history ON pay_client_billing_details.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 1 GROUP BY state , invoice_no UNION SELECT concat(pay_billing_material_history.month, '/',pay_billing_material_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Material' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Material' AND  month = '" + prev_month1 + "' AND year = '" + year1 + "' LEFT OUTER JOIN pay_billing_remark_history ON  pay_client_billing_details.Id = pay_billing_remark_history.Id  AND Type = 'Material' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 2 GROUP BY state , invoice_no UNION SELECT concat(pay_billing_material_history.month, '/',pay_billing_material_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Conveyance' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Conveyance' AND  month = '" + prev_month1 + "' AND year = '" + year1 + "' LEFT OUTER JOIN pay_billing_remark_history ON  pay_client_billing_details.Id = pay_billing_remark_history.Id AND Type = 'Material' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 2 GROUP BY state , invoice_no UNION SELECT concat(pay_billing_material_history.month, '/', pay_billing_material_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Deep Clean' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'DeepClean' AND month = '" + prev_month1 + "' AND year = '" + year1 + "' LEFT OUTER JOIN pay_billing_remark_history ON  pay_client_billing_details.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 4 GROUP BY state , invoice_no UNION SELECT concat(pay_billing_material_history.month, '/',pay_billing_material_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Pest Control' AS 'type' ,remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Pest Control' AND month = '" + prev_month1 + "' AND year = '" + year1 + "' LEFT OUTER JOIN pay_billing_remark_history ON  pay_client_billing_details.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 5 GROUP BY state , invoice_no UNION SELECT concat(pay_billing_unit_rate_history_arrears.month, '/',pay_billing_unit_rate_history_arrears.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Arrears' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history_arrears ON pay_billing_unit_rate_history_arrears.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history_arrears.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history_arrears.state_name = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "' LEFT OUTER JOIN pay_billing_remark_history on pay_client_billing_details.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 6 GROUP BY state , invoice_no  UNION SELECT concat(pay_billing_rental_machine.month, '/',pay_billing_rental_machine.year) AS Month,billing_name,'' as zone,billing_wise,pay_client_billing_details.state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Machine Rental' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_rental_machine ON pay_billing_rental_machine.client_code = pay_client_billing_details.client_code AND pay_billing_rental_machine.comp_code = pay_client_billing_details.comp_code AND pay_billing_rental_machine.state = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "' LEFT OUTER JOIN pay_billing_remark_history ON  pay_client_billing_details.Id = pay_billing_remark_history.Id  WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 7 GROUP BY state , invoice_no  UNION SELECT concat(pay_billing_r_m.month, '/',pay_billing_r_m.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','R & M Service' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_r_m ON pay_billing_r_m.client_code = pay_client_billing_details.client_code AND pay_billing_r_m.comp_code = pay_client_billing_details.comp_code AND pay_billing_r_m.state_name = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "' LEFT OUTER JOIN pay_billing_remark_history ON  pay_client_billing_details.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 8 GROUP BY state , invoice_no            UNION SELECT concat(pay_billing_admini_expense.month, '/',pay_billing_admini_expense.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Administrative Expenses' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_admini_expense ON pay_billing_admini_expense.client_code = pay_client_billing_details.client_code AND pay_billing_admini_expense.comp_code = pay_client_billing_details.comp_code AND pay_billing_admini_expense.state_name = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "'  LEFT OUTER JOIN pay_billing_remark_history ON pay_client_billing_details.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 9 GROUP BY state , invoice_no UNION SELECT concat(pay_billing_unit_rate_history.month, '/',pay_billing_unit_rate_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','OT Billing' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history ON pay_billing_unit_rate_history.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history.state_name = pay_client_billing_details.state AND hdfc_type = 'ot_bill' AND month = '" + prev_month1 + "' AND year = '" + year1 + "' LEFT OUTER JOIN pay_billing_remark_history ON  pay_client_billing_details.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 10 GROUP BY state,invoice_no UNION SELECT concat(pay_billing_shiftwise.month, '/',pay_billing_shiftwise.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Shiftwise Billing' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_shiftwise ON pay_billing_shiftwise.client_code = pay_client_billing_details.client_code AND pay_billing_shiftwise.comp_code = pay_client_billing_details.comp_code AND pay_billing_shiftwise.state_name = pay_client_billing_details.state AND month = '" + prev_month1 + "' AND year = '" + year1 + "' LEFT OUTER JOIN pay_billing_remark_history ON pay_client_billing_details.Id = pay_billing_remark_history.Id  WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 11 GROUP BY state , invoice_no order by status", d.con);
            DataSet ds = new DataSet();
            adp_grid.Fill(ds);
            gv_billing_previous_status.DataSource = ds;
            gv_billing_previous_status.DataBind();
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
    public void display_ClientBilling()
    {

        try
        {
            panel_billing_status.Visible = true;
            gv_billing_status.DataSource = null;
            gv_billing_status.DataBind();
            d.con.Open();
            // MySqlDataAdapter adp_grid = new MySqlDataAdapter("SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status', 'manpower' AS 'type' FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history ON pay_billing_unit_rate_history.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history.state_name = pay_client_billing_details.state AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 1  GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Material' AS 'type' FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Material' AND  month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 2 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','conveyance' AS 'type' FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Conveyance' AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 3 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Deep Clean' AS 'type' FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'DeepClean' AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 4 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Pest Control' AS 'type' FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Pest Control' AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 5 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Arrears' AS 'type' FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history_arrears ON pay_billing_unit_rate_history_arrears.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history_arrears.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history_arrears.state_name = pay_client_billing_details.state AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 6 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,'' as zone,billing_wise,pay_client_billing_details.state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Machine Rental' AS 'type' FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_rental_machine ON pay_billing_rental_machine.client_code = pay_client_billing_details.client_code AND pay_billing_rental_machine.comp_code = pay_client_billing_details.comp_code AND pay_billing_rental_machine.state = pay_client_billing_details.state AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 7 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','R & M Service' AS 'type' FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_r_m ON pay_billing_r_m.client_code = pay_client_billing_details.client_code AND pay_billing_r_m.comp_code = pay_client_billing_details.comp_code AND pay_billing_r_m.state_name = pay_client_billing_details.state AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 8 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Administrative Expenses' AS 'type' FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_admini_expense ON pay_billing_admini_expense.client_code = pay_client_billing_details.client_code AND pay_billing_admini_expense.comp_code = pay_client_billing_details.comp_code AND pay_billing_admini_expense.state_name = pay_client_billing_details.state AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 9 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','OT Billing' AS 'type' FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history ON pay_billing_unit_rate_history.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history.state_name = pay_client_billing_details.state AND hdfc_type = 'ot_bill' AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 10 GROUP BY state , invoice_no UNION SELECT concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Shiftwise Billing' AS 'type' FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_shiftwise ON pay_billing_shiftwise.client_code = pay_client_billing_details.client_code AND pay_billing_shiftwise.comp_code = pay_client_billing_details.comp_code AND pay_billing_shiftwise.state_name = pay_client_billing_details.state AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 11 GROUP BY state , invoice_no order by status", d.con);
            //MySqlDataAdapter adp_grid = new MySqlDataAdapter("SELECT pay_client_billing_details.Id, concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status', 'manpower' AS 'type' ,remark_history FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history ON pay_billing_unit_rate_history.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history.state_name = pay_client_billing_details.state AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 1  GROUP BY state , invoice_no UNION SELECT pay_client_billing_details.Id,concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Material' AS 'type', remark_history FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Material' AND  month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 2 GROUP BY state ,invoice_no UNION SELECT pay_client_billing_details.Id,concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status', 'conveyance' AS 'type',remark_history FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Conveyance' AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 3 GROUP BY state , invoice_no UNION SELECT pay_client_billing_details.Id,concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Deep Clean' AS 'type',remark_history FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'DeepClean' AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 4 GROUP BY state , invoice_no UNION SELECT pay_client_billing_details.Id,concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Pest Control' AS 'type',remark_history FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Pest Control' AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 5 GROUP BY state , invoice_no UNION SELECT pay_client_billing_details.Id,concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Arrears' AS 'type',remark_history FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history_arrears ON pay_billing_unit_rate_history_arrears.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history_arrears.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history_arrears.state_name = pay_client_billing_details.state AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 6 GROUP BY state , invoice_no UNION SELECT pay_client_billing_details.Id, concat(month, '/', year) AS Month,billing_name,'' as zone,billing_wise,pay_client_billing_details.state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Machine Rental' AS 'type',remark_history FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_rental_machine ON pay_billing_rental_machine.client_code = pay_client_billing_details.client_code AND pay_billing_rental_machine.comp_code = pay_client_billing_details.comp_code AND pay_billing_rental_machine.state = pay_client_billing_details.state AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 7 GROUP BY state , invoice_no UNION SELECT pay_client_billing_details.Id,concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','R & M Service' AS 'type',remark_history FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_r_m ON pay_billing_r_m.client_code = pay_client_billing_details.client_code AND pay_billing_r_m.comp_code = pay_client_billing_details.comp_code AND pay_billing_r_m.state_name = pay_client_billing_details.state AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 8 GROUP BY state , invoice_no UNION SELECT pay_client_billing_details.Id,concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Administrative Expenses' AS 'type',remark_history FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_admini_expense ON pay_billing_admini_expense.client_code = pay_client_billing_details.client_code AND pay_billing_admini_expense.comp_code = pay_client_billing_details.comp_code AND pay_billing_admini_expense.state_name = pay_client_billing_details.state AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 9 GROUP BY state , invoice_no UNION SELECT pay_client_billing_details.Id,concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','OT Billing' AS 'type',remark_history FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history ON pay_billing_unit_rate_history.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history.state_name = pay_client_billing_details.state AND hdfc_type = 'ot_bill' AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 10 GROUP BY state , invoice_no UNION SELECT pay_client_billing_details.Id,concat(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Shiftwise Billing' AS 'type',remark_history FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_shiftwise ON pay_billing_shiftwise.client_code = pay_client_billing_details.client_code AND pay_billing_shiftwise.comp_code = pay_client_billing_details.comp_code AND pay_billing_shiftwise.state_name = pay_client_billing_details.state AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 11 GROUP BY state , invoice_no order by status", d.con);
           // MySqlDataAdapter adp_grid = new MySqlDataAdapter("SELECT pay_client_billing_details.Id,concat(pay_billing_unit_rate_history.month, '/',pay_billing_unit_rate_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status', 'manpower' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history ON pay_billing_unit_rate_history.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history.state_name = pay_client_billing_details.state AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' LEFT OUTER JOIN pay_billing_remark_history ON pay_billing_unit_rate_history.client_code = pay_billing_remark_history.client_code AND pay_billing_unit_rate_history.comp_code = pay_billing_remark_history.comp_code AND pay_billing_unit_rate_history.state_name = pay_billing_remark_history.state_name AND pay_billing_unit_rate_history.month = pay_billing_remark_history.month AND pay_billing_unit_rate_history.year = pay_billing_remark_history.year AND pay_billing_unit_rate_history.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 1 GROUP BY state , invoice_no UNION SELECT pay_client_billing_details.Id,concat(pay_billing_material_history.month, '/',pay_billing_material_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Material' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Material'  LEFT OUTER JOIN pay_billing_remark_history ON pay_billing_material_history.client_code = pay_billing_remark_history.client_code AND pay_billing_material_history.comp_code = pay_billing_remark_history.comp_code AND pay_billing_material_history.state_name = pay_billing_remark_history.state_name AND pay_billing_material_history.month = pay_billing_remark_history.month and pay_billing_material_history.year = pay_billing_remark_history.year AND pay_billing_material_history.Id = pay_billing_remark_history.Id  AND Type = 'Material' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 2 GROUP BY state , invoice_no UNION SELECT pay_client_billing_details.Id,concat(pay_billing_material_history.month, '/',pay_billing_material_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Conveyance' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Conveyance' AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' LEFT OUTER JOIN pay_billing_remark_history ON pay_billing_material_history.client_code = pay_billing_remark_history.client_code AND pay_billing_material_history.comp_code = pay_billing_remark_history.comp_code AND pay_billing_material_history.state_name = pay_billing_remark_history.state_name AND pay_billing_material_history.month = pay_billing_remark_history.month and pay_billing_material_history.year = pay_billing_remark_history.year and pay_billing_material_history.Id = pay_billing_remark_history.Id AND Type = 'Material' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 2 GROUP BY state , invoice_no UNION SELECT pay_client_billing_details.Id,concat(pay_billing_material_history.month, '/', pay_billing_material_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Deep Clean' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'DeepClean' AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' LEFT OUTER JOIN pay_billing_remark_history ON pay_billing_material_history.client_code = pay_billing_remark_history.client_code AND pay_billing_material_history.comp_code = pay_billing_remark_history.comp_code AND pay_billing_material_history.state_name = pay_billing_remark_history.state_name and pay_billing_material_history.month = pay_billing_remark_history.month and pay_billing_material_history.year = pay_billing_remark_history.year and pay_billing_material_history.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 4 GROUP BY state , invoice_no UNION SELECT pay_client_billing_details.Id,concat(pay_billing_material_history.month, '/',pay_billing_material_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Pest Control' AS 'type' ,remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Pest Control' AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' LEFT OUTER JOIN pay_billing_remark_history ON pay_billing_material_history.client_code = pay_billing_remark_history.client_code AND pay_billing_material_history.comp_code = pay_billing_remark_history.comp_code AND pay_billing_material_history.state_name = pay_billing_remark_history.state_name and pay_billing_material_history.month = pay_billing_remark_history.month and pay_billing_material_history.year = pay_billing_remark_history.year and pay_billing_material_history.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 5 GROUP BY state , invoice_no UNION SELECT pay_client_billing_details.Id,concat(pay_billing_unit_rate_history_arrears.month, '/',pay_billing_unit_rate_history_arrears.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Arrears' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history_arrears ON pay_billing_unit_rate_history_arrears.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history_arrears.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history_arrears.state_name = pay_client_billing_details.state AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' LEFT OUTER JOIN pay_billing_remark_history ON pay_billing_unit_rate_history_arrears.client_code = pay_billing_remark_history.client_code AND pay_billing_unit_rate_history_arrears.comp_code = pay_billing_remark_history.comp_code AND pay_billing_unit_rate_history_arrears.state_name = pay_billing_remark_history.state_name  AND pay_billing_unit_rate_history_arrears.month = pay_billing_remark_history.month  AND pay_billing_unit_rate_history_arrears.year = pay_billing_remark_history.year AND pay_billing_unit_rate_history_arrears.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 6 GROUP BY state , invoice_no  UNION SELECT pay_client_billing_details.Id,concat(pay_billing_rental_machine.month, '/',pay_billing_rental_machine.year) AS Month,billing_name,'' as zone,billing_wise,pay_client_billing_details.state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Machine Rental' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_rental_machine ON pay_billing_rental_machine.client_code = pay_client_billing_details.client_code AND pay_billing_rental_machine.comp_code = pay_client_billing_details.comp_code AND pay_billing_rental_machine.state = pay_client_billing_details.state AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' LEFT OUTER JOIN pay_billing_remark_history ON pay_billing_rental_machine.client_code = pay_billing_remark_history.client_code AND pay_billing_rental_machine.comp_code = pay_billing_remark_history.comp_code AND pay_billing_rental_machine.state = pay_billing_remark_history.state_name AND pay_billing_rental_machine.month = pay_billing_remark_history.month  AND pay_billing_rental_machine.year = pay_billing_remark_history.year AND pay_billing_rental_machine.Id = pay_billing_remark_history.Id  WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 7 GROUP BY state , invoice_no  UNION SELECT pay_client_billing_details.Id,concat(pay_billing_r_m.month, '/',pay_billing_r_m.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','R & M Service' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_r_m ON pay_billing_r_m.client_code = pay_client_billing_details.client_code AND pay_billing_r_m.comp_code = pay_client_billing_details.comp_code AND pay_billing_r_m.state_name = pay_client_billing_details.state AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' LEFT OUTER JOIN pay_billing_remark_history ON pay_billing_r_m.client_code = pay_billing_remark_history.client_code AND pay_billing_r_m.comp_code = pay_billing_remark_history.comp_code AND pay_billing_r_m.state_name = pay_billing_remark_history.state_name   AND pay_billing_r_m.month = pay_billing_remark_history.month AND pay_billing_r_m.year = pay_billing_remark_history.year AND pay_billing_r_m.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 8 GROUP BY state , invoice_no            UNION SELECT pay_client_billing_details.Id,concat(pay_billing_admini_expense.month, '/',pay_billing_admini_expense.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Administrative Expenses' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_admini_expense ON pay_billing_admini_expense.client_code = pay_client_billing_details.client_code AND pay_billing_admini_expense.comp_code = pay_client_billing_details.comp_code AND pay_billing_admini_expense.state_name = pay_client_billing_details.state AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "'  LEFT OUTER JOIN pay_billing_remark_history ON pay_billing_admini_expense.client_code = pay_billing_remark_history.client_code AND pay_billing_admini_expense.comp_code = pay_billing_remark_history.comp_code AND pay_billing_admini_expense.state_name = pay_billing_remark_history.state_name AND pay_billing_admini_expense.month = pay_billing_remark_history.month AND pay_billing_admini_expense.year = pay_billing_remark_history.year and pay_billing_admini_expense.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 9 GROUP BY state , invoice_no UNION SELECT pay_client_billing_details.Id,concat(pay_billing_unit_rate_history.month, '/',pay_billing_unit_rate_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','OT Billing' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history ON pay_billing_unit_rate_history.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history.state_name = pay_client_billing_details.state AND hdfc_type = 'ot_bill' AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' LEFT OUTER JOIN pay_billing_remark_history ON pay_billing_unit_rate_history.client_code = pay_billing_remark_history.client_code AND pay_billing_unit_rate_history.comp_code = pay_billing_remark_history.comp_code AND pay_billing_unit_rate_history.state_name = pay_billing_remark_history.state_name  AND pay_billing_unit_rate_history.month = pay_billing_remark_history.month  AND pay_billing_unit_rate_history.year = pay_billing_remark_history.year WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 10 GROUP BY state,invoice_no UNION SELECT pay_client_billing_details.Id,concat(pay_billing_shiftwise.month, '/',pay_billing_shiftwise.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Shiftwise Billing' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_shiftwise ON pay_billing_shiftwise.client_code = pay_client_billing_details.client_code AND pay_billing_shiftwise.comp_code = pay_client_billing_details.comp_code AND pay_billing_shiftwise.state_name = pay_client_billing_details.state  LEFT OUTER JOIN pay_billing_remark_history ON pay_billing_shiftwise.client_code = pay_billing_remark_history.client_code AND pay_billing_shiftwise.comp_code = pay_billing_remark_history.comp_code AND pay_billing_shiftwise.state_name = pay_billing_remark_history.state_name AND pay_billing_shiftwise.month = pay_billing_remark_history.month AND pay_billing_shiftwise.year = pay_billing_remark_history.year AND pay_billing_shiftwise.Id = pay_billing_remark_history.Id  WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 11 GROUP BY state , invoice_no order by status", d.con);
            MySqlDataAdapter adp_grid = new MySqlDataAdapter("SELECT pay_client_billing_details.Id,concat(pay_billing_unit_rate_history.month, '/',pay_billing_unit_rate_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status', 'manpower' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history ON pay_billing_unit_rate_history.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history.state_name = pay_client_billing_details.state AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' LEFT OUTER JOIN pay_billing_remark_history ON  pay_client_billing_details.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 1 GROUP BY state , invoice_no UNION SELECT pay_client_billing_details.Id,concat(pay_billing_material_history.month, '/',pay_billing_material_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Material' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Material'  LEFT OUTER JOIN pay_billing_remark_history ON  pay_client_billing_details.Id = pay_billing_remark_history.Id  AND Type = 'Material' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 2 GROUP BY state , invoice_no UNION SELECT pay_client_billing_details.Id,concat(pay_billing_material_history.month, '/',pay_billing_material_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Conveyance' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Conveyance' AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' LEFT OUTER JOIN pay_billing_remark_history ON  pay_client_billing_details.Id = pay_billing_remark_history.Id AND Type = 'Material' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 2 GROUP BY state , invoice_no UNION SELECT pay_client_billing_details.Id,concat(pay_billing_material_history.month, '/', pay_billing_material_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Deep Clean' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'DeepClean' AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' LEFT OUTER JOIN pay_billing_remark_history ON  pay_client_billing_details.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 4 GROUP BY state , invoice_no UNION SELECT pay_client_billing_details.Id,concat(pay_billing_material_history.month, '/',pay_billing_material_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Pest Control' AS 'type' ,remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Pest Control' AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' LEFT OUTER JOIN pay_billing_remark_history ON  pay_client_billing_details.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 5 GROUP BY state , invoice_no UNION SELECT pay_client_billing_details.Id,concat(pay_billing_unit_rate_history_arrears.month, '/',pay_billing_unit_rate_history_arrears.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Arrears' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history_arrears ON pay_billing_unit_rate_history_arrears.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history_arrears.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history_arrears.state_name = pay_client_billing_details.state AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' LEFT OUTER JOIN pay_billing_remark_history ON  pay_client_billing_details.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 6 GROUP BY state , invoice_no  UNION SELECT pay_client_billing_details.Id,concat(pay_billing_rental_machine.month, '/',pay_billing_rental_machine.year) AS Month,billing_name,'' as zone,billing_wise,pay_client_billing_details.state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Machine Rental' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_rental_machine ON pay_billing_rental_machine.client_code = pay_client_billing_details.client_code AND pay_billing_rental_machine.comp_code = pay_client_billing_details.comp_code AND pay_billing_rental_machine.state = pay_client_billing_details.state AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' LEFT OUTER JOIN pay_billing_remark_history ON  pay_client_billing_details.Id = pay_billing_remark_history.Id  WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 7 GROUP BY state , invoice_no  UNION SELECT pay_client_billing_details.Id,concat(pay_billing_r_m.month, '/',pay_billing_r_m.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','R & M Service' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_r_m ON pay_billing_r_m.client_code = pay_client_billing_details.client_code AND pay_billing_r_m.comp_code = pay_client_billing_details.comp_code AND pay_billing_r_m.state_name = pay_client_billing_details.state AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' LEFT OUTER JOIN pay_billing_remark_history ON  pay_client_billing_details.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 8 GROUP BY state , invoice_no            UNION SELECT pay_client_billing_details.Id,concat(pay_billing_admini_expense.month, '/',pay_billing_admini_expense.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Administrative Expenses' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_admini_expense ON pay_billing_admini_expense.client_code = pay_client_billing_details.client_code AND pay_billing_admini_expense.comp_code = pay_client_billing_details.comp_code AND pay_billing_admini_expense.state_name = pay_client_billing_details.state AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "'  LEFT OUTER JOIN pay_billing_remark_history ON  pay_client_billing_details.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 9 GROUP BY state , invoice_no UNION SELECT pay_client_billing_details.Id,concat(pay_billing_unit_rate_history.month, '/',pay_billing_unit_rate_history.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','OT Billing' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_unit_rate_history ON pay_billing_unit_rate_history.client_code = pay_client_billing_details.client_code AND pay_billing_unit_rate_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history.state_name = pay_client_billing_details.state AND hdfc_type = 'ot_bill' AND month = '" + txt_month_year.Text.Substring(0, 2) + "' AND year = '" + txt_month_year.Text.Substring(3) + "' LEFT OUTER JOIN pay_billing_remark_history ON  pay_client_billing_details.Id = pay_billing_remark_history.Id WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 10 GROUP BY state,invoice_no UNION SELECT pay_client_billing_details.Id,concat(pay_billing_shiftwise.month, '/',pay_billing_shiftwise.year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Shiftwise Billing' AS 'type',remark,remark_by FROM pay_client_billing_details LEFT OUTER JOIN pay_billing_shiftwise ON pay_billing_shiftwise.client_code = pay_client_billing_details.client_code AND pay_billing_shiftwise.comp_code = pay_client_billing_details.comp_code AND pay_billing_shiftwise.state_name = pay_client_billing_details.state  LEFT OUTER JOIN pay_billing_remark_history ON  pay_billing_shiftwise.Id = pay_billing_remark_history.Id  WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client.SelectedValue + "' AND billing_id = 11 GROUP BY state , invoice_no order by status", d.con);
            DataSet ds = new DataSet();

            adp_grid.Fill(ds);
            gv_billing_status.DataSource = ds;
            gv_billing_status.DataBind();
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
    public void display_actal_bills()
    {

        try
        {
            Panel4.Visible = true;
            Panel5.Visible = true;
            gv_actual_bills.DataSource = null;
            gv_actual_bills.DataBind();
            d.con.Open();
            MySqlDataAdapter adp_grid = new MySqlDataAdapter("SELECT CONCAT(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no, (CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status', 'manpower' AS 'type' FROM pay_client_billing_details INNER JOIN pay_billing_unit_rate_history ON pay_billing_unit_rate_history.client_code  = pay_client_billing_details.client_code AND pay_billing_unit_rate_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_unit_rate_history.state_name = pay_client_billing_details.state AND month = '" + txt_month_year1.Text.Substring(0, 2) + "' AND year = '" + txt_month_year1.Text.Substring(3) + "'  WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client1.SelectedValue + "' AND billing_id = 1 GROUP BY state ,  invoice_no UNION SELECT CONCAT(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,  (CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Material' AS 'type'   FROM pay_client_billing_details INNER JOIN pay_billing_material_history ON pay_billing_material_history.client_code   = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code   AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Material' AND month = '" + txt_month_year1.Text.Substring(0, 2) + "' AND year = '" + txt_month_year1.Text.Substring(3) + "'  WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client1.SelectedValue + "' AND billing_id = 2 GROUP BY state ,  invoice_no UNION SELECT CONCAT(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,  (CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','conveyance' AS 'type'  FROM pay_client_billing_details INNER JOIN pay_billing_material_history ON pay_billing_material_history.client_code =  pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND  pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Conveyance' AND month = '" + txt_month_year1.Text.Substring(0, 2) + "' AND year = '" + txt_month_year1.Text.Substring(3) + "'  WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client1.SelectedValue + "' AND billing_id = 3 GROUP BY state ,  invoice_no UNION SELECT CONCAT(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN   'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Deep Clean' AS 'type' FROM pay_client_billing_details  INNER JOIN pay_billing_material_history ON pay_billing_material_history.client_code = pay_client_billing_details.client_code AND   pay_billing_material_history.comp_code = pay_client_billing_details.comp_code AND pay_billing_material_history.state_name  = pay_client_billing_details.state AND Type = 'DeepClean' AND month = '" + txt_month_year1.Text.Substring(0, 2) + "' AND year = '" + txt_month_year1.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code   = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client1.SelectedValue + "' AND billing_id = 4 GROUP BY state , invoice_no  UNION SELECT CONCAT(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,  (CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Pest Control' AS 'type'  FROM pay_client_billing_details INNER JOIN pay_billing_material_history ON pay_billing_material_history.client_code  = pay_client_billing_details.client_code AND pay_billing_material_history.comp_code = pay_client_billing_details.comp_code   AND pay_billing_material_history.state_name = pay_client_billing_details.state AND Type = 'Pest Control' AND month = '" + txt_month_year1.Text.Substring(0, 2) + "'   AND year = '" + txt_month_year1.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client1.SelectedValue + "' AND billing_id = 5  GROUP BY state , invoice_no UNION SELECT CONCAT(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,  (CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Arrears' AS 'type'   FROM pay_client_billing_details INNER JOIN pay_billing_unit_rate_history_arrears ON pay_billing_unit_rate_history_arrears.client_code   = pay_client_billing_details.client_code AND pay_billing_unit_rate_history_arrears.comp_code = pay_client_billing_details.comp_code AND  pay_billing_unit_rate_history_arrears.state_name = pay_client_billing_details.state AND month = '" + txt_month_year1.Text.Substring(0, 2) + "' AND year = '" + txt_month_year1.Text.Substring(3) + "' WHERE   pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client1.SelectedValue + "' AND billing_id = 6 GROUP BY state ,   invoice_no UNION SELECT CONCAT(month, '/', year) AS Month,billing_name,'' AS zone,billing_wise,pay_client_billing_details.state,  invoice_no,(CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Machine Rental' AS  'type' FROM pay_client_billing_details INNER JOIN pay_billing_rental_machine ON pay_billing_rental_machine.client_code =   pay_client_billing_details.client_code AND pay_billing_rental_machine.comp_code = pay_client_billing_details.comp_code AND   pay_billing_rental_machine.state = pay_client_billing_details.state AND month = '" + txt_month_year1.Text.Substring(0, 2) + "' AND year = '" + txt_month_year1.Text.Substring(3) + "' WHERE   pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client1.SelectedValue + "' AND billing_id = 7 GROUP BY state ,  invoice_no UNION SELECT CONCAT(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN   'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','R & M Service' AS 'type' FROM pay_client_billing_details  INNER JOIN pay_billing_r_m ON pay_billing_r_m.client_code = pay_client_billing_details.client_code AND pay_billing_r_m.comp_code =  pay_client_billing_details.comp_code AND pay_billing_r_m.state_name = pay_client_billing_details.state AND month = '" + txt_month_year1.Text.Substring(0, 2) + "' AND year = '" + txt_month_year1.Text.Substring(3) + "'   WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client1.SelectedValue + "' AND billing_id = 8 GROUP BY state ,  invoice_no UNION SELECT CONCAT(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0 THEN   'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Administrative Expenses' AS 'type'  FROM pay_client_billing_details INNER JOIN pay_billing_admini_expense ON pay_billing_admini_expense.client_code =  pay_client_billing_details.client_code AND pay_billing_admini_expense.comp_code = pay_client_billing_details.comp_code AND  pay_billing_admini_expense.state_name = pay_client_billing_details.state AND month = '" + txt_month_year1.Text.Substring(0, 2) + "' AND year = '" + txt_month_year1.Text.Substring(3) + "'   WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client1.SelectedValue + "' AND  billing_id = 9 GROUP BY state , invoice_no UNION SELECT CONCAT(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,  (CASE WHEN invoice_flag = 0 THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','OT Billing' AS 'type'   FROM pay_client_billing_details INNER JOIN pay_billing_unit_rate_history ON pay_billing_unit_rate_history.client_code =   pay_client_billing_details.client_code AND pay_billing_unit_rate_history.comp_code = pay_client_billing_details.comp_code AND  pay_billing_unit_rate_history.state_name = pay_client_billing_details.state AND hdfc_type = 'ot_bill' AND month = '" + txt_month_year1.Text.Substring(0, 2) + "' AND year = '" + txt_month_year1.Text.Substring(3) + "'  WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client1.SelectedValue + "' AND billing_id = 10 GROUP BY state ,  invoice_no UNION SELECT CONCAT(month, '/', year) AS Month,billing_name,zone,billing_wise,state,invoice_no,(CASE WHEN invoice_flag = 0  THEN 'Pending' WHEN invoice_flag = 1 THEN 'Final' ELSE 'Pending' END) AS 'status','Shiftwise Billing' AS 'type' FROM pay_client_billing_details   INNER JOIN pay_billing_shiftwise ON pay_billing_shiftwise.client_code = pay_client_billing_details.client_code AND  pay_billing_shiftwise.comp_code = pay_client_billing_details.comp_code AND pay_billing_shiftwise.state_name = pay_client_billing_details.state   AND month = '" + txt_month_year1.Text.Substring(0, 2) + "' AND year = '" + txt_month_year1.Text.Substring(3) + "' WHERE pay_client_billing_details.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_billing_details.client_code = '" + ddl_client1.SelectedValue + "' AND  billing_id = 11 GROUP BY state , invoice_no ORDER BY status", d.con);
            DataSet ds = new DataSet();

            adp_grid.Fill(ds);
            gv_actual_bills.DataSource = ds;
            if (ds.Tables[0].Rows.Count > 0)
            {
                Panel5.Visible = true;
            }
            else
            {
                Panel5.Visible = false; 
            }
            gv_actual_bills.DataBind();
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
    public void billing_Cycle()
    {
        d1.con.Open();

        MySqlCommand cmd = new MySqlCommand("SELECT concat(start_date_billing,' to ', end_date_billing) AS 'Billing Cycle' from pay_client_master WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' AND client_code = '" + ddl_client.SelectedValue + "'", d1.con);

        try
        {
            MySqlDataReader dr2 = cmd.ExecuteReader();
            if (dr2.Read())
            {

                txt_billing_cycle.Text = dr2.GetValue(0).ToString();
               

            }
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();
        }
    }
    public void billing_Cycle1()
    {
        d1.con.Open();

        MySqlCommand cmd1 = new MySqlCommand("SELECT concat(start_date_billing,' to ', end_date_billing) AS 'Billing Cycle' from pay_client_master WHERE comp_code = '" + Session["COMP_CODE"].ToString() + "' AND client_code = '" + ddl_client1.SelectedValue + "'", d1.con);

        try
        {
            MySqlDataReader dr1 = cmd1.ExecuteReader();
            if (dr1.Read())
            {

                txt_billing_cycle1.Text = dr1.GetValue(0).ToString();

            }
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();
        }
    }
    //protected void btn_close_Command(object sender, CommandEventArgs e)
    //{
    //    string ID = e.CommandArgument.ToString();
    //    GridViewRow row = (GridViewRow)(((LinkButton)sender)).NamingContainer;
    //    string Remark = (row.FindControl("txt_remark") as System.Web.UI.WebControls.TextBox).Text;

    //    if (Remark != "")
    //    {

    //        int cash_v = d.operation("Update pay_billing_unit_rate_history set invoice_flag=2  where WHERE pay_billing_unit_rate_history.ID = " + ID + "");
    //        if (cash_v > 0)
    //        {
    //            display_ClientBilling();
    //            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Bill Closed Successfully... !!!');", true);
    //        }
    //    }
    //    else
    //    {
    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Remark....!!!');", true);
    //        return;
    //    }




    protected void btn_submit_Click(object sender, EventArgs e)
    {
        foreach (GridViewRow row in gv_billing_status.Rows)
        {
            var checkbox = row.FindControl("chk_client") as System.Web.UI.WebControls.CheckBox;
       
            if (checkbox.Checked == true)
            {
                           

                string remark = (row.FindControl("txt_rkhistory") as System.Web.UI.WebControls.TextBox).Text;
                
            
                if (remark != "")
                {
                    int cash_v = 0;
                    //string id = gv_billing_status.Rows[row.RowIndex].Cells[2].Text;
                    string id = gv_billing_status.Rows[row.RowIndex].Cells[2].Text;

                    string state_name = gv_billing_status.Rows[row.RowIndex].Cells[7].Text;
                    string abcmonth = gv_billing_status.Rows[row.RowIndex].Cells[3].Text;
                    string[] arrdate= abcmonth.Split('/');
                    string month = arrdate[0].ToString();
                    string year = arrdate[1].ToString();
                    string billing_type = gv_billing_status.Rows[row.RowIndex].Cells[4].Text;
                    string client_code = "";
                    string remark_by = "";
                    string uname = "";
                    if (checkbox.Checked == true)
                    {
                        //int cash_v = d.operation("insert into pay_cash_voucher (emp_code,comp_code,client_code,cash_rs,receiver_name,debited_to,request_date,narration,soft_copy_file, status,cash_login_id,reference_code)values('" + Session["emp_code"].ToString() + "','" + Session["comp_code"].ToString() + "','" + Session["client_code"].ToString() + "','" + txtRs.Text + "','" + txt_receiver_name.Text + "','" + ddl_debt.SelectedValue + "', str_to_date('" + txt_cash_voucher_date.Text + "','%d/%m/%Y'),'" + txt_narration.Text + "','" + fname + "',0, '" + Session["LOGIN_ID"].ToString() + "','" + reference_code + "' )");
                        cash_v = d.operation("insert into pay_billing_remark_history( Id,comp_code,client_code,state_name,month,year,billing_type,remark,remark_by)values('" + id + "','" + Session["comp_code"].ToString() + "','" + ddl_client.SelectedValue + "','" + state_name + "','" + month + "','" + year + "','" + billing_type + "','" + remark + "','" + Session["USERNAME"].ToString() + "')");


                        //cash_v = d.operation("Update pay_billing_remark_history set remark ='" + remark + "',state_name ='" + state_name + "' ,client_code ='" + ddl_client.SelectedValue + "',remark_by='" + Session["login_id"].ToString() + "',billing_type ='"+billing_type+"' where id='" + id + "'");
                        
                        //  ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Approved Successfully... !!!');", true);

                    }
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Submitted Successfully ... !!!');", true);

                }


                else
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Remark ... !!!');", true);
                }

            }
        }
    }
}