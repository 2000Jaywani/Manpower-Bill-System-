using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Data;

public partial class Consumable_Material_Master : System.Web.UI.Page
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
            btn_update.Visible = false;
            btn_delete.Visible = false;
            gv_consumable_master.DataSource = null;
            gv_consumable_master.DataBind();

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
                //gv_consumable_master_load();
                Panel3.Visible = gv_consumable_master.Rows.Count > 0;
            }
        }
    }

    protected void ddl_client_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            gv_consumable_master_load();
            Panel3.Visible = gv_consumable_master.Rows.Count > 0;
            text_clear();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    protected void btn_save_Click(object sender, EventArgs e)
    {
        try { ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true); }
        catch { }

        string same_record = d.getsinglestring("select client_code, material_type,`MATERIAL_NAME`,unit from pay_consumable_material_master where  comp_code = '" + Session["comp_code"].ToString() + "' and `client_code` = '" + ddl_client.SelectedValue + "' and material_type =  '" + ddl_material.SelectedItem.Text + "' and MATERIAL_NAME = '" + txt_material_name.Text + "' and active != '0'");
        if (same_record != "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:swal('This Record Is Already Added.. !!!');", true);
            return;
        }
        int result = 0;
        try
        {
            result = d.operation("insert into pay_consumable_material_master (comp_code, client_code, MATERIAL_NAME, unit, material_type)values('" + Session["comp_code"].ToString() + "','" + ddl_client.SelectedValue + "', '" + txt_material_name.Text + "', '" + ddl_unit.SelectedItem.Text + "', '" + ddl_material.SelectedItem.Text + "')");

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
            gv_consumable_master_load(); text_clear();
            Panel3.Visible = gv_consumable_master.Rows.Count > 0;
        }
    }

    protected void btn_close_click(object sender, object e)
    {
        Response.Redirect("Consumable_Material_Master.aspx");
    }

    protected void btn_update_Click(object sender, EventArgs e)
    {
        try
        {
            int dispatch = d.operation("update pay_consumable_material_master set client_code = '" + ddl_client.SelectedValue + "',  material_type = '" + ddl_material.SelectedItem.Text + "', MATERIAL_NAME = '" + txt_material_name.Text + "', unit = '" + ddl_unit.SelectedItem.Text + "'  where id = '" + txt_id.Text + "'");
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
        {
            gv_consumable_master.SelectedIndex = -1; 
            gv_consumable_master_load();
            Panel3.Visible = gv_consumable_master.Rows.Count > 0;
            btn_update.Visible = true;
            btn_delete.Visible = true;
            btn_save.Visible = false;
        }
    }

    protected void btn_delete_Click(object sender, EventArgs e)
    {
        try
        {
            int dispatch = d.operation("update pay_consumable_material_master set active = '0'  where id = '" + txt_id.Text + "'");
            if (dispatch > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:swal('Record Deleted Successfully !!!')", true);
                return;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:swal('Record Deleted Failed !!!')", true);
                return;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            gv_consumable_master.SelectedIndex = -1; 
            gv_consumable_master_load();
            text_clear();
            Panel3.Visible = gv_consumable_master.Rows.Count > 0;
            btn_update.Visible = false;
            btn_delete.Visible = false;
            btn_save.Visible = false;
            btn_close.Visible = true;
        }
    }

    protected void gv_consumable_master_SelectedIndexChanged(object sender, EventArgs e)
    {
        btn_save.Visible = false;
        btn_update.Visible = true;
        btn_delete.Visible = true;
        d1.con1.Open();
        try
        {
            MySqlCommand cmd2 = new MySqlCommand("select client_code,material_type,MATERIAL_NAME,unit,id from pay_consumable_material_master where id = " + gv_consumable_master.SelectedRow.Cells[0].Text, d1.con1);
            MySqlDataReader dr2 = cmd2.ExecuteReader();
            if (dr2.Read())
            {
                ddl_client.SelectedValue = dr2["client_code"].ToString();
                ddl_material.SelectedItem.Text = dr2.GetValue(1).ToString();
                txt_material_name.Text = dr2.GetValue(2).ToString();
                ddl_unit.SelectedItem.Text = dr2.GetValue(3).ToString();
                txt_id.Text = dr2.GetValue(4).ToString();
            }
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con1.Close();
        }
    }

    protected void gv_consumable_master_load()
    {
        gv_consumable_master.DataSource = null;
        gv_consumable_master.DataBind();
        try
        {
            d.con.Open();
            MySqlDataAdapter adp_grid = new MySqlDataAdapter("select pay_consumable_material_master.id, client_name, material_type, MATERIAL_NAME, unit from pay_consumable_material_master inner join pay_client_master on pay_consumable_material_master.comp_code = pay_client_master.comp_code and pay_consumable_material_master.client_code = pay_client_master.client_code where pay_consumable_material_master.comp_code= '" + Session["comp_code"].ToString() + "' and pay_consumable_material_master.client_code = '" + ddl_client.SelectedValue + "' and active = '1'", d.con);
            DataSet ds = new DataSet();
            adp_grid.Fill(ds);
            gv_consumable_master.DataSource = ds;
            gv_consumable_master.DataBind();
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
        ddl_material.SelectedValue = "0";
        txt_material_name.Text = "";
        ddl_unit.SelectedValue = "0";
    }

    protected void gv_consumable_master_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
        }

        e.Row.Cells[0].Visible = false;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes["onmouseover"] = "this.style.cursor='pointer';this.style.textDecoration='underline';";
            e.Row.Attributes["onmouseout"] = "this.style.textDecoration='none';";
            e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gv_consumable_master, "Select$" + e.Row.RowIndex);

        }
    }

    protected void gv_consumable_master_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_consumable_master.UseAccessibleHeader = false;
            gv_consumable_master.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }
}