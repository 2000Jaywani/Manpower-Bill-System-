using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class consumable : System.Web.UI.Page
{
    DAL d = new DAL();
    DAL d1 = new DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["COMP_CODE"] == null || Session["COMP_CODE"].ToString() == "")
        {
            Response.Redirect("Login_Page.aspx");
        }
        if (!IsPostBack)
        {
            //Client Bind
            panel_load.Visible = false;
            panel_gv.Visible = false;
            btn_save.Visible = false;
            btn_upload.Visible = false;
            ddl_client.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CASE WHEN  pay_client_master.client_code  = 'BALIK HK' THEN CONCAT( client_name , ' HK') WHEN  pay_client_master.client_code  = 'BALIC SG' THEN CONCAT( client_name , ' SG') WHEN  pay_client_master.client_code  = 'BAG' THEN CONCAT( client_name , ' HK') WHEN  pay_client_master.client_code  = 'BG' THEN CONCAT( client_name , ' SG') ELSE  client_name  END AS 'client_name', pay_client_master.client_code from pay_client_master INNER JOIN pay_client_state_role_grade ON pay_client_master.COMP_CODE = pay_client_state_role_grade.COMP_CODE and pay_client_master.client_code = pay_client_state_role_grade.client_code WHERE pay_client_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.emp_code IN ('" + Session["LOGIN_ID"] + "') and client_active_close='0' group by pay_client_master.client_code ORDER BY client_code", d.con);
            d.con.Open();
            d.con.Close();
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
                ddl_client.Items.Insert(0, "Select");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();
            }
        }
    }

    // State Bind
    protected void ddl_client_SelectedIndexChanged(object sender, EventArgs e)
    {

        gv_load_grid();
        d.con.Open();
        try
        {
            MySqlDataAdapter grd_client = null;
            if (ddl_client.SelectedValue == "DHFL" || ddl_client.SelectedValue == "BAGIC")
            {
                grd_client = new MySqlDataAdapter("SELECT DISTINCT( STATE_NAME ) FROM  pay_unit_master  INNER JOIN  pay_zone_master  ON  pay_unit_master . comp_code  =  pay_zone_master . comp_code  AND  pay_unit_master . client_code  =  pay_zone_master . client_code  WHERE pay_zone_master. comp_code  = '" + Session["comp_code"].ToString() + "' AND pay_zone_master. client_code  = '" + Session["client_code"].ToString() + "' AND pay_zone_master. type  = 'region' ORDER BY 1", d.con);
            }

            else
            {
                grd_client = new MySqlDataAdapter("SELECT distinct state FROM pay_designation_count where CLIENT_CODE = '" + ddl_client.SelectedValue + "' and state in (select state_name from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE in(" + Session["REPORTING_EMP_SERIES"].ToString() + ") AND client_code='" + ddl_client.SelectedValue + "')  ORDER BY STATE", d.con);

            }
            DataTable dt_client = new DataTable();
            grd_client.Fill(dt_client);
            if (dt_client.Rows.Count > 0)
            {
                ddl_state.DataSource = dt_client;
                ddl_state.DataTextField = dt_client.Columns[0].ToString();
                ddl_state.DataValueField = dt_client.Columns[0].ToString();
                ddl_state.DataBind();
                panel_gv.Visible = false;
            }
            dt_client.Dispose();
            ddl_state.Items.Insert(0, "Select");
            panel_load.Visible = true;
            region();
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }

    // Region state Bind
    protected void ddl_region_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_region.SelectedValue != "Select")
        {
            ddl_state.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = null;
            if (ddl_region.SelectedValue != "ALL")
            {
                cmd_item = new MySqlDataAdapter("SELECT DISTINCT (STATE_NAME) FROM pay_unit_master WHERE comp_code = '" + Session["comp_code"] + "' AND client_code = '" + ddl_client.SelectedValue + "' AND ZONE = '" + ddl_region.SelectedValue + "' ORDER BY 1", d.con);
            }
            else
            {
                cmd_item = new MySqlDataAdapter("SELECT DISTINCT (STATE_NAME) FROM pay_unit_master WHERE comp_code = '" + Session["comp_code"] + "' AND client_code = '" + ddl_client.SelectedValue + "' ORDER BY 1", d.con);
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
    //Branch Bind
    protected void ddl_state_SelectedIndexChanged(object sender, EventArgs e)
    {
        string region = "";
        if (ddl_state.SelectedValue != "Select")
        {
            ddl_unit_name.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = null;

            if (ddl_region.SelectedValue != "ALL" && ddl_region.SelectedValue != "Select")
            {

                region = "AND ZONE='" + ddl_region.SelectedValue + "'";

            }

            if (ddl_client.SelectedValue == "DHFL" || ddl_client.SelectedValue == "BAGIC")
            {

                cmd_item = new MySqlDataAdapter("SELECT DISTINCT UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client.SelectedValue + "' and state_name='" + ddl_state.SelectedValue + "' " + region + "  AND pay_unit_master.branch_status = 0  ORDER BY 1", d.con);

            }
            else
            {

                cmd_item = new MySqlDataAdapter("SELECT DISTINCT UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client.SelectedValue + "' and state_name='" + ddl_state.SelectedValue + "' AND pay_unit_master.branch_status = 0  ORDER BY 1", d.con);

            }
            d.con.Open();
            try
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_unit_name.DataSource = dt_item;
                    ddl_unit_name.DataTextField = dt_item.Columns[0].ToString();
                    ddl_unit_name.DataValueField = dt_item.Columns[1].ToString();
                    ddl_unit_name.DataBind();
                }
                dt_item.Dispose();
                d.con.Close();
                ddl_unit_name.Items.Insert(0, "Select");
                ddl_unit_name.Items.Insert(1, "ALL");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();
            }
        }
    }

    // Region Bind
    protected void region()
    {
        if (ddl_client.SelectedValue != "Select")
        {
            System.Data.DataTable dt_item2 = new System.Data.DataTable();

            MySqlDataAdapter cmd_item2 = new MySqlDataAdapter("SELECT DISTINCT  pay_zone_master.region FROM pay_client_billing_details INNER JOIN pay_zone_master  ON  pay_client_billing_details . comp_code  =  pay_zone_master . comp_code  AND  pay_client_billing_details . client_code  =  pay_zone_master . client_code  WHERE  pay_client_billing_details . client_code  = '" + ddl_client.SelectedValue + "' and type = 'Region' ", d1.con);

            d1.con.Open();
            try
            {
                cmd_item2.Fill(dt_item2);
                if (dt_item2.Rows.Count > 0)
                {
                    ddl_region.DataSource = dt_item2;
                    ddl_region.DataTextField = dt_item2.Columns[0].ToString();
                    ddl_region.DataValueField = dt_item2.Columns[0].ToString();
                    ddl_region.DataBind();
                }
                dt_item2.Dispose();

                ddl_region.Items.Insert(0, "Select");
                ddl_region.Items.Insert(1, "ALL");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con.Close();
            }
        }
    }

    //Process Method
    protected void btn_process_Click(object sender, EventArgs e)
    {
        int result = 0;
        string region = "";
        string unit_code = "", unit_name = "", query = "";

        d.operation("delete from pay_consumable_dispatch_history where comp_code= '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "' and state = '" + ddl_state.SelectedItem.Text + "' and month = '" + txt_month.Text.Substring(0, 2) + "' and year = '" + txt_month.Text.Substring(3) + "' AND (status is null || status='')  ORDER BY unit_name");

        if (ddl_region.SelectedValue != "ALL" && ddl_region.SelectedValue != "Select")
        {
            region = "AND ZONE='" + ddl_region.SelectedValue + "'";
        }

        if (ddl_client.SelectedValue == "DHFL" || ddl_client.SelectedValue == "BAGIC")
        {
            query = "SELECT DISTINCT UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client.SelectedValue + "' and state_name='" + ddl_state.SelectedValue + "' "+region+" AND pay_unit_master.branch_status = 0  ORDER BY 1";
        }
        else
        {
            query = "SELECT DISTINCT UNIT_CODE,UNIT_NAME from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client.SelectedValue + "' and state_name='" + ddl_state.SelectedValue + "' AND pay_unit_master.branch_status = 0  ORDER BY 1";
        }

        MySqlCommand cmd = new MySqlCommand(query, d.con);

        MySqlDataAdapter dscmd = new MySqlDataAdapter(cmd);

        DataSet ds = new DataSet();

        dscmd.Fill(ds);

        try
        {
            for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
            {
                if (ddl_unit_name.SelectedValue == "ALL")
                {
                    unit_name = ds.Tables[0].Rows[j]["UNIT_NAME"].ToString();

                    unit_code = ds.Tables[0].Rows[j]["unit_code"].ToString();
                }
                else
                {
                    unit_code = ddl_unit_name.SelectedValue;
                    unit_name = ddl_unit_name.SelectedItem.Text;
                }

                string same_record = d.getsinglestring("select unit_code from pay_consumable_dispatch_history  where comp_code= '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "' and state = '" + ddl_state.SelectedItem.Text + "'  and month = '" + txt_month.Text.Substring(0, 2) + "' and year = '" + txt_month.Text.Substring(3) + "' and month_year='" + txt_month.Text + "' and unit_code='" + unit_code + "' and consumable_file is not null and status in (0,1,2) and active = '1' order by unit_name");

                if (same_record == "")
                {

                    if (ddl_unit_name.SelectedValue == "ALL")
                    {

                        if (ddl_client.SelectedValue == "DHFL" || ddl_client.SelectedValue == "BAGIC")
                        {
                            result = d.operation("insert into pay_consumable_dispatch_history (comp_code, client_code, client_name, region, state, unit_code, unit_name, month, year, month_year, uploaded_by,uploaded_date)values('" + Session["comp_code"].ToString() + "','" + ddl_client.SelectedValue + "','" + ddl_client.SelectedItem + "', '" + ddl_region.SelectedValue + "', '" + ddl_state.SelectedValue + "', '" + unit_code + "', '" + unit_name + "', '" + txt_month.Text.Substring(0, 2) + "', '" + txt_month.Text.Substring(3) + "', '" + txt_month.Text + "','" + Session["LOGIN_ID"].ToString() + "', now())");
                        }
                        else
                        {
                            result = d.operation("insert into pay_consumable_dispatch_history (comp_code, client_code, client_name, region, state, unit_code, unit_name, month, year, month_year, uploaded_by,uploaded_date)values('" + Session["comp_code"].ToString() + "','" + ddl_client.SelectedValue + "','" + ddl_client.SelectedItem + "', '', '" + ddl_state.SelectedValue + "', '" + unit_code + "', '" + unit_name + "', '" + txt_month.Text.Substring(0, 2) + "', '" + txt_month.Text.Substring(3) + "', '" + txt_month.Text + "', '" + Session["LOGIN_ID"].ToString() + "', now())");
                        }

                    }
                    else
                    {

                        if (ddl_client.SelectedValue == "DHFL" || ddl_client.SelectedValue == "BAGIC")
                        {
                            result = d.operation("insert into pay_consumable_dispatch_history (comp_code, client_code, client_name, region, state, unit_code, unit_name, month, year, month_year, uploaded_by,uploaded_date)values('" + Session["comp_code"].ToString() + "','" + ddl_client.SelectedValue + "','" + ddl_client.SelectedItem + "', '" + ddl_region.SelectedValue + "', '" + ddl_state.SelectedValue + "', '" + unit_code + "', '" + unit_name + "', '" + txt_month.Text.Substring(0, 2) + "', '" + txt_month.Text.Substring(3) + "', '" + txt_month.Text + "','" + Session["LOGIN_ID"].ToString() + "', now())");
                            return;
                        }
                        else
                        {
                            result = d.operation("insert into pay_consumable_dispatch_history (comp_code, client_code, client_name, region, state, unit_code, unit_name, month, year, month_year, uploaded_by,uploaded_date)values('" + Session["comp_code"].ToString() + "','" + ddl_client.SelectedValue + "','" + ddl_client.SelectedItem + "', '', '" + ddl_state.SelectedValue + "', '" + unit_code + "', '" + unit_name + "', '" + txt_month.Text.Substring(0, 2) + "', '" + txt_month.Text.Substring(3) + "', '" + txt_month.Text + "', '" + Session["LOGIN_ID"].ToString() + "', now())");
                            return;
                        }
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Record Is Already Exist... !!!');", true);

                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (result > 0)
            {
                gv_consumable_load();
                if (gv_consumable.Rows.Count > 0)
                {
                    panel_gv.Visible = gv_consumable.Rows.Count > 0;
                    panel_load.Visible = false;
                }
                if (gv_consumable.Rows.Count == 0)
                {
                    btn_save.Visible = false;
                    btn_upload.Visible = false;
                }
            }
        }
    }

    // gv_consumbale
    protected void gv_consumable_load()
    {
        string unit_name = "";

        if (ddl_unit_name.SelectedValue != "ALL")
        {
            unit_name = "AND unit_code = '" + ddl_unit_name.SelectedValue + "'";
        }

        gv_consumable.DataSource = null;
        gv_consumable.DataBind();
        try
        {
            d.con.Open();
            MySqlDataAdapter adp_grid = new MySqlDataAdapter("select id, month_year, client_name, region,consumable_file, state, unit_name, material_type, material_name, concat (quantity, ' ', material_unit) as quantity, date_format(dispatch_date,'%d-%m-%Y') as 'dispatch_date', description,if(consumable_file !='null' ,'Yes','No') as 'file', case when status = '0' then 'Dispatch' when status = '1' then 'Received' when status ='2' then 'Returned' end as 'status', date_format(received_date,'%d-%m-%Y') as 'received_date', consumable_file, remark from pay_consumable_dispatch_history where comp_code= '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "' and state = '" + ddl_state.SelectedItem.Text + "' " + unit_name + "  and month = '" + txt_month.Text.Substring(0, 2) + "' and year = '" + txt_month.Text.Substring(3) + "'and status is null and active = '1'", d.con);
            DataSet ds = new DataSet();
            adp_grid.Fill(ds);
            gv_consumable.DataSource = ds;
            gv_consumable.DataBind();
            d.con.Close();
            btn_save.Visible = true;
            btn_upload.Visible = true;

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

    // Delete Record
    protected void btn_delete_Command(object sender, CommandEventArgs e)
    {
        GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = e.CommandArgument.ToString();
        int result = d.operation("update pay_consumable_dispatch_history set active = '0' where id=" + id + " ");
        if (result > 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:swal('Record Deleted Successfully... !!!');", true);
        }
        gv_load_grid();
        panel_load.Visible = gv_load.Rows.Count > 0;
    }

    // Softcopy Download
    protected void soft_copy_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = grdrow1.Cells[0].Text;
        string original_photo = d.getsinglestring("select consumable_file from pay_consumable_dispatch_history where id = '" + id + "'  ");
        downloadfile(original_photo);
    }

    // Download method
    protected void downloadfile(string filename)
    {
        try
        {
            string path = Server.MapPath("~\\consumable_images\\" + filename);
            bool code = File.Exists(path);
            if (code == true)
            {
                Response.Clear();
                Response.ContentType = "Application/pdf";
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(path));
                Response.TransmitFile("~\\consumable_images\\" + filename);
                Response.WriteFile(path);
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

    // PreRender
    protected void gv_consumable_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_consumable.UseAccessibleHeader = false;
            gv_consumable.HeaderRow.TableSection = TableRowSection.TableHeader;
            panel_gv.Visible = gv_consumable.Rows.Count > 0;
        }
        catch { }
    }

    //FileUpload
    private void upload_files_material(FileUpload file1, string ID, string UNIT_CODE, string MONTH, string YEAR)
    {

        string fname = null;
        if (file1.HasFile)
        {
            string fileExt = System.IO.Path.GetExtension(file1.FileName);
            if (fileExt.ToUpper() == ".JPG" || fileExt.ToUpper() == ".PNG" || fileExt == ".PDF" || fileExt == ".pdf" || fileExt.ToUpper() == ".JPEG")
            {
                string fileName = Path.GetFileName(file1.PostedFile.FileName);
                file1.PostedFile.SaveAs(Server.MapPath("~/consumable_images/") + fileName);
                fname = ddl_client.SelectedValue + "_" + UNIT_CODE + "_" + MONTH + "_" + YEAR + "" + fileExt;
                File.Copy(Server.MapPath("~/consumable_images/") + fileName, Server.MapPath("~/consumable_images/") + fname, true);
                File.Delete(Server.MapPath("~/consumable_images/") + fileName);
            }

            int res = 0;

            res = d.operation("update pay_consumable_dispatch_history set consumable_file = '" + fname + "' where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "' and id='" + ID + "' ");

            if (res > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('File uploaded Succsefully !!!')", true);

            }

        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:swal('Please Upload File !!!')", true);
            return;
        }
    }

    //Save
    protected void btn_save_Click(object sender, EventArgs e)
    {
        foreach (GridViewRow row in gv_consumable.Rows)
        {
            var checkbox = row.FindControl("chk_record_material") as System.Web.UI.WebControls.CheckBox;

            string id = row.Cells[2].Text;

            string upload_file = d.getsinglestring("select consumable_file from pay_consumable_dispatch_history where id='" + id + "'");

            if (checkbox.Checked == true)
            {
                if (upload_file == "")
                {
                    d.operation("delete from pay_consumable_dispatch_history where comp_code = '" + Session["COMP_CODE"].ToString() + "' and id = '" + id + "'");
                }

                DropDownList M_name = row.FindControl("ddl_material_name") as DropDownList;

                TextBox remark_txt = row.FindControl("txt_remark") as TextBox;

                TextBox dispatch_date = row.FindControl("txt_bill_date") as TextBox;

                if (upload_file == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert(' Please Upload File First  !!!')", true);
                }
                else
                {
                    if (M_name.SelectedItem.Text != "Select")
                    {
                        if (dispatch_date.Text != "")
                        {
                            int result = 0;
                            try
                            {
                                result = d.operation("update pay_consumable_dispatch_history set material_type='" + M_name.SelectedItem.Text + "', status='0', remark='" + remark_txt.Text + "', dispatch_date= str_to_date('" + dispatch_date.Text + "','%d/%m/%Y') where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "' and id='" + id + "' ");

                                if (result > 0)
                                {
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:swal('Record Added Successfully !!!')", true);
                                    panel_gv.Visible = false;
                                    btn_save.Visible = false;
                                    btn_upload.Visible = false;
                                    gv_load_grid();
                                }
                            }
                            catch (Exception ex)
                            {
                                throw ex;
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:swal('Please dispatch date !!!')", true);
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:swal('Please select Material Type !!!')", true);
                    }
                }
            }
        }
    }

    // gv_consumbale
    protected void gv_load_grid()
    {
        if (ddl_client.SelectedValue != "Select")
        {
            gv_load.DataSource = null;
            gv_load.DataBind();
            try
            {
                d.con.Open();
                MySqlDataAdapter adp_grid = new MySqlDataAdapter("select id, month_year, client_name, region, state, unit_name, material_type, material_name, concat (quantity, ' ', material_unit) as quantity, date_format(dispatch_date,'%d-%m-%Y') as 'dispatch_date', description, case when status = '0' then 'Dispatch' when status = '1' then 'Received' when status ='2' then 'Returned' end as 'status', date_format(received_date,'%d-%m-%Y') as 'received_date', consumable_file, remark from pay_consumable_dispatch_history where comp_code= '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "' and month_year='" + txt_month.Text + "' and consumable_file is not null and status in (0,1,2) and active = '1'", d.con);
                DataSet ds = new DataSet();
                adp_grid.Fill(ds);
                gv_load.DataSource = ds;
                gv_load.DataBind();
                d.con.Close();
                btn_save.Visible = false;
                btn_upload.Visible = false;
                panel_load.Visible = true;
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

    protected void gv_load_PreRender(object sender, EventArgs e)
    {

    }

    protected void gv_consumable_RowDataBound1(object sender, GridViewRowEventArgs e)
    {
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            //if (e.Row.Cells[i].Text == "&nbsp;")
            //{
            //    //e.Row.Cells[i].Text = "";
            //    e.Row.Cells[6].Visible = false;
            //}
        }

        e.Row.Cells[0].Visible = false;
        e.Row.Cells[2].Visible = false;


    }

    protected void gv_load_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //for (int i = 0; i < e.Row.Cells.Count; i++)
        //{
        //    if (e.Row.Cells[i].Text == "&nbsp;")
        //    {
        //        e.Row.Cells[4].Visible = false;
        //    }
        //}

    }
    protected void btn_upload_Click(object sender, EventArgs e)
    {
        foreach (GridViewRow gvrow in gv_consumable.Rows)
        {

            string id = gvrow.Cells[2].Text;

            var checkbox = gvrow.FindControl("chk_record_material") as System.Web.UI.WebControls.CheckBox;

            if (checkbox.Checked == true)
            {
                string unit_code = gv_consumable.Rows[gvrow.RowIndex].Cells[8].Text;
                string month = "" + txt_month.Text.Substring(0, 2) + "";
                string year = "" + txt_month.Text.Substring(3) + "";
                FileUpload fileUpload = (FileUpload)gv_consumable.Rows[gvrow.RowIndex].FindControl("document_file");
                if (fileUpload.HasFile)
                {
                    upload_files_material(fileUpload, id, unit_code, month, year);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert(' Please select correct record !!!')", true);
                }
            }
        }
        gv_consumable_load();
    }
    protected void lnk_material_challan_download_Command(object sender, CommandEventArgs e)
    {
        string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ',' });
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = grdrow1.Cells[2].Text;

        string data = d.getsinglestring(" select consumable_file from pay_consumable_dispatch_history where id = '" + id + "'  ");
        string filename = data;

        if (filename != "")
        {
            downloadfile(filename);

        }

        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Attachment File Cannot Be Uploaded !!!')", true);
        }
    }
    protected void btn_delete_Command1(object sender, CommandEventArgs e)
    {
        GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = e.CommandArgument.ToString();
        int result = d.operation("update pay_consumable_dispatch_history set active = '0' where id=" + id + " ");
        if (result > 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:swal('Record Deleted Successfully... !!!');", true);
        }
        gv_load_grid();
        panel_gv.Visible = gv_consumable.Rows.Count > 0;
    }
}