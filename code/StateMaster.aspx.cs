using System;
using System.Data;
using MySql.Data.MySqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Interop.Excel;
using System.Configuration;
using System.Collections;
using System.Globalization;
using CrystalDecisions.CrystalReports.Engine;
using System.Web;
using CrystalDecisions.Shared;

public partial class StateDetails : System.Web.UI.Page
{
    DAL d = new DAL();
    DAL d1 = new DAL();
    StateBAL stbl3 = new StateBAL();
    ArrayList arraylist1 = new ArrayList();
    ArrayList arraylist2 = new ArrayList();

    protected void Page_Load(object sender, EventArgs e)
    {
        state_gv();
        btn_delete.Visible = false;
        btn_edit.Visible = false;
		
		if (Session["comp_code"] == null || Session["comp_code"].ToString() == "")
        {
            Response.Redirect("Login_Page.aspx");
        }

        if (d.getaccess(Session["ROLE"].ToString(), "State Master", Session["COMP_CODE"].ToString()) == "I")
        {
            Response.Redirect("unauthorised_access.aspx");
        }
        else if (d.getaccess(Session["ROLE"].ToString(), "State Master", Session["COMP_CODE"].ToString()) == "R")
        {
            btn_delete.Visible = false;
            btn_edit.Visible = false;
            btn_add.Visible = false;
            btnexporttoexcelstate.Visible = false;
        }
        else if (d.getaccess(Session["ROLE"].ToString(), "State Master", Session["COMP_CODE"].ToString()) == "U")
        {
            btn_delete.Visible = false;
            btn_add.Visible = false;
            btnexporttoexcelstate.Visible = false;
        }
        else if (d.getaccess(Session["ROLE"].ToString(), "State Master", Session["COMP_CODE"].ToString()) == "C")
        {
            btn_delete.Visible = false;
            btnexporttoexcelstate.Visible = false;
        }
        if (!IsPostBack)
        {
            btn_cancel_Click(null, null);
            txt_statename.Items.Clear();
            MySqlCommand cmd_item1 = new MySqlCommand("SELECT DISTINCT state_name from state_master where active ='1' order by 1", d1.con);
            d1.con.Open();
            try
            {
                MySqlDataReader dr_item1 = cmd_item1.ExecuteReader();
                while (dr_item1.Read())
                {
                    txt_statename.Items.Add(dr_item1[0].ToString());
                    ddl_states.Items.Add(dr_item1[0].ToString());
                }
                dr_item1.Close();
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con.Close();
                txt_statename.Items.Insert(0, new ListItem("Select", ""));
                ddl_states.Items.Insert(0, new ListItem("ALL", ""));

            }
            System.Data.DataTable dt = new System.Data.DataTable();
            GridView1.DataSource = GetData("select state_name as Country,state_code as ContactName,city as City from pay_state_master group by state_name, city, state_code");
            GridView1.DataBind();
        }

       
        
    }
    private System.Data.DataTable GetData(string query)
    {
        System.Data.DataTable dt = new System.Data.DataTable();
        string constr = ConfigurationManager.ConnectionStrings["CELTPAYConnectionString"].ConnectionString;
        using (MySqlConnection con = new MySqlConnection(constr))
        {
            using (MySqlCommand cmd = new MySqlCommand(query))
            {
                using (MySqlDataAdapter sda = new MySqlDataAdapter())
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Connection = con;
                    sda.SelectCommand = cmd;
                    sda.Fill(dt);
                }
            }
            return dt;
        }
    }
    protected void OnDataBound(object sender, EventArgs e)
    {
        for (int i = GridView1.Rows.Count - 1; i > 0; i--)
        {
            GridViewRow row = GridView1.Rows[i];
            GridViewRow previousRow = GridView1.Rows[i - 1];
            for (int j = 0; j < row.Cells.Count; j++)
            {
                if (row.Cells[j].Text == previousRow.Cells[j].Text)
                {
                    if (previousRow.Cells[j].RowSpan == 0)
                    {
                        if (row.Cells[j].RowSpan == 0)
                        {
                            previousRow.Cells[j].RowSpan += 2;
                        }
                        else
                        {
                            previousRow.Cells[j].RowSpan = row.Cells[j].RowSpan + 1;
                        }
                        row.Cells[j].Visible = false;
                    }
                }
            }
        }
    }

    protected void btn_add_Click(object sender, EventArgs e)
    {
        if (validate_state())
        {
            StateBAL stbl2 = new StateBAL();
            int result = 0;
            try
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
                result = stbl2.StateInsert(txt_statecode.Text, txt_statename.Text, txt_city.Text.ToString());
                if (result > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Record added successfully!!')", true);
                    txt_statecode.Text = "";
                    txt_statename.Text = "";
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record adding failed...')", true);
                }

            }
            catch (Exception ee)
            {
                throw ee;
            }
            finally
            {
               
                btn_cancel_Click(null, null);
            }
        }
    }

    protected void btn_edit_Click(object sender, EventArgs e)
    {
        if (validate_state())
        {
            int result = 0;
            try
            {
                //System.Web.UI.WebControls.Label lbl_city = (System.Web.UI.WebControls.Label)StateGridView.SelectedRow.Cells[1].Text;
                string l_city = StateGridView.SelectedRow.Cells[1].Text;

                result = stbl3.StateUpdate(ViewState["state_code"].ToString(), txt_statename.SelectedItem.ToString(), txt_statecode.Text, txt_city.Text.ToString(), l_city);
                if (result > 0)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated successfully!!')", true);
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updation failed...')", true);
                }

            }
            catch (Exception ee)
            {
                throw ee;
            }
            finally
            {
                btn_cancel_Click(null, null);
            }
        }
    }  

    protected void btn_cancel_Click(object sender, EventArgs e)
    {
        d.con1.Open();
        try
        {
            MySqlCommand cmd1 = new MySqlCommand("SELECT * FROM pay_state_master", d.con1);
            DataSet ds1 = new DataSet();
            MySqlDataAdapter adp1 = new MySqlDataAdapter(cmd1);
            adp1.Fill(ds1);
            StateGridView.DataSource = ds1.Tables[0];
            StateGridView.DataBind();
            txt_statecode.Text = "";
            txt_statename.Text = "";
            txt_city.Text = "";
        }
        catch (Exception ex) 
        {
            throw ex; 
        }
        finally
        {
            d.con1.Close();
            btn_edit.Visible = false;
            btn_delete.Visible = false;
            btn_add.Visible = true;
        }
    }

    protected void btn_delete_Click(object sender, EventArgs e)
    {
        StateBAL stbl4 = new StateBAL();
        int result = 0;
        try
        {
            MySqlCommand cmd_1 = new MySqlCommand("SELECT EMP_CODE FROM pay_employee_master WHERE (EMP_CURRENT_STATE='" + txt_statename.Text + "' OR  EMP_PERM_STATE='" + txt_statename.Text + "') and  (EMP_CURRENT_CITY='" + txt_city.Text + "' OR EMP_PERM_CITY='"+txt_city.Text+"') ", d.con1);
            d.con1.Open();
            MySqlDataReader dr_1 = cmd_1.ExecuteReader();
            if (dr_1.Read())
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Employee exist can not delete this State');", true);
            }
            else
            {
                result = stbl4.StateDelete(txt_statecode.Text,txt_city.Text);
                if (result > 0)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record deleted successfully!!')", true);
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record deletion failed...')", true);
                }
            }
        }
        catch (Exception ee)
        {
            throw ee;
        }
        finally
        {
            d.con1.Close();
            btn_cancel_Click(null, null);
        }
    }

    protected void btnexporttoexcelstate_Click(object sender, EventArgs e)
    {
        Microsoft.Office.Interop.Excel.Application xla = new Microsoft.Office.Interop.Excel.Application();
        Workbook wb = xla.Workbooks.Add(XlSheetType.xlWorksheet);
        Worksheet ws = (Worksheet)xla.ActiveSheet;
        xla.Columns.ColumnWidth = 20;

        Range rng = ws.get_Range("E1:E1");
        rng.Interior.Color = XlRgbColor.rgbDarkGreen;

        Range formateRange2 = ws.get_Range("E1:E1");
        formateRange2.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);
        formateRange2.Font.Size = 20;


        Range rng2 = ws.get_Range("E2:E2");
        rng2.Interior.Color = XlRgbColor.rgbDarkGreen;

        Range formateRange3 = ws.get_Range("E2:E2");
        formateRange3.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);
        formateRange3.Font.Size = 20;

        Range rng3 = ws.get_Range("A5:C5");
        rng3.Interior.Color = XlRgbColor.rgbDarkGreen;

        Range formateRang4 = ws.get_Range("A5:C5");
        formateRang4.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);
        formateRang4.Font.Size = 15;


        ws.Cells[1, 5] = Session["COMP_NAME"].ToString();
        ws.Cells[2, 5] = "STATE LIST";
        ws.Cells[5, 1] = "STATE CODE";
        ws.Cells[5, 2] = "CITY NAME";
        ws.Cells[5, 3] = "STATE NAME";
        try
        {
            d.con1.Open();
            MySqlDataAdapter adp2 = new MySqlDataAdapter("SELECT STATE_CODE,CITY,STATE_NAME FROM pay_state_master ORDER BY STATE_CODE", d.con1);
            System.Data.DataTable dt = new System.Data.DataTable();
            adp2.Fill(dt);
            int j = 6;
            foreach (System.Data.DataRow row in dt.Rows)
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    ws.Cells[j, i + 1] = row[i].ToString();
                }
                j++;
            }
            xla.Visible = true;
        }
        catch (Exception ee)
        {
            throw ee;
        }
        finally
        {
            d.con1.Close();

        }
    }

    protected void btnclose_Click(object sender, EventArgs e)
    {
        //string currentdate_check = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        //string tab_employeecheck = d.getsinglestring("select  * from pay_tab_employee_attendances_details where emp_code='M02421' and date(currdate)=date(str_to_date('" + currentdate_check + "','%d/%m/%Y'))");
        //if (tab_employeecheck.Equals(""))
        //{

        //}
        //else
        //{
        //}
        GetSalaryData("I06663", "01/2021");
      // Response.Redirect("tab_employee_attendance_details.aspx");
       // Response.Redirect("WorkingChecklist.aspx");

      //  Response.Redirect("Home.aspx");
        // my code 
       // this.GetCustomer(int.Parse(txt_statecode.Text.Trim()));
       // this.GetCustomer(txt_statecode.Text.Trim().ToString());
       // this.employeemasterdata(txt_statecode.Text.Trim().ToString());
    }

    private void employeemasterdata(string emp_id) {

        MySqlCommand cmd_1 = new MySqlCommand("employeemaster", d.con1);
        d.con1.Open();
        cmd_1.CommandType = CommandType.StoredProcedure;
        cmd_1.Parameters.AddWithValue("@emp_id", emp_id);
      
        MySqlDataAdapter sda = new MySqlDataAdapter(cmd_1);
     
        System.Data.DataTable dt = new System.Data.DataTable();
        sda.Fill(dt);
        StateGridView.DataSource = dt;
        StateGridView.DataBind();


        d.con1.Close();
    }


    private void GetCustomer(string   customerId)
    {
        string constr = ConfigurationManager.ConnectionStrings["CELTPAYConnectionString"].ConnectionString;
        using (MySqlConnection con = new MySqlConnection(constr))
        {
            using (MySqlCommand cmd = new MySqlCommand("Customers_GetCustomer", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustId", customerId);
                using (MySqlDataAdapter sda = new MySqlDataAdapter(cmd))
                {
                    System.Data.DataTable dt = new System.Data.DataTable();
                    sda.Fill(dt);
                    StateGridView.DataSource = dt;
                    StateGridView.DataBind();
                }
            }
        }
    }



    protected void btnreportstate_Click(object sender, EventArgs e)
    {
        Response.Redirect("Reports.aspx");
    }

    protected void StateGridView_SelectedIndexChanged(object sender, EventArgs e)
    {
        txt_statecode.Text = StateGridView.SelectedRow.Cells[0].Text;
        txt_city.Text = StateGridView.SelectedRow.Cells[1].Text;
        txt_statename.Text = StateGridView.SelectedRow.Cells[2].Text;
        btn_add.Visible = false;
        btn_edit.Visible = true;
        btn_delete.Visible = true;

        //txt_statecode.ReadOnly = true;
        //txt_statename.ReadOnly = false;
        ViewState["state_code"] = txt_statecode.Text;
    }

    protected void StateGridView_RowDataBound(object sender, GridViewRowEventArgs e)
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
            e.Row.Attributes["onmouseover"] = "this.style.cursor='pointer';this.style.textDecoration='underline';";
            e.Row.Attributes["onmouseout"] = "this.style.textDecoration='none';";
            e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.StateGridView, "Select$" + e.Row.RowIndex);
        }
    }

    private bool validate_state()
    {
        try
        {
            MySqlCommand cmd_1 = new MySqlCommand("SELECT state_name FROM pay_state_master", d.con1);
            d.con1.Open();
            MySqlDataReader dr_1 = cmd_1.ExecuteReader();
            while (dr_1.Read())
            {
                //if (txt_statename.Text.ToUpper().Equals(dr_1.GetValue(0).ToString().ToUpper()))
                //{
                //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('State Name already Present.')", true);
                //    return false;
                //}
            }
        }
        catch (Exception ee)
        {
            throw ee;
        }
        finally
        {
            d.con1.Close();
        }

        return true;
    }

    protected void StateGridView_PreRender(object sender, EventArgs e)
    {
         try
         {
             StateGridView.UseAccessibleHeader = false;
             StateGridView.HeaderRow.TableSection = TableRowSection.TableHeader;
         }
         catch { }//vinod dont apply catch
    }

    protected void brnallleft_Click(object sender, EventArgs e)
    {
        try { ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true); }
        catch { }
        while (lstLeft.Items.Count != 0)
        {
            for (int i = 0; i < lstLeft.Items.Count; i++)
            {
                lstRight.Items.Add(lstLeft.Items[i]);
                lstLeft.Items.Remove(lstLeft.Items[i]);
            }
        }


    }

    protected void btnleft_click(object sender, EventArgs e)
    {
        try { ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true); }
        catch { }
        int li_select = 0;
        int res = 0;
        foreach (ListItem li in lstRight.Items)
        {
            li_select++;
            res = d.operation("update pay_state_master set tier = "+ddl_tiers.SelectedValue+" where city = '" + li.Value + "'");
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Move Successfully..');", true);

        }
        if (lstRight.SelectedIndex >= 0)
        {
            for (int i = 0; i < lstRight.Items.Count; i++)
            {
                if (lstRight.Items[i].Selected)
                {
                    if (!arraylist1.Contains(lstRight.Items[i]))
                    {
                        arraylist1.Add(lstRight.Items[i]);
                    }
                }
            }
            for (int i = 0; i < arraylist1.Count; i++)
            {
                if (!lstLeft.Items.Contains(((ListItem)arraylist1[i])))
                {
                    lstLeft.Items.Add(((ListItem)arraylist1[i]));
                }
                lstRight.Items.Remove(((ListItem)arraylist1[i]));
            }
            lstLeft.SelectedIndex = -1;
        }

    }

    protected void btnright_click(object sender, EventArgs e)
    {
        try { ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true); }
        catch { }
        if (lstLeft.SelectedIndex > 0 || lstLeft.SelectedIndex == 0)
        {
            for (int i = 0; i < lstLeft.Items.Count; i++)
            {
                if (lstLeft.Items[i].Selected)
                {
                    if (!arraylist2.Contains(lstLeft.Items[i]))
                    {
                        arraylist2.Add(lstLeft.Items[i]);
                    }
                }
            }
            for (int i = 0; i < arraylist2.Count; i++)
            {
                if (!lstRight.Items.Contains(((ListItem)arraylist2[i])))
                {
                    lstRight.Items.Add(((ListItem)arraylist2[i]));
                }
                lstLeft.Items.Remove(((ListItem)arraylist2[i]));
            }
            lstRight.SelectedIndex = -1;
        }
    }
    protected void btnclose_click(object sender, EventArgs e)
    {
        Response.Redirect("Home.aspx");
    }
    protected void allriht_click(object sender, EventArgs e)
    {
        try { ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true); }
        catch { }
        int li_select = 0;
        int res = 0;
        foreach (ListItem li in lstRight.Items)
        {
            li_select++;
            res = d.operation("update pay_state_master set tier = " + ddl_tiers.SelectedValue + " where city = '" + li.Value + "'");
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Move Successfully..');", true);
        }
        while (lstRight.Items.Count != 0)
        {
            for (int i = 0; i < lstRight.Items.Count; i++)
            {
                lstLeft.Items.Add(lstRight.Items[i]);
                lstRight.Items.Remove(lstRight.Items[i]);
            }
        }
    }
    protected void btnSubmit_click(object sender, EventArgs e)
    {
        try { ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true); }
        catch { }
        int res = 0;
        int li_select = 0;
        try
        {
            foreach (ListItem li in lstRight.Items)
            {
                li_select++;
                res = d.operation("update pay_state_master set tier = " + ddl_tiers.SelectedValue + " where city = '" + li.Value + "'");

            }
            if (res > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('City added successfully to Tier.');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('City added unsuccessfully to Tier.');", true);
            }
            //}
        }
        catch (Exception ee)
        {
            throw ee;
        }
        finally
        {
            // ddlpolicies.SelectedValue = "0";
            ddl_states.SelectedValue = "";
            lstRight.Items.Clear();
            ddl_tiers.SelectedValue = "Select";
            
            //lstLeft.Text = "";
            lstLeft.Items.Clear();


        }
    }
    protected void ddl_states_SelectedIndexChanged(object sender, System.EventArgs e)
    {
        fill_list();
    }
    
    protected void ddl_tiers_SelectedIndexChanged(object sender, System.EventArgs e)
    {
        fill_list();
    }
    private void fill_list()
    {
        try { ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true); }
        catch { }
        try
        {
            string where = "where city is not null and tier = 0";
            if (!ddl_states.SelectedItem.ToString().ToUpper().Equals("ALL"))
            {
                where = where + " and state_name = '" + ddl_states.SelectedItem.ToString() + "'";
            }

            d.con.Open();
            MySqlCommand cmd_1 = new MySqlCommand("select City from pay_state_master " + where + " order by city", d.con);
            MySqlDataAdapter cad1 = new MySqlDataAdapter(cmd_1);
            DataSet ds1 = new DataSet();
            cad1.Fill(ds1);
            lstLeft.DataSource = ds1.Tables[0];
            lstLeft.DataTextField = "City";
            lstLeft.DataBind();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            d.con.Close();
        }
        try
        {
            if (!ddl_tiers.SelectedValue.ToUpper().Equals("SELECT"))
            {
                string where = "where city is not null and tier = " + ddl_tiers.SelectedValue;
                if (!ddl_states.SelectedItem.ToString().ToUpper().Equals("ALL"))
                {
                    where = where + " and state_name = '" + ddl_states.SelectedItem.ToString() + "'";
                }

                d.con.Open();
                MySqlCommand cmd_1 = new MySqlCommand("select City from pay_state_master "+where+" order by city", d.con);
                MySqlDataAdapter cad1 = new MySqlDataAdapter(cmd_1);
                DataSet ds1 = new DataSet();
                cad1.Fill(ds1);
                lstRight.DataSource = ds1.Tables[0];
                lstRight.DataTextField = "City";
                lstRight.DataBind();
            }
            else
            {
                lstRight.Items.Clear();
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


    //----- Get Salary Data of an Employee ---------
    public bool GetSalaryData(string EMP_CODE, string SELECT_DATE)
    {
        string thisMonth = SELECT_DATE.Substring(0, 2).ToString();
        string thisYear = SELECT_DATE.Substring(3);
        bool auth = false;
        DateTimeFormatInfo mfi = new DateTimeFormatInfo();
        string month_name = mfi.GetMonthName(int.Parse(thisMonth.ToString()));

        d1.con1.Open();
        try
        {
            //MySqlCommand cmd_hol = new MySqlCommand("select emp_code from pay_attendance where emp_code='" + EMP_CODE + "' and month='" + thisMonth + "' and year='" + thisYear + "'", d1.con1);
            //MySqlCommand cmd_hol = new MySqlCommand("select billing_unit_code from pay_billing_master_history where comp_code=(SELECT `comp_code` FROM `pay_employee_master` WHERE `emp_code` = '" + EMP_CODE + "') and billing_unit_code=(SELECT `unit_code` FROM `pay_employee_master` WHERE `emp_code` = '" + EMP_CODE + "') and month='" + thisMonth + "'  and year=''" + thisYear + "'", d1.con1);
            //MySqlCommand cmd_hol = new MySqlCommand("select unit_code from pay_salary_unit_rate where unit_code = (SELECT `unit_code` FROM `pay_employee_master` WHERE `emp_code` = '" + EMP_CODE + "') and month='" + thisMonth + "' and year='" + thisYear + "'", d1.con1);
            MySqlCommand cmd_hol = new MySqlCommand("SELECT unit_code,designation,comp_code,client_code,emp_code  FROM `pay_pro_master` WHERE `pay_pro_master`.`month` = '" + thisMonth + "' AND `pay_pro_master`.`year` = '" + thisYear + "' and `pay_pro_master`.`emp_code`='" + EMP_CODE + "' AND payment_status= '1' AND `pay_pro_master`.`Total_Days_Present` > 0 ", d1.con1);
            //log.Error("salary cmd_hol ...." + "SELECT unit_code,designation,comp_code,client_code,emp_code  FROM `pay_pro_master` WHERE `pay_pro_master`.`month` = '" + thisMonth + "' AND `pay_pro_master`.`year` = '" + thisYear + "' and `pay_pro_master`.`emp_code`='" + EMP_CODE + "' AND payment_status= '1' AND `pay_pro_master`.`Total_Days_Present` > 0");
            MySqlDataReader dr_hol = cmd_hol.ExecuteReader();

            if (dr_hol.Read())
            {
                if (dr_hol.GetValue(0).ToString() == "" || dr_hol.GetValue(0).ToString() == null)
                {
                    auth = false;
                    // log.Error("Android - Inside GetSalaryData....First call" + auth);
                    //log.Error("salary cmd_hol ...." + dr_hol.GetValue(0).ToString() + "/" + dr_hol.GetValue(1).ToString() + "/" + dr_hol.GetValue(2).ToString() + "/" + dr_hol.GetValue(3).ToString());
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


                        //log.Error("Android - Inside GetSalaryData....");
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

                        // log.Error("Android - Inside GetSalaryData...." + "SELECT `comp_code`, `COMPANY_NAME`, `ADDRESS1`, `ADDRESS2`, `CITY`, `STATE`, `UnitState`, `Unit_City`, `Client`, `grade`, `Unitcode`, `ihms_code`, `Emp_Name`, `Emp_Code`, `Emp_Father`, `Emp_City`, `Joining_Date`, `UAN_No`, `PF_No`, `PAN_No`, `ESI_No`, `PerDayRate`, `Basic`, `Vda`, `emp_basic_vda` AS 'basic_vda', `hra_amount` AS 'hra', `sal_bonus_gross` AS 'Bonus_taxable', `sal_bonus_after_gross` 'bonus', `leave_sal_gross` 'leave_taxable', `leave_sal_after_gross` AS 'leaveDays', `washing_salary` AS 'washing', `travelling_salary` AS 'travelling', `education_salary` AS 'education', `allowances_salary` AS 'special_allo', `cca_salary` AS 'cca', `other_allow` AS 'other_allo', `gratuity_gross` AS 'Gratuity_taxable', `gratuity_after_gross` AS 'Gratuity', (((`emp_basic_vda`) / 100) * `sal_pf_percent`) AS 'PF', (((`emp_basic_vda` + `hra_amount` + `sal_bonus_gross` + `leave_sal_gross` + `washing_salary` + `travelling_salary` + `education_salary` + `allowances_salary` + `cca_salary` + `other_allow` + `gratuity_gross` + `sal_ot`) / 100) * `sal_esic_percent`) AS 'ESIC', `sal_ot` AS 'ot_amount_salary', `lwf_salary` AS 'lwf', `sal_uniform_rate` AS 'Uniform', CASE WHEN `F_PT` = 'Y' THEN CASE WHEN (`emp_basic_vda` + `hra_amount` + `sal_bonus_gross` + `leave_sal_gross` + `washing_salary` + `travelling_salary` + `education_salary` + `allowances_salary` + `cca_salary` + `other_allow` + `gratuity_gross` + `sal_ot`) < 10001 THEN 0 END ELSE `PT` END AS 'pt', `fine`, `EMP_ADVANCE_PAYMENT` AS 'advance', `Total_Days_Present`, `Payment`, `Bank_holder_name`, `BANK_EMP_AC_CODE`, `PF_IFSC_CODE`, `PF_BANK_NAME`, `BANK_BRANCH`, `Working_Days`, `Bonus_Policy` FROM (SELECT `pay_company_master`.`comp_code`, `pay_company_master`.`COMPANY_NAME`, `pay_company_master`.`ADDRESS1`, `pay_company_master`.`ADDRESS2`, `pay_company_master`.`CITY`, `pay_company_master`.`STATE`, `pay_unit_master`.`state_name` AS 'UnitState', `unit_city` AS 'Unit_City', (SELECT `client_name` FROM `pay_client_master` WHERE `comp_code` = (SELECT `comp_code` FROM `pay_employee_master` WHERE `emp_code` = '" + EMP_CODE + "') AND `client_code` = `pay_unit_master`.`client_code`) AS 'Client', (SELECT `grade_desc` FROM `pay_grade_master` WHERE `comp_code` = (SELECT `comp_code` FROM `pay_employee_master` WHERE `emp_code` = '" + EMP_CODE + "') AND `grade_code` = `pay_salary_unit_rate`.`designation`) AS 'grade', `pay_unit_master`.`unit_code` AS 'Unitcode', `pay_employee_master`.`ihmscode` AS 'ihms_code', `pay_employee_master`.`emp_name` AS 'Emp_Name', `pay_employee_master`.`emp_code` AS 'Emp_Code', `pay_employee_master`.`EMP_FATHER_NAME` AS 'Emp_Father', `pay_employee_master`.`EMP_CURRENT_CITY` AS 'Emp_City', `pay_employee_master`.`JOINING_DATE` AS 'Joining_Date', `pay_employee_master`.`PAN_NUMBER` AS 'UAN_No', `pay_employee_master`.`PF_NUMBER` AS 'PF_No', `pay_employee_master`.`EMP_NEW_PAN_NO` AS 'PAN_No', `pay_employee_master`.`ESIC_NUMBER` AS 'ESI_No', `pay_billing_master`.`per_rate_salary` AS 'PerDayRate', `pay_billing_master`.`basic_salary` AS 'Basic', `pay_billing_master`.`vda_salary` AS 'Vda', (((`pay_billing_master`.`basic_salary` + `pay_billing_master`.`vda_salary`) / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) AS 'emp_basic_vda', ((`pay_salary_unit_rate`.`hra_amount_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) AS 'hra_amount', CASE WHEN `bonus_taxable_salary` = '1' THEN ((`pay_salary_unit_rate`.`sal_bonus` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE 0 END AS 'sal_bonus_gross', CASE WHEN `bonus_taxable_salary` = '0' THEN ((`pay_salary_unit_rate`.`sal_bonus` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE 0 END AS 'sal_bonus_after_gross', CASE WHEN `leave_taxable_salary` = '1' THEN ((`pay_salary_unit_rate`.`leave_days` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE 0 END AS 'leave_sal_gross', CASE WHEN `leave_taxable_salary` = '0' THEN ((`pay_salary_unit_rate`.`leave_days` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE 0 END AS 'leave_sal_after_gross', ((`pay_salary_unit_rate`.`washing_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) AS 'washing_salary', ((`pay_salary_unit_rate`.`travelling_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) AS 'travelling_salary', ((`pay_salary_unit_rate`.`education_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) AS 'education_salary', ((`pay_salary_unit_rate`.`allowances_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) AS 'allowances_salary', CASE WHEN `pay_employee_master`.`cca` = 0 THEN ((`pay_salary_unit_rate`.`cca_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE `pay_employee_master`.`cca` END AS 'cca_salary', CASE WHEN `pay_employee_master`.`special_allow` = 0 THEN ((`pay_salary_unit_rate`.`other_allow` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE `pay_employee_master`.`special_allow` END AS 'other_allow', CASE WHEN `pay_employee_master`.`gratuity` = 0 THEN CASE WHEN `gratuity_taxable_salary` = '1' THEN ((`pay_salary_unit_rate`.`gratuity_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE 0 END ELSE `pay_employee_master`.`gratuity` END AS 'gratuity_gross', CASE WHEN `pay_employee_master`.`gratuity` = 0 THEN CASE WHEN `gratuity_taxable_salary` = '0' THEN ((`pay_salary_unit_rate`.`gratuity_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE 0 END ELSE `pay_employee_master`.`gratuity` END AS 'gratuity_after_gross', `pay_billing_master`.`sal_esic` AS 'sal_esic_percent', `pay_billing_master`.`sal_pf` AS 'sal_pf_percent', ((`pay_salary_unit_rate`.`ot_amount` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) AS 'sal_ot', `pay_salary_unit_rate`.`lwf_salary`, `pay_salary_unit_rate`.`sal_uniform_rate`, CASE WHEN `pay_employee_master`.`Gender` = 'F' THEN CASE WHEN `pay_unit_master`.`state_name` = 'Maharashtra' THEN 'Y' ELSE 'N' END ELSE 'N' END AS 'F_PT', IFNULL((SELECT MIN(`SLAB_AMOUNT`) FROM `pay_pt_slab_master` WHERE `STATE_NAME` = `pay_unit_master`.`state_name` AND (((((`pay_billing_master`.`basic_salary` + `pay_billing_master`.`vda_salary`) / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) + ((`pay_salary_unit_rate`.`hra_amount_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) + CASE WHEN `bonus_taxable_salary` = '1' THEN ((`pay_salary_unit_rate`.`sal_bonus` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE 0 END + CASE WHEN `leave_taxable_salary` = '1' THEN ((`pay_salary_unit_rate`.`leave_days` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE 0 END + ((`pay_salary_unit_rate`.`washing_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) + ((`pay_salary_unit_rate`.`travelling_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) + ((`pay_salary_unit_rate`.`education_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) + ((`pay_salary_unit_rate`.`allowances_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) + CASE WHEN `pay_employee_master`.`cca` = 0 THEN ((`pay_salary_unit_rate`.`cca_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE `pay_employee_master`.`cca` END + ((`pay_salary_unit_rate`.`other_allow` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) + CASE WHEN `pay_employee_master`.`gratuity` = 0 THEN CASE WHEN `gratuity_taxable_salary` = '1' THEN ((`pay_salary_unit_rate`.`gratuity_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE 0 END ELSE `pay_employee_master`.`gratuity` END + ((`pay_salary_unit_rate`.`ot_amount` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`)) BETWEEN `FROM_AMOUNT` AND `TO_AMOUNT`) AND (STR_TO_DATE('01/" + thisMonth + "/" + thisYear + "', '%d/%m/%Y') BETWEEN STR_TO_DATE('01/" + thisMonth + "/" + thisYear + "','%d/%m/%Y') AND STR_TO_DATE('01/" + thisMonth + "/2019','%d/%m/%Y'))), 0) AS 'PT', `pay_employee_master`.`fine`, `pay_employee_master`.`EMP_ADVANCE_PAYMENT`, CASE WHEN `pay_attendance_muster`.`tot_days_present` IS NULL THEN 0 ELSE `pay_attendance_muster`.`tot_days_present` END AS 'Total_Days_Present', CASE WHEN FLOOR(((`pay_salary_unit_rate`.`total_salary`) / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) IS NULL THEN 0 ELSE FLOOR(((`pay_salary_unit_rate`.`total_salary`) / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) END AS 'Payment', `pay_employee_master`.`Bank_holder_name`, `pay_employee_master`.`BANK_EMP_AC_CODE`, `pay_employee_master`.`PF_IFSC_CODE`, `pay_employee_master`.`PF_BANK_NAME`, `pay_employee_master`.`BANK_BRANCH`, `pay_salary_unit_rate`.`month_days` AS 'Working_Days', `pay_billing_master`.`bonus_policy_salary` AS 'Bonus_Policy', `pay_billing_master`.`bonus_taxable_salary` AS 'Bonus_taxable', `pay_billing_master`.`leave_taxable_salary` AS 'leave_taxable', `pay_billing_master`.`gratuity_taxable_salary` AS 'Gratuity_taxable', `pay_billing_master`.`gratuity_salary` AS 'Gratuity_BM', `pay_salary_unit_rate`.`gratuity_salary` AS 'Gratuity', `pay_salary_unit_rate`.`leave_days` AS 'leaveDays', `pay_billing_master`.`leave_days_percent` AS 'Leave_Percent' FROM `pay_employee_master` INNER JOIN `pay_attendance_muster` ON `pay_attendance_muster`.`emp_code` = `pay_employee_master`.`emp_code` AND `pay_attendance_muster`.`comp_code` = `pay_employee_master`.`comp_code` INNER JOIN `pay_unit_master` ON `pay_attendance_muster`.`unit_code` = `pay_unit_master`.`unit_code` AND `pay_attendance_muster`.`comp_code` = `pay_unit_master`.`comp_code` INNER JOIN `pay_salary_unit_rate` ON `pay_attendance_muster`.`unit_code` = `pay_salary_unit_rate`.`unit_code` AND `pay_attendance_muster`.`month` = `pay_salary_unit_rate`.`month` AND `pay_attendance_muster`.`year` = `pay_salary_unit_rate`.`year` INNER JOIN `pay_billing_master` ON `pay_billing_master`.`comp_code` = `pay_salary_unit_rate`.`comp_code` AND `pay_billing_master`.`billing_client_code` = `pay_salary_unit_rate`.`client_code` AND `pay_billing_master`.`billing_unit_code` = `pay_salary_unit_rate`.`unit_code` AND `pay_employee_master`.`grade_code` = `pay_billing_master`.`designation` AND `pay_billing_master`.`designation` = `pay_salary_unit_rate`.`designation` AND `pay_billing_master`.`hours` = `pay_salary_unit_rate`.`hours` INNER JOIN `pay_company_master` ON `pay_employee_master`.`comp_code` = `pay_company_master`.`comp_code` WHERE `pay_company_master`.`comp_code` = (SELECT `comp_code` FROM `pay_employee_master` WHERE `emp_code` = '" + EMP_CODE + "') AND `pay_attendance_muster`.`unit_code` = (SELECT `unit_code` FROM `pay_employee_master` WHERE `emp_code` = '" + EMP_CODE + "') AND `pay_attendance_muster`.`month` = '" + thisMonth + "' AND `pay_attendance_muster`.`year` = '" + thisYear + "' AND `pay_attendance_muster`.`emp_code` = '" + EMP_CODE + "'	 AND `pay_attendance_muster`.`tot_days_present` > 0) AS payslip ");
                        //query = "SELECT pay_company_master.comp_code, pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.PIN, pay_company_master.PF_REG_NO, pay_company_master.ESIC_REG_NO, pay_company_master.E_HEAD01 AS 'HEAD01', pay_company_master.E_HEAD02 AS 'HEAD02', pay_company_master.E_HEAD03 AS 'HEAD03', pay_company_master.E_HEAD04 AS 'HEAD04', pay_company_master.E_HEAD05 AS 'HEAD05', pay_company_master.E_HEAD06 AS 'HEAD06', pay_company_master.E_HEAD07 AS 'HEAD07', pay_company_master.E_HEAD08 AS 'HEAD08', pay_company_master.E_HEAD09 AS 'HEAD09', pay_company_master.E_HEAD10 AS 'HEAD10', pay_company_master.E_HEAD11 AS 'HEAD11', pay_company_master.E_HEAD12 AS 'HEAD12', pay_company_master.L_HEAD01 AS 'LHEAD01', pay_company_master.L_HEAD02 AS 'LHEAD02', pay_company_master.L_HEAD03 AS 'LHEAD03', pay_company_master.L_HEAD04 AS 'LHEAD04', pay_company_master.D_HEAD01 AS 'DHEAD01', pay_company_master.D_HEAD02 AS 'DHEAD02', pay_company_master.D_HEAD03 AS 'DHEAD03', pay_company_master.D_HEAD04 AS 'DHEAD04', pay_company_master.D_HEAD05 AS 'DHEAD05', pay_attendance.Year As CURRENT_YEAR, pay_employee_master.EMP_CODE, pay_employee_master.EMP_NAME, pay_employee_master.EMP_FATHER_NAME, DATE_FORMAT(pay_employee_master.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', pay_employee_master.GENDER, pay_employee_master.BANK_EMP_AC_CODE, pay_employee_master.PF_BANK_NAME AS 'BANK_CODE', pay_employee_master.STATUS, pay_employee_master.PF_NUMBER, pay_employee_master.E_HEAD01, pay_employee_master.E_HEAD02, pay_employee_master.E_HEAD03, pay_employee_master.E_HEAD04, pay_employee_master.E_HEAD05, pay_employee_master.E_HEAD06, pay_employee_master.E_HEAD07, pay_employee_master.E_HEAD08, pay_employee_master.E_HEAD09, pay_employee_master.E_HEAD10, pay_employee_master.E_HEAD11, pay_employee_master.E_HEAD12, pay_employee_master.PF_SHEET, pay_employee_master.EARN_TOTAL, pay_employee_master.LEFT_REASON, pay_unit_master.UNIT_NAME, pay_unit_master.UNIT_ADD1, pay_unit_master.UNIT_ADD2, pay_unit_master.UNIT_CITY, pay_attendance.PRESENT_DAYS, pay_attendance.LEAVE_DAYS, pay_attendance.PAYABLE_DAYS, pay_attendance.OT_HRS, pay_attendance.L_HEAD01, pay_attendance.L_HEAD02, pay_attendance.L_HEAD03, pay_attendance.L_HEAD04, pay_attendance.D_HEAD01, pay_attendance.D_LOAN, pay_attendance.D_HEAD02, pay_attendance.D_HEAD03, pay_attendance.D_HEAD04, pay_attendance.D_HEAD05, pay_attendance.INCOMETAX, pay_attendance.C_HEAD01, pay_attendance.C_HEAD02, pay_attendance.C_HEAD03, pay_attendance.C_HEAD04, pay_attendance.C_HEAD05, pay_attendance.C_HEAD06, pay_attendance.C_HEAD07, pay_attendance.C_HEAD08, pay_attendance.C_HEAD09, pay_attendance.C_HEAD10, pay_attendance.C_HEAD11, pay_attendance.C_HEAD12, pay_attendance.PF, pay_attendance.ESIC_TOT, pay_attendance.OT_GROSS, pay_attendance.PTAX, pay_grade_master.GRADE_DESC, pay_employee_master.ESIC_NUMBER, pay_attendance.TOT_ESIC_GROSS, pay_attendance.ESIC_COMP_CONTRI, pay_attendance.MLWF, pay_company_master.D_HEAD06 AS 'DHEAD06', pay_company_master.D_HEAD07 AS 'DHEAD07', pay_company_master.D_HEAD08 AS 'DHEAD08', pay_company_master.D_HEAD09 AS 'DHEAD09', pay_attendance.D_HEAD06, pay_attendance.D_HEAD07, pay_attendance.D_HEAD08, pay_attendance.D_HEAD09, pay_attendance.CGRADE_CODE, '0' AS EXTRA_DAYS, pay_attendance.EXTRA_GROSS, pay_attendance.UNIT_CODE, pay_attendance.CPF_SHEET, pay_department_master.dept_name, pay_attendance.ABSENT_DAYS, pay_employee_master.EMP_NEW_PAN_NO AS 'UAN', pay_attendance.COMP_PF_PEN, pay_attendance.ESIC_COMP_CONTRI, '0' As TOT_CL, '0' As TOT_PL FROM pay_attendance INNER JOIN pay_employee_master ON pay_attendance.comp_code = pay_employee_master.comp_code AND pay_attendance.EMP_CODE = pay_employee_master.EMP_CODE INNER JOIN pay_company_master ON pay_attendance.comp_code = pay_company_master.comp_code INNER JOIN pay_unit_master ON pay_attendance.comp_code = pay_unit_master.comp_code AND pay_attendance.UNIT_CODE = pay_unit_master.UNIT_CODE INNER JOIN pay_grade_master ON pay_attendance.CGRADE_CODE = pay_grade_master.GRADE_CODE AND pay_attendance.comp_code = pay_grade_master.comp_code INNER JOIN pay_department_master ON pay_employee_master.dept_code = pay_department_master.dept_code INNER JOIN pay_attendance_muster ON pay_attendance.emp_code = pay_attendance_muster.emp_code AND pay_attendance.month = pay_attendance_muster.month AND pay_attendance.year = pay_attendance_muster.year WHERE pay_attendance.PAYABLE_DAYS>0 AND pay_company_master.comp_code in (select comp_code from pay_employee_master where emp_code = '" + EMP_CODE + "') AND pay_attendance.MONTH = '" + thisMonth + "' AND pay_attendance.YEAR = '" + thisYear + "' and pay_attendance.emp_code = '" + EMP_CODE + "'";
                        //old query query = "SELECT pay_company_master.comp_code, pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.PIN, pay_company_master.PF_REG_NO, pay_company_master.ESIC_REG_NO, pay_company_master.E_HEAD01 , pay_company_master.E_HEAD02 , pay_company_master.E_HEAD03 , pay_company_master.E_HEAD04, pay_company_master.E_HEAD05, pay_company_master.E_HEAD06 , pay_company_master.E_HEAD07, pay_company_master.E_HEAD08 , pay_company_master.E_HEAD09 , pay_company_master.E_HEAD10 , pay_company_master.E_HEAD11 , pay_company_master.E_HEAD12 , pay_company_master.L_HEAD01 , pay_company_master.L_HEAD02 , pay_company_master.L_HEAD03 , pay_company_master.L_HEAD04, pay_company_master.D_HEAD01 , pay_company_master.D_HEAD02 , pay_company_master.D_HEAD03 , pay_company_master.D_HEAD04 , pay_company_master.D_HEAD05 , pay_attendance.Year , pay_employee_master.EMP_CODE, pay_employee_master.EMP_NAME, pay_employee_master.EMP_FATHER_NAME, pay_employee_master.JOINING_DATE, pay_employee_master.GENDER, pay_employee_master.BANK_EMP_AC_CODE, pay_employee_master.PF_BANK_NAME, cast(concat(pay_attendance.MONTH,'/',pay_attendance.YEAR) as char) AS 'STATUS', pay_employee_master.PF_NUMBER, (pay_salary_unit_rate.Basic + pay_salary_unit_rate.DA) as E_HEAD01, pay_salary_unit_rate.special_allowance as E_HEAD02, pay_salary_unit_rate.Bonus_rate as E_HEAD03, pay_salary_unit_rate.HRA as E_HEAD04, pay_salary_unit_rate.CCA as E_HEAD05, 0, 0, 0, 0, 0, 0, 0, pay_employee_master.PF_SHEET, pay_employee_master.EARN_TOTAL, pay_employee_master.LEFT_REASON, pay_unit_master.UNIT_NAME, pay_unit_master.UNIT_ADD1, pay_unit_master.UNIT_ADD2, pay_unit_master.UNIT_CITY, pay_attendance.PRESENT_DAYS, pay_attendance.LEAVE_DAYS, pay_attendance.PAYABLE_DAYS, pay_attendance.OT_HRS, pay_attendance.L_HEAD01, pay_attendance.L_HEAD02, pay_attendance.L_HEAD03, pay_attendance.L_HEAD04, pay_attendance.D_HEAD01, pay_attendance.D_LOAN, pay_attendance.D_HEAD02, pay_attendance.D_HEAD03, pay_attendance.D_HEAD04, pay_attendance.D_HEAD05, pay_attendance.INCOMETAX, pay_attendance.C_HEAD01, pay_attendance.C_HEAD02, pay_attendance.C_HEAD03, pay_attendance.C_HEAD04, pay_attendance.C_HEAD05, pay_attendance.C_HEAD06, pay_attendance.C_HEAD07, pay_attendance.C_HEAD08, pay_attendance.C_HEAD09, pay_attendance.C_HEAD10, pay_attendance.C_HEAD11, pay_attendance.C_HEAD12, pay_attendance.PF, pay_attendance.ESIC as ESIC_TOT, pay_attendance.OT_GROSS, pay_attendance.PTAX, pay_grade_master.GRADE_DESC, pay_employee_master.ESIC_NUMBER, pay_attendance.TOT_ESIC_GROSS, pay_attendance.ESIC_COMP_CONTRI, pay_attendance.MLWF, pay_company_master.D_HEAD06 , pay_company_master.D_HEAD07 , pay_company_master.D_HEAD08 , pay_company_master.D_HEAD09 , pay_attendance.D_HEAD06, pay_attendance.D_HEAD07, pay_attendance.D_HEAD08, pay_attendance.D_HEAD09, pay_attendance.CGRADE_CODE, pay_attendance.EXTRA_GROSS, pay_attendance.UNIT_CODE, pay_attendance.CPF_SHEET, pay_department_master.dept_name, pay_attendance.ABSENT_DAYS, pay_employee_master.EMP_NEW_PAN_NO , pay_attendance.COMP_PF_PEN, pay_attendance.ESIC_COMP_CONTRI, pay_company_master.COMPANY_PAN_NO, pay_company_master.COMPANY_TAN_NO, pay_company_master.COMPANY_CIN_NO, pay_employee_master.ihmscode as ihmscode,pay_employee_master.LOCATION,pay_employee_master.LOCATION_CITY,pay_employee_master.client_code FROM pay_attendance INNER JOIN pay_employee_master ON pay_attendance.comp_code = pay_employee_master.comp_code AND pay_attendance.EMP_CODE = pay_employee_master.EMP_CODE INNER JOIN pay_company_master ON pay_attendance.comp_code = pay_company_master.comp_code INNER JOIN pay_unit_master ON pay_attendance.comp_code = pay_unit_master.comp_code AND pay_attendance.UNIT_CODE = pay_unit_master.UNIT_CODE INNER JOIN pay_grade_master ON pay_attendance.CGRADE_CODE = pay_grade_master.GRADE_CODE AND pay_attendance.comp_code = pay_grade_master.comp_code INNER JOIN pay_department_master ON pay_employee_master.dept_code = pay_department_master.dept_code INNER JOIN pay_salary_unit_rate ON pay_salary_unit_rate.UNIT_CODE = pay_attendance.UNIT_CODE and pay_attendance.CGRADE_CODE = pay_salary_unit_rate.grade_code INNER JOIN pay_attendance_muster ON pay_attendance.emp_code = pay_attendance_muster.emp_code AND pay_attendance.month = pay_attendance_muster.month AND pay_attendance.year = pay_attendance_muster.year  WHERE pay_attendance.PAYABLE_DAYS>0 AND pay_company_master.comp_code in (select comp_code from pay_employee_master where emp_code = '" + EMP_CODE + "') AND pay_attendance.UNIT_CODE  in (select unit_code from pay_employee_master where emp_code = '" + EMP_CODE + "') AND pay_attendance.MONTH = '" + thisMonth + "' AND pay_attendance.YEAR = '" + thisYear + "' and pay_attendance.emp_code = '" + EMP_CODE + "'";
                        // query = "SELECT `comp_code`, `COMPANY_NAME`, `ADDRESS1`, `ADDRESS2`, `CITY`, `STATE`, `UnitState`, `Unit_City`, `Client`, `grade`, `Unitcode`, `ihms_code`, `Emp_Name`, `Emp_Code`, `Emp_Father`, `Emp_City`, `Joining_Date`, `UAN_No`, `PF_No`, `PAN_No`, `ESI_No`, `PerDayRate`, `Basic`, `Vda`, `emp_basic_vda` AS 'basic_vda', `hra_amount` AS 'hra', `sal_bonus_gross` AS 'Bonus_taxable', `sal_bonus_after_gross` 'bonus', `leave_sal_gross` 'leave_taxable', `leave_sal_after_gross` AS 'leaveDays', `washing_salary` AS 'washing', `travelling_salary` AS 'travelling', `education_salary` AS 'education', `allowances_salary` AS 'special_allo', `cca_salary` AS 'cca', `other_allow` AS 'other_allo', `gratuity_gross` AS 'Gratuity_taxable', `gratuity_after_gross` AS 'Gratuity', (((`emp_basic_vda`) / 100) * `sal_pf_percent`) AS 'PF', (((`emp_basic_vda` + `hra_amount` + `sal_bonus_gross` + `leave_sal_gross` + `washing_salary` + `travelling_salary` + `education_salary` + `allowances_salary` + `cca_salary` + `other_allow` + `gratuity_gross` + `sal_ot`) / 100) * `sal_esic_percent`) AS 'ESIC', `sal_ot` AS 'ot_amount_salary', `lwf_salary` AS 'lwf', `sal_uniform_rate` AS 'Uniform', CASE WHEN `F_PT` = 'Y' THEN CASE WHEN (`emp_basic_vda` + `hra_amount` + `sal_bonus_gross` + `leave_sal_gross` + `washing_salary` + `travelling_salary` + `education_salary` + `allowances_salary` + `cca_salary` + `other_allow` + `gratuity_gross` + `sal_ot`) < 10001 THEN 0 END ELSE `PT` END AS 'pt', `fine`, `EMP_ADVANCE_PAYMENT` AS 'advance', `Total_Days_Present`, `Payment`, `Bank_holder_name`, `BANK_EMP_AC_CODE`, `PF_IFSC_CODE`, `PF_BANK_NAME`, `BANK_BRANCH`, `Working_Days`, `Bonus_Policy` FROM (SELECT `pay_company_master`.`comp_code`, `pay_company_master`.`COMPANY_NAME`, `pay_company_master`.`ADDRESS1`, `pay_company_master`.`ADDRESS2`, `pay_company_master`.`CITY`, `pay_company_master`.`STATE`, `pay_unit_master`.`state_name` AS 'UnitState', `unit_city` AS 'Unit_City', (SELECT `client_name` FROM `pay_client_master` WHERE `comp_code` = (SELECT `comp_code` FROM `pay_employee_master` WHERE `emp_code` = '" + EMP_CODE + "') AND `client_code` = `pay_unit_master`.`client_code`) AS 'Client', (SELECT `grade_desc` FROM `pay_grade_master` WHERE `comp_code` = (SELECT `comp_code` FROM `pay_employee_master` WHERE `emp_code` = '" + EMP_CODE + "') AND `grade_code` = `pay_salary_unit_rate`.`designation`) AS 'grade', `pay_unit_master`.`unit_code` AS 'Unitcode', `pay_employee_master`.`ihmscode` AS 'ihms_code', `pay_employee_master`.`emp_name` AS 'Emp_Name', `pay_employee_master`.`emp_code` AS 'Emp_Code', `pay_employee_master`.`EMP_FATHER_NAME` AS 'Emp_Father', `pay_employee_master`.`EMP_CURRENT_CITY` AS 'Emp_City', `pay_employee_master`.`JOINING_DATE` AS 'Joining_Date', `pay_employee_master`.`PAN_NUMBER` AS 'UAN_No', `pay_employee_master`.`PF_NUMBER` AS 'PF_No', `pay_employee_master`.`EMP_NEW_PAN_NO` AS 'PAN_No', `pay_employee_master`.`ESIC_NUMBER` AS 'ESI_No', `pay_billing_master`.`per_rate_salary` AS 'PerDayRate', `pay_billing_master`.`basic_salary` AS 'Basic', `pay_billing_master`.`vda_salary` AS 'Vda', (((`pay_billing_master`.`basic_salary` + `pay_billing_master`.`vda_salary`) / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) AS 'emp_basic_vda', ((`pay_salary_unit_rate`.`hra_amount_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) AS 'hra_amount', CASE WHEN `bonus_taxable_salary` = '1' THEN ((`pay_salary_unit_rate`.`sal_bonus` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE 0 END AS 'sal_bonus_gross', CASE WHEN `bonus_taxable_salary` = '0' THEN ((`pay_salary_unit_rate`.`sal_bonus` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE 0 END AS 'sal_bonus_after_gross', CASE WHEN `leave_taxable_salary` = '1' THEN ((`pay_salary_unit_rate`.`leave_days` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE 0 END AS 'leave_sal_gross', CASE WHEN `leave_taxable_salary` = '0' THEN ((`pay_salary_unit_rate`.`leave_days` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE 0 END AS 'leave_sal_after_gross', ((`pay_salary_unit_rate`.`washing_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) AS 'washing_salary', ((`pay_salary_unit_rate`.`travelling_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) AS 'travelling_salary', ((`pay_salary_unit_rate`.`education_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) AS 'education_salary', ((`pay_salary_unit_rate`.`allowances_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) AS 'allowances_salary', CASE WHEN `pay_employee_master`.`cca` = 0 THEN ((`pay_salary_unit_rate`.`cca_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE `pay_employee_master`.`cca` END AS 'cca_salary', CASE WHEN `pay_employee_master`.`special_allow` = 0 THEN ((`pay_salary_unit_rate`.`other_allow` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE `pay_employee_master`.`special_allow` END AS 'other_allow', CASE WHEN `pay_employee_master`.`gratuity` = 0 THEN CASE WHEN `gratuity_taxable_salary` = '1' THEN ((`pay_salary_unit_rate`.`gratuity_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE 0 END ELSE `pay_employee_master`.`gratuity` END AS 'gratuity_gross', CASE WHEN `pay_employee_master`.`gratuity` = 0 THEN CASE WHEN `gratuity_taxable_salary` = '0' THEN ((`pay_salary_unit_rate`.`gratuity_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE 0 END ELSE `pay_employee_master`.`gratuity` END AS 'gratuity_after_gross', `pay_billing_master`.`sal_esic` AS 'sal_esic_percent', `pay_billing_master`.`sal_pf` AS 'sal_pf_percent', ((`pay_salary_unit_rate`.`ot_amount` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) AS 'sal_ot', `pay_salary_unit_rate`.`lwf_salary`, `pay_salary_unit_rate`.`sal_uniform_rate`, CASE WHEN `pay_employee_master`.`Gender` = 'F' THEN CASE WHEN `pay_unit_master`.`state_name` = 'Maharashtra' THEN 'Y' ELSE 'N' END ELSE 'N' END AS 'F_PT', IFNULL((SELECT MIN(`SLAB_AMOUNT`) FROM `pay_pt_slab_master` WHERE `STATE_NAME` = `pay_unit_master`.`state_name` AND (((((`pay_billing_master`.`basic_salary` + `pay_billing_master`.`vda_salary`) / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) + ((`pay_salary_unit_rate`.`hra_amount_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) + CASE WHEN `bonus_taxable_salary` = '1' THEN ((`pay_salary_unit_rate`.`sal_bonus` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE 0 END + CASE WHEN `leave_taxable_salary` = '1' THEN ((`pay_salary_unit_rate`.`leave_days` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE 0 END + ((`pay_salary_unit_rate`.`washing_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) + ((`pay_salary_unit_rate`.`travelling_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) + ((`pay_salary_unit_rate`.`education_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) + ((`pay_salary_unit_rate`.`allowances_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) + CASE WHEN `pay_employee_master`.`cca` = 0 THEN ((`pay_salary_unit_rate`.`cca_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE `pay_employee_master`.`cca` END + ((`pay_salary_unit_rate`.`other_allow` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) + CASE WHEN `pay_employee_master`.`gratuity` = 0 THEN CASE WHEN `gratuity_taxable_salary` = '1' THEN ((`pay_salary_unit_rate`.`gratuity_salary` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) ELSE 0 END ELSE `pay_employee_master`.`gratuity` END + ((`pay_salary_unit_rate`.`ot_amount` / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`)) BETWEEN `FROM_AMOUNT` AND `TO_AMOUNT`) AND (STR_TO_DATE('01/" + thisMonth + "/" + thisYear + "', '%d/%m/%Y') BETWEEN STR_TO_DATE('01/" + thisMonth + "/" + thisYear + "','%d/%m/%Y') AND STR_TO_DATE('01/" + thisMonth + "/2019','%d/%m/%Y'))), 0) AS 'PT', `pay_employee_master`.`fine`, `pay_employee_master`.`EMP_ADVANCE_PAYMENT`, CASE WHEN `pay_attendance_muster`.`tot_days_present` IS NULL THEN 0 ELSE `pay_attendance_muster`.`tot_days_present` END AS 'Total_Days_Present', CASE WHEN FLOOR(((`pay_salary_unit_rate`.`total_salary`) / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) IS NULL THEN 0 ELSE FLOOR(((`pay_salary_unit_rate`.`total_salary`) / `pay_salary_unit_rate`.`month_days`) * `pay_attendance_muster`.`tot_days_present`) END AS 'Payment', `pay_employee_master`.`Bank_holder_name`, `pay_employee_master`.`BANK_EMP_AC_CODE`, `pay_employee_master`.`PF_IFSC_CODE`, `pay_employee_master`.`PF_BANK_NAME`, `pay_employee_master`.`BANK_BRANCH`, `pay_salary_unit_rate`.`month_days` AS 'Working_Days', `pay_billing_master`.`bonus_policy_salary` AS 'Bonus_Policy', `pay_billing_master`.`bonus_taxable_salary` AS 'Bonus_taxable', `pay_billing_master`.`leave_taxable_salary` AS 'leave_taxable', `pay_billing_master`.`gratuity_taxable_salary` AS 'Gratuity_taxable', `pay_billing_master`.`gratuity_salary` AS 'Gratuity_BM', `pay_salary_unit_rate`.`gratuity_salary` AS 'Gratuity', `pay_salary_unit_rate`.`leave_days` AS 'leaveDays', `pay_billing_master`.`leave_days_percent` AS 'Leave_Percent' FROM `pay_employee_master` INNER JOIN `pay_attendance_muster` ON `pay_attendance_muster`.`emp_code` = `pay_employee_master`.`emp_code` AND `pay_attendance_muster`.`comp_code` = `pay_employee_master`.`comp_code` INNER JOIN `pay_unit_master` ON `pay_attendance_muster`.`unit_code` = `pay_unit_master`.`unit_code` AND `pay_attendance_muster`.`comp_code` = `pay_unit_master`.`comp_code` INNER JOIN `pay_salary_unit_rate` ON `pay_attendance_muster`.`unit_code` = `pay_salary_unit_rate`.`unit_code` AND `pay_attendance_muster`.`month` = `pay_salary_unit_rate`.`month` AND `pay_attendance_muster`.`year` = `pay_salary_unit_rate`.`year` INNER JOIN `pay_billing_master` ON `pay_billing_master`.`comp_code` = `pay_salary_unit_rate`.`comp_code` AND `pay_billing_master`.`billing_client_code` = `pay_salary_unit_rate`.`client_code` AND `pay_billing_master`.`billing_unit_code` = `pay_salary_unit_rate`.`unit_code` AND `pay_employee_master`.`grade_code` = `pay_billing_master`.`designation` AND `pay_billing_master`.`designation` = `pay_salary_unit_rate`.`designation` AND `pay_billing_master`.`hours` = `pay_salary_unit_rate`.`hours` INNER JOIN `pay_company_master` ON `pay_employee_master`.`comp_code` = `pay_company_master`.`comp_code` WHERE `pay_company_master`.`comp_code` = (SELECT `comp_code` FROM `pay_employee_master` WHERE `emp_code` = '" + EMP_CODE + "') AND `pay_attendance_muster`.`unit_code` = (SELECT `unit_code` FROM `pay_employee_master` WHERE `emp_code` = '" + EMP_CODE + "') AND `pay_attendance_muster`.`month` = '" + thisMonth + "' AND `pay_attendance_muster`.`year` = '" + thisYear + "' AND `pay_attendance_muster`.`emp_code` = '" + EMP_CODE + "'	 AND `pay_attendance_muster`.`tot_days_present` > 0) AS payslip ";

                        //query = "SELECT  comp_code ,  COMPANY_NAME ,  ADDRESS1 ,  ADDRESS2 ,  CITY ,  STATE ,  UnitState ,  Unit_City ,  Client ,  grade ,  Unitcode ,  ihms_code, Emp_Name, Emp_Code, Emp_Father, Emp_City, Joining_Date, UAN_No,PF_No, PAN_No, ESI_No, PerDayRate, Basic, Vda, emp_basic_vda AS 'basic_vda', hra_amount AS 'hra', sal_bonus_gross AS 'Bonus_taxable', sal_bonus_after_gross 'bonus', leave_sal_gross 'leave_taxable', leave_sal_after_gross AS 'leaveDays', washing_salary AS 'washing', travelling_salary AS 'travelling', education_salary AS 'education', allowances_salary AS 'special_allo', cca_salary AS 'cca', other_allow AS 'other_allo', gratuity_gross AS 'Gratuity_taxable', gratuity_after_gross AS 'Gratuity', (((emp_basic_vda) / 100) * sal_pf_percent) AS 'PF', (((emp_basic_vda + hra_amount + sal_bonus_gross + leave_sal_gross + washing_salary + travelling_salary + education_salary +IF(esic_oa_salary = 1, allowances_salary, 0) + cca_salary + other_allow + gratuity_gross + sal_ot + (ot_applicable * ot_hours)) / 100) * sal_esic_percent) AS 'ESIC', sal_ot AS 'ot_amount_salary', IF(employee_type= 'Permanent',lwf_salary,0) AS 'lwf', sal_uniform_rate AS 'Uniform', IF(pt_applicable = 1, IFNULL(CASE WHEN F_PT = 'Y' THEN CASE WHEN (emp_basic_vda + hra_amount + sal_bonus_gross + leave_sal_gross + washing_salary + travelling_salary + education_salary +IF(esic_oa_salary = 1, allowances_salary, 0) + cca_salary + other_allow + gratuity_gross + sal_ot) < 10001 THEN 0 ELSE `PT` END ELSE `PT` END,0), 0) AS 'pt', fine, EMP_ADVANCE_PAYMENT AS 'advance', Total_Days_Present, Payment, Bank_holder_name,original_bank_account_no as 'BANK_EMP_AC_CODE', PF_IFSC_CODE, PF_BANK_NAME, BANK_BRANCH, Working_Days, Bonus_Policy, (ot_applicable) AS 'ot_rate', esic_ot_applicable AS 'ESIC_OT', ot_hours, IF(esic_common_allow = 0, common_allow, 0) AS 'EMP_specialallow',IF(esic_oa_salary = 0, allowances_salary, 0) AS 'PerDayRate' FROM (SELECT pay_company_master.comp_code, pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_unit_master.state_name AS 'UnitState', unit_city AS 'Unit_City', (SELECT client_name FROM pay_client_master WHERE comp_code = '" + dr_hol.GetValue(2).ToString() + "' AND client_code = pay_unit_master.client_code) AS 'Client', (SELECT grade_desc FROM pay_grade_master WHERE comp_code = '" + dr_hol.GetValue(2).ToString() + "' AND grade_code = pay_salary_unit_rate.designation) AS 'grade', pay_unit_master.unit_code AS 'Unitcode', pay_employee_master.ihmscode AS 'ihms_code', pay_employee_master.emp_name AS 'Emp_Name', pay_employee_master.emp_code AS 'Emp_Code', pay_employee_master.EMP_FATHER_NAME AS 'Emp_Father', pay_employee_master.EMP_CURRENT_CITY AS 'Emp_City', pay_employee_master.JOINING_DATE AS 'Joining_Date', pay_employee_master.PAN_NUMBER AS 'UAN_No', pay_employee_master.PF_NUMBER AS 'PF_No', pay_employee_master.EMP_NEW_PAN_NO AS 'PAN_No', pay_employee_master.ESIC_NUMBER AS 'ESI_No', pay_billing_master_history.per_rate_salary AS 'PerDayRate', pay_billing_master_history.basic_salary as 'Basic' , pay_billing_master_history.vda_salary as 'Vda', (((pay_billing_master_history.basic_salary + pay_billing_master_history.vda_salary) / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) AS 'emp_basic_vda', ((pay_salary_unit_rate.hra_amount_salary / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) AS 'hra_amount', CASE WHEN bonus_taxable_salary = '1' THEN ((pay_salary_unit_rate.sal_bonus / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) ELSE 0 END AS 'sal_bonus_gross', CASE WHEN bonus_taxable_salary = '0' THEN ((pay_salary_unit_rate.sal_bonus / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) ELSE 0 END AS 'sal_bonus_after_gross', CASE WHEN leave_taxable_salary = '1' THEN ((pay_salary_unit_rate.leave_days / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) ELSE 0 END AS 'leave_sal_gross', CASE WHEN leave_taxable_salary = '0' THEN ((pay_salary_unit_rate.leave_days / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) ELSE 0 END AS 'leave_sal_after_gross', ((pay_salary_unit_rate.washing_salary / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) AS 'washing_salary', ((pay_salary_unit_rate.travelling_salary / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) AS 'travelling_salary', ((pay_salary_unit_rate.education_salary / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) AS 'education_salary', ((pay_salary_unit_rate.allowances_salary / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) AS 'allowances_salary', CASE WHEN pay_employee_master.cca = 0 THEN ((pay_salary_unit_rate.cca_salary / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) ELSE ((pay_employee_master.cca/ pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) END AS 'cca_salary', CASE WHEN pay_employee_master.special_allow = 0 THEN ((pay_salary_unit_rate.other_allow / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) ELSE pay_employee_master.special_allow END AS 'other_allow', CASE WHEN pay_employee_master.gratuity = 0 THEN CASE WHEN gratuity_taxable_salary = '1' THEN ((pay_salary_unit_rate.gratuity_salary / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) ELSE 0 END ELSE pay_employee_master.gratuity END AS 'gratuity_gross', CASE WHEN pay_employee_master.gratuity = 0 THEN CASE WHEN gratuity_taxable_salary = '0' THEN ((pay_salary_unit_rate.gratuity_salary / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) ELSE 0 END ELSE pay_employee_master.gratuity END AS 'gratuity_after_gross', pay_billing_master_history.sal_esic AS 'sal_esic_percent', pay_billing_master_history.sal_pf AS 'sal_pf_percent', ((pay_salary_unit_rate.ot_amount / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) AS 'sal_ot', pay_salary_unit_rate.lwf_salary, pay_salary_unit_rate.sal_uniform_rate, CASE WHEN pay_employee_master.Gender = 'F' THEN CASE WHEN pay_unit_master.state_name = 'Maharashtra' THEN 'Y' ELSE 'N' END ELSE 'N' END AS 'F_PT', IFNULL((SELECT MIN(SLAB_AMOUNT) FROM pay_pt_slab_master WHERE STATE_NAME = pay_unit_master.state_name AND (((((pay_billing_master_history.basic_salary + pay_billing_master_history.vda_salary) / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) + ((pay_salary_unit_rate.hra_amount_salary / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) + CASE WHEN bonus_taxable_salary = '1' THEN ((pay_salary_unit_rate.sal_bonus / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) ELSE 0 END + CASE WHEN leave_taxable_salary = '1' THEN ((pay_salary_unit_rate.leave_days / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) ELSE 0 END + ((pay_salary_unit_rate.washing_salary / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) + ((pay_salary_unit_rate.travelling_salary / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) + ((pay_salary_unit_rate.education_salary / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) + ((pay_salary_unit_rate.allowances_salary / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) + CASE WHEN pay_employee_master.cca = 0 THEN ((pay_salary_unit_rate.cca_salary / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) ELSE pay_employee_master.cca END + ((pay_salary_unit_rate.other_allow / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) + CASE WHEN pay_employee_master.gratuity = 0 THEN CASE WHEN gratuity_taxable_salary = '1' THEN ((pay_salary_unit_rate.gratuity_salary / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) ELSE 0 END ELSE pay_employee_master.gratuity END + ((pay_salary_unit_rate.ot_amount / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present)) BETWEEN FROM_AMOUNT AND TO_AMOUNT) AND (STR_TO_DATE('01/" + thisMonth + "/" + thisYear + "', '%d/%m/%Y') BETWEEN STR_TO_DATE(CONCAT('01/" + thisMonth + "/" + thisYear + "'), '%d/%m/%Y') AND STR_TO_DATE(CONCAT('01/01/2019'), '%d/%m/%Y'))), 0) AS 'PT', pay_employee_master.fine, pay_employee_master.EMP_ADVANCE_PAYMENT, CASE WHEN pay_attendance_muster.tot_days_present IS NULL THEN 0 ELSE pay_attendance_muster.tot_days_present END AS 'Total_Days_Present', CASE WHEN FLOOR(((pay_salary_unit_rate.total_salary) / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) IS NULL THEN 0 ELSE FLOOR(((pay_salary_unit_rate.total_salary) / pay_salary_unit_rate.month_days) * pay_attendance_muster.tot_days_present) END AS 'Payment', pay_employee_master.Bank_holder_name, pay_employee_master.BANK_EMP_AC_CODE, pay_employee_master.PF_IFSC_CODE, pay_employee_master.PF_BANK_NAME, pay_employee_master.BANK_BRANCH, pay_salary_unit_rate.month_days AS 'Working_Days', pay_billing_master_history.bonus_policy_salary AS 'Bonus_Policy', pay_billing_master_history.bonus_taxable_salary AS 'Bonus_taxable', pay_billing_master_history.leave_taxable_salary AS 'leave_taxable', pay_billing_master_history.gratuity_taxable_salary AS 'Gratuity_taxable', pay_billing_master_history.gratuity_salary AS 'Gratuity_BM', pay_salary_unit_rate.gratuity_salary AS 'Gratuity', pay_salary_unit_rate.leave_days AS 'leaveDays', pay_billing_master_history.leave_days_percent AS 'Leave_Percent',pay_salary_unit_rate.ot_applicable,pay_salary_unit_rate.esic_ot_applicable,pay_attendance_muster.ot_hours, pay_billing_master_history . esic_oa_salary ,  pay_billing_master_history . esic_common_allow , CASE WHEN  pay_employee_master . special_allow  = 0 THEN (( pay_salary_unit_rate . common_allowance  /  pay_salary_unit_rate . month_days ) *  pay_attendance_muster . tot_days_present ) ELSE  pay_employee_master . special_allow  END AS 'common_allow',  pay_billing_master_history . pt_applicable , pay_employee_master.employee_type,pay_employee_master.original_bank_account_no FROM  pay_employee_master  INNER JOIN  pay_attendance_muster  ON  pay_attendance_muster . emp_code  =  pay_employee_master . emp_code  AND  pay_attendance_muster . comp_code  =  pay_employee_master . comp_code  INNER JOIN  pay_unit_master  ON  pay_attendance_muster . unit_code  =  pay_unit_master . unit_code  AND  pay_attendance_muster . comp_code  =  pay_unit_master . comp_code  INNER JOIN  pay_salary_unit_rate  ON  pay_unit_master . comp_code  =  pay_salary_unit_rate . comp_code  AND  pay_attendance_muster . unit_code  =  pay_salary_unit_rate . unit_code  AND  pay_attendance_muster . month  =  pay_salary_unit_rate . month  AND  pay_attendance_muster . year  =  pay_salary_unit_rate . year  INNER JOIN  pay_billing_master_history  ON  pay_billing_master_history . comp_code  =  pay_salary_unit_rate . comp_code  AND  pay_billing_master_history . billing_client_code  =  pay_salary_unit_rate . client_code  AND  pay_billing_master_history . billing_unit_code  =  pay_salary_unit_rate . unit_code  AND  pay_billing_master_history . month  =  pay_salary_unit_rate . month  AND  pay_billing_master_history . year  =  pay_salary_unit_rate . year  AND  pay_employee_master . grade_code  =  pay_billing_master_history . designation  AND  pay_billing_master_history . designation  =  pay_salary_unit_rate . designation  AND  pay_billing_master_history . hours  =  pay_salary_unit_rate . hours  INNER JOIN  pay_company_master  ON  pay_employee_master . comp_code  =  pay_company_master . comp_code  WHERE  pay_attendance_muster.month = '" + thisMonth + "' AND pay_attendance_muster.year = '" + thisYear + "' AND  pay_unit_master.client_code = '" + dr_hol.GetValue(3).ToString() + "'  and pay_unit_master.unit_code = '" + dr_hol.GetValue(0).ToString() + "' AND pay_unit_master.comp_code = '" + dr_hol.GetValue(2).ToString() + "' AND pay_attendance_muster.emp_code = '" + EMP_CODE + "' and pay_attendance_muster.tot_days_present > 0) AS payslip";

                        // add branch_email not in (0,1,2) salary slip not display
                        //query = "SELECT emp_code, `pay_pro_master`.`comp_code`, `COMPANY_NAME`, `COMP_ADDRESS1` AS 'ADDRESS1', `COMP_ADDRESS2` AS 'ADDRESS2', `COMP_CITY` AS 'CITY', `COMP_STATE` AS 'STATE', `state_name` AS 'UnitState', `unit_city` AS 'Unit_City', `client` AS 'Client', `grade`, `unit_code` AS 'Unitcode', `ihms` AS 'ihms_code', `Emp_Name`, `Emp_Code`, `Emp_Father`, `Emp_City`, `Joining_Date`, `PAN_No` AS 'UAN_No', `PF_No`, `EMP_NEW_PAN_No` AS 'PAN_No', `ESI_No`, `PerDayRate`, `Basic`, `Vda`, `emp_basic_vda` AS 'basic_vda', `hra_amount_salary` AS 'hra', `sal_bonus_gross` AS 'Bonus_taxable', `sal_bonus_after_gross` 'bonus', `leave_sal_gross` 'leave_taxable', `leave_sal_after_gross` AS 'leaveDays', `washing_salary` AS 'washing', `travelling_salary` AS 'travelling', `education_salary` AS 'education', `allowances_salary` AS 'special_allo', `cca_salary` AS 'cca', `other_allow` AS 'other_allo', `gratuity_gross` AS 'Gratuity_taxable', `gratuity_after_gross` AS 'Gratuity', `sal_pf` AS 'PF', `sal_esic` AS 'ESIC', `sal_ot` AS 'ot_amount_salary', `lwf_salary` AS 'lwf', `sal_uniform_rate` AS 'Uniform', `PT_AMOUNT` AS 'pt', `fine`, `advance_payment_mode` AS 'advance', `Total_Days_Present`, `Payment`, `Bank_holder_name`, `BANK_EMP_AC_CODE`, `PF_IFSC_CODE`, `PF_BANK_NAME`, `BANK_BRANCH`, `Total_Days_Present` AS 'Working_Days', `Bonus_Policy`, `ot_rate`, `esic_ot_applicable` AS 'ESIC_OT', `ot_hours`, `common_allow` AS 'EMP_specialallow' FROM `pay_pro_master` WHERE `pay_pro_master`.`month` = '" + thisMonth + "' AND `pay_pro_master`.`year` = '" + thisYear + "' and `pay_pro_master`.`emp_code`='" + EMP_CODE + "' AND `pay_pro_master`.`comp_code` = '" + dr_hol.GetValue(2).ToString() + "' and (`pay_pro_master`.payment_approve='2' OR `pay_pro_master`.payment_approve='1') AND `pay_pro_master`.`Total_Days_Present` > 0  AND (`PAN_No`!= '' and PAN_No is not null ) AND (`PF_No`  != '' and PF_No is not null) AND (`ESI_No` != '' and ESI_No is not null) and branch_email not in (0,1,2)";

                        // add payment_status= '1' then dwnload salary
                        //  query = "SELECT pay_pro_master.comp_code, COMPANY_NAME, COMP_ADDRESS1 as 'ADDRESS1', COMP_ADDRESS2 As 'ADDRESS2', COMP_CITY AS  'CITY', COMP_STATE as 'STATE', state_name as 'UnitState', unit_city as 'Unit_City', client as 'Client', grade, unit_code as 'Unitcode', ihms as 'ihms_code', Emp_Name, Emp_Code, Emp_Father, Emp_City, Joining_Date, if(PAN_No is null or PAN_No='','IN PROCESS',PAN_No) AS 'UAN_No', if(PF_No is null or PF_No='','IN PROCESS',PF_No) AS PF_No,date_format(salary_date,'%d/%m/%Y') as  'PAN_No', if(ESI_No is null or ESI_No='','IN PROCESS',ESI_No) AS ESI_No, PerDayRate, Basic, Vda, emp_basic_vda AS 'basic_vda', hra_amount_salary AS 'hra', sal_bonus_gross AS 'Bonus_taxable', sal_bonus_after_gross 'bonus', leave_sal_gross 'leave_taxable', leave_sal_after_gross AS 'leaveDays', washing_salary AS 'washing', travelling_salary AS 'travelling', education_salary AS 'education', allowances_salary AS 'special_allo', cca_salary AS 'cca', other_allow AS 'other_allo', gratuity_gross AS 'Gratuity_taxable', gratuity_after_gross AS 'Gratuity', sal_pf AS 'PF', sal_esic AS 'ESIC', sal_ot AS 'ot_amount_salary', lwf_salary AS 'lwf', sal_uniform_rate AS 'Uniform', PT_AMOUNT AS 'pt', fine, advance_payment_mode AS 'advance', Total_Days_Present, Payment, Bank_holder_name, BANK_EMP_AC_CODE, PF_IFSC_CODE, PF_BANK_NAME, BANK_BRANCH, month_days as 'Working_Days', Bonus_Policy, ot_rate , esic_ot_applicable AS 'ESIC_OT', ot_hours, common_allow AS 'EMP_specialallow' FROM `pay_pro_master` WHERE `pay_pro_master`.`month` = '" + thisMonth + "' AND `pay_pro_master`.`year` = '" + thisYear + "' and `pay_pro_master`.`emp_code`='" + EMP_CODE + "' AND `pay_pro_master`.`comp_code` = '" + dr_hol.GetValue(2).ToString() + "'  AND payment_status= '1' and employee_type IN ('Temporary', 'Permanent') ";

                        // add arrayer payment details
                        query = "SELECT pay_pro_master.comp_code, COMPANY_NAME, COMP_ADDRESS1 as 'ADDRESS1', COMP_ADDRESS2 As 'ADDRESS2', COMP_CITY AS  'CITY', COMP_STATE as 'STATE', state_name as 'UnitState', unit_city as 'Unit_City', client as 'Client', grade, unit_code as 'Unitcode', ihms as 'ihms_code', Emp_Name, Emp_Code, Emp_Father, Emp_City, Joining_Date, if(PAN_No is null or PAN_No='','IN PROCESS',PAN_No) AS 'UAN_No', if(PF_No is null or PF_No='','IN PROCESS',PF_No) AS PF_No,date_format(salary_date,'%d/%m/%Y') as  'PAN_No', if(ESI_No is null or ESI_No='','IN PROCESS',ESI_No) AS ESI_No, PerDayRate, Basic, Vda, emp_basic_vda AS 'basic_vda', hra_amount_salary AS 'hra', sal_bonus_gross AS 'Bonus_taxable', sal_bonus_after_gross 'bonus', leave_sal_gross 'leave_taxable', leave_sal_after_gross AS 'leaveDays', washing_salary AS 'washing', travelling_salary AS 'travelling', education_salary AS 'education', allowances_salary AS 'special_allo', cca_salary AS 'cca', other_allow AS 'other_allo', gratuity_gross AS 'Gratuity_taxable', gratuity_after_gross AS 'Gratuity', sal_pf AS 'PF', sal_esic AS 'ESIC', sal_ot AS 'ot_amount_salary', lwf_salary AS 'lwf', sal_uniform_rate AS 'Uniform', PT_AMOUNT AS 'pt', fine, advance_payment_mode AS 'advance', Total_Days_Present, Payment, Bank_holder_name, BANK_EMP_AC_CODE, PF_IFSC_CODE, PF_BANK_NAME, BANK_BRANCH, month_days as 'Working_Days', Bonus_Policy, ot_rate , esic_ot_applicable AS 'ESIC_OT', ot_hours, common_allow AS 'EMP_specialallow',absent_attendance_total,if(arrears_payment= 0, (IFNULL((SELECT  ROUND(SUM(pay_pro_master_arrears.Payment), 2) FROM pay_pro_master_arrears WHERE pay_pro_master_arrears.comp_code = pay_pro_master.comp_code AND pay_pro_master_arrears.client_code = pay_pro_master.client_code AND pay_pro_master_arrears.unit_code = pay_pro_master.unit_code AND pay_pro_master_arrears.emp_code = pay_pro_master.emp_code and salary_slip = 0  and pay_pro_master_arrears.payment_status = 1 GROUP BY pay_pro_master.EMP_CODE), 0)),arrears_payment) AS 'ot_policy_salary' FROM `pay_pro_master` WHERE `pay_pro_master`.`month` = '" + thisMonth + "' AND `pay_pro_master`.`year` = '" + thisYear + "' and `pay_pro_master`.`emp_code`='" + EMP_CODE + "' AND `pay_pro_master`.`comp_code` = '" + dr_hol.GetValue(2).ToString() + "'  AND payment_status= '1' and employee_type IN ('Temporary', 'Permanent') ";


                        // log.Error("salary query ...." + query);
                        System.Data.DataTable dt = new System.Data.DataTable();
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
                        //log.Error("Android - Inside GetSalaryData....second call" + auth);
                        //return auth;

                    }
                    catch (Exception ex)
                    {
                        // log.Error(ex.Message);
                        //log.Error("Line Number : " + new System.Diagnostics.StackTrace(ex, true).GetFrame(0).GetFileLineNumber());

                        auth = false;
                        //log.Error("Android - Inside GetSalaryData....Three call" + auth);
                        //return false;
                    }
                    finally
                    {
                        d.con.Close();
                        //  log.Error("Android - finally GetSalaryData....");
                    }


                    //auth = true;
                    // return auth;
                }

            }
            dr_hol.Dispose();
            cmd_hol.Dispose();
            d1.con1.Close();
            // log.Error("Android - Inside GetSalaryData....final  call" + auth);
            return auth;
        }
        catch { }
        finally { d1.con1.Close(); }

        return auth;

    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        state_gv();
        MySqlCommand cmd = new MySqlCommand("select * from state_master where state_name = '" +txt_staten.Text+ "'", d.con);
        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
        DataSet ds1 = new DataSet();
        da.Fill(ds1);
        int i = ds1.Tables[0].Rows.Count;
        if (i > 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' State Name Already Exists... !!!');", true);
        }

        else
        {
         int state_v = d.operation("insert into state_master(state_name)values('" + txt_staten.Text+"') ");

        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Record  Added Successfully... !!!');", true);
        }

        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Please Enter Other state_name.. !!!');", true);


       
        text_clear();
    }

    protected void text_clear()
    {
        txt_staten.Text = "";
    }

    public void state_gv()
    {

        try
        {
            gv_stname.DataSource = null;
            gv_stname.DataBind();
            d.con.Open();
            //MySqlDataAdapter adp_grid = new MySqlDataAdapter(" select id, case when status = '0' then 'Waiting For Approval' when status = '1' then 'Self Approved' when status ='2' then 'Approved By HOD' when status ='3' then 'Approved By Authorised Signatory' when status ='4' then 'Paid' when status ='4' then 'Paid' when status ='5' then 'Rejected By HOD' when status='6' then 'Rejected By Authorised Signatory' end as 'status', cash_rs,receiver_name,debited_to,DATE_FORMAT(request_date, '%d/%m/%Y') AS 'request_date',narration,soft_copy_file,Rejection_Reason,status from pay_cash_voucher where comp_code= '" + Session["comp_code"].ToString() + "'" AND status in "(0,1,2,3,4,5,6)", d.con);
           MySqlCommand cmd = new MySqlCommand("select id,state_name from state_master", d.con);
           MySqlDataAdapter da = new MySqlDataAdapter(cmd);
           DataSet ds1 = new DataSet();
           da.Fill(ds1);
          
            gv_stname.DataSource = ds1;
            gv_stname.DataBind();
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

    protected void gv_stname_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_stname.UseAccessibleHeader = false;
            gv_stname.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }
    protected void gv_stname_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        e.Row.Cells[1].Visible = false;
    }
}
