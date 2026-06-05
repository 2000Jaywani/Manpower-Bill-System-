using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Data;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Drawing;

public partial class Consumable_Material_Details : System.Web.UI.Page
{
    DAL d = new DAL();
    DAL d1 = new DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        txt_month.Text = d.getCurrentMonthYear();
        Panel3.Visible = false;
        if (Session["COMP_CODE"] == null || Session["COMP_CODE"].ToString() == "")
        {
            Response.Redirect("Login_Page.aspx");
        }
        if (!IsPostBack)
        {
            btn_update.Visible = false;
            gv_consumable.DataSource = null;
            gv_consumable.DataBind();

            //gv_consumable_load();
            ddl_client.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CASE WHEN  pay_client_master.client_code  = 'BALIK HK' THEN CONCAT( client_name , ' HK') WHEN  pay_client_master.client_code  = 'BALIC SG' THEN CONCAT( client_name , ' SG') WHEN  pay_client_master.client_code  = 'BAG' THEN CONCAT( client_name , ' HK') WHEN  pay_client_master.client_code  = 'BG' THEN CONCAT( client_name , ' SG') ELSE  client_name  END AS 'client_name', pay_client_master.client_code from pay_client_master INNER JOIN pay_client_state_role_grade ON pay_client_master.COMP_CODE = pay_client_state_role_grade.COMP_CODE and pay_client_master.client_code = pay_client_state_role_grade.client_code WHERE pay_client_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.emp_code IN ('" + Session["LOGIN_ID"] + "') and client_active_close='0' group by pay_client_master.client_code ORDER BY client_code", d.con);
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
                //gv_consumable_load();
            }
        }
    }

    protected void ddl_client_SelectedIndexChanged(object sender, EventArgs e)
    {
        d.con.Open();
        try
        {
            MySqlDataAdapter grd_client = null;
            if (ddl_client.SelectedValue == "DHFL")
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
            }
            dt_client.Dispose();

            ddl_state.Items.Insert(0, "Select");
            region();
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }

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

    protected void ddl_state_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_state.SelectedValue != "Select")
        {
            ddl_unit_name.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = null;
            if (ddl_client.SelectedValue == "DHFL")
            {

                cmd_item = new MySqlDataAdapter("SELECT DISTINCT UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client.SelectedValue + "' and state_name='" + ddl_state.SelectedValue + "' AND Zone = '" + ddl_region.SelectedValue + "' AND pay_unit_master.branch_status = 0  ORDER BY 1", d.con);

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
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();
            }
        }
    }

    protected void ddl_unit_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddl_material_name.Items.Clear();
        System.Data.DataTable dt_item1 = new System.Data.DataTable();
        MySqlDataAdapter cmd_item1 = new MySqlDataAdapter("select distinct MATERIAL_NAME from pay_consumable_material_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client.SelectedValue + "'  order by MATERIAL_NAME", d1.con);
        d.con.Open();
        try
        {
            cmd_item1.Fill(dt_item1);
            if (dt_item1.Rows.Count > 0)
            {
                ddl_material_name.DataSource = dt_item1;
                ddl_material_name.DataTextField = dt_item1.Columns[0].ToString();
                ddl_material_name.DataBind();
            }
            dt_item1.Dispose();
            d.con.Close();
            ddl_material_name.Items.Insert(0, "Select");

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();
            gv_consumable_load();
            //Panel3.Visible = true;
            Panel3.Visible = gv_consumable.Rows.Count > 0;
        }
    }

    //protected void ddl_material_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    ddl_material_name.Items.Clear();
    //    System.Data.DataTable dt_item1 = new System.Data.DataTable();
    //    MySqlDataAdapter cmd_item1 = new MySqlDataAdapter("select distinct MATERIAL_NAME from pay_consumable_material_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client.SelectedValue + "' and material_type = '" + ddl_material.SelectedValue + "' and MATERIAL_NAME != ''", d1.con);
    //    d.con.Open();
    //    try
    //    {
    //        cmd_item1.Fill(dt_item1);
    //        if (dt_item1.Rows.Count > 0)
    //        {
    //            ddl_material_name.DataSource = dt_item1;
    //            ddl_material_name.DataTextField = dt_item1.Columns[0].ToString();
    //            ddl_material_name.DataBind();
    //        }
    //        dt_item1.Dispose();
    //        d.con.Close();
    //        ddl_material_name.Items.Insert(0, "Select");
    //    }
    //    catch (Exception ex) { throw ex; }
    //    finally
    //    {
    //        d1.con.Close();
    //    }
    //}

    protected void ddl_material_name_SelectedIndexChanged(object sender, EventArgs e)
    {
        txt_unit.Text = "";
        
        string unit = d.getsinglestring("select distinct unit  from pay_consumable_material_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client.SelectedValue + "' and  MATERIAL_NAME = '" + ddl_material_name.SelectedItem.Text + "'");
        try
        {
            txt_unit.Text = unit;
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();
            Panel3.Visible = gv_consumable.Rows.Count > 0;
        }
    }

    protected void btn_save_Click(object sender, EventArgs e)
    {
        try { ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true); }
        catch { }
        string fname = null;
        if (document_file.HasFile)
        {
            string fileExt = System.IO.Path.GetExtension(document_file.FileName);
            string abc = txt_dispatch_date.Text.Replace("/", "_");
            if (fileExt.ToUpper() == ".JPG" || fileExt.ToUpper() == ".PNG" || fileExt == ".PDF" || fileExt == ".pdf" || fileExt.ToUpper() == ".JPEG")
            {
                string fileName = Path.GetFileName(document_file.PostedFile.FileName);
                document_file.PostedFile.SaveAs(Server.MapPath("~/consumable_images/") + fileName);
                fname = ddl_client.SelectedItem + "_" + txt_description.Text + "_" + abc + fileExt;
                File.Copy(Server.MapPath("~/consumable_images/") + fileName, Server.MapPath("~/consumable_images/") + fname, true);
                File.Delete(Server.MapPath("~/consumable_images/") + fileName);
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:swal('Please Upload File !!!')", true);
            return;
        }
        int result = 0;
        try
        {
            if (ddl_client.SelectedValue == "DHFL")
            {
                result = d.operation("insert into pay_consumable_dispatch_history (comp_code, client_code, client_name, region, state, unit_code, unit_name, material_name, quantity, material_unit, dispatch_date, month, year, month_year, description, consumable_file, uploaded_by, uploaded_date)values('" + Session["comp_code"].ToString() + "','" + ddl_client.SelectedValue + "','" + ddl_client.SelectedItem + "', '" + ddl_region.SelectedValue + "', '" + ddl_state.SelectedValue + "', '" + ddl_unit_name.SelectedValue + "', '" + ddl_unit_name.SelectedItem.Text + "', '" + ddl_material_name.SelectedItem.Text + "', '" + txt_quantity.Text + "','" + txt_unit.Text + "', str_to_date('" + txt_dispatch_date.Text + "','%d/%m/%Y'), '" + txt_month.Text.Substring(0, 2) + "', '" + txt_month.Text.Substring(3) + "', '" + txt_month.Text + "', '" + txt_description.Text + "', '" + fname + "', '" + Session["LOGIN_ID"].ToString() + "', now())");
            }
            else
            {
                result = d.operation("insert into pay_consumable_dispatch_history (comp_code, client_code, client_name, region, state, unit_code, unit_name, material_name, quantity, material_unit, dispatch_date, month, year, month_year, description, status, consumable_file, uploaded_by, uploaded_date)values('" + Session["comp_code"].ToString() + "','" + ddl_client.SelectedValue + "','" + ddl_client.SelectedItem + "', '', '" + ddl_state.SelectedValue + "', '" + ddl_unit_name.SelectedValue + "', '" + ddl_unit_name.SelectedItem.Text + "', '" + ddl_material_name.SelectedItem.Text + "', '" + txt_quantity.Text + "','" + txt_unit.Text + "', str_to_date('" + txt_dispatch_date.Text + "','%d/%m/%Y'), '" + txt_month.Text.Substring(0, 2) + "', '" + txt_month.Text.Substring(3) + "', '" + txt_month.Text + "', '" + txt_description.Text + "', '0', '" + fname + "', '" + Session["LOGIN_ID"].ToString() + "', now())");
            }
            if (result > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:swal('Record Added Successfully !!!')", true);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            gv_consumable_load(); text_clear();
            //Panel3.Visible = true;
            Panel3.Visible = gv_consumable.Rows.Count > 0;
        }
    }

    protected void btn_close_click(object sender, object e)
    {
        Response.Redirect("Home.aspx");
    }

    protected void btn_delete_Command(object sender, CommandEventArgs e)
    {
        GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = e.CommandArgument.ToString();
        int result = d.operation("update pay_consumable_dispatch_history set active = '0'  where id=" + id + " ");
        if (result > 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:swal('Record Deleted Successfully... !!!');", true);
        }
        gv_consumable_load();
        Panel3.Visible = gv_consumable.Rows.Count > 0;
    }

    protected void btn_edit_Click(object sender, EventArgs e)
    {
        btn_save.Visible = false;
        btn_close.Visible = false;
        btn_update.Visible = true;
        GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = grdrow.Cells[0].Text;
        d1.con1.Open();
        try
        {

            MySqlCommand cmd2 = new MySqlCommand("select id, month_year, client_code, region, state, unit_name, material_name, quantity, material_unit, date_format(dispatch_date,'%d/%m/%Y') as 'dispatch_date', description, received_date from pay_consumable_dispatch_history where id = '" + id + "'", d1.con1);
            MySqlDataReader dr2 = cmd2.ExecuteReader();
            if (dr2.Read())
            {
                txt_id.Text = dr2.GetValue(0).ToString();
                txt_month.Text = dr2.GetValue(1).ToString();

                ddl_client.SelectedValue = dr2.GetValue(2).ToString();
                ddl_client_SelectedIndexChanged(null, null);

                string region = dr2.GetValue(3).ToString();
                if (region != "")
                {
                    ddl_region.SelectedValue = dr2.GetValue(3).ToString();
                    ddl_region_SelectedIndexChanged(null, null);
                }
                ddl_state.SelectedValue = dr2.GetValue(4).ToString();
                ddl_state_SelectedIndexChanged(null, null);

                ddl_unit_name.SelectedItem.Text = dr2.GetValue(5).ToString();
                ddl_unit_SelectedIndexChanged(null, null);

                ddl_material_name.SelectedItem.Text = dr2.GetValue(6).ToString();
                ddl_material_name_SelectedIndexChanged(null, null);

                txt_quantity.Text = dr2.GetValue(7).ToString();
                txt_unit.Text = dr2.GetValue(8).ToString();
                txt_dispatch_date.Text = dr2.GetValue(9).ToString();
                txt_description.Text = dr2.GetValue(10).ToString();
            }
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con1.Close();
            //Panel3.Visible = true;
            Panel3.Visible = gv_consumable.Rows.Count > 0;
        }
    }

    protected void btn_receive_Click(object sender, EventArgs e)
    {
        try
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            string id = grdrow.Cells[0].Text;
            string remark = (grdrow.FindControl("txt_remark") as System.Web.UI.WebControls.TextBox).Text;

            if (remark != "")
            {
                int result = d.operation("update pay_consumable_dispatch_history set status = '1', received_date = now(), remark = '" + remark + "' where id=" + id + " ");
                if (result > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:swal('Material Received Successfully... !!!');", true);
                }
                gv_consumable_load();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:swal('Please Add Remark... !!!');", true);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            Panel3.Visible = gv_consumable.Rows.Count > 0;
        }
    }

    protected void btn_return_Click(object sender, EventArgs e)
    {
        try
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            string id = grdrow.Cells[0].Text;
            string remark = (grdrow.FindControl("txt_remark") as System.Web.UI.WebControls.TextBox).Text;

            if (remark != "")
            {
                int result = d.operation("update pay_consumable_dispatch_history set status = '2', received_date = now(), remark = '" + remark + "' where id=" + id + " ");
                if (result > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:swal('Material Returned Successfully... !!!');", true);
                }
                gv_consumable_load();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:swal('Please Add Remark... !!!');", true);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            Panel3.Visible = gv_consumable.Rows.Count > 0;
        }
    }

    protected void btn_update_Click(object sender, EventArgs e)
    {
        string where = "";
        string fname = null;
        if (document_file.HasFile)
        {
            string fileExt = System.IO.Path.GetExtension(document_file.FileName);
            string abc = txt_dispatch_date.Text.Replace("/", "_");
            if (fileExt.ToUpper() == ".JPG" || fileExt.ToUpper() == ".PNG" || fileExt == ".PDF" || fileExt == ".pdf" || fileExt.ToUpper() == ".JPEG")
            {
                string fileName = Path.GetFileName(document_file.PostedFile.FileName);
                document_file.PostedFile.SaveAs(Server.MapPath("~/consumable_images/") + fileName);
                fname = ddl_client.SelectedItem + "_" + txt_description.Text + "_" + abc + fileExt;
                File.Copy(Server.MapPath("~/consumable_images/") + fileName, Server.MapPath("~/consumable_images/") + fname, true);
                File.Delete(Server.MapPath("~/consumable_images/") + fileName);
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:swal('Please Upload File !!!')", true);
            return;
        }
        if (ddl_client.SelectedValue == "DHFL")
        {
            where = "comp_code = '" + Session["comp_code"].ToString() + "' `client_code` = '" + ddl_client.SelectedValue + "' and `state` = '" + ddl_state.SelectedValue + "' and region = '" + ddl_region.SelectedValue + "'";
        }
        else
        {
            where = "comp_code = '" + Session["comp_code"].ToString() + "' `client_code` = '" + ddl_client.SelectedValue + "' and `state` = '" + ddl_state.SelectedValue + "'";
        }
        try
        {
            int dispatch = d.operation("update pay_consumable_dispatch_history set  material_name ='" + ddl_material_name.SelectedItem.Text + "', quantity = '" + txt_quantity.Text + "', dispatch_date = str_to_date('" + txt_dispatch_date.Text + "','%d/%m/%Y'), description ='" + txt_description.Text + "', consumable_file = '" + fname + "' where id = '" + txt_id.Text + "'");
            if (dispatch > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:swal('Record Updated Successfully !!!')", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:swal('Record Updated Failed !!!')", true);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        { Panel3.Visible = gv_consumable.Rows.Count > 0; }
    }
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
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con.Close();
            }
        }
    }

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

    protected void soft_copy_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = grdrow1.Cells[0].Text;
        string original_photo = d.getsinglestring("select consumable_file from pay_consumable_dispatch_history where id = '" + id + "'  ");
        downloadfile(original_photo);
    }

    protected void gv_consumable_load()
    {
        gv_consumable.DataSource = null;
        gv_consumable.DataBind();
        try
        {
            d.con.Open();
            MySqlDataAdapter adp_grid = new MySqlDataAdapter("select id, month_year, client_name, region, state, unit_name, material_type, material_name, concat (quantity, ' ', material_unit) as quantity, date_format(dispatch_date,'%d-%m-%Y') as 'dispatch_date', description, case when status = '0' then 'Dispatch' when status = '1' then 'Received' when status ='2' then 'Returned' end as 'status', date_format(received_date,'%d-%m-%Y') as 'received_date', consumable_file, remark from pay_consumable_dispatch_history where comp_code= '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "' and state = '" + ddl_state.SelectedItem.Text + "' and unit_code = '" + ddl_unit_name.SelectedValue + "' and month = '" + txt_month.Text.Substring(0, 2) + "' and year = '" + txt_month.Text.Substring(3) + "' AND status in (0,1,2) and active = '1'", d.con);
            DataSet ds = new DataSet();
            adp_grid.Fill(ds);
            gv_consumable.DataSource = ds;
            gv_consumable.DataBind();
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

    protected void text_clear()
    {
        //ddl_client.SelectedValue = "Select";
        //ddl_state.Items.Clear();
        //ddl_unit_name.Items.Clear();
        //ddl_material.Items.Clear();
        ddl_material_name.SelectedItem.Text = "Select";
        txt_quantity.Text = "";
        txt_unit.Text = "";
        txt_dispatch_date.Text = "";
        txt_description.Text = "";
    }

    protected void gv_consumable_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
        }

        e.Row.Cells[0].Visible = false;
        e.Row.Cells[5].Visible = false;
        e.Row.Cells[8].Visible = false;
        e.Row.Cells[15].Visible = false;
        e.Row.Cells[16].Visible = false;
        e.Row.Cells[17].Visible = false;
        e.Row.Cells[18].Visible = false;
        e.Row.Cells[19].Visible = false;

        string imageUrl;
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataRowView dr = (DataRowView)e.Row.DataItem;

            if (dr["consumable_file"].ToString() != "")
            {
                imageUrl = "~/consumable_images/" + dr["consumable_file"];
                (e.Row.FindControl("soft_copy_file") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                if (dr["consumable_file"].ToString().ToUpper().Contains(".PDF"))
                {
                    imageUrl = "~/Images/pdf_format.jpg";
                    (e.Row.FindControl("soft_copy_file") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                }
                //if (dr["consumable_file"].ToString().ToUpper().Contains(".JPG"))
                //{
                //    imageUrl = "~/Images/jpg_format.jpg";
                //    (e.Row.FindControl("soft_copy_file") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                //}
                if (dr["consumable_file"].ToString().ToUpper().Contains(".ZIP"))
                {
                    imageUrl = "~/Images/winzip.png";
                    (e.Row.FindControl("soft_copy_file") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                }
            }
        }

        if (e.Row.Cells[13].Text == "Received" || e.Row.Cells[13].Text == "Returned")
        {
            //TextBox txt_remark = (TextBox)e.Row.FindControl("txt_remark");
            try
            {
                ((LinkButton)e.Row.Cells[1].FindControl("btn_delete")).Visible = false;
                ((LinkButton)e.Row.Cells[16].FindControl("btn_edit")).Visible = false;
                ((LinkButton)e.Row.Cells[18].FindControl("btn_receive")).Visible = false;
                ((LinkButton)e.Row.Cells[19].FindControl("btn_return")).Visible = false;
                //txt_remark.Visible = false;
            }
            catch { }
        }
    }

    protected void gv_consumable_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_consumable.UseAccessibleHeader = false;
            gv_consumable.HeaderRow.TableSection = TableRowSection.TableHeader;
            //Panel3.Visible = gv_consumable.Rows.Count > 0;
        }
        catch { }
    }
}