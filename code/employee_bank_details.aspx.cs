using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Web;
using System.Drawing;

public partial class employee_details : System.Web.UI.Page
{
    DAL d = new DAL();
    DAL d1 = new DAL();
    DAL d2 = new DAL();
    public string rem_emp_count = "0", appro_emp_count = "0", appro_emp_bank = "0", rejected_bank_emp = "0", approve_senior = "0";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["comp_code"] == null || Session["comp_code"].ToString() == "")
        {
            Response.Redirect("Home.aspx");
        }
        if (!IsPostBack)
        {
            //ViewState["rem_emp_count"] = 0;
            ViewState["appro_emp_count"] = 0;
            ViewState["appro_emp_bank"] = 0;
            ViewState["rejected_bank_emp"] = 0;
            ViewState["approve_senior"] = 0;
            //rem_emp_count = ViewState["rem_emp_count"].ToString();
            appro_emp_count = ViewState["appro_emp_count"].ToString();
            appro_emp_bank = ViewState["appro_emp_bank"].ToString();
            rejected_bank_emp = ViewState["rejected_bank_emp"].ToString();
            approve_senior = ViewState["approve_senior"].ToString();
            panel_link.Visible = false;
            client_name();
        }


        //rem_emp_count = ViewState["rem_emp_count"].ToString();
        appro_emp_count = ViewState["appro_emp_count"].ToString();
        appro_emp_bank = ViewState["appro_emp_bank"].ToString();
        rejected_bank_emp = ViewState["rejected_bank_emp"].ToString();
        approve_senior = ViewState["approve_senior"].ToString();


    }
    protected void client_name()
    {
        ddl_client.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CASE WHEN  client_code  = 'BALIK HK' THEN CONCAT( client_name , ' HK') WHEN  client_code  = 'BALIC SG' THEN CONCAT( client_name , ' SG') WHEN  client_code  = 'BAG' THEN CONCAT( client_name , ' HK') WHEN  client_code  = 'BG' THEN CONCAT( client_name , ' SG') ELSE  client_name  END AS 'client_name', client_code from pay_client_master where comp_code='" + Session["comp_code"].ToString() + "'  ORDER BY client_code", d.con);//AND client_code in(select distinct(client_code) from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE='" + Session["LOGIN_ID"].ToString() + "')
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


        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }


    }
    protected void ddl_client_SelectedIndexChanged(object sender, EventArgs e)
    {
        //state
        ddl_state.Items.Clear();
        //ddl_employee.Items.Clear();
        //ddl_employee_type.SelectedValue = "Select";
        ddl_unitcode.Items.Clear();
        //clear();
        //bank.Visible = false;
        //bankkk.Visible = false;
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("select distinct(STATE_NAME) from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client.SelectedValue + "'  order by 1", d.con);//and state_Name in(select state_name from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE='" + Session["LOGIN_ID"].ToString() + "' AND client_code='" + ddl_client.SelectedValue + "')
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
            ddl_state.Items.Insert(0, "ALL");
            ddl_state.Items.Insert(0, "Select");



        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
            employee_status();
        }
    }
    protected void ddl_state_SelectedIndexChanged(object sender, EventArgs e)
    {
        //ddl_employee_type.SelectedValue = "Select";
        //ddl_employee.Items.Clear();
        //ddl_unitcode.Items.Clear();
        //clear();
        //bank.Visible = false;
        //bankkk.Visible = false;
        if (ddl_client.SelectedValue != "Select")
        {
            ddl_unitcode.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            string where = "", where1 = "";
            if (ddl_state.SelectedValue != "ALL")
            {
                where = " AND state_name='" + ddl_state.SelectedValue + "' ";
                where1 = "and pay_unit_master.state_name = '" + ddl_state.SelectedValue + "'";
            }

            MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client.SelectedValue + "' " + where1 + " and  pay_unit_master.UNIT_CODE  in ( select UNIT_CODE from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "'  AND client_code='" + ddl_client.SelectedValue + "' " + where + ") AND pay_unit_master.branch_status = 0   ORDER BY pay_unit_master.state_name", d.con);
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
                ddl_unitcode.Items.Insert(0, "ALL");
                ddl_unitcode.Items.Insert(0, "Select");

            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();
                employee_status();
            }
        }

    }
    protected void btnclose_Click(object sender, EventArgs e)
    {
        Response.Redirect("Home.aspx");
    }
    protected void employee_status()
    {

        try
        {
            //ViewState["rem_emp_count"] = 0;
            ViewState["appro_emp_count"] = 0;
            ViewState["appro_emp_bank"] = 0;
            ViewState["rejected_bank_emp"] = 0;
            ViewState["approve_senior"] = 0;
            panel_link.Visible = true;


            System.Data.DataTable dt_item = new System.Data.DataTable();

            //gv_rem_emp_count.DataSource = null;
            //gv_rem_emp_count.DataBind();
            //policy
            //dt_item = d.chk_bank_document(Session["COMP_CODE"].ToString(), ddl_client.SelectedValue, ddl_state.SelectedValue, 0);
            //rem_emp_count = "0";
            //if (dt_item.Rows.Count > 0)
            //{
            //    ViewState["rem_emp_count"] = dt_item.Rows.Count.ToString();
            //    rem_emp_count = ViewState["rem_emp_count"].ToString();
            //    gv_rem_emp_count.DataSource = dt_item;
            //    gv_rem_emp_count.DataBind();

            //}
            //approve by admin
            gv_appro_emp_count.DataSource = null;
            gv_appro_emp_count.DataBind();
            dt_item = d.chk_bank_document(Session["COMP_CODE"].ToString(), ddl_client.SelectedValue, ddl_state.SelectedValue, 1);
            appro_emp_count = "0";
            if (dt_item.Rows.Count > 0)
            {
                ViewState["appro_emp_count"] = dt_item.Rows.Count.ToString();
                appro_emp_count = ViewState["appro_emp_count"].ToString();

                gv_appro_emp_count.DataSource = dt_item;
                gv_appro_emp_count.DataBind();

            }
            dt_item.Dispose();

            // employee bank approve

            gv_appro_emp_bank.DataSource = null;
            gv_appro_emp_bank.DataBind();
            dt_item = d.chk_bank_document(Session["COMP_CODE"].ToString(), ddl_client.SelectedValue, ddl_state.SelectedValue, 2);

            appro_emp_bank = "0";
            if (dt_item.Rows.Count > 0)
            {
                ViewState["appro_emp_bank"] = dt_item.Rows.Count.ToString();
                appro_emp_bank = ViewState["appro_emp_bank"].ToString();

                gv_appro_emp_bank.DataSource = dt_item;
                gv_appro_emp_bank.DataBind();

            }
            dt_item.Dispose();

            gv_rejected_bank_emp.DataSource = null;
            gv_rejected_bank_emp.DataBind();

            // remaining employee bank approve
            dt_item = d.chk_bank_document(Session["COMP_CODE"].ToString(), ddl_client.SelectedValue, ddl_state.SelectedValue, 3);
            rejected_bank_emp = "0";
            if (dt_item.Rows.Count > 0)
            {
                ViewState["rejected_bank_emp"] = dt_item.Rows.Count.ToString();
                rejected_bank_emp = ViewState["rejected_bank_emp"].ToString();

                gv_rejected_bank_emp.DataSource = dt_item;
                gv_rejected_bank_emp.DataBind();

            }

            //  employee bank approve by senior
            gv_senior_approve.DataSource = null;
            gv_senior_approve.DataBind();

            dt_item = d.chk_bank_document(Session["COMP_CODE"].ToString(), ddl_client.SelectedValue, ddl_state.SelectedValue, 4);
            approve_senior = "0";
            if (dt_item.Rows.Count > 0)
            {
                ViewState["approve_senior"] = dt_item.Rows.Count.ToString();
                approve_senior = ViewState["approve_senior"].ToString();

                gv_senior_approve.DataSource = dt_item;
                gv_senior_approve.DataBind();

            }
            dt_item.Dispose();


            //rem_emp_count = ViewState["rem_emp_count"].ToString();
            appro_emp_count = ViewState["appro_emp_count"].ToString();
            appro_emp_bank = ViewState["appro_emp_bank"].ToString();
            rejected_bank_emp = ViewState["rejected_bank_emp"].ToString();
            approve_senior = ViewState["approve_senior"].ToString();
        }
        catch (Exception ex) { throw ex; }
        finally { }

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
            //e.Row.Attributes["onmouseover"] = "this.style.cursor='pointer';this.style.textDecoration='underline';";
            //e.Row.Attributes["onmouseout"] = "this.style.textDecoration='none';";
            //e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gridService, "Select$" + e.Row.RowIndex);
        }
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
    protected void link_dwn_Command(object sender, CommandEventArgs e)
    {
        string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ',' });
        string image_id = commandArgs[0];

        downloadfile(image_id);
    }
    protected void btn_show_Click(object sender, EventArgs e)
    {
        fill_gv_bk_senior_load();
    }
    protected void fill_gv_bk_senior_load()
    {

        try
        {
            gv_bck_senior.DataSource = null;
            gv_bck_senior.DataBind();

            DataSet ds = new DataSet();
            string where = "";

            if (ddl_state.SelectedValue == "ALL" && ddl_unitcode.SelectedValue == "ALL")
            {
                where = " WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_employee_master.client_code = '" + ddl_client.SelectedValue + "' ";
            }
            else if (ddl_unitcode.SelectedValue == "ALL" && ddl_state.SelectedValue != "ALL")
            {
                where = " WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_employee_master.client_code = '" + ddl_client.SelectedValue + "' and state_name  = '" + ddl_state.SelectedValue + "'  ";
            }
            else if (ddl_state.SelectedValue == "ALL" && ddl_unitcode.SelectedValue != "ALL")
            {
                where = " WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_employee_master.client_code = '" + ddl_client.SelectedValue + "' and pay_employee_master.unit_code = '" + ddl_unitcode.SelectedValue + "' ";
            }
            else
            {
                where = " WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' and pay_employee_master.client_code = '" + ddl_client.SelectedValue + "' and state_name  = '" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code = '" + ddl_unitcode.SelectedValue + "' ";
            }

            ds = d.select_data("select pay_employee_master.EMP_NAME, pay_unit_master.STATE_NAME,  pay_unit_master.UNIT_NAME, pay_employee_master.Employee_type, pay_employee_master.emp_code, original_bank_account_no, BANK_HOLDER_NAME, PF_IFSC_CODE, PF_BANK_NAME, bank_passbook, bankdetail_reject_reason,case when bank_approve = 1 then 'Approve By First Level' when bank_approve = 3 then 'Approve By Senior' else '' end as 'status' FROM pay_employee_master INNER JOIN pay_unit_master ON pay_unit_master.COMP_CODE = pay_employee_master.COMP_CODE AND pay_unit_master.unit_CODE = pay_employee_master.unit_code LEFT OUTER JOIN pay_images_master ON pay_images_master.COMP_CODE = pay_employee_master.COMP_CODE AND pay_images_master.EMP_CODE = pay_employee_master.emp_code " + where + " and (bank_approve = 1 || bank_approve = 3) and (bank_approve = 1 || bank_approve = 3 && left_date is null ) order by Employee_type,bank_approve");

            if (ds.Tables[0].Rows.Count > 0)
            {
                gv_bck_senior.DataSource = ds.Tables[0];
                gv_bck_senior.DataBind();
                gv_bck_senior.Visible = true;
                senior_bk_panel.Visible = true;
            }
            else
            {
                gv_bck_senior.Visible = false;
                senior_bk_panel.Visible = false;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert( 'No matching records found !!');", true);
            }
            ds.Dispose();

        }
        catch (Exception ex)
        { throw ex; }
    }
    protected void gv_bck_senior_RowDataBound(object sender, GridViewRowEventArgs e)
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
                if (e.Row.Cells[11].Text.Equals("Approve By Senior"))
                {
                    e.Row.BackColor = color;
                }

            }
        }


        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataRowView dr = (DataRowView)e.Row.DataItem;
            string imageUrl = "";
            LinkButton lb4 = e.Row.FindControl("link_dwn") as LinkButton;
            lb4.Visible = false;
            if (dr["bank_passbook"].ToString() != "")
            {
                imageUrl = "~/EMP_Images/" + dr["bank_passbook"];
                (e.Row.FindControl("bank_passbook") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;

                var result = dr["bank_passbook"].ToString().Substring(dr["bank_passbook"].ToString().Length - 4);
                if (result.ToUpper() == ".PDF")
                {
                    lb4.Visible = true;
                    imageUrl = "~/Images/pdf_format.jpg";
                    (e.Row.FindControl("bank_passbook") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                }

            }

            else
            {
                imageUrl = "~/Images/placeholder.png";
                (e.Row.FindControl("bank_passbook") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
            }
        }
    }
    protected void btn_bck_senior_approve_Click(object sender, EventArgs e)
    {
        int result = 0;
        string emp_code = null;
        string unit_code = null;
        foreach (GridViewRow gvrow in gv_bck_senior.Rows)
        {
            unit_code = null;
            emp_code = null;
            emp_code = (string)gv_bck_senior.DataKeys[gvrow.RowIndex].Value;
            var checkbox = gvrow.FindControl("chk_emp_senior") as System.Web.UI.WebControls.CheckBox;
            if (checkbox.Checked == true)
            {

                try
                {
                    if (!emp_code.Equals(""))
                    {
                        result = d.operation("update pay_employee_master set bank_approve = 3 where comp_code='" + Session["Comp_code"].ToString() + "'  AND emp_code='" + emp_code + "'");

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
            employee_status();
            fill_gv_bk_senior_load();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Bank Details Approved Successfully !!');", true);
            return;
        }

    }
    protected void btn_bk_senior_reject_Click(object sender, EventArgs e)
    {
        int result = 0;
        string emp_code = null;
        string unit_code = null;
        foreach (GridViewRow gvrow in gv_bck_senior.Rows)
        {
            unit_code = null;
            emp_code = null;
            emp_code = (string)gv_bck_senior.DataKeys[gvrow.RowIndex].Value;
            var checkbox = gvrow.FindControl("chk_emp_senior") as System.Web.UI.WebControls.CheckBox;
            if (checkbox.Checked == true)
            {

                try
                {
                    TextBox txt_reject = (TextBox)gvrow.FindControl("reject_reason");
                    string reject_rea_txt = (txt_reject.Text);
                    if (reject_rea_txt != "")
                    {
                        if (!emp_code.Equals(""))
                        {
                            result = d.operation("update pay_employee_master set bank_approve = 4,bankdetail_reject_reason ='" + reject_rea_txt + "' where comp_code='" + Session["Comp_code"].ToString() + "'  AND emp_code='" + emp_code + "'");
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
            employee_status();
            fill_gv_bk_senior_load();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Bank Details Reject Successfully !!');", true);
            return;
        }
    }
    protected void gv_bck_senior_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_bck_senior.UseAccessibleHeader = false;
            gv_bck_senior.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }
}

